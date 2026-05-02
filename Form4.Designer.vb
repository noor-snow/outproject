<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Button1 = New Button()
        Label2 = New Label()
        Label4 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(504, 221)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 27)
        Label1.TabIndex = 0
        Label1.Text = "ادخل الاسم"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(260, 217)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(225, 31)
        TextBox1.TabIndex = 7
        ' 
        ' Button1
        ' 
        Button1.BackgroundImage = My.Resources.Resources.photo_2026_04_28_23_26_041
        Button1.BackgroundImageLayout = ImageLayout.Stretch
        Button1.Font = New Font("Goudy Stout", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ActiveCaptionText
        Button1.Location = New Point(295, 281)
        Button1.Name = "Button1"
        Button1.Size = New Size(190, 112)
        Button1.TabIndex = 8
        Button1.Text = "ابدأ"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Comic Sans MS", 18F, FontStyle.Strikeout, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ActiveCaptionText
        Label2.Location = New Point(161, 137)
        Label2.Name = "Label2"
        Label2.Size = New Size(465, 51)
        Label2.TabIndex = 9
        Label2.Text = "Welcome dear participant!"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Traditional Arabic", 36F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(232, 41)
        Label4.Name = "Label4"
        Label4.Size = New Size(336, 111)
        Label4.TabIndex = 11
        Label4.Text = "رحلة عبر الزمن"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LimeGreen
        ClientSize = New Size(831, 450)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(Button1)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        Name = "Form4"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
End Class
