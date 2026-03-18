Public Class Form1
    Private Sub btnSum_Click(sender As Object, e As EventArgs) Handles btnSum.Click


        Dim num1 As Double = CDbl(txtNum1.Text)
        Dim num2 As Double = CDbl(txtNum2.Text)
        Dim num3 As Double = CDbl(txtNum3.Text)

        Dim result As Double = num1 + num2 + num3

        lblResult.Text = "Sum = " & result

    End Sub

    Private Sub btnProduct_Click(sender As Object, e As EventArgs) Handles btnProduct.Click

        Dim num1 As Double = CDbl(txtNum1.Text)
        Dim num2 As Double = CDbl(txtNum2.Text)
        Dim num3 As Double = CDbl(txtNum3.Text)

        Dim result As Double = num1 * num2 * num3

        lblResult.Text = "Product = " & result
    End Sub

    Private Sub btnQuotient_Click(sender As Object, e As EventArgs) Handles btnQuotient.Click

        Dim num1 As Double
        Dim num2 As Double
        Dim num3 As Double
        Dim result As Double

        num1 = CDbl(txtNum1.Text)
        num2 = CDbl(txtNum2.Text)
        num3 = CDbl(txtNum3.Text)

        If num2 = 0 OrElse num3 = 0 Then
            lblResult.Text = "cannot divide by zero!=" & result
            Return
        End If

        result = num1 / num2 / num3

        lblResult.Text = "Quotient = " & result
    End Sub
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtNum1.Text = ""
        txtNum2.Text = ""
        txtNum3.Text = ""

        txtNum1.Focus()
    End Sub
End Class