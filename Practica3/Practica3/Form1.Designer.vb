<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.materia1 = New System.Windows.Forms.TextBox()
        Me.materia2 = New System.Windows.Forms.TextBox()
        Me.materia3 = New System.Windows.Forms.TextBox()
        Me.materia4 = New System.Windows.Forms.TextBox()
        Me.materia5 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.resultado = New System.Windows.Forms.Label()
        Me.calcular = New System.Windows.Forms.Button()
        Me.label21 = New System.Windows.Forms.Label()
        Me.label20 = New System.Windows.Forms.Label()
        Me.label17 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.materia9 = New System.Windows.Forms.TextBox()
        Me.materia10 = New System.Windows.Forms.TextBox()
        Me.materia11 = New System.Windows.Forms.TextBox()
        Me.materia12 = New System.Windows.Forms.TextBox()
        Me.materia6 = New System.Windows.Forms.TextBox()
        Me.materia8 = New System.Windows.Forms.TextBox()
        Me.materia7 = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.materia13 = New System.Windows.Forms.TextBox()
        Me.mensaje = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(28, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Matemáticas"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(28, 29)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Sociedad y cultura"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(28, 101)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(173, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Laboratorio de medios y tecnología"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(28, 148)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(173, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Lengua adicional al español, Inglés"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(28, 198)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(117, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Orientación Vocacional"
        '
        'materia1
        '
        Me.materia1.Location = New System.Drawing.Point(289, 26)
        Me.materia1.Name = "materia1"
        Me.materia1.Size = New System.Drawing.Size(100, 20)
        Me.materia1.TabIndex = 5
        '
        'materia2
        '
        Me.materia2.Location = New System.Drawing.Point(289, 59)
        Me.materia2.Name = "materia2"
        Me.materia2.Size = New System.Drawing.Size(100, 20)
        Me.materia2.TabIndex = 6
        '
        'materia3
        '
        Me.materia3.Location = New System.Drawing.Point(289, 101)
        Me.materia3.Name = "materia3"
        Me.materia3.Size = New System.Drawing.Size(100, 20)
        Me.materia3.TabIndex = 7
        '
        'materia4
        '
        Me.materia4.Location = New System.Drawing.Point(289, 148)
        Me.materia4.Name = "materia4"
        Me.materia4.Size = New System.Drawing.Size(100, 20)
        Me.materia4.TabIndex = 8
        '
        'materia5
        '
        Me.materia5.Location = New System.Drawing.Point(289, 195)
        Me.materia5.Name = "materia5"
        Me.materia5.Size = New System.Drawing.Size(100, 20)
        Me.materia5.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(416, 29)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Promedio:"
        '
        'resultado
        '
        Me.resultado.AutoSize = True
        Me.resultado.Font = New System.Drawing.Font("Microsoft Sans Serif", 40.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.resultado.Location = New System.Drawing.Point(459, 98)
        Me.resultado.Name = "resultado"
        Me.resultado.Size = New System.Drawing.Size(58, 63)
        Me.resultado.TabIndex = 11
        Me.resultado.Text = "0"
        '
        'calcular
        '
        Me.calcular.Location = New System.Drawing.Point(430, 208)
        Me.calcular.Name = "calcular"
        Me.calcular.Size = New System.Drawing.Size(97, 51)
        Me.calcular.TabIndex = 12
        Me.calcular.Text = "Calcular promedio"
        Me.calcular.UseVisualStyleBackColor = True
        '
        'label21
        '
        Me.label21.AutoSize = True
        Me.label21.Location = New System.Drawing.Point(28, 239)
        Me.label21.Name = "label21"
        Me.label21.Size = New System.Drawing.Size(46, 13)
        Me.label21.TabIndex = 13
        Me.label21.Text = "Biología"
        '
        'label20
        '
        Me.label20.AutoSize = True
        Me.label20.Location = New System.Drawing.Point(28, 281)
        Me.label20.Name = "label20"
        Me.label20.Size = New System.Drawing.Size(63, 13)
        Me.label20.TabIndex = 14
        Me.label20.Text = "Paraescolar"
        '
        'label17
        '
        Me.label17.AutoSize = True
        Me.label17.Location = New System.Drawing.Point(28, 321)
        Me.label17.Name = "label17"
        Me.label17.Size = New System.Drawing.Size(36, 13)
        Me.label17.TabIndex = 15
        Me.label17.Text = "Física"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(28, 370)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(208, 13)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Taller de habilidades para el mundo laboral"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(28, 421)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(230, 13)
        Me.Label11.TabIndex = 17
        Me.Label11.Text = "Taller de comunicación y colaboración afectiva"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(28, 471)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(90, 13)
        Me.Label12.TabIndex = 18
        Me.Label12.Text = "Educación Física"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(28, 515)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(51, 13)
        Me.Label13.TabIndex = 19
        Me.Label13.Text = "Literatura"
        '
        'materia9
        '
        Me.materia9.Location = New System.Drawing.Point(289, 367)
        Me.materia9.Name = "materia9"
        Me.materia9.Size = New System.Drawing.Size(100, 20)
        Me.materia9.TabIndex = 20
        '
        'materia10
        '
        Me.materia10.Location = New System.Drawing.Point(289, 418)
        Me.materia10.Name = "materia10"
        Me.materia10.Size = New System.Drawing.Size(100, 20)
        Me.materia10.TabIndex = 21
        '
        'materia11
        '
        Me.materia11.Location = New System.Drawing.Point(289, 464)
        Me.materia11.Name = "materia11"
        Me.materia11.Size = New System.Drawing.Size(100, 20)
        Me.materia11.TabIndex = 22
        '
        'materia12
        '
        Me.materia12.Location = New System.Drawing.Point(289, 512)
        Me.materia12.Name = "materia12"
        Me.materia12.Size = New System.Drawing.Size(100, 20)
        Me.materia12.TabIndex = 23
        '
        'materia6
        '
        Me.materia6.Location = New System.Drawing.Point(289, 239)
        Me.materia6.Name = "materia6"
        Me.materia6.Size = New System.Drawing.Size(100, 20)
        Me.materia6.TabIndex = 24
        '
        'materia8
        '
        Me.materia8.Location = New System.Drawing.Point(289, 318)
        Me.materia8.Name = "materia8"
        Me.materia8.Size = New System.Drawing.Size(100, 20)
        Me.materia8.TabIndex = 25
        '
        'materia7
        '
        Me.materia7.Location = New System.Drawing.Point(289, 281)
        Me.materia7.Name = "materia7"
        Me.materia7.Size = New System.Drawing.Size(100, 20)
        Me.materia7.TabIndex = 26
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(28, 555)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(97, 13)
        Me.Label14.TabIndex = 27
        Me.Label14.Text = "Formación humana"
        '
        'materia13
        '
        Me.materia13.Location = New System.Drawing.Point(289, 552)
        Me.materia13.Name = "materia13"
        Me.materia13.Size = New System.Drawing.Size(100, 20)
        Me.materia13.TabIndex = 28
        '
        'mensaje
        '
        Me.mensaje.BackColor = System.Drawing.Color.Black
        Me.mensaje.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mensaje.ForeColor = System.Drawing.SystemColors.Control
        Me.mensaje.Location = New System.Drawing.Point(413, 406)
        Me.mensaje.Name = "mensaje"
        Me.mensaje.Size = New System.Drawing.Size(150, 78)
        Me.mensaje.TabIndex = 29
        Me.mensaje.Text = "Esperando datos"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(574, 617)
        Me.Controls.Add(Me.mensaje)
        Me.Controls.Add(Me.materia13)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.materia7)
        Me.Controls.Add(Me.materia8)
        Me.Controls.Add(Me.materia6)
        Me.Controls.Add(Me.materia12)
        Me.Controls.Add(Me.materia11)
        Me.Controls.Add(Me.materia10)
        Me.Controls.Add(Me.materia9)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.label17)
        Me.Controls.Add(Me.label20)
        Me.Controls.Add(Me.label21)
        Me.Controls.Add(Me.calcular)
        Me.Controls.Add(Me.resultado)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.materia5)
        Me.Controls.Add(Me.materia4)
        Me.Controls.Add(Me.materia3)
        Me.Controls.Add(Me.materia2)
        Me.Controls.Add(Me.materia1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents materia1 As TextBox
    Friend WithEvents materia2 As TextBox
    Friend WithEvents materia3 As TextBox
    Friend WithEvents materia4 As TextBox
    Friend WithEvents materia5 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents resultado As Label
    Friend WithEvents calcular As Button
    Friend WithEvents label21 As Label
    Friend WithEvents label20 As Label
    Friend WithEvents label17 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents materia9 As TextBox
    Friend WithEvents materia10 As TextBox
    Friend WithEvents materia11 As TextBox
    Friend WithEvents materia12 As TextBox
    Friend WithEvents materia6 As TextBox
    Friend WithEvents materia8 As TextBox
    Friend WithEvents materia7 As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents materia13 As TextBox
    Friend WithEvents mensaje As Label
End Class
