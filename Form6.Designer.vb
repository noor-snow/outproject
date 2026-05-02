<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Button1 = New Button()
        Button2 = New Button()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton3 = New RadioButton()
        RadioButton4 = New RadioButton()
        Label2 = New Label()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(67, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 25)
        Label1.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(973, 481)
        Button1.Name = "Button1"
        Button1.Size = New Size(193, 65)
        Button1.TabIndex = 5
        Button1.Text = "Next qustion"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(156, 490)
        Button2.Name = "Button2"
        Button2.Size = New Size(147, 47)
        Button2.TabIndex = 6
        Button2.Text = "Return"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Font = New Font("Microsoft Sans Serif", 18F)
        RadioButton1.Location = New Point(1020, 173)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(217, 44)
        RadioButton1.TabIndex = 8
        RadioButton1.TabStop = True
        RadioButton1.Text = "توت عنخ آمون"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Font = New Font("Microsoft Sans Serif", 18F)
        RadioButton2.Location = New Point(1031, 229)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(207, 44)
        RadioButton2.TabIndex = 9
        RadioButton2.TabStop = True
        RadioButton2.Text = "رمسيس الثاني"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Font = New Font("Microsoft Sans Serif", 18F)
        RadioButton3.Location = New Point(1136, 281)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(102, 44)
        RadioButton3.TabIndex = 10
        RadioButton3.TabStop = True
        RadioButton3.Text = "خوفو"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' RadioButton4
        ' 
        RadioButton4.AutoSize = True
        RadioButton4.Font = New Font("Microsoft Sans Serif", 18F)
        RadioButton4.Location = New Point(1034, 331)
        RadioButton4.Name = "RadioButton4"
        RadioButton4.Size = New Size(204, 44)
        RadioButton4.TabIndex = 11
        RadioButton4.TabStop = True
        RadioButton4.Text = "أمنتحب الرابع"
        RadioButton4.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(1018, 38)
        Label2.Name = "Label2"
        Label2.Size = New Size(201, 51)
        Label2.TabIndex = 12
        Label2.Text = "السؤال الأول"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(456, 101)
        Label3.Name = "Label3"
        Label3.Size = New Size(743, 41)
        Label3.TabIndex = 13
        Label3.Text = "ما هو اسم الملك المصري الذي أمر ببناء الهرم الأكبر في الجيزة؟"
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.photo_2026_05_01_22_57_11
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1249, 644)
        Controls.Add(RadioButton4)
        Controls.Add(RadioButton3)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label1)
        Name = "Form6"
        Text = "Form6"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
