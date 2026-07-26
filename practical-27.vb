' Practical 27
' Question : Design the form As shown below
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Data.SqlClient Public Classfrm59_J30_Grd
Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\YOUR_DATABASE.mdf;Integrated Security=True;User Instance=True")
Dim cmd As SqlCommand
Dim da As SqlDataAdapter
Dim tbl As DataTable
Dim str As String
Public Sub refreshData()
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "select * from cust_mst"
    cmd = New SqlCommand(str, con)
    da = New SqlDataAdapter(cmd)
    tbl = New DataTable()
    da.Fill(tbl)
    grdCustDetails.DataSource = tbl con.Close()
End Sub
Private Sub enableInsert()
    txtCustID.Clear()
    txtName.Clear()
    txtAddr.Clear()
    txtPhone.Clear()
    txtCity.Clear()
End Sub
Private Sub frm59_J30_Grd_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    refreshData()
End Sub
Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
    enableInsert()
End Sub
Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "insert into cust_mst values(@custID,@name,@addr,@phone,@dob,@city)"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@custID", txtCustID.Text)
    cmd.Parameters.AddWithValue("@name", txtName.Text)
    cmd.Parameters.AddWithValue("@addr", txtAddr.Text)
    cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
    cmd.Parameters.AddWithValue("@dob", dtDOB.Text)
    cmd.Parameters.AddWithValue("@city", txtCity.Text)
    cmd.ExecuteNonQuery()
    MsgBox("Customer inserted successfully.")
    con.Close()
    refreshData()
End Sub
Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
    Me.Close()
End Sub
Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "Update cust_mst set name=@name,addr=@addr,phone=@phone,dob=@dob,city=@city where custID=@custID"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@custID", txtCustID.Text)
    cmd.Parameters.AddWithValue("@name", txtName.Text)
    cmd.Parameters.AddWithValue("@addr", txtAddr.Text)
    cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
    cmd.Parameters.AddWithValue("@dob", dtDOB.Text)
    cmd.Parameters.AddWithValue("@city", txtCity.Text)
    cmd.ExecuteNonQuery()
    MsgBox("Customer updated successfully")
    con.Close()
    refreshData()
End Sub
Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    str = "delete from cust_mst where custID=@custID"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@custID", txtCustID.Text)
    cmd.ExecuteNonQuery()
    MsgBox("Customer deleted successfully.")
    con.Close()
    refreshData()
End Sub
Private Sub grdCustDetails_RowHeaderMouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdCustDetails.RowHeaderMouseClick
    Dim dr As SqlDataReader
    Dim custID As Integer
    custID = Val(grdCustDetails.Rows(e.RowIndex).Cells(0).Value)
    str = "select * from cust_mst where custID=@custID"
    cmd = New SqlCommand(str, con)
    cmd.Parameters.AddWithValue("@custID", custID)
    If (con.State = ConnectionState.Closed) Then
        con.Open()
    End If
    dr = cmd.ExecuteReader()
    If dr.HasRows Then
        dr.Read()
        txtCustID.Text = dr("custID")
        txtName.Text = dr("name")
        txtAddr.Text = dr("addr")
        txtPhone.Text = dr("phone")
        dtDOB.Text = dr("dob")
        txtCity.Text = dr("city")
    End If con.Close()
End Sub
End Class
