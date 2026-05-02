<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form5
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form5))
        Label2 = New Label()
        TextBox1 = New TextBox()
        Label3 = New Label()
        Button1 = New Button()
        Label1 = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        Timer1 = New Timer(components)
        Button2 = New Button()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(1047, 42)
        Label2.Name = "Label2"
        Label2.Size = New Size(201, 51)
        Label2.TabIndex = 1
        Label2.Text = "السؤال الأول"
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = SystemColors.InactiveCaption
        TextBox1.ForeColor = SystemColors.ActiveCaptionText
        TextBox1.Location = New Point(773, 164)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(272, 31)
        TextBox1.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(705, 103)
        Label3.Name = "Label3"
        Label3.Size = New Size(501, 41)
        Label3.TabIndex = 3
        Label3.Text = "ما هو العصر الذي عاش فيه الانسان القديم؟"
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ActiveCaption
        Button1.Location = New Point(1009, 409)
        Button1.Name = "Button1"
        Button1.Size = New Size(197, 80)
        Button1.TabIndex = 4
        Button1.Text = "Next Qustion"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(180, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(127, 51)
        Label1.TabIndex = 5
        Label1.Text = "Label1"
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(167, 409)
        Button2.Name = "Button2"
        Button2.Size = New Size(140, 34)
        Button2.TabIndex = 6
        Button2.Text = "Return to main"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Form5
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1260, 692)
        Controls.Add(Button2)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(TextBox1)
        Controls.Add(Label2)
        Name = "Form5"
        Text = "Form6"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Button2 As Button
End Class
