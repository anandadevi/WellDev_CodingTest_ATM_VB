Module Module1

    Sub Main()
        Dim amountToBeWithdrawn As Integer = 0
        Console.WriteLine("Enter amount to be withdrawn : ")
        amountToBeWithdrawn = Convert.ToInt32(Console.ReadLine())
        If amountToBeWithdrawn < 1 Then
            Console.WriteLine("Invalid amount. Please enter an amount greater than zero.")
        Else
            Dim result As String = Withdrawal(amountToBeWithdrawn)
            If String.IsNullOrEmpty(result) Then
                Console.WriteLine("Unable to dispense the requested amount with available notes.")
            Else
                Console.WriteLine("Withdrawal details:")
                Console.WriteLine(result)
            End If
        End If
    End Sub

    Private Function Withdrawal(ByVal amountToBeWithdrawn As Integer) As String
        Dim sResult As String = String.Empty
        Dim aNotes As Integer() = {100, 50, 20, 10, 5, 3, 2, 1}
        Dim actualValue As Integer = amountToBeWithdrawn
        Dim notesCount As Integer = 0
        Dim iRemainder As Integer = 0

        For Each note As Integer In aNotes

            If amountToBeWithdrawn >= note Then
                iRemainder = actualValue Mod note
                If iRemainder = 0 Then
                    notesCount = actualValue / note
                    actualValue -= notesCount * note
                    sResult &= $"{notesCount} x {note} MUR notes" & Environment.NewLine
                Else
                    While (actualValue > 0)
                        notesCount = actualValue \ note
                        actualValue -= notesCount * note
                        sResult &= $"{notesCount} x {note} MUR notes" & Environment.NewLine

                        For i As Integer = 0 To aNotes.GetUpperBound(0)
                            If actualValue >= aNotes(i) Then
                                iRemainder = actualValue Mod aNotes(i)
                                notesCount = actualValue \ aNotes(i)
                                sResult &= $"{notesCount} x {aNotes(i)} MUR notes" & Environment.NewLine
                                actualValue -= notesCount * aNotes(i)
                                i = -1
                                If actualValue = 0 Then
                                    Exit For
                                End If
                            End If

                        Next

                    End While

                End If
            End If
            If actualValue = 0 Then
                Exit For
            End If
        Next
        Return sResult
    End Function

End Module
