Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmLab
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
            Dim CustomizableEdges1 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges2 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges3 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges4 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges5 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges6 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges7 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges8 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges9 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges10 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges11 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges12 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges13 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges14 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            tlpMain = New TableLayoutPanel()
            tlpKiri = New TableLayoutPanel()
            pnlFilter = New RoundedPanel()
            tlpFilter = New TableLayoutPanel()
            tlpFilterInputs = New TableLayoutPanel()
            lblDari = New Label()
            dtpDari = New DateTimePicker()
            lblSampai = New Label()
            dtpSampai = New DateTimePicker()
            lblFilterStatus = New Label()
            cmbFilterStatus = New ComboBox()
            lblCari = New Label()
            txtCari = New TextBox()
            flpFilterAksi = New FlowLayoutPanel()
            btnTerapkan = New Guna2Button()
            btnReset = New Guna2Button()
            btnMasterJenisLab = New Guna2Button()
            pnlGrid = New RoundedPanel()
            dgvOrderLab = New DataGridView()
            colIdOrder = New DataGridViewTextBoxColumn()
            colIdKunjungan = New DataGridViewTextBoxColumn()
            colTanggal = New DataGridViewTextBoxColumn()
            colNoAntrean = New DataGridViewTextBoxColumn()
            colNoRm = New DataGridViewTextBoxColumn()
            colPasien = New DataGridViewTextBoxColumn()
            colPoli = New DataGridViewTextBoxColumn()
            colPemeriksaan = New DataGridViewTextBoxColumn()
            colStatus = New DataGridViewTextBoxColumn()
            colHasil = New DataGridViewTextBoxColumn()
            colRujukan = New DataGridViewTextBoxColumn()
            colSatuan = New DataGridViewTextBoxColumn()
            colKeterangan = New DataGridViewTextBoxColumn()
            colTarif = New DataGridViewTextBoxColumn()
            pnlDetail = New RoundedPanel()
            tlpDetail = New TableLayoutPanel()
            lblJudulDetail = New Label()
            lblInfoOrder = New Label()
            lblInfoPasien = New Label()
            lblInfoPemeriksaan = New Label()
            lblInfoRujukan = New Label()
            lblInfoTarif = New Label()
            lblHasilNilai = New Label()
            txtHasilNilai = New TextBox()
            lblKeteranganHasil = New Label()
            txtKeteranganHasil = New TextBox()
            tlpAksiUtama = New TableLayoutPanel()
            btnProses = New Guna2Button()
            btnSelesaikan = New Guna2Button()
            btnBatal = New Guna2Button()
            btnCetakPdf = New Guna2Button()
            dlgSimpanPdf = New SaveFileDialog()
            tlpMain.SuspendLayout()
            tlpKiri.SuspendLayout()
            pnlFilter.SuspendLayout()
            tlpFilter.SuspendLayout()
            tlpFilterInputs.SuspendLayout()
            flpFilterAksi.SuspendLayout()
            pnlGrid.SuspendLayout()
            CType(dgvOrderLab, ComponentModel.ISupportInitialize).BeginInit()
            pnlDetail.SuspendLayout()
            tlpDetail.SuspendLayout()
            tlpAksiUtama.SuspendLayout()
            SuspendLayout()
            ' 
            ' tlpMain
            ' 
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30F))
            tlpMain.Controls.Add(tlpKiri, 0, 0)
            tlpMain.Controls.Add(pnlDetail, 1, 0)
            tlpMain.Dock = DockStyle.Fill
            tlpMain.Location = New Point(0, 0)
            tlpMain.Margin = New Padding(0)
            tlpMain.Name = "tlpMain"
            tlpMain.RowCount = 1
            tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
            tlpMain.Size = New Size(1055, 571)
            tlpMain.TabIndex = 0
            ' 
            ' tlpKiri
            ' 
            tlpKiri.ColumnCount = 1
            tlpKiri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpKiri.Controls.Add(pnlFilter, 0, 0)
            tlpKiri.Controls.Add(pnlGrid, 0, 1)
            tlpKiri.Dock = DockStyle.Fill
            tlpKiri.Location = New Point(0, 0)
            tlpKiri.Margin = New Padding(0, 0, 15, 0)
            tlpKiri.Name = "tlpKiri"
            tlpKiri.RowCount = 2
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 114.0F))
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpKiri.Size = New Size(723, 571)
            tlpKiri.TabIndex = 0
            ' 
            ' pnlFilter
            ' 
            pnlFilter.BackColor = Color.Transparent
            pnlFilter.Controls.Add(tlpFilter)
            pnlFilter.Dock = DockStyle.Fill
            pnlFilter.Location = New Point(0, 0)
            pnlFilter.Margin = New Padding(0, 0, 0, 11)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.Padding = New Padding(11, 9, 11, 9)
            pnlFilter.Size = New Size(723, 103)
            pnlFilter.TabIndex = 0
            ' 
            ' tlpFilter
            ' 
            tlpFilter.ColumnCount = 1
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFilter.Controls.Add(tlpFilterInputs, 0, 0)
            tlpFilter.Controls.Add(flpFilterAksi, 0, 1)
            tlpFilter.Dock = DockStyle.Fill
            tlpFilter.Location = New Point(11, 9)
            tlpFilter.Margin = New Padding(0)
            tlpFilter.Name = "tlpFilter"
            tlpFilter.RowCount = 2
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 48.0F))
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 52.0F))
            tlpFilter.Size = New Size(701, 85)
            tlpFilter.TabIndex = 0
            ' 
            ' tlpFilterInputs
            ' 
            tlpFilterInputs.ColumnCount = 8
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle())
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 153.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle())
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 153.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle())
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 145.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle())
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFilterInputs.Controls.Add(lblDari, 0, 0)
            tlpFilterInputs.Controls.Add(dtpDari, 1, 0)
            tlpFilterInputs.Controls.Add(lblSampai, 2, 0)
            tlpFilterInputs.Controls.Add(dtpSampai, 3, 0)
            tlpFilterInputs.Controls.Add(lblFilterStatus, 4, 0)
            tlpFilterInputs.Controls.Add(cmbFilterStatus, 5, 0)
            tlpFilterInputs.Controls.Add(lblCari, 6, 0)
            tlpFilterInputs.Controls.Add(txtCari, 7, 0)
            tlpFilterInputs.Dock = DockStyle.Fill
            tlpFilterInputs.Location = New Point(0, 0)
            tlpFilterInputs.Margin = New Padding(0)
            tlpFilterInputs.Name = "tlpFilterInputs"
            tlpFilterInputs.RowCount = 1
            tlpFilterInputs.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpFilterInputs.Size = New Size(701, 40)
            tlpFilterInputs.TabIndex = 0
            ' 
            ' lblDari
            ' 
            lblDari.Anchor = AnchorStyles.Left
            lblDari.AutoSize = True
            lblDari.BackColor = Color.Transparent
            lblDari.Location = New Point(0, 7)
            lblDari.Margin = New Padding(0, 0, 5, 0)
            lblDari.Name = "lblDari"
            lblDari.Size = New Size(44, 25)
            lblDari.TabIndex = 0
            lblDari.Text = "Dari"
            ' 
            ' dtpDari
            ' 
            dtpDari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            dtpDari.Format = DateTimePickerFormat.Short
            dtpDari.Location = New Point(49, 4)
            dtpDari.Margin = New Padding(0, 2, 9, 2)
            dtpDari.Name = "dtpDari"
            dtpDari.Size = New Size(144, 31)
            dtpDari.TabIndex = 0
            ' 
            ' lblSampai
            ' 
            lblSampai.Anchor = AnchorStyles.Left
            lblSampai.AutoSize = True
            lblSampai.BackColor = Color.Transparent
            lblSampai.Location = New Point(202, 7)
            lblSampai.Margin = New Padding(0, 0, 5, 0)
            lblSampai.Name = "lblSampai"
            lblSampai.Size = New Size(71, 25)
            lblSampai.TabIndex = 1
            lblSampai.Text = "Sampai"
            ' 
            ' dtpSampai
            ' 
            dtpSampai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            dtpSampai.Format = DateTimePickerFormat.Short
            dtpSampai.Location = New Point(278, 4)
            dtpSampai.Margin = New Padding(0, 2, 9, 2)
            dtpSampai.Name = "dtpSampai"
            dtpSampai.Size = New Size(144, 31)
            dtpSampai.TabIndex = 1
            ' 
            ' lblFilterStatus
            ' 
            lblFilterStatus.Anchor = AnchorStyles.Left
            lblFilterStatus.AutoSize = True
            lblFilterStatus.BackColor = Color.Transparent
            lblFilterStatus.Location = New Point(431, 7)
            lblFilterStatus.Margin = New Padding(0, 0, 5, 0)
            lblFilterStatus.Name = "lblFilterStatus"
            lblFilterStatus.Size = New Size(60, 25)
            lblFilterStatus.TabIndex = 2
            lblFilterStatus.Text = "Status"
            ' 
            ' cmbFilterStatus
            ' 
            cmbFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Diproses", "Selesai", "Batal"})
            cmbFilterStatus.Location = New Point(496, 3)
            cmbFilterStatus.Margin = New Padding(0, 2, 9, 2)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.Size = New Size(136, 33)
            cmbFilterStatus.TabIndex = 2
            ' 
            ' lblCari
            ' 
            lblCari.Anchor = AnchorStyles.Left
            lblCari.AutoSize = True
            lblCari.BackColor = Color.Transparent
            lblCari.Location = New Point(641, 7)
            lblCari.Margin = New Padding(0, 0, 5, 0)
            lblCari.Name = "lblCari"
            lblCari.Size = New Size(42, 25)
            lblCari.TabIndex = 3
            lblCari.Text = "Cari"
            ' 
            ' txtCari
            ' 
            txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            txtCari.Location = New Point(688, 4)
            txtCari.Margin = New Padding(0, 2, 0, 2)
            txtCari.Name = "txtCari"
            txtCari.PlaceholderText = "Pasien / No. RM / pemeriksaan..."
            txtCari.Size = New Size(13, 31)
            txtCari.TabIndex = 3
            ' 
            ' flpFilterAksi
            ' 
            flpFilterAksi.Controls.Add(btnTerapkan)
            flpFilterAksi.Controls.Add(btnReset)
            flpFilterAksi.Controls.Add(btnMasterJenisLab)
            flpFilterAksi.Dock = DockStyle.Fill
            flpFilterAksi.Location = New Point(0, 45)
            flpFilterAksi.Margin = New Padding(0, 5, 0, 0)
            flpFilterAksi.Name = "flpFilterAksi"
            flpFilterAksi.Size = New Size(701, 40)
            flpFilterAksi.TabIndex = 1
            flpFilterAksi.WrapContents = False
            ' 
            ' btnTerapkan
            ' 
            btnTerapkan.CustomizableEdges = CustomizableEdges1
            btnTerapkan.Font = New Font("Segoe UI", 9.0F)
            btnTerapkan.ForeColor = Color.White
            btnTerapkan.Location = New Point(0, 0)
            btnTerapkan.Margin = New Padding(0, 0, 9, 0)
            btnTerapkan.Name = "btnTerapkan"
            btnTerapkan.ShadowDecoration.CustomizableEdges = CustomizableEdges2
            btnTerapkan.Size = New Size(135, 32)
            btnTerapkan.TabIndex = 0
            btnTerapkan.Text = "Terapkan"
            ' 
            ' btnReset
            ' 
            btnReset.CustomizableEdges = CustomizableEdges3
            btnReset.Font = New Font("Segoe UI", 9.0F)
            btnReset.ForeColor = Color.White
            btnReset.Location = New Point(144, 0)
            btnReset.Margin = New Padding(0, 0, 11, 0)
            btnReset.Name = "btnReset"
            btnReset.ShadowDecoration.CustomizableEdges = CustomizableEdges4
            btnReset.Size = New Size(105, 32)
            btnReset.TabIndex = 1
            btnReset.Text = "Reset"
            ' 
            ' btnMasterJenisLab
            ' 
            btnMasterJenisLab.CustomizableEdges = CustomizableEdges5
            btnMasterJenisLab.Font = New Font("Segoe UI", 9.0F)
            btnMasterJenisLab.ForeColor = Color.White
            btnMasterJenisLab.Location = New Point(260, 0)
            btnMasterJenisLab.Margin = New Padding(0)
            btnMasterJenisLab.Name = "btnMasterJenisLab"
            btnMasterJenisLab.ShadowDecoration.CustomizableEdges = CustomizableEdges6
            btnMasterJenisLab.Size = New Size(222, 32)
            btnMasterJenisLab.TabIndex = 2
            btnMasterJenisLab.Text = "Master Jenis Lab"
            ' 
            ' pnlGrid
            ' 
            pnlGrid.BackColor = Color.Transparent
            pnlGrid.Controls.Add(dgvOrderLab)
            pnlGrid.Dock = DockStyle.Fill
            pnlGrid.Location = New Point(0, 114)
            pnlGrid.Margin = New Padding(0)
            pnlGrid.Name = "pnlGrid"
            pnlGrid.Padding = New Padding(11, 11, 11, 11)
            pnlGrid.Size = New Size(723, 457)
            pnlGrid.TabIndex = 1
            ' 
            ' dgvOrderLab
            ' 
            dgvOrderLab.AllowUserToAddRows = False
            dgvOrderLab.AllowUserToDeleteRows = False
            dgvOrderLab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvOrderLab.ColumnHeadersHeight = 34
            dgvOrderLab.Columns.AddRange(New DataGridViewColumn() {colIdOrder, colIdKunjungan, colTanggal, colNoAntrean, colNoRm, colPasien, colPoli, colPemeriksaan, colStatus, colHasil, colRujukan, colSatuan, colKeterangan, colTarif})
            dgvOrderLab.Dock = DockStyle.Fill
            dgvOrderLab.Location = New Point(11, 11)
            dgvOrderLab.Name = "dgvOrderLab"
            dgvOrderLab.ReadOnly = True
            dgvOrderLab.RowHeadersVisible = False
            dgvOrderLab.RowHeadersWidth = 62
            dgvOrderLab.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvOrderLab.Size = New Size(701, 435)
            dgvOrderLab.TabIndex = 0
            ' 
            ' colIdOrder
            ' 
            colIdOrder.DataPropertyName = "id_order_lab"
            colIdOrder.MinimumWidth = 8
            colIdOrder.Name = "colIdOrder"
            colIdOrder.ReadOnly = True
            colIdOrder.Visible = False
            ' 
            ' colIdKunjungan
            ' 
            colIdKunjungan.DataPropertyName = "id_kunjungan"
            colIdKunjungan.MinimumWidth = 8
            colIdKunjungan.Name = "colIdKunjungan"
            colIdKunjungan.ReadOnly = True
            colIdKunjungan.Visible = False
            ' 
            ' colTanggal
            ' 
            colTanggal.DataPropertyName = "tgl_tampil"
            colTanggal.FillWeight = 75.0F
            colTanggal.HeaderText = "Tanggal"
            colTanggal.MinimumWidth = 8
            colTanggal.Name = "colTanggal"
            colTanggal.ReadOnly = True
            ' 
            ' colNoAntrean
            ' 
            colNoAntrean.DataPropertyName = "no_antrean"
            colNoAntrean.FillWeight = 70.0F
            colNoAntrean.HeaderText = "Antrean"
            colNoAntrean.MinimumWidth = 8
            colNoAntrean.Name = "colNoAntrean"
            colNoAntrean.ReadOnly = True
            ' 
            ' colNoRm
            ' 
            colNoRm.DataPropertyName = "no_rm"
            colNoRm.FillWeight = 85.0F
            colNoRm.HeaderText = "No. RM"
            colNoRm.MinimumWidth = 8
            colNoRm.Name = "colNoRm"
            colNoRm.ReadOnly = True
            ' 
            ' colPasien
            ' 
            colPasien.DataPropertyName = "nama_pasien"
            colPasien.FillWeight = 115.0F
            colPasien.HeaderText = "Pasien"
            colPasien.MinimumWidth = 8
            colPasien.Name = "colPasien"
            colPasien.ReadOnly = True
            ' 
            ' colPoli
            ' 
            colPoli.DataPropertyName = "poli_tujuan"
            colPoli.FillWeight = 75.0F
            colPoli.HeaderText = "Poli"
            colPoli.MinimumWidth = 8
            colPoli.Name = "colPoli"
            colPoli.ReadOnly = True
            ' 
            ' colPemeriksaan
            ' 
            colPemeriksaan.DataPropertyName = "nama_pemeriksaan"
            colPemeriksaan.FillWeight = 120.0F
            colPemeriksaan.HeaderText = "Pemeriksaan"
            colPemeriksaan.MinimumWidth = 8
            colPemeriksaan.Name = "colPemeriksaan"
            colPemeriksaan.ReadOnly = True
            ' 
            ' colStatus
            ' 
            colStatus.DataPropertyName = "status_lab"
            colStatus.FillWeight = 75.0F
            colStatus.HeaderText = "Status"
            colStatus.MinimumWidth = 8
            colStatus.Name = "colStatus"
            colStatus.ReadOnly = True
            ' 
            ' colHasil
            ' 
            colHasil.DataPropertyName = "hasil_nilai"
            colHasil.FillWeight = 80.0F
            colHasil.HeaderText = "Hasil"
            colHasil.MinimumWidth = 8
            colHasil.Name = "colHasil"
            colHasil.ReadOnly = True
            ' 
            ' colRujukan
            ' 
            colRujukan.DataPropertyName = "nilai_rujukan"
            colRujukan.MinimumWidth = 8
            colRujukan.Name = "colRujukan"
            colRujukan.ReadOnly = True
            colRujukan.Visible = False
            ' 
            ' colSatuan
            ' 
            colSatuan.DataPropertyName = "satuan"
            colSatuan.MinimumWidth = 8
            colSatuan.Name = "colSatuan"
            colSatuan.ReadOnly = True
            colSatuan.Visible = False
            ' 
            ' colKeterangan
            ' 
            colKeterangan.DataPropertyName = "keterangan_hasil"
            colKeterangan.MinimumWidth = 8
            colKeterangan.Name = "colKeterangan"
            colKeterangan.ReadOnly = True
            colKeterangan.Visible = False
            ' 
            ' colTarif
            ' 
            colTarif.DataPropertyName = "tarif_saat_order"
            colTarif.FillWeight = 80.0F
            colTarif.HeaderText = "Tarif"
            colTarif.MinimumWidth = 8
            colTarif.Name = "colTarif"
            colTarif.ReadOnly = True
            ' 
            ' pnlDetail
            ' 
            pnlDetail.AutoScroll = True
            pnlDetail.BackColor = Color.Transparent
            pnlDetail.Controls.Add(tlpDetail)
            pnlDetail.Dock = DockStyle.Fill
            pnlDetail.Location = New Point(738, 0)
            pnlDetail.Margin = New Padding(0)
            pnlDetail.Name = "pnlDetail"
            pnlDetail.Padding = New Padding(15, 12, 15, 14)
            pnlDetail.Size = New Size(317, 571)
            pnlDetail.TabIndex = 1
            ' 
            ' tlpDetail
            ' 
            tlpDetail.AutoSize = True
            tlpDetail.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpDetail.BackColor = Color.Transparent
            tlpDetail.ColumnCount = 1
            tlpDetail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpDetail.Controls.Add(lblJudulDetail, 0, 0)
            tlpDetail.Controls.Add(lblInfoOrder, 0, 1)
            tlpDetail.Controls.Add(lblInfoPasien, 0, 2)
            tlpDetail.Controls.Add(lblInfoPemeriksaan, 0, 3)
            tlpDetail.Controls.Add(lblInfoRujukan, 0, 4)
            tlpDetail.Controls.Add(lblInfoTarif, 0, 5)
            tlpDetail.Controls.Add(lblHasilNilai, 0, 6)
            tlpDetail.Controls.Add(txtHasilNilai, 0, 7)
            tlpDetail.Controls.Add(lblKeteranganHasil, 0, 8)
            tlpDetail.Controls.Add(txtKeteranganHasil, 0, 9)
            tlpDetail.Controls.Add(tlpAksiUtama, 0, 10)
            tlpDetail.Controls.Add(btnBatal, 0, 11)
            tlpDetail.Controls.Add(btnCetakPdf, 0, 12)
            tlpDetail.Dock = DockStyle.Top
            tlpDetail.Location = New Point(15, 12)
            tlpDetail.Margin = New Padding(0)
            tlpDetail.Name = "tlpDetail"
            tlpDetail.RowCount = 13
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.RowStyles.Add(New RowStyle())
            tlpDetail.Size = New Size(287, 510)
            tlpDetail.TabIndex = 0
            ' 
            ' lblJudulDetail
            ' 
            lblJudulDetail.AutoSize = True
            lblJudulDetail.BackColor = Color.Transparent
            lblJudulDetail.Location = New Point(0, 0)
            lblJudulDetail.Margin = New Padding(0, 0, 0, 11)
            lblJudulDetail.Name = "lblJudulDetail"
            lblJudulDetail.Size = New Size(209, 25)
            lblJudulDetail.TabIndex = 0
            lblJudulDetail.Text = "Input Hasil Laboratorium"
            ' 
            ' lblInfoOrder
            ' 
            lblInfoOrder.AutoSize = True
            lblInfoOrder.BackColor = Color.Transparent
            lblInfoOrder.Dock = DockStyle.Top
            lblInfoOrder.Location = New Point(0, 36)
            lblInfoOrder.Margin = New Padding(0, 0, 0, 5)
            lblInfoOrder.Name = "lblInfoOrder"
            lblInfoOrder.Size = New Size(287, 25)
            lblInfoOrder.TabIndex = 1
            lblInfoOrder.Text = "Pilih order lab pada tabel."
            ' 
            ' lblInfoPasien
            ' 
            lblInfoPasien.AutoSize = True
            lblInfoPasien.BackColor = Color.Transparent
            lblInfoPasien.Dock = DockStyle.Top
            lblInfoPasien.Location = New Point(0, 66)
            lblInfoPasien.Margin = New Padding(0, 0, 0, 5)
            lblInfoPasien.Name = "lblInfoPasien"
            lblInfoPasien.Size = New Size(287, 25)
            lblInfoPasien.TabIndex = 2
            lblInfoPasien.Text = "Pasien: -"
            ' 
            ' lblInfoPemeriksaan
            ' 
            lblInfoPemeriksaan.AutoSize = True
            lblInfoPemeriksaan.BackColor = Color.Transparent
            lblInfoPemeriksaan.Dock = DockStyle.Top
            lblInfoPemeriksaan.Location = New Point(0, 96)
            lblInfoPemeriksaan.Margin = New Padding(0, 0, 0, 5)
            lblInfoPemeriksaan.Name = "lblInfoPemeriksaan"
            lblInfoPemeriksaan.Size = New Size(287, 25)
            lblInfoPemeriksaan.TabIndex = 3
            lblInfoPemeriksaan.Text = "Pemeriksaan: -"
            ' 
            ' lblInfoRujukan
            ' 
            lblInfoRujukan.AutoSize = True
            lblInfoRujukan.BackColor = Color.Transparent
            lblInfoRujukan.Dock = DockStyle.Top
            lblInfoRujukan.Location = New Point(0, 126)
            lblInfoRujukan.Margin = New Padding(0, 0, 0, 5)
            lblInfoRujukan.Name = "lblInfoRujukan"
            lblInfoRujukan.Size = New Size(287, 25)
            lblInfoRujukan.TabIndex = 4
            lblInfoRujukan.Text = "Nilai Rujukan: -"
            ' 
            ' lblInfoTarif
            ' 
            lblInfoTarif.AutoSize = True
            lblInfoTarif.BackColor = Color.Transparent
            lblInfoTarif.Dock = DockStyle.Top
            lblInfoTarif.Location = New Point(0, 156)
            lblInfoTarif.Margin = New Padding(0, 0, 0, 14)
            lblInfoTarif.Name = "lblInfoTarif"
            lblInfoTarif.Size = New Size(287, 25)
            lblInfoTarif.TabIndex = 5
            lblInfoTarif.Text = "Tarif: Rp0"
            ' 
            ' lblHasilNilai
            ' 
            lblHasilNilai.AutoSize = True
            lblHasilNilai.BackColor = Color.Transparent
            lblHasilNilai.Location = New Point(0, 195)
            lblHasilNilai.Margin = New Padding(0, 0, 0, 4)
            lblHasilNilai.Name = "lblHasilNilai"
            lblHasilNilai.Size = New Size(89, 25)
            lblHasilNilai.TabIndex = 6
            lblHasilNilai.Text = "Hasil Nilai"
            ' 
            ' txtHasilNilai
            ' 
            txtHasilNilai.Dock = DockStyle.Top
            txtHasilNilai.Location = New Point(0, 224)
            txtHasilNilai.Margin = New Padding(0, 0, 0, 11)
            txtHasilNilai.MaxLength = 100
            txtHasilNilai.Name = "txtHasilNilai"
            txtHasilNilai.PlaceholderText = "Contoh: 13.5 atau Negatif"
            txtHasilNilai.Size = New Size(287, 31)
            txtHasilNilai.TabIndex = 7
            ' 
            ' lblKeteranganHasil
            ' 
            lblKeteranganHasil.AutoSize = True
            lblKeteranganHasil.BackColor = Color.Transparent
            lblKeteranganHasil.Location = New Point(0, 266)
            lblKeteranganHasil.Margin = New Padding(0, 0, 0, 4)
            lblKeteranganHasil.Name = "lblKeteranganHasil"
            lblKeteranganHasil.Size = New Size(207, 25)
            lblKeteranganHasil.TabIndex = 8
            lblKeteranganHasil.Text = "Keterangan"
            ' 
            ' txtKeteranganHasil
            ' 
            txtKeteranganHasil.Dock = DockStyle.Top
            txtKeteranganHasil.Location = New Point(0, 295)
            txtKeteranganHasil.Margin = New Padding(0, 0, 0, 14)
            txtKeteranganHasil.MaxLength = 300
            txtKeteranganHasil.Multiline = True
            txtKeteranganHasil.Name = "txtKeteranganHasil"
            txtKeteranganHasil.PlaceholderText = "Contoh: Dalam batas normal"
            txtKeteranganHasil.Size = New Size(287, 86)
            txtKeteranganHasil.TabIndex = 9
            ' 
            ' tlpAksiUtama
            ' 
            tlpAksiUtama.AutoSize = True
            tlpAksiUtama.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpAksiUtama.BackColor = Color.Transparent
            tlpAksiUtama.ColumnCount = 2
            tlpAksiUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpAksiUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpAksiUtama.Controls.Add(btnProses, 0, 0)
            tlpAksiUtama.Controls.Add(btnSelesaikan, 1, 0)
            tlpAksiUtama.Dock = DockStyle.Top
            tlpAksiUtama.Location = New Point(0, 395)
            tlpAksiUtama.Margin = New Padding(0, 0, 0, 7)
            tlpAksiUtama.Name = "tlpAksiUtama"
            tlpAksiUtama.RowCount = 1
            tlpAksiUtama.RowStyles.Add(New RowStyle())
            tlpAksiUtama.Size = New Size(287, 32)
            tlpAksiUtama.TabIndex = 10
            ' 
            ' btnProses
            ' 
            btnProses.CustomizableEdges = CustomizableEdges7
            btnProses.Dock = DockStyle.Top
            btnProses.Enabled = False
            btnProses.Font = New Font("Segoe UI", 9.0F)
            btnProses.ForeColor = Color.White
            btnProses.Location = New Point(0, 0)
            btnProses.Margin = New Padding(0, 0, 5, 0)
            btnProses.Name = "btnProses"
            btnProses.ShadowDecoration.CustomizableEdges = CustomizableEdges8
            btnProses.Size = New Size(138, 32)
            btnProses.TabIndex = 0
            btnProses.Text = "Proses"
            ' 
            ' btnSelesaikan
            ' 
            btnSelesaikan.CustomizableEdges = CustomizableEdges9
            btnSelesaikan.Dock = DockStyle.Top
            btnSelesaikan.Enabled = False
            btnSelesaikan.Font = New Font("Segoe UI", 9.0F)
            btnSelesaikan.ForeColor = Color.White
            btnSelesaikan.Location = New Point(148, 0)
            btnSelesaikan.Margin = New Padding(5, 0, 0, 0)
            btnSelesaikan.Name = "btnSelesaikan"
            btnSelesaikan.ShadowDecoration.CustomizableEdges = CustomizableEdges10
            btnSelesaikan.Size = New Size(139, 32)
            btnSelesaikan.TabIndex = 1
            btnSelesaikan.Text = "Selesaikan"
            ' 
            ' btnBatal
            ' 
            btnBatal.CustomizableEdges = CustomizableEdges11
            btnBatal.Dock = DockStyle.Top
            btnBatal.Enabled = False
            btnBatal.Font = New Font("Segoe UI", 9.0F)
            btnBatal.ForeColor = Color.White
            btnBatal.Location = New Point(0, 434)
            btnBatal.Margin = New Padding(0, 0, 0, 7)
            btnBatal.Name = "btnBatal"
            btnBatal.ShadowDecoration.CustomizableEdges = CustomizableEdges12
            btnBatal.Size = New Size(287, 32)
            btnBatal.TabIndex = 11
            btnBatal.Text = "Batalkan Order"
            ' 
            ' btnCetakPdf
            ' 
            btnCetakPdf.CustomizableEdges = CustomizableEdges13
            btnCetakPdf.Dock = DockStyle.Top
            btnCetakPdf.Enabled = False
            btnCetakPdf.Font = New Font("Segoe UI", 9.0F)
            btnCetakPdf.ForeColor = Color.White
            btnCetakPdf.Location = New Point(0, 473)
            btnCetakPdf.Margin = New Padding(0, 0, 0, 5)
            btnCetakPdf.Name = "btnCetakPdf"
            btnCetakPdf.ShadowDecoration.CustomizableEdges = CustomizableEdges14
            btnCetakPdf.Size = New Size(287, 32)
            btnCetakPdf.TabIndex = 12
            btnCetakPdf.Text = "Cetak Hasil Lab (PDF)"
            ' 
            ' dlgSimpanPdf
            ' 
            dlgSimpanPdf.Filter = "PDF (*.pdf)|*.pdf"
            dlgSimpanPdf.Title = "Simpan Laporan Hasil Laboratorium"
            ' 
            ' FrmLab
            ' 
            AutoScaleDimensions = New SizeF(10.0F, 25.0F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1055, 571)
            Controls.Add(tlpMain)
            Name = "FrmLab"
            Text = "Medika — Laboratorium"
            tlpMain.ResumeLayout(False)
            tlpKiri.ResumeLayout(False)
            pnlFilter.ResumeLayout(False)
            tlpFilter.ResumeLayout(False)
            tlpFilterInputs.ResumeLayout(False)
            tlpFilterInputs.PerformLayout()
            flpFilterAksi.ResumeLayout(False)
            pnlGrid.ResumeLayout(False)
            CType(dgvOrderLab, ComponentModel.ISupportInitialize).EndInit()
            pnlDetail.ResumeLayout(False)
            pnlDetail.PerformLayout()
            tlpDetail.ResumeLayout(False)
            tlpDetail.PerformLayout()
            tlpAksiUtama.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpMain As TableLayoutPanel
        Friend WithEvents tlpKiri As TableLayoutPanel
        Friend WithEvents pnlFilter As RoundedPanel
        Friend WithEvents tlpFilter As TableLayoutPanel
        Friend WithEvents tlpFilterInputs As TableLayoutPanel
        Friend WithEvents lblDari As Label
        Friend WithEvents dtpDari As DateTimePicker
        Friend WithEvents lblSampai As Label
        Friend WithEvents dtpSampai As DateTimePicker
        Friend WithEvents lblFilterStatus As Label
        Friend WithEvents cmbFilterStatus As ComboBox
        Friend WithEvents lblCari As Label
        Friend WithEvents txtCari As TextBox
        Friend WithEvents flpFilterAksi As FlowLayoutPanel
        Friend WithEvents btnTerapkan As Guna2Button
        Friend WithEvents btnReset As Guna2Button
        Friend WithEvents btnMasterJenisLab As Guna2Button
        Friend WithEvents pnlGrid As RoundedPanel
        Friend WithEvents dgvOrderLab As DataGridView
        Friend WithEvents colIdOrder As DataGridViewTextBoxColumn
        Friend WithEvents colIdKunjungan As DataGridViewTextBoxColumn
        Friend WithEvents colTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colNoAntrean As DataGridViewTextBoxColumn
        Friend WithEvents colNoRm As DataGridViewTextBoxColumn
        Friend WithEvents colPasien As DataGridViewTextBoxColumn
        Friend WithEvents colPoli As DataGridViewTextBoxColumn
        Friend WithEvents colPemeriksaan As DataGridViewTextBoxColumn
        Friend WithEvents colStatus As DataGridViewTextBoxColumn
        Friend WithEvents colHasil As DataGridViewTextBoxColumn
        Friend WithEvents colRujukan As DataGridViewTextBoxColumn
        Friend WithEvents colSatuan As DataGridViewTextBoxColumn
        Friend WithEvents colKeterangan As DataGridViewTextBoxColumn
        Friend WithEvents colTarif As DataGridViewTextBoxColumn
        Friend WithEvents pnlDetail As RoundedPanel
        Friend WithEvents tlpDetail As TableLayoutPanel
        Friend WithEvents lblJudulDetail As Label
        Friend WithEvents lblInfoOrder As Label
        Friend WithEvents lblInfoPasien As Label
        Friend WithEvents lblInfoPemeriksaan As Label
        Friend WithEvents lblInfoRujukan As Label
        Friend WithEvents lblInfoTarif As Label
        Friend WithEvents lblHasilNilai As Label
        Friend WithEvents txtHasilNilai As TextBox
        Friend WithEvents lblKeteranganHasil As Label
        Friend WithEvents txtKeteranganHasil As TextBox
        Friend WithEvents tlpAksiUtama As TableLayoutPanel
        Friend WithEvents btnProses As Guna2Button
        Friend WithEvents btnSelesaikan As Guna2Button
        Friend WithEvents btnBatal As Guna2Button
        Friend WithEvents btnCetakPdf As Guna2Button
        Friend WithEvents dlgSimpanPdf As SaveFileDialog
    End Class
End Namespace
