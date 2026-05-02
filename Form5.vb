Imports System.Drawing.Text

Public Class Form5



    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label1.Text = "مرحبا " & Class1.Username & " في السؤال الأول 
العصر القديم     "
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "العصر الحجري" Then
            Class1.FinalScore += 2
        End If
        Form6.Show()
        Me.Hide()
    End Sub

    Private Sub Form5_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class