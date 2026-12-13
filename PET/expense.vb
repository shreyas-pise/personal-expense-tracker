Imports Microsoft.Data.SqlClient
' Remove Microsoft.Data.SqlClient if you're targeting .NET Framework only

Public Class Expense

    ' ✅ Database connection
    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub Expense_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ⛔ Prevent future dates in DateTimePicker
        DateTimePicker1.MaxDate = Date.Today

        ' Load summary
        LoadExpenseSummary()
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' ✅ Validation: Expense Name required
        If TextBox1.Text.Trim() = "" Then
            MessageBox.Show("Please enter expense name.")
            Exit Sub
        End If

        ' ✅ Validation: Amount must be a valid positive number
        Dim amountValue As Decimal
        If Not Decimal.TryParse(TextBox2.Text.Trim(), amountValue) OrElse amountValue <= 0 Then
            MessageBox.Show("Please enter a valid positive amount.")
            Exit Sub
        End If

        ' ✅ Validation: Date should not be in the future
        If DateTimePicker1.Value.Date > Date.Today Then
            MessageBox.Show("Expense date cannot be in the future.")
            Exit Sub
        End If

        Try
            con.Open()

            ' ✅ Insert into UserExpense table
            Dim cmd As New SqlCommand("INSERT INTO UserExpense (ExpenseName, ExpenseDate, Amount, UserID) VALUES (@ExpenseName, @ExpenseDate, @Amount, @UserID)", con)
            cmd.Parameters.AddWithValue("@ExpenseName", TextBox1.Text.Trim())
            cmd.Parameters.AddWithValue("@ExpenseDate", DateTimePicker1.Value.Date)
            cmd.Parameters.AddWithValue("@Amount", amountValue)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Expense added successfully!")

            ' ✅ Clear inputs
            TextBox1.Clear()
            TextBox2.Clear()

            ' ✅ Reload summary
            LoadExpenseSummary()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub LoadExpenseSummary()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' ✅ Load Today, Month, and Year summary
            Dim cmd As New SqlCommand("
                SELECT
                    ISNULL(SUM(CASE WHEN CAST(ExpenseDate AS DATE) = CAST(GETDATE() AS DATE) THEN Amount ELSE 0 END), 0) AS TodayExpense,
                    ISNULL(SUM(CASE WHEN MONTH(ExpenseDate) = MONTH(GETDATE()) AND YEAR(ExpenseDate) = YEAR(GETDATE()) THEN Amount ELSE 0 END), 0) AS MonthExpense,
                    ISNULL(SUM(CASE WHEN YEAR(ExpenseDate) = YEAR(GETDATE()) THEN Amount ELSE 0 END), 0) AS YearExpense
                FROM UserExpense
                WHERE UserID = @UserID", con)

            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Label4.Text = "₹ " & Convert.ToDecimal(reader("TodayExpense")).ToString("N2")
                    Label7.Text = "₹ " & Convert.ToDecimal(reader("MonthExpense")).ToString("N2")
                    Label9.Text = "₹ " & Convert.ToDecimal(reader("YearExpense")).ToString("N2")
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading summary: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

End Class
