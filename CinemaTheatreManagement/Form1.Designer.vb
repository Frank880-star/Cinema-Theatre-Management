<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        PnlHeader = New Panel()
        lblSubtitle = New Label()
        lblSystemTitle = New Label()
        lblWelcome = New Label()
        lblInstruction = New Label()
        btnMovies = New Button()
        btnShowtime = New Button()
        btnBookings = New Button()
        btnRecords = New Button()
        btnExit = New Button()
        lblFooter = New Label()
        PnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' PnlHeader
        ' 
        PnlHeader.BackColor = Color.MidnightBlue
        PnlHeader.Controls.Add(lblSubtitle)
        PnlHeader.Location = New Point(0, 0)
        PnlHeader.Name = "PnlHeader"
        PnlHeader.Size = New Size(1100, 100)
        PnlHeader.TabIndex = 0
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubtitle.ForeColor = Color.White
        lblSubtitle.Location = New Point(25, 71)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(330, 17)
        lblSubtitle.TabIndex = 2
        lblSubtitle.Text = "Manage Movies , Showtimes , bookings and customers"
        ' 
        ' lblSystemTitle
        ' 
        lblSystemTitle.AutoSize = True
        lblSystemTitle.BackColor = Color.LightSlateGray
        lblSystemTitle.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSystemTitle.ForeColor = Color.White
        lblSystemTitle.Location = New Point(25, 25)
        lblSystemTitle.Name = "lblSystemTitle"
        lblSystemTitle.Size = New Size(624, 37)
        lblSystemTitle.TabIndex = 1
        lblSystemTitle.Text = "CINEMA AND THEATRE MANAGEMENT SYSTEM"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.MidnightBlue
        lblWelcome.Location = New Point(35, 130)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(495, 30)
        lblWelcome.TabIndex = 2
        lblWelcome.Text = "Welcome to the Cinema Management Dashboard"
        ' 
        ' lblInstruction
        ' 
        lblInstruction.AutoSize = True
        lblInstruction.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblInstruction.Location = New Point(38, 165)
        lblInstruction.Name = "lblInstruction"
        lblInstruction.Size = New Size(317, 17)
        lblInstruction.TabIndex = 3
        lblInstruction.Text = "Select a section below to manage the Cinema system"
        ' 
        ' btnMovies
        ' 
        btnMovies.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        btnMovies.Cursor = Cursors.Hand
        btnMovies.FlatStyle = FlatStyle.Flat
        btnMovies.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMovies.ForeColor = Color.MidnightBlue
        btnMovies.Location = New Point(100, 260)
        btnMovies.Name = "btnMovies"
        btnMovies.Size = New Size(220, 90)
        btnMovies.TabIndex = 4
        btnMovies.Text = "Manage Movies"
        btnMovies.UseVisualStyleBackColor = False
        ' 
        ' btnShowtime
        ' 
        btnShowtime.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        btnShowtime.Cursor = Cursors.Hand
        btnShowtime.FlatStyle = FlatStyle.Flat
        btnShowtime.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnShowtime.ForeColor = Color.MidnightBlue
        btnShowtime.Location = New Point(400, 260)
        btnShowtime.Name = "btnShowtime"
        btnShowtime.Size = New Size(220, 90)
        btnShowtime.TabIndex = 5
        btnShowtime.Text = "Manage Showtime"
        btnShowtime.UseVisualStyleBackColor = False
        ' 
        ' btnBookings
        ' 
        btnBookings.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnBookings.Cursor = Cursors.Hand
        btnBookings.FlatStyle = FlatStyle.Flat
        btnBookings.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBookings.ForeColor = Color.MidnightBlue
        btnBookings.Location = New Point(780, 260)
        btnBookings.Name = "btnBookings"
        btnBookings.Size = New Size(220, 90)
        btnBookings.TabIndex = 6
        btnBookings.Text = "Book Ticket"
        btnBookings.UseVisualStyleBackColor = False
        ' 
        ' btnRecords
        ' 
        btnRecords.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnRecords.Cursor = Cursors.Hand
        btnRecords.FlatStyle = FlatStyle.Flat
        btnRecords.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRecords.ForeColor = Color.MidnightBlue
        btnRecords.Location = New Point(270, 400)
        btnRecords.Name = "btnRecords"
        btnRecords.Size = New Size(220, 90)
        btnRecords.TabIndex = 7
        btnRecords.Text = "Booking Rescords"
        btnRecords.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.LightSteelBlue
        btnExit.Cursor = Cursors.Hand
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = Color.MidnightBlue
        btnExit.Location = New Point(610, 400)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(220, 90)
        btnExit.TabIndex = 8
        btnExit.Text = "Exit System"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' lblFooter
        ' 
        lblFooter.AutoSize = True
        lblFooter.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFooter.ForeColor = Color.DimGray
        lblFooter.Location = New Point(35, 620)
        lblFooter.Name = "lblFooter"
        lblFooter.Size = New Size(163, 15)
        lblFooter.TabIndex = 9
        lblFooter.Text = "Cinema Management System"
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Lavender
        ClientSize = New Size(1084, 661)
        Controls.Add(lblFooter)
        Controls.Add(btnExit)
        Controls.Add(btnRecords)
        Controls.Add(btnBookings)
        Controls.Add(btnShowtime)
        Controls.Add(btnMovies)
        Controls.Add(lblInstruction)
        Controls.Add(lblWelcome)
        Controls.Add(lblSystemTitle)
        Controls.Add(PnlHeader)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Cinema Theatre Management System"
        PnlHeader.ResumeLayout(False)
        PnlHeader.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PnlHeader As Panel
    Friend WithEvents lblSystemTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents btnMovies As Button
    Friend WithEvents btnShowtime As Button
    Friend WithEvents btnBookings As Button
    Friend WithEvents btnRecords As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblFooter As Label

End Class
