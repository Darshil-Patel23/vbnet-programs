' Practical 26
' Question : Design the form As shownbelow the navigation operation on database.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Data.SqlClient Public Classfrm24_EmpReg
Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\YOUR_DATABASE.mdf;Integrated Security=True;User Instance=True")
Dim cmd As SqlCommand
Dim da As SqlDataAdapter
Dim ds As DataSet
Dim tbl As New DataTable()
Dim bm As BindingManagerBase
Dim str As String
Private Sub frm24_EmpReg_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "select * from emp_mst"
    cmd = New SqlCommand(str, con)
    da = New SqlDataAdapter(cmd)
    ds = New DataSet()
    da.Fill(ds)
    tbl = ds.Tables(0)
    bm = Me.BindingContext(tbl)
    txtEmpNo.DataBindings.Add("text", tbl, "empno")
    txtName.DataBindings.Add("text", tbl, "name")
    cmbdept.DataBindings.Add("text", tbl, "dept")
    txtDesig.DataBindings.Add("text", tbl, "desig")
    con.Close()
End Sub
Private Sub btnFirst_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFirst.Click
    bm.Position = 0
End Sub
Private Sub btnPrev_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrev.Click
    bm.Position = bm.Position - 1
End Sub
Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click
    bm.Position += 1
End Sub
Private Sub btnLast_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLast.Click
    bm.Position = bm.Count - 1
End Sub
