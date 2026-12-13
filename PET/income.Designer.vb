<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class income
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
        txtIncomeName = New TextBox()
        txtAmount = New TextBox()
        btnSubmit = New Button()
        lblTodayIncome = New Label()
        Label5 = New Label()
        Label6 = New Label()
        lblMonthIncome = New Label()
        Label8 = New Label()
        lblYearIncome = New Label()
        dtpIncomeDate = New DateTimePicker()
        Label10 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sans Serif Collection", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(214, -4)
        Label1.Name = "Label1"
        Label1.Size = New Size(140, 91)
        Label1.TabIndex = 0
        Label1.Text = "Income"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(94, 93)
        Label2.Name = "Label2"
        Label2.Size = New Size(109, 20)
        Label2.TabIndex = 1
        Label2.Text = "Income Name :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(106, 166)
        Label3.Name = "Label3"
        Label3.Size = New Size(69, 20)
        Label3.TabIndex = 2
        Label3.Text = "Amount :"
        ' 
        ' txtIncomeName
        ' 
        txtIncomeName.Location = New Point(238, 90)
        txtIncomeName.Name = "txtIncomeName"
        txtIncomeName.Size = New Size(173, 27)
        txtIncomeName.TabIndex = 3
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(238, 166)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(173, 27)
        txtAmount.TabIndex = 4
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.DarkOrchid
        btnSubmit.ForeColor = Color.White
        btnSubmit.Location = New Point(158, 224)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(114, 34)
        btnSubmit.TabIndex = 5
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' lblTodayIncome
        ' 
        lblTodayIncome.AutoSize = True
        lblTodayIncome.BackColor = Color.Khaki
        lblTodayIncome.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTodayIncome.ForeColor = Color.White
        lblTodayIncome.Location = New Point(37, 345)
        lblTodayIncome.Name = "lblTodayIncome"
        lblTodayIncome.Size = New Size(27, 31)
        lblTodayIncome.TabIndex = 6
        lblTodayIncome.Text = "₹"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(50, 314)
        Label5.Name = "Label5"
        Label5.Size = New Size(111, 20)
        Label5.TabIndex = 7
        Label5.Text = "Today's Income"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(214, 314)
        Label6.Name = "Label6"
        Label6.Size = New Size(114, 20)
        Label6.TabIndex = 8
        Label6.Text = "Month's Income"
        ' 
        ' lblMonthIncome
        ' 
        lblMonthIncome.AutoSize = True
        lblMonthIncome.BackColor = Color.Khaki
        lblMonthIncome.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMonthIncome.ForeColor = Color.White
        lblMonthIncome.Location = New Point(214, 345)
        lblMonthIncome.Name = "lblMonthIncome"
        lblMonthIncome.Size = New Size(27, 31)
        lblMonthIncome.TabIndex = 9
        lblMonthIncome.Text = "₹"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(395, 314)
        Label8.Name = "Label8"
        Label8.Size = New Size(99, 20)
        Label8.TabIndex = 10
        Label8.Text = "Year's Income"
        ' 
        ' lblYearIncome
        ' 
        lblYearIncome.AutoSize = True
        lblYearIncome.BackColor = Color.Khaki
        lblYearIncome.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblYearIncome.ForeColor = Color.White
        lblYearIncome.Location = New Point(384, 345)
        lblYearIncome.Name = "lblYearIncome"
        lblYearIncome.Size = New Size(27, 31)
        lblYearIncome.TabIndex = 11
        lblYearIncome.Text = "₹"
        ' 
        ' dtpIncomeDate
        ' 
        dtpIncomeDate.Location = New Point(238, 130)
        dtpIncomeDate.Name = "dtpIncomeDate"
        dtpIncomeDate.Size = New Size(173, 27)
        dtpIncomeDate.TabIndex = 26
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(113, 130)
        Label10.Name = "Label10"
        Label10.Size = New Size(48, 20)
        Label10.TabIndex = 25
        Label10.Text = "Date :"
        ' 
        ' income
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(573, 419)
        Controls.Add(dtpIncomeDate)
        Controls.Add(Label10)
        Controls.Add(lblYearIncome)
        Controls.Add(Label8)
        Controls.Add(lblMonthIncome)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(lblTodayIncome)
        Controls.Add(btnSubmit)
        Controls.Add(txtAmount)
        Controls.Add(txtIncomeName)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "income"
        Text = "income"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtIncomeName As TextBox
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents lblTodayIncome As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblMonthIncome As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblYearIncome As Label
    Friend WithEvents dtpIncomeDate As DateTimePicker
    Friend WithEvents Label10 As Label
End Class
