' Practical 16
' Question : Write a Vb.net program to design the following form, select the question number from combo box that question will be displayed into textbox and the options for that question will be displayed on four radio buttons, select option and click on submit button result should be displayed in anothertextbox.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J16
    Private Sub cmbqueno_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbqueno.SelectedIndexChanged
        txtres.Clear() SelectCase cmbqueno.SelectedIndex
    Case 0
        txtque.Text = "What is Capital of India ?"
        rbop1.Text = "Delhi"
        rbop2.Text = "Pune"
        rbop3.Text = "Mumbai"
        rbop4.Text = "Chennai"
    Case 1
        txtque.Text = "which of the following countries has agreed to accept the payment of export of oil and petroleum to India, in rupee?"
        rbop1.Text = "Kuwait"
        rbop2.Text = "Iran"
        rbop3.Text = "Iraq"
        rbop4.Text = "UAE"
    Case 2
        txtque.Text = "Which of the following is not an example of OS?"
        rbop1.Text = "Windows 98"
        rbop2.Text = "BSD Unix"
        rbop3.Text = "Microsoft Office XP"
        rbop4.Text = "Red Hat Linux"
    Case 3
        txtque.Text = "What kind of errors can be pointed out by the compiler ?"
        rbop1.Text = "Syntax Error"
        rbop2.Text = "Symantic Error"
        rbop3.Text = "Logical Error"
        rbop4.Text = "Internal Error"
    Case 4
        txtque.Text = "Which of the following regional cinema referred to As Kollywood?"
        rbop1.Text = "Punjabi Cinema"
        rbop2.Text = "Tamil Cinema"
        rbop3.Text = "Marathi Cinema"
        rbop4.Text = "Malayalam Cinema"
    Case Else MsgBox("please Select Question number ")
    End Select
End Sub
Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
    txtres.Clear()
    If (cmbqueno.SelectedIndex = 0) And (rbop1.Checked) Then
        txtres.Text = "Correct"
        txtres.ForeColor = Color.Green
    ElseIf cmbqueno.SelectedIndex = 1 And rbop2.Checked Then
        txtres.Text = "Correct"
        txtres.ForeColor = Color.Green
    ElseIf cmbqueno.SelectedIndex = 2 And rbop3.Checked Then
        txtres.Text = "Correct"
        txtres.ForeColor = Color.Green
    ElseIf cmbqueno.SelectedIndex = 3 And rbop1.Checked Then
        txtres.Text = "Correct"
        txtres.ForeColor = Color.Green
    ElseIf cmbqueno.SelectedIndex = 4 And rbop2.Checked Then
        txtres.Text = "Correct"
        txtres.ForeColor = Color.Green
    Else txtres.Text = "InCorrect"
        txtres.ForeColor = Color.Red
    End If
End Sub
End Class
