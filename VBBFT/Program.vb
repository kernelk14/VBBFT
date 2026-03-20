Imports System
Imports System.Linq.Expressions

Module Program

    Public Function SelectionSort(ByRef arr As List(Of Integer)) As List(Of Integer)
        Dim n As Integer = arr.Count
        Dim temp As Integer

        For i As Integer = 0 To n - 1
            Dim index As Integer = i

            For j As Integer = i + 1 To n - 1
                If arr(j) < arr(index) Then
                    index = j
                End If
            Next

            ' Swap the found minimum element with the first element of the unsorted part
            If index <> i Then
                temp = arr(i)
                arr(i) = arr(index)
                arr(index) = temp
            End If
        Next

        Return arr
    End Function

    Private ReadOnly rng As New System.Random()
    Public Function GetRandomNumber(ByVal range As Integer) As Integer
        Return rng.Next(1, range + 1)
    End Function
    Public Function CheckNumber(ByRef a As List(Of Integer)) As Integer
        Dim i As Integer = 0
        Dim countarr As New List(Of Integer)
        While i < a.Count()
            Dim counter As Integer = 0
            Dim handle As Integer = a.IndexOf(i)
            For j As Integer = i + 1 To a.Count()
                If handle.Equals(a.IndexOf(j)) Then
                    counter += 1
                End If
            Next

            If counter < 1 Then
                countarr.Add(handle)
            End If
            i += 1
        End While

        For Each ca In countarr
            Console.WriteLine("+-------------------+")
            Console.WriteLine("| {0} is repeated     |", ca)
            Console.WriteLine("+-------------------+")
        Next

        Return 0
    End Function

    Public Function FillArray(ByVal range As Integer) As List(Of Integer)
        Dim arr As New List(Of Integer)()
        Dim i As Integer
        While i < range
            Dim handle As Integer = arr.IndexOf(i)
            Dim rand As Integer = GetRandomNumber(100)

            If handle.Equals(rand) Then
                Console.WriteLine("{0} == {1}", rand, handle)
                i += 1
            End If

            arr.Add(rand)

            i += 1
        End While
        CheckNumber(arr)

        Return arr
    End Function

    Function Job()
        Dim a As New List(Of Integer)()
        Dim b As New List(Of Integer)()
        Dim i As Integer = 0
        a = FillArray(10)
        Console.Write("Unordered List: ")
        For Each i In a
            Console.Write("{0}  ", i)
        Next
        Console.WriteLine()

        b = SelectionSort(a)
        Console.Write("Ordered List: ")
        For Each i In b
            Console.Write("{0}  ", i)
        Next
        Console.WriteLine()

        a.Clear()
        b.Clear()

        Return 0
    End Function

    Sub Main()
        Dim i As Integer = 0
        While i < 10
            Console.WriteLine("Job {0}:", i + 1)
            Console.WriteLine("___________________________________")
            Job()
            Console.WriteLine("___________________________________")
            i += 1
        End While
    End Sub
End Module
