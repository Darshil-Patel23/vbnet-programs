' Practical 08
' Question : Design a Vb.net form to picka date from DateTimePickerControl and display day, month and year in separate textboxes.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J8
    Private Sub DateTimePicker1_ValueChanged()
        TextBox1.Text = Format(DateTimePicker1.Value, "dd")
        TextBox2.Text = Format(DateTimePicker1.Value, "MMMM")
        TextBox3.Text = Format(DateTimePicker1.Value, "yyyy")
    End Sub
End Class
