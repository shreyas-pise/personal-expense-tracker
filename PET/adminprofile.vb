Imports Microsoft.Data.SqlClient

Public Class adminprofile

    ' ✅ Connection string
    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub adminprofile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        txtPassword.Visible = False
        chkShowPassword.Visible = False
        Label8.Text = "Password (not viewable)"
        LoadAdminDetails()
    End Sub

    Private Sub LoadAdminDetails()
        Try
            con.Open()

            ' ✅ Use logged-in admin username
            Dim cmd As New SqlCommand("SELECT Username, Email, Mobile, Gender, Role, DOB FROM users WHERE Username = @Username AND Role = 'Admin'", con)
            cmd.Parameters.AddWithValue("@Username", admin.LoggedInAdmin)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    txtUsername.Text = reader("Username").ToString()
                    txtEmail.Text = reader("Email").ToString()
                    txtMobile.Text = reader("Mobile").ToString()
                    cmbGender.Text = If(IsDBNull(reader("Gender")), "", reader("Gender").ToString())
                    cmbRole.Text = If(IsDBNull(reader("Role")), "", reader("Role").ToString())
                    dtpDOB.Value = If(IsDBNull(reader("DOB")), Date.Today, Convert.ToDateTime(reader("DOB")))
                Else
                    MessageBox.Show("Admin details not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading profile: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            con.Close()
        End Try
    End Sub
End Class
