' Practical 12
' Question : Design the following form. From the given combo boxes user has to select Starting value and ending value. When user clicks on “Prime Nos” radio button then the prime nos. between the given ranges is displayed in the list box. Same As for other options.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J12
    Dim sValue, eValue As Integer
    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        lstRes.Items.Clear()
    End Sub
    Private Sub rdoPrime_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoPrime.Click
        lstRes.Items.Clear()
        Dim flag As Boolean = False
        Dim i, j As Integer
        sValue = cmbStartValue.SelectedItem
        eValue = cmdEndValue.SelectedItem
        For i = sValue To eValue
            flag = False
            For j = 2 To i - 1
                If i Mod j = 0 Then
                    flag = True
                    Exit For
                End If
            Next
            If flag = False Then
                lstRes.Items.Add(i)
            End If
        Next
    End Sub
    Private Sub rdoEven_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoEven.Click
        lstRes.Items.Clear()
        Dim i As Integer
        sValue = cmbStartValue.SelectedItem
        eValue = cmdEndValue.SelectedItem
        If sValue Mod 2 <> 0 Then
            sValue = sValue + 1
        End If
        For i = sValue To eValue Step 2
            lstRes.Items.Add(i)
        Next
    End Sub
    Private Sub rdoOdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoOdd.Click
        lstRes.Items.Clear()
        Dim i As Integer
        sValue = cmbStartValue.SelectedItem
        eValue = cmdEndValue.SelectedItem
        If sValue Mod 2 = 0 Then
            sValue = sValue + 1
        End If
        For i = sValue To eValue Step 2
            lstRes.Items.Add(i)
        Next
    End Sub
End Class
