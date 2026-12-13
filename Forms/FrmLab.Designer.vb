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

            ' tlpMain
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 380.0F))
            tlpMain.Controls.Add(tlpKiri, 0, 0)
            tlpMain.Controls.Add(pnlDetail, 1, 0)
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
            tlpKiri.Controls.Add(pnlFilter, 0, 0)
            tlpKiri.Controls.Add(pnlGrid, 0, 1)
            tlpKiri.Dock = DockStyle.Fill
            tlpKiri.Margin = New Padding(0, 0, 16, 0)
            tlpKiri.Name = "tlpKiri"
            tlpKiri.RowCount = 2
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 114.0F))
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpKiri.TabIndex = 0

            ' pnlFilter
            pnlFilter.Controls.Add(tlpFilter)
            pnlFilter.Dock = DockStyle.Fill
            pnlFilter.Margin = New Padding(0, 0, 0, 12)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.Padding = New Padding(12, 10, 12, 10)
            pnlFilter.TabIndex = 0

            ' tlpFilter
            tlpFilter.ColumnCount = 1
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFilter.Controls.Add(tlpFilterInputs, 0, 0)
            tlpFilter.Controls.Add(flpFilterAksi, 0, 1)
            tlpFilter.Dock = DockStyle.Fill
            tlpFilter.Margin = New Padding(0)
            tlpFilter.Name = "tlpFilter"
            tlpFilter.RowCount = 2
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 48.0F))
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 52.0F))
            tlpFilter.TabIndex = 0

            ' tlpFilterInputs
            tlpFilterInputs.ColumnCount = 8
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 128.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 128.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 132.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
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
            tlpFilterInputs.Margin = New Padding(0)
            tlpFilterInputs.Name = "tlpFilterInputs"
            tlpFilterInputs.RowCount = 1
            tlpFilterInputs.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpFilterInputs.TabIndex = 0

            lblDari.Anchor = AnchorStyles.Left
            lblDari.AutoSize = True
            lblDari.BackColor = Color.Transparent
            lblDari.Margin = New Padding(0, 0, 6, 0)
            lblDari.Name = "lblDari"
            lblDari.Text = "Dari"

            dtpDari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            dtpDari.Format = DateTimePickerFormat.Short
            dtpDari.Margin = New Padding(0, 2, 10, 2)
            dtpDari.Name = "dtpDari"
            dtpDari.TabIndex = 0

            lblSampai.Anchor = AnchorStyles.Left
            lblSampai.AutoSize = True
            lblSampai.BackColor = Color.Transparent
            lblSampai.Margin = New Padding(0, 0, 6, 0)
            lblSampai.Name = "lblSampai"
            lblSampai.Text = "Sampai"

            dtpSampai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            dtpSampai.Format = DateTimePickerFormat.Short
            dtpSampai.Margin = New Padding(0, 2, 10, 2)
            dtpSampai.Name = "dtpSampai"
            dtpSampai.TabIndex = 1

            lblFilterStatus.Anchor = AnchorStyles.Left
            lblFilterStatus.AutoSize = True
            lblFilterStatus.BackColor = Color.Transparent
            lblFilterStatus.Margin = New Padding(0, 0, 6, 0)
            lblFilterStatus.Name = "lblFilterStatus"
            lblFilterStatus.Text = "Status"

            cmbFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Diproses", "Selesai", "Batal"})
            cmbFilterStatus.Margin = New Padding(0, 2, 10, 2)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.TabIndex = 2

            lblCari.Anchor = AnchorStyles.Left
            lblCari.AutoSize = True
            lblCari.BackColor = Color.Transparent
            lblCari.Margin = New Padding(0, 0, 6, 0)
            lblCari.Name = "lblCari"
            lblCari.Text = "Cari"

            txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            txtCari.Margin = New Padding(0, 2, 0, 2)
            txtCari.Name = "txtCari"
            txtCari.PlaceholderText = "Pasien / No. RM / pemeriksaan..."
            txtCari.TabIndex = 3

            ' flpFilterAksi
            flpFilterAksi.Controls.Add(btnTerapkan)
            flpFilterAksi.Controls.Add(btnReset)
            flpFilterAksi.Controls.Add(btnMasterJenisLab)
            flpFilterAksi.Dock = DockStyle.Fill
            flpFilterAksi.Margin = New Padding(0, 6, 0, 0)
            flpFilterAksi.Name = "flpFilterAksi"
            flpFilterAksi.TabIndex = 1
            flpFilterAksi.WrapContents = False

            btnTerapkan.Margin = New Padding(0, 0, 8, 0)
            btnTerapkan.Name = "btnTerapkan"
            btnTerapkan.Size = New Size(116, 34)
            btnTerapkan.TabIndex = 0
            btnTerapkan.Text = "Terapkan"

            btnReset.Margin = New Padding(0, 0, 12, 0)
            btnReset.Name = "btnReset"
            btnReset.Size = New Size(96, 34)
            btnReset.TabIndex = 1
            btnReset.Text = "Reset"

            btnMasterJenisLab.Margin = New Padding(0)
            btnMasterJenisLab.Name = "btnMasterJenisLab"
            btnMasterJenisLab.Size = New Size(184, 34)
            btnMasterJenisLab.TabIndex = 2
            btnMasterJenisLab.Text = "Master Jenis Lab"

            ' pnlGrid
            pnlGrid.Controls.Add(dgvOrderLab)
            pnlGrid.Dock = DockStyle.Fill
            pnlGrid.Margin = New Padding(0)
            pnlGrid.Name = "pnlGrid"
            pnlGrid.Padding = New Padding(12)
            pnlGrid.TabIndex = 1

            ' dgvOrderLab
            dgvOrderLab.AllowUserToAddRows = False
            dgvOrderLab.AllowUserToDeleteRows = False
            dgvOrderLab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvOrderLab.Columns.AddRange(New DataGridViewColumn() {colIdOrder, colIdKunjungan, colTanggal, colNoAntrean, colNoRm, colPasien, colPoli, colPemeriksaan, colStatus, colHasil, colRujukan, colSatuan, colKeterangan, colTarif})
            dgvOrderLab.Dock = DockStyle.Fill
            dgvOrderLab.Name = "dgvOrderLab"
            dgvOrderLab.ReadOnly = True
            dgvOrderLab.RowHeadersVisible = False
            dgvOrderLab.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvOrderLab.TabIndex = 0

            colIdOrder.DataPropertyName = "id_order_lab"
            colIdOrder.Name = "colIdOrder"
            colIdOrder.ReadOnly = True
            colIdOrder.Visible = False
            colIdKunjungan.DataPropertyName = "id_kunjungan"
            colIdKunjungan.Name = "colIdKunjungan"
            colIdKunjungan.ReadOnly = True
            colIdKunjungan.Visible = False
            colTanggal.DataPropertyName = "tgl_tampil"
            colTanggal.FillWeight = 75.0F
            colTanggal.HeaderText = "Tanggal"
            colTanggal.Name = "colTanggal"
            colTanggal.ReadOnly = True
            colNoAntrean.DataPropertyName = "no_antrean"
            colNoAntrean.FillWeight = 70.0F
            colNoAntrean.HeaderText = "Antrean"
            colNoAntrean.Name = "colNoAntrean"
            colNoAntrean.ReadOnly = True
            colNoRm.DataPropertyName = "no_rm"
            colNoRm.FillWeight = 85.0F
            colNoRm.HeaderText = "No. RM"
            colNoRm.Name = "colNoRm"
            colNoRm.ReadOnly = True
            colPasien.DataPropertyName = "nama_pasien"
            colPasien.FillWeight = 115.0F
            colPasien.HeaderText = "Pasien"
            colPasien.Name = "colPasien"
            colPasien.ReadOnly = True
            colPoli.DataPropertyName = "poli_tujuan"
            colPoli.FillWeight = 75.0F
            colPoli.HeaderText = "Poli"
            colPoli.Name = "colPoli"
            colPoli.ReadOnly = True
            colPemeriksaan.DataPropertyName = "nama_pemeriksaan"
            colPemeriksaan.FillWeight = 120.0F
            colPemeriksaan.HeaderText = "Pemeriksaan"
            colPemeriksaan.Name = "colPemeriksaan"
            colPemeriksaan.ReadOnly = True
            colStatus.DataPropertyName = "status_lab"
            colStatus.FillWeight = 75.0F
            colStatus.HeaderText = "Status"
            colStatus.Name = "colStatus"
            colStatus.ReadOnly = True
            colHasil.DataPropertyName = "hasil_nilai"
            colHasil.FillWeight = 80.0F
            colHasil.HeaderText = "Hasil"
            colHasil.Name = "colHasil"
            colHasil.ReadOnly = True
            colRujukan.DataPropertyName = "nilai_rujukan"
            colRujukan.Name = "colRujukan"
            colRujukan.ReadOnly = True
            colRujukan.Visible = False
            colSatuan.DataPropertyName = "satuan"
            colSatuan.Name = "colSatuan"
            colSatuan.ReadOnly = True
            colSatuan.Visible = False
            colKeterangan.DataPropertyName = "keterangan_hasil"
            colKeterangan.Name = "colKeterangan"
            colKeterangan.ReadOnly = True
            colKeterangan.Visible = False
            colTarif.DataPropertyName = "tarif_saat_order"
            colTarif.FillWeight = 80.0F
            colTarif.HeaderText = "Tarif"
            colTarif.Name = "colTarif"
            colTarif.ReadOnly = True

            ' pnlDetail
            pnlDetail.AutoScroll = True
            pnlDetail.Controls.Add(tlpDetail)
            pnlDetail.Dock = DockStyle.Fill
            pnlDetail.Margin = New Padding(0)
            pnlDetail.Name = "pnlDetail"
            pnlDetail.Padding = New Padding(16, 14, 16, 16)
            pnlDetail.TabIndex = 1

            ' tlpDetail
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
            tlpDetail.Margin = New Padding(0)
            tlpDetail.Name = "tlpDetail"
            tlpDetail.RowCount = 13
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpDetail.TabIndex = 0

            lblJudulDetail.AutoSize = True
            lblJudulDetail.BackColor = Color.Transparent
            lblJudulDetail.Margin = New Padding(0, 0, 0, 12)
            lblJudulDetail.Name = "lblJudulDetail"
            lblJudulDetail.TabIndex = 0
            lblJudulDetail.Text = "Input Hasil Laboratorium"

            lblInfoOrder.AutoSize = True
            lblInfoOrder.BackColor = Color.Transparent
            lblInfoOrder.Dock = DockStyle.Top
            lblInfoOrder.Margin = New Padding(0, 0, 0, 6)
            lblInfoOrder.Name = "lblInfoOrder"
            lblInfoOrder.TabIndex = 1
            lblInfoOrder.Text = "Pilih order lab pada tabel."

            lblInfoPasien.AutoSize = True
            lblInfoPasien.BackColor = Color.Transparent
            lblInfoPasien.Dock = DockStyle.Top
            lblInfoPasien.Margin = New Padding(0, 0, 0, 6)
            lblInfoPasien.Name = "lblInfoPasien"
            lblInfoPasien.TabIndex = 2
            lblInfoPasien.Text = "Pasien: -"

            lblInfoPemeriksaan.AutoSize = True
            lblInfoPemeriksaan.BackColor = Color.Transparent
            lblInfoPemeriksaan.Dock = DockStyle.Top
            lblInfoPemeriksaan.Margin = New Padding(0, 0, 0, 6)
            lblInfoPemeriksaan.Name = "lblInfoPemeriksaan"
            lblInfoPemeriksaan.TabIndex = 3
            lblInfoPemeriksaan.Text = "Pemeriksaan: -"

            lblInfoRujukan.AutoSize = True
            lblInfoRujukan.BackColor = Color.Transparent
            lblInfoRujukan.Dock = DockStyle.Top
            lblInfoRujukan.Margin = New Padding(0, 0, 0, 6)
            lblInfoRujukan.Name = "lblInfoRujukan"
            lblInfoRujukan.TabIndex = 4
            lblInfoRujukan.Text = "Nilai Rujukan: -"

            lblInfoTarif.AutoSize = True
            lblInfoTarif.BackColor = Color.Transparent
            lblInfoTarif.Dock = DockStyle.Top
            lblInfoTarif.Margin = New Padding(0, 0, 0, 16)
            lblInfoTarif.Name = "lblInfoTarif"
            lblInfoTarif.TabIndex = 5
            lblInfoTarif.Text = "Tarif: Rp0"

            lblHasilNilai.AutoSize = True
            lblHasilNilai.BackColor = Color.Transparent
            lblHasilNilai.Margin = New Padding(0, 0, 0, 5)
            lblHasilNilai.Name = "lblHasilNilai"
            lblHasilNilai.TabIndex = 6
            lblHasilNilai.Text = "Hasil Nilai"

            txtHasilNilai.Dock = DockStyle.Top
            txtHasilNilai.Margin = New Padding(0, 0, 0, 12)
            txtHasilNilai.MaxLength = 100
            txtHasilNilai.Name = "txtHasilNilai"
            txtHasilNilai.PlaceholderText = "Contoh: 13.5 atau Negatif"
            txtHasilNilai.TabIndex = 7

            lblKeteranganHasil.AutoSize = True
            lblKeteranganHasil.BackColor = Color.Transparent
            lblKeteranganHasil.Margin = New Padding(0, 0, 0, 5)
            lblKeteranganHasil.Name = "lblKeteranganHasil"
            lblKeteranganHasil.TabIndex = 8
            lblKeteranganHasil.Text = "Keterangan / Interpretasi"

            txtKeteranganHasil.Dock = DockStyle.Top
            txtKeteranganHasil.Margin = New Padding(0, 0, 0, 16)
            txtKeteranganHasil.MaxLength = 300
            txtKeteranganHasil.Multiline = True
            txtKeteranganHasil.Name = "txtKeteranganHasil"
            txtKeteranganHasil.PlaceholderText = "Contoh: Dalam batas normal"
            txtKeteranganHasil.Size = New Size(344, 96)
            txtKeteranganHasil.TabIndex = 9

            ' tlpAksiUtama
            tlpAksiUtama.AutoSize = True
            tlpAksiUtama.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpAksiUtama.BackColor = Color.Transparent
            tlpAksiUtama.ColumnCount = 2
            tlpAksiUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpAksiUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpAksiUtama.Controls.Add(btnProses, 0, 0)
            tlpAksiUtama.Controls.Add(btnSelesaikan, 1, 0)
            tlpAksiUtama.Dock = DockStyle.Top
            tlpAksiUtama.Margin = New Padding(0, 0, 0, 8)
            tlpAksiUtama.Name = "tlpAksiUtama"
            tlpAksiUtama.RowCount = 1
            tlpAksiUtama.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tlpAksiUtama.TabIndex = 10

            btnProses.Dock = DockStyle.Top
            btnProses.Enabled = False
            btnProses.Margin = New Padding(0, 0, 6, 0)
            btnProses.Name = "btnProses"
            btnProses.Size = New Size(164, 36)
            btnProses.TabIndex = 0
            btnProses.Text = "Proses"

            btnSelesaikan.Dock = DockStyle.Top
            btnSelesaikan.Enabled = False
            btnSelesaikan.Margin = New Padding(6, 0, 0, 0)
            btnSelesaikan.Name = "btnSelesaikan"
            btnSelesaikan.Size = New Size(164, 36)
            btnSelesaikan.TabIndex = 1
            btnSelesaikan.Text = "Selesaikan"

            btnBatal.Dock = DockStyle.Top
            btnBatal.Enabled = False
            btnBatal.Margin = New Padding(0, 0, 0, 8)
            btnBatal.Name = "btnBatal"
            btnBatal.Size = New Size(344, 36)
            btnBatal.TabIndex = 11
            btnBatal.Text = "Batalkan Order"

            btnCetakPdf.Dock = DockStyle.Top
            btnCetakPdf.Enabled = False
            btnCetakPdf.Margin = New Padding(0, 0, 0, 6)
            btnCetakPdf.Name = "btnCetakPdf"
            btnCetakPdf.Size = New Size(344, 36)
            btnCetakPdf.TabIndex = 12
            btnCetakPdf.Text = "Cetak Hasil Lab (PDF)"

            dlgSimpanPdf.Filter = "PDF (*.pdf)|*.pdf"
            dlgSimpanPdf.Title = "Simpan Laporan Hasil Laboratorium"

            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1160, 640)
            Controls.Add(tlpMain)
            Font = New Font("Segoe UI", 10.0F)
            Name = "FrmLab"
            Text = "Medika — Laboratorium"

            tlpAksiUtama.ResumeLayout(False)
            tlpDetail.ResumeLayout(False)
            tlpDetail.PerformLayout()
            pnlDetail.ResumeLayout(False)
            pnlDetail.PerformLayout()
            CType(dgvOrderLab, ComponentModel.ISupportInitialize).EndInit()
            pnlGrid.ResumeLayout(False)
            flpFilterAksi.ResumeLayout(False)
            tlpFilterInputs.ResumeLayout(False)
            tlpFilterInputs.PerformLayout()
            tlpFilter.ResumeLayout(False)
            pnlFilter.ResumeLayout(False)
            tlpKiri.ResumeLayout(False)
            tlpMain.ResumeLayout(False)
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
