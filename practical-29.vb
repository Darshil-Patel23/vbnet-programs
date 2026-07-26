' Practical 29
' Question : Design the form As shown below. Using Two Tables
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Data.SqlClient Public Classfrm61_J31_Gender
Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\YOUR_DATABASE.mdf;Integrated Security=True;User Instance=True")
Dim cmd As SqlCommand
Dim da As SqlDataAdapter
Dim ds As DataSet
Dim tbl As New DataTable()
Dim bm As BindingManagerBase
Dim str As String
Private Sub frm61_J31_Gender_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "select s.stdno,name,addr,gender,m1,m2,m3 from std s,marks m where s.stdno=m.stdno "
    cmd = New SqlCommand(str, con)
    da = New SqlDataAdapter(cmd)
    ds = New DataSet()
    da.Fill(ds)
    tbl = ds.Tables(0)
    bm = Me.BindingContext(tbl)
    txtStdNo.DataBindings.Add("text", tbl, "stdno")
    txtName.DataBindings.Add("text", tbl, "name")
    txtAddr.DataBindings.Add("text", tbl, "addr")
    txtGender.DataBindings.Add("text", tbl, "gender")
    txtM1.DataBindings.Add("text", tbl, "m1")
    txtM2.DataBindings.Add("text", tbl, "m2")
    txtM3.DataBindings.Add("text", tbl, "m3")
    bindGender()
    con.Close()
End Sub
Private Sub btnFirst_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFirst.Click
    bm.Position = 0
    bindGender()
End Sub
Private Sub btnPrev_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrev.Click
    bm.Position -= 1
    bindGender()
End Sub
Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click
    bm.Position += 1
    bindGender()
End Sub
Private Sub btnLast_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLast.Click
    bm.Position = bm.Count - 1
    bindGender()
End Sub
Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
    bm.AddNew()
    txtStdNo.Focus()
    btnInsert.Enabled = True
    btnUpdate.Enabled = False
    btnDelete.Enabled = False
    btnSearch.Enabled = False
    txtStdNo.Enabled = True
End Sub
Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "insert into std values(@stdno,@name,@addr,@gender)"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@stdno", txtStdNo.Text)
    cmd.Parameters.AddWithValue("@name", txtName.Text)
    cmd.Parameters.AddWithValue("@addr", txtAddr.Text)
    cmd.Parameters.AddWithValue("@gender", txtGender.Text)
    cmd.ExecuteNonQuery() 'Insert in marks table
    str = "insert into marks values(@stdno,@m1,@m2,@m3)"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@stdno", txtStdNo.Text)
    cmd.Parameters.AddWithValue("@m1", txtM1.Text)
    cmd.Parameters.AddWithValue("@m2", txtM2.Text)
    cmd.Parameters.AddWithValue("@m3", txtM3.Text)
    cmd.ExecuteNonQuery()
    MsgBox("Student inserted successfully.")
    btnInsert.Enabled = False
    txtStdNo.Enabled = False
    btnUpdate.Enabled = True
    btnDelete.Enabled = True
    btnSearch.Enabled = True
    con.Close()
End Sub
Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "update std set name=@name,addr=@addr,gender=@gender where stdno=@stdno"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@stdno", txtStdNo.Text)
    cmd.Parameters.AddWithValue("@name", txtName.Text)
    cmd.Parameters.AddWithValue("@addr", txtAddr.Text)
    cmd.Parameters.AddWithValue("@gender", txtGender.Text)
    cmd.ExecuteNonQuery()
    str = "update marks set m1=@m1,m2=@m2,m3=@m3 where stdno=@stdno"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@stdno", txtStdNo.Text)
    cmd.Parameters.AddWithValue("@m1", txtM1.Text)
    cmd.Parameters.AddWithValue("@m2", txtM2.Text)
    cmd.Parameters.AddWithValue("@m3", txtM3.Text)
    cmd.ExecuteNonQuery()
    bm.EndCurrentEdit()
    MsgBox("Student updated successfully.")
    con.Close()
End Sub
Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "delete from std where stdno=@stdno"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@stdno", txtStdNo.Text)
    cmd.ExecuteNonQuery()
    str = "delete from marks where stdno=@stdno"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@stdno", txtStdNo.Text)
    cmd.ExecuteNonQuery()
    bm.RemoveAt(bm.Position)
    MsgBox("Student deleted successfully.")
    btnInsert.Enabled = False
    con.Close()
End Sub
Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    Dim dr As SqlDataReader
    Dim stdNo As Integer
    stdNo = Val(InputBox("Enter student number : "))
    str = "select s.stdno,name,addr,gender,m1,m2,m3 from std s,marks m where s.stdno=m.stdno and s.stdno=@stdno "
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@stdno", stdNo)
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    dr = cmd.ExecuteReader()
    If dr.HasRows Then
        dr.Read()
        txtStdNo.Text = dr("stdno")
        txtName.Text = dr("name")
        txtAddr.Text = dr("addr")
        txtGender.Text = dr("gender")
        txtM1.Text = dr("m1")
        txtM2.Text = dr("m2")
        txtM3.Text = dr("m3")
        bindGender()
    Else MsgBox("Record for entered student no is not found.")
    End If con.Close()
End Sub
Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
    Me.Close()
End Sub
Private Sub bindGender()
    If txtGender.Text = "m" Then
        rdoMale.Checked = True
    Else rdoFemale.Checked = True
    End If
End Sub
Private Sub rdoMale_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoMale.CheckedChanged, rdoFemale.CheckedChanged
    If rdoMale.Checked Then
        txtGender.Text = "m"
    Else txtGender.Text = "f"
    End If
End Sub
End Class
