<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form9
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form9))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        ComboBox1 = New ComboBox()
        Label4 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(1060, 47)
        Label1.Name = "Label1"
        Label1.Size = New Size(207, 46)
        Label1.TabIndex = 0
        Label1.Text = "السؤال الخامس"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 16F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(506, 105)
        Label2.Name = "Label2"
        Label2.Size = New Size(761, 36)
        Label2.TabIndex = 1
        Label2.Text = "ما اسم التقنية التي تستخدم الذكاء الاصطناعي لإنشاء صور أو نصوص أو "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 16F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(831, 141)
        Label3.Name = "Label3"
        Label3.Size = New Size(436, 36)
        Label3.TabIndex = 2
        Label3.Text = "أصوات بشكل تلقائي في المستقبل القريب؟"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(77, 436)
        Button1.Name = "Button1"
        Button1.Size = New Size(112, 34)
        Button1.TabIndex = 4
        Button1.Text = "Return"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(1092, 454)
        Button2.Name = "Button2"
        Button2.Size = New Size(129, 34)
        Button2.TabIndex = 5
        Button2.Text = "صفحة النتيجة"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"الذكاء الاصطناعي التوليدي", "البريد الإلكتروني", "التلفاز التقليدي", "الأقمار الصناعية"})
        ComboBox1.Location = New Point(999, 217)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(234, 33)
        ComboBox1.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Lucida Handwriting", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(77, 106)
        Label4.Name = "Label4"
        Label4.Size = New Size(255, 144)
        Label4.TabIndex = 0
        Label4.Text = "Welcome To" & vbCrLf & "The Future" & vbCrLf & vbCrLf
        ' 
        ' Form9
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1279, 562)
        Controls.Add(Label4)
        Controls.Add(ComboBox1)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form9"
        Text = "Form9"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label4 As Label
End Class
