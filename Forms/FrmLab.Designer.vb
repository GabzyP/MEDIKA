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
            SuspendLayout()

            ' tlpMain
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 368.0F))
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

            tlpFilter.ColumnCount = 1
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFilter.Controls.Add(tlpFilterInputs, 0, 0)
            tlpFilter.Controls.Add(flpFilterAksi, 0, 1)
            tlpFilter.Dock = DockStyle.Fill
            tlpFilter.Margin = New Padding(0)
            tlpFilter.Name = "tlpFilter"
            tlpFilter.RowCount = 2
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

            tlpFilterInputs.ColumnCount = 8
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 126.0F))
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

            lblDari.Anchor = AnchorStyles.Left
            lblDari.AutoSize = True
            lblDari.BackColor = Color.Transparent
            lblDari.Margin = New Padding(0, 0, 6, 0)
            lblDari.Name = "lblDari"
            lblDari.Text = "Dari"

            dtpDari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            dtpDari.Format = DateTimePickerFormat.Short
            dtpDari.Margin = New Padding(0, 3, 10, 3)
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
            dtpSampai.Margin = New Padding(0, 3, 10, 3)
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
            cmbFilterStatus.Margin = New Padding(0, 3, 10, 3)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.TabIndex = 2

            lblCari.Anchor = AnchorStyles.Left
            lblCari.AutoSize = True
            lblCari.BackColor = Color.Transparent
            lblCari.Margin = New Padding(0, 0, 6, 0)
            lblCari.Name = "lblCari"
            lblCari.Text = "Cari"

            txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            txtCari.Margin = New Padding(0, 3, 0, 3)
            txtCari.Name = "txtCari"
            txtCari.PlaceholderText = "Pasien / No. RM / pemeriksaan..."
            txtCari.TabIndex = 3

            flpFilterAksi.Controls.Add(btnTerapkan)
            flpFilterAksi.Controls.Add(btnReset)
            flpFilterAksi.Controls.Add(btnMasterJenisLab)
            flpFilterAksi.Dock = DockStyle.Fill
            flpFilterAksi.FlowDirection = FlowDirection.LeftToRight
            flpFilterAksi.Margin = New Padding(0, 4, 0, 0)
            flpFilterAksi.Name = "flpFilterAksi"
            flpFilterAksi.WrapContents = False

            btnTerapkan.Margin = New Padding(0, 0, 8, 0)
            btnTerapkan.Name = "btnTerapkan"
            btnTerapkan.Size = New Size(106, 32)
            btnTerapkan.TabIndex = 0
            btnTerapkan.Text = "Terapkan"

            btnReset.Margin = New Padding(0, 0, 12, 0)
            btnReset.Name = "btnReset"
            btnReset.Size = New Size(90, 32)
            btnReset.TabIndex = 1
            btnReset.Text = "Reset"

            btnMasterJenisLab.Margin = New Padding(0)
            btnMasterJenisLab.Name = "btnMasterJenisLab"
            btnMasterJenisLab.Size = New Size(168, 32)
            btnMasterJenisLab.TabIndex = 2
            btnMasterJenisLab.Text = "Master Jenis Lab"

            ' pnlGrid
            pnlGrid.Controls.Add(dgvOrderLab)
            pnlGrid.Dock = DockStyle.Fill
            pnlGrid.Margin = New Padding(0)
            pnlGrid.Name = "pnlGrid"
            pnlGrid.Padding = New Padding(12)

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
            colIdOrder.Visible = False
            colIdKunjungan.DataPropertyName = "id_kunjungan"
            colIdKunjungan.Name = "colIdKunjungan"
            colIdKunjungan.Visible = False
            colTanggal.DataPropertyName = "tgl_tampil"
            colTanggal.FillWeight = 75.0F
            colTanggal.HeaderText = "Tanggal"
            colTanggal.Name = "colTanggal"
            colNoAntrean.DataPropertyName = "no_antrean"
            colNoAntrean.FillWeight = 70.0F
            colNoAntrean.HeaderText = "Antrean"
            colNoAntrean.Name = "colNoAntrean"
            colNoRm.DataPropertyName = "no_rm"
            colNoRm.FillWeight = 85.0F
            colNoRm.HeaderText = "No. RM"
            colNoRm.Name = "colNoRm"
            colPasien.DataPropertyName = "nama_pasien"
            colPasien.FillWeight = 115.0F
            colPasien.HeaderText = "Pasien"
            colPasien.Name = "colPasien"
            colPoli.DataPropertyName = "poli_tujuan"
            colPoli.FillWeight = 75.0F
            colPoli.HeaderText = "Poli"
            colPoli.Name = "colPoli"
            colPemeriksaan.DataPropertyName = "nama_pemeriksaan"
            colPemeriksaan.FillWeight = 120.0F
            colPemeriksaan.HeaderText = "Pemeriksaan"
            colPemeriksaan.Name = "colPemeriksaan"
            colStatus.DataPropertyName = "status_lab"
            colStatus.FillWeight = 75.0F
            colStatus.HeaderText = "Status"
            colStatus.Name = "colStatus"
            colHasil.DataPropertyName = "hasil_nilai"
            colHasil.FillWeight = 80.0F
            colHasil.HeaderText = "Hasil"
            colHasil.Name = "colHasil"
            colRujukan.DataPropertyName = "nilai_rujukan"
            colRujukan.Name = "colRujukan"
            colRujukan.Visible = False
            colSatuan.DataPropertyName = "satuan"
            colSatuan.Name = "colSatuan"
            colSatuan.Visible = False
            colKeterangan.DataPropertyName = "keterangan_hasil"
            colKeterangan.Name = "colKeterangan"
            colKeterangan.Visible = False
            colTarif.DataPropertyName = "tarif_saat_order"
            colTarif.FillWeight = 80.0F
            colTarif.HeaderText = "Tarif"
            colTarif.Name = "colTarif"

            ' pnlDetail
            pnlDetail.AutoScroll = True
            pnlDetail.Controls.Add(btnCetakPdf)
            pnlDetail.Controls.Add(btnBatal)
            pnlDetail.Controls.Add(btnSelesaikan)
            pnlDetail.Controls.Add(btnProses)
            pnlDetail.Controls.Add(txtKeteranganHasil)
            pnlDetail.Controls.Add(lblKeteranganHasil)
            pnlDetail.Controls.Add(txtHasilNilai)
            pnlDetail.Controls.Add(lblHasilNilai)
            pnlDetail.Controls.Add(lblInfoTarif)
            pnlDetail.Controls.Add(lblInfoRujukan)
            pnlDetail.Controls.Add(lblInfoPemeriksaan)
            pnlDetail.Controls.Add(lblInfoPasien)
            pnlDetail.Controls.Add(lblInfoOrder)
            pnlDetail.Controls.Add(lblJudulDetail)
            pnlDetail.Dock = DockStyle.Fill
            pnlDetail.Margin = New Padding(0)
            pnlDetail.Name = "pnlDetail"
            pnlDetail.TabIndex = 1

            lblJudulDetail.AutoSize = True
            lblJudulDetail.BackColor = Color.Transparent
            lblJudulDetail.Location = New Point(18, 16)
            lblJudulDetail.Name = "lblJudulDetail"
            lblJudulDetail.Text = "Input Hasil Laboratorium"

            lblInfoOrder.AutoSize = False
            lblInfoOrder.BackColor = Color.Transparent
            lblInfoOrder.Location = New Point(18, 50)
            lblInfoOrder.Name = "lblInfoOrder"
            lblInfoOrder.Size = New Size(328, 20)
            lblInfoOrder.Text = "Pilih order lab pada tabel."

            lblInfoPasien.AutoSize = False
            lblInfoPasien.BackColor = Color.Transparent
            lblInfoPasien.Location = New Point(18, 74)
            lblInfoPasien.Name = "lblInfoPasien"
            lblInfoPasien.Size = New Size(328, 22)
            lblInfoPasien.Text = "Pasien: -"

            lblInfoPemeriksaan.AutoSize = False
            lblInfoPemeriksaan.BackColor = Color.Transparent
            lblInfoPemeriksaan.Location = New Point(18, 98)
            lblInfoPemeriksaan.Name = "lblInfoPemeriksaan"
            lblInfoPemeriksaan.Size = New Size(328, 22)
            lblInfoPemeriksaan.Text = "Pemeriksaan: -"

            lblInfoRujukan.AutoSize = False
            lblInfoRujukan.BackColor = Color.Transparent
            lblInfoRujukan.Location = New Point(18, 122)
            lblInfoRujukan.Name = "lblInfoRujukan"
            lblInfoRujukan.Size = New Size(328, 20)
            lblInfoRujukan.Text = "Nilai Rujukan: -"

            lblInfoTarif.AutoSize = False
            lblInfoTarif.BackColor = Color.Transparent
            lblInfoTarif.Location = New Point(18, 144)
            lblInfoTarif.Name = "lblInfoTarif"
            lblInfoTarif.Size = New Size(328, 20)
            lblInfoTarif.Text = "Tarif: Rp0"

            lblHasilNilai.AutoSize = True
            lblHasilNilai.BackColor = Color.Transparent
            lblHasilNilai.Location = New Point(18, 182)
            lblHasilNilai.Name = "lblHasilNilai"
            lblHasilNilai.Text = "Hasil Nilai"

            txtHasilNilai.Location = New Point(18, 204)
            txtHasilNilai.MaxLength = 100
            txtHasilNilai.Name = "txtHasilNilai"
            txtHasilNilai.PlaceholderText = "Contoh: 13.5 atau Negatif"
            txtHasilNilai.Size = New Size(328, 25)
            txtHasilNilai.TabIndex = 0

            lblKeteranganHasil.AutoSize = True
            lblKeteranganHasil.BackColor = Color.Transparent
            lblKeteranganHasil.Location = New Point(18, 242)
            lblKeteranganHasil.Name = "lblKeteranganHasil"
            lblKeteranganHasil.Text = "Keterangan / Interpretasi"

            txtKeteranganHasil.Location = New Point(18, 264)
            txtKeteranganHasil.MaxLength = 300
            txtKeteranganHasil.Multiline = True
            txtKeteranganHasil.Name = "txtKeteranganHasil"
            txtKeteranganHasil.PlaceholderText = "Contoh: Dalam batas normal"
            txtKeteranganHasil.Size = New Size(328, 86)
            txtKeteranganHasil.TabIndex = 1

            btnProses.Enabled = False
            btnProses.Location = New Point(18, 368)
            btnProses.Name = "btnProses"
            btnProses.Size = New Size(158, 36)
            btnProses.TabIndex = 2
            btnProses.Text = "Proses"

            btnSelesaikan.Enabled = False
            btnSelesaikan.Location = New Point(188, 368)
            btnSelesaikan.Name = "btnSelesaikan"
            btnSelesaikan.Size = New Size(158, 36)
            btnSelesaikan.TabIndex = 3
            btnSelesaikan.Text = "Selesaikan"

            btnBatal.Enabled = False
            btnBatal.Location = New Point(18, 414)
            btnBatal.Name = "btnBatal"
            btnBatal.Size = New Size(328, 36)
            btnBatal.TabIndex = 4
            btnBatal.Text = "Batalkan Order"

            btnCetakPdf.Enabled = False
            btnCetakPdf.Location = New Point(18, 460)
            btnCetakPdf.Name = "btnCetakPdf"
            btnCetakPdf.Size = New Size(328, 36)
            btnCetakPdf.TabIndex = 5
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
        Friend WithEvents btnProses As Guna2Button
        Friend WithEvents btnSelesaikan As Guna2Button
        Friend WithEvents btnBatal As Guna2Button
        Friend WithEvents btnCetakPdf As Guna2Button
        Friend WithEvents dlgSimpanPdf As SaveFileDialog
    End Class
End Namespace
