' Practical 13
' Question : Design the followingform. When user clicks on “UpperCase” radiobutton the inputted string will be displayed in Upper case in Output string label. Same As for other options.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J13
    Private Sub rdoUpr_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoUpr.CheckedChanged
        txtResultValue.Text = UCase(txtStr.Text)
    End Sub
    Private Sub rdoLwr_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoLwr.CheckedChanged
        txtResultValue.Text = LCase(txtStr.Text)
    End Sub
    Private Sub rdoLength_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoLength.CheckedChanged
        txtResultValue.Text = Len(txtStr.Text)
    End Sub
    Private Sub rdoReverse_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoReverse.CheckedChanged
        txtResultValue.Text = StrReverse(txtStr.Text)
    End Sub
End Class
