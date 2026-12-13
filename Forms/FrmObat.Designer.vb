Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmObat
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
        tlpRingkasan = New TableLayoutPanel()
        pnlRingkasanSku = New RoundedPanel()
        lblJudulSku = New Label()
        lblTotalSku = New Label()
        pnlRingkasanMenipis = New RoundedPanel()
        lblJudulMenipis = New Label()
        lblTotalMenipis = New Label()
        pnlRingkasanExp = New RoundedPanel()
        lblJudulExp = New Label()
        lblTotalKedaluwarsa = New Label()
        pnlGridAtas = New RoundedPanel()
        tlpFilter = New TableLayoutPanel()
        lblCari = New Label()
        txtCari = New TextBox()
        lblFilterStatus = New Label()
        cmbFilterStatus = New ComboBox()
        btnRiwayatStok = New Guna2Button()
        pnlDaftarObat = New RoundedPanel()
        lblKosong = New Label()
        flpObat = New FlowLayoutPanel()
        pnlEditor = New RoundedPanel()
        lblJudulEditor = New Label()
        picFotoObat = New PictureBox()
        lblFotoObat = New Label()
        btnPilihFoto = New Guna2Button()
        btnHapusFoto = New Guna2Button()
        lblKodeObat = New Label()
        txtKodeObat = New TextBox()
        lblNamaObat = New Label()
        txtNamaObat = New TextBox()
        lblSatuan = New Label()
        cmbSatuan = New ComboBox()
        lblStok = New Label()
        txtStok = New TextBox()
        lblStokMin = New Label()
        txtStokMin = New TextBox()
        lblHarga = New Label()
        txtHarga = New TextBox()
        lblKedaluwarsa = New Label()
        dtpKedaluwarsa = New DateTimePicker()
        btnSimpan = New Guna2Button()
        btnUbah = New Guna2Button()
        btnHapus = New Guna2Button()
        btnBersihkan = New Guna2Button()
        btnObatMasuk = New Guna2Button()
        errObat = New ErrorProvider(components)
        dlgPilihFoto = New OpenFileDialog()
        CType(errObat, ComponentModel.ISupportInitialize).BeginInit()
        CType(picFotoObat, ComponentModel.ISupportInitialize).BeginInit()
        tlpMain.SuspendLayout()
        tlpKiri.SuspendLayout()
        tlpRingkasan.SuspendLayout()
        pnlRingkasanSku.SuspendLayout()
        pnlRingkasanMenipis.SuspendLayout()
        pnlRingkasanExp.SuspendLayout()
        pnlGridAtas.SuspendLayout()
        tlpFilter.SuspendLayout()
        pnlDaftarObat.SuspendLayout()
        pnlEditor.SuspendLayout()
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
        tlpKiri.Controls.Add(tlpRingkasan, 0, 0)
        tlpKiri.Controls.Add(pnlGridAtas, 0, 1)
        tlpKiri.Controls.Add(pnlDaftarObat, 0, 2)
        tlpKiri.Dock = DockStyle.Fill
        tlpKiri.Margin = New Padding(0, 0, 16, 0)
        tlpKiri.Name = "tlpKiri"
        tlpKiri.RowCount = 3
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 92.0F))
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 68.0F))
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKiri.Size = New Size(784, 640)
        tlpKiri.TabIndex = 0

        ' tlpRingkasan
        tlpRingkasan.ColumnCount = 3
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tlpRingkasan.Controls.Add(pnlRingkasanSku, 0, 0)
        tlpRingkasan.Controls.Add(pnlRingkasanMenipis, 1, 0)
        tlpRingkasan.Controls.Add(pnlRingkasanExp, 2, 0)
        tlpRingkasan.Dock = DockStyle.Fill
        tlpRingkasan.Margin = New Padding(0, 0, 0, 12)
        tlpRingkasan.Name = "tlpRingkasan"
        tlpRingkasan.RowCount = 1
        tlpRingkasan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpRingkasan.Size = New Size(784, 80)
        tlpRingkasan.TabIndex = 0

        ' pnlRingkasanSku
        pnlRingkasanSku.AccentWidth = 4
        pnlRingkasanSku.Controls.Add(lblTotalSku)
        pnlRingkasanSku.Controls.Add(lblJudulSku)
        pnlRingkasanSku.Dock = DockStyle.Fill
        pnlRingkasanSku.Margin = New Padding(0, 0, 8, 0)
        pnlRingkasanSku.Name = "pnlRingkasanSku"
        pnlRingkasanSku.Size = New Size(253, 80)
        pnlRingkasanSku.TabIndex = 0

        lblJudulSku.AutoSize = True
        lblJudulSku.BackColor = Color.Transparent
        lblJudulSku.Location = New Point(16, 10)
        lblJudulSku.Name = "lblJudulSku"
        lblJudulSku.Size = New Size(68, 17)
        lblJudulSku.TabIndex = 0
        lblJudulSku.Text = "Total SKU"

        lblTotalSku.AutoSize = True
        lblTotalSku.BackColor = Color.Transparent
        lblTotalSku.Location = New Point(14, 30)
        lblTotalSku.Name = "lblTotalSku"
        lblTotalSku.Size = New Size(32, 42)
        lblTotalSku.TabIndex = 1
        lblTotalSku.Text = "0"

        ' pnlRingkasanMenipis
        pnlRingkasanMenipis.AccentWidth = 4
        pnlRingkasanMenipis.Controls.Add(lblTotalMenipis)
        pnlRingkasanMenipis.Controls.Add(lblJudulMenipis)
        pnlRingkasanMenipis.Dock = DockStyle.Fill
        pnlRingkasanMenipis.Margin = New Padding(4, 0, 4, 0)
        pnlRingkasanMenipis.Name = "pnlRingkasanMenipis"
        pnlRingkasanMenipis.Size = New Size(253, 80)
        pnlRingkasanMenipis.TabIndex = 1

        lblJudulMenipis.AutoSize = True
        lblJudulMenipis.BackColor = Color.Transparent
        lblJudulMenipis.Location = New Point(16, 10)
        lblJudulMenipis.Name = "lblJudulMenipis"
        lblJudulMenipis.Size = New Size(86, 17)
        lblJudulMenipis.TabIndex = 0
        lblJudulMenipis.Text = "Stok Menipis"

        lblTotalMenipis.AutoSize = True
        lblTotalMenipis.BackColor = Color.Transparent
        lblTotalMenipis.Location = New Point(14, 30)
        lblTotalMenipis.Name = "lblTotalMenipis"
        lblTotalMenipis.Size = New Size(32, 42)
        lblTotalMenipis.TabIndex = 1
        lblTotalMenipis.Text = "0"

        ' pnlRingkasanExp
        pnlRingkasanExp.AccentWidth = 4
        pnlRingkasanExp.Controls.Add(lblTotalKedaluwarsa)
        pnlRingkasanExp.Controls.Add(lblJudulExp)
        pnlRingkasanExp.Dock = DockStyle.Fill
        pnlRingkasanExp.Margin = New Padding(8, 0, 0, 0)
        pnlRingkasanExp.Name = "pnlRingkasanExp"
        pnlRingkasanExp.Size = New Size(254, 80)
        pnlRingkasanExp.TabIndex = 2

        lblJudulExp.AutoSize = True
        lblJudulExp.BackColor = Color.Transparent
        lblJudulExp.Location = New Point(16, 10)
        lblJudulExp.Name = "lblJudulExp"
        lblJudulExp.Size = New Size(84, 17)
        lblJudulExp.TabIndex = 0
        lblJudulExp.Text = "Kedaluwarsa"

        lblTotalKedaluwarsa.AutoSize = True
        lblTotalKedaluwarsa.BackColor = Color.Transparent
        lblTotalKedaluwarsa.Location = New Point(14, 30)
        lblTotalKedaluwarsa.Name = "lblTotalKedaluwarsa"
        lblTotalKedaluwarsa.Size = New Size(32, 42)
        lblTotalKedaluwarsa.TabIndex = 1
        lblTotalKedaluwarsa.Text = "0"

        ' pnlGridAtas
        pnlGridAtas.Controls.Add(tlpFilter)
        pnlGridAtas.Dock = DockStyle.Fill
        pnlGridAtas.Margin = New Padding(0, 0, 0, 12)
        pnlGridAtas.Name = "pnlGridAtas"
        pnlGridAtas.Padding = New Padding(12, 8, 12, 8)
        pnlGridAtas.Size = New Size(784, 52)
        pnlGridAtas.TabIndex = 1

        ' tlpFilter
        tlpFilter.ColumnCount = 5
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 152.0F))
        tlpFilter.Controls.Add(lblCari, 0, 0)
        tlpFilter.Controls.Add(txtCari, 1, 0)
        tlpFilter.Controls.Add(lblFilterStatus, 2, 0)
        tlpFilter.Controls.Add(cmbFilterStatus, 3, 0)
        tlpFilter.Controls.Add(btnRiwayatStok, 4, 0)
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
        txtCari.PlaceholderText = "Nama atau kode obat..."
        txtCari.Size = New Size(430, 25)
        txtCari.TabIndex = 1

        lblFilterStatus.Anchor = AnchorStyles.Left
        lblFilterStatus.AutoSize = True
        lblFilterStatus.BackColor = Color.Transparent
        lblFilterStatus.Margin = New Padding(0, 0, 8, 0)
        lblFilterStatus.Name = "lblFilterStatus"
        lblFilterStatus.Size = New Size(45, 19)
        lblFilterStatus.TabIndex = 2
        lblFilterStatus.Text = "Status"

        cmbFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Stok Menipis", "Habis", "Mendekati Kedaluwarsa", "Kedaluwarsa"})
        cmbFilterStatus.Margin = New Padding(0, 4, 10, 4)
        cmbFilterStatus.Name = "cmbFilterStatus"
        cmbFilterStatus.Size = New Size(180, 25)
        cmbFilterStatus.TabIndex = 3

        btnRiwayatStok.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnRiwayatStok.Margin = New Padding(0, 1, 0, 1)
        btnRiwayatStok.Name = "btnRiwayatStok"
        btnRiwayatStok.Size = New Size(146, 32)
        btnRiwayatStok.TabIndex = 4
        btnRiwayatStok.Text = "Riwayat Stok"

        ' pnlDaftarObat
        pnlDaftarObat.Controls.Add(lblKosong)
        pnlDaftarObat.Controls.Add(flpObat)
        pnlDaftarObat.Dock = DockStyle.Fill
        pnlDaftarObat.Margin = New Padding(0)
        pnlDaftarObat.Name = "pnlDaftarObat"
        pnlDaftarObat.Padding = New Padding(12)
        pnlDaftarObat.Size = New Size(784, 484)
        pnlDaftarObat.TabIndex = 2

        ' flpObat
        flpObat.AutoScroll = True
        flpObat.Dock = DockStyle.Fill
        flpObat.FlowDirection = FlowDirection.LeftToRight
        flpObat.Name = "flpObat"
        flpObat.Padding = New Padding(4)
        flpObat.Size = New Size(760, 460)
        flpObat.TabIndex = 0
        flpObat.WrapContents = True

        ' lblKosong
        lblKosong.BackColor = Color.Transparent
        lblKosong.Dock = DockStyle.Fill
        lblKosong.Name = "lblKosong"
        lblKosong.Size = New Size(760, 460)
        lblKosong.TabIndex = 1
        lblKosong.Text = "Tidak ada obat yang sesuai filter."
        lblKosong.TextAlign = ContentAlignment.MiddleCenter
        lblKosong.Visible = False

        ' pnlEditor
        pnlEditor.AutoScroll = True
        pnlEditor.AutoScrollMargin = New Size(0, 16)
        pnlEditor.Controls.Add(btnObatMasuk)
        pnlEditor.Controls.Add(btnBersihkan)
        pnlEditor.Controls.Add(btnHapus)
        pnlEditor.Controls.Add(btnUbah)
        pnlEditor.Controls.Add(btnSimpan)
        pnlEditor.Controls.Add(dtpKedaluwarsa)
        pnlEditor.Controls.Add(lblKedaluwarsa)
        pnlEditor.Controls.Add(txtHarga)
        pnlEditor.Controls.Add(lblHarga)
        pnlEditor.Controls.Add(txtStokMin)
        pnlEditor.Controls.Add(lblStokMin)
        pnlEditor.Controls.Add(txtStok)
        pnlEditor.Controls.Add(lblStok)
        pnlEditor.Controls.Add(cmbSatuan)
        pnlEditor.Controls.Add(lblSatuan)
        pnlEditor.Controls.Add(txtNamaObat)
        pnlEditor.Controls.Add(lblNamaObat)
        pnlEditor.Controls.Add(txtKodeObat)
        pnlEditor.Controls.Add(lblKodeObat)
        pnlEditor.Controls.Add(btnHapusFoto)
        pnlEditor.Controls.Add(btnPilihFoto)
        pnlEditor.Controls.Add(lblFotoObat)
        pnlEditor.Controls.Add(picFotoObat)
        pnlEditor.Controls.Add(lblJudulEditor)
        pnlEditor.Dock = DockStyle.Fill
        pnlEditor.Margin = New Padding(0)
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(360, 640)
        pnlEditor.TabIndex = 1

        lblJudulEditor.AutoSize = True
        lblJudulEditor.BackColor = Color.Transparent
        lblJudulEditor.Location = New Point(16, 16)
        lblJudulEditor.Name = "lblJudulEditor"
        lblJudulEditor.Size = New Size(96, 21)
        lblJudulEditor.TabIndex = 0
        lblJudulEditor.Text = "Detail Obat"

        picFotoObat.BorderStyle = BorderStyle.FixedSingle
        picFotoObat.Location = New Point(16, 48)
        picFotoObat.Name = "picFotoObat"
        picFotoObat.Size = New Size(76, 76)
        picFotoObat.SizeMode = PictureBoxSizeMode.Zoom
        picFotoObat.TabIndex = 1
        picFotoObat.TabStop = False

        lblFotoObat.AutoSize = True
        lblFotoObat.BackColor = Color.Transparent
        lblFotoObat.Location = New Point(104, 48)
        lblFotoObat.Name = "lblFotoObat"
        lblFotoObat.Size = New Size(72, 19)
        lblFotoObat.TabIndex = 2
        lblFotoObat.Text = "Foto Obat"

        btnPilihFoto.Location = New Point(104, 72)
        btnPilihFoto.Name = "btnPilihFoto"
        btnPilihFoto.Size = New Size(112, 34)
        btnPilihFoto.TabIndex = 3
        btnPilihFoto.Text = "Pilih Foto"

        btnHapusFoto.Location = New Point(224, 72)
        btnHapusFoto.Name = "btnHapusFoto"
        btnHapusFoto.Size = New Size(116, 34)
        btnHapusFoto.TabIndex = 4
        btnHapusFoto.Text = "Hapus Foto"

        lblKodeObat.AutoSize = True
        lblKodeObat.BackColor = Color.Transparent
        lblKodeObat.Location = New Point(16, 138)
        lblKodeObat.Name = "lblKodeObat"
        lblKodeObat.Size = New Size(76, 19)
        lblKodeObat.TabIndex = 5
        lblKodeObat.Text = "Kode Obat"

        txtKodeObat.Location = New Point(16, 160)
        txtKodeObat.Name = "txtKodeObat"
        txtKodeObat.PlaceholderText = "OBT-001"
        txtKodeObat.Size = New Size(324, 25)
        txtKodeObat.TabIndex = 6

        lblNamaObat.AutoSize = True
        lblNamaObat.BackColor = Color.Transparent
        lblNamaObat.Location = New Point(16, 196)
        lblNamaObat.Name = "lblNamaObat"
        lblNamaObat.Size = New Size(82, 19)
        lblNamaObat.TabIndex = 7
        lblNamaObat.Text = "Nama Obat"

        txtNamaObat.Location = New Point(16, 218)
        txtNamaObat.Name = "txtNamaObat"
        txtNamaObat.Size = New Size(324, 25)
        txtNamaObat.TabIndex = 8

        lblSatuan.AutoSize = True
        lblSatuan.BackColor = Color.Transparent
        lblSatuan.Location = New Point(16, 254)
        lblSatuan.Name = "lblSatuan"
        lblSatuan.Size = New Size(52, 19)
        lblSatuan.TabIndex = 9
        lblSatuan.Text = "Satuan"

        cmbSatuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSatuan.Items.AddRange(New Object() {"Tablet", "Kapsul", "Sirup", "Botol", "Sachet", "Pcs"})
        cmbSatuan.Location = New Point(16, 276)
        cmbSatuan.Name = "cmbSatuan"
        cmbSatuan.Size = New Size(324, 25)
        cmbSatuan.TabIndex = 10

        lblStok.AutoSize = True
        lblStok.BackColor = Color.Transparent
        lblStok.Location = New Point(16, 312)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(36, 19)
        lblStok.TabIndex = 11
        lblStok.Text = "Stok"

        txtStok.Location = New Point(16, 334)
        txtStok.Name = "txtStok"
        txtStok.ReadOnly = True
        txtStok.Size = New Size(156, 25)
        txtStok.TabIndex = 12
        txtStok.TabStop = False
        txtStok.Text = "0"

        lblStokMin.AutoSize = True
        lblStokMin.BackColor = Color.Transparent
        lblStokMin.Location = New Point(184, 312)
        lblStokMin.Name = "lblStokMin"
        lblStokMin.Size = New Size(96, 19)
        lblStokMin.TabIndex = 13
        lblStokMin.Text = "Stok Minimum"

        txtStokMin.Location = New Point(184, 334)
        txtStokMin.Name = "txtStokMin"
        txtStokMin.Size = New Size(156, 25)
        txtStokMin.TabIndex = 14
        txtStokMin.Text = "10"

        lblHarga.AutoSize = True
        lblHarga.BackColor = Color.Transparent
        lblHarga.Location = New Point(16, 370)
        lblHarga.Name = "lblHarga"
        lblHarga.Size = New Size(86, 19)
        lblHarga.TabIndex = 15
        lblHarga.Text = "Harga Satuan"

        txtHarga.Location = New Point(16, 392)
        txtHarga.Name = "txtHarga"
        txtHarga.Size = New Size(324, 25)
        txtHarga.TabIndex = 16
        txtHarga.Text = "0"

        lblKedaluwarsa.AutoSize = True
        lblKedaluwarsa.BackColor = Color.Transparent
        lblKedaluwarsa.Location = New Point(16, 428)
        lblKedaluwarsa.Name = "lblKedaluwarsa"
        lblKedaluwarsa.Size = New Size(128, 19)
        lblKedaluwarsa.TabIndex = 17
        lblKedaluwarsa.Text = "Tanggal Kedaluwarsa"

        dtpKedaluwarsa.Format = DateTimePickerFormat.Short
        dtpKedaluwarsa.Location = New Point(16, 450)
        dtpKedaluwarsa.Name = "dtpKedaluwarsa"
        dtpKedaluwarsa.Size = New Size(324, 25)
        dtpKedaluwarsa.TabIndex = 18

        btnSimpan.Location = New Point(16, 492)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(156, 36)
        btnSimpan.TabIndex = 19
        btnSimpan.Text = "Simpan"

        btnUbah.Enabled = False
        btnUbah.Location = New Point(184, 492)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(156, 36)
        btnUbah.TabIndex = 20
        btnUbah.Text = "Ubah"

        btnHapus.Enabled = False
        btnHapus.Location = New Point(16, 538)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(156, 36)
        btnHapus.TabIndex = 21
        btnHapus.Text = "Hapus"

        btnBersihkan.Location = New Point(184, 538)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(156, 36)
        btnBersihkan.TabIndex = 22
        btnBersihkan.Text = "Bersihkan"

        btnObatMasuk.Enabled = False
        btnObatMasuk.Location = New Point(16, 584)
        btnObatMasuk.Name = "btnObatMasuk"
        btnObatMasuk.Size = New Size(324, 36)
        btnObatMasuk.TabIndex = 23
        btnObatMasuk.Text = "Obat Masuk"

        errObat.ContainerControl = Me

        dlgPilihFoto.Filter = "File Gambar (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
        dlgPilihFoto.Title = "Pilih Foto Obat"

        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 640)
        Controls.Add(tlpMain)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmObat"
        Text = "Medika — Data Obat"

        CType(picFotoObat, ComponentModel.ISupportInitialize).EndInit()
        CType(errObat, ComponentModel.ISupportInitialize).EndInit()
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        pnlDaftarObat.ResumeLayout(False)
        tlpFilter.ResumeLayout(False)
        tlpFilter.PerformLayout()
        pnlGridAtas.ResumeLayout(False)
        pnlRingkasanExp.ResumeLayout(False)
        pnlRingkasanExp.PerformLayout()
        pnlRingkasanMenipis.ResumeLayout(False)
        pnlRingkasanMenipis.PerformLayout()
        pnlRingkasanSku.ResumeLayout(False)
        pnlRingkasanSku.PerformLayout()
        tlpRingkasan.ResumeLayout(False)
        tlpKiri.ResumeLayout(False)
        tlpMain.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents tlpKiri As TableLayoutPanel
    Friend WithEvents tlpRingkasan As TableLayoutPanel
    Friend WithEvents pnlRingkasanSku As RoundedPanel
    Friend WithEvents lblJudulSku As Label
    Friend WithEvents lblTotalSku As Label
    Friend WithEvents pnlRingkasanMenipis As RoundedPanel
    Friend WithEvents lblJudulMenipis As Label
    Friend WithEvents lblTotalMenipis As Label
    Friend WithEvents pnlRingkasanExp As RoundedPanel
    Friend WithEvents lblJudulExp As Label
    Friend WithEvents lblTotalKedaluwarsa As Label
    Friend WithEvents pnlGridAtas As RoundedPanel
    Friend WithEvents tlpFilter As TableLayoutPanel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterStatus As Label
    Friend WithEvents cmbFilterStatus As ComboBox
    Friend WithEvents btnRiwayatStok As Guna2Button
    Friend WithEvents pnlDaftarObat As RoundedPanel
    Friend WithEvents flpObat As FlowLayoutPanel
    Friend WithEvents lblKosong As Label
    Friend WithEvents pnlEditor As RoundedPanel
    Friend WithEvents lblJudulEditor As Label
    Friend WithEvents picFotoObat As PictureBox
    Friend WithEvents lblFotoObat As Label
    Friend WithEvents btnPilihFoto As Guna2Button
    Friend WithEvents btnHapusFoto As Guna2Button
    Friend WithEvents lblKodeObat As Label
    Friend WithEvents txtKodeObat As TextBox
    Friend WithEvents lblNamaObat As Label
    Friend WithEvents txtNamaObat As TextBox
    Friend WithEvents lblSatuan As Label
    Friend WithEvents cmbSatuan As ComboBox
    Friend WithEvents lblStok As Label
    Friend WithEvents txtStok As TextBox
    Friend WithEvents lblStokMin As Label
    Friend WithEvents txtStokMin As TextBox
    Friend WithEvents lblHarga As Label
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents lblKedaluwarsa As Label
    Friend WithEvents dtpKedaluwarsa As DateTimePicker
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnUbah As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents btnObatMasuk As Guna2Button
    Friend WithEvents errObat As ErrorProvider
    Friend WithEvents dlgPilihFoto As OpenFileDialog
End Class
End Namespace
