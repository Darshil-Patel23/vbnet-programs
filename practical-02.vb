' Practical 02
' Question : Design a VB.NET Form accept any text from user into the TextBox and show in msgbox().
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J2
    Private Sub Button1_Click()
        Dim str As String
        str = "You entered the word" & TextBox1.Text MsgBox(str)
    End Sub
End Class
