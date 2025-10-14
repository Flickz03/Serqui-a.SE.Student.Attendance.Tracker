<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.btnMarkPresent = New System.Windows.Forms.Button()
        Me.btnMarkAbsent = New System.Windows.Forms.Button()
        Me.btnViewRecords = New System.Windows.Forms.Button()
        Me.btnAddStudent = New System.Windows.Forms.Button()
        Me.lstStudents = New System.Windows.Forms.ListBox()
        Me.txtStudentName = New System.Windows.Forms.TextBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnMarkPresent
        '
        Me.btnMarkPresent.Location = New System.Drawing.Point(159, 243)
        Me.btnMarkPresent.Name = "btnMarkPresent"
        Me.btnMarkPresent.Size = New System.Drawing.Size(122, 23)
        Me.btnMarkPresent.TabIndex = 0
        Me.btnMarkPresent.Text = "Mark Present"
        Me.btnMarkPresent.UseVisualStyleBackColor = True
        '
        'btnMarkAbsent
        '
        Me.btnMarkAbsent.Location = New System.Drawing.Point(300, 243)
        Me.btnMarkAbsent.Name = "btnMarkAbsent"
        Me.btnMarkAbsent.Size = New System.Drawing.Size(107, 23)
        Me.btnMarkAbsent.TabIndex = 1
        Me.btnMarkAbsent.Text = "Mark Absent"
        Me.btnMarkAbsent.UseVisualStyleBackColor = True
        '
        'btnViewRecords
        '
        Me.btnViewRecords.Location = New System.Drawing.Point(533, 243)
        Me.btnViewRecords.Name = "btnViewRecords"
        Me.btnViewRecords.Size = New System.Drawing.Size(96, 23)
        Me.btnViewRecords.TabIndex = 2
        Me.btnViewRecords.Text = "View Records"
        Me.btnViewRecords.UseVisualStyleBackColor = True
        '
        'btnAddStudent
        '
        Me.btnAddStudent.Location = New System.Drawing.Point(424, 243)
        Me.btnAddStudent.Name = "btnAddStudent"
        Me.btnAddStudent.Size = New System.Drawing.Size(103, 23)
        Me.btnAddStudent.TabIndex = 3
        Me.btnAddStudent.Text = "Add Students"
        Me.btnAddStudent.UseVisualStyleBackColor = True
        '
        'lstStudents
        '
        Me.lstStudents.FormattingEnabled = True
        Me.lstStudents.Location = New System.Drawing.Point(287, 127)
        Me.lstStudents.Name = "lstStudents"
        Me.lstStudents.Size = New System.Drawing.Size(120, 95)
        Me.lstStudents.TabIndex = 4
        '
        'txtStudentName
        '
        Me.txtStudentName.Location = New System.Drawing.Point(287, 101)
        Me.txtStudentName.Name = "txtStudentName"
        Me.txtStudentName.Size = New System.Drawing.Size(100, 20)
        Me.txtStudentName.TabIndex = 5
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New System.Drawing.Point(255, 60)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(152, 13)
        Me.lblTitle.TabIndex = 6
        Me.lblTitle.Text = """Student Attendance Tracker"""
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(330, 300)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(17, 13)
        Me.lblStatus.TabIndex = 7
        Me.lblStatus.Text = """"""
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.txtStudentName)
        Me.Controls.Add(Me.lstStudents)
        Me.Controls.Add(Me.btnAddStudent)
        Me.Controls.Add(Me.btnViewRecords)
        Me.Controls.Add(Me.btnMarkAbsent)
        Me.Controls.Add(Me.btnMarkPresent)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnMarkPresent As Button
    Friend WithEvents btnMarkAbsent As Button
    Friend WithEvents btnViewRecords As Button
    Friend WithEvents btnAddStudent As Button
    Friend WithEvents lstStudents As ListBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblStatus As Label
End Class
