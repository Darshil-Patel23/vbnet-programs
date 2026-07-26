' Practical 17
' Question : Design following form. When user enter a name and three test scores. When Add button is clicked it will add the information to thelistview.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J17
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim newitem As New ListViewItem(TextBox1.Text)
        newitem.SubItems.Add(TextBox2.Text)
        newitem.SubItems.Add(TextBox3.Text)
        newitem.SubItems.Add(TextBox4.Text)
        ListView1.Items.Add(newitem)
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
    End Sub
End Class
