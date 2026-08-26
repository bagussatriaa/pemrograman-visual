Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        MessageBox.Show("Hai by.." & vbCrLf &
            "Nama :  " & txtNama.Text & vbCrLf &
            "NIM :  " & txtNim.Text & vbCrLf &
            "Kom :  " & txtKom.Text
                        )
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblNama.Click

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        txtNama.Clear()
        txtKom.Clear()
        txtNim.Clear()
    End Sub

    Private Sub txtNama_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged

    End Sub
End Class
