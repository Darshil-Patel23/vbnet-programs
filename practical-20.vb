' Practical 20
' Question : Design following Form which shows use of Horizontal and Vertical ScrollBars.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Classfrm43_Scrollbar
Private Sub hscroll_Scroll(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles hscroll.Scroll
    lblScrollValue.Text = hscroll.Value &" , "& vscroll.Value
End Sub
Private Sub vscroll_Scroll(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles vscroll.Scroll
    lblScrollValue.Text = hscroll.Value &" , "& vscroll.Value
End Sub
End Class
