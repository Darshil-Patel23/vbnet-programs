' Practical 14
' Question : Develop the following form. When user clicks add button add the name in list box (Friend), using list box (Friend) enter selected name in another list box (Invite), also remove-selected name from list box.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J14
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        lstfriends.Items.Add(txtName.Text)
        txtName.Clear()
        txtName.Focus()
    End Sub
    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        lstfriends.Items.Remove(lstfriends.SelectedItem)
    End Sub
    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub btnAddInvit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddInvit.Click
        lstInvites.Items.Add(lstfriends.SelectedItem)
        lstfriends.Items.Remove(lstfriends.SelectedItem)
    End Sub
    Private Sub btnRemoveInvit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvit.Click
        lstfriends.Items.Add(lstInvites.SelectedItem)
        lstInvites.Items.Remove(lstInvites.SelectedItem)
    End Sub
    Private Sub btnAddInvitAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddInvitAll.Click
        Dim cnt As Integer = lstfriends.Items.Count
        For i = 0 To cnt - 1
            lstInvites.Items.Add(lstfriends.Items.Item(i))
        Next lstfriends.Items.Clear()
    End Sub
    Private Sub btnRemoveInviteAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInviteAll.Click
        Dim cnt As Integer = lstInvites.Items.Count
        For i = 0 To cnt - 1
            lstfriends.Items.Add(lstInvites.Items.Item(i))
        Next lstInvites.Items.Clear()
    End Sub
End Class
