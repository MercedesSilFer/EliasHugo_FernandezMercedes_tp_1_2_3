<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.LNya = New System.Windows.Forms.Label()
        Me.LModificar = New System.Windows.Forms.Label()
        Me.LDni = New System.Windows.Forms.Label()
        Me.LApellido = New System.Windows.Forms.Label()
        Me.LNombre = New System.Windows.Forms.Label()
        Me.TEliminar = New System.Windows.Forms.Button()
        Me.TDni = New System.Windows.Forms.TextBox()
        Me.TApellido = New System.Windows.Forms.TextBox()
        Me.TNombre = New System.Windows.Forms.TextBox()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ErrorProvider2 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ErrorProvider3 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlPanelDatos = New System.Windows.Forms.Panel()
        Me.chkMastercard = New System.Windows.Forms.CheckBox()
        Me.chkVisa = New System.Windows.Forms.CheckBox()
        Me.chkNaranja = New System.Windows.Forms.CheckBox()
        Me.lblTarjetaCredito = New System.Windows.Forms.Label()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.lbltelefono = New System.Windows.Forms.Label()
        Me.lblNuevoCliente = New System.Windows.Forms.Label()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.RBVaron = New System.Windows.Forms.RadioButton()
        Me.RBMujer = New System.Windows.Forms.RadioButton()
        Me.picVaronMujer = New System.Windows.Forms.PictureBox()
        Me.TGuardar = New System.Windows.Forms.Button()
        Me.ErrorProvider4 = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPanelDatos.SuspendLayout()
        CType(Me.picVaronMujer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LNya
        '
        Me.LNya.AutoSize = True
        Me.LNya.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LNya.Location = New System.Drawing.Point(12, 27)
        Me.LNya.Name = "LNya"
        Me.LNya.Size = New System.Drawing.Size(145, 20)
        Me.LNya.TabIndex = 0
        Me.LNya.Text = "Nombre y Apellido"
        '
        'LModificar
        '
        Me.LModificar.AutoSize = True
        Me.LModificar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LModificar.ForeColor = System.Drawing.Color.Red
        Me.LModificar.Location = New System.Drawing.Point(178, 27)
        Me.LModificar.Name = "LModificar"
        Me.LModificar.Size = New System.Drawing.Size(78, 20)
        Me.LModificar.TabIndex = 1
        Me.LModificar.Text = "modificar"
        '
        'LDni
        '
        Me.LDni.AutoSize = True
        Me.LDni.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LDni.Location = New System.Drawing.Point(12, 101)
        Me.LDni.Name = "LDni"
        Me.LDni.Size = New System.Drawing.Size(44, 20)
        Me.LDni.TabIndex = 2
        Me.LDni.Text = "*DNI"
        '
        'LApellido
        '
        Me.LApellido.AutoSize = True
        Me.LApellido.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LApellido.Location = New System.Drawing.Point(12, 161)
        Me.LApellido.Name = "LApellido"
        Me.LApellido.Size = New System.Drawing.Size(74, 20)
        Me.LApellido.TabIndex = 3
        Me.LApellido.Text = "*Apellido"
        '
        'LNombre
        '
        Me.LNombre.AutoSize = True
        Me.LNombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LNombre.Location = New System.Drawing.Point(12, 221)
        Me.LNombre.Name = "LNombre"
        Me.LNombre.Size = New System.Drawing.Size(74, 20)
        Me.LNombre.TabIndex = 4
        Me.LNombre.Text = "*Nombre"
        '
        'TEliminar
        '
        Me.TEliminar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TEliminar.Image = Global.Practico3.My.Resources.Resources.eliminar_amigo
        Me.TEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TEliminar.Location = New System.Drawing.Point(222, 569)
        Me.TEliminar.Name = "TEliminar"
        Me.TEliminar.Size = New System.Drawing.Size(155, 57)
        Me.TEliminar.TabIndex = 6
        Me.TEliminar.Text = "Eliminar"
        Me.TEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.TEliminar.UseVisualStyleBackColor = True
        '
        'TDni
        '
        Me.TDni.BackColor = System.Drawing.SystemColors.Window
        Me.TDni.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TDni.Location = New System.Drawing.Point(166, 98)
        Me.TDni.Name = "TDni"
        Me.TDni.Size = New System.Drawing.Size(147, 27)
        Me.TDni.TabIndex = 7
        '
        'TApellido
        '
        Me.TApellido.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TApellido.Location = New System.Drawing.Point(166, 158)
        Me.TApellido.Name = "TApellido"
        Me.TApellido.Size = New System.Drawing.Size(147, 27)
        Me.TApellido.TabIndex = 8
        '
        'TNombre
        '
        Me.TNombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TNombre.Location = New System.Drawing.Point(166, 218)
        Me.TNombre.Name = "TNombre"
        Me.TNombre.Size = New System.Drawing.Size(147, 27)
        Me.TNombre.TabIndex = 9
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'ErrorProvider2
        '
        Me.ErrorProvider2.ContainerControl = Me
        '
        'ErrorProvider3
        '
        Me.ErrorProvider3.ContainerControl = Me
        '
        'pnlPanelDatos
        '
        Me.pnlPanelDatos.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.pnlPanelDatos.Controls.Add(Me.chkMastercard)
        Me.pnlPanelDatos.Controls.Add(Me.chkVisa)
        Me.pnlPanelDatos.Controls.Add(Me.chkNaranja)
        Me.pnlPanelDatos.Controls.Add(Me.lblTarjetaCredito)
        Me.pnlPanelDatos.Controls.Add(Me.txtTelefono)
        Me.pnlPanelDatos.Controls.Add(Me.lbltelefono)
        Me.pnlPanelDatos.Controls.Add(Me.LNya)
        Me.pnlPanelDatos.Controls.Add(Me.LDni)
        Me.pnlPanelDatos.Controls.Add(Me.LModificar)
        Me.pnlPanelDatos.Controls.Add(Me.TNombre)
        Me.pnlPanelDatos.Controls.Add(Me.LApellido)
        Me.pnlPanelDatos.Controls.Add(Me.TApellido)
        Me.pnlPanelDatos.Controls.Add(Me.LNombre)
        Me.pnlPanelDatos.Controls.Add(Me.TDni)
        Me.pnlPanelDatos.Location = New System.Drawing.Point(23, 78)
        Me.pnlPanelDatos.Name = "pnlPanelDatos"
        Me.pnlPanelDatos.Size = New System.Drawing.Size(403, 451)
        Me.pnlPanelDatos.TabIndex = 10
        '
        'chkMastercard
        '
        Me.chkMastercard.AutoSize = True
        Me.chkMastercard.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkMastercard.Location = New System.Drawing.Point(192, 411)
        Me.chkMastercard.Name = "chkMastercard"
        Me.chkMastercard.Size = New System.Drawing.Size(116, 24)
        Me.chkMastercard.TabIndex = 15
        Me.chkMastercard.Text = "Mastercard"
        Me.chkMastercard.UseVisualStyleBackColor = True
        '
        'chkVisa
        '
        Me.chkVisa.AutoSize = True
        Me.chkVisa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkVisa.Location = New System.Drawing.Point(192, 373)
        Me.chkVisa.Name = "chkVisa"
        Me.chkVisa.Size = New System.Drawing.Size(64, 24)
        Me.chkVisa.TabIndex = 14
        Me.chkVisa.Text = "Visa"
        Me.chkVisa.UseVisualStyleBackColor = True
        '
        'chkNaranja
        '
        Me.chkNaranja.AutoSize = True
        Me.chkNaranja.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkNaranja.Location = New System.Drawing.Point(192, 333)
        Me.chkNaranja.Name = "chkNaranja"
        Me.chkNaranja.Size = New System.Drawing.Size(89, 24)
        Me.chkNaranja.TabIndex = 13
        Me.chkNaranja.Text = "Naranja"
        Me.chkNaranja.UseVisualStyleBackColor = True
        '
        'lblTarjetaCredito
        '
        Me.lblTarjetaCredito.AutoSize = True
        Me.lblTarjetaCredito.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTarjetaCredito.Location = New System.Drawing.Point(13, 334)
        Me.lblTarjetaCredito.Name = "lblTarjetaCredito"
        Me.lblTarjetaCredito.Size = New System.Drawing.Size(154, 20)
        Me.lblTarjetaCredito.TabIndex = 12
        Me.lblTarjetaCredito.Text = "Tarjeta de créditos:"
        '
        'txtTelefono
        '
        Me.txtTelefono.Location = New System.Drawing.Point(166, 281)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(147, 22)
        Me.txtTelefono.TabIndex = 11
        '
        'lbltelefono
        '
        Me.lbltelefono.AutoSize = True
        Me.lbltelefono.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltelefono.Location = New System.Drawing.Point(12, 283)
        Me.lbltelefono.Name = "lbltelefono"
        Me.lbltelefono.Size = New System.Drawing.Size(73, 20)
        Me.lbltelefono.TabIndex = 10
        Me.lbltelefono.Text = "Teléfono"
        '
        'lblNuevoCliente
        '
        Me.lblNuevoCliente.AutoSize = True
        Me.lblNuevoCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNuevoCliente.ForeColor = System.Drawing.Color.DodgerBlue
        Me.lblNuevoCliente.Location = New System.Drawing.Point(224, 20)
        Me.lblNuevoCliente.Name = "lblNuevoCliente"
        Me.lblNuevoCliente.Size = New System.Drawing.Size(178, 29)
        Me.lblNuevoCliente.TabIndex = 11
        Me.lblNuevoCliente.Text = "Nuevo Cliente"
        '
        'btnSalir
        '
        Me.btnSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir.Image = Global.Practico3.My.Resources.Resources.cerrar_sesion
        Me.btnSalir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSalir.Location = New System.Drawing.Point(450, 569)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(140, 57)
        Me.btnSalir.TabIndex = 12
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'RBVaron
        '
        Me.RBVaron.AutoSize = True
        Me.RBVaron.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RBVaron.Location = New System.Drawing.Point(464, 357)
        Me.RBVaron.Name = "RBVaron"
        Me.RBVaron.Size = New System.Drawing.Size(74, 24)
        Me.RBVaron.TabIndex = 14
        Me.RBVaron.Text = "Varón"
        Me.RBVaron.UseVisualStyleBackColor = True
        '
        'RBMujer
        '
        Me.RBMujer.AutoSize = True
        Me.RBMujer.Checked = True
        Me.RBMujer.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RBMujer.Location = New System.Drawing.Point(580, 357)
        Me.RBMujer.Name = "RBMujer"
        Me.RBMujer.Size = New System.Drawing.Size(72, 24)
        Me.RBMujer.TabIndex = 15
        Me.RBMujer.TabStop = True
        Me.RBMujer.Text = "Mujer"
        Me.RBMujer.UseVisualStyleBackColor = True
        '
        'picVaronMujer
        '
        Me.picVaronMujer.Image = Global.Practico3.My.Resources.Resources.mujer
        Me.picVaronMujer.Location = New System.Drawing.Point(435, 78)
        Me.picVaronMujer.Name = "picVaronMujer"
        Me.picVaronMujer.Size = New System.Drawing.Size(235, 222)
        Me.picVaronMujer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picVaronMujer.TabIndex = 13
        Me.picVaronMujer.TabStop = False
        '
        'TGuardar
        '
        Me.TGuardar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TGuardar.Image = Global.Practico3.My.Resources.Resources.guardar_datos
        Me.TGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TGuardar.Location = New System.Drawing.Point(12, 569)
        Me.TGuardar.Name = "TGuardar"
        Me.TGuardar.Size = New System.Drawing.Size(168, 57)
        Me.TGuardar.TabIndex = 5
        Me.TGuardar.Text = "Guardar"
        Me.TGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.TGuardar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.TGuardar.UseVisualStyleBackColor = True
        '
        'ErrorProvider4
        '
        Me.ErrorProvider4.ContainerControl = Me
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(682, 653)
        Me.Controls.Add(Me.RBMujer)
        Me.Controls.Add(Me.RBVaron)
        Me.Controls.Add(Me.picVaronMujer)
        Me.Controls.Add(Me.btnSalir)
        Me.Controls.Add(Me.lblNuevoCliente)
        Me.Controls.Add(Me.pnlPanelDatos)
        Me.Controls.Add(Me.TEliminar)
        Me.Controls.Add(Me.TGuardar)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pequeño Formulario"
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPanelDatos.ResumeLayout(False)
        Me.pnlPanelDatos.PerformLayout()
        CType(Me.picVaronMujer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LNya As Label
    Friend WithEvents LModificar As Label
    Friend WithEvents LDni As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents TGuardar As Button
    Friend WithEvents TEliminar As Button
    Friend WithEvents TDni As TextBox
    Friend WithEvents TApellido As TextBox
    Friend WithEvents TNombre As TextBox
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents ErrorProvider2 As ErrorProvider
    Friend WithEvents ErrorProvider3 As ErrorProvider
    Friend WithEvents pnlPanelDatos As Panel
    Friend WithEvents lblNuevoCliente As Label
    Friend WithEvents btnSalir As Button
    Friend WithEvents lbltelefono As Label
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents lblTarjetaCredito As Label
    Friend WithEvents chkNaranja As CheckBox
    Friend WithEvents chkMastercard As CheckBox
    Friend WithEvents chkVisa As CheckBox
    Friend WithEvents RBVaron As RadioButton
    Friend WithEvents picVaronMujer As PictureBox
    Friend WithEvents RBMujer As RadioButton
    Friend WithEvents ErrorProvider4 As ErrorProvider
End Class
