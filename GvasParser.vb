Imports System.IO
Imports System.Text

Namespace EverSiegeSaveEditor
    Public Class GvasParser
        Private _data As Byte()
        Private _position As Integer

        Public Property RawData As Byte()
            Get
                Return _data
            End Get
            Set(value As Byte())
                _data = value
            End Set
        End Property

        Public Sub LoadFile(filePath As String)
            _data = File.ReadAllBytes(filePath)
            _position = 0
        End Sub

        Public Sub SaveFile(filePath As String)
            File.WriteAllBytes(filePath, _data)
        End Sub

        ' Find a string pattern in the binary data and return its position
        Public Function FindPattern(pattern As String) As Integer
            Dim patternBytes = Encoding.ASCII.GetBytes(pattern)
            For i = 0 To _data.Length - patternBytes.Length - 1
                Dim found = True
                For j = 0 To patternBytes.Length - 1
                    If _data(i + j) <> patternBytes(j) Then
                        found = False
                        Exit For
                    End If
                Next
                If found Then Return i
            Next
            Return -1
        End Function

        ' Find all occurrences of a pattern
        Public Function FindAllPatterns(pattern As String) As List(Of Integer)
            Dim results As New List(Of Integer)
            Dim patternBytes = Encoding.ASCII.GetBytes(pattern)
            For i = 0 To _data.Length - patternBytes.Length - 1
                Dim found = True
                For j = 0 To patternBytes.Length - 1
                    If _data(i + j) <> patternBytes(j) Then
                        found = False
                        Exit For
                    End If
                Next
                If found Then results.Add(i)
            Next
            Return results
        End Function

        ' Find the Nth occurrence of a pattern (1-based)
        Public Function FindNthPattern(pattern As String, n As Integer) As Integer
            Dim all = FindAllPatterns(pattern)
            If n > 0 AndAlso n <= all.Count Then
                Return all(n - 1)
            End If
            Return -1
        End Function

        ' Read Int32 at position
        Public Function ReadInt32At(position As Integer) As Integer
            Return BitConverter.ToInt32(_data, position)
        End Function

        ' Write Int32 at position
        Public Sub WriteInt32At(position As Integer, value As Integer)
            Dim bytes = BitConverter.GetBytes(value)
            Array.Copy(bytes, 0, _data, position, 4)
        End Sub

        ' Read Float at position
        Public Function ReadFloatAt(position As Integer) As Single
            Return BitConverter.ToSingle(_data, position)
        End Function

        ' Write Float at position
        Public Sub WriteFloatAt(position As Integer, value As Single)
            Dim bytes = BitConverter.GetBytes(value)
            Array.Copy(bytes, 0, _data, position, 4)
        End Sub

        ' Read a length-prefixed string at position (UE4 format: 4-byte length + string + null)
        Public Function ReadStringAt(position As Integer, ByRef bytesRead As Integer) As String
            Dim length = BitConverter.ToInt32(_data, position)
            If length <= 0 OrElse length > 1000 Then
                bytesRead = 4
                Return ""
            End If
            Dim str = Encoding.ASCII.GetString(_data, position + 4, length - 1)
            bytesRead = 4 + length
            Return str
        End Function

        ' Find position after a marker string where an Int32 value is stored
        Public Function FindInt32AfterMarker(marker As String, offset As Integer) As Integer
            Dim pos = FindPattern(marker)
            If pos >= 0 Then
                Return pos + marker.Length + offset
            End If
            Return -1
        End Function

        ' Get the position of Year 20's data section (last CampaignTerritoryProposal)
        Public Function FindYear20Section() As Integer
            ' Find all "Year" markers and get the last one with value 20 (0x14)
            ' Year 20 is stored as IntProperty with value 20
            Dim yearMarkers = FindAllPatterns("Year" & Chr(0) & "IntProperty")
            
            ' The last entry in CampaignTerritoriesSave should be Year 20
            ' We look for Year values of 20 (0x14 00 00 00)
            For i = yearMarkers.Count - 1 To 0 Step -1
                Dim pos = yearMarkers(i)
                ' After "Year\0IntProperty\0" there's length info, then the value
                ' Format: Year(4) + \0(1) + IntProperty(11) + \0(1) + 4bytes + 4bytes + value(4)
                Dim valuePos = pos + 4 + 1 + 11 + 1 + 4 + 4
                If valuePos + 4 < _data.Length Then
                    Dim yearValue = ReadInt32At(valuePos)
                    If yearValue = 20 Then
                        Return pos
                    End If
                End If
            Next
            Return -1
        End Function

        ' Find a specific property within a range
        Public Function FindPropertyInRange(propertyName As String, startPos As Integer, endPos As Integer) As Integer
            Dim pattern = propertyName & Chr(0)
            Dim patternBytes = Encoding.ASCII.GetBytes(pattern)
            For i = startPos To Math.Min(endPos, _data.Length - patternBytes.Length) - 1
                Dim found = True
                For j = 0 To patternBytes.Length - 1
                    If _data(i + j) <> patternBytes(j) Then
                        found = False
                        Exit For
                    End If
                Next
                If found Then Return i
            Next
            Return -1
        End Function

        ' Replace a SoftObjectProperty path string
        Public Function ReplaceSoftObjectPath(searchPath As String, replacePath As String, occurrenceIndex As Integer) As Boolean
            ' Find all occurrences of the search path
            Dim positions = FindAllPatterns(searchPath)
            If occurrenceIndex < 0 OrElse occurrenceIndex >= positions.Count Then
                Return False
            End If

            Dim pos = positions(occurrenceIndex)
            
            ' Paths in UE4 saves have a specific format
            ' We need to replace the exact string while maintaining structure
            If searchPath.Length = replacePath.Length Then
                ' Same length - simple replacement
                Dim replaceBytes = Encoding.ASCII.GetBytes(replacePath)
                Array.Copy(replaceBytes, 0, _data, pos, replaceBytes.Length)
                Return True
            Else
                ' Different lengths require more complex handling
                ' For now, we'll pad shorter paths or truncate
                Console.WriteLine($"Warning: Path length mismatch. Search: {searchPath.Length}, Replace: {replacePath.Length}")
                Return False
            End If
        End Function

        ' Replace a NameProperty value (like element tags)
        Public Function ReplaceNameProperty(searchName As String, replaceName As String, occurrenceIndex As Integer) As Boolean
            Dim positions = FindAllPatterns(searchName)
            If occurrenceIndex < 0 OrElse occurrenceIndex >= positions.Count Then
                Return False
            End If

            If searchName.Length = replaceName.Length Then
                Dim pos = positions(occurrenceIndex)
                Dim replaceBytes = Encoding.ASCII.GetBytes(replaceName)
                Array.Copy(replaceBytes, 0, _data, pos, replaceBytes.Length)
                Return True
            End If
            Return False
        End Function

        ' Get byte array segment
        Public Function GetSegment(start As Integer, length As Integer) As Byte()
            Dim segment(length - 1) As Byte
            Array.Copy(_data, start, segment, 0, length)
            Return segment
        End Function

        ' Find the end of Year 20 section (start of next Year or end of array)
        Public Function FindYear20EndSection(year20Start As Integer) As Integer
            ' Look for "None" marker that ends the territory section, or next "Year" marker
            Dim pos = year20Start + 100 ' Skip past the Year property itself
            While pos < _data.Length - 4
                ' Check for "None" + null that marks end of struct
                If _data(pos) = Asc("N") AndAlso _data(pos + 1) = Asc("o") AndAlso
                   _data(pos + 2) = Asc("n") AndAlso _data(pos + 3) = Asc("e") AndAlso
                   _data(pos + 4) = 0 Then
                    ' This might be the end marker, but we need the final one for this year
                    ' Continue to find the right one
                End If
                pos += 1
            End While
            Return _data.Length
        End Function

        ' Debug: Print hex dump around a position
        Public Sub PrintHexDump(position As Integer, length As Integer)
            Console.WriteLine($"Hex dump at position {position}:")
            For i = 0 To length - 1
                If position + i < _data.Length Then
                    Console.Write($"{_data(position + i):X2} ")
                    If (i + 1) Mod 16 = 0 Then Console.WriteLine()
                End If
            Next
            Console.WriteLine()
        End Sub

        ' Count occurrences of a pattern
        Public Function CountPatterns(pattern As String) As Integer
            Return FindAllPatterns(pattern).Count
        End Function
    End Class
End Namespace
