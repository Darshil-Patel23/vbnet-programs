' Practical 23
' Question : Create MDI form that has and create followingmenu. FileMenu New, Open, Save,Exit Edit Menu Cut, Copy, Paste, Date time, Find and Replace Format Menu Font, Bold, Italic, Underline, Color (submenu contains 2 options: Back Color, Text Color, Upper Case, LowerCase View Menu Zoom in, Zoomout Help Menu About notepad show in msgbox() On selection of specific menu item, perform the respective activity/show message.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Classfrm54_Menu_MDI
Private Sub CutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutToolStripMenuItem.Click
    richTxtMain.Cut()
End Sub
Private Sub CopyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyToolStripMenuItem.Click
    richTxtMain.Copy()
End Sub
Private Sub PasteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteToolStripMenuItem.Click
    richTxtMain.Paste()
End Sub
Private Sub FontToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FontToolStripMenuItem.Click
    If dlgFont.ShowDialog = Windows.Forms.DialogResult.OK Then
        richTxtMain.SelectionFont = dlgFont.Font
    End If
End Sub
Private Sub BackColorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackColorToolStripMenuItem.Click
    If dlgColor.ShowDialog = Windows.Forms.DialogResult.OK Then
        richTxtMain.BackColor = dlgColor.Color
    End If
End Sub
Private Sub TextColorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextColorToolStripMenuItem.Click
    If dlgColor.ShowDialog = Windows.Forms.DialogResult.OK Then
        richTxtMain.SelectionColor = dlgColor.Color
    End If
End Sub
Private Sub BoldToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BoldToolStripMenuItem.Click
    Dim b As New Font(richTxtMain.Font, FontStyle.Bold)
    richTxtMain.SelectionFont = b
End Sub
Private Sub ItalicToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItalicToolStripMenuItem.Click
    Dim i As New Font(richTxtMain.Font, FontStyle.Italic)
    richTxtMain.SelectionFont = i
End Sub
Private Sub UnderlineToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnderlineToolStripMenuItem.Click
    Dim u As New Font(richTxtMain.Font, FontStyle.Underline)
    richTxtMain.SelectionFont = u
End Sub
Private Sub NewToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewToolStripMenuItem.Click
    MsgBox("Do you want to save changes...", MsgBoxStyle.YesNoCancel)
    richTxtMain.Text = ""
End Sub
Private Sub OpenToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpenToolStripMenuItem.Click
    If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
        richTxtMain.Text = My.Computer.FileSystem.ReadAllText(OpenFileDialog1.FileName)
    End If
End Sub
Private Sub SaveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveToolStripMenuItem.Click
    If SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
        My.Computer.FileSystem.WriteAllText(SaveFileDialog1.FileName, richTxtMain.Text, False)
    End If
End Sub
Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
    Me.Close()
End Sub
Private Sub UpperCaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpperCaseToolStripMenuItem.Click
    richTxtMain.SelectedText = richTxtMain.SelectedText.ToUpper
End Sub
Private Sub LowercaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LowercaseToolStripMenuItem.Click
    richTxtMain.SelectedText = richTxtMain.SelectedText.ToLower
End Sub
Private Sub DateTimeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimeToolStripMenuItem.Click
    richTxtMain.Text = Now()
End Sub
Private Sub FindReplaceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FindReplaceToolStripMenuItem.Click
    Find_Replace.Show()
End Sub
Private Sub HelpToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpToolStripMenuItem.Click
    MsgBox("Notepad is the oldest text editor of Windows. It still fulfills the purpose of the users who wish to have small plain text. Apart from this, you can use it for coding. Notepad doesn’t serve you any formatting features for the text and so are mainly and mostly used for basic text only As they are typically saved into the .txt extension.", , "HELP")
End Sub
Private Sub ZoomOutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZoomOutToolStripMenuItem.Click
    richTxtMain.ZoomFactor = 1.0F
End Sub
Private Sub ZoomInToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZoomInToolStripMenuItem.Click
    richTxtMain.ZoomFactor = 2.0F
End Sub
End Class
