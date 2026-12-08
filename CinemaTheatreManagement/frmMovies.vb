
Imports System.ComponentModel

Public Class frmMovies

    'Stores movies while the application is running
    Private movies As New BindingList(Of MovieRecord)

    'FORM LOAD
    Private Sub frmMovies_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Configure the movie table
        dgvMovies.AutoGenerateColumns = True
        dgvMovies.DataSource = movies
        dgvMovies.ReadOnly = True
        dgvMovies.AllowUserToAddRows = False
        dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMovies.MultiSelect = False
        dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        'Add movie genres
        cboGenre.Items.Clear()
        cboGenre.Items.AddRange(New String() {
            "Action", "Comedy", "Drama", "Horror",
            "Romance", "Animation", "Thriller", "Adventure"
        })

    End Sub

    'ADD MOVIE BUTTON
    Private Sub btnAddMovie_Click(sender As Object, e As EventArgs) Handles btnAddMovie.Click

        Dim movieTitle As String = txtTitle.Text.Trim()
        Dim genre As String = cboGenre.Text
        Dim duration As Integer
        Dim price As Decimal

        If movieTitle = "" Then
            MessageBox.Show("Please enter the movie title.")
            txtTitle.Focus()
            Return
        End If

        If genre = "" Then
            MessageBox.Show("Please select a movie genre.")
            cboGenre.Focus()
            Return
        End If

        If Not Integer.TryParse(txtDuration.Text, duration) OrElse duration <= 0 Then
            MessageBox.Show("Please enter a valid movie duration.")
            txtDuration.Focus()
            Return
        End If

        If Not Decimal.TryParse(txtPrice.Text, price) OrElse price <= 0 Then
            MessageBox.Show("Please enter a valid ticket price.")
            txtPrice.Focus()
            Return
        End If

        'Create a new movie
        Dim newMovie As New MovieRecord With {
            .MovieTitle = movieTitle,
            .Genre = genre,
            .Duration = duration,
            .TicketPrice = price
        }

        'Add movie to the list
        movies.Add(newMovie)

        MessageBox.Show("Movie added successfully!")

        ClearMovieFields()

    End Sub

    'DELETE MOVIE BUTTON
    Private Sub btnDeleteMovie_Click(sender As Object, e As EventArgs) Handles btnDeleteMovie.Click

        If dgvMovies.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a movie to delete.")
            Return
        End If

        Dim selectedMovie As MovieRecord =
            TryCast(dgvMovies.CurrentRow.DataBoundItem, MovieRecord)

        If selectedMovie IsNot Nothing Then

            Dim answer As DialogResult = MessageBox.Show(
                "Are you sure you want to delete this movie?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If answer = DialogResult.Yes Then
                movies.Remove(selectedMovie)
                MessageBox.Show("Movie deleted successfully!")
            End If

        End If

    End Sub

    'CLEAR FIELDS BUTTON
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        ClearMovieFields()

    End Sub

    'METHOD TO CLEAR INPUT FIELDS
    Private Sub ClearMovieFields()

        txtTitle.Clear()
        cboGenre.SelectedIndex = -1
        txtDuration.Clear()
        txtPrice.Clear()

        txtTitle.Focus()

    End Sub

End Class

'CLASS TO STORE MOVIE DETAILS
Public Class MovieRecord

    Public Property MovieTitle As String
    Public Property Genre As String
    Public Property Duration As Integer
    Public Property TicketPrice As Decimal

End Class
