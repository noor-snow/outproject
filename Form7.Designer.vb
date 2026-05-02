<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Label2 = New Label()
        Button2 = New Button()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        CheckBox4 = New CheckBox()
        CheckBox5 = New CheckBox()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(1000, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(211, 51)
        Label1.TabIndex = 0
        Label1.Text = "السؤال الثالث"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(979, 456)
        Button1.Name = "Button1"
        Button1.Size = New Size(153, 59)
        Button1.TabIndex = 1
        Button1.Text = "Next"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(392, 83)
        Label2.Name = "Label2"
        Label2.Size = New Size(830, 41)
        Label2.TabIndex = 2
        Label2.Text = "أي من هذه الأحداث أو الشخصيات ارتبطت بالعصر الروماني في مصر؟"
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(154, 473)
        Button2.Name = "Button2"
        Button2.Size = New Size(125, 42)
        Button2.TabIndex = 3
        Button2.Text = "Return"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox1.Location = New Point(923, 164)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(288, 37)
        CheckBox1.TabIndex = 4
        CheckBox1.Text = "فتح عمرو بن العاص لمصر"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Font = New Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox2.Location = New Point(945, 207)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(266, 37)
        CheckBox2.TabIndex = 5
        CheckBox2.Text = "ظهور المسيحية في مصر"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Font = New Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox3.Location = New Point(613, 250)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(609, 37)
        CheckBox3.TabIndex = 6
        CheckBox3.Text = "دخول مصر تحت حكم الإمبراطورية الرومانية بعد وفاة كليوباترا"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' CheckBox4
        ' 
        CheckBox4.AutoSize = True
        CheckBox4.Font = New Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox4.Location = New Point(969, 293)
        CheckBox4.Name = "CheckBox4"
        CheckBox4.Size = New Size(253, 37)
        CheckBox4.TabIndex = 7
        CheckBox4.Text = "تأسيس مدينة الإسكندرية"
        CheckBox4.UseVisualStyleBackColor = True
        ' 
        ' CheckBox5
        ' 
        CheckBox5.AutoSize = True
        CheckBox5.Font = New Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox5.Location = New Point(1052, 336)
        CheckBox5.Name = "CheckBox5"
        CheckBox5.Size = New Size(170, 37)
        CheckBox5.TabIndex = 8
        CheckBox5.Text = "بناء هرم خوفو"
        CheckBox5.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Lucida Handwriting", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(72, 97)
        Label3.Name = "Label3"
        Label3.Size = New Size(237, 52)
        Label3.TabIndex = 9
        Label3.Text = "Greek Era"
        ' 
        ' Form7
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.photo_2026_05_01_23_57_09
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1273, 585)
        Controls.Add(Label3)
        Controls.Add(CheckBox5)
        Controls.Add(CheckBox4)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Controls.Add(Button2)
        Controls.Add(Label2)
        Controls.Add(Button1)
        Controls.Add(Label1)
        Name = "Form7"
        Text = "Form7"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox4 As CheckBox
    Friend WithEvents CheckBox5 As CheckBox
    Friend WithEvents Label3 As Label
End Class
