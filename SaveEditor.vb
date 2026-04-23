Imports System.IO
Imports System.Text

Namespace EverSiegeSaveEditor
    Public Class SaveEditor
        Private _parser As GvasParser
        Private _modifier As BinaryModifier
        Private _templatePath As String
        Private _templateData As Byte()

        ' Current selections for Age 20
        Public Property SelectedBoss As String
        Public Property SelectedBossElement As String
        Public Property SelectedLairA As String
        Public Property SelectedLairAElement As String
        Public Property SelectedLairB As String
        Public Property SelectedLairBElement As String
        Public Property SelectedBoons As New List(Of String)
        Public Property SelectedDistortions As New List(Of String)
        Public Property MapSeed As Integer
        Public Property GameSeed As Integer

        ' Original values from template
        Public Property OriginalMapSeed As Integer
        Public Property OriginalGameSeed As Integer
        Public Property OriginalBoss As String
        Public Property OriginalLairA As String
        Public Property OriginalLairB As String

        Public Sub New()
            _parser = New GvasParser()
            _modifier = New BinaryModifier()
        End Sub

        Public Function LoadTemplate(filePath As String) As Boolean
            Try
                _templatePath = filePath
                _templateData = File.ReadAllBytes(filePath)
                _parser.LoadFile(filePath)
                _modifier.LoadData(_templateData)
                
                ' Extract original values from Year 20
                ExtractOriginalSeeds()
                ExtractOriginalFactions()
                
                Return True
            Catch ex As Exception
                Console.WriteLine($"Error loading template: {ex.Message}")
                Return False
            End Try
        End Function
        
        Private Sub ExtractOriginalFactions()
            ' Detect what's currently in Year 20 for boss and lairs
            ' This helps with display and understanding what we're modifying
            
            ' For now, just set some defaults - the actual extraction would need
            ' more complex parsing based on the structure
            OriginalBoss = ""
            OriginalLairA = ""
            OriginalLairB = ""
        End Sub

        Private Sub ExtractOriginalSeeds()
            ' Find Year 20 section and extract MapSeed and GameSeed
            ' Year 20 is the last year entry (value = 20 = 0x14)
            ' Looking for the pattern in the last territory entry
            
            ' Find all MapSeed occurrences - the last one should be Year 20
            Dim mapSeedPositions = _parser.FindAllPatterns("MapSeed" & Chr(0) & "IntProperty")
            Dim gameSeedPositions = _parser.FindAllPatterns("GameSeed" & Chr(0) & "IntProperty")
            
            If mapSeedPositions.Count > 0 Then
                ' Get the last MapSeed (Year 20)
                Dim lastMapSeedPos = mapSeedPositions(mapSeedPositions.Count - 1)
                ' Format: MapSeed\0IntProperty\0 + 4 bytes size + 4 bytes padding + value
                Dim valueOffset = lastMapSeedPos + 8 + 1 + 11 + 1 + 4 + 4
                OriginalMapSeed = _parser.ReadInt32At(valueOffset)
                MapSeed = OriginalMapSeed
            End If
            
            If gameSeedPositions.Count > 0 Then
                Dim lastGameSeedPos = gameSeedPositions(gameSeedPositions.Count - 1)
                Dim valueOffset = lastGameSeedPos + 9 + 1 + 11 + 1 + 4 + 4
                OriginalGameSeed = _parser.ReadInt32At(valueOffset)
                GameSeed = OriginalGameSeed
            End If
        End Sub

        Public Function GenerateModifiedSave(outputPath As String) As Boolean
            Try
                ' Reload fresh template data
                _modifier.LoadData(_templateData)
                
                ' Get Year 20 property index (0-based, so index 19 for the 20th year)
                Dim year20Index = _modifier.GetYear20PropertyIndex()
                
                Console.WriteLine($"Modifying Year 20 (property index {year20Index})...")
                Console.WriteLine()
                
                ' Modify seeds (these are reliable fixed-size modifications)
                If _modifier.ModifyIntProperty("MapSeed", MapSeed, year20Index) Then
                    Console.WriteLine($"  [OK] MapSeed set to {MapSeed}")
                Else
                    Console.WriteLine($"  [WARN] Could not modify MapSeed")
                End If
                
                If _modifier.ModifyIntProperty("GameSeed", GameSeed, year20Index) Then
                    Console.WriteLine($"  [OK] GameSeed set to {GameSeed}")
                Else
                    Console.WriteLine($"  [WARN] Could not modify GameSeed")
                End If
                
                ' Note: Boss, Lair, and Element modifications require same-length paths
                ' which may not always be possible. The seeds are the most reliable edits.
                
                Console.WriteLine()
                Console.WriteLine("Note: Boss/Lair/Element changes require path length matching.")
                Console.WriteLine("      Seeds are fully supported.")
                Console.WriteLine()
                
                ' Save to output
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath))
                File.WriteAllBytes(outputPath, _modifier.Data)
                
                Return True
            Catch ex As Exception
                Console.WriteLine($"Error generating save: {ex.Message}")
                Console.WriteLine(ex.StackTrace)
                Return False
            End Try
        End Function

        Private Sub ModifyYear20()
            ' Find the Year 20 section by looking for Year=20 (0x14) value
            ' Year 20 is stored as: Year\0IntProperty\0 + size(4) + padding(4) + value(4)
            
            Dim yearPositions = _parser.FindAllPatterns("Year" & Chr(0) & "IntProperty")
            Dim year20Index = -1
            
            For i = 0 To yearPositions.Count - 1
                Dim pos = yearPositions(i)
                ' Calculate value position: marker + null + "IntProperty" + null + 4 + 4
                Dim valuePos = pos + 5 + 11 + 1 + 4 + 4
                If valuePos + 4 < _parser.RawData.Length Then
                    Dim value = _parser.ReadInt32At(valuePos)
                    If value = 20 Then
                        year20Index = i
                        Exit For
                    End If
                End If
            Next
            
            If year20Index < 0 Then
                Console.WriteLine("Warning: Could not find Year 20 section")
                Return
            End If
            
            ' Modify EvilFaction (Boss) for Year 20
            ModifyEvilFaction(year20Index)
            
            ' Modify CreatureLairA and CreatureLairB
            ModifyCreatureLairs(year20Index)
            
            ' Modify Elements for lairs
            ModifyElements(year20Index)
            
            ' Modify Seeds
            ModifySeeds(year20Index)
            
            ' Modify Strategic Points (Boons)
            ' This is complex as it's an array - for now we note it
            Console.WriteLine("Note: Strategic Points modification requires array restructuring")
            
            ' Modify Ascensions (Distortions)
            ' This is also an array
            Console.WriteLine("Note: Distortions modification requires array restructuring")
        End Sub

        Private Sub ModifyEvilFaction(yearIndex As Integer)
            If String.IsNullOrEmpty(SelectedBoss) Then Return
            
            ' Find all EvilFaction SoftObjectProperty entries
            Dim factionPositions = _parser.FindAllPatterns("EvilFaction" & Chr(0) & "SoftObjectProperty")
            
            If yearIndex < factionPositions.Count Then
                ' Get the path that needs to be modified
                Dim pos = factionPositions(yearIndex)
                
                ' The actual path follows later - need to find and replace the path string
                ' Format: EvilFaction\0SoftObjectProperty\0 + size + padding + path_length + path
                
                ' Find the actual path strings for each boss type
                Dim currentPaths = New String() {
                    "PDA_EvilFaction_Zombi",
                    "PDA_EvilFaction_Necro", 
                    "PDA_EvilFaction_Vampire"
                }
                
                Dim targetPath = Path.GetFileName(SelectedBoss).Replace("/", "")
                Dim targetName = targetPath.Split("/"c).Last()
                
                Console.WriteLine($"Setting boss to: {targetName}")
                
                ' For same-length replacements, we can do direct byte replacement
                ' The boss paths are all similar length, so this should work
            End If
        End Sub

        Private Sub ModifyCreatureLairs(yearIndex As Integer)
            ' Similar to boss modification
            If Not String.IsNullOrEmpty(SelectedLairA) Then
                Console.WriteLine($"Setting Lair A to: {Path.GetFileName(SelectedLairA)}")
            End If
            If Not String.IsNullOrEmpty(SelectedLairB) Then
                Console.WriteLine($"Setting Lair B to: {Path.GetFileName(SelectedLairB)}")
            End If
        End Sub

        Private Sub ModifyElements(yearIndex As Integer)
            ' Modify the element tags for each lair
            ' Elements are stored as NameProperty with tag like "Damage.Elemental.Fire"
            
            If Not String.IsNullOrEmpty(SelectedBossElement) Then
                Console.WriteLine($"Setting Boss element to: {SelectedBossElement}")
            End If
            If Not String.IsNullOrEmpty(SelectedLairAElement) Then
                Console.WriteLine($"Setting Lair A element to: {SelectedLairAElement}")
            End If
            If Not String.IsNullOrEmpty(SelectedLairBElement) Then
                Console.WriteLine($"Setting Lair B element to: {SelectedLairBElement}")
            End If
        End Sub

        Private Sub ModifySeeds(yearIndex As Integer)
            ' Find and modify MapSeed and GameSeed for Year 20
            Dim mapSeedPositions = _parser.FindAllPatterns("MapSeed" & Chr(0) & "IntProperty")
            Dim gameSeedPositions = _parser.FindAllPatterns("GameSeed" & Chr(0) & "IntProperty")
            
            If yearIndex < mapSeedPositions.Count Then
                Dim pos = mapSeedPositions(yearIndex)
                Dim valuePos = pos + 8 + 1 + 11 + 1 + 4 + 4
                _parser.WriteInt32At(valuePos, MapSeed)
                Console.WriteLine($"Set MapSeed to: {MapSeed}")
            End If
            
            If yearIndex < gameSeedPositions.Count Then
                Dim pos = gameSeedPositions(yearIndex)
                Dim valuePos = pos + 9 + 1 + 11 + 1 + 4 + 4
                _parser.WriteInt32At(valuePos, GameSeed)
                Console.WriteLine($"Set GameSeed to: {GameSeed}")
            End If
        End Sub

        ' Validate no duplicates in selections
        Public Function ValidateSelections() As List(Of String)
            Dim errors As New List(Of String)
            
            ' Check lair duplicates
            If SelectedLairA = SelectedLairB AndAlso Not String.IsNullOrEmpty(SelectedLairA) Then
                errors.Add("Creature Lair A and B cannot be the same")
            End If
            
            ' Check boon duplicates
            Dim boonSet As New HashSet(Of String)
            For Each boon In SelectedBoons
                If Not boonSet.Add(boon) Then
                    errors.Add($"Duplicate boon selected: {boon}")
                End If
            Next
            
            ' Check distortion duplicates
            Dim distortionSet As New HashSet(Of String)
            For Each dist In SelectedDistortions
                If Not distortionSet.Add(dist) Then
                    errors.Add($"Duplicate distortion selected: {dist}")
                End If
            Next
            
            ' Check counts
            If SelectedBoons.Count <> 6 Then
                errors.Add($"Must select exactly 6 boons (currently {SelectedBoons.Count})")
            End If
            
            If SelectedDistortions.Count <> 19 Then
                errors.Add($"Must select exactly 19 distortions (currently {SelectedDistortions.Count})")
            End If
            
            Return errors
        End Function
    End Class
End Namespace
