Imports System.Collections.Generic
Imports System.Drawing

Public Class Form1

    ' List to store student names
    Dim students As New List(Of String)()

    ' Dictionary to store attendance status
    Dim attendance As New Dictionary(Of String, String)()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTitle.Text = "Student Attendance Tracker"
        lblStatus.Text = "Add students to begin."
        lstStudents.DrawMode = DrawMode.OwnerDrawFixed ' Needed for custom colors
    End Sub

    Private Sub btnAddStudent_Click(sender As Object, e As EventArgs) Handles btnAddStudent.Click
        Dim name As String = txtStudentName.Text.Trim()

        If name = "" Then
            MessageBox.Show("Please enter a student name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        ElseIf students.Contains(name) Then
            MessageBox.Show("This student already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            students.Add(name)
            attendance(name) = "None" ' Default color = white
            lstStudents.Items.Add(name)
            lblStatus.Text = "Added: " & name
            txtStudentName.Clear()
            lstStudents.Refresh()
        End If
    End Sub

    Private Sub btnMarkPresent_Click(sender As Object, e As EventArgs) Handles btnMarkPresent.Click
        If lstStudents.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            Dim selectedStudent As String = lstStudents.SelectedItem.ToString()
            attendance(selectedStudent) = "Present"
            lblStatus.Text = selectedStudent & " marked as Present."
            lstStudents.Refresh()
        End If
    End Sub

    Private Sub btnMarkAbsent_Click(sender As Object, e As EventArgs) Handles btnMarkAbsent.Click
        If lstStudents.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            Dim selectedStudent As String = lstStudents.SelectedItem.ToString()
            attendance(selectedStudent) = "Absent"
            lblStatus.Text = selectedStudent & " marked as Absent."
            lstStudents.Refresh()
        End If
    End Sub

    Private Sub btnViewRecords_Click(sender As Object, e As EventArgs) Handles btnViewRecords.Click
        If students.Count = 0 Then
            MessageBox.Show("No students to display.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            Dim record As String = "=== Attendance Records ===" & vbCrLf
            For Each s In students
                Dim statusText As String = attendance(s)
                If statusText = "None" Then statusText = "Not yet marked"
                record &= s & " - " & statusText & vbCrLf
            Next
            MessageBox.Show(record, "Attendance Records")
        End If
    End Sub

    ' Draw colored backgrounds in ListBox
    Private Sub lstStudents_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstStudents.DrawItem
        If e.Index < 0 Then Return

        Dim name As String = lstStudents.Items(e.Index).ToString()
        Dim status As String = "None"
        If attendance.ContainsKey(name) Then
            status = attendance(name)
        End If

        Dim bgColor As Color = Color.White
        Dim textColor As Color = Color.Black

        Select Case status
            Case "Present"
                bgColor = Color.LightGreen
            Case "Absent"
                bgColor = Color.LightCoral
            Case "None"
                bgColor = Color.White
        End Select

        e.Graphics.FillRectangle(New SolidBrush(bgColor), e.Bounds)
        TextRenderer.DrawText(e.Graphics, name, e.Font, e.Bounds, textColor, TextFormatFlags.Left)
        e.DrawFocusRectangle()
    End Sub

End Class
