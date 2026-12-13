Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient

Public Class Registration

    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()
    Private err As New ErrorProvider()

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        err.Clear()

        Dim username As String = txtUsername.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text
        Dim mobile As String = txtMobile.Text.Trim()
        Dim gender As String = If(cmbGender.SelectedItem IsNot Nothing, cmbGender.SelectedItem.ToString(), "")
        Dim role As String = "User"
        Dim dob As Date = dtpDOB.Value.Date

        If username = "" Then
            err.SetError(txtUsername, "Username is required.")
            txtUsername.Focus()
            Exit Sub
        End If

        If email = "" OrElse Not Regex.IsMatch(email, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
            err.SetError(txtEmail, "Enter a valid email address.")
            txtEmail.Focus()
            Exit Sub
        End If

        If password.Length < 8 Then
            err.SetError(txtPassword, "Password must be at least 8 characters.")
            txtPassword.Focus()
            Exit Sub
        End If


        If gender = "" Then
            err.SetError(cmbGender, "Select gender.")
            cmbGender.Focus()
            Exit Sub
        End If

        If mobile.Length <> 10 OrElse Not IsNumeric(mobile) Then
            err.SetError(txtMobile, "Enter a valid 10-digit mobile number.")
            txtMobile.Focus()
            Exit Sub
        End If

        If dob > Date.Today Then
            err.SetError(dtpDOB, "DOB cannot be in the future.")
            dtpDOB.Focus()
            Exit Sub
        End If


        Try
            con.Open()

            Using cmd As New SqlCommand("INSERT INTO Users (Username, Email, Gender, DOB, Role, Mobile, PasswordHash, Password, IsApproved) " &
                                         "VALUES (@Username, @Email, @Gender, @DOB, @Role, @Mobile, @PasswordHash, @Password, @IsApproved)", con)

                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email
                cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value = gender
                cmd.Parameters.Add("@DOB", SqlDbType.Date).Value = dob
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 10).Value = role
                cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 20).Value = mobile
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = PasswordHasher.HashPassword(password)
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, -1).Value = DBNull.Value
                cmd.Parameters.Add("@IsApproved", SqlDbType.Bit).Value = 0

                cmd.ExecuteNonQuery()
                MessageBox.Show("Registration submitted successfully! Wait for admin approval.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            con.Close()
        End Try
    End Sub

    Private Sub Registration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRole.SelectedIndex = 0
        cmbRole.Visible = False
        Label8.Text = "Account type: User"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class
