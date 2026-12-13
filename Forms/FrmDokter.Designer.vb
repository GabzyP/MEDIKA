Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDokter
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
        tlpMain = New TableLayoutPanel()
        tlpKiri = New TableLayoutPanel()
        pnlGridAtas = New RoundedPanel()
        tlpFilter = New TableLayoutPanel()
        lblCari = New Label()
        txtCari = New TextBox()
        lblFilterPoli = New Label()
        cmbFilterPoli = New ComboBox()
        pnlDaftarDokter = New RoundedPanel()
        lblKosong = New Label()
        flpDokter = New FlowLayoutPanel()
        pnlEditor = New RoundedPanel()
        tlpEditor = New TableLayoutPanel()
        lblJudulEditor = New Label()
        tlpFoto = New TableLayoutPanel()
        picFotoDokter = New PictureBox()
        tlpFotoActions = New TableLayoutPanel()
        lblFotoDokter = New Label()
        btnPilihFoto = New Guna2Button()
        btnHapusFoto = New Guna2Button()
        lblNamaDokter = New Label()
        txtNamaDokter = New TextBox()
        lblPoli = New Label()
        cmbPoli = New ComboBox()
        lblJadwalHari = New Label()
        txtJadwalHari = New TextBox()
        tlpJam = New TableLayoutPanel()
        lblJamMulai = New Label()
        txtJamMulai = New TextBox()
        lblJamSelesai = New Label()
        txtJamSelesai = New TextBox()
        chkAktif = New CheckBox()
        tlpTombol = New TableLayoutPanel()
        btnSimpan = New Guna2Button()
        btnUbah = New Guna2Button()
        btnHapus = New Guna2Button()
        btnBersihkan = New Guna2Button()
        errDokter = New ErrorProvider(components)
        dlgPilihFoto = New OpenFileDialog()
        CType(errDokter, ComponentModel.ISupportInitialize).BeginInit()
        CType(picFotoDokter, ComponentModel.ISupportInitialize).BeginInit()
        tlpMain.SuspendLayout()
        tlpKiri.SuspendLayout()
        pnlGridAtas.SuspendLayout()
        tlpFilter.SuspendLayout()
        pnlDaftarDokter.SuspendLayout()
        pnlEditor.SuspendLayout()
        tlpEditor.SuspendLayout()
        tlpFoto.SuspendLayout()
        tlpFotoActions.SuspendLayout()
        tlpJam.SuspendLayout()
        tlpTombol.SuspendLayout()
        SuspendLayout()

        ' tlpMain
        tlpMain.ColumnCount = 2
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 360.0F))
        tlpMain.Controls.Add(tlpKiri, 0, 0)
        tlpMain.Controls.Add(pnlEditor, 1, 0)
        tlpMain.Dock = DockStyle.Fill
        tlpMain.Margin = New Padding(0)
        tlpMain.Name = "tlpMain"
        tlpMain.RowCount = 1
        tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpMain.Size = New Size(1160, 640)
        tlpMain.TabIndex = 0

        ' tlpKiri
        tlpKiri.ColumnCount = 1
        tlpKiri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpKiri.Controls.Add(pnlGridAtas, 0, 0)
        tlpKiri.Controls.Add(pnlDaftarDokter, 0, 1)
        tlpKiri.Dock = DockStyle.Fill
        tlpKiri.Margin = New Padding(0, 0, 16, 0)
        tlpKiri.Name = "tlpKiri"
        tlpKiri.RowCount = 2
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0F))
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKiri.Size = New Size(784, 640)
        tlpKiri.TabIndex = 0

        ' pnlGridAtas
        pnlGridAtas.Controls.Add(tlpFilter)
        pnlGridAtas.Dock = DockStyle.Fill
        pnlGridAtas.Margin = New Padding(0, 0, 0, 12)
        pnlGridAtas.Name = "pnlGridAtas"
        pnlGridAtas.Padding = New Padding(12, 8, 12, 8)
        pnlGridAtas.Size = New Size(784, 52)
        pnlGridAtas.TabIndex = 0

        ' tlpFilter
        tlpFilter.ColumnCount = 4
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 196.0F))
        tlpFilter.Controls.Add(lblCari, 0, 0)
        tlpFilter.Controls.Add(txtCari, 1, 0)
        tlpFilter.Controls.Add(lblFilterPoli, 2, 0)
        tlpFilter.Controls.Add(cmbFilterPoli, 3, 0)
        tlpFilter.Dock = DockStyle.Fill
        tlpFilter.Name = "tlpFilter"
        tlpFilter.RowCount = 1
        tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFilter.Size = New Size(760, 36)
        tlpFilter.TabIndex = 0

        lblCari.Anchor = AnchorStyles.Left
        lblCari.AutoSize = True
        lblCari.BackColor = Color.Transparent
        lblCari.Margin = New Padding(0, 0, 8, 0)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(39, 19)
        lblCari.TabIndex = 0
        lblCari.Text = "Cari"

        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.Margin = New Padding(0, 4, 16, 4)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Nama dokter..."
        txtCari.Size = New Size(455, 25)
        txtCari.TabIndex = 1

        lblFilterPoli.Anchor = AnchorStyles.Left
        lblFilterPoli.AutoSize = True
        lblFilterPoli.BackColor = Color.Transparent
        lblFilterPoli.Margin = New Padding(0, 0, 8, 0)
        lblFilterPoli.Name = "lblFilterPoli"
        lblFilterPoli.Size = New Size(30, 19)
        lblFilterPoli.TabIndex = 2
        lblFilterPoli.Text = "Poli"

        cmbFilterPoli.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterPoli.Margin = New Padding(0, 4, 0, 4)
        cmbFilterPoli.Name = "cmbFilterPoli"
        cmbFilterPoli.Size = New Size(190, 25)
        cmbFilterPoli.TabIndex = 3

        ' pnlDaftarDokter
        pnlDaftarDokter.Controls.Add(lblKosong)
        pnlDaftarDokter.Controls.Add(flpDokter)
        pnlDaftarDokter.Dock = DockStyle.Fill
        pnlDaftarDokter.Margin = New Padding(0)
        pnlDaftarDokter.Name = "pnlDaftarDokter"
        pnlDaftarDokter.Padding = New Padding(12)
        pnlDaftarDokter.Size = New Size(784, 576)
        pnlDaftarDokter.TabIndex = 1

        ' flpDokter
        flpDokter.AutoScroll = True
        flpDokter.Dock = DockStyle.Fill
        flpDokter.FlowDirection = FlowDirection.LeftToRight
        flpDokter.Name = "flpDokter"
        flpDokter.Padding = New Padding(4)
        flpDokter.Size = New Size(760, 552)
        flpDokter.TabIndex = 0
        flpDokter.WrapContents = True

        ' lblKosong
        lblKosong.BackColor = Color.Transparent
        lblKosong.Dock = DockStyle.Fill
        lblKosong.Name = "lblKosong"
        lblKosong.Size = New Size(760, 552)
        lblKosong.TabIndex = 1
        lblKosong.Text = "Tidak ada dokter yang sesuai filter."
        lblKosong.TextAlign = ContentAlignment.MiddleCenter
        lblKosong.Visible = False

        ' pnlEditor
        pnlEditor.AutoScroll = True
        pnlEditor.Controls.Add(tlpEditor)
        pnlEditor.Dock = DockStyle.Fill
        pnlEditor.Margin = New Padding(0)
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Padding = New Padding(16, 14, 18, 16)
        pnlEditor.Size = New Size(360, 640)
        pnlEditor.TabIndex = 1

        ' tlpEditor
        tlpEditor.AutoSize = True
        tlpEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpEditor.BackColor = Color.Transparent
        tlpEditor.ColumnCount = 1
        tlpEditor.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpEditor.Controls.Add(lblJudulEditor, 0, 0)
        tlpEditor.Controls.Add(tlpFoto, 0, 1)
        tlpEditor.Controls.Add(lblNamaDokter, 0, 2)
        tlpEditor.Controls.Add(txtNamaDokter, 0, 3)
        tlpEditor.Controls.Add(lblPoli, 0, 4)
        tlpEditor.Controls.Add(cmbPoli, 0, 5)
        tlpEditor.Controls.Add(lblJadwalHari, 0, 6)
        tlpEditor.Controls.Add(txtJadwalHari, 0, 7)
        tlpEditor.Controls.Add(tlpJam, 0, 8)
        tlpEditor.Controls.Add(chkAktif, 0, 9)
        tlpEditor.Controls.Add(tlpTombol, 0, 10)
        tlpEditor.Dock = DockStyle.Top
        tlpEditor.Margin = New Padding(0)
        tlpEditor.Name = "tlpEditor"
        tlpEditor.RowCount = 11
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpEditor.TabIndex = 0

        lblJudulEditor.AutoSize = True
        lblJudulEditor.BackColor = Color.Transparent
        lblJudulEditor.Margin = New Padding(0, 0, 0, 12)
        lblJudulEditor.Name = "lblJudulEditor"
        lblJudulEditor.TabIndex = 0
        lblJudulEditor.Text = "Detail Dokter"

        ' tlpFoto
        tlpFoto.AutoSize = True
        tlpFoto.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFoto.BackColor = Color.Transparent
        tlpFoto.ColumnCount = 2
        tlpFoto.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFoto.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFoto.Controls.Add(picFotoDokter, 0, 0)
        tlpFoto.Controls.Add(tlpFotoActions, 1, 0)
        tlpFoto.Dock = DockStyle.Top
        tlpFoto.Margin = New Padding(0, 0, 0, 14)
        tlpFoto.Name = "tlpFoto"
        tlpFoto.RowCount = 1
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFoto.TabIndex = 1

        picFotoDokter.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        picFotoDokter.BorderStyle = BorderStyle.FixedSingle
        picFotoDokter.Margin = New Padding(0, 2, 12, 0)
        picFotoDokter.Name = "picFotoDokter"
        picFotoDokter.Size = New Size(86, 86)
        picFotoDokter.SizeMode = PictureBoxSizeMode.Zoom
        picFotoDokter.TabIndex = 0
        picFotoDokter.TabStop = False

        ' tlpFotoActions
        tlpFotoActions.AutoSize = True
        tlpFotoActions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFotoActions.BackColor = Color.Transparent
        tlpFotoActions.ColumnCount = 1
        tlpFotoActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFotoActions.Controls.Add(lblFotoDokter, 0, 0)
        tlpFotoActions.Controls.Add(btnPilihFoto, 0, 1)
        tlpFotoActions.Controls.Add(btnHapusFoto, 0, 2)
        tlpFotoActions.Dock = DockStyle.Fill
        tlpFotoActions.Margin = New Padding(0)
        tlpFotoActions.Name = "tlpFotoActions"
        tlpFotoActions.RowCount = 3
        tlpFotoActions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFotoActions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFotoActions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFotoActions.TabIndex = 1

        lblFotoDokter.AutoSize = True
        lblFotoDokter.BackColor = Color.Transparent
        lblFotoDokter.Margin = New Padding(0, 0, 0, 6)
        lblFotoDokter.Name = "lblFotoDokter"
        lblFotoDokter.TabIndex = 0
        lblFotoDokter.Text = "Foto Profil"

        btnPilihFoto.Dock = DockStyle.Top
        btnPilihFoto.Margin = New Padding(0, 0, 0, 6)
        btnPilihFoto.Name = "btnPilihFoto"
        btnPilihFoto.Size = New Size(220, 32)
        btnPilihFoto.TabIndex = 1
        btnPilihFoto.Text = "Pilih Foto"

        btnHapusFoto.Dock = DockStyle.Top
        btnHapusFoto.Margin = New Padding(0)
        btnHapusFoto.Name = "btnHapusFoto"
        btnHapusFoto.Size = New Size(220, 32)
        btnHapusFoto.TabIndex = 2
        btnHapusFoto.Text = "Hapus Foto"

        lblNamaDokter.AutoSize = True
        lblNamaDokter.BackColor = Color.Transparent
        lblNamaDokter.Margin = New Padding(0, 0, 0, 5)
        lblNamaDokter.Name = "lblNamaDokter"
        lblNamaDokter.TabIndex = 2
        lblNamaDokter.Text = "Nama Dokter"

        txtNamaDokter.Dock = DockStyle.Top
        txtNamaDokter.Margin = New Padding(0, 0, 0, 12)
        txtNamaDokter.Name = "txtNamaDokter"
        txtNamaDokter.TabIndex = 3

        lblPoli.AutoSize = True
        lblPoli.BackColor = Color.Transparent
        lblPoli.Margin = New Padding(0, 0, 0, 5)
        lblPoli.Name = "lblPoli"
        lblPoli.TabIndex = 4
        lblPoli.Text = "Poli"

        cmbPoli.Dock = DockStyle.Top
        cmbPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPoli.Margin = New Padding(0, 0, 0, 12)
        cmbPoli.Name = "cmbPoli"
        cmbPoli.TabIndex = 5

        lblJadwalHari.AutoSize = True
        lblJadwalHari.BackColor = Color.Transparent
        lblJadwalHari.Margin = New Padding(0, 0, 0, 5)
        lblJadwalHari.Name = "lblJadwalHari"
        lblJadwalHari.TabIndex = 6
        lblJadwalHari.Text = "Jadwal Hari"

        txtJadwalHari.Dock = DockStyle.Top
        txtJadwalHari.Margin = New Padding(0, 0, 0, 12)
        txtJadwalHari.Name = "txtJadwalHari"
        txtJadwalHari.PlaceholderText = "Senin-Jumat"
        txtJadwalHari.TabIndex = 7

        ' tlpJam
        tlpJam.AutoSize = True
        tlpJam.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpJam.BackColor = Color.Transparent
        tlpJam.ColumnCount = 2
        tlpJam.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpJam.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpJam.Controls.Add(lblJamMulai, 0, 0)
        tlpJam.Controls.Add(lblJamSelesai, 1, 0)
        tlpJam.Controls.Add(txtJamMulai, 0, 1)
        tlpJam.Controls.Add(txtJamSelesai, 1, 1)
        tlpJam.Dock = DockStyle.Top
        tlpJam.Margin = New Padding(0, 0, 0, 12)
        tlpJam.Name = "tlpJam"
        tlpJam.RowCount = 2
        tlpJam.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpJam.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpJam.TabIndex = 8

        lblJamMulai.AutoSize = True
        lblJamMulai.BackColor = Color.Transparent
        lblJamMulai.Margin = New Padding(0, 0, 6, 5)
        lblJamMulai.Name = "lblJamMulai"
        lblJamMulai.TabIndex = 0
        lblJamMulai.Text = "Jam Mulai"

        lblJamSelesai.AutoSize = True
        lblJamSelesai.BackColor = Color.Transparent
        lblJamSelesai.Margin = New Padding(6, 0, 0, 5)
        lblJamSelesai.Name = "lblJamSelesai"
        lblJamSelesai.TabIndex = 1
        lblJamSelesai.Text = "Jam Selesai"

        txtJamMulai.Dock = DockStyle.Top
        txtJamMulai.Margin = New Padding(0, 0, 6, 0)
        txtJamMulai.Name = "txtJamMulai"
        txtJamMulai.PlaceholderText = "08:00"
        txtJamMulai.TabIndex = 2

        txtJamSelesai.Dock = DockStyle.Top
        txtJamSelesai.Margin = New Padding(6, 0, 0, 0)
        txtJamSelesai.Name = "txtJamSelesai"
        txtJamSelesai.PlaceholderText = "14:00"
        txtJamSelesai.TabIndex = 3

        chkAktif.AutoSize = True
        chkAktif.BackColor = Color.Transparent
        chkAktif.Checked = True
        chkAktif.Margin = New Padding(0, 2, 0, 14)
        chkAktif.Name = "chkAktif"
        chkAktif.TabIndex = 9
        chkAktif.Text = "Dokter Aktif"
        chkAktif.UseVisualStyleBackColor = False

        ' tlpTombol
        tlpTombol.AutoSize = True
        tlpTombol.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpTombol.BackColor = Color.Transparent
        tlpTombol.ColumnCount = 2
        tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTombol.Controls.Add(btnSimpan, 0, 0)
        tlpTombol.Controls.Add(btnUbah, 1, 0)
        tlpTombol.Controls.Add(btnHapus, 0, 1)
        tlpTombol.Controls.Add(btnBersihkan, 1, 1)
        tlpTombol.Dock = DockStyle.Top
        tlpTombol.Margin = New Padding(0, 0, 0, 6)
        tlpTombol.Name = "tlpTombol"
        tlpTombol.RowCount = 2
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTombol.TabIndex = 10

        btnSimpan.Dock = DockStyle.Top
        btnSimpan.Margin = New Padding(0, 0, 6, 8)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(156, 36)
        btnSimpan.TabIndex = 0
        btnSimpan.Text = "Simpan"

        btnUbah.Dock = DockStyle.Top
        btnUbah.Enabled = False
        btnUbah.Margin = New Padding(6, 0, 0, 8)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(156, 36)
        btnUbah.TabIndex = 1
        btnUbah.Text = "Ubah"

        btnHapus.Dock = DockStyle.Top
        btnHapus.Enabled = False
        btnHapus.Margin = New Padding(0, 0, 6, 0)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(156, 36)
        btnHapus.TabIndex = 2
        btnHapus.Text = "Hapus"

        btnBersihkan.Dock = DockStyle.Top
        btnBersihkan.Margin = New Padding(6, 0, 0, 0)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(156, 36)
        btnBersihkan.TabIndex = 3
        btnBersihkan.Text = "Bersihkan"

        errDokter.ContainerControl = Me

        dlgPilihFoto.Filter = "File Gambar (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
        dlgPilihFoto.Title = "Pilih Foto Profil Dokter"

        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 640)
        Controls.Add(tlpMain)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmDokter"
        Text = "Medika — Data Dokter"

        CType(picFotoDokter, ComponentModel.ISupportInitialize).EndInit()
        CType(errDokter, ComponentModel.ISupportInitialize).EndInit()
        tlpTombol.ResumeLayout(False)
        tlpJam.ResumeLayout(False)
        tlpJam.PerformLayout()
        tlpFotoActions.ResumeLayout(False)
        tlpFotoActions.PerformLayout()
        tlpFoto.ResumeLayout(False)
        tlpFoto.PerformLayout()
        tlpEditor.ResumeLayout(False)
        tlpEditor.PerformLayout()
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        pnlDaftarDokter.ResumeLayout(False)
        tlpFilter.ResumeLayout(False)
        tlpFilter.PerformLayout()
        pnlGridAtas.ResumeLayout(False)
        tlpKiri.ResumeLayout(False)
        tlpMain.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents tlpKiri As TableLayoutPanel
    Friend WithEvents pnlGridAtas As RoundedPanel
    Friend WithEvents tlpFilter As TableLayoutPanel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterPoli As Label
    Friend WithEvents cmbFilterPoli As ComboBox
    Friend WithEvents pnlDaftarDokter As RoundedPanel
    Friend WithEvents flpDokter As FlowLayoutPanel
    Friend WithEvents lblKosong As Label
    Friend WithEvents pnlEditor As RoundedPanel
    Friend WithEvents tlpEditor As TableLayoutPanel
    Friend WithEvents lblJudulEditor As Label
    Friend WithEvents tlpFoto As TableLayoutPanel
    Friend WithEvents picFotoDokter As PictureBox
    Friend WithEvents tlpFotoActions As TableLayoutPanel
    Friend WithEvents lblFotoDokter As Label
    Friend WithEvents btnPilihFoto As Guna2Button
    Friend WithEvents btnHapusFoto As Guna2Button
    Friend WithEvents lblNamaDokter As Label
    Friend WithEvents txtNamaDokter As TextBox
    Friend WithEvents lblPoli As Label
    Friend WithEvents cmbPoli As ComboBox
    Friend WithEvents lblJadwalHari As Label
    Friend WithEvents txtJadwalHari As TextBox
    Friend WithEvents tlpJam As TableLayoutPanel
    Friend WithEvents lblJamMulai As Label
    Friend WithEvents txtJamMulai As TextBox
    Friend WithEvents lblJamSelesai As Label
    Friend WithEvents txtJamSelesai As TextBox
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents tlpTombol As TableLayoutPanel
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnUbah As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents errDokter As ErrorProvider
    Friend WithEvents dlgPilihFoto As OpenFileDialog
End Class
End Namespace
