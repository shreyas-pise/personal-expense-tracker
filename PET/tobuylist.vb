Imports Microsoft.Data.SqlClient

Public Class tobuylist

    Private con As SqlConnection = DatabaseConfiguration.CreateConnection()

    Private Sub tobuylist_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadToBuyList()
    End Sub

    Private Sub LoadToBuyList()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As New SqlCommand("SELECT ItemID, ItemName, AddedDate, IsBought FROM ToBuylist WHERE UserID = @UserID", con)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)
            Dim dt As New DataTable()
            dt.Load(cmd.ExecuteReader())
            dgvToBuy.DataSource = dt

            lblStatus.Text = $"Loaded {dt.Rows.Count} item(s)."
        Catch ex As Exception
            MessageBox.Show("Error loading list: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrWhiteSpace(txtItemName.Text) Then
            lblStatus.Text = "Please enter the item name."
            txtItemName.Focus()
            Exit Sub
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As New SqlCommand("INSERT INTO ToBuylist (ItemName, AddedDate, IsBought, UserID) VALUES (@ItemName, @AddedDate, 0, @UserID)", con)
            cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text.Trim())
            cmd.Parameters.AddWithValue("@AddedDate", DateTime.Now)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

            cmd.ExecuteNonQuery()

            lblStatus.Text = "Item added to the list."
            txtItemName.Clear()
            LoadToBuyList()
        Catch ex As Exception
            MessageBox.Show("Error adding item: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub btnMarkPurchased_Click(sender As Object, e As EventArgs) Handles btnMarkPurchased.Click
        If dgvToBuy.SelectedRows.Count = 0 Then
            lblStatus.Text = "Please select an item to mark as bought."
            Exit Sub
        End If

        Dim itemId As Integer = Convert.ToInt32(dgvToBuy.SelectedRows(0).Cells("ItemID").Value)

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As New SqlCommand("UPDATE ToBuylist SET IsBought = 1 WHERE ItemID = @ItemID AND UserID = @UserID", con)
            cmd.Parameters.AddWithValue("@ItemID", itemId)
            cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

            cmd.ExecuteNonQuery()

            lblStatus.Text = "Item marked as bought."
            LoadToBuyList()
        Catch ex As Exception
            MessageBox.Show("Error updating item: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub btnDeletePurchased_Click(sender As Object, e As EventArgs) Handles btnDeletePurchased.Click
        If dgvToBuy.SelectedRows.Count = 0 Then
            lblStatus.Text = "Please select an item to delete."
            Exit Sub
        End If

        Dim itemId As Integer = Convert.ToInt32(dgvToBuy.SelectedRows(0).Cells("ItemID").Value)
        Dim isBought As Boolean = Convert.ToBoolean(dgvToBuy.SelectedRows(0).Cells("IsBought").Value)

        If Not isBought Then
            lblStatus.Text = "Only bought items can be deleted."
            Exit Sub
        End If

        If MessageBox.Show("Are you sure you want to delete this bought item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()

                Dim cmd As New SqlCommand("DELETE FROM ToBuylist WHERE ItemID = @ItemID AND IsBought = 1 AND UserID = @UserID", con)
                cmd.Parameters.AddWithValue("@ItemID", itemId)
                cmd.Parameters.AddWithValue("@UserID", Dasboard.LoggedInUserID)

                cmd.ExecuteNonQuery()

                lblStatus.Text = "Bought item deleted successfully."
                LoadToBuyList()
            Catch ex As Exception
                MessageBox.Show("Error deleting item: " & ex.Message)
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

End Class
