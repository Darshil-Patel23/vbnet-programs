' Practical 19
' Question : Design following Form which shows use ofPicturebox.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Classfrm42_PictureBoxWithSizeMode
Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
    picImage.Image = Image.FromFile("YOUR_IMAGE_PATH\pink.jpg")
End Sub
Private Sub btnStreach_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStreach.Click
    picImage.SizeMode = PictureBoxSizeMode.StretchImage
End Sub
End Class
