<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class tobuylist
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
        txtItemName = New TextBox()
        txtCost = New TextBox()
        btnAdd = New Button()
        dgvToBuy = New DataGridView()
        btnMarkPurchased = New Button()
        lblStatus = New Label()
        btnDeletePurchased = New Button()
        Label3 = New Label()
        Label4 = New Label()
        CType(dgvToBuy, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sans Serif Collection", 16.1999989F, FontStyle.Bold)
        Label1.Location = New Point(214, -4)
        Label1.Name = "Label1"
        Label1.Size = New Size(180, 91)
        Label1.TabIndex = 3
        Label1.Text = "To Buy List"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(50, 107)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 20)
        Label2.TabIndex = 4
        ' 
        ' txtItemName
        ' 
        txtItemName.Location = New Point(50, 77)
        txtItemName.Name = "txtItemName"
        txtItemName.Size = New Size(125, 27)
        txtItemName.TabIndex = 5
        ' 
        ' txtCost
        ' 
        txtCost.Location = New Point(50, 167)
        txtCost.Name = "txtCost"
        txtCost.Size = New Size(125, 27)
        txtCost.TabIndex = 6
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(429, 34)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(94, 29)
        btnAdd.TabIndex = 7
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' dgvToBuy
        ' 
        dgvToBuy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvToBuy.Location = New Point(31, 246)
        dgvToBuy.Name = "dgvToBuy"
        dgvToBuy.RowHeadersWidth = 51
        dgvToBuy.Size = New Size(523, 188)
        dgvToBuy.TabIndex = 8
        ' 
        ' btnMarkPurchased
        ' 
        btnMarkPurchased.Location = New Point(429, 107)
        btnMarkPurchased.Name = "btnMarkPurchased"
        btnMarkPurchased.Size = New Size(94, 29)
        btnMarkPurchased.TabIndex = 9
        btnMarkPurchased.Text = "Mark"
        btnMarkPurchased.UseVisualStyleBackColor = True
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(204, 205)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(13, 20)
        lblStatus.TabIndex = 10
        lblStatus.Text = " "
        ' 
        ' btnDeletePurchased
        ' 
        btnDeletePurchased.Location = New Point(429, 180)
        btnDeletePurchased.Name = "btnDeletePurchased"
        btnDeletePurchased.Size = New Size(94, 29)
        btnDeletePurchased.TabIndex = 11
        btnDeletePurchased.Text = "Delete"
        btnDeletePurchased.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(60, 43)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 20)
        Label3.TabIndex = 12
        Label3.Text = "Item Name:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(60, 135)
        Label4.Name = "Label4"
        Label4.Size = New Size(65, 20)
        Label4.TabIndex = 13
        Label4.Text = "Amount:"
        ' 
        ' tobuylist
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(584, 457)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(btnDeletePurchased)
        Controls.Add(lblStatus)
        Controls.Add(btnMarkPurchased)
        Controls.Add(dgvToBuy)
        Controls.Add(btnAdd)
        Controls.Add(txtCost)
        Controls.Add(txtItemName)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "tobuylist"
        Text = "tobuylist"
        CType(dgvToBuy, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents txtCost As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents dgvToBuy As DataGridView
    Friend WithEvents btnMarkPurchased As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnDeletePurchased As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
End Class
