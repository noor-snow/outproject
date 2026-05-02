Public Class Form7
    Public Shared username As String

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If CheckBox1.Checked Then
            Class1.FinalScore += 1
        End If

        If CheckBox2.Checked Then
            Class1.FinalScore += 1
        End If
        Form8.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form6.Show()
        Me.Hide()
    End Sub
End Class