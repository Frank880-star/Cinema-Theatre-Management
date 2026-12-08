Public Class frmDashboard
    Private Sub lblSubtitle_Click(sender As Object, e As EventArgs) Handles lblSubtitle.Click

    End Sub

    Private Sub lblSystemTitle_Click(sender As Object, e As EventArgs) Handles lblSystemTitle.Click

    End Sub

    Private Sub btnMovies_Click(sender As Object, e As EventArgs) Handles btnMovies.Click
        Dim movieForm As New frmMovies()
        movieForm.ShowDialog()

    End Sub
End Class
