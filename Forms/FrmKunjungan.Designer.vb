Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmKunjungan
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
        pnlEditor = New RoundedPanel()
        lblAntrean = New Label()
        cmbAntrean = New ComboBox()
        lblPasienInfo = New Label()
        txtPasienInfo = New TextBox()
        lblPoliInfo = New Label()
        txtPoliInfo = New TextBox()
        lblTglKunjungan = New Label()
        dtpTglKunjungan = New DateTimePicker()
        lblKeluhan = New Label()
        txtKeluhan = New TextBox()
        lblDiagnosa = New Label()
        txtDiagnosa = New TextBox()
        lblTindakan = New Label()
        txtTindakan = New TextBox()
        lblBiaya = New Label()
        txtBiaya = New TextBox()
        tlpTombol = New TableLayoutPanel()
        btnSimpan = New Guna2Button()
        btnHapus = New Guna2Button()
        btnBersihkan = New Guna2Button()
        btnOrderLab = New Guna2Button()
        pnlResep = New RoundedPanel()
        lblJudulResep = New Label()
        lblObat = New Label()
        cmbObat = New ComboBox()
        lblJumlahResep = New Label()
        txtJumlahResep = New TextBox()
        btnTambahResep = New Guna2Button()
        btnHapusBarisResep = New Guna2Button()
        dgvResepDetail = New DataGridView()
        colResepIdObat = New DataGridViewTextBoxColumn()
        colResepNamaObat = New DataGridViewTextBoxColumn()
        colResepJumlah = New DataGridViewTextBoxColumn()
        colResepHarga = New DataGridViewTextBoxColumn()
        colResepSubtotal = New DataGridViewTextBoxColumn()
        lblTotalResep = New Label()
        pnlKanan = New Panel()
        pnlGridKunjungan = New RoundedPanel()
        dgvKunjungan = New DataGridView()
        colIdKunjungan = New DataGridViewTextBoxColumn()
        colTgl = New DataGridViewTextBoxColumn()
        colNoAntrean = New DataGridViewTextBoxColumn()
        colNoRm = New DataGridViewTextBoxColumn()
        colNama = New DataGridViewTextBoxColumn()
        colPoli = New DataGridViewTextBoxColumn()
        colKeluhan = New DataGridViewTextBoxColumn()
        colDiagnosa = New DataGridViewTextBoxColumn()
        colTindakan = New DataGridViewTextBoxColumn()
        colBiaya = New DataGridViewTextBoxColumn()
        pnlSpacerGrid = New Panel()
        pnlFilter = New RoundedPanel()
        lblDari = New Label()
        dtpDari = New DateTimePicker()
        lblSampai = New Label()
        dtpSampai = New DateTimePicker()
        lblFilterPoli = New Label()
        cmbFilterPoli = New ComboBox()
        lblCari = New Label()
        txtCari = New TextBox()
        btnTerapkanFilter = New Guna2Button()
        btnResetFilter = New Guna2Button()
        btnEksporCsv = New Guna2Button()
        btnCetakPdf = New Guna2Button()
        lblTotalData = New Label()
        lblTotalBiaya = New Label()
        dlgSimpanCsv = New SaveFileDialog()
        dlgSimpanPdf = New SaveFileDialog()
        errKunjungan = New ErrorProvider(components)
        CType(dgvKunjungan, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvResepDetail, ComponentModel.ISupportInitialize).BeginInit()
        CType(errKunjungan, ComponentModel.ISupportInitialize).BeginInit()
        pnlEditor.SuspendLayout()
        tlpTombol.SuspendLayout()
        pnlResep.SuspendLayout()
        pnlKanan.SuspendLayout()
        pnlGridKunjungan.SuspendLayout()
        pnlFilter.SuspendLayout()
        SuspendLayout()

        ' pnlEditor
        pnlEditor.AutoScroll = True
        pnlEditor.Controls.Add(pnlResep)
        pnlEditor.Controls.Add(btnOrderLab)
        pnlEditor.Controls.Add(tlpTombol)
        pnlEditor.Controls.Add(txtBiaya)
        pnlEditor.Controls.Add(lblBiaya)
        pnlEditor.Controls.Add(txtTindakan)
        pnlEditor.Controls.Add(lblTindakan)
        pnlEditor.Controls.Add(txtDiagnosa)
        pnlEditor.Controls.Add(lblDiagnosa)
        pnlEditor.Controls.Add(txtKeluhan)
        pnlEditor.Controls.Add(lblKeluhan)
        pnlEditor.Controls.Add(dtpTglKunjungan)
        pnlEditor.Controls.Add(lblTglKunjungan)
        pnlEditor.Controls.Add(txtPoliInfo)
        pnlEditor.Controls.Add(lblPoliInfo)
        pnlEditor.Controls.Add(txtPasienInfo)
        pnlEditor.Controls.Add(lblPasienInfo)
        pnlEditor.Controls.Add(cmbAntrean)
        pnlEditor.Controls.Add(lblAntrean)
        pnlEditor.Dock = DockStyle.Left
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(388, 700)

        lblAntrean.AutoSize = True
        lblAntrean.BackColor = Color.Transparent
        lblAntrean.Location = New Point(16, 14)
        lblAntrean.Name = "lblAntrean"
        lblAntrean.Size = New Size(54, 19)
        lblAntrean.TabIndex = 0
        lblAntrean.Text = "Antrean"

        cmbAntrean.DropDownStyle = ComboBoxStyle.DropDownList
        cmbAntrean.Location = New Point(16, 36)
        cmbAntrean.Name = "cmbAntrean"
        cmbAntrean.Size = New Size(332, 25)
        cmbAntrean.TabIndex = 1

        lblPasienInfo.AutoSize = True
        lblPasienInfo.BackColor = Color.Transparent
        lblPasienInfo.Location = New Point(16, 70)
        lblPasienInfo.Name = "lblPasienInfo"
        lblPasienInfo.Size = New Size(48, 19)
        lblPasienInfo.TabIndex = 2
        lblPasienInfo.Text = "Pasien"

        txtPasienInfo.Location = New Point(16, 92)
        txtPasienInfo.Name = "txtPasienInfo"
        txtPasienInfo.ReadOnly = True
        txtPasienInfo.Size = New Size(332, 25)
        txtPasienInfo.TabIndex = 3

        lblPoliInfo.AutoSize = True
        lblPoliInfo.BackColor = Color.Transparent
        lblPoliInfo.Location = New Point(16, 126)
        lblPoliInfo.Name = "lblPoliInfo"
        lblPoliInfo.Size = New Size(30, 19)
        lblPoliInfo.TabIndex = 4
        lblPoliInfo.Text = "Poli"

        txtPoliInfo.Location = New Point(16, 148)
        txtPoliInfo.Name = "txtPoliInfo"
        txtPoliInfo.ReadOnly = True
        txtPoliInfo.Size = New Size(332, 25)
        txtPoliInfo.TabIndex = 5

        lblTglKunjungan.AutoSize = True
        lblTglKunjungan.BackColor = Color.Transparent
        lblTglKunjungan.Location = New Point(16, 182)
        lblTglKunjungan.Name = "lblTglKunjungan"
        lblTglKunjungan.Size = New Size(119, 19)
        lblTglKunjungan.TabIndex = 6
        lblTglKunjungan.Text = "Tanggal Kunjungan"

        dtpTglKunjungan.Format = DateTimePickerFormat.Short
        dtpTglKunjungan.Location = New Point(16, 204)
        dtpTglKunjungan.Name = "dtpTglKunjungan"
        dtpTglKunjungan.Size = New Size(332, 25)
        dtpTglKunjungan.TabIndex = 7

        lblKeluhan.AutoSize = True
        lblKeluhan.BackColor = Color.Transparent
        lblKeluhan.Location = New Point(16, 238)
        lblKeluhan.Name = "lblKeluhan"
        lblKeluhan.Size = New Size(59, 19)
        lblKeluhan.TabIndex = 8
        lblKeluhan.Text = "Keluhan"

        txtKeluhan.Location = New Point(16, 260)
        txtKeluhan.Multiline = True
        txtKeluhan.Name = "txtKeluhan"
        txtKeluhan.Size = New Size(332, 54)
        txtKeluhan.TabIndex = 9

        lblDiagnosa.AutoSize = True
        lblDiagnosa.BackColor = Color.Transparent
        lblDiagnosa.Location = New Point(16, 322)
        lblDiagnosa.Name = "lblDiagnosa"
        lblDiagnosa.Size = New Size(68, 19)
        lblDiagnosa.TabIndex = 10
        lblDiagnosa.Text = "Diagnosa"

        txtDiagnosa.Location = New Point(16, 344)
        txtDiagnosa.Multiline = True
        txtDiagnosa.Name = "txtDiagnosa"
        txtDiagnosa.Size = New Size(332, 54)
        txtDiagnosa.TabIndex = 11

        lblTindakan.AutoSize = True
        lblTindakan.BackColor = Color.Transparent
        lblTindakan.Location = New Point(16, 406)
        lblTindakan.Name = "lblTindakan"
        lblTindakan.Size = New Size(63, 19)
        lblTindakan.TabIndex = 12
        lblTindakan.Text = "Tindakan"

        txtTindakan.Location = New Point(16, 428)
        txtTindakan.Multiline = True
        txtTindakan.Name = "txtTindakan"
        txtTindakan.Size = New Size(332, 54)
        txtTindakan.TabIndex = 13

        lblBiaya.AutoSize = True
        lblBiaya.BackColor = Color.Transparent
        lblBiaya.Location = New Point(16, 490)
        lblBiaya.Name = "lblBiaya"
        lblBiaya.Size = New Size(42, 19)
        lblBiaya.TabIndex = 14
        lblBiaya.Text = "Biaya"

        txtBiaya.Location = New Point(16, 512)
        txtBiaya.Name = "txtBiaya"
        txtBiaya.Size = New Size(332, 25)
        txtBiaya.TabIndex = 15
        txtBiaya.Text = "0"

        tlpTombol.BackColor = Color.Transparent
        tlpTombol.ColumnCount = 2
        tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTombol.Controls.Add(btnSimpan, 0, 0)
        tlpTombol.Controls.Add(btnBersihkan, 0, 1)
        tlpTombol.Controls.Add(btnHapus, 1, 1)
        tlpTombol.Location = New Point(16, 554)
        tlpTombol.Margin = New Padding(0)
        tlpTombol.Name = "tlpTombol"
        tlpTombol.RowCount = 2
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpTombol.SetColumnSpan(btnSimpan, 2)
        tlpTombol.Size = New Size(332, 80)
        tlpTombol.TabIndex = 16

        btnSimpan.Dock = DockStyle.Fill
        btnSimpan.Margin = New Padding(0, 0, 0, 8)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.TabIndex = 0
        btnSimpan.Text = "Simpan Kunjungan"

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

        btnOrderLab.Enabled = False
        btnOrderLab.Location = New Point(16, 642)
        btnOrderLab.Name = "btnOrderLab"
        btnOrderLab.Size = New Size(332, 36)
        btnOrderLab.TabIndex = 20
        btnOrderLab.Text = "Order Lab"

        ' pnlResep
        pnlResep.Controls.Add(lblTotalResep)
        pnlResep.Controls.Add(dgvResepDetail)
        pnlResep.Controls.Add(btnHapusBarisResep)
        pnlResep.Controls.Add(btnTambahResep)
        pnlResep.Controls.Add(txtJumlahResep)
        pnlResep.Controls.Add(lblJumlahResep)
        pnlResep.Controls.Add(cmbObat)
        pnlResep.Controls.Add(lblObat)
        pnlResep.Controls.Add(lblJudulResep)
        pnlResep.Enabled = False
        pnlResep.Location = New Point(16, 688)
        pnlResep.Name = "pnlResep"
        pnlResep.Size = New Size(340, 290)
        pnlResep.TabIndex = 21

        lblJudulResep.AutoSize = True
        lblJudulResep.BackColor = Color.Transparent
        lblJudulResep.Location = New Point(12, 12)
        lblJudulResep.Name = "lblJudulResep"
        lblJudulResep.Size = New Size(84, 19)
        lblJudulResep.TabIndex = 0
        lblJudulResep.Text = "Resep Obat"

        lblObat.AutoSize = True
        lblObat.BackColor = Color.Transparent
        lblObat.Location = New Point(12, 40)
        lblObat.Name = "lblObat"
        lblObat.Size = New Size(38, 19)
        lblObat.TabIndex = 1
        lblObat.Text = "Obat"

        cmbObat.DropDownStyle = ComboBoxStyle.DropDownList
        cmbObat.Location = New Point(12, 62)
        cmbObat.Name = "cmbObat"
        cmbObat.Size = New Size(314, 25)
        cmbObat.TabIndex = 2

        lblJumlahResep.AutoSize = True
        lblJumlahResep.BackColor = Color.Transparent
        lblJumlahResep.Location = New Point(12, 94)
        lblJumlahResep.Name = "lblJumlahResep"
        lblJumlahResep.Size = New Size(52, 19)
        lblJumlahResep.TabIndex = 3
        lblJumlahResep.Text = "Jumlah"

        txtJumlahResep.Location = New Point(12, 116)
        txtJumlahResep.Name = "txtJumlahResep"
        txtJumlahResep.Size = New Size(86, 25)
        txtJumlahResep.TabIndex = 4
        txtJumlahResep.Text = "1"

        btnTambahResep.Location = New Point(108, 112)
        btnTambahResep.Name = "btnTambahResep"
        btnTambahResep.Size = New Size(104, 32)
        btnTambahResep.TabIndex = 5
        btnTambahResep.Text = "Tambah"

        btnHapusBarisResep.Location = New Point(220, 112)
        btnHapusBarisResep.Name = "btnHapusBarisResep"
        btnHapusBarisResep.Size = New Size(106, 32)
        btnHapusBarisResep.TabIndex = 6
        btnHapusBarisResep.Text = "Hapus Baris"

        dgvResepDetail.AllowUserToAddRows = False
        dgvResepDetail.AllowUserToDeleteRows = False
        dgvResepDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvResepDetail.Columns.AddRange(New DataGridViewColumn() {colResepIdObat, colResepNamaObat, colResepJumlah, colResepHarga, colResepSubtotal})
        dgvResepDetail.Location = New Point(12, 152)
        dgvResepDetail.Name = "dgvResepDetail"
        dgvResepDetail.ReadOnly = True
        dgvResepDetail.RowHeadersVisible = False
        dgvResepDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvResepDetail.Size = New Size(314, 102)
        dgvResepDetail.TabIndex = 7

        colResepIdObat.DataPropertyName = "id_obat"
        colResepIdObat.HeaderText = "ID"
        colResepIdObat.Name = "colResepIdObat"
        colResepIdObat.Visible = False
        colResepNamaObat.DataPropertyName = "nama_obat"
        colResepNamaObat.HeaderText = "Obat"
        colResepNamaObat.Name = "colResepNamaObat"
        colResepJumlah.DataPropertyName = "jumlah"
        colResepJumlah.HeaderText = "Jml"
        colResepJumlah.Name = "colResepJumlah"
        colResepHarga.DataPropertyName = "harga_satuan"
        colResepHarga.HeaderText = "Harga"
        colResepHarga.Name = "colResepHarga"
        colResepSubtotal.DataPropertyName = "subtotal"
        colResepSubtotal.HeaderText = "Subtotal"
        colResepSubtotal.Name = "colResepSubtotal"

        lblTotalResep.AutoSize = True
        lblTotalResep.BackColor = Color.Transparent
        lblTotalResep.Location = New Point(12, 262)
        lblTotalResep.Name = "lblTotalResep"
        lblTotalResep.Size = New Size(108, 19)
        lblTotalResep.TabIndex = 8
        lblTotalResep.Text = "Total Resep: Rp0"

        ' pnlKanan
        pnlKanan.Controls.Add(pnlGridKunjungan)
        pnlKanan.Controls.Add(pnlSpacerGrid)
        pnlKanan.Controls.Add(pnlFilter)
        pnlKanan.Dock = DockStyle.Fill
        pnlKanan.Name = "pnlKanan"
        pnlKanan.Padding = New Padding(16, 0, 0, 0)
        pnlKanan.Size = New Size(792, 700)

        ' pnlFilter
        pnlFilter.Controls.Add(lblTotalBiaya)
        pnlFilter.Controls.Add(lblTotalData)
        pnlFilter.Controls.Add(btnCetakPdf)
        pnlFilter.Controls.Add(btnEksporCsv)
        pnlFilter.Controls.Add(btnResetFilter)
        pnlFilter.Controls.Add(btnTerapkanFilter)
        pnlFilter.Controls.Add(txtCari)
        pnlFilter.Controls.Add(lblCari)
        pnlFilter.Controls.Add(cmbFilterPoli)
        pnlFilter.Controls.Add(lblFilterPoli)
        pnlFilter.Controls.Add(dtpSampai)
        pnlFilter.Controls.Add(lblSampai)
        pnlFilter.Controls.Add(dtpDari)
        pnlFilter.Controls.Add(lblDari)
        pnlFilter.Dock = DockStyle.Top
        pnlFilter.Name = "pnlFilter"
        pnlFilter.Size = New Size(776, 122)

        lblDari.AutoSize = True
        lblDari.BackColor = Color.Transparent
        lblDari.Location = New Point(14, 14)
        lblDari.Name = "lblDari"
        lblDari.Size = New Size(33, 19)
        lblDari.TabIndex = 0
        lblDari.Text = "Dari"

        dtpDari.Format = DateTimePickerFormat.Short
        dtpDari.Location = New Point(54, 11)
        dtpDari.Name = "dtpDari"
        dtpDari.Size = New Size(130, 25)
        dtpDari.TabIndex = 1

        lblSampai.AutoSize = True
        lblSampai.BackColor = Color.Transparent
        lblSampai.Location = New Point(194, 14)
        lblSampai.Name = "lblSampai"
        lblSampai.Size = New Size(47, 19)
        lblSampai.TabIndex = 2
        lblSampai.Text = "Sampai"

        dtpSampai.Format = DateTimePickerFormat.Short
        dtpSampai.Location = New Point(250, 11)
        dtpSampai.Name = "dtpSampai"
        dtpSampai.Size = New Size(130, 25)
        dtpSampai.TabIndex = 3

        lblFilterPoli.AutoSize = True
        lblFilterPoli.BackColor = Color.Transparent
        lblFilterPoli.Location = New Point(392, 14)
        lblFilterPoli.Name = "lblFilterPoli"
        lblFilterPoli.Size = New Size(30, 19)
        lblFilterPoli.TabIndex = 4
        lblFilterPoli.Text = "Poli"

        cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterPoli.Items.AddRange(New Object() {"Semua", "Umum", "Gigi", "Anak", "KIA", "Penyakit Dalam", "Mata"})
        cmbFilterPoli.Location = New Point(428, 11)
        cmbFilterPoli.Name = "cmbFilterPoli"
        cmbFilterPoli.Size = New Size(160, 25)
        cmbFilterPoli.TabIndex = 5

        lblCari.AutoSize = True
        lblCari.BackColor = Color.Transparent
        lblCari.Location = New Point(14, 50)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(39, 19)
        lblCari.TabIndex = 6
        lblCari.Text = "Cari"

        txtCari.Location = New Point(54, 47)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(246, 25)
        txtCari.TabIndex = 7

        btnTerapkanFilter.Location = New Point(310, 44)
        btnTerapkanFilter.Name = "btnTerapkanFilter"
        btnTerapkanFilter.Size = New Size(102, 32)
        btnTerapkanFilter.TabIndex = 8
        btnTerapkanFilter.Text = "Terapkan"

        btnResetFilter.Location = New Point(420, 44)
        btnResetFilter.Name = "btnResetFilter"
        btnResetFilter.Size = New Size(86, 32)
        btnResetFilter.TabIndex = 9
        btnResetFilter.Text = "Reset"

        btnEksporCsv.Location = New Point(514, 44)
        btnEksporCsv.Name = "btnEksporCsv"
        btnEksporCsv.Size = New Size(116, 32)
        btnEksporCsv.TabIndex = 10
        btnEksporCsv.Text = "Ekspor CSV"

        btnCetakPdf.Location = New Point(638, 44)
        btnCetakPdf.Name = "btnCetakPdf"
        btnCetakPdf.Size = New Size(116, 32)
        btnCetakPdf.TabIndex = 11
        btnCetakPdf.Text = "Cetak PDF"

        lblTotalData.AutoSize = True
        lblTotalData.BackColor = Color.Transparent
        lblTotalData.Location = New Point(14, 88)
        lblTotalData.Name = "lblTotalData"
        lblTotalData.Size = New Size(85, 19)
        lblTotalData.TabIndex = 12
        lblTotalData.Text = "Total data: 0"

        lblTotalBiaya.AutoSize = True
        lblTotalBiaya.BackColor = Color.Transparent
        lblTotalBiaya.Location = New Point(160, 88)
        lblTotalBiaya.Name = "lblTotalBiaya"
        lblTotalBiaya.Size = New Size(108, 19)
        lblTotalBiaya.TabIndex = 13
        lblTotalBiaya.Text = "Total biaya: Rp0"

        ' pnlSpacerGrid
        pnlSpacerGrid.Dock = DockStyle.Top
        pnlSpacerGrid.Name = "pnlSpacerGrid"
        pnlSpacerGrid.Size = New Size(776, 12)

        ' pnlGridKunjungan
        pnlGridKunjungan.Controls.Add(dgvKunjungan)
        pnlGridKunjungan.Dock = DockStyle.Fill
        pnlGridKunjungan.Name = "pnlGridKunjungan"
        pnlGridKunjungan.Padding = New Padding(12)
        pnlGridKunjungan.Size = New Size(776, 566)

        ' dgvKunjungan
        dgvKunjungan.AllowUserToAddRows = False
        dgvKunjungan.AllowUserToDeleteRows = False
        dgvKunjungan.AutoGenerateColumns = False
        dgvKunjungan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvKunjungan.Columns.AddRange(New DataGridViewColumn() {colIdKunjungan, colTgl, colNoAntrean, colNoRm, colNama, colPoli, colKeluhan, colDiagnosa, colTindakan, colBiaya})
        dgvKunjungan.Dock = DockStyle.Fill
        dgvKunjungan.Name = "dgvKunjungan"
        dgvKunjungan.ReadOnly = True
        dgvKunjungan.RowHeadersVisible = False
        dgvKunjungan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKunjungan.Size = New Size(752, 542)
        dgvKunjungan.TabIndex = 1
        colIdKunjungan.DataPropertyName = "id_kunjungan"
        colIdKunjungan.HeaderText = "ID"
        colIdKunjungan.Name = "colIdKunjungan"
        colIdKunjungan.Visible = False
        colTgl.DataPropertyName = "tgl_kunjungan"
        colTgl.HeaderText = "Tanggal"
        colTgl.Name = "colTgl"
        colNoAntrean.DataPropertyName = "no_antrean"
        colNoAntrean.HeaderText = "No Antrean"
        colNoAntrean.Name = "colNoAntrean"
        colNoRm.DataPropertyName = "no_rm"
        colNoRm.HeaderText = "No RM"
        colNoRm.Name = "colNoRm"
        colNama.DataPropertyName = "nama_pasien"
        colNama.HeaderText = "Nama"
        colNama.Name = "colNama"
        colPoli.DataPropertyName = "poli_tujuan"
        colPoli.HeaderText = "Poli"
        colPoli.Name = "colPoli"
        colKeluhan.DataPropertyName = "keluhan"
        colKeluhan.HeaderText = "Keluhan"
        colKeluhan.Name = "colKeluhan"
        colDiagnosa.DataPropertyName = "diagnosa"
        colDiagnosa.HeaderText = "Diagnosa"
        colDiagnosa.Name = "colDiagnosa"
        colTindakan.DataPropertyName = "tindakan"
        colTindakan.HeaderText = "Tindakan"
        colTindakan.Name = "colTindakan"
        colBiaya.DataPropertyName = "biaya"
        colBiaya.HeaderText = "Biaya"
        colBiaya.Name = "colBiaya"

        dlgSimpanCsv.DefaultExt = "csv"
        dlgSimpanCsv.Filter = "CSV (*.csv)|*.csv"
        dlgSimpanCsv.Title = "Ekspor Kunjungan ke CSV"
        dlgSimpanPdf.DefaultExt = "pdf"
        dlgSimpanPdf.Filter = "PDF (*.pdf)|*.pdf"
        dlgSimpanPdf.Title = "Simpan Laporan Kunjungan"
        errKunjungan.ContainerControl = Me

        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1160, 700)
        Controls.Add(pnlKanan)
        Controls.Add(pnlEditor)
        MinimumSize = New Size(1080, 650)
        Name = "FrmKunjungan"
        Text = "Medika — Data Kunjungan"

        CType(dgvKunjungan, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvResepDetail, ComponentModel.ISupportInitialize).EndInit()
        CType(errKunjungan, ComponentModel.ISupportInitialize).EndInit()
        pnlGridKunjungan.ResumeLayout(False)
        pnlFilter.ResumeLayout(False)
        pnlFilter.PerformLayout()
        pnlKanan.ResumeLayout(False)
        pnlResep.ResumeLayout(False)
        pnlResep.PerformLayout()
        tlpTombol.ResumeLayout(False)
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlEditor As RoundedPanel
    Friend WithEvents lblAntrean As Label
    Friend WithEvents cmbAntrean As ComboBox
    Friend WithEvents lblPasienInfo As Label
    Friend WithEvents txtPasienInfo As TextBox
    Friend WithEvents lblPoliInfo As Label
    Friend WithEvents txtPoliInfo As TextBox
    Friend WithEvents lblTglKunjungan As Label
    Friend WithEvents dtpTglKunjungan As DateTimePicker
    Friend WithEvents lblKeluhan As Label
    Friend WithEvents txtKeluhan As TextBox
    Friend WithEvents lblDiagnosa As Label
    Friend WithEvents txtDiagnosa As TextBox
    Friend WithEvents lblTindakan As Label
    Friend WithEvents txtTindakan As TextBox
    Friend WithEvents lblBiaya As Label
    Friend WithEvents txtBiaya As TextBox
    Friend WithEvents tlpTombol As TableLayoutPanel
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents btnOrderLab As Guna2Button
    Friend WithEvents pnlResep As RoundedPanel
    Friend WithEvents lblJudulResep As Label
    Friend WithEvents lblObat As Label
    Friend WithEvents cmbObat As ComboBox
    Friend WithEvents lblJumlahResep As Label
    Friend WithEvents txtJumlahResep As TextBox
    Friend WithEvents btnTambahResep As Guna2Button
    Friend WithEvents btnHapusBarisResep As Guna2Button
    Friend WithEvents dgvResepDetail As DataGridView
    Friend WithEvents colResepIdObat As DataGridViewTextBoxColumn
    Friend WithEvents colResepNamaObat As DataGridViewTextBoxColumn
    Friend WithEvents colResepJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colResepHarga As DataGridViewTextBoxColumn
    Friend WithEvents colResepSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents lblTotalResep As Label
    Friend WithEvents pnlKanan As Panel
    Friend WithEvents pnlFilter As RoundedPanel
    Friend WithEvents pnlSpacerGrid As Panel
    Friend WithEvents pnlGridKunjungan As RoundedPanel
    Friend WithEvents lblDari As Label
    Friend WithEvents dtpDari As DateTimePicker
    Friend WithEvents lblSampai As Label
    Friend WithEvents dtpSampai As DateTimePicker
    Friend WithEvents lblFilterPoli As Label
    Friend WithEvents cmbFilterPoli As ComboBox
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnTerapkanFilter As Guna2Button
    Friend WithEvents btnResetFilter As Guna2Button
    Friend WithEvents btnEksporCsv As Guna2Button
    Friend WithEvents btnCetakPdf As Guna2Button
    Friend WithEvents lblTotalData As Label
    Friend WithEvents lblTotalBiaya As Label
    Friend WithEvents dgvKunjungan As DataGridView
    Friend WithEvents colIdKunjungan As DataGridViewTextBoxColumn
    Friend WithEvents colTgl As DataGridViewTextBoxColumn
    Friend WithEvents colNoAntrean As DataGridViewTextBoxColumn
    Friend WithEvents colNoRm As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colPoli As DataGridViewTextBoxColumn
    Friend WithEvents colKeluhan As DataGridViewTextBoxColumn
    Friend WithEvents colDiagnosa As DataGridViewTextBoxColumn
    Friend WithEvents colTindakan As DataGridViewTextBoxColumn
    Friend WithEvents colBiaya As DataGridViewTextBoxColumn
    Friend WithEvents dlgSimpanCsv As SaveFileDialog
    Friend WithEvents dlgSimpanPdf As SaveFileDialog
    Friend WithEvents errKunjungan As ErrorProvider
End Class
End Namespace
