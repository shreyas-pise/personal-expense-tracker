<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class expense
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
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Button1 = New Button()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label10 = New Label()
        DateTimePicker1 = New DateTimePicker()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sans Serif Collection", 16.1999989F, FontStyle.Bold)
        Label1.Location = New Point(214, -4)
        Label1.Name = "Label1"
        Label1.Size = New Size(152, 91)
        Label1.TabIndex = 1
        Label1.Text = "Expense"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Khaki
        Label9.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.White
        Label9.Location = New Point(400, 337)
        Label9.Name = "Label9"
        Label9.Size = New Size(27, 31)
        Label9.TabIndex = 22
        Label9.Text = "₹"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(400, 294)
        Label8.Name = "Label8"
        Label8.Size = New Size(104, 20)
        Label8.TabIndex = 21
        Label8.Text = "Year's Expense"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Khaki
        Label7.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.White
        Label7.Location = New Point(228, 337)
        Label7.Name = "Label7"
        Label7.Size = New Size(27, 31)
        Label7.TabIndex = 20
        Label7.Text = "₹"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(228, 294)
        Label6.Name = "Label6"
        Label6.Size = New Size(119, 20)
        Label6.TabIndex = 19
        Label6.Text = "Month's Expense"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(64, 294)
        Label5.Name = "Label5"
        Label5.Size = New Size(116, 20)
        Label5.TabIndex = 18
        Label5.Text = "Today's Expense"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Khaki
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(64, 337)
        Label4.Name = "Label4"
        Label4.Size = New Size(27, 31)
        Label4.TabIndex = 17
        Label4.Text = "₹"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DarkOrchid
        Button1.ForeColor = Color.White
        Button1.Location = New Point(163, 223)
        Button1.Name = "Button1"
        Button1.Size = New Size(114, 34)
        Button1.TabIndex = 16
        Button1.Text = "Submit"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(263, 169)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(178, 27)
        TextBox2.TabIndex = 15
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(263, 80)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(178, 27)
        TextBox1.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(139, 169)
        Label3.Name = "Label3"
        Label3.Size = New Size(69, 20)
        Label3.TabIndex = 13
        Label3.Text = "Amount :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(94, 87)
        Label2.Name = "Label2"
        Label2.Size = New Size(114, 20)
        Label2.TabIndex = 12
        Label2.Text = "Expense Name :"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(160, 129)
        Label10.Name = "Label10"
        Label10.Size = New Size(48, 20)
        Label10.TabIndex = 23
        Label10.Text = "Date :"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(263, 129)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(178, 27)
        DateTimePicker1.TabIndex = 24
        ' 
        ' expense
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(573, 419)
        Controls.Add(DateTimePicker1)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Button1)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "expense"
        Text = "expense"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
End Class
