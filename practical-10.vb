' Practical 10
' Question : Design the followingcalculator.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J10
    Dim opr As Char
    Dim n1 As Double
    Private Sub buttonClick() Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click, btnDot.Click
        If sender.Text = "."And txtScreen.Text.Contains(".") Then
            MsgBox("Only single dot is allowed.")
        Else txtScreen.Text = txtScreen.Text & sender.Text
        End If
    End Sub
    Private Sub btnPlus_Click() Handles btnPlus.Click, btnDiv.Click, btnMinus.Click, btnMul.Click
        n1 = Val(txtScreen.Text)
        opr = sender.Text txtScreen.Clear()
    End Sub
    Private Sub btnPlsMns_Click()
        txtScreen.Text = Val(txtScreen.Text) * -1
    End Sub
    Private Sub btnEqual_Click() SelectCase opr Case"+"
        txtScreen.Text = n1 + Val(txtScreen.Text) Case"-"
        txtScreen.Text = n1 - Val(txtScreen.Text) Case"*"
        txtScreen.Text = n1 * Val(txtScreen.Text) Case"/"
        txtScreen.Text = n1 / Val(txtScreen.Text)
    End Select
End Sub
Private Sub btnClear_Click()
    txtScreen.Clear()
End Sub
End Class
