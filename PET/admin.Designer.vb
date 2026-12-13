<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class admin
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
        Panel1 = New Panel()
        lblWelcome = New Label()
        PictureBox1 = New PictureBox()
        btnLogout = New Button()
        Button1 = New Button()
        Button5 = New Button()
        Button7 = New Button()
        Panel3 = New Panel()
        Label1 = New Label()
        btnClose = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkTurquoise
        Panel1.Controls.Add(lblWelcome)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(Button5)
        Panel1.Controls.Add(Button7)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(250, 493)
        Panel1.TabIndex = 0
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.White
        lblWelcome.Location = New Point(72, 27)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(79, 20)
        lblWelcome.TabIndex = 10
        lblWelcome.Text = "Welcome"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.kisspng_social_media_marketing_business_social_group_icon_facebook_black_and_white_5b5e9095098c93_8787309615329240530391_removebg_preview
        PictureBox1.Location = New Point(12, 13)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(65, 43)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Crimson
        btnLogout.BackgroundImage = My.Resources.Resources.download_power_on_off_white_button_icon_png_701751695034570myxdqcohgf_removebg_preview
        btnLogout.Font = New Font("Segoe UI Symbol", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(63, 388)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(116, 46)
        btnLogout.TabIndex = 9
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.AntiqueWhite
        Button1.Location = New Point(0, 232)
        Button1.Name = "Button1"
        Button1.Size = New Size(250, 45)
        Button1.TabIndex = 8
        Button1.Text = "Registrations"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.DarkOrchid
        Button5.FlatStyle = FlatStyle.Flat
        Button5.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button5.ForeColor = Color.White
        Button5.Location = New Point(536, 27)
        Button5.Name = "Button5"
        Button5.Size = New Size(55, 29)
        Button5.TabIndex = 6
        Button5.Text = "X"
        Button5.UseVisualStyleBackColor = False
        ' 
        ' Button7
        ' 
        Button7.BackColor = Color.AntiqueWhite
        Button7.Location = New Point(0, 171)
        Button7.Name = "Button7"
        Button7.Size = New Size(250, 45)
        Button7.TabIndex = 7
        Button7.Text = "Profile"
        Button7.UseVisualStyleBackColor = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.GhostWhite
        Panel3.Location = New Point(271, 52)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(555, 419)
        Panel3.TabIndex = 14
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Navy
        Label1.Location = New Point(455, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(147, 32)
        Label1.TabIndex = 15
        Label1.Text = "Dashboard"
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.DarkTurquoise
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClose.ForeColor = Color.White
        btnClose.Location = New Point(785, 0)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(55, 29)
        btnClose.TabIndex = 16
        btnClose.Text = "X"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' admin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(838, 493)
        Controls.Add(btnClose)
        Controls.Add(Label1)
        Controls.Add(Panel3)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "admin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "admin"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button5 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents lblWelcome As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
