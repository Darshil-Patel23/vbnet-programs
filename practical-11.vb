' Practical 11
' Question : Create form that has text boxes for Email Id & accesscode. Accept only valid Email Id. An email is validwhen It contains only one @ and at least one. (Dot) after@. It [a-z, 0-9, (dot) and _ (underscore)] charactersonly. Example[: john.mathew@abccorp.com](mailto:john.mathew@abccorp.com) (valid) john.mathew@abccorp(invalid) Valid access code must have three characters & first character should benumeric. Example: AB (invalid), 1ty (valid), abc(Invalid) Display appropriate message for invalidentries. Use ErrorProvidercontrol.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Text.RegularExpressions
Public Class J11
    Private Sub Button1_Click()
        If (TextBox2.Text.Length = 3) And (IsNumeric(Mid(TextBox2.Text, 1, 1))) Then
            ErrorProvider2.Clear()
            Label4.Text = ""
            MsgBox("Login successfully")
        Else ErrorProvider2.SetError(TextBox2, "Invalid password")
            Label4.Text = ErrorProvider2.GetError(TextBox2)
            TextBox2.Clear()
            TextBox2.Focus()
        End If
    End Sub
    Private Sub TextBox1_LostFocus()
        Dim pattern As String
        pattern = "\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
        If Regex.IsMatch(TextBox1.Text, pattern) Then
            ErrorProvider1.Clear()
            Label3.Text = ""
        Else ErrorProvider1.SetError(TextBox1, "Please enter valid email id")
            Label3.Text = ErrorProvider1.GetError(TextBox1)
            TextBox1.Clear()
            TextBox1.Focus()
        End If
    End Sub
End Class
