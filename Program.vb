Imports System.IO

Namespace EverSiegeSaveEditor
    Module Program
        Private _editor As SaveEditor
        Private _outputFolder As String

        Sub Main(args As String())
            Console.Title = "EverSiege Save Editor - Age 20 Customizer"
            Console.ForegroundColor = ConsoleColor.Cyan
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗")
            Console.WriteLine("║         EVERSIEGE SAVE EDITOR - Age 20 Customizer            ║")
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝")
            Console.ResetColor()
            Console.WriteLine()

            _editor = New SaveEditor()
            _outputFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Outputted Save Files")
            Directory.CreateDirectory(_outputFolder)

            ' Load template save file
            If Not LoadTemplateSave() Then
                Console.WriteLine("Press any key to exit...")
                Console.ReadKey()
                Return
            End If

            ' Main menu loop
            Dim running = True
            While running
                ShowMainMenu()
                Dim choice = Console.ReadLine()?.Trim()
                
                Select Case choice
                    Case "1" : SelectBoss()
                    Case "2" : SelectCreatureLairs()
                    Case "3" : SelectElements()
                    Case "4" : SelectBoons()
                    Case "5" : SelectDistortions()
                    Case "6" : EditSeeds()
                    Case "7" : ShowCurrentSelections()
                    Case "8" : GenerateSave()
                    Case "9", "q", "Q" : running = False
                    Case Else
                        Console.WriteLine("Invalid option. Press any key to continue...")
                        Console.ReadKey()
                End Select
            End While
        End Sub

        Private Function LoadTemplateSave() As Boolean
            Console.WriteLine("Please enter the path to your Campaign.sav file:")
            Console.WriteLine("(You can drag and drop the file into this window)")
            Console.WriteLine()
            
            Dim path = Console.ReadLine()?.Trim().Trim(""""c)
            
            If String.IsNullOrEmpty(path) OrElse Not File.Exists(path) Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("File not found!")
                Console.ResetColor()
                Return False
            End If
            
            Console.WriteLine("Loading save file...")
            If _editor.LoadTemplate(path) Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine("Save file loaded successfully!")
                Console.WriteLine($"Original MapSeed: {_editor.OriginalMapSeed}")
                Console.WriteLine($"Original GameSeed: {_editor.OriginalGameSeed}")
                Console.ResetColor()
                Console.WriteLine()
                Console.WriteLine("Press any key to continue...")
                Console.ReadKey()
                Return True
            End If
            Return False
        End Function

        Private Sub ShowMainMenu()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Cyan
            Console.WriteLine("═══════════════════ MAIN MENU ═══════════════════")
            Console.ResetColor()
            Console.WriteLine()
            Console.WriteLine("  1. Select Boss (Evil Faction)")
            Console.WriteLine("  2. Select Creature Lairs (Enemy Factions)")
            Console.WriteLine("  3. Select Elements for Foes")
            Console.WriteLine("  4. Select Boons (Strategic Points) [6 required]")
            Console.WriteLine("  5. Select Distortions (Ascensions) [19 required]")
            Console.WriteLine("  6. Edit Seeds (Map & Game)")
            Console.WriteLine("  7. Show Current Selections")
            Console.WriteLine("  8. Generate Modified Save File")
            Console.WriteLine("  9. Exit")
            Console.WriteLine()
            Console.Write("Enter choice: ")
        End Sub

        Private Sub SelectBoss()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("═══════════════ SELECT BOSS ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            
            Dim options = GameData.EvilFactions.Keys.ToList()
            For i = 0 To options.Count - 1
                Dim marker = If(_editor.SelectedBoss = GameData.EvilFactions(options(i)), " [SELECTED]", "")
                Console.WriteLine($"  {i + 1}. {options(i)}{marker}")
            Next
            Console.WriteLine()
            Console.Write("Enter choice (or 0 to go back): ")
            
            Dim input = Console.ReadLine()?.Trim()
            Dim choice As Integer
            If Integer.TryParse(input, choice) AndAlso choice > 0 AndAlso choice <= options.Count Then
                _editor.SelectedBoss = GameData.EvilFactions(options(choice - 1))
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine($"Selected: {options(choice - 1)}")
                Console.ResetColor()
                Threading.Thread.Sleep(1000)
            End If
        End Sub

        Private Sub SelectCreatureLairs()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("═══════════════ SELECT CREATURE LAIRS ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            
            Dim options = GameData.CreatureLairs.Keys.ToList()
            
            ' Select Lair A
            Console.WriteLine("LAIR A (First Enemy Faction):")
            For i = 0 To options.Count - 1
                Dim marker = If(_editor.SelectedLairA = GameData.CreatureLairs(options(i)), " [SELECTED]", "")
                Console.WriteLine($"  {i + 1}. {options(i)}{marker}")
            Next
            Console.WriteLine()
            Console.Write("Enter choice for Lair A: ")
            
            Dim inputA = Console.ReadLine()?.Trim()
            Dim choiceA As Integer
            If Integer.TryParse(inputA, choiceA) AndAlso choiceA > 0 AndAlso choiceA <= options.Count Then
                _editor.SelectedLairA = GameData.CreatureLairs(options(choiceA - 1))
                Console.WriteLine($"Lair A: {options(choiceA - 1)}")
            End If
            
            Console.WriteLine()
            
            ' Select Lair B
            Console.WriteLine("LAIR B (Second Enemy Faction):")
            For i = 0 To options.Count - 1
                Dim disabled = If(GameData.CreatureLairs(options(i)) = _editor.SelectedLairA, " [ALREADY SELECTED AS LAIR A]", "")
                Dim marker = If(_editor.SelectedLairB = GameData.CreatureLairs(options(i)), " [SELECTED]", "")
                Console.WriteLine($"  {i + 1}. {options(i)}{marker}{disabled}")
            Next
            Console.WriteLine()
            Console.Write("Enter choice for Lair B: ")
            
            Dim inputB = Console.ReadLine()?.Trim()
            Dim choiceB As Integer
            If Integer.TryParse(inputB, choiceB) AndAlso choiceB > 0 AndAlso choiceB <= options.Count Then
                Dim selectedPath = GameData.CreatureLairs(options(choiceB - 1))
                If selectedPath <> _editor.SelectedLairA Then
                    _editor.SelectedLairB = selectedPath
                    Console.ForegroundColor = ConsoleColor.Green
                    Console.WriteLine($"Lair B: {options(choiceB - 1)}")
                    Console.ResetColor()
                Else
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine("Cannot select the same lair twice!")
                    Console.ResetColor()
                End If
            End If
            
            Threading.Thread.Sleep(1500)
        End Sub

        Private Sub SelectElements()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("═══════════════ SELECT ELEMENTS ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            Console.WriteLine("Each foe can have an elemental affinity.")
            Console.WriteLine()
            
            Dim elements = GameData.Elements.Keys.ToList()
            
            ' Boss Element
            Console.WriteLine("BOSS ELEMENT:")
            ShowElementOptions(elements, _editor.SelectedBossElement)
            Console.Write("Enter choice: ")
            Dim bossChoice = GetElementChoice(elements)
            If bossChoice IsNot Nothing Then _editor.SelectedBossElement = bossChoice
            
            Console.WriteLine()
            
            ' Lair A Element
            Console.WriteLine("LAIR A ELEMENT:")
            ShowElementOptions(elements, _editor.SelectedLairAElement)
            Console.Write("Enter choice: ")
            Dim lairAChoice = GetElementChoice(elements)
            If lairAChoice IsNot Nothing Then _editor.SelectedLairAElement = lairAChoice
            
            Console.WriteLine()
            
            ' Lair B Element
            Console.WriteLine("LAIR B ELEMENT:")
            ShowElementOptions(elements, _editor.SelectedLairBElement)
            Console.Write("Enter choice: ")
            Dim lairBChoice = GetElementChoice(elements)
            If lairBChoice IsNot Nothing Then _editor.SelectedLairBElement = lairBChoice
            
            Console.ForegroundColor = ConsoleColor.Green
            Console.WriteLine("Elements updated!")
            Console.ResetColor()
            Threading.Thread.Sleep(1000)
        End Sub

        Private Sub ShowElementOptions(elements As List(Of String), currentSelection As String)
            For i = 0 To elements.Count - 1
                Dim marker = If(currentSelection = GameData.Elements(elements(i)), " [SELECTED]", "")
                Console.WriteLine($"  {i + 1}. {elements(i)}{marker}")
            Next
        End Sub

        Private Function GetElementChoice(elements As List(Of String)) As String
            Dim input = Console.ReadLine()?.Trim()
            Dim choice As Integer
            If Integer.TryParse(input, choice) AndAlso choice > 0 AndAlso choice <= elements.Count Then
                Return GameData.Elements(elements(choice - 1))
            End If
            Return Nothing
        End Function

        Private Sub SelectBoons()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("═══════════════ SELECT BOONS (6 Required) ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            Console.WriteLine($"Currently selected: {_editor.SelectedBoons.Count}/6")
            Console.WriteLine()
            
            Dim options = GameData.StrategicPoints.Keys.ToList()
            
            For i = 0 To options.Count - 1
                Dim path = GameData.StrategicPoints(options(i))
                Dim isSelected = _editor.SelectedBoons.Contains(path)
                Dim marker = If(isSelected, " [SELECTED]", "")
                Console.ForegroundColor = If(isSelected, ConsoleColor.Green, ConsoleColor.White)
                Console.WriteLine($"  {i + 1,2}. {options(i)}{marker}")
            Next
            Console.ResetColor()
            
            Console.WriteLine()
            Console.WriteLine("Enter numbers separated by commas (e.g., 1,3,5,7,9,11)")
            Console.WriteLine("Or enter 'c' to clear selections, 'b' to go back")
            Console.Write("Choice: ")
            
            Dim input = Console.ReadLine()?.Trim()
            
            If input?.ToLower() = "c" Then
                _editor.SelectedBoons.Clear()
                Console.WriteLine("Selections cleared.")
            ElseIf input?.ToLower() = "b" Then
                Return
            Else
                ' Parse comma-separated numbers
                Dim parts = input?.Split(","c)
                If parts IsNot Nothing Then
                    _editor.SelectedBoons.Clear()
                    For Each part In parts
                        Dim num As Integer
                        If Integer.TryParse(part.Trim(), num) AndAlso num > 0 AndAlso num <= options.Count Then
                            Dim path = GameData.StrategicPoints(options(num - 1))
                            If Not _editor.SelectedBoons.Contains(path) Then
                                _editor.SelectedBoons.Add(path)
                            End If
                        End If
                    Next
                    Console.ForegroundColor = ConsoleColor.Green
                    Console.WriteLine($"Selected {_editor.SelectedBoons.Count} boons")
                    Console.ResetColor()
                End If
            End If
            
            Threading.Thread.Sleep(1500)
        End Sub

        Private Sub SelectDistortions()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("═══════════════ SELECT DISTORTIONS (19 Required) ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            Console.WriteLine($"Currently selected: {_editor.SelectedDistortions.Count}/19")
            Console.WriteLine()
            
            Dim options = GameData.Distortions.Keys.ToList()
            
            For i = 0 To options.Count - 1
                Dim path = GameData.Distortions(options(i))
                Dim isSelected = _editor.SelectedDistortions.Contains(path)
                Dim marker = If(isSelected, " [SELECTED]", "")
                Console.ForegroundColor = If(isSelected, ConsoleColor.Green, ConsoleColor.White)
                Console.WriteLine($"  {i + 1,2}. {options(i)}{marker}")
            Next
            Console.ResetColor()
            
            Console.WriteLine()
            Console.WriteLine("Enter numbers separated by commas (e.g., 1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19)")
            Console.WriteLine("Or enter 'a' to select all, 'c' to clear, 'b' to go back")
            Console.Write("Choice: ")
            
            Dim input = Console.ReadLine()?.Trim()
            
            If input?.ToLower() = "a" Then
                _editor.SelectedDistortions.Clear()
                For i = 0 To Math.Min(18, options.Count - 1)
                    _editor.SelectedDistortions.Add(GameData.Distortions(options(i)))
                Next
                Console.WriteLine("Selected first 19 distortions.")
            ElseIf input?.ToLower() = "c" Then
                _editor.SelectedDistortions.Clear()
                Console.WriteLine("Selections cleared.")
            ElseIf input?.ToLower() = "b" Then
                Return
            Else
                Dim parts = input?.Split(","c)
                If parts IsNot Nothing Then
                    _editor.SelectedDistortions.Clear()
                    For Each part In parts
                        Dim num As Integer
                        If Integer.TryParse(part.Trim(), num) AndAlso num > 0 AndAlso num <= options.Count Then
                            Dim path = GameData.Distortions(options(num - 1))
                            If Not _editor.SelectedDistortions.Contains(path) Then
                                _editor.SelectedDistortions.Add(path)
                            End If
                        End If
                    Next
                    Console.ForegroundColor = ConsoleColor.Green
                    Console.WriteLine($"Selected {_editor.SelectedDistortions.Count} distortions")
                    Console.ResetColor()
                End If
            End If
            
            Threading.Thread.Sleep(1500)
        End Sub

        Private Sub EditSeeds()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("═══════════════ EDIT SEEDS ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            Console.WriteLine($"Current MapSeed:  {_editor.MapSeed} (Original: {_editor.OriginalMapSeed})")
            Console.WriteLine($"Current GameSeed: {_editor.GameSeed} (Original: {_editor.OriginalGameSeed})")
            Console.WriteLine()
            
            Console.Write("Enter new MapSeed (or press Enter to keep current): ")
            Dim mapInput = Console.ReadLine()?.Trim()
            If Not String.IsNullOrEmpty(mapInput) Then
                Dim newSeed As Integer
                If Integer.TryParse(mapInput, newSeed) Then
                    _editor.MapSeed = newSeed
                End If
            End If
            
            Console.Write("Enter new GameSeed (or press Enter to keep current): ")
            Dim gameInput = Console.ReadLine()?.Trim()
            If Not String.IsNullOrEmpty(gameInput) Then
                Dim newSeed As Integer
                If Integer.TryParse(gameInput, newSeed) Then
                    _editor.GameSeed = newSeed
                End If
            End If
            
            Console.ForegroundColor = ConsoleColor.Green
            Console.WriteLine($"Seeds updated: Map={_editor.MapSeed}, Game={_editor.GameSeed}")
            Console.ResetColor()
            Threading.Thread.Sleep(1500)
        End Sub

        Private Sub ShowCurrentSelections()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Cyan
            Console.WriteLine("═══════════════ CURRENT SELECTIONS ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            
            ' Boss
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("BOSS:")
            Console.ResetColor()
            Dim bossName = GameData.EvilFactions.FirstOrDefault(Function(x) x.Value = _editor.SelectedBoss).Key
            Console.WriteLine($"  {If(String.IsNullOrEmpty(bossName), "[Not Selected]", bossName)}")
            Console.WriteLine($"  Element: {GetElementName(_editor.SelectedBossElement)}")
            Console.WriteLine()
            
            ' Lairs
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("CREATURE LAIRS:")
            Console.ResetColor()
            Dim lairAName = GameData.CreatureLairs.FirstOrDefault(Function(x) x.Value = _editor.SelectedLairA).Key
            Dim lairBName = GameData.CreatureLairs.FirstOrDefault(Function(x) x.Value = _editor.SelectedLairB).Key
            Console.WriteLine($"  Lair A: {If(String.IsNullOrEmpty(lairAName), "[Not Selected]", lairAName)}")
            Console.WriteLine($"    Element: {GetElementName(_editor.SelectedLairAElement)}")
            Console.WriteLine($"  Lair B: {If(String.IsNullOrEmpty(lairBName), "[Not Selected]", lairBName)}")
            Console.WriteLine($"    Element: {GetElementName(_editor.SelectedLairBElement)}")
            Console.WriteLine()
            
            ' Boons
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine($"BOONS ({_editor.SelectedBoons.Count}/6):")
            Console.ResetColor()
            For Each boon In _editor.SelectedBoons
                Dim name = GameData.StrategicPoints.FirstOrDefault(Function(x) x.Value = boon).Key
                Console.WriteLine($"  - {name}")
            Next
            Console.WriteLine()
            
            ' Distortions
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine($"DISTORTIONS ({_editor.SelectedDistortions.Count}/19):")
            Console.ResetColor()
            For Each dist In _editor.SelectedDistortions
                Dim name = GameData.Distortions.FirstOrDefault(Function(x) x.Value = dist).Key
                Console.WriteLine($"  - {name}")
            Next
            Console.WriteLine()
            
            ' Seeds
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("SEEDS:")
            Console.ResetColor()
            Console.WriteLine($"  MapSeed:  {_editor.MapSeed}")
            Console.WriteLine($"  GameSeed: {_editor.GameSeed}")
            Console.WriteLine()
            
            Console.WriteLine("Press any key to continue...")
            Console.ReadKey()
        End Sub

        Private Function GetElementName(elementPath As String) As String
            If String.IsNullOrEmpty(elementPath) Then Return "[Not Selected]"
            Dim name = GameData.Elements.FirstOrDefault(Function(x) x.Value = elementPath).Key
            Return If(String.IsNullOrEmpty(name), elementPath, name)
        End Function

        Private Sub GenerateSave()
            Console.Clear()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("═══════════════ GENERATE SAVE ═══════════════")
            Console.ResetColor()
            Console.WriteLine()
            
            ' Validate
            Dim errors = _editor.ValidateSelections()
            If errors.Count > 0 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("Validation errors:")
                For Each errorMsg In errors
                    Console.WriteLine($"  - {errorMsg}")
                Next
                Console.ResetColor()
                Console.WriteLine()
                Console.WriteLine("Press any key to continue...")
                Console.ReadKey()
                Return
            End If
            
            ' Generate filename with timestamp
            Dim timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim outputPath = Path.Combine(_outputFolder, $"Campaign_{timestamp}.sav")
            
            Console.WriteLine($"Generating save file...")
            Console.WriteLine($"Output: {outputPath}")
            Console.WriteLine()
            
            If _editor.GenerateModifiedSave(outputPath) Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine("Save file generated successfully!")
                Console.WriteLine()
                Console.WriteLine($"File saved to: {outputPath}")
                Console.WriteLine()
                Console.WriteLine("To use this save:")
                Console.WriteLine("1. Close EverSiege if running")
                Console.WriteLine("2. Navigate to your save folder")
                Console.WriteLine("3. Backup your current Campaign.sav")
                Console.WriteLine("4. Copy the generated file and rename to Campaign.sav")
                Console.ResetColor()
            Else
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("Failed to generate save file!")
                Console.ResetColor()
            End If
            
            Console.WriteLine()
            Console.WriteLine("Press any key to continue...")
            Console.ReadKey()
        End Sub
    End Module
End Namespace
