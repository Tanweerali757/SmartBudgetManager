<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        Me.dgvTransactions = New System.Windows.Forms.DataGridView()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.cboCategory = New System.Windows.Forms.ComboBox()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnViewSummary = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.prgBudget = New System.Windows.Forms.ProgressBar()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.lblBudgetStatus = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvTransactions
        '
        Me.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransactions.Dock = System.Windows.Forms.DockStyle.Top
        Me.dgvTransactions.Location = New System.Drawing.Point(0, 0)
        Me.dgvTransactions.Name = "dgvTransactions"
        Me.dgvTransactions.ReadOnly = True
        Me.dgvTransactions.RowHeadersWidth = 62
        Me.dgvTransactions.RowTemplate.Height = 28
        Me.dgvTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTransactions.Size = New System.Drawing.Size(800, 186)
        Me.dgvTransactions.TabIndex = 0
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(42, 226)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(55, 20)
        Me.lblName.TabIndex = 1
        Me.lblName.Text = "Name:"
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Location = New System.Drawing.Point(42, 285)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(69, 20)
        Me.lblAmount.TabIndex = 2
        Me.lblAmount.Text = "Amount:"
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(332, 226)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(48, 20)
        Me.lblDate.TabIndex = 3
        Me.lblDate.Text = "Date:"
        '
        'lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Location = New System.Drawing.Point(332, 285)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(77, 20)
        Me.lblCategory.TabIndex = 4
        Me.lblCategory.Text = "Category:"
        '
        'txtName
        '
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Location = New System.Drawing.Point(104, 226)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(100, 26)
        Me.txtName.TabIndex = 5
        '
        'txtAmount
        '
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Location = New System.Drawing.Point(117, 285)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(100, 26)
        Me.txtAmount.TabIndex = 6
        '
        'cboCategory
        '
        Me.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCategory.FormattingEnabled = True
        Me.cboCategory.Location = New System.Drawing.Point(415, 285)
        Me.cboCategory.Name = "cboCategory"
        Me.cboCategory.Size = New System.Drawing.Size(121, 28)
        Me.cboCategory.TabIndex = 7
        '
        'dtpDate
        '
        Me.dtpDate.Location = New System.Drawing.Point(386, 226)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(200, 26)
        Me.dtpDate.TabIndex = 8
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(46, 363)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 34)
        Me.btnAdd.TabIndex = 9
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnViewSummary
        '
        Me.btnViewSummary.Location = New System.Drawing.Point(336, 363)
        Me.btnViewSummary.Name = "btnViewSummary"
        Me.btnViewSummary.Size = New System.Drawing.Size(135, 34)
        Me.btnViewSummary.TabIndex = 11
        Me.btnViewSummary.Text = "View Summary"
        Me.btnViewSummary.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(195, 363)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 34)
        Me.btnDelete.TabIndex = 12
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'prgBudget
        '
        Me.prgBudget.Location = New System.Drawing.Point(245, 403)
        Me.prgBudget.Name = "prgBudget"
        Me.prgBudget.Size = New System.Drawing.Size(478, 23)
        Me.prgBudget.TabIndex = 13
        '
        'btnSettings
        '
        Me.btnSettings.Location = New System.Drawing.Point(534, 363)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(87, 34)
        Me.btnSettings.TabIndex = 14
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.UseVisualStyleBackColor = True
        '
        'lblBudgetStatus
        '
        Me.lblBudgetStatus.AutoSize = True
        Me.lblBudgetStatus.Location = New System.Drawing.Point(591, 291)
        Me.lblBudgetStatus.Name = "lblBudgetStatus"
        Me.lblBudgetStatus.Size = New System.Drawing.Size(198, 20)
        Me.lblBudgetStatus.TabIndex = 15
        Me.lblBudgetStatus.Text = "FJD 0.00 of FJD 0.00 (0%)"
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(667, 363)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 34)
        Me.btnExit.TabIndex = 16
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.lblBudgetStatus)
        Me.Controls.Add(Me.btnSettings)
        Me.Controls.Add(Me.prgBudget)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnViewSummary)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.dtpDate)
        Me.Controls.Add(Me.cboCategory)
        Me.Controls.Add(Me.txtAmount)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblCategory)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.lblAmount)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.dgvTransactions)
        Me.Name = "MainForm"
        CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvTransactions As DataGridView
    Friend WithEvents lblName As Label
    Friend WithEvents lblAmount As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents cboCategory As ComboBox
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnViewSummary As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents prgBudget As ProgressBar
    Friend WithEvents btnSettings As Button
    Friend WithEvents lblBudgetStatus As Label
    Friend WithEvents btnExit As Button
End Class
