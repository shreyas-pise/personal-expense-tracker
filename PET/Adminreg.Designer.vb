<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Adminreg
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
        btnApprove = New Button()
        dgvPendingUsers = New DataGridView()
        btnReject = New Button()
        CType(dgvPendingUsers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnApprove
        ' 
        btnApprove.Location = New Point(128, 307)
        btnApprove.Name = "btnApprove"
        btnApprove.Size = New Size(94, 29)
        btnApprove.TabIndex = 0
        btnApprove.Text = "Approve"
        btnApprove.UseVisualStyleBackColor = True
        ' 
        ' dgvPendingUsers
        ' 
        dgvPendingUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPendingUsers.Location = New Point(28, 23)
        dgvPendingUsers.Name = "dgvPendingUsers"
        dgvPendingUsers.RowHeadersWidth = 51
        dgvPendingUsers.Size = New Size(486, 231)
        dgvPendingUsers.TabIndex = 1
        ' 
        ' btnReject
        ' 
        btnReject.Location = New Point(277, 307)
        btnReject.Name = "btnReject"
        btnReject.Size = New Size(94, 29)
        btnReject.TabIndex = 2
        btnReject.Text = "Reject"
        btnReject.UseVisualStyleBackColor = True
        ' 
        ' Adminreg
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(555, 419)
        Controls.Add(btnReject)
        Controls.Add(dgvPendingUsers)
        Controls.Add(btnApprove)
        FormBorderStyle = FormBorderStyle.None
        Name = "Adminreg"
        Text = "Adminreg"
        CType(dgvPendingUsers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnApprove As Button
    Friend WithEvents dgvPendingUsers As DataGridView
    Friend WithEvents btnReject As Button
End Class
