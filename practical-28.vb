' Practical 28
' Question : Design the form As shown below.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Data.SqlClient Public Classfrm58_J29
Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\YOUR_DATABASE.mdf;Integrated Security=True;User Instance=True")
Dim cmd As SqlCommand
Dim da As SqlDataAdapter
Dim ds As DataSet
Dim tbl As New DataTable()
Dim bm As BindingManagerBase
Dim str As String
Private Sub frm58_J29_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "select * from emp2"
    cmd = New SqlCommand(str, con)
    da = New SqlDataAdapter(cmd)
    ds = New DataSet()
    da.Fill(ds)
    tbl = ds.Tables(0)
    bm = Me.BindingContext(tbl)
    txtEmpNo.DataBindings.Add("text", tbl, "empno")
    txtName.DataBindings.Add("text", tbl, "name")
    txtJob.DataBindings.Add("text", tbl, "job")
    txtSalary.DataBindings.Add("text", tbl, "salary")
    txtDeptNo.DataBindings.Add("text", tbl, "deptno")
    dtHireDate.DataBindings.Add("text", tbl, "hiredate")
    txtManNo.DataBindings.Add("text", tbl, "managerno")
    txtComm.DataBindings.Add("text", tbl, "comm")
    con.Close()
End Sub
Private Sub btnFirst_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFirst.Click
    bm.Position = 0
End Sub
Private Sub btnPrev_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrev.Click
    bm.Position -= 1
End Sub
Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click
    bm.Position += 1
End Sub
Private Sub btnLast_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLast.Click
    bm.Position = bm.Count - 1
End Sub
Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
    bm.AddNew()
    txtEmpNo.Focus()
End Sub
Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "insert into emp2 (empno,name,job,salary,deptno,hiredate,managerno,comm)values(@empno,@name,@job,@salary,@deptno,@hiredate,@managerno,@comm)"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@empno", txtEmpNo.Text)
    cmd.Parameters.AddWithValue("@name", txtName.Text)
    cmd.Parameters.AddWithValue("@job", txtJob.Text)
    cmd.Parameters.AddWithValue("@salary", txtSalary.Text)
    cmd.Parameters.AddWithValue("@deptno", txtDeptNo.Text)
    cmd.Parameters.AddWithValue("@hiredate", dtHireDate.Text.ToString())
    cmd.Parameters.AddWithValue("@managerno", txtManNo.Text)
    cmd.Parameters.AddWithValue("@comm", txtComm.Text)
    cmd.ExecuteNonQuery()
    MsgBox("Employee inserted successfully.")
    con.Close()
End Sub
Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "update emp2 set name=@name,job=@job,salary=@salary,deptno=@deptno,hiredate=@hiredate,managerno=@managerno,comm=@comm where empno=@empno"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@empno", txtEmpNo.Text)
    cmd.Parameters.AddWithValue("@name", txtName.Text)
    cmd.Parameters.AddWithValue("@job", txtJob.Text)
    cmd.Parameters.AddWithValue("@salary", txtSalary.Text)
    cmd.Parameters.AddWithValue("@deptno", txtDeptNo.Text)
    cmd.Parameters.AddWithValue("@hiredate", dtHireDate.Text)
    cmd.Parameters.AddWithValue("@managerno", txtManNo.Text)
    cmd.Parameters.AddWithValue("@comm", txtComm.Text)
    cmd.ExecuteNonQuery()
    bm.EndCurrentEdit()
    MsgBox("Employee updated successfully.")
    con.Close()
End Sub
Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "delete from emp2 where empno=@empno"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@empno", txtEmpNo.Text)
    cmd.ExecuteNonQuery()
    bm.RemoveAt(bm.Position)
    MsgBox("Employee deleted successfully.")
    con.Close()
End Sub
Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    Dim cmd As New SqlCommand("select * from emp2 where empno = @empno", con)
    cmd.Parameters.Add("@empno", SqlDbType.Int).Value = txtEmpNo.Text
    Dim ad As New SqlDataAdapter(cmd)
    Dim table As New DataTable()
    ad.Fill(table)
    If table.Rows.Count() > 0 Then
        txtName.Text = table.Rows(0)(1).ToString()
        txtJob.Text = table.Rows(0)(2).ToString()
        txtSalary.Text = table.Rows(0)(3).ToString()
        txtDeptNo.Text = table.Rows(0)(4).ToString()
        dtHireDate.Text = table.Rows(0)(5).ToString()
        txtManNo.Text = table.Rows(0)(6).ToString()
        txtComm.Text = table.Rows(0)(7).ToString()
    Else MsgBox("No data found....")
    End If
End Sub
Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
    Me.Close()
End Sub
End Class
