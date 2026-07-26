' Practical 22
' Question : Design following Form which shows use of Treeviewcontrol.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Classfrm52_TreeView
Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
    treeCountry.SelectedNode.Nodes.Add(txtValue.Text)
    txtValue.Clear()
    txtValue.Focus()
End Sub
Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
    treeCountry.SelectedNode.Remove()
End Sub
Private Sub treeCountry_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles treeCountry.AfterSelect
    lblFullPathValue.Text = treeCountry.SelectedNode.FullPath
End Sub
End Class
