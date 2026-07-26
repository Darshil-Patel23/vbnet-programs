' Practical 05
' Question : Design a VB.NET Form to accept number from user into the TextBox. Calculate the square root of that numberal so convert the entered number into binary number and display result into the Message Box.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Math
Public Class J5
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim n As Integer
        n = Val(TextBox1.Text)
        MsgBox("Squre Root= "& Sqrt(n))
    End Sub
    Private Sub Button2_Click()
        Dim n As Integer
        Dim str As String = ""
        Dim a As String
        n = Val(TextBox1.Text)
        While n > 0
            str = str & n Mod 2
            n = n \ 2
        End While
        a = StrReverse(str)
        MsgBox("Binary no is " + a)
    End Sub
End Class
