Imports Microsoft.Data.SqlClient

Public Class Form1

    Public Shared LoggedInUserID As Integer


    Private ReadOnly con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text


        If String.IsNullOrEmpty(username) Then
            MessageBox.Show("Please enter your username.", "Missing Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Exit Sub
        End If

        If String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please enter your password.", "Missing Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Exit Sub
        End If

        Try
            con.Open()

            Dim query As String = "SELECT ID, PasswordHash, Password, Role, IsApproved FROM Users WHERE Username = @Username"
            Dim userId As Integer = 0
            Dim storedPasswordHash As String = ""
            Dim legacyPassword As String = Nothing
            Dim role As String = ""
            Dim isApproved As Boolean = False

            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Username", username)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        userId = Convert.ToInt32(reader("ID"))
                        If Not IsDBNull(reader("PasswordHash")) Then
                            storedPasswordHash = reader("PasswordHash").ToString()
                        End If
                        If Not IsDBNull(reader("Password")) Then
                            legacyPassword = reader("Password").ToString()
                        End If
                        role = reader("Role").ToString()
                        isApproved = Convert.ToBoolean(reader("IsApproved"))
                    End If
                End Using
            End Using

            If userId = 0 Then
                MessageBox.Show("No user found with this username.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim isLegacyPassword = String.IsNullOrEmpty(storedPasswordHash) AndAlso legacyPassword IsNot Nothing
            Dim passwordMatches = If(
                isLegacyPassword,
                String.Equals(legacyPassword, password, StringComparison.Ordinal),
                PasswordHasher.VerifyPassword(password, storedPasswordHash))

            If Not passwordMatches Then
                MessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If isLegacyPassword Then
                Using upgradeCmd As New SqlCommand(
                    "UPDATE Users SET PasswordHash = @PasswordHash, Password = NULL " &
                    "WHERE ID = @ID AND PasswordHash IS NULL AND Password = @LegacyPassword", con)
                    upgradeCmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = PasswordHasher.HashPassword(password)
                    upgradeCmd.Parameters.Add("@ID", SqlDbType.Int).Value = userId
                    upgradeCmd.Parameters.Add("@LegacyPassword", SqlDbType.NVarChar, -1).Value = legacyPassword

                    If upgradeCmd.ExecuteNonQuery() <> 1 Then
                        MessageBox.Show("Your account changed during login. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using
            End If

            If Not isApproved Then
                MessageBox.Show("Your account is pending admin approval.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            LoggedInUserID = userId
            Select Case role
                Case "Admin"
                    MessageBox.Show("Welcome Admin!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    admin.LoggedInAdmin = username
                    admin.Show()
                    Me.Hide()

                Case "User"
                    MessageBox.Show("Welcome!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dasboard.LoggedInUserID = LoggedInUserID
                    Dasboard.Show()
                    Me.Hide()

                Case Else
                    MessageBox.Show("Invalid role assigned to this user.", "Role Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Select

        Catch ex As Exception
            MessageBox.Show("Login failed due to error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            con.Close()
        End Try
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub


    Private Sub lnkCreateAccount_Click(sender As Object, e As EventArgs) Handles lnkCreateAccount.Click
        Registration.Show()
    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
    End Sub
End Class
