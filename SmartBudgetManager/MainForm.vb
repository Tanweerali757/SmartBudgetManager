
Imports System.Data
Imports System.Data.SQLite
Imports System.Windows.Forms.DataVisualization.Charting
Public Class MainForm

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCategoriesIntoCombo()
        LoadTransactionsIntoGrid()
        UpdateBudgetBar()
    End Sub
    Private Sub LoadCategoriesIntoCombo()
        cboCategory.Items.Clear()
        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText = "SELECT Name FROM Categories ORDER BY Name;"
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        cboCategory.Items.Add(Convert.ToString(r("Name")))
                    End While
                End Using
            End Using
        End Using
        If cboCategory.Items.Count > 0 Then cboCategory.SelectedIndex = 0
    End Sub
    Private Sub LoadTransactionsIntoGrid()
        Using con = GetConn()
            con.Open()
            Using da As New SQLiteDataAdapter(
                "SELECT Id, TName AS [Name], Amount, Category, TDate AS [Date] " &
                "FROM Transactions ORDER BY TDate DESC, Id DESC;", con)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvTransactions.DataSource = dt
            End Using
        End Using


        If dgvTransactions.Columns.Contains("Id") Then
            dgvTransactions.Columns("Id").Visible = False
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please enter a Name.")
            txtName.Focus()
            Return
        End If

        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text.Trim(), amount) OrElse amount <= 0D Then
            MessageBox.Show("Please enter a valid Amount (greater than 0).")
            txtAmount.Focus()
            Return
        End If

        If cboCategory.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a Category.")
            Return
        End If

        Dim isoDate As String = dtpDate.Value.ToString("yyyy-MM-dd")

        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText = "INSERT INTO Transactions (TName, Amount, Category, TDate) " &
                                  "VALUES (@n,@a,@c,@d);"
                cmd.Parameters.AddWithValue("@n", txtName.Text.Trim())
                cmd.Parameters.AddWithValue("@a", amount)
                cmd.Parameters.AddWithValue("@c", cboCategory.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@d", isoDate)
                cmd.ExecuteNonQuery()
            End Using
        End Using


        txtName.Clear()
        txtAmount.Clear()
        dtpDate.Value = DateTime.Today
        If cboCategory.Items.Count > 0 Then cboCategory.SelectedIndex = 0

        LoadTransactionsIntoGrid()
        UpdateBudgetBar()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvTransactions.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a transaction to delete.")
            Return
        End If

        Dim id As Integer = Convert.ToInt32(dgvTransactions.CurrentRow.Cells("Id").Value)
        If MessageBox.Show("Delete the selected transaction?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Using con = GetConn()
                con.Open()
                Using cmd = con.CreateCommand()
                    cmd.CommandText = "DELETE FROM Transactions WHERE Id=@id;"
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadTransactionsIntoGrid()
            UpdateBudgetBar()
        End If
    End Sub
    Private Sub UpdateBudgetBar()
        Dim budget As Decimal = GetMonthlyBudget()
        Dim spent As Decimal = GetThisMonthTotal()

        Dim percent As Integer = 0
        If budget > 0D Then
            percent = CInt(Math.Min(100D, Math.Round((spent / budget) * 100D)))
        End If

        prgBudget.Value = percent
        lblBudgetStatus.Text = $"FJD {spent:N2} of FJD {budget:N2} ({percent}%)"


        If budget > 0D Then
            If percent >= 100 Then
                MessageBox.Show("Budget exceeded for this month.", "Alert",
                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ElseIf percent >= 80 Then
                MessageBox.Show("Warning: you're approaching your monthly budget.", "Alert",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Function GetThisMonthTotal() As Decimal
        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()

                cmd.CommandText =
                    "SELECT IFNULL(SUM(Amount),0) FROM Transactions " &
                    "WHERE strftime('%Y-%m', TDate) = strftime('%Y-%m','now');"
                Dim val = Convert.ToString(cmd.ExecuteScalar())
                Dim d As Decimal
                If Decimal.TryParse(val, d) Then Return d Else Return 0D
            End Using
        End Using
    End Function

    Private Sub btnViewSummary_Click(sender As Object, e As EventArgs) Handles btnViewSummary.Click
        Using f As New ReportsForm()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        Using f As New SettingsForm()
            If f.ShowDialog(Me) = DialogResult.OK Then

                UpdateBudgetBar()
                LoadCategoriesIntoCombo()
            End If
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
