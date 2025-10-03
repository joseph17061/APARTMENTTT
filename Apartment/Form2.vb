Public Class FormDash
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        form1.Show()   ' if FormLogin was only hidden
        Me.Close()
    End Sub
End Class