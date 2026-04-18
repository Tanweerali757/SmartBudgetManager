Imports System.Data.SQLite
Imports System.IO

Module DbHelper
    Public ReadOnly DB_PATH As String = Path.Combine(Application.StartupPath, "budget.db")
    Private ReadOnly CONN_STR As String = $"Data Source={DB_PATH};Version=3;"

    Public Function GetConn() As SQLiteConnection
        Return New SQLiteConnection(CONN_STR)
    End Function

    Public Sub EnsureDatabase()

        If Not File.Exists(DB_PATH) Then
            SQLiteConnection.CreateFile(DB_PATH)
        End If

        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()

                cmd.CommandText =
                    "CREATE TABLE IF NOT EXISTS Transactions (" &
                    "Id INTEGER PRIMARY KEY AUTOINCREMENT," &
                    "TName TEXT NOT NULL," &
                    "Amount REAL NOT NULL," &
                    "Category TEXT NOT NULL," &
                    "TDate TEXT NOT NULL" &
                    ");"
                cmd.ExecuteNonQuery()


                cmd.CommandText =
                    "CREATE TABLE IF NOT EXISTS Categories (" &
                    "Id INTEGER PRIMARY KEY AUTOINCREMENT," &
                    "Name TEXT UNIQUE NOT NULL" &
                    ");"
                cmd.ExecuteNonQuery()


                cmd.CommandText =
                    "CREATE TABLE IF NOT EXISTS Settings (" &
                    "SKey TEXT PRIMARY KEY," &
                    "SValue TEXT NOT NULL" &
                    ");"
                cmd.ExecuteNonQuery()

                cmd.CommandText =
                    "INSERT OR IGNORE INTO Settings (SKey, SValue) VALUES ('MonthlyBudget','0');"
                cmd.ExecuteNonQuery()


                cmd.CommandText = "SELECT COUNT(*) FROM Categories;"
                Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                If count = 0 Then
                    cmd.CommandText =
                        "INSERT INTO Categories (Name) VALUES " &
                        "('Food'),('Transport'),('Rent'),('Utilities'),('Entertainment');"
                    cmd.ExecuteNonQuery()
                End If
            End Using
        End Using
    End Sub

    Public Function GetMonthlyBudget() As Decimal
        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText = "SELECT SValue FROM Settings WHERE SKey='MonthlyBudget';"
                Dim val = Convert.ToString(cmd.ExecuteScalar())
                Dim d As Decimal
                If Decimal.TryParse(val, d) Then Return d Else Return 0D
            End Using
        End Using
    End Function

    Public Sub SaveMonthlyBudget(amount As Decimal)
        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText = "INSERT INTO Settings (SKey,SValue) VALUES ('MonthlyBudget',@v) " &
                                  "ON CONFLICT(SKey) DO UPDATE SET SValue=@v;"
                cmd.Parameters.AddWithValue("@v", amount.ToString())
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Module
