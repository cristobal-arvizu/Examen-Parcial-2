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
        Me.components = New System.ComponentModel.Container()
        Me.SumarClick = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Contador = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Tiempo = New System.Windows.Forms.Label()
        Me.Bonusx3 = New System.Windows.Forms.PictureBox()
        Me.Bonusx2 = New System.Windows.Forms.PictureBox()
        CType(Me.Bonusx3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Bonusx2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SumarClick
        '
        Me.SumarClick.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SumarClick.Location = New System.Drawing.Point(92, 192)
        Me.SumarClick.Name = "SumarClick"
        Me.SumarClick.Size = New System.Drawing.Size(83, 37)
        Me.SumarClick.TabIndex = 0
        Me.SumarClick.Text = "Click"
        Me.SumarClick.UseVisualStyleBackColor = True
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Modo normal", "Bonus x2", "Bonus x3"})
        Me.ComboBox1.Location = New System.Drawing.Point(91, 124)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(125, 21)
        Me.ComboBox1.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(99, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Clicks Totales:"
        '
        'Contador
        '
        Me.Contador.AutoSize = True
        Me.Contador.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Contador.Location = New System.Drawing.Point(181, 64)
        Me.Contador.Name = "Contador"
        Me.Contador.Size = New System.Drawing.Size(18, 20)
        Me.Contador.TabIndex = 3
        Me.Contador.Text = "0"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(193, 400)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(154, 25)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Tiempo Activo:"
        '
        'Tiempo
        '
        Me.Tiempo.AutoSize = True
        Me.Tiempo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tiempo.Location = New System.Drawing.Point(353, 400)
        Me.Tiempo.Name = "Tiempo"
        Me.Tiempo.Size = New System.Drawing.Size(66, 25)
        Me.Tiempo.TabIndex = 6
        Me.Tiempo.Text = "00:00"
        '
        'Bonusx3
        '
        Me.Bonusx3.Image = Global.Examen_Parcial_2.My.Resources.Resources.x_d_ilustración_sobre_fondo_blanco_con_ruta_de_recorte_227441024_convertido_de_webp
        Me.Bonusx3.Location = New System.Drawing.Point(434, 191)
        Me.Bonusx3.Name = "Bonusx3"
        Me.Bonusx3.Size = New System.Drawing.Size(107, 74)
        Me.Bonusx3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Bonusx3.TabIndex = 7
        Me.Bonusx3.TabStop = False
        Me.Bonusx3.Visible = False
        '
        'Bonusx2
        '
        Me.Bonusx2.Image = Global.Examen_Parcial_2.My.Resources.Resources.images_convertido_de_jpg
        Me.Bonusx2.Location = New System.Drawing.Point(437, 103)
        Me.Bonusx2.Name = "Bonusx2"
        Me.Bonusx2.Size = New System.Drawing.Size(104, 82)
        Me.Bonusx2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Bonusx2.TabIndex = 4
        Me.Bonusx2.TabStop = False
        Me.Bonusx2.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Bonusx3)
        Me.Controls.Add(Me.Tiempo)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Bonusx2)
        Me.Controls.Add(Me.Contador)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.SumarClick)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.Bonusx3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Bonusx2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SumarClick As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Contador As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Bonusx2 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Tiempo As Label
    Friend WithEvents Bonusx3 As PictureBox
End Class
