' Practical 07
' Question : Design a VB form As shown below to read the student data and generate the mark-sheet data. Clear the data when user clicks the “Clear” button. When user click on “Exit” then end the execution.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class frm15_Marksheet
    Private Sub btnResult_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnResult.Click
        Dim m1, m2, m3, m4, m5, m6, total As Integer
        Dim per As Double
        Dim grade As String
        m1 = CInt(txtM1.Text)
        m2 = CInt(txtM2.Text)
        m3 = CInt(txtM3.Text)
        m4 = CInt(txtM4.Text)
        m5 = CInt(txtM5.Text)
        m6 = CInt(txtM6.Text)
        total = m1 + m2 + m3 + m4 + m5 + m6
        per = total / 6
        If (per >= 70) Then
            grade = "A"
        ElseIf (per >= 60) Then
            grade = "B"
        ElseIf (per >= 50) Then
            grade = "C"
        Else
            grade = "Fail"
        End If txtTotal.Text = total txtPer.Text = Format(per, "0.00")
        txtGrade.Text = grade
    End Sub
    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtRno.Clear()
        txtName.Clear()
        txtM1.Clear()
        txtM2.Clear()
        txtM3.Clear()
        txtM4.Clear()
        txtM5.Clear()
        txtM6.Clear()
        txtTotal.Clear()
        txtPer.Clear()
        txtGrade.Clear()
    End Sub
End Class
