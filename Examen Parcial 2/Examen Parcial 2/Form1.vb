Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()

    End Sub
    Private startTime As DateTime
    Private elapsed As TimeSpan = TimeSpan.Zero

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Dim crono = elapsed + (DateTime.Now - startTime)
        Tiempo.Text = crono.ToString("mm\:ss")
    End Sub

    Private Contar As Integer
    Private Bonus As String

    Private Sub SumarClick_Click(sender As Object, e As EventArgs) Handles SumarClick.Click

        Contar = Contar + Bonus
        Contador.Text = Contar.ToString
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Bonus = ComboBox1.SelectedItem.ToString()
        If Bonus = "Bonus x2" Then
            Bonus = Contar + 2
            Contador.Text = Contar.ToString
            Bonusx2.Visible = True
        ElseIf Bonus = "Bonus x3" Then
            Bonus = Contar + 3
            Contador.Text = Contar.ToString
            Bonusx3.Visible = True
        ElseIf Bonus = "Modo normal" Then
            Bonus = Contar + 1
            Contador.Text = Contar.ToString()
        End If
    End Sub
End Class
