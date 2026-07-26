' Practical 18
' Question : Designfollowingform.WhenuserclicksonSubmitbuttonthenallinformationwillbeprinted infollowingTextbox.WhenuserclicksonClearthenalltextboxeswillclear.Whenuserclicks on Exit button then application will beclosed.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Classfrm48_GeneralForm
Dim strMarriStat As String
Dim strGender As String
Dim strEngAbi As String
Private Sub rdoMarried_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoMarried.CheckedChanged
    If rdoMarried.Checked Then
        strMarriStat = "Married"
    End If
End Sub
Private Sub rdoUnMarried_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoUnMarried.CheckedChanged
    If rdoUnMarried.Checked Then
        strMarriStat = "UnMarried"
    End If
End Sub
Private Sub rdoMale_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoMale.CheckedChanged
    If rdoMale.Checked Then
        strGender = "Male"
    End If
End Sub
Private Sub rdoFemale_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoFemale.CheckedChanged
    If rdoFemale.Checked Then
        strGender = "Female"
    End If
End Sub
Private Sub chkRead_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRead.CheckedChanged
    If chkRead.Checked Then strEngAbi &= " Read "
End If
End Sub
Private Sub chkWrite_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkWrite.CheckedChanged
    If chkWrite.Checked Then strEngAbi &= " Write "
End If
End Sub
Private Sub chkSpeak_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSpeak.CheckedChanged
    If chkSpeak.Checked Then strEngAbi &= " Speak "
End If
End Sub
Private Sub btnSubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
    txtResult.Text = txtFName.Text &" "& txtLName.Text & vbNewLine & _ txtAddress.Text & vbNewLine &" Marritial Status : "& _ strMarriStat &" "& strGender & vbNewLine & _ " Having English Ability to "& strEngAbi & vbNewLine & _ "Date of Birth is "& dateDOB.Text
End Sub
Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
    Close()
End Sub
Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
    txtFName.Clear()
    txtLName.Clear()
    txtAddress.Clear()
    txtResult.Clear()
    strEngAbi = ""
    dateDOB.Text = Today
End Sub
End Class
