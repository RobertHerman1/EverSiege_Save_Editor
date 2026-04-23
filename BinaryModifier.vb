Imports System.IO
Imports System.Text

Namespace EverSiegeSaveEditor
    ''' <summary>
    ''' Handles precise binary modifications for GVAS save files
    ''' </summary>
    Public Class BinaryModifier
        Private _data As List(Of Byte)
        
        Public ReadOnly Property Data As Byte()
            Get
                Return _data.ToArray()
            End Get
        End Property

        Public Sub LoadData(bytes As Byte())
            _data = New List(Of Byte)(bytes)
        End Sub

        ''' <summary>
        ''' Find the start position of Year 20's territory data
        ''' Year values: 423 for legend, then descending (counting down from 423)
        ''' Year 20 appears to use value 20 (0x14)
        ''' </summary>
        Public Function FindYear20TerritoryStart() As Integer
            ' Find all Year IntProperty markers
            Dim yearPattern = Encoding.ASCII.GetBytes("Year" & Chr(0) & "IntProperty" & Chr(0))
            Dim positions = FindAllPatterns(yearPattern)
            
            ' Year 20 is the 20th entry (last in the standard 20-year campaign)
            ' The value after the property header should be 20
            For Each pos In positions
                ' IntProperty format: name\0IntProperty\0 + size(4) + index(4) + value(4)
                ' After "Year\0IntProperty\0" we have: size(4 bytes) + padding(4 bytes) + value
                Dim valuePos = pos + yearPattern.Length + 4 + 4
                If valuePos + 4 <= _data.Count Then
                    Dim value = BitConverter.ToInt32(_data.ToArray(), valuePos)
                    If value = 20 Then
                        Return pos
                    End If
                End If
            Next
            Return -1
        End Function

        ''' <summary>
        ''' Find the Nth occurrence of a SoftObjectProperty and replace its path
        ''' </summary>
        Public Function ReplaceSoftObjectPropertyPath(propertyName As String, newPath As String, 
                                                       assetName As String, nthOccurrence As Integer) As Boolean
            ' Find all occurrences of this property
            Dim pattern = Encoding.ASCII.GetBytes(propertyName & Chr(0) & "SoftObjectProperty" & Chr(0))
            Dim positions = FindAllPatterns(pattern)
            
            If nthOccurrence < 0 OrElse nthOccurrence >= positions.Count Then
                Return False
            End If
            
            Dim propStart = positions(nthOccurrence)
            
            ' SoftObjectProperty structure:
            ' PropertyName\0 + SoftObjectProperty\0 + Size(4) + Index(4) + PathString + AssetName
            ' PathString format: Length(4) + String + \0
            ' AssetName format: Length(4) + String + \0
            
            Dim headerEnd = propStart + pattern.Length + 4 + 4 ' Skip to path length
            
            ' Read current path length
            Dim currentPathLength = BitConverter.ToInt32(_data.ToArray(), headerEnd)
            
            ' The path includes null terminator in the length count
            Dim currentPathEnd = headerEnd + 4 + currentPathLength
            
            ' Read current asset name length (follows immediately after path)
            Dim currentAssetLength = BitConverter.ToInt32(_data.ToArray(), currentPathEnd)
            Dim currentAssetEnd = currentPathEnd + 4 + currentAssetLength
            
            ' Calculate size difference
            Dim newPathBytes = Encoding.ASCII.GetBytes(newPath & Chr(0))
            Dim newAssetBytes = Encoding.ASCII.GetBytes(assetName & Chr(0))
            
            Dim newPathLength = newPathBytes.Length
            Dim newAssetLength = newAssetBytes.Length
            
            Dim oldTotalSize = (currentPathEnd - headerEnd) + (currentAssetEnd - currentPathEnd)
            Dim newTotalSize = 4 + newPathLength + 4 + newAssetLength
            
            ' Update the size field in property header
            Dim sizePos = propStart + pattern.Length - 1 ' Position of size field
            
            If oldTotalSize = newTotalSize Then
                ' Same size - simple in-place replacement
                ' Write new path length
                Dim pathLenBytes = BitConverter.GetBytes(newPathLength)
                For i = 0 To 3
                    _data(headerEnd + i) = pathLenBytes(i)
                Next
                
                ' Write new path
                For i = 0 To newPathBytes.Length - 1
                    _data(headerEnd + 4 + i) = newPathBytes(i)
                Next
                
                ' Write new asset length
                Dim assetLenBytes = BitConverter.GetBytes(newAssetLength)
                Dim assetLenPos = headerEnd + 4 + newPathLength
                For i = 0 To 3
                    _data(assetLenPos + i) = assetLenBytes(i)
                Next
                
                ' Write new asset name
                For i = 0 To newAssetBytes.Length - 1
                    _data(assetLenPos + 4 + i) = newAssetBytes(i)
                Next
                
                Return True
            Else
                ' Different sizes - need to resize the array
                Console.WriteLine($"Warning: Path size mismatch. Old: {oldTotalSize}, New: {newTotalSize}")
                Console.WriteLine("Variable-length replacement not yet implemented")
                Return False
            End If
        End Function

        ''' <summary>
        ''' Replace a NameProperty value (used for element tags)
        ''' </summary>
        Public Function ReplaceNamePropertyValue(searchValue As String, newValue As String, 
                                                  nthOccurrence As Integer) As Boolean
            If searchValue.Length <> newValue.Length Then
                Console.WriteLine($"Warning: Name length mismatch. Search: {searchValue.Length}, New: {newValue.Length}")
                Return False
            End If
            
            Dim searchBytes = Encoding.ASCII.GetBytes(searchValue)
            Dim positions = FindAllPatterns(searchBytes)
            
            If nthOccurrence < 0 OrElse nthOccurrence >= positions.Count Then
                Return False
            End If
            
            Dim pos = positions(nthOccurrence)
            Dim newBytes = Encoding.ASCII.GetBytes(newValue)
            
            For i = 0 To newBytes.Length - 1
                _data(pos + i) = newBytes(i)
            Next
            
            Return True
        End Function

        ''' <summary>
        ''' Modify an IntProperty value at the Nth occurrence
        ''' </summary>
        Public Function ModifyIntProperty(propertyName As String, newValue As Integer, 
                                          nthOccurrence As Integer) As Boolean
            Dim pattern = Encoding.ASCII.GetBytes(propertyName & Chr(0) & "IntProperty" & Chr(0))
            Dim positions = FindAllPatterns(pattern)
            
            If nthOccurrence < 0 OrElse nthOccurrence >= positions.Count Then
                Return False
            End If
            
            ' IntProperty: Name\0IntProperty\0 + Size(4) + Index(4) + Value(4)
            Dim valuePos = positions(nthOccurrence) + pattern.Length + 4 + 4
            
            If valuePos + 4 > _data.Count Then
                Return False
            End If
            
            Dim valueBytes = BitConverter.GetBytes(newValue)
            For i = 0 To 3
                _data(valuePos + i) = valueBytes(i)
            Next
            
            Return True
        End Function

        ''' <summary>
        ''' Find all positions of a byte pattern
        ''' </summary>
        Private Function FindAllPatterns(pattern As Byte()) As List(Of Integer)
            Dim results As New List(Of Integer)
            
            For i = 0 To _data.Count - pattern.Length
                Dim found = True
                For j = 0 To pattern.Length - 1
                    If _data(i + j) <> pattern(j) Then
                        found = False
                        Exit For
                    End If
                Next
                If found Then
                    results.Add(i)
                End If
            Next
            
            Return results
        End Function

        ''' <summary>
        ''' Get occurrence index for Year 20's properties
        ''' Since Year 20 is the 20th entry, its properties are the 20th occurrence (index 19)
        ''' </summary>
        Public Function GetYear20PropertyIndex() As Integer
            Return 19 ' 0-based index for the 20th entry
        End Function

        ''' <summary>
        ''' Debug: Dump hex around a pattern
        ''' </summary>
        Public Sub DumpHexAroundPattern(pattern As String, occurrence As Integer, before As Integer, after As Integer)
            Dim patternBytes = Encoding.ASCII.GetBytes(pattern)
            Dim positions = FindAllPatterns(patternBytes)
            
            If occurrence < 0 OrElse occurrence >= positions.Count Then
                Console.WriteLine($"Pattern '{pattern}' occurrence {occurrence} not found")
                Return
            End If
            
            Dim pos = positions(occurrence)
            Dim startPos = Math.Max(0, pos - before)
            Dim endPos = Math.Min(_data.Count, pos + patternBytes.Length + after)
            
            Console.WriteLine($"Hex dump around '{pattern}' occurrence {occurrence} at position {pos}:")
            Console.WriteLine($"Range: {startPos} to {endPos}")
            
            For i = startPos To endPos - 1
                If i = pos Then Console.ForegroundColor = ConsoleColor.Green
                Console.Write($"{_data(i):X2} ")
                If i = pos + patternBytes.Length - 1 Then Console.ResetColor()
                If (i - startPos + 1) Mod 16 = 0 Then Console.WriteLine()
            Next
            Console.WriteLine()
            Console.ResetColor()
        End Sub
    End Class
End Namespace
