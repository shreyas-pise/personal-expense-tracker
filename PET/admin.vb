Public Class admin

    ' This should be set during login (when opening the admin form)
    Public Shared LoggedInAdmin As String

    Private Sub admin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Removed full screen setting
        ' Me.WindowState = FormWindowState.Maximized

        ' Show admin's name next to Welcome
        lblWelcome.Text = "Welcome " & LoggedInAdmin
    End Sub

    ' ✅ Show Registrations
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadPanelContent(New Adminreg)
    End Sub

    ' ✅ Show Profile
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        LoadPanelContent(New adminprofile())
    End Sub

    ' ✅ Logout Button
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Form1.Show()
        Me.Close()
    End Sub

    ' ✅ Close button (X)
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Application.Exit()
    End Sub

    ' ✅ Utility: Load any form inside Panel3
    Private Sub LoadPanelContent(formInstance As Form)
        While Panel3.Controls.Count > 0
            Panel3.Controls(0).Dispose()
        End While

        With formInstance
            .TopMost = False
            .AutoSize = False
            .TopLevel = False
            .Dock = DockStyle.Fill
        End With

        Panel3.Controls.Add(formInstance)
        formInstance.Show()
    End Sub

End Class
