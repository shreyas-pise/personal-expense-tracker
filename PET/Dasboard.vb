Public Class Dasboard
    ' ✅ Only UserID is used throughout the app
    Public Shared LoggedInUserID As Integer

    ' ✅ Load Dashboard (no greeting now)
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' You can leave this blank or use it for other initialization if needed
    End Sub

    ' ✅ Load Income form
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadFormIntoPanel(New income())
    End Sub

    ' ✅ Load Expense form
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LoadFormIntoPanel(New expense())
    End Sub

    ' ✅ Load Reports form
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LoadFormIntoPanel(New Reports())
    End Sub

    ' ✅ Load To-Buy List form
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        LoadFormIntoPanel(New tobuylist)
    End Sub

    ' ✅ Load User Profile form
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        LoadFormIntoPanel(New userprofile())
    End Sub

    ' ✅ Logout
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Form1.Show()
        Me.Hide()
    End Sub

    ' ✅ Exit
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Close()
    End Sub

    ' ✅ Reusable form loader
    Private Sub LoadFormIntoPanel(childForm As Form)
        While Panel3.Controls.Count > 0
            Panel3.Controls(0).Dispose()
        End While

        childForm.TopLevel = False
        childForm.Dock = DockStyle.Fill
        Panel3.Controls.Add(childForm)
        childForm.Show()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        LoadFormIntoPanel(New Savings_goal())
    End Sub
End Class