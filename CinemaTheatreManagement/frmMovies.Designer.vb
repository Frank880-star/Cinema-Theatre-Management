<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMovies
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
        PnlMovieHeader = New Panel()
        lblMovieTitle = New Label()
        grpMovieDetails = New GroupBox()
        btnClear = New Button()
        btnDeleteMovie = New Button()
        btnAddMovie = New Button()
        txtPrice = New TextBox()
        txtDuration = New TextBox()
        cboGenre = New ComboBox()
        txtTitle = New TextBox()
        dgvMovies = New DataGridView()
        PnlMovieHeader.SuspendLayout()
        grpMovieDetails.SuspendLayout()
        CType(dgvMovies, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PnlMovieHeader
        ' 
        PnlMovieHeader.BackColor = Color.MidnightBlue
        PnlMovieHeader.Controls.Add(lblMovieTitle)
        PnlMovieHeader.Location = New Point(0, 0)
        PnlMovieHeader.Name = "PnlMovieHeader"
        PnlMovieHeader.Size = New Size(1100, 85)
        PnlMovieHeader.TabIndex = 0
        ' 
        ' lblMovieTitle
        ' 
        lblMovieTitle.AutoSize = True
        lblMovieTitle.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMovieTitle.ForeColor = Color.White
        lblMovieTitle.Location = New Point(30, 23)
        lblMovieTitle.Name = "lblMovieTitle"
        lblMovieTitle.Size = New Size(306, 37)
        lblMovieTitle.TabIndex = 0
        lblMovieTitle.Text = "MOVIE MANAGEMENT"
        ' 
        ' grpMovieDetails
        ' 
        grpMovieDetails.Controls.Add(btnClear)
        grpMovieDetails.Controls.Add(btnDeleteMovie)
        grpMovieDetails.Controls.Add(btnAddMovie)
        grpMovieDetails.Controls.Add(txtPrice)
        grpMovieDetails.Controls.Add(txtDuration)
        grpMovieDetails.Controls.Add(cboGenre)
        grpMovieDetails.Controls.Add(txtTitle)
        grpMovieDetails.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpMovieDetails.Location = New Point(40, 110)
        grpMovieDetails.Name = "grpMovieDetails"
        grpMovieDetails.Size = New Size(1000, 302)
        grpMovieDetails.TabIndex = 1
        grpMovieDetails.TabStop = False
        grpMovieDetails.Text = "Enter Movie Details"
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.Location = New Point(423, 234)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(140, 40)
        btnClear.TabIndex = 6
        btnClear.Text = "Clear Fields"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteMovie
        ' 
        btnDeleteMovie.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDeleteMovie.Location = New Point(210, 234)
        btnDeleteMovie.Name = "btnDeleteMovie"
        btnDeleteMovie.Size = New Size(140, 40)
        btnDeleteMovie.TabIndex = 5
        btnDeleteMovie.Text = "Delete Selected"
        btnDeleteMovie.UseVisualStyleBackColor = True
        ' 
        ' btnAddMovie
        ' 
        btnAddMovie.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAddMovie.Location = New Point(6, 234)
        btnAddMovie.Name = "btnAddMovie"
        btnAddMovie.Size = New Size(140, 40)
        btnAddMovie.TabIndex = 4
        btnAddMovie.Text = "Add Movie"
        btnAddMovie.UseVisualStyleBackColor = True
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(3, 168)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(121, 27)
        txtPrice.TabIndex = 3
        txtPrice.Text = "Ticket Price(ksh)"
        ' 
        ' txtDuration
        ' 
        txtDuration.Location = New Point(3, 118)
        txtDuration.Name = "txtDuration"
        txtDuration.Size = New Size(121, 27)
        txtDuration.TabIndex = 2
        txtDuration.Text = "Duration(Mins)"
        ' 
        ' cboGenre
        ' 
        cboGenre.FormattingEnabled = True
        cboGenre.Items.AddRange(New Object() {"Action , Comedy , Drama , Horror , Romance , Animation , Thriller , Adventures"})
        cboGenre.Location = New Point(3, 71)
        cboGenre.Name = "cboGenre"
        cboGenre.Size = New Size(121, 28)
        cboGenre.TabIndex = 1
        cboGenre.Text = "Genre"
        ' 
        ' txtTitle
        ' 
        txtTitle.Location = New Point(3, 23)
        txtTitle.Name = "txtTitle"
        txtTitle.Size = New Size(121, 27)
        txtTitle.TabIndex = 0
        txtTitle.Text = "Movie Title"
        ' 
        ' dgvMovies
        ' 
        dgvMovies.AllowUserToAddRows = False
        dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMovies.BackgroundColor = Color.Cornsilk
        dgvMovies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMovies.Location = New Point(40, 406)
        dgvMovies.Name = "dgvMovies"
        dgvMovies.ReadOnly = True
        dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMovies.Size = New Size(1000, 243)
        dgvMovies.TabIndex = 7
        ' 
        ' frmMovies
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1084, 661)
        Controls.Add(dgvMovies)
        Controls.Add(grpMovieDetails)
        Controls.Add(PnlMovieHeader)
        Name = "frmMovies"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Movie Management "
        PnlMovieHeader.ResumeLayout(False)
        PnlMovieHeader.PerformLayout()
        grpMovieDetails.ResumeLayout(False)
        grpMovieDetails.PerformLayout()
        CType(dgvMovies, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlMovieHeader As Panel
    Friend WithEvents lblMovieTitle As Label
    Friend WithEvents grpMovieDetails As GroupBox
    Friend WithEvents txtDuration As TextBox
    Friend WithEvents cboGenre As ComboBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDeleteMovie As Button
    Friend WithEvents btnAddMovie As Button
    Friend WithEvents dgvMovies As DataGridView
End Class
