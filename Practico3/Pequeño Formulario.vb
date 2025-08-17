Imports System.ComponentModel
Imports System.Text.RegularExpressions

Public Class Form1
    ' Permitir solo números en TDni y teclas de control (como retroceso)
    Private Sub TDni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TDni.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True 'Bloquear el carácter si no es un dígito o una tecla de control
            ErrorProvider1.SetError(TDni, "Solo se permiten números en el campo DNI")
        Else
            ErrorProvider1.SetError(TDni, "")
        End If
    End Sub

    ' Permitir solo letras en TApellido
    Private Sub TApellido_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TApellido.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Regex.IsMatch(e.KeyChar, "^[a-zA-Z ]$") Then
            e.Handled = True
            ErrorProvider2.SetError(TApellido, "Solo se permiten letras en el campo Apellido")
        Else
            ErrorProvider2.SetError(TApellido, "")
        End If
    End Sub

    ' Permitir solo letras en TNombre, teclas de control (como retroceso) y espacios
    Private Sub TNombre_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TNombre.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Regex.IsMatch(e.KeyChar, "^[a-zA-Z ]$") Then
            e.Handled = True
            ErrorProvider3.SetError(TNombre, "Solo se permiten letras en el campo Nombre")
        Else
            ErrorProvider3.SetError(TNombre, "")
        End If
    End Sub
    ' Permitir solo números en txtTelefono y teclas de control (como retroceso)
    Private Sub txtTelefono_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTelefono.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True 'Bloquear el carácter si no es un dígito o una tecla de control
            ErrorProvider4.SetError(txtTelefono, "Solo se permiten números en el campo Teléfono")
        Else
            ErrorProvider4.SetError(txtTelefono, "")
        End If
    End Sub

    Private Sub TGuardar_Click(sender As Object, e As EventArgs) Handles TGuardar.Click
        LModificar.Text = If(Not String.IsNullOrWhiteSpace(TApellido.Text) AndAlso Not String.IsNullOrWhiteSpace(TNombre.Text), TNombre.Text & " " & TApellido.Text, TNombre.Text & TApellido.Text)
        'Verifica si algún campo está vacío
        If String.IsNullOrWhiteSpace(TDni.Text) OrElse
           String.IsNullOrWhiteSpace(TApellido.Text) OrElse
           String.IsNullOrWhiteSpace(TNombre.Text) OrElse
           String.IsNullOrWhiteSpace(txtTelefono.Text) Then
            MessageBox.Show("Debe completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        'Validar selección de al menos una tarjeta de crédito
        If Not (chkNaranja.Checked Or chkVisa.Checked Or chkMastercard.Checked) Then
            MessageBox.Show("Debe seleccionar al menos una tarjeta de crédito", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        'Consulta de confirmación
        Dim ask As MsgBoxResult = MessageBox.Show("Seguro que desea insertar un nuevo Cliente?", "Confirmar inserción", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
        If ask = MsgBoxResult.Yes Then
            MessageBox.Show("El Cliente: " & TNombre.Text & " " & TApellido.Text & " se insertó correctamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Inserción cancelada", "Cancelación", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub TEliminar_Click(sender As Object, e As EventArgs) Handles TEliminar.Click
        ' Verifica si todos los campos están completos
        Dim dniCompleto As Boolean = Not String.IsNullOrWhiteSpace(TDni.Text)
        Dim apellidoCompleto As Boolean = Not String.IsNullOrWhiteSpace(TApellido.Text)
        Dim nombreCompleto As Boolean = Not String.IsNullOrWhiteSpace(TNombre.Text)
        Dim telefonoCompleto As Boolean = Not String.IsNullOrWhiteSpace(txtTelefono.Text)
        Dim tarjetaCompleta As Boolean = chkMastercard.Checked Or chkNaranja.Checked Or chkVisa.Checked

        If dniCompleto AndAlso apellidoCompleto AndAlso nombreCompleto AndAlso telefonoCompleto AndAlso tarjetaCompleta Then
            ' Construye el nombre completo del cliente a eliminar
            Dim nombreCompletoStr As String = TNombre.Text & " " & TApellido.Text
            ' Advertencia con foco en el botón No
            Dim ask As MsgBoxResult = MessageBox.Show("Está apunto de eliminar el Cliente: " & nombreCompletoStr, "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            If ask = MsgBoxResult.Yes Then
                ' Limpia los campos de entrada
                TDni.Clear()
                TApellido.Clear()
                TNombre.Clear()
                txtTelefono.Clear()
                chkMastercard.Checked = False
                chkNaranja.Checked = False
                chkVisa.Checked = False
                LModificar.Text = "modificar" ' Limpia el label de modificación
                ' Si se confirma la eliminación, muestra un mensaje de éxito
                MessageBox.Show("El Cliente: " & nombreCompletoStr & " se eliminó correctamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            ' Limpia solo los campos que estén llenos
            If dniCompleto Then TDni.Clear()
            If apellidoCompleto Then TApellido.Clear()
            If nombreCompleto Then TNombre.Clear()
            If telefonoCompleto Then txtTelefono.Clear()
            If chkMastercard.Checked Then chkMastercard.Checked = False
            If chkNaranja.Checked Then chkNaranja.Checked = False
            If chkVisa.Checked Then chkVisa.Checked = False
            LModificar.Text = "modificar"
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TDni_Validating(sender As Object, e As CancelEventArgs) Handles TDni.Validating
        Dim dniLength As Integer = TDni.Text.Length
        If dniLength = 0 Then
            ErrorProvider1.SetError(TDni, "")
            e.Cancel = False
        ElseIf dniLength < 7 Or dniLength > 8 Then
            ErrorProvider1.SetError(TDni, "El DNI debe tener entre 7 y 8 dígitos")
            e.Cancel = True
        Else
            ErrorProvider1.SetError(TDni, "")
        End If
    End Sub

    Private Sub TApellido_Validating(sender As Object, e As CancelEventArgs) Handles TApellido.Validating
        Dim apellidoLength As Integer = TApellido.Text.Length
        If apellidoLength = 0 Then
            ErrorProvider2.SetError(TApellido, "")
            e.Cancel = False
        ElseIf apellidoLength < 2 Or apellidoLength > 50 Then
            ErrorProvider2.SetError(TApellido, "El Apellido debe tener entre 2 y 50 caracteres")
            e.Cancel = True
        Else
            ErrorProvider2.SetError(TApellido, "")
        End If
    End Sub

    Private Sub TNombre_Validating(sender As Object, e As CancelEventArgs) Handles TNombre.Validating
        Dim nombreLength As Integer = TNombre.Text.Length
        If nombreLength = 0 Then
            ErrorProvider3.SetError(TNombre, "")
            e.Cancel = False
        ElseIf nombreLength < 2 Or nombreLength > 30 Then
            ErrorProvider3.SetError(TNombre, "El Nombre debe tener entre 2 y 30 caracteres")
            e.Cancel = True
        Else
            ErrorProvider3.SetError(TNombre, "")
        End If
    End Sub
    Private Sub txtTelefono_Validating(sender As Object, e As CancelEventArgs) Handles txtTelefono.Validating
        Dim telefonoLength As Integer = txtTelefono.Text.Length
        If telefonoLength = 0 Then
            ErrorProvider4.SetError(txtTelefono, "")
            e.Cancel = False
        ElseIf telefonoLength < 7 Or telefonoLength > 15 Then
            ErrorProvider4.SetError(txtTelefono, "El Teléfono debe tener entre 7 y 15 dígitos")
            e.Cancel = True
        Else
            ErrorProvider4.SetError(txtTelefono, "")
        End If
    End Sub

    Private Sub RBMujer_CheckedChanged(sender As Object, e As EventArgs) Handles RBMujer.CheckedChanged
        If RBMujer.Checked Then
            picVaronMujer.Image = My.Resources.mujer
        End If
    End Sub

    Private Sub RBVaron_CheckedChanged(sender As Object, e As EventArgs) Handles RBVaron.CheckedChanged
        If RBVaron.Checked Then
            picVaronMujer.Image = My.Resources.hombre
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close() ' Cierra el formulario
    End Sub
End Class
