Public Class Form3
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "1" Then
            PictureBox1.Visible = True
            PictureBox1.Size = New Size(500, 300)
            PictureBox1.Location = New Point(100, 50)
            PictureBox2.Visible = False
            PictureBox3.Visible = False
            PictureBox4.Visible = False
            PictureBox5.Visible = False
        ElseIf TextBox1.Text = "2" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = True
            PictureBox1.Size = New Size(200, 200)
            PictureBox2.Size = New Size(200, 200)
            PictureBox1.Location = New Point(50, 50)
            PictureBox2.Location = New Point(300, 50)
            PictureBox3.Visible = False
            PictureBox4.Visible = False
            PictureBox5.Visible = False
        ElseIf TextBox1.Text = "3" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = True
            PictureBox3.Visible = True
            PictureBox1.Size = New Size(133, 133)
            PictureBox2.Size = New Size(133, 133)
            PictureBox3.Size = New Size(133, 133)
            PictureBox1.Location = New Point(50, 50)
            PictureBox2.Location = New Point(200, 50)
            PictureBox3.Location = New Point(350, 50)
            PictureBox4.Visible = False
            PictureBox5.Visible = False
        ElseIf TextBox1.Text = "4" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = True
            PictureBox3.Visible = True
            PictureBox4.Visible = True
            PictureBox1.Size = New Size(100, 100)
            PictureBox2.Size = New Size(100, 100)
            PictureBox3.Size = New Size(100, 100)
            PictureBox4.Size = New Size(100, 100)
            PictureBox1.Location = New Point(50, 50)
            PictureBox2.Location = New Point(200, 50)
            PictureBox3.Location = New Point(350, 50)
            PictureBox4.Location = New Point(50, 200)
            PictureBox5.Visible = False
        ElseIf TextBox1.Text = "5" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = True
            PictureBox3.Visible = True
            PictureBox4.Visible = True
            PictureBox5.Visible = True
            PictureBox1.Size = New Size(133, 133)
            PictureBox2.Size = New Size(133, 133)
            PictureBox3.Size = New Size(133, 133)
            PictureBox4.Size = New Size(133, 133)
            PictureBox5.Size = New Size(133, 133)
            PictureBox1.Location = New Point(50, 50)
            PictureBox2.Location = New Point(200, 50)
            PictureBox3.Location = New Point(350, 50)
            PictureBox4.Location = New Point(499, 50)
            PictureBox5.Location = New Point(640, 50)



        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click

    End Sub
End Class