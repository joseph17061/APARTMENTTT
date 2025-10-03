Public Class form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim validUser As String = "admin"
        Dim validPass As String = "12345"

        If txtUsername.Text = validUser AndAlso txtPassword.Text = validPass Then
            MessageBox.Show("Login successful!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)


            Dim nextForm As New FormDash()
            nextForm.Show()

            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        TextBox1.ReadOnly = True
        TextBox1.TabStop = False



    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With TextBox1
            .ReadOnly = True
            .TabStop = False
            .BorderStyle = BorderStyle.None
        End With

        With TextBox4
            .ReadOnly = True
            .TabStop = False
            .BorderStyle = BorderStyle.None
        End With

    End Sub


    Private Sub TextBox1_Enter(sender As Object, e As EventArgs) Handles TextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub TextBox4_Enter(sender As Object, e As EventArgs) Handles TextBox4.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            txtPassword.UseSystemPasswordChar = False
        Else
            txtPassword.UseSystemPasswordChar = True
        End If
    End Sub
End Class
