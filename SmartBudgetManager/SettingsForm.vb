
Imports System.Data.SQLite
Public Class SettingsForm
    Private Sub SettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        numBudget.Value = GetMonthlyBudget()
        LoadCategories()
    End Sub
    Private Sub LoadCategories()
        lstCategories.Items.Clear()
        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText = "SELECT Name FROM Categories ORDER BY Name;"
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        lstCategories.Items.Add(Convert.ToString(r("Name")))
                    End While
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnAddCategory_Click(sender As Object, e As EventArgs) Handles btnAddCategory.Click
        Dim name = txtCategoryName.Text.Trim()
        If name = "" Then
            MessageBox.Show("Enter a category name.")
            Return
        End If

        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText = "INSERT OR IGNORE INTO Categories (Name) VALUES (@n);"
                cmd.Parameters.AddWithValue("@n", name)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        txtCategoryName.Clear()
        LoadCategories()
    End Sub

    Private Sub btnRemoveCategory_Click(sender As Object, e As EventArgs) Handles btnRemoveCategory.Click
        If lstCategories.SelectedItem Is Nothing Then
            MessageBox.Show("Select a category to remove.")
            Return
        End If

        Dim name = lstCategories.SelectedItem.ToString()
        If MessageBox.Show($"Remove category '{name}'?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Using con = GetConn()
                con.Open()
                Using cmd = con.CreateCommand()
                    cmd.CommandText = "DELETE FROM Categories WHERE Name=@n;"
                    cmd.Parameters.AddWithValue("@n", name)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadCategories()
        End If
    End Sub

    Private Sub btnSaveSettings_Click(sender As Object, e As EventArgs) Handles btnSaveSettings.Click
        SaveMonthlyBudget(numBudget.Value)
        MessageBox.Show("Settings saved.")
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class