Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim numero1 As Double = TextBox1.Text
        Dim numero2 As Double = TextBox2.Text
        Dim promedio As Double
        promedio = (numero1 + numero2) / 2
        resultado.Text = promedio
    End Sub
End Class
