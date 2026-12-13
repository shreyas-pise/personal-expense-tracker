<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class adminprofile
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
        dtpDOB = New DateTimePicker()
        cmbRole = New ComboBox()
        cmbGender = New ComboBox()
        txtMobile = New TextBox()
        txtPassword = New TextBox()
        txtUsername = New TextBox()
        txtEmail = New TextBox()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        chkShowPassword = New CheckBox()
        SuspendLayout()
        ' 
        ' dtpDOB
        ' 
        dtpDOB.Enabled = False
        dtpDOB.Location = New Point(105, 231)
        dtpDOB.Name = "dtpDOB"
        dtpDOB.Size = New Size(159, 27)
        dtpDOB.TabIndex = 34
        ' 
        ' cmbRole
        ' 
        cmbRole.Enabled = False
        cmbRole.FormattingEnabled = True
        cmbRole.Location = New Point(378, 230)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(159, 28)
        cmbRole.TabIndex = 33
        ' 
        ' cmbGender
        ' 
        cmbGender.Enabled = False
        cmbGender.FormattingEnabled = True
        cmbGender.Location = New Point(105, 160)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(159, 28)
        cmbGender.TabIndex = 32
        ' 
        ' txtMobile
        ' 
        txtMobile.Enabled = False
        txtMobile.Location = New Point(378, 161)
        txtMobile.Name = "txtMobile"
        txtMobile.Size = New Size(159, 27)
        txtMobile.TabIndex = 31
        ' 
        ' txtPassword
        ' 
        txtPassword.Enabled = False
        txtPassword.Location = New Point(105, 295)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(159, 27)
        txtPassword.TabIndex = 30
        ' 
        ' txtUsername
        ' 
        txtUsername.Enabled = False
        txtUsername.Location = New Point(105, 79)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(159, 27)
        txtUsername.TabIndex = 29
        ' 
        ' txtEmail
        ' 
        txtEmail.Enabled = False
        txtEmail.Location = New Point(378, 75)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(159, 27)
        txtEmail.TabIndex = 28
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(18, 298)
        Label8.Name = "Label8"
        Label8.Size = New Size(70, 20)
        Label8.TabIndex = 26
        Label8.Text = "Password"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(302, 234)
        Label7.Name = "Label7"
        Label7.Size = New Size(39, 20)
        Label7.TabIndex = 25
        Label7.Text = "Role"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(291, 164)
        Label6.Name = "Label6"
        Label6.Size = New Size(83, 20)
        Label6.TabIndex = 24
        Label6.Text = "Mobile No."
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(302, 82)
        Label5.Name = "Label5"
        Label5.Size = New Size(46, 20)
        Label5.TabIndex = 23
        Label5.Text = "Email"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(22, 234)
        Label4.Name = "Label4"
        Label4.Size = New Size(40, 20)
        Label4.TabIndex = 22
        Label4.Text = "DOB"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(10, 163)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 20)
        Label3.TabIndex = 21
        Label3.Text = "Gender"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(10, 82)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 20)
        Label2.TabIndex = 20
        Label2.Text = "UserName"
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Location = New Point(120, 344)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(132, 24)
        chkShowPassword.TabIndex = 35
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' adminprofile
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(555, 419)
        Controls.Add(chkShowPassword)
        Controls.Add(dtpDOB)
        Controls.Add(cmbRole)
        Controls.Add(cmbGender)
        Controls.Add(txtMobile)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(txtEmail)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        FormBorderStyle = FormBorderStyle.None
        Name = "adminprofile"
        Text = "adminprofile"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents txtMobile As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents chkShowPassword As CheckBox
End Class
