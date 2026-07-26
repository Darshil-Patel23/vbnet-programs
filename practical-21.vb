' Practical 21
' Question : Design following Form which shows use of CheckedListbox
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Classfrm49_CheckedListBox
Private Sub btnAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
    chkListAll.Items.Add(txtItem.Text)
    txtItem.Clear()
    txtItem.Focus()
End Sub
Private Sub btnFindChecked_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindChecked.Click
    Dim i As Integer
    Dim str As String = " "
    For i = 0 To chkListAll.Items.Count - 1
        If chkListAll.GetItemChecked(i) = True Then str &= chkListAll.Items(i) &","
    End If
Next txtResult.Text = str
End Sub
Private Sub btnFindUnchecked_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindUnchecked.Click
    Dim i As Integer
    Dim str As String = " "
    For i = 0 To chkListAll.Items.Count - 1
        If chkListAll.GetItemChecked(i) = False Then str &= chkListAll.Items(i) &","
    End If
Next txtResult.Text = str
End Sub
End Class
