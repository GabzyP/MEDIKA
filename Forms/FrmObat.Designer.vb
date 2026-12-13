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
        tlpEditor = New TableLayoutPanel()
        lblJudulEditor = New Label()
        tlpFoto = New TableLayoutPanel()
        picFotoObat = New PictureBox()
        tlpFotoActions = New TableLayoutPanel()
        lblFotoObat = New Label()
        btnPilihFoto = New Guna2Button()
        btnHapusFoto = New Guna2Button()
        lblKodeObat = New Label()
        txtKodeObat = New TextBox()
        lblNamaObat = New Label()
        txtNamaObat = New TextBox()
        lblSatuan = New Label()
        cmbSatuan = New ComboBox()
        tlpStok = New TableLayoutPanel()
        lblStok = New Label()
        txtStok = New TextBox()
        lblStokMin = New Label()
        txtStokMin = New TextBox()
        lblHarga = New Label()
        txtHarga = New TextBox()
        lblKedaluwarsa = New Label()
        dtpKedaluwarsa = New DateTimePicker()
        tlpTombol = New TableLayoutPanel()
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
        tlpEditor.SuspendLayout()
        tlpFoto.SuspendLayout()
        tlpFotoActions.SuspendLayout()
        tlpStok.SuspendLayout()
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
        tlpEditor.Controls.Add(lblKodeObat, 0, 2)
        tlpEditor.Controls.Add(txtKodeObat, 0, 3)
        tlpEditor.Controls.Add(lblNamaObat, 0, 4)
        tlpEditor.Controls.Add(txtNamaObat, 0, 5)
        tlpEditor.Controls.Add(lblSatuan, 0, 6)
        tlpEditor.Controls.Add(cmbSatuan, 0, 7)
        tlpEditor.Controls.Add(tlpStok, 0, 8)
        tlpEditor.Controls.Add(lblHarga, 0, 9)
        tlpEditor.Controls.Add(txtHarga, 0, 10)
        tlpEditor.Controls.Add(lblKedaluwarsa, 0, 11)
        tlpEditor.Controls.Add(dtpKedaluwarsa, 0, 12)
        tlpEditor.Controls.Add(tlpTombol, 0, 13)
        tlpEditor.Controls.Add(btnObatMasuk, 0, 14)
        tlpEditor.Dock = DockStyle.Top
        tlpEditor.Margin = New Padding(0)
        tlpEditor.Name = "tlpEditor"
        tlpEditor.RowCount = 15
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
        lblJudulEditor.Text = "Detail Obat"

        ' tlpFoto
        tlpFoto.AutoSize = True
        tlpFoto.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFoto.BackColor = Color.Transparent
        tlpFoto.ColumnCount = 2
        tlpFoto.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFoto.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFoto.Controls.Add(picFotoObat, 0, 0)
        tlpFoto.Controls.Add(tlpFotoActions, 1, 0)
        tlpFoto.Dock = DockStyle.Top
        tlpFoto.Margin = New Padding(0, 0, 0, 14)
        tlpFoto.Name = "tlpFoto"
        tlpFoto.RowCount = 1
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFoto.TabIndex = 1

        picFotoObat.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        picFotoObat.BorderStyle = BorderStyle.FixedSingle
        picFotoObat.Margin = New Padding(0, 2, 12, 0)
        picFotoObat.Name = "picFotoObat"
        picFotoObat.Size = New Size(86, 86)
        picFotoObat.SizeMode = PictureBoxSizeMode.Zoom
        picFotoObat.TabIndex = 0
        picFotoObat.TabStop = False

        ' tlpFotoActions
        tlpFotoActions.AutoSize = True
        tlpFotoActions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFotoActions.BackColor = Color.Transparent
        tlpFotoActions.ColumnCount = 1
        tlpFotoActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFotoActions.Controls.Add(lblFotoObat, 0, 0)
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

        lblFotoObat.AutoSize = True
        lblFotoObat.BackColor = Color.Transparent
        lblFotoObat.Margin = New Padding(0, 0, 0, 6)
        lblFotoObat.Name = "lblFotoObat"
        lblFotoObat.TabIndex = 0
        lblFotoObat.Text = "Foto Obat"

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

        lblKodeObat.AutoSize = True
        lblKodeObat.BackColor = Color.Transparent
        lblKodeObat.Margin = New Padding(0, 0, 0, 5)
        lblKodeObat.Name = "lblKodeObat"
        lblKodeObat.TabIndex = 2
        lblKodeObat.Text = "Kode Obat"

        txtKodeObat.Dock = DockStyle.Top
        txtKodeObat.Margin = New Padding(0, 0, 0, 12)
        txtKodeObat.Name = "txtKodeObat"
        txtKodeObat.PlaceholderText = "OBT-001"
        txtKodeObat.TabIndex = 3

        lblNamaObat.AutoSize = True
        lblNamaObat.BackColor = Color.Transparent
        lblNamaObat.Margin = New Padding(0, 0, 0, 5)
        lblNamaObat.Name = "lblNamaObat"
        lblNamaObat.TabIndex = 4
        lblNamaObat.Text = "Nama Obat"

        txtNamaObat.Dock = DockStyle.Top
        txtNamaObat.Margin = New Padding(0, 0, 0, 12)
        txtNamaObat.Name = "txtNamaObat"
        txtNamaObat.TabIndex = 5

        lblSatuan.AutoSize = True
        lblSatuan.BackColor = Color.Transparent
        lblSatuan.Margin = New Padding(0, 0, 0, 5)
        lblSatuan.Name = "lblSatuan"
        lblSatuan.TabIndex = 6
        lblSatuan.Text = "Satuan"

        cmbSatuan.Dock = DockStyle.Top
        cmbSatuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSatuan.Items.AddRange(New Object() {"Tablet", "Kapsul", "Sirup", "Botol", "Sachet", "Pcs"})
        cmbSatuan.Margin = New Padding(0, 0, 0, 12)
        cmbSatuan.Name = "cmbSatuan"
        cmbSatuan.TabIndex = 7

        ' tlpStok
        tlpStok.AutoSize = True
        tlpStok.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpStok.BackColor = Color.Transparent
        tlpStok.ColumnCount = 2
        tlpStok.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpStok.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpStok.Controls.Add(lblStok, 0, 0)
        tlpStok.Controls.Add(lblStokMin, 1, 0)
        tlpStok.Controls.Add(txtStok, 0, 1)
        tlpStok.Controls.Add(txtStokMin, 1, 1)
        tlpStok.Dock = DockStyle.Top
        tlpStok.Margin = New Padding(0, 0, 0, 12)
        tlpStok.Name = "tlpStok"
        tlpStok.RowCount = 2
        tlpStok.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpStok.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpStok.TabIndex = 8

        lblStok.AutoSize = True
        lblStok.BackColor = Color.Transparent
        lblStok.Margin = New Padding(0, 0, 6, 5)
        lblStok.Name = "lblStok"
        lblStok.TabIndex = 0
        lblStok.Text = "Stok"

        lblStokMin.AutoSize = True
        lblStokMin.BackColor = Color.Transparent
        lblStokMin.Margin = New Padding(6, 0, 0, 5)
        lblStokMin.Name = "lblStokMin"
        lblStokMin.TabIndex = 1
        lblStokMin.Text = "Stok Minimum"

        txtStok.Dock = DockStyle.Top
        txtStok.Margin = New Padding(0, 0, 6, 0)
        txtStok.Name = "txtStok"
        txtStok.ReadOnly = True
        txtStok.TabIndex = 2
        txtStok.TabStop = False
        txtStok.Text = "0"

        txtStokMin.Dock = DockStyle.Top
        txtStokMin.Margin = New Padding(6, 0, 0, 0)
        txtStokMin.Name = "txtStokMin"
        txtStokMin.TabIndex = 3
        txtStokMin.Text = "10"

        lblHarga.AutoSize = True
        lblHarga.BackColor = Color.Transparent
        lblHarga.Margin = New Padding(0, 0, 0, 5)
        lblHarga.Name = "lblHarga"
        lblHarga.TabIndex = 9
        lblHarga.Text = "Harga Satuan"

        txtHarga.Dock = DockStyle.Top
        txtHarga.Margin = New Padding(0, 0, 0, 12)
        txtHarga.Name = "txtHarga"
        txtHarga.TabIndex = 10
        txtHarga.Text = "0"

        lblKedaluwarsa.AutoSize = True
        lblKedaluwarsa.BackColor = Color.Transparent
        lblKedaluwarsa.Margin = New Padding(0, 0, 0, 5)
        lblKedaluwarsa.Name = "lblKedaluwarsa"
        lblKedaluwarsa.TabIndex = 11
        lblKedaluwarsa.Text = "Tanggal Kedaluwarsa"

        dtpKedaluwarsa.Dock = DockStyle.Top
        dtpKedaluwarsa.Format = DateTimePickerFormat.Short
        dtpKedaluwarsa.Margin = New Padding(0, 0, 0, 14)
        dtpKedaluwarsa.Name = "dtpKedaluwarsa"
        dtpKedaluwarsa.TabIndex = 12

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
        tlpTombol.Margin = New Padding(0, 0, 0, 8)
        tlpTombol.Name = "tlpTombol"
        tlpTombol.RowCount = 2
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTombol.TabIndex = 13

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

        btnObatMasuk.Dock = DockStyle.Top
        btnObatMasuk.Enabled = False
        btnObatMasuk.Margin = New Padding(0, 0, 0, 8)
        btnObatMasuk.Name = "btnObatMasuk"
        btnObatMasuk.Size = New Size(324, 36)
        btnObatMasuk.TabIndex = 14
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
        tlpTombol.ResumeLayout(False)
        tlpStok.ResumeLayout(False)
        tlpStok.PerformLayout()
        tlpFotoActions.ResumeLayout(False)
        tlpFotoActions.PerformLayout()
        tlpFoto.ResumeLayout(False)
        tlpFoto.PerformLayout()
        tlpEditor.ResumeLayout(False)
        tlpEditor.PerformLayout()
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
    Friend WithEvents tlpEditor As TableLayoutPanel
    Friend WithEvents lblJudulEditor As Label
    Friend WithEvents tlpFoto As TableLayoutPanel
    Friend WithEvents picFotoObat As PictureBox
    Friend WithEvents tlpFotoActions As TableLayoutPanel
    Friend WithEvents lblFotoObat As Label
    Friend WithEvents btnPilihFoto As Guna2Button
    Friend WithEvents btnHapusFoto As Guna2Button
    Friend WithEvents lblKodeObat As Label
    Friend WithEvents txtKodeObat As TextBox
    Friend WithEvents lblNamaObat As Label
    Friend WithEvents txtNamaObat As TextBox
    Friend WithEvents lblSatuan As Label
    Friend WithEvents cmbSatuan As ComboBox
    Friend WithEvents tlpStok As TableLayoutPanel
    Friend WithEvents lblStok As Label
    Friend WithEvents txtStok As TextBox
    Friend WithEvents lblStokMin As Label
    Friend WithEvents txtStokMin As TextBox
    Friend WithEvents lblHarga As Label
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents lblKedaluwarsa As Label
    Friend WithEvents dtpKedaluwarsa As DateTimePicker
    Friend WithEvents tlpTombol As TableLayoutPanel
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnUbah As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents btnObatMasuk As Guna2Button
    Friend WithEvents errObat As ErrorProvider
    Friend WithEvents dlgPilihFoto As OpenFileDialog
End Class
End Namespace
