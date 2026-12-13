Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPasien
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
        lblFilterJk = New Label()
        cmbFilterJk = New ComboBox()
        pnlGridPasien = New RoundedPanel()
        dgvPasien = New DataGridView()
        colIdPasien = New DataGridViewTextBoxColumn()
        colNoRm = New DataGridViewTextBoxColumn()
        colNik = New DataGridViewTextBoxColumn()
        colNamaPasien = New DataGridViewTextBoxColumn()
        colTglLahir = New DataGridViewTextBoxColumn()
        colJenisKelamin = New DataGridViewTextBoxColumn()
        colAlamat = New DataGridViewTextBoxColumn()
        colNoHp = New DataGridViewTextBoxColumn()
        tlpKanan = New TableLayoutPanel()
        pnlRingkasanPasien = New RoundedPanel()
        lblRingkasanJudul = New Label()
        lblRingkasanNama = New Label()
        lblRingkasanInfo = New Label()
        lblRingkasanKunjungan = New Label()
        lblRingkasanDiagnosa = New Label()
        btnLihatRiwayat = New Guna2Button()
        pnlEditor = New RoundedPanel()
        lblNoRm = New Label()
        txtNoRm = New TextBox()
        btnGenerateRm = New Guna2Button()
        lblNik = New Label()
        txtNik = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblTglLahir = New Label()
        dtpTglLahir = New DateTimePicker()
        grpJenisKelamin = New GroupBox()
        rdoLaki = New RadioButton()
        rdoPerempuan = New RadioButton()
        lblAlamat = New Label()
        txtAlamat = New TextBox()
        lblNoHp = New Label()
        txtNoHp = New TextBox()
        tlpTombol = New TableLayoutPanel()
        btnSimpan = New Guna2Button()
        btnHapus = New Guna2Button()
        btnBersihkan = New Guna2Button()
        errPasien = New ErrorProvider(components)
        CType(dgvPasien, ComponentModel.ISupportInitialize).BeginInit()
        CType(errPasien, ComponentModel.ISupportInitialize).BeginInit()
        tlpMain.SuspendLayout()
        tlpKiri.SuspendLayout()
        pnlGridAtas.SuspendLayout()
        tlpFilter.SuspendLayout()
        pnlGridPasien.SuspendLayout()
        tlpKanan.SuspendLayout()
        pnlRingkasanPasien.SuspendLayout()
        pnlEditor.SuspendLayout()
        tlpTombol.SuspendLayout()
        grpJenisKelamin.SuspendLayout()
        SuspendLayout()

        ' tlpMain
        tlpMain.ColumnCount = 2
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 376.0F))
        tlpMain.Controls.Add(tlpKiri, 0, 0)
        tlpMain.Controls.Add(tlpKanan, 1, 0)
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
        tlpKiri.Controls.Add(pnlGridPasien, 0, 1)
        tlpKiri.Dock = DockStyle.Fill
        tlpKiri.Margin = New Padding(0, 0, 16, 0)
        tlpKiri.Name = "tlpKiri"
        tlpKiri.RowCount = 2
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0F))
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKiri.Size = New Size(768, 640)
        tlpKiri.TabIndex = 0

        ' pnlGridAtas
        pnlGridAtas.Controls.Add(tlpFilter)
        pnlGridAtas.Dock = DockStyle.Fill
        pnlGridAtas.Margin = New Padding(0, 0, 0, 12)
        pnlGridAtas.Name = "pnlGridAtas"
        pnlGridAtas.Padding = New Padding(12, 8, 12, 8)
        pnlGridAtas.Size = New Size(768, 52)
        pnlGridAtas.TabIndex = 0

        ' tlpFilter
        tlpFilter.ColumnCount = 4
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180.0F))
        tlpFilter.Controls.Add(lblCari, 0, 0)
        tlpFilter.Controls.Add(txtCari, 1, 0)
        tlpFilter.Controls.Add(lblFilterJk, 2, 0)
        tlpFilter.Controls.Add(cmbFilterJk, 3, 0)
        tlpFilter.Dock = DockStyle.Fill
        tlpFilter.Name = "tlpFilter"
        tlpFilter.RowCount = 1
        tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFilter.Size = New Size(744, 36)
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
        txtCari.PlaceholderText = "Nama atau No. RM..."
        txtCari.Size = New Size(380, 25)
        txtCari.TabIndex = 1

        lblFilterJk.Anchor = AnchorStyles.Left
        lblFilterJk.AutoSize = True
        lblFilterJk.BackColor = Color.Transparent
        lblFilterJk.Margin = New Padding(0, 0, 8, 0)
        lblFilterJk.Name = "lblFilterJk"
        lblFilterJk.Size = New Size(86, 19)
        lblFilterJk.TabIndex = 2
        lblFilterJk.Text = "Jenis Kelamin"

        cmbFilterJk.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbFilterJk.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterJk.Items.AddRange(New Object() {"Semua", "Laki-laki", "Perempuan"})
        cmbFilterJk.Margin = New Padding(0, 4, 0, 4)
        cmbFilterJk.Name = "cmbFilterJk"
        cmbFilterJk.Size = New Size(174, 25)
        cmbFilterJk.TabIndex = 3

        ' pnlGridPasien
        pnlGridPasien.Controls.Add(dgvPasien)
        pnlGridPasien.Dock = DockStyle.Fill
        pnlGridPasien.Margin = New Padding(0)
        pnlGridPasien.Name = "pnlGridPasien"
        pnlGridPasien.Padding = New Padding(12)
        pnlGridPasien.Size = New Size(768, 576)
        pnlGridPasien.TabIndex = 1

        ' dgvPasien
        dgvPasien.AllowUserToAddRows = False
        dgvPasien.AllowUserToDeleteRows = False
        dgvPasien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPasien.Columns.AddRange(New DataGridViewColumn() {colIdPasien, colNoRm, colNik, colNamaPasien, colTglLahir, colJenisKelamin, colAlamat, colNoHp})
        dgvPasien.Dock = DockStyle.Fill
        dgvPasien.Name = "dgvPasien"
        dgvPasien.ReadOnly = True
        dgvPasien.RowHeadersVisible = False
        dgvPasien.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPasien.Size = New Size(744, 552)
        dgvPasien.TabIndex = 0
        colIdPasien.DataPropertyName = "id_pasien"
        colIdPasien.HeaderText = "ID"
        colIdPasien.Name = "colIdPasien"
        colIdPasien.Visible = False
        colNoRm.DataPropertyName = "no_rm"
        colNoRm.HeaderText = "No RM"
        colNoRm.Name = "colNoRm"
        colNik.DataPropertyName = "nik"
        colNik.HeaderText = "NIK"
        colNik.Name = "colNik"
        colNamaPasien.DataPropertyName = "nama_pasien"
        colNamaPasien.HeaderText = "Nama"
        colNamaPasien.Name = "colNamaPasien"
        colTglLahir.DataPropertyName = "tgl_lahir"
        colTglLahir.HeaderText = "Tanggal Lahir"
        colTglLahir.Name = "colTglLahir"
        colJenisKelamin.DataPropertyName = "jenis_kelamin"
        colJenisKelamin.HeaderText = "Jenis Kelamin"
        colJenisKelamin.Name = "colJenisKelamin"
        colAlamat.DataPropertyName = "alamat"
        colAlamat.HeaderText = "Alamat"
        colAlamat.Name = "colAlamat"
        colNoHp.DataPropertyName = "no_hp"
        colNoHp.HeaderText = "No HP"
        colNoHp.Name = "colNoHp"

        ' tlpKanan
        tlpKanan.ColumnCount = 1
        tlpKanan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpKanan.Controls.Add(pnlRingkasanPasien, 0, 0)
        tlpKanan.Controls.Add(pnlEditor, 0, 1)
        tlpKanan.Dock = DockStyle.Fill
        tlpKanan.Margin = New Padding(0)
        tlpKanan.Name = "tlpKanan"
        tlpKanan.RowCount = 2
        tlpKanan.RowStyles.Add(New RowStyle(SizeType.Absolute, 188.0F))
        tlpKanan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKanan.Size = New Size(376, 640)
        tlpKanan.TabIndex = 1

        ' pnlRingkasanPasien
        pnlRingkasanPasien.AccentWidth = 4
        pnlRingkasanPasien.Controls.Add(btnLihatRiwayat)
        pnlRingkasanPasien.Controls.Add(lblRingkasanDiagnosa)
        pnlRingkasanPasien.Controls.Add(lblRingkasanKunjungan)
        pnlRingkasanPasien.Controls.Add(lblRingkasanInfo)
        pnlRingkasanPasien.Controls.Add(lblRingkasanNama)
        pnlRingkasanPasien.Controls.Add(lblRingkasanJudul)
        pnlRingkasanPasien.Dock = DockStyle.Fill
        pnlRingkasanPasien.Margin = New Padding(0, 0, 0, 12)
        pnlRingkasanPasien.Name = "pnlRingkasanPasien"
        pnlRingkasanPasien.Size = New Size(376, 176)
        pnlRingkasanPasien.TabIndex = 0

        lblRingkasanJudul.AutoSize = True
        lblRingkasanJudul.BackColor = Color.Transparent
        lblRingkasanJudul.Location = New Point(16, 10)
        lblRingkasanJudul.Name = "lblRingkasanJudul"
        lblRingkasanJudul.Size = New Size(134, 21)
        lblRingkasanJudul.TabIndex = 0
        lblRingkasanJudul.Text = "Ringkasan Pasien"

        lblRingkasanNama.AutoSize = True
        lblRingkasanNama.BackColor = Color.Transparent
        lblRingkasanNama.Location = New Point(16, 36)
        lblRingkasanNama.Name = "lblRingkasanNama"
        lblRingkasanNama.Size = New Size(150, 19)
        lblRingkasanNama.TabIndex = 1
        lblRingkasanNama.Text = "Pilih pasien di tabel"

        lblRingkasanInfo.AutoSize = True
        lblRingkasanInfo.BackColor = Color.Transparent
        lblRingkasanInfo.Location = New Point(16, 58)
        lblRingkasanInfo.Name = "lblRingkasanInfo"
        lblRingkasanInfo.Size = New Size(142, 17)
        lblRingkasanInfo.TabIndex = 2
        lblRingkasanInfo.Text = "No. RM: - | Usia: -"

        lblRingkasanKunjungan.AutoSize = True
        lblRingkasanKunjungan.BackColor = Color.Transparent
        lblRingkasanKunjungan.Location = New Point(16, 80)
        lblRingkasanKunjungan.Name = "lblRingkasanKunjungan"
        lblRingkasanKunjungan.Size = New Size(176, 17)
        lblRingkasanKunjungan.TabIndex = 3
        lblRingkasanKunjungan.Text = "Kunjungan: 0 | Terakhir: -"

        lblRingkasanDiagnosa.AutoSize = True
        lblRingkasanDiagnosa.BackColor = Color.Transparent
        lblRingkasanDiagnosa.Location = New Point(16, 102)
        lblRingkasanDiagnosa.Name = "lblRingkasanDiagnosa"
        lblRingkasanDiagnosa.Size = New Size(136, 17)
        lblRingkasanDiagnosa.TabIndex = 4
        lblRingkasanDiagnosa.Text = "Diagnosa terakhir: -"

        btnLihatRiwayat.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        btnLihatRiwayat.Enabled = False
        btnLihatRiwayat.Location = New Point(16, 128)
        btnLihatRiwayat.Name = "btnLihatRiwayat"
        btnLihatRiwayat.Size = New Size(344, 36)
        btnLihatRiwayat.TabIndex = 5
        btnLihatRiwayat.Text = "Lihat Riwayat"

        ' pnlEditor
        pnlEditor.AutoScroll = True
        pnlEditor.Controls.Add(tlpTombol)
        pnlEditor.Controls.Add(lblNoHp)
        pnlEditor.Controls.Add(txtNoHp)
        pnlEditor.Controls.Add(txtAlamat)
        pnlEditor.Controls.Add(lblAlamat)
        pnlEditor.Controls.Add(grpJenisKelamin)
        pnlEditor.Controls.Add(dtpTglLahir)
        pnlEditor.Controls.Add(lblTglLahir)
        pnlEditor.Controls.Add(txtNama)
        pnlEditor.Controls.Add(lblNama)
        pnlEditor.Controls.Add(txtNik)
        pnlEditor.Controls.Add(lblNik)
        pnlEditor.Controls.Add(btnGenerateRm)
        pnlEditor.Controls.Add(txtNoRm)
        pnlEditor.Controls.Add(lblNoRm)
        pnlEditor.Dock = DockStyle.Fill
        pnlEditor.Margin = New Padding(0)
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(376, 494)
        pnlEditor.TabIndex = 1

        lblNoRm.AutoSize = True
        lblNoRm.BackColor = Color.Transparent
        lblNoRm.Location = New Point(16, 14)
        lblNoRm.Name = "lblNoRm"
        lblNoRm.Size = New Size(118, 19)
        lblNoRm.TabIndex = 0
        lblNoRm.Text = "No. Rekam Medis"

        txtNoRm.Location = New Point(16, 36)
        txtNoRm.Name = "txtNoRm"
        txtNoRm.Size = New Size(220, 25)
        txtNoRm.TabIndex = 1

        btnGenerateRm.Location = New Point(244, 32)
        btnGenerateRm.Name = "btnGenerateRm"
        btnGenerateRm.Size = New Size(112, 32)
        btnGenerateRm.TabIndex = 2
        btnGenerateRm.Text = "Buat No RM"

        lblNik.AutoSize = True
        lblNik.BackColor = Color.Transparent
        lblNik.Location = New Point(16, 70)
        lblNik.Name = "lblNik"
        lblNik.Size = New Size(30, 19)
        lblNik.TabIndex = 3
        lblNik.Text = "NIK"

        txtNik.Location = New Point(16, 92)
        txtNik.MaxLength = 16
        txtNik.Name = "txtNik"
        txtNik.Size = New Size(340, 25)
        txtNik.TabIndex = 4

        lblNama.AutoSize = True
        lblNama.BackColor = Color.Transparent
        lblNama.Location = New Point(16, 126)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(91, 19)
        lblNama.TabIndex = 5
        lblNama.Text = "Nama Pasien"

        txtNama.Location = New Point(16, 148)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(340, 25)
        txtNama.TabIndex = 6

        lblTglLahir.AutoSize = True
        lblTglLahir.BackColor = Color.Transparent
        lblTglLahir.Location = New Point(16, 182)
        lblTglLahir.Name = "lblTglLahir"
        lblTglLahir.Size = New Size(83, 19)
        lblTglLahir.TabIndex = 7
        lblTglLahir.Text = "Tanggal Lahir"

        dtpTglLahir.Format = DateTimePickerFormat.Custom
        dtpTglLahir.CustomFormat = "dd MMMM yyyy"
        dtpTglLahir.Location = New Point(16, 204)
        dtpTglLahir.MaxDate = Date.Today
        dtpTglLahir.Name = "dtpTglLahir"
        dtpTglLahir.Size = New Size(340, 25)
        dtpTglLahir.TabIndex = 8

        grpJenisKelamin.BackColor = Color.Transparent
        grpJenisKelamin.Controls.Add(rdoPerempuan)
        grpJenisKelamin.Controls.Add(rdoLaki)
        grpJenisKelamin.Location = New Point(16, 238)
        grpJenisKelamin.Name = "grpJenisKelamin"
        grpJenisKelamin.Size = New Size(340, 54)
        grpJenisKelamin.TabIndex = 9
        grpJenisKelamin.TabStop = False
        grpJenisKelamin.Text = "Jenis Kelamin"

        rdoLaki.AutoSize = True
        rdoLaki.Location = New Point(14, 22)
        rdoLaki.Name = "rdoLaki"
        rdoLaki.Size = New Size(79, 23)
        rdoLaki.TabIndex = 0
        rdoLaki.TabStop = True
        rdoLaki.Text = "Laki-laki"
        rdoLaki.UseVisualStyleBackColor = False

        rdoPerempuan.AutoSize = True
        rdoPerempuan.Location = New Point(140, 22)
        rdoPerempuan.Name = "rdoPerempuan"
        rdoPerempuan.Size = New Size(95, 23)
        rdoPerempuan.TabIndex = 1
        rdoPerempuan.TabStop = True
        rdoPerempuan.Text = "Perempuan"
        rdoPerempuan.UseVisualStyleBackColor = False

        lblAlamat.AutoSize = True
        lblAlamat.BackColor = Color.Transparent
        lblAlamat.Location = New Point(16, 300)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(49, 19)
        lblAlamat.TabIndex = 10
        lblAlamat.Text = "Alamat"

        txtAlamat.Location = New Point(16, 322)
        txtAlamat.Multiline = True
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(340, 52)
        txtAlamat.TabIndex = 11

        lblNoHp.AutoSize = True
        lblNoHp.BackColor = Color.Transparent
        lblNoHp.Location = New Point(16, 382)
        lblNoHp.Name = "lblNoHp"
        lblNoHp.Size = New Size(49, 19)
        lblNoHp.TabIndex = 12
        lblNoHp.Text = "No. HP"

        txtNoHp.Location = New Point(16, 404)
        txtNoHp.Name = "txtNoHp"
        txtNoHp.Size = New Size(340, 25)
        txtNoHp.TabIndex = 13

        tlpTombol.BackColor = Color.Transparent
        tlpTombol.ColumnCount = 2
        tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTombol.Controls.Add(btnSimpan, 0, 0)
        tlpTombol.Controls.Add(btnBersihkan, 0, 1)
        tlpTombol.Controls.Add(btnHapus, 1, 1)
        tlpTombol.Location = New Point(16, 444)
        tlpTombol.Margin = New Padding(0)
        tlpTombol.Name = "tlpTombol"
        tlpTombol.RowCount = 2
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpTombol.SetColumnSpan(btnSimpan, 2)
        tlpTombol.Size = New Size(340, 80)
        tlpTombol.TabIndex = 14

        btnSimpan.Dock = DockStyle.Fill
        btnSimpan.Margin = New Padding(0, 0, 0, 8)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.TabIndex = 0
        btnSimpan.Text = "Tambah Pasien"

        btnBersihkan.Dock = DockStyle.Fill
        btnBersihkan.Margin = New Padding(0, 0, 4, 0)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.TabIndex = 1
        btnBersihkan.Text = "Batal"

        btnHapus.Dock = DockStyle.Fill
        btnHapus.Enabled = False
        btnHapus.Margin = New Padding(4, 0, 0, 0)
        btnHapus.Name = "btnHapus"
        btnHapus.TabIndex = 2
        btnHapus.Text = "Hapus"

        errPasien.ContainerControl = Me

        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1160, 640)
        Controls.Add(tlpMain)
        MinimumSize = New Size(980, 600)
        Name = "FrmPasien"
        Text = "Medika — Data Pasien"

        CType(dgvPasien, ComponentModel.ISupportInitialize).EndInit()
        CType(errPasien, ComponentModel.ISupportInitialize).EndInit()
        grpJenisKelamin.ResumeLayout(False)
        grpJenisKelamin.PerformLayout()
        tlpTombol.ResumeLayout(False)
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        pnlRingkasanPasien.ResumeLayout(False)
        pnlRingkasanPasien.PerformLayout()
        tlpKanan.ResumeLayout(False)
        pnlGridPasien.ResumeLayout(False)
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
    Friend WithEvents lblFilterJk As Label
    Friend WithEvents cmbFilterJk As ComboBox
    Friend WithEvents pnlGridPasien As RoundedPanel
    Friend WithEvents dgvPasien As DataGridView
    Friend WithEvents colIdPasien As DataGridViewTextBoxColumn
    Friend WithEvents colNoRm As DataGridViewTextBoxColumn
    Friend WithEvents colNik As DataGridViewTextBoxColumn
    Friend WithEvents colNamaPasien As DataGridViewTextBoxColumn
    Friend WithEvents colTglLahir As DataGridViewTextBoxColumn
    Friend WithEvents colJenisKelamin As DataGridViewTextBoxColumn
    Friend WithEvents colAlamat As DataGridViewTextBoxColumn
    Friend WithEvents colNoHp As DataGridViewTextBoxColumn
    Friend WithEvents tlpKanan As TableLayoutPanel
    Friend WithEvents pnlRingkasanPasien As RoundedPanel
    Friend WithEvents lblRingkasanJudul As Label
    Friend WithEvents lblRingkasanNama As Label
    Friend WithEvents lblRingkasanInfo As Label
    Friend WithEvents lblRingkasanKunjungan As Label
    Friend WithEvents lblRingkasanDiagnosa As Label
    Friend WithEvents btnLihatRiwayat As Guna2Button
    Friend WithEvents pnlEditor As RoundedPanel
    Friend WithEvents lblNoRm As Label
    Friend WithEvents txtNoRm As TextBox
    Friend WithEvents btnGenerateRm As Guna2Button
    Friend WithEvents lblNik As Label
    Friend WithEvents txtNik As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblTglLahir As Label
    Friend WithEvents dtpTglLahir As DateTimePicker
    Friend WithEvents grpJenisKelamin As GroupBox
    Friend WithEvents rdoLaki As RadioButton
    Friend WithEvents rdoPerempuan As RadioButton
    Friend WithEvents lblAlamat As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents lblNoHp As Label
    Friend WithEvents txtNoHp As TextBox
    Friend WithEvents tlpTombol As TableLayoutPanel
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents errPasien As ErrorProvider
End Class
End Namespace
