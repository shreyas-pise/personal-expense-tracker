<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Savings_goal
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
        txtGoalName = New TextBox()
        txtTargetAmount = New TextBox()
        dtpTarget = New DateTimePicker()
        txtAddAmount = New TextBox()
        btnAddGoal = New Button()
        btnUpdateSavings = New Button()
        Label1 = New Label()
        dgvGoals = New DataGridView()
        btnDeleteGoal = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        CType(dgvGoals, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtGoalName
        ' 
        txtGoalName.Location = New Point(124, 54)
        txtGoalName.Name = "txtGoalName"
        txtGoalName.Size = New Size(125, 27)
        txtGoalName.TabIndex = 0
        ' 
        ' txtTargetAmount
        ' 
        txtTargetAmount.Location = New Point(124, 100)
        txtTargetAmount.Name = "txtTargetAmount"
        txtTargetAmount.Size = New Size(125, 27)
        txtTargetAmount.TabIndex = 1
        ' 
        ' dtpTarget
        ' 
        dtpTarget.Location = New Point(382, 57)
        dtpTarget.Name = "dtpTarget"
        dtpTarget.Size = New Size(156, 27)
        dtpTarget.TabIndex = 2
        ' 
        ' txtAddAmount
        ' 
        txtAddAmount.Location = New Point(394, 103)
        txtAddAmount.Name = "txtAddAmount"
        txtAddAmount.Size = New Size(125, 27)
        txtAddAmount.TabIndex = 3
        ' 
        ' btnAddGoal
        ' 
        btnAddGoal.Location = New Point(204, 174)
        btnAddGoal.Name = "btnAddGoal"
        btnAddGoal.Size = New Size(94, 29)
        btnAddGoal.TabIndex = 4
        btnAddGoal.Text = "Add Goal"
        btnAddGoal.UseVisualStyleBackColor = True
        ' 
        ' btnUpdateSavings
        ' 
        btnUpdateSavings.Location = New Point(321, 174)
        btnUpdateSavings.Name = "btnUpdateSavings"
        btnUpdateSavings.Size = New Size(94, 29)
        btnUpdateSavings.TabIndex = 5
        btnUpdateSavings.Text = "Update"
        btnUpdateSavings.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sans Serif Collection", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(204, -16)
        Label1.Name = "Label1"
        Label1.Size = New Size(211, 91)
        Label1.TabIndex = 6
        Label1.Text = "Savings Goal"
        ' 
        ' dgvGoals
        ' 
        dgvGoals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvGoals.Location = New Point(21, 219)
        dgvGoals.Name = "dgvGoals"
        dgvGoals.RowHeadersWidth = 51
        dgvGoals.Size = New Size(517, 188)
        dgvGoals.TabIndex = 7
        ' 
        ' btnDeleteGoal
        ' 
        btnDeleteGoal.Location = New Point(444, 174)
        btnDeleteGoal.Name = "btnDeleteGoal"
        btnDeleteGoal.Size = New Size(94, 29)
        btnDeleteGoal.TabIndex = 8
        btnDeleteGoal.Text = "Delete"
        btnDeleteGoal.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(7, 57)
        Label2.Name = "Label2"
        Label2.Size = New Size(87, 20)
        Label2.TabIndex = 9
        Label2.Text = "Goal Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(7, 100)
        Label3.Name = "Label3"
        Label3.Size = New Size(110, 20)
        Label3.TabIndex = 10
        Label3.Text = "Target Amount:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(269, 59)
        Label4.Name = "Label4"
        Label4.Size = New Size(89, 20)
        Label4.TabIndex = 11
        Label4.Text = "Target Date:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(269, 103)
        Label5.Name = "Label5"
        Label5.Size = New Size(109, 20)
        Label5.TabIndex = 12
        Label5.Text = "Amount Saved:"
        ' 
        ' Savings_goal
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(573, 419)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtGoalName)
        Controls.Add(btnDeleteGoal)
        Controls.Add(dgvGoals)
        Controls.Add(dtpTarget)
        Controls.Add(btnUpdateSavings)
        Controls.Add(btnAddGoal)
        Controls.Add(txtAddAmount)
        Controls.Add(txtTargetAmount)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Savings_goal"
        Text = "Savings_goal"
        CType(dgvGoals, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtGoalName As TextBox
    Friend WithEvents txtTargetAmount As TextBox
    Friend WithEvents dtpTarget As DateTimePicker
    Friend WithEvents txtAddAmount As TextBox
    Friend WithEvents btnAddGoal As Button
    Friend WithEvents btnUpdateSavings As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvGoals As DataGridView
    Friend WithEvents btnDeleteGoal As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
End Class
