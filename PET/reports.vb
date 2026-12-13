Imports Microsoft.Data.SqlClient

Public Class Reports

    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub Reports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ⛔ Prevent future dates
        dtpFrom.MaxDate = Date.Today
        dtpTo.MaxDate = Date.Today

        ' ✅ Set default values
        dtpFrom.Value = Date.Today.AddDays(-7)
        dtpTo.Value = Date.Today

        ' ✅ Populate report type options
        cmbReportType.Items.Clear()
        cmbReportType.Items.Add("Income")
        cmbReportType.Items.Add("Expense")
        cmbReportType.SelectedIndex = 0 ' Default to Income
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Dim reportType As String = cmbReportType.SelectedItem.ToString()
        Dim fromDate As Date = dtpFrom.Value.Date
        Dim toDate As Date = dtpTo.Value.Date

        ' ✅ Validation: Ensure fromDate is not after toDate
        If fromDate > toDate Then
            MessageBox.Show("From date cannot be after To date.")
            Exit Sub
        End If

        ' ✅ Validation: Dates not in future
        If fromDate > Date.Today OrElse toDate > Date.Today Then
            MessageBox.Show("Dates cannot be in the future.")
            Exit Sub
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As SqlCommand

            ' ✅ Prepare SQL based on selected report type
            If reportType = "Income" Then
                cmd = New SqlCommand("SELECT IncomeName AS [Name], IncomeDate AS [Date], Amount FROM UserIncome WHERE UserID = @UserID AND IncomeDate BETWEEN @FromDate AND @ToDate ORDER BY IncomeDate", con)
            Else
                cmd = New SqlCommand("SELECT ExpenseName AS [Name], ExpenseDate AS [Date], Amount FROM UserExpense WHERE UserID = @UserID AND ExpenseDate BETWEEN @FromDate AND @ToDate ORDER BY ExpenseDate", con)
            End If

            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
            cmd.Parameters.AddWithValue("@FromDate", fromDate)
            cmd.Parameters.AddWithValue("@ToDate", toDate)

            ' ✅ Load result into DataGridView
            Dim dt As New DataTable()
            dt.Load(cmd.ExecuteReader())
            dgvReport.DataSource = dt

            ' ✅ Load totals
            LoadTotals(reportType, fromDate, toDate)

        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub LoadTotals(reportType As String, fromDate As Date, toDate As Date)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' ✅ Get total income
            Dim cmdIncome As New SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM UserIncome WHERE UserID = @UserID AND IncomeDate BETWEEN @FromDate AND @ToDate", con)
            cmdIncome.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
            cmdIncome.Parameters.AddWithValue("@FromDate", fromDate)
            cmdIncome.Parameters.AddWithValue("@ToDate", toDate)
            Dim totalIncome As Decimal = Convert.ToDecimal(cmdIncome.ExecuteScalar())

            ' ✅ Get total expense
            Dim cmdExpense As New SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM UserExpense WHERE UserID = @UserID AND ExpenseDate BETWEEN @FromDate AND @ToDate", con)
            cmdExpense.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
            cmdExpense.Parameters.AddWithValue("@FromDate", fromDate)
            cmdExpense.Parameters.AddWithValue("@ToDate", toDate)
            Dim totalExpense As Decimal = Convert.ToDecimal(cmdExpense.ExecuteScalar())

            ' ✅ Display total of selected type
            If reportType = "Income" Then
                Label5.Text = $"Total Income: ₹ {totalIncome:N2}"
            Else
                Label5.Text = $"Total Expense: ₹ {totalExpense:N2}"
            End If

            ' ✅ Display balance
            Dim balance As Decimal = totalIncome - totalExpense
            Label6.Text = $"Balance: ₹ {balance:N2}"

        Catch ex As Exception
            MessageBox.Show("Error loading totals: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

End Class
