' Practical 04
' Question : Design a form As shown below and perform the operations on the numbers entered.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J4
    Private Sub btnAdd_Click()
        txtRes.Text = Val(txtNo1.Text) + Val(txtNo2.Text)
    End Sub
    Private Sub btnMin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMin.Click
        txtRes.Text = Val(txtNo1.Text) - Val(txtNo2.Text)
    End Sub
    Private Sub btnDiv_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDiv.Click
        txtRes.Text = Val(txtNo1.Text) / Val(txtNo2.Text)
    End Sub
    Private Sub btnMul_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMul.Click
        txtRes.Text = Val(txtNo1.Text) * Val(txtNo2.Text)
    End Sub
End Class
