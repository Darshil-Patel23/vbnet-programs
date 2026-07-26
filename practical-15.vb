' Practical 15
' Question : Write a Vb.net program to design the following form, allow the user to select radio buttons from Gender and Age Panel. After Selection appropriate CheckBox from Right Panel should be selected automatically. Display appropriate message into the MessageBox by clicking on Ok button.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J15
    Dim str, rights As String
    Private Sub btnok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnok.Click
        str = txtname.Text
        rights = " "
        For Each opt1 As RadioButtonIn GroupBox1.Controls
            If opt1.Checked Then
                str = "You are "& opt1.Text
            End If
        Next
        For Each opt1 As RadioButtonIn GroupBox2.Controls
            If opt1.Checked Then
                str = str + " Your age is " + opt1.Text
            End If
        Next
        For Each chk1 As CheckBoxIn GroupBox3.Controls
            If chk1.Checked Then
                rights = chk1.Text + " , " + rights
            End If
        Next
        str = str + " Your rights are/is " + rights MsgBox(str)
    End Sub
    Private Sub rbless_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbless.CheckedChanged
        If (RadioFemale.Checked Or RadioMale.Checked) And rbless.Checked Then
            chkno.Checked = True
            chkdrive.Checked = False
            chkall.Checked = False
        End If
    End Sub
    Private Sub rb19to40_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb19to40.CheckedChanged
        If (RadioFemale.Checked Or RadioMale.Checked) And rb19to40.Checked Then
            chkno.Checked = False
            chkdrive.Checked = True
            chkall.Checked = False
        End If
    End Sub
    Private Sub rbabv40_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbabv40.CheckedChanged
        If (RadioFemale.Checked Or RadioMale.Checked) And rbabv40.Checked Then
            chkno.Checked = False
            chkdrive.Checked = True
            chkall.Checked = True
        End If
    End Sub
End Class
