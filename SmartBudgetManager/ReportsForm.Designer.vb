<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportsForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.chartByCategory = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.chartMonthly = New System.Windows.Forms.DataVisualization.Charting.Chart()
        CType(Me.chartByCategory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chartMonthly, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(728, 506)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(98, 44)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'chartByCategory
        '
        Me.chartByCategory.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.chartByCategory.BackColor = System.Drawing.Color.Transparent
        ChartArea1.Name = "ChartArea1"
        Me.chartByCategory.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.chartByCategory.Legends.Add(Legend1)
        Me.chartByCategory.Location = New System.Drawing.Point(-2, 5)
        Me.chartByCategory.Name = "chartByCategory"
        Me.chartByCategory.Size = New System.Drawing.Size(904, 300)
        Me.chartByCategory.TabIndex = 2
        Me.chartByCategory.Text = "chartByCategory"
        '
        'chartMonthly
        '
        Me.chartMonthly.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.chartMonthly.BackColor = System.Drawing.Color.Transparent
        ChartArea2.Name = "ChartArea1"
        Me.chartMonthly.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        Me.chartMonthly.Legends.Add(Legend2)
        Me.chartMonthly.Location = New System.Drawing.Point(-4, 311)
        Me.chartMonthly.Name = "chartMonthly"
        Me.chartMonthly.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Grayscale
        Me.chartMonthly.Size = New System.Drawing.Size(710, 239)
        Me.chartMonthly.TabIndex = 3
        Me.chartMonthly.Text = "Chart1"
        '
        'ReportsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(914, 562)
        Me.Controls.Add(Me.chartMonthly)
        Me.Controls.Add(Me.chartByCategory)
        Me.Controls.Add(Me.btnClose)
        Me.Name = "ReportsForm"
        Me.Text = "Reports"
        CType(Me.chartByCategory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chartMonthly, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnClose As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents chartByCategory As DataVisualization.Charting.Chart
    Friend WithEvents chartMonthly As DataVisualization.Charting.Chart
End Class
