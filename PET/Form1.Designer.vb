<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        ListView1 = New ListView()
        PictureBox1 = New PictureBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        btnLogin = New Button()
        Button3 = New Button()
        Label1 = New Label()
        ListView2 = New ListView()
        lnkCreateAccount = New Label()
        Label3 = New Label()
        Label4 = New Label()
        chkShowPassword = New CheckBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ListView1
        ' 
        ListView1.BackColor = Color.White
        ListView1.Location = New Point(257, 124)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(342, 350)
        ListView1.TabIndex = 0
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(369, 60)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(122, 101)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Location = New Point(342, 225)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(209, 27)
        txtUsername.TabIndex = 2
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Location = New Point(342, 289)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(209, 27)
        txtPassword.TabIndex = 3
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(285, 218)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(35, 32)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 4
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(285, 289)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(35, 32)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 5
        PictureBox3.TabStop = False
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.DarkOrchid
        btnLogin.Cursor = Cursors.Hand
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(369, 379)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(111, 41)
        btnLogin.TabIndex = 6
        btnLogin.Text = "Sign In"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.DarkOrchid
        Button3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = Color.White
        Button3.Location = New Point(799, 1)
        Button3.Name = "Button3"
        Button3.Size = New Size(41, 29)
        Button3.TabIndex = 10
        Button3.Text = "X"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.DarkOrchid
        Label1.Font = New Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(382, 4)
        Label1.Name = "Label1"
        Label1.Size = New Size(89, 35)
        Label1.TabIndex = 7
        Label1.Text = "Login"
        ' 
        ' ListView2
        ' 
        ListView2.BackColor = Color.DarkOrchid
        ListView2.ForeColor = Color.White
        ListView2.Location = New Point(2, 1)
        ListView2.Name = "ListView2"
        ListView2.Size = New Size(838, 282)
        ListView2.TabIndex = 11
        ListView2.UseCompatibleStateImageBehavior = False
        ' 
        ' lnkCreateAccount
        ' 
        lnkCreateAccount.AutoSize = True
        lnkCreateAccount.Cursor = Cursors.Hand
        lnkCreateAccount.Font = New Font("Trebuchet MS", 10.2F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        lnkCreateAccount.ForeColor = Color.DarkOrchid
        lnkCreateAccount.Location = New Point(342, 423)
        lnkCreateAccount.Name = "lnkCreateAccount"
        lnkCreateAccount.Size = New Size(173, 23)
        lnkCreateAccount.TabIndex = 12
        lnkCreateAccount.Text = "Create New Account"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(342, 202)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 19)
        Label3.TabIndex = 13
        Label3.Text = "UserName"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(342, 267)
        Label4.Name = "Label4"
        Label4.Size = New Size(74, 19)
        Label4.TabIndex = 14
        Label4.Text = "Password"
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Location = New Point(419, 322)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(132, 24)
        chkShowPassword.TabIndex = 15
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(838, 493)
        Controls.Add(chkShowPassword)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(lnkCreateAccount)
        Controls.Add(Button3)
        Controls.Add(Label1)
        Controls.Add(btnLogin)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(PictureBox1)
        Controls.Add(ListView1)
        Controls.Add(ListView2)
        FormBorderStyle = FormBorderStyle.None
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Registration"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents ListView1 As ListView
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents ListView2 As ListView
    Friend WithEvents lnkCreateAccount As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents chkShowPassword As CheckBox

End Class
