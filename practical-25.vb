' Practical 25
' Question : Design the Form As shownbelow Create the form that shows the basic operations on Student database like insert, delete and update. To perform this application using ADO.Net Database connectivity.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Data.SqlClient
Public Class InsertUpdateDel
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\YOUR_DATABASE.mdf;Integrated Security=True;User Instance=True")
    Public Sub ExecuteQuery(ByVal Query As String)
        Dim command As New SqlCommand(Query, con)
        con.Open()
        command.ExecuteNonQuery()
        con.Close()
    End Sub
    Private Sub Btnins_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim insertquery As String = "INSERT INTO std_mst (stdno,name,addr) VALUES ( "& TextBox1.Text &", ' "& TextBox2.Text &" ' , ' "& TextBox3.Text &" ')"
        ExecuteQuery(insertquery)
        MsgBox("Record Inserted...")
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
    End Sub
    Private Sub Btnupd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim updatequery As String = "update std_mst set name='" + TextBox2.Text + "',addr='" + TextBox3.Text + "' where stdno=" + TextBox1.Text + ""
        ExecuteQuery(updatequery)
        MsgBox("Record Updated...")
    End Sub
    Private Sub Btndel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim deletequery As String = "delete from std_mst where stdno=" + TextBox1.Text + ""
        ExecuteQuery(deletequery)
        MsgBox("Record Deleted...")
    End Sub
End Class
