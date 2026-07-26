' Practical 03
' Question : Accept two numbers using Inputbox on the click of the button and display SUM of these two numbers usingMsgbox.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J3
    Private Sub Button1_Click()
        Dim a, b As Integer
        a = InputBox("Enter first number=")
        b = InputBox("Enter second number=")
        MsgBox("SUM = "& a + b, 1, "ADDITION")
    End Sub
End Class
