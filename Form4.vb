Public Class Form4
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Class1.Username = TextBox1.Text

        Form5.Show()
        Me.Hide()

    End Sub

End Class