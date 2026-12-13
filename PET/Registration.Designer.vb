<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Registration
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Registration))
        ListView1 = New ListView()
        Button1 = New Button()
        Label1 = New Label()
        ListView2 = New ListView()
        Label2 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        txtUsername = New TextBox()
        txtMobile = New TextBox()
        txtEmail = New TextBox()
        txtPassword = New TextBox()
        dtpDOB = New DateTimePicker()
        btnRegister = New Button()
        PictureBox1 = New PictureBox()
        cmbRole = New ComboBox()
        cmbGender = New ComboBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ListView1
        ' 
        ListView1.BackColor = Color.DarkOrchid
        ListView1.Location = New Point(1, -1)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(839, 285)
        ListView1.TabIndex = 0
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DarkOrchid
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = Color.White
        Button1.Location = New Point(788, -1)
        Button1.Name = "Button1"
        Button1.Size = New Size(52, 29)
        Button1.TabIndex = 1
        Button1.Text = "X"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.DarkOrchid
        Label1.Font = New Font("Rockwell", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(342, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(186, 33)
        Label1.TabIndex = 2
        Label1.Text = "Registration"
        ' 
        ' ListView2
        ' 
        ListView2.Location = New Point(93, 142)
        ListView2.Name = "ListView2"
        ListView2.Size = New Size(686, 319)
        ListView2.TabIndex = 9
        ListView2.UseCompatibleStateImageBehavior = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(136, 184)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 20)
        Label2.TabIndex = 10
        Label2.Text = "UserName"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(118, 243)
        Label4.Name = "Label4"
        Label4.Size = New Size(96, 20)
        Label4.TabIndex = 12
        Label4.Text = "Date Of Birth"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(109, 297)
        Label5.Name = "Label5"
        Label5.Size = New Size(114, 20)
        Label5.TabIndex = 13
        Label5.Text = "Mobile Number"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(453, 180)
        Label6.Name = "Label6"
        Label6.Size = New Size(51, 20)
        Label6.TabIndex = 14
        Label6.Text = "EMAIL"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(136, 365)
        Label7.Name = "Label7"
        Label7.Size = New Size(57, 20)
        Label7.TabIndex = 15
        Label7.Text = "Gender"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(440, 238)
        Label8.Name = "Label8"
        Label8.Size = New Size(88, 20)
        Label8.TabIndex = 16
        Label8.Text = "Account type: User"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(453, 297)
        Label9.Name = "Label9"
        Label9.Size = New Size(70, 20)
        Label9.TabIndex = 17
        Label9.Text = "Password"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(238, 177)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(155, 27)
        txtUsername.TabIndex = 18
        ' 
        ' txtMobile
        ' 
        txtMobile.Location = New Point(238, 290)
        txtMobile.Name = "txtMobile"
        txtMobile.Size = New Size(155, 27)
        txtMobile.TabIndex = 21
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(536, 173)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(155, 27)
        txtEmail.TabIndex = 22
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(536, 294)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(155, 27)
        txtPassword.TabIndex = 25
        ' 
        ' dtpDOB
        ' 
        dtpDOB.Location = New Point(238, 238)
        dtpDOB.Name = "dtpDOB"
        dtpDOB.Size = New Size(155, 27)
        dtpDOB.TabIndex = 26
        ' 
        ' btnRegister
        ' 
        btnRegister.BackColor = Color.DarkOrchid
        btnRegister.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRegister.ForeColor = Color.White
        btnRegister.Location = New Point(379, 407)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(111, 39)
        btnRegister.TabIndex = 29
        btnRegister.Text = "Sign Up"
        btnRegister.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(379, 55)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(111, 106)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 30
        PictureBox1.TabStop = False
        ' 
        ' cmbRole
        ' 
        cmbRole.FormattingEnabled = True
        cmbRole.Enabled = False
        cmbRole.Items.AddRange(New Object() {"User"})
        cmbRole.Location = New Point(540, 235)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(151, 28)
        cmbRole.TabIndex = 31
        ' 
        ' cmbGender
        ' 
        cmbGender.FormattingEnabled = True
        cmbGender.Items.AddRange(New Object() {"Male", "Female", "Others"})
        cmbGender.Location = New Point(238, 357)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(151, 28)
        cmbGender.TabIndex = 31
        ' 
        ' Registration
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(838, 493)
        Controls.Add(cmbGender)
        Controls.Add(cmbRole)
        Controls.Add(PictureBox1)
        Controls.Add(btnRegister)
        Controls.Add(dtpDOB)
        Controls.Add(txtPassword)
        Controls.Add(txtEmail)
        Controls.Add(txtMobile)
        Controls.Add(txtUsername)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(ListView2)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Controls.Add(ListView1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Registration"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Registration"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ListView1 As ListView
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents ListView2 As ListView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtlname As TextBox
    Friend WithEvents txtMobile As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents btnRegister As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents cmbGender As ComboBox
End Class
