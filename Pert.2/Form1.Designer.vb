<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnShow = New Button()
        lblNama = New Label()
        lblNim = New Label()
        lblKom = New Label()
        txtNama = New TextBox()
        txtNim = New TextBox()
        txtKom = New TextBox()
        btnClose = New Button()
        btnDelete = New Button()
        SuspendLayout()
        ' 
        ' btnShow
        ' 
        btnShow.Location = New Point(208, 279)
        btnShow.Name = "btnShow"
        btnShow.Size = New Size(112, 34)
        btnShow.TabIndex = 0
        btnShow.Text = "Tampilkan"
        btnShow.UseVisualStyleBackColor = True
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(180, 110)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(63, 25)
        lblNama.TabIndex = 1
        lblNama.Text = "Nama:"
        ' 
        ' lblNim
        ' 
        lblNim.AutoSize = True
        lblNim.Location = New Point(180, 154)
        lblNim.Name = "lblNim"
        lblNim.Size = New Size(50, 25)
        lblNim.TabIndex = 2
        lblNim.Text = "NIM:"
        ' 
        ' lblKom
        ' 
        lblKom.AutoSize = True
        lblKom.Location = New Point(180, 197)
        lblKom.Name = "lblKom"
        lblKom.Size = New Size(55, 25)
        lblKom.TabIndex = 3
        lblKom.Text = "KOM:"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(266, 104)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(150, 31)
        txtNama.TabIndex = 4
        ' 
        ' txtNim
        ' 
        txtNim.Location = New Point(266, 154)
        txtNim.Name = "txtNim"
        txtNim.Size = New Size(150, 31)
        txtNim.TabIndex = 5
        ' 
        ' txtKom
        ' 
        txtKom.Location = New Point(266, 197)
        txtKom.Name = "txtKom"
        txtKom.Size = New Size(150, 31)
        txtKom.TabIndex = 6
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(346, 279)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(112, 34)
        btnClose.TabIndex = 7
        btnClose.Text = "Keluar"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(495, 279)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(112, 34)
        btnDelete.TabIndex = 8
        btnDelete.Text = "Hapus"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnDelete)
        Controls.Add(btnClose)
        Controls.Add(txtKom)
        Controls.Add(txtNim)
        Controls.Add(txtNama)
        Controls.Add(lblKom)
        Controls.Add(lblNim)
        Controls.Add(lblNama)
        Controls.Add(btnShow)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnShow As Button
    Friend WithEvents lblNama As Label
    Friend WithEvents lblNim As Label
    Friend WithEvents lblKom As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNim As TextBox
    Friend WithEvents txtKom As TextBox
    Friend WithEvents btnClose As Button
    Friend WithEvents btnDelete As Button

End Class
