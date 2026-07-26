' Practical 06
' Question : Design a form As shown below and display the array in Ascending and descendingorder.
' Course   : Visual Programming (VB.NET) - B.Sc. CA&IT Sem IV
' Author   : Darshilkumar Patel
' Note     : WinForms code-behind; create the matching form controls in the VS designer.

Public Class J6
    btnGetArray_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetArray.Click
    Dim size As Integer
    size = CInt(txtN.Text) - 1
    Dim arr(size) As Integer
    Dim i, j, temp As Integer 'Code to get value of array elements
    For i = 0 To size arr(i) = CInt(InputBox("Enter value of Elelment "& i+1))
    Next 'Code to display array elements in original order
    For i = 0 To size txtOrig.Text = txtOrig.Text & arr(i) & vbNewLine
    Next 'Code to arrange array elements in Ascending order
    For i = 0 To size
        For j = 0 To size - 1
            If arr(j) > arr(j + 1) Then
                temp = arr(j)
                arr(j) = arr(j + 1)
                arr(j + 1) = temp
            End If
        Next
    Next 'Code to display array element in Ascending order
    For i = 0 To size txtAsc.Text &= arr(i) & vbNewLine
    Next 'Code to arrange array elements in descending order
    For i = 0 To size
        For j = 0 To size - 1
            If arr(j) < arr(j + 1) Then
                temp = arr(j)
                arr(j) = arr(j + 1)
                arr(j + 1) = temp
            End If
        Next
    Next 'Code to display array element in descending order
    For i = 0 To size txtDes.Text &= arr(i) & vbNewLine
    Next
End Sub
End Class
