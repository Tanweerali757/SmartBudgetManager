
Imports System.Data.SQLite
Imports System.Windows.Forms.DataVisualization.Charting

Public Class ReportsForm
    Private Sub ReportsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPieByCategoryThisMonth()
        LoadLineMonthlyTrend()
    End Sub
    Private Sub LoadPieByCategoryThisMonth()
        chartByCategory.Series.Clear()
        chartByCategory.ChartAreas.Clear()
        chartByCategory.ChartAreas.Add(New ChartArea("Area1"))

        Dim s As New Series("ByCategory")
        s.ChartType = SeriesChartType.Pie
        chartByCategory.Series.Add(s)
        chartByCategory.Titles.Clear()
        chartByCategory.Titles.Add("Spending by Category (This Month)")

        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText =
                    "SELECT Category, SUM(Amount) AS Total " &
                    "FROM Transactions " &
                    "WHERE strftime('%Y-%m', TDate) = strftime('%Y-%m','now') " &
                    "GROUP BY Category ORDER BY Total DESC;"
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        Dim cat = Convert.ToString(r("Category"))
                        Dim total = Convert.ToDecimal(r("Total"))
                        s.Points.AddXY(cat, total)
                    End While
                End Using
            End Using
        End Using
    End Sub

    Private Sub LoadLineMonthlyTrend()
        chartMonthly.Series.Clear()
        chartMonthly.ChartAreas.Clear()
        chartMonthly.ChartAreas.Add(New ChartArea("ChartArea1"))

        Dim s As New Series("MonthlyTrend")
        s.ChartType = SeriesChartType.Line
        s.BorderWidth = 2
        chartMonthly.Series.Add(s)
        chartMonthly.Titles.Clear()
        chartMonthly.Titles.Add("Monthly Spending Trend")

        Using con = GetConn()
            con.Open()
            Using cmd = con.CreateCommand()

                cmd.CommandText =
                    "SELECT strftime('%Y-%m', TDate) AS M, SUM(Amount) AS Total " &
                    "FROM Transactions " &
                    "GROUP BY M ORDER BY M LIMIT 12;"
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        Dim m = Convert.ToString(r("M"))
                        Dim total = Convert.ToDecimal(r("Total"))
                        s.Points.AddXY(m, total)
                    End While
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub


End Class