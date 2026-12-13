<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class userprofile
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
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        txtUserID = New TextBox()
        txtEmail = New TextBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        txtMobile = New TextBox()
        cmbGender = New ComboBox()
        cmbRole = New ComboBox()
        dtpDOB = New DateTimePicker()
        chkShowPassword = New CheckBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(22, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(57, 20)
        Label1.TabIndex = 0
        Label1.Text = "User ID"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(22, 148)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 20)
        Label2.TabIndex = 1
        Label2.Text = "UserName"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(22, 229)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 20)
        Label3.TabIndex = 2
        Label3.Text = "Gender"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(34, 300)
        Label4.Name = "Label4"
        Label4.Size = New Size(40, 20)
        Label4.TabIndex = 3
        Label4.Text = "DOB"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(307, 63)
        Label5.Name = "Label5"
        Label5.Size = New Size(46, 20)
        Label5.TabIndex = 4
        Label5.Text = "Email"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(296, 145)
        Label6.Name = "Label6"
        Label6.Size = New Size(83, 20)
        Label6.TabIndex = 5
        Label6.Text = "Mobile No."
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(307, 229)
        Label7.Name = "Label7"
        Label7.Size = New Size(39, 20)
        Label7.TabIndex = 6
        Label7.Text = "Role"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(296, 300)
        Label8.Name = "Label8"
        Label8.Size = New Size(70, 20)
        Label8.TabIndex = 7
        Label8.Text = "Password"
        ' 
        ' txtUserID
        ' 
        txtUserID.Enabled = False
        txtUserID.Location = New Point(117, 60)
        txtUserID.Name = "txtUserID"
        txtUserID.Size = New Size(159, 27)
        txtUserID.TabIndex = 8
        ' 
        ' txtEmail
        ' 
        txtEmail.Enabled = False
        txtEmail.Location = New Point(383, 56)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(159, 27)
        txtEmail.TabIndex = 9
        ' 
        ' txtUsername
        ' 
        txtUsername.Enabled = False
        txtUsername.Location = New Point(117, 145)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(159, 27)
        txtUsername.TabIndex = 10
        ' 
        ' txtPassword
        ' 
        txtPassword.Enabled = False
        txtPassword.Location = New Point(383, 297)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(159, 27)
        txtPassword.TabIndex = 12
        ' 
        ' txtMobile
        ' 
        txtMobile.Enabled = False
        txtMobile.Location = New Point(383, 142)
        txtMobile.Name = "txtMobile"
        txtMobile.Size = New Size(159, 27)
        txtMobile.TabIndex = 15
        ' 
        ' cmbGender
        ' 
        cmbGender.Enabled = False
        cmbGender.FormattingEnabled = True
        cmbGender.Location = New Point(117, 226)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(159, 28)
        cmbGender.TabIndex = 16
        ' 
        ' cmbRole
        ' 
        cmbRole.Enabled = False
        cmbRole.FormattingEnabled = True
        cmbRole.Location = New Point(383, 229)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(159, 28)
        cmbRole.TabIndex = 17
        ' 
        ' dtpDOB
        ' 
        dtpDOB.Enabled = False
        dtpDOB.Location = New Point(117, 297)
        dtpDOB.Name = "dtpDOB"
        dtpDOB.Size = New Size(159, 27)
        dtpDOB.TabIndex = 18
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Location = New Point(395, 346)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(132, 24)
        chkShowPassword.TabIndex = 19
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' userprofile
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(573, 419)
        Controls.Add(chkShowPassword)
        Controls.Add(dtpDOB)
        Controls.Add(cmbRole)
        Controls.Add(cmbGender)
        Controls.Add(txtMobile)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(txtEmail)
        Controls.Add(txtUserID)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        ForeColor = SystemColors.ActiveCaptionText
        FormBorderStyle = FormBorderStyle.None
        Name = "userprofile"
        Text = "userprofile"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtUserID As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtMobile As TextBox
    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents chkShowPassword As CheckBox
End Class
