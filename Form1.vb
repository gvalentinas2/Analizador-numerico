Public Class Form1
    Private Function ValidarDatos(ByVal TexTE As String, ByRef NumeroSalida As Integer) As Boolean

        If Integer.TryParse(TexTE, NumeroSalida) Then
            If NumeroSalida > 0 Then
                Return True

            Else MessageBox.Show("Ingresa un número mayor que cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        Else
            MessageBox.Show("Error formato no valido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

    End Function
    Private Function EsPar(ByVal numero As Integer) As Boolean
        If numero Mod 2 = 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Function EsFibonacci(ByVal numero As Integer) As Boolean
        If numero = 0 OrElse numero = 1 Then Return True

        Dim anterior As Integer = 0
        Dim actual As Integer = 1
        Dim siguiente As Integer = anterior + actual

        While siguiente <= numero
            If siguiente = numero Then
                Return True
            End If
            anterior = actual
            actual = siguiente
            siguiente = anterior + actual
        End While

        Return False
    End Function
    Private Function EsNumeroPerfecto(ByVal numero As Integer) As Boolean
        If numero <= 1 Then Return False

        Dim sumaDivisores As Integer = 1
        Dim limite As Integer = CInt(Math.Sqrt(numero))

        For i As Integer = 2 To limite
            If numero Mod i = 0 Then
                sumaDivisores += i
                Dim parDivisor As Integer = numero \ i
                If parDivisor <> i Then
                    sumaDivisores += parDivisor
                End If
            End If
        Next

        Return sumaDivisores = numero
    End Function
    Private Function esnumerocapicua(ByVal numero As Integer) As Boolean
        Dim respaldo As Integer = numero
        Dim numeroinvertido As Integer = 0
        Dim residuo As Integer
        While respaldo > 0
            residuo = respaldo Mod 10
            numeroinvertido = (numeroinvertido * 10) + residuo
            respaldo = respaldo \ 10
        End While

        If numero = numeroinvertido Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Function EsNumeroArmstrong(ByVal num As Long) As Boolean
        Dim textoNumero As String = num.ToString()
        Dim cantidadDigitos As Integer = textoNumero.Length
        Dim suma As Double = 0

        For Each caracter As Char In textoNumero
            Dim digito As Integer = Integer.Parse(caracter.ToString())
            suma += Math.Pow(digito, cantidadDigitos)
        Next

        Return CLng(suma) = num
    End Function
    Private Sub ComboBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ComboBox1.KeyPress
        e.Handled = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedIndex = 0 Then
            MessageBox.Show("Por favor, seleccione una operación de la lista.", "Aviso")
            Exit Sub
        End If

        Dim numeroIngresado As Integer
        If Not ValidarDatos(TextBox1.Text, numeroIngresado) Then
            Exit Sub
        End If

        Select Case ComboBox1.SelectedItem.ToString()
            Case "Verificar si es Par"
                If EsPar(numeroIngresado) = True Then
                    Label1.Text = $"El número {numeroIngresado} es par"
                Else
                    Label1.Text = $"El número {numeroIngresado} no es par"
                End If
            Case "Verificar si es Capicua"

                If esnumerocapicua(numeroIngresado) Then
                    Label1.Text = $"El número {numeroIngresado} SÍ es Capicua."
                Else
                    Label1.Text = $"El número {numeroIngresado} NO es Capicua."
                End If
            Case "Verificar si es Armstrong"
                If EsNumeroArmstrong(numeroIngresado) = True Then
                    Label1.Text = $"El número {numeroIngresado} si es armstrong"
                Else
                    Label1.Text = $"El número {numeroIngresado} no es armstrong"
                End If
            Case "Verificar si es Fibonacci"
                If EsFibonacci(numeroIngresado) Then
                    Label1.Text = $"El número {numeroIngresado} SÍ es Fibonacci."
                Else
                    Label1.Text = $"El número {numeroIngresado} NO es Fibonacci."
                End If
            Case "Verificar si es Perfecto"
                If EsNumeroPerfecto(numeroIngresado) Then
                    Label1.Text = $"El número {numeroIngresado} SÍ es Perfecto."
                Else
                    Label1.Text = $"El número {numeroIngresado} NO es Perfecto."
                End If

            Case Else
                MessageBox.Show($"Opción no reconocida: '{ComboBox1.SelectedItem}'", "Error")
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox1.Clear()
        Label1.Text = ""
        ComboBox1.SelectedIndex = 0
        TextBox1.Focus()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.SelectedIndex = 0
        Label1.Text = ""
    End Sub

End Class






