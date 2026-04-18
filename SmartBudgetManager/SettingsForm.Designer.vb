<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SettingsForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnAddCategory = New System.Windows.Forms.Button()
        Me.btnRemoveCategory = New System.Windows.Forms.Button()
        Me.btnSaveSettings = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.numBudget = New System.Windows.Forms.NumericUpDown()
        Me.lblBudget = New System.Windows.Forms.Label()
        Me.lblCategories = New System.Windows.Forms.Label()
        Me.lstCategories = New System.Windows.Forms.ListBox()
        Me.txtCategoryName = New System.Windows.Forms.TextBox()
        CType(Me.numBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnAddCategory
        '
        Me.btnAddCategory.Location = New System.Drawing.Point(24, 370)
        Me.btnAddCategory.Name = "btnAddCategory"
        Me.btnAddCategory.Size = New System.Drawing.Size(130, 38)
        Me.btnAddCategory.TabIndex = 0
        Me.btnAddCategory.Text = "Add Category"
        Me.btnAddCategory.UseVisualStyleBackColor = True
        '
        'btnRemoveCategory
        '
        Me.btnRemoveCategory.Location = New System.Drawing.Point(191, 370)
        Me.btnRemoveCategory.Name = "btnRemoveCategory"
        Me.btnRemoveCategory.Size = New System.Drawing.Size(147, 38)
        Me.btnRemoveCategory.TabIndex = 1
        Me.btnRemoveCategory.Text = "Remove Category"
        Me.btnRemoveCategory.UseVisualStyleBackColor = True
        '
        'btnSaveSettings
        '
        Me.btnSaveSettings.Location = New System.Drawing.Point(417, 370)
        Me.btnSaveSettings.Name = "btnSaveSettings"
        Me.btnSaveSettings.Size = New System.Drawing.Size(135, 38)
        Me.btnSaveSettings.TabIndex = 2
        Me.btnSaveSettings.Text = "Save Settings"
        Me.btnSaveSettings.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(629, 370)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(88, 38)
        Me.btnClose.TabIndex = 3
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'numBudget
        '
        Me.numBudget.DecimalPlaces = 2
        Me.numBudget.Location = New System.Drawing.Point(191, 22)
        Me.numBudget.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numBudget.Name = "numBudget"
        Me.numBudget.Size = New System.Drawing.Size(120, 26)
        Me.numBudget.TabIndex = 4
        '
        'lblBudget
        '
        Me.lblBudget.AutoSize = True
        Me.lblBudget.Location = New System.Drawing.Point(20, 22)
        Me.lblBudget.Name = "lblBudget"
        Me.lblBudget.Size = New System.Drawing.Size(168, 20)
        Me.lblBudget.TabIndex = 5
        Me.lblBudget.Text = "Monthly Budget (FJD):"
        '
        'lblCategories
        '
        Me.lblCategories.AutoSize = True
        Me.lblCategories.Location = New System.Drawing.Point(60, 99)
        Me.lblCategories.Name = "lblCategories"
        Me.lblCategories.Size = New System.Drawing.Size(90, 20)
        Me.lblCategories.TabIndex = 6
        Me.lblCategories.Text = "Categories:"
        '
        'lstCategories
        '
        Me.lstCategories.FormattingEnabled = True
        Me.lstCategories.ItemHeight = 20
        Me.lstCategories.Location = New System.Drawing.Point(191, 149)
        Me.lstCategories.Name = "lstCategories"
        Me.lstCategories.Size = New System.Drawing.Size(227, 124)
        Me.lstCategories.TabIndex = 7
        '
        'txtCategoryName
        '
        Me.txtCategoryName.Location = New System.Drawing.Point(191, 99)
        Me.txtCategoryName.Name = "txtCategoryName"
        Me.txtCategoryName.Size = New System.Drawing.Size(100, 26)
        Me.txtCategoryName.TabIndex = 8
        '
        'SettingsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtCategoryName)
        Me.Controls.Add(Me.lstCategories)
        Me.Controls.Add(Me.lblCategories)
        Me.Controls.Add(Me.lblBudget)
        Me.Controls.Add(Me.numBudget)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSaveSettings)
        Me.Controls.Add(Me.btnRemoveCategory)
        Me.Controls.Add(Me.btnAddCategory)
        Me.Name = "SettingsForm"
        Me.Text = "Settings"
        CType(Me.numBudget, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAddCategory As Button
    Friend WithEvents btnRemoveCategory As Button
    Friend WithEvents btnSaveSettings As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents numBudget As NumericUpDown
    Friend WithEvents lblBudget As Label
    Friend WithEvents lblCategories As Label
    Friend WithEvents lstCategories As ListBox
    Friend WithEvents txtCategoryName As TextBox
End Class
