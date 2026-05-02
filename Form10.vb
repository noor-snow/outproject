Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class Form10
    Public Shared username As String


    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim score As Integer = Class1.FinalScore

        Label1.Text = " درجتك النهائية هي: " & score.ToString() & Class1.Username

        If score < 5 Then
            MsgBox("عليك دراسة التاريخ!")
            PictureBox1.Image = Image.FromFile("C:\Users\USER\Downloads\Telegram Desktop\photo_2026-05-02_20-45-06.jpg")
            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
            Label2.Text = "تاريخك ضعيف جداً، حاول تحسين معلوماتك التاريخية! " & Class1.Username
            Label2.Visible = True
        ElseIf score >= 5 And score < 10 Then
            MsgBox("ابن خلدون أهذا أنت؟؟")
            PictureBox1.Image = Image.FromFile("C:\Users\USER\Downloads\Telegram Desktop\photo_2026-05-02_20-56-52.jpg")
            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
            Label2.Text = "تاريخك جيد، لكن لا زال هناك مجال للتحسين! " & Class1.Username
            Label2.Visible = True
        ElseIf score = 10 Then
            MsgBox("سيد السفر عبر الزمن!")
            PictureBox1.Image = Image.FromFile("C:\Users\USER\Downloads\Telegram Desktop\photo_2026-05-02_20-56-55.jpg")
            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
            Label2.Text = "تاريخك ممتاز، أنت سيد السفر عبر الزمن! " & Class1.Username
            Label2.Visible = True
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
    End Sub
End Class