<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class reports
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
        dtpFrom = New DateTimePicker()
        dtpTo = New DateTimePicker()
        btnLoad = New Button()
        cmbReportType = New ComboBox()
        dgvReport = New DataGridView()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        CType(dgvReport, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sans Serif Collection", 16.1999989F, FontStyle.Bold)
        Label1.Location = New Point(190, -18)
        Label1.Name = "Label1"
        Label1.Size = New Size(145, 91)
        Label1.TabIndex = 2
        Label1.Text = "Reports"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(26, 45)
        Label2.Name = "Label2"
        Label2.Size = New Size(121, 28)
        Label2.TabIndex = 3
        Label2.Text = "Report Type:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(203, 45)
        Label3.Name = "Label3"
        Label3.Size = New Size(108, 28)
        Label3.TabIndex = 5
        Label3.Text = "From Date:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(425, 45)
        Label4.Name = "Label4"
        Label4.Size = New Size(82, 28)
        Label4.TabIndex = 6
        Label4.Text = "To Date:"
        ' 
        ' dtpFrom
        ' 
        dtpFrom.Location = New Point(189, 77)
        dtpFrom.Name = "dtpFrom"
        dtpFrom.Size = New Size(146, 27)
        dtpFrom.TabIndex = 7
        ' 
        ' dtpTo
        ' 
        dtpTo.Location = New Point(389, 77)
        dtpTo.Name = "dtpTo"
        dtpTo.Size = New Size(141, 27)
        dtpTo.TabIndex = 8
        ' 
        ' btnLoad
        ' 
        btnLoad.BackColor = Color.DarkOrchid
        btnLoad.ForeColor = Color.White
        btnLoad.Location = New Point(425, 120)
        btnLoad.Name = "btnLoad"
        btnLoad.Size = New Size(94, 29)
        btnLoad.TabIndex = 9
        btnLoad.Text = "Load"
        btnLoad.UseVisualStyleBackColor = False
        ' 
        ' cmbReportType
        ' 
        cmbReportType.FormattingEnabled = True
        cmbReportType.Location = New Point(12, 79)
        cmbReportType.Name = "cmbReportType"
        cmbReportType.Size = New Size(151, 28)
        cmbReportType.TabIndex = 10
        ' 
        ' dgvReport
        ' 
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReport.Location = New Point(66, 171)
        dgvReport.Name = "dgvReport"
        dgvReport.RowHeadersWidth = 51
        dgvReport.Size = New Size(427, 187)
        dgvReport.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(26, 373)
        Label5.Name = "Label5"
        Label5.Size = New Size(13, 20)
        Label5.TabIndex = 12
        Label5.Text = " "
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(229, 373)
        Label6.Name = "Label6"
        Label6.Size = New Size(13, 20)
        Label6.TabIndex = 13
        Label6.Text = " "
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(403, 373)
        Label7.Name = "Label7"
        Label7.Size = New Size(13, 20)
        Label7.TabIndex = 14
        Label7.Text = " "
        ' 
        ' Reports
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(573, 419)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(dgvReport)
        Controls.Add(cmbReportType)
        Controls.Add(btnLoad)
        Controls.Add(dtpTo)
        Controls.Add(dtpFrom)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Reports"
        Text = "reports"
        CType(dgvReport, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents btnLoad As Button
    Friend WithEvents cmbReportType As ComboBox
    Friend WithEvents dgvReport As DataGridView
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
End Class
