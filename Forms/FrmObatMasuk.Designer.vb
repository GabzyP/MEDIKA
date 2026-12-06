Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmObatMasuk
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        pnlCard = New RoundedPanel()
        lblJudul = New Label()
        lblNamaObat = New Label()
        lblStokSekarang = New Label()
        lblJumlah = New Label()
        nudJumlah = New NumericUpDown()
        lblKeterangan = New Label()
        txtKeterangan = New TextBox()
        btnSimpan = New Guna2Button()
        btnBatal = New Guna2Button()
        errMasuk = New ErrorProvider(components)
        CType(nudJumlah, ComponentModel.ISupportInitialize).BeginInit()
        CType(errMasuk, ComponentModel.ISupportInitialize).BeginInit()
        pnlCard.SuspendLayout()
        SuspendLayout()

        pnlCard.Controls.Add(btnBatal)
        pnlCard.Controls.Add(btnSimpan)
        pnlCard.Controls.Add(txtKeterangan)
        pnlCard.Controls.Add(lblKeterangan)
        pnlCard.Controls.Add(nudJumlah)
        pnlCard.Controls.Add(lblJumlah)
        pnlCard.Controls.Add(lblStokSekarang)
        pnlCard.Controls.Add(lblNamaObat)
        pnlCard.Controls.Add(lblJudul)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(388, 286)

        lblJudul.AutoSize = True
        lblJudul.BackColor = Color.Transparent
        lblJudul.Location = New Point(20, 18)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(110, 25)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Obat Masuk"

        lblNamaObat.AutoSize = True
        lblNamaObat.BackColor = Color.Transparent
        lblNamaObat.Location = New Point(20, 50)
        lblNamaObat.Name = "lblNamaObat"
        lblNamaObat.Size = New Size(80, 19)
        lblNamaObat.TabIndex = 1
        lblNamaObat.Text = "-"

        lblStokSekarang.AutoSize = True
        lblStokSekarang.BackColor = Color.Transparent
        lblStokSekarang.Location = New Point(20, 74)
        lblStokSekarang.Name = "lblStokSekarang"
        lblStokSekarang.Size = New Size(90, 19)
        lblStokSekarang.TabIndex = 2
        lblStokSekarang.Text = "Stok saat ini: 0"

        lblJumlah.AutoSize = True
        lblJumlah.BackColor = Color.Transparent
        lblJumlah.Location = New Point(20, 108)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(96, 19)
        lblJumlah.TabIndex = 3
        lblJumlah.Text = "Jumlah Masuk"

        nudJumlah.Location = New Point(20, 130)
        nudJumlah.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        nudJumlah.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudJumlah.Name = "nudJumlah"
        nudJumlah.Size = New Size(344, 25)
        nudJumlah.TabIndex = 4
        nudJumlah.Value = New Decimal(New Integer() {1, 0, 0, 0})

        lblKeterangan.AutoSize = True
        lblKeterangan.BackColor = Color.Transparent
        lblKeterangan.Location = New Point(20, 166)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(78, 19)
        lblKeterangan.TabIndex = 5
        lblKeterangan.Text = "Keterangan"

        txtKeterangan.Location = New Point(20, 188)
        txtKeterangan.Name = "txtKeterangan"
        txtKeterangan.Size = New Size(344, 25)
        txtKeterangan.TabIndex = 6
        txtKeterangan.Text = "Pembelian"

        btnSimpan.Location = New Point(20, 230)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(166, 36)
        btnSimpan.TabIndex = 7
        btnSimpan.Text = "Simpan"

        btnBatal.Location = New Point(198, 230)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(166, 36)
        btnBatal.TabIndex = 8
        btnBatal.Text = "Batal"

        errMasuk.ContainerControl = Me

        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnBatal
        ClientSize = New Size(420, 318)
        Controls.Add(pnlCard)
        Font = New Font("Segoe UI", 10.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FrmObatMasuk"
        Padding = New Padding(16)
        StartPosition = FormStartPosition.CenterParent
        Text = "Medika — Obat Masuk"

        CType(nudJumlah, ComponentModel.ISupportInitialize).EndInit()
        CType(errMasuk, ComponentModel.ISupportInitialize).EndInit()
        pnlCard.ResumeLayout(False)
        pnlCard.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlCard As RoundedPanel
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblNamaObat As Label
    Friend WithEvents lblStokSekarang As Label
    Friend WithEvents lblJumlah As Label
    Friend WithEvents nudJumlah As NumericUpDown
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents txtKeterangan As TextBox
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnBatal As Guna2Button
    Friend WithEvents errMasuk As ErrorProvider
End Class
End Namespace
