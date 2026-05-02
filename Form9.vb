Imports System.Formats.Asn1.AsnWriter
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class Form9
    Public Shared username As String

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click, Label3.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.Text = "الذكاء الاصطناعي التوليدي" Then
            Class1.FinalScore += 2
        End If
        Form10.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form8.Show()
        Me.Hide()
    End Sub
End Class