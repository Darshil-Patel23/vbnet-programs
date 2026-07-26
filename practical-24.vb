' Practical 24
' Question : Design the Login Form As shown below inVB.NET. Using Databaseconnectivity. Compare string values with case sensitivecomparison. For invalid values As k again only for three times after that close applicationautomatically.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Imports System.Data.SqlClient Public Classfrm55_Login
Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\YOUR_DATABASE.mdf;Integrated Security=True;User Instance=True")
Dim cmd As SqlCommand
Dim da As SqlDataAdapter
Dim ds As DataSet
Dim str As String
Dim cnt As Integer
Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
    If con.State = ConnectionState.Closed Then
        con.Open()
    End If
    str = "select * from login where username = '" + txtUserName.Text + "' and password ='" + txtPwd.Text + "'"
    cmd = New SqlCommand(str, con)
    da = New SqlDataAdapter(cmd)
    ds = New DataSet()
    da.Fill(ds)
    Dim tmp As Integer
    tmp = ds.Tables(0).Rows.Count
    If tmp > 0 Then
        MsgBox("Login Successfully...")
        Me.Hide()
        frmHome.Show()
    Else
        cnt = cnt + 1
        If cnt < 3 Then
            MsgBox("Invalid user name or password")
            lblAttempt.Text = "You have "& (3 - cnt) &" attempts remaining.."
        Else MsgBox("Your 3 attemps finished...")
            Close()
        End If
    End If con.Close()
End Sub
End Class
