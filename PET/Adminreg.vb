Imports Microsoft.Data.SqlClient

Public Class Adminreg

    Dim con As SqlConnection = DatabaseConfiguration.CreateConnection()
    Dim dt As New DataTable()

    Private Sub Adminreg_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPendingUsers()
    End Sub

    Private Sub LoadPendingUsers()
        Try
            dt.Clear()
            Dim adapter As New SqlDataAdapter("SELECT Id, Username, Email, Role, Mobile FROM users WHERE IsApproved = 0", con)
            adapter.Fill(dt)
            dgvPendingUsers.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        If dgvPendingUsers.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a user to approve.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow = dgvPendingUsers.SelectedRows(0)
        Dim userId As Integer = selectedRow.Cells("Id").Value
        Dim username As String = selectedRow.Cells("Username").Value.ToString()

        If MessageBox.Show($"Approve user '{username}'?", "Confirm Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            UpdateApprovalStatus(userId, True)
        End If
    End Sub

    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        If dgvPendingUsers.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a user to reject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow = dgvPendingUsers.SelectedRows(0)
        Dim userId As Integer = selectedRow.Cells("Id").Value
        Dim username As String = selectedRow.Cells("Username").Value.ToString()

        If MessageBox.Show($"Reject and delete user '{username}'?", "Confirm Rejection", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            DeleteUser(userId)
        End If
    End Sub

    Private Sub UpdateApprovalStatus(userId As Integer, isApproved As Boolean)
        Try
            con.Open()
            Using cmd As New SqlCommand("UPDATE users SET IsApproved = @IsApproved WHERE Id = @Id", con)
                cmd.Parameters.AddWithValue("@IsApproved", If(isApproved, 1, 0))
                cmd.Parameters.AddWithValue("@Id", userId)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("User approved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPendingUsers()
        Catch ex As Exception
            MessageBox.Show("Error updating approval: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub DeleteUser(userId As Integer)
        Try
            con.Open()
            Using cmd As New SqlCommand("DELETE FROM users WHERE Id = @Id", con)
                cmd.Parameters.AddWithValue("@Id", userId)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("User rejected and removed successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPendingUsers()
        Catch ex As Exception
            MessageBox.Show("Error deleting user: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

End Class
