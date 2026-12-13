Imports Microsoft.Data.SqlClient

Public Class savings_goal

    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub Savings_goal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadGoals()
    End Sub

    Private Sub LoadGoals()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As New SqlCommand("SELECT GoalName, TargetAmount, SavedAmount, TargetDate, 
                (CAST(SavedAmount AS FLOAT)/NULLIF(TargetAmount, 0)) * 100 AS ProgressPercent,
                CASE WHEN SavedAmount >= TargetAmount THEN 'Achieved' ELSE 'In Progress' END AS Status
                FROM SavingsGoals WHERE UserID = @UserID", con)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

            Dim dt As New DataTable()
            dt.Load(cmd.ExecuteReader())
            dgvGoals.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error loading goals: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub btnAddGoal_Click(sender As Object, e As EventArgs) Handles btnAddGoal.Click
        Try
            If String.IsNullOrWhiteSpace(txtGoalName.Text) Or String.IsNullOrWhiteSpace(txtTargetAmount.Text) Then
                MessageBox.Show("Please enter both goal name and target amount.")
                Return
            End If

            Dim targetAmount As Decimal
            If Not Decimal.TryParse(txtTargetAmount.Text, targetAmount) OrElse targetAmount <= 0 Then
                MessageBox.Show("Please enter a valid positive number for target amount.")
                Return
            End If

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' Prevent duplicate goal names for same user
            Dim checkCmd As New SqlCommand("SELECT COUNT(*) FROM SavingsGoals WHERE UserID = @UserID AND GoalName = @GoalName", con)
            checkCmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
            checkCmd.Parameters.AddWithValue("@GoalName", txtGoalName.Text.Trim())
            Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            If count > 0 Then
                MessageBox.Show("A goal with this name already exists. Please choose another name.")
                Return
            End If

            Dim cmd As New SqlCommand("INSERT INTO SavingsGoals (UserID, GoalName, TargetAmount, TargetDate, SavedAmount) " &
                                      "VALUES (@UserID, @GoalName, @TargetAmount, @TargetDate, 0)", con)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
            cmd.Parameters.AddWithValue("@GoalName", txtGoalName.Text.Trim())
            cmd.Parameters.AddWithValue("@TargetAmount", targetAmount)
            cmd.Parameters.AddWithValue("@TargetDate", dtpTarget.Value.Date)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Goal added successfully.")
            ClearInputs()
            LoadGoals()
        Catch ex As Exception
            MessageBox.Show("Error adding goal: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub btnUpdateSavings_Click(sender As Object, e As EventArgs) Handles btnUpdateSavings.Click
        Try
            If String.IsNullOrWhiteSpace(txtGoalName.Text) Then
                MessageBox.Show("Please enter/select a goal name.")
                Return
            End If

            Dim amountToAdd As Decimal
            If Not Decimal.TryParse(txtAddAmount.Text, amountToAdd) OrElse amountToAdd <= 0 Then
                MessageBox.Show("Please enter a valid positive amount to add.")
                Return
            End If

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As New SqlCommand("UPDATE SavingsGoals SET SavedAmount = SavedAmount + @Amount 
                                       WHERE UserID = @UserID AND GoalName = @GoalName", con)
            cmd.Parameters.AddWithValue("@Amount", amountToAdd)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
            cmd.Parameters.AddWithValue("@GoalName", txtGoalName.Text.Trim())

            If cmd.ExecuteNonQuery() > 0 Then
                MessageBox.Show("Savings updated successfully.")
                ClearInputs()
                LoadGoals()
            Else
                MessageBox.Show("Goal not found.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error updating savings: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub btnDeleteGoal_Click(sender As Object, e As EventArgs) Handles btnDeleteGoal.Click
        Try
            If String.IsNullOrWhiteSpace(txtGoalName.Text) Then
                MessageBox.Show("Please enter/select a goal to delete.")
                Return
            End If

            If MessageBox.Show("Are you sure you want to delete this goal?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()

                Dim cmd As New SqlCommand("DELETE FROM SavingsGoals WHERE UserID = @UserID AND GoalName = @GoalName", con)
                cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
                cmd.Parameters.AddWithValue("@GoalName", txtGoalName.Text.Trim())

                If cmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("Goal deleted successfully.")
                    ClearInputs()
                    LoadGoals()
                Else
                    MessageBox.Show("Goal not found or already deleted.")
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting goal: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub ClearInputs()
        txtGoalName.Clear()
        txtTargetAmount.Clear()
        txtAddAmount.Clear()
        dtpTarget.Value = DateTime.Today
    End Sub

End Class
