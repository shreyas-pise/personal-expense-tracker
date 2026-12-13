Imports Microsoft.Data.SqlClient
' Remove Microsoft.Data.SqlClient if targeting .NET Framework

Public Class Income

    ' ✅ Database connection
    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub Income_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ⛔ Prevent future dates in date picker
        dtpIncomeDate.MaxDate = Date.Today

        ' Load summary when form loads
        LoadIncomeSummary()
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        ' ✅ Validation: Income Name required
        If txtIncomeName.Text.Trim() = "" Then
            MessageBox.Show("Please enter income name.")
            Exit Sub
        End If

        ' ✅ Validation: Amount required and must be positive decimal
        Dim amountValue As Decimal
        If Not Decimal.TryParse(txtAmount.Text.Trim(), amountValue) OrElse amountValue <= 0 Then
            MessageBox.Show("Please enter a valid positive amount.")
            Exit Sub
        End If

        ' ✅ Validation: Date must not be in the future
        If dtpIncomeDate.Value.Date > Date.Today Then
            MessageBox.Show("Income date cannot be in the future.")
            Exit Sub
        End If

        Try
            con.Open()

            ' ✅ Insert data
            Dim cmd As New SqlCommand("INSERT INTO UserIncome (IncomeName, IncomeDate, Amount, UserID) VALUES (@IncomeName, @IncomeDate, @Amount, @UserID)", con)
            cmd.Parameters.AddWithValue("@IncomeName", txtIncomeName.Text.Trim())
            cmd.Parameters.AddWithValue("@IncomeDate", dtpIncomeDate.Value.Date)
            cmd.Parameters.AddWithValue("@Amount", amountValue)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Income added successfully!")

            ' ✅ Clear form
            txtIncomeName.Clear()
            txtAmount.Clear()

            ' ✅ Refresh summary
            LoadIncomeSummary()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub LoadIncomeSummary()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' ✅ Load Today, Month, Year income summary
            Dim cmd As New SqlCommand("
                SELECT
                    ISNULL(SUM(CASE WHEN CONVERT(DATE, IncomeDate) = CONVERT(DATE, GETDATE()) THEN Amount ELSE 0 END), 0) AS TodayIncome,
                    ISNULL(SUM(CASE WHEN MONTH(IncomeDate) = MONTH(GETDATE()) AND YEAR(IncomeDate) = YEAR(GETDATE()) THEN Amount ELSE 0 END), 0) AS MonthIncome,
                    ISNULL(SUM(CASE WHEN YEAR(IncomeDate) = YEAR(GETDATE()) THEN Amount ELSE 0 END), 0) AS YearIncome
                FROM UserIncome
                WHERE UserID = @UserID", con)

            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    lblTodayIncome.Text = "₹ " & Convert.ToDecimal(reader("TodayIncome")).ToString("N2")
                    lblMonthIncome.Text = "₹ " & Convert.ToDecimal(reader("MonthIncome")).ToString("N2")
                    lblYearIncome.Text = "₹ " & Convert.ToDecimal(reader("YearIncome")).ToString("N2")
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading income summary: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

End Class
