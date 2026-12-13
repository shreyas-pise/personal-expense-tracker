<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dasboard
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
        Button1 = New Button()
        Panel1 = New Panel()
        Button6 = New Button()
        PictureBox1 = New PictureBox()
        lblWelcome = New Label()
        Button7 = New Button()
        btnLogout = New Button()
        Button4 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        ListView1 = New ListView()
        Panel3 = New Panel()
        Button5 = New Button()
        Label1 = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(-3, 127)
        Button1.Name = "Button1"
        Button1.Size = New Size(250, 41)
        Button1.TabIndex = 0
        Button1.Text = "Income"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkOrchid
        Panel1.Controls.Add(Button6)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(lblWelcome)
        Panel1.Controls.Add(Button7)
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(Button4)
        Panel1.Controls.Add(Button3)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(ListView1)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(250, 493)
        Panel1.TabIndex = 11
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(0, 371)
        Button6.Name = "Button6"
        Button6.Size = New Size(250, 41)
        Button6.TabIndex = 8
        Button6.Text = "Savings Goal"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.istockphoto_1095289632_612x612
        PictureBox1.Location = New Point(12, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(32, 32)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.White
        lblWelcome.Location = New Point(61, 16)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(87, 23)
        lblWelcome.TabIndex = 6
        lblWelcome.Text = "Welcome"
        ' 
        ' Button7
        ' 
        Button7.Location = New Point(-3, 65)
        Button7.Name = "Button7"
        Button7.Size = New Size(250, 41)
        Button7.TabIndex = 5
        Button7.Text = "Profile"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Crimson
        btnLogout.BackgroundImage = My.Resources.Resources.download_power_on_off_white_button_icon_png_701751695034570myxdqcohgf_removebg_preview
        btnLogout.Font = New Font("Segoe UI Symbol", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(61, 435)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(116, 46)
        btnLogout.TabIndex = 4
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(-3, 312)
        Button4.Name = "Button4"
        Button4.Size = New Size(250, 41)
        Button4.TabIndex = 3
        Button4.Text = "To Buy List"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(-3, 251)
        Button3.Name = "Button3"
        Button3.Size = New Size(250, 41)
        Button3.TabIndex = 2
        Button3.Text = "Reports"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(-3, 191)
        Button2.Name = "Button2"
        Button2.Size = New Size(250, 41)
        Button2.TabIndex = 1
        Button2.Text = "Expense"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' ListView1
        ' 
        ListView1.Location = New Point(12, 9)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(165, 38)
        ListView1.TabIndex = 9
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.GhostWhite
        Panel3.Location = New Point(271, 50)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(555, 419)
        Panel3.TabIndex = 13
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.DarkOrchid
        Button5.FlatStyle = FlatStyle.Flat
        Button5.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button5.ForeColor = Color.White
        Button5.Location = New Point(784, 0)
        Button5.Name = "Button5"
        Button5.Size = New Size(55, 29)
        Button5.TabIndex = 18
        Button5.Text = "X"
        Button5.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(454, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(147, 32)
        Label1.TabIndex = 17
        Label1.Text = "Dashboard"
        ' 
        ' Dasboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkOrchid
        ClientSize = New Size(838, 493)
        Controls.Add(Button5)
        Controls.Add(Label1)
        Controls.Add(Panel3)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Dasboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dasboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button6 As Button
    Friend WithEvents ListView1 As ListView
End Class
