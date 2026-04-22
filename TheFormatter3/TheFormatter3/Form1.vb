Public Class Form1
    Private Sub btnShowMessage_Click(sender As Object, e As EventArgs) Handles btnShowMessage.Click
        ' 1. I-declare ang mga given data mula sa activity
        Dim product As String = "Laptop"
        Dim price As Double = 899.99
        Dim quantity As Integer = 2

        ' 2. I-format ang message gamit ang String Interpolation ($)
        ' Kapag may $ sa unahan ng text, pwede mong ipasok yung mga variables sa loob ng { }
        Dim finalMessage As String = $"Ordered {quantity} {product}(s) at ${price} each"

        ' 3. I-display ang resulta sa isang Message Box
        MessageBox.Show(finalMessage, "The Formatter Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
