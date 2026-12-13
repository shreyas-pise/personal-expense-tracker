Imports Microsoft.Data.SqlClient

Public Class userprofile

    ' Database connection
    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub userprofile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized

        ' Setup dropdowns
        SetupDropdowns()

        ' Passwords are never displayed in profile screens.
        txtPassword.Visible = False
        chkShowPassword.Visible = False
        Label8.Text = "Password (not viewable)"

        ' Load user details
        LoadUserDetails(Dasboard.LoggedInUserID)
    End Sub

    Private Sub SetupDropdowns()
        cmbGender.Items.Clear()
        cmbGender.Items.AddRange(New String() {"Male", "Female", "Other"})

        cmbRole.Items.Clear()
        cmbRole.Items.AddRange(New String() {"User", "Admin"})
    End Sub

    Private Sub LoadUserDetails(userID As Integer)
        Try
            Using cmd As New SqlCommand("SELECT ID, Username, Email, Mobile, Gender, Role, DOB FROM users WHERE ID = @UserID", con)
                cmd.Parameters.AddWithValue("@UserID", userID)

                con.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        txtUserID.Text = reader("ID").ToString()
                        txtUsername.Text = reader("Username").ToString()
                        txtEmail.Text = reader("Email").ToString()
                        txtMobile.Text = reader("Mobile").ToString()

                        cmbGender.Text = If(IsDBNull(reader("Gender")), "", reader("Gender").ToString())
                        cmbRole.Text = If(IsDBNull(reader("Role")), "", reader("Role").ToString())
                        dtpDOB.Value = If(IsDBNull(reader("DOB")), Date.Today, Convert.ToDateTime(reader("DOB")))

                    Else
                        MessageBox.Show("User details not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading profile: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

End Class
