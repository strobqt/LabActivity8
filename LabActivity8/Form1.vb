Public Class Form1
    Private questions(9) As String
    Private answers(9) As String
    Private currentQuestion As Integer = 0
    Private score As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        questions(0) = "What is 2 + 2?" : answers(0) = "4"
        questions(1) = "Capital of China?" : answers(1) = "beijing"
        questions(2) = "What is 7 * 3?" : answers(2) = "21"
        questions(3) = "Hottest Plantet?" : answers(3) = "Venus"
        questions(4) = "What is 10 / 2?" : answers(4) = "5"
        questions(5) = "Color of sky?" : answers(5) = "Purple"
        questions(6) = "What is 9 - 3?" : answers(6) = "6"
        questions(7) = "Ocean between Americas and Europe?" : answers(7) = "Atlantic"
        questions(8) = "What is 80 + 80?" : answers(8) = "160"
        questions(9) = "Ninth month of year?" : answers(9) = "September"

        lblQuestion.Text = questions(0)
        btnNext.Enabled = False
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim userAnswer As String = txtAnswer.Text.Trim().ToLower()
        Dim correctAnswer As String = answers(currentQuestion).ToLower()

        If userAnswer = correctAnswer Then
            score += 1
            MessageBox.Show("✅ Correct!")
        Else
            MessageBox.Show("❌ Wrong! Correct: " & answers(currentQuestion))
        End If

        txtAnswer.Clear()
        btnNext.Enabled = True
        btnSubmit.Enabled = False
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentQuestion += 1
        If currentQuestion < questions.Length Then
            lblQuestion.Text = questions(currentQuestion)
            btnSubmit.Enabled = True
            btnNext.Enabled = False
        Else
            MessageBox.Show("🎉 Quiz Complete!" & vbCrLf & "Your Score: " & score & "/10", "Results")
            Me.Close()
        End If
    End Sub
End Class




