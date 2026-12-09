Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmApotek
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
        lblDari = New Label()
        dtpDari = New DateTimePicker()
        lblSampai = New Label()
        dtpSampai = New DateTimePicker()
        lblFilterStatus = New Label()
        cmbFilterStatus = New ComboBox()
        btnTerapkanFilter = New Guna2Button()
        btnResetFilter = New Guna2Button()
        btnEksporApotekCsv = New Guna2Button()
        btnCetakApotekPdf = New Guna2Button()
        pnlAntreanResep = New RoundedPanel()
        tlpAntrean = New TableLayoutPanel()
        lblJudulAntreanResep = New Label()
        pnlAntreanBody = New Panel()
        pnlAntreanKosong = New TableLayoutPanel()
        picEmptyApotek = New PictureBox()
        lblAntreanKosong = New Label()
        flpAntreanResep = New FlowLayoutPanel()
        pnlGridResep = New RoundedPanel()
        tlpRiwayat = New TableLayoutPanel()
        lblJudulRiwayat = New Label()
        dgvResep = New DataGridView()
        colIdResep = New DataGridViewTextBoxColumn()
        colTglResep = New DataGridViewTextBoxColumn()
        colTglIso = New DataGridViewTextBoxColumn()
        colNoAntrean = New DataGridViewTextBoxColumn()
        colNamaPasien = New DataGridViewTextBoxColumn()
        colPoli = New DataGridViewTextBoxColumn()
        colStatusResep = New DataGridViewTextBoxColumn()
        colTotalHarga = New DataGridViewTextBoxColumn()
        pnlDetail = New RoundedPanel()
        tlpDetail = New TableLayoutPanel()
        lblJudulDetail = New Label()
        lblInfoResep = New Label()
        dgvDetailResep = New DataGridView()
        colDetailObat = New DataGridViewTextBoxColumn()
        colDetailJumlah = New DataGridViewTextBoxColumn()
        colDetailHarga = New DataGridViewTextBoxColumn()
        colDetailSubtotal = New DataGridViewTextBoxColumn()
        colDetailStok = New DataGridViewTextBoxColumn()
        lblTotalResep = New Label()
        tlpAksi = New TableLayoutPanel()
        btnSiapkan = New Guna2Button()
        btnSelesaikan = New Guna2Button()
        btnBatalResep = New Guna2Button()
        btnCetakStrukObat = New Guna2Button()
        dlgSimpanStrukObat = New SaveFileDialog()
        dlgSimpanCsv = New SaveFileDialog()
        dlgSimpanPdf = New SaveFileDialog()
        tlpMain.SuspendLayout()
        tlpKiri.SuspendLayout()
        pnlFilter.SuspendLayout()
        pnlAntreanResep.SuspendLayout()
        tlpAntrean.SuspendLayout()
        pnlAntreanBody.SuspendLayout()
        pnlAntreanKosong.SuspendLayout()
        CType(picEmptyApotek, ComponentModel.ISupportInitialize).BeginInit()
        pnlGridResep.SuspendLayout()
        tlpRiwayat.SuspendLayout()
        pnlDetail.SuspendLayout()
        tlpDetail.SuspendLayout()
        tlpAksi.SuspendLayout()
        CType(dgvResep, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvDetailResep, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        ' tlpMain
        tlpMain.ColumnCount = 2
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 416.0F))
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
        tlpKiri.Controls.Add(pnlAntreanResep, 0, 1)
        tlpKiri.Controls.Add(pnlGridResep, 0, 2)
        tlpKiri.Dock = DockStyle.Fill
        tlpKiri.Margin = New Padding(0, 0, 16, 0)
        tlpKiri.Name = "tlpKiri"
        tlpKiri.RowCount = 3
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 100.0F))
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 238.0F))
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKiri.Size = New Size(728, 640)
        tlpKiri.TabIndex = 0

        ' pnlFilter
        pnlFilter.Controls.Add(btnCetakApotekPdf)
        pnlFilter.Controls.Add(btnEksporApotekCsv)
        pnlFilter.Controls.Add(btnResetFilter)
        pnlFilter.Controls.Add(btnTerapkanFilter)
        pnlFilter.Controls.Add(cmbFilterStatus)
        pnlFilter.Controls.Add(lblFilterStatus)
        pnlFilter.Controls.Add(dtpSampai)
        pnlFilter.Controls.Add(lblSampai)
        pnlFilter.Controls.Add(dtpDari)
        pnlFilter.Controls.Add(lblDari)
        pnlFilter.Dock = DockStyle.Fill
        pnlFilter.Margin = New Padding(0, 0, 0, 12)
        pnlFilter.Name = "pnlFilter"
        pnlFilter.Size = New Size(728, 88)
        pnlFilter.TabIndex = 0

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
        dtpDari.Size = New Size(125, 25)
        dtpDari.TabIndex = 1

        lblSampai.AutoSize = True
        lblSampai.BackColor = Color.Transparent
        lblSampai.Location = New Point(190, 14)
        lblSampai.Name = "lblSampai"
        lblSampai.Size = New Size(47, 19)
        lblSampai.TabIndex = 2
        lblSampai.Text = "Sampai"

        dtpSampai.Format = DateTimePickerFormat.Short
        dtpSampai.Location = New Point(246, 11)
        dtpSampai.Name = "dtpSampai"
        dtpSampai.Size = New Size(125, 25)
        dtpSampai.TabIndex = 3

        lblFilterStatus.AutoSize = True
        lblFilterStatus.BackColor = Color.Transparent
        lblFilterStatus.Location = New Point(386, 14)
        lblFilterStatus.Name = "lblFilterStatus"
        lblFilterStatus.Size = New Size(45, 19)
        lblFilterStatus.TabIndex = 4
        lblFilterStatus.Text = "Status"

        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Disiapkan", "Selesai", "Batal"})
        cmbFilterStatus.Location = New Point(440, 11)
        cmbFilterStatus.Name = "cmbFilterStatus"
        cmbFilterStatus.Size = New Size(150, 25)
        cmbFilterStatus.TabIndex = 5

        btnTerapkanFilter.Location = New Point(14, 46)
        btnTerapkanFilter.Name = "btnTerapkanFilter"
        btnTerapkanFilter.Size = New Size(110, 32)
        btnTerapkanFilter.TabIndex = 6
        btnTerapkanFilter.Text = "Terapkan"

        btnResetFilter.Location = New Point(134, 46)
        btnResetFilter.Name = "btnResetFilter"
        btnResetFilter.Size = New Size(96, 32)
        btnResetFilter.TabIndex = 7
        btnResetFilter.Text = "Reset"

        btnEksporApotekCsv.Location = New Point(240, 46)
        btnEksporApotekCsv.Name = "btnEksporApotekCsv"
        btnEksporApotekCsv.Size = New Size(118, 32)
        btnEksporApotekCsv.TabIndex = 8
        btnEksporApotekCsv.Text = "Ekspor CSV"

        btnCetakApotekPdf.Location = New Point(368, 46)
        btnCetakApotekPdf.Name = "btnCetakApotekPdf"
        btnCetakApotekPdf.Size = New Size(118, 32)
        btnCetakApotekPdf.TabIndex = 9
        btnCetakApotekPdf.Text = "Cetak PDF"

        ' pnlAntreanResep
        pnlAntreanResep.Controls.Add(tlpAntrean)
        pnlAntreanResep.Dock = DockStyle.Fill
        pnlAntreanResep.Margin = New Padding(0, 0, 0, 12)
        pnlAntreanResep.Name = "pnlAntreanResep"
        pnlAntreanResep.Padding = New Padding(12)
        pnlAntreanResep.Size = New Size(728, 226)
        pnlAntreanResep.TabIndex = 1

        ' tlpAntrean
        tlpAntrean.ColumnCount = 1
        tlpAntrean.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpAntrean.Controls.Add(lblJudulAntreanResep, 0, 0)
        tlpAntrean.Controls.Add(pnlAntreanBody, 0, 1)
        tlpAntrean.Dock = DockStyle.Fill
        tlpAntrean.Name = "tlpAntrean"
        tlpAntrean.RowCount = 2
        tlpAntrean.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
        tlpAntrean.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpAntrean.Size = New Size(704, 202)
        tlpAntrean.TabIndex = 0

        lblJudulAntreanResep.AutoSize = True
        lblJudulAntreanResep.BackColor = Color.Transparent
        lblJudulAntreanResep.Dock = DockStyle.Left
        lblJudulAntreanResep.Name = "lblJudulAntreanResep"
        lblJudulAntreanResep.Size = New Size(165, 28)
        lblJudulAntreanResep.TabIndex = 0
        lblJudulAntreanResep.Text = "Antrean Resep Aktif"
        lblJudulAntreanResep.TextAlign = ContentAlignment.MiddleLeft

        pnlAntreanBody.Controls.Add(pnlAntreanKosong)
        pnlAntreanBody.Controls.Add(flpAntreanResep)
        pnlAntreanBody.Dock = DockStyle.Fill
        pnlAntreanBody.Margin = New Padding(0, 4, 0, 0)
        pnlAntreanBody.Name = "pnlAntreanBody"
        pnlAntreanBody.Size = New Size(704, 170)
        pnlAntreanBody.TabIndex = 1

        flpAntreanResep.AutoScroll = True
        flpAntreanResep.Dock = DockStyle.Fill
        flpAntreanResep.FlowDirection = FlowDirection.LeftToRight
        flpAntreanResep.Name = "flpAntreanResep"
        flpAntreanResep.Padding = New Padding(2)
        flpAntreanResep.Size = New Size(704, 170)
        flpAntreanResep.TabIndex = 0
        flpAntreanResep.WrapContents = True

        pnlAntreanKosong.ColumnCount = 1
        pnlAntreanKosong.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pnlAntreanKosong.Controls.Add(picEmptyApotek, 0, 0)
        pnlAntreanKosong.Controls.Add(lblAntreanKosong, 0, 1)
        pnlAntreanKosong.Dock = DockStyle.Fill
        pnlAntreanKosong.Name = "pnlAntreanKosong"
        pnlAntreanKosong.RowCount = 2
        pnlAntreanKosong.RowStyles.Add(New RowStyle(SizeType.Percent, 70.0F))
        pnlAntreanKosong.RowStyles.Add(New RowStyle(SizeType.Percent, 30.0F))
        pnlAntreanKosong.Size = New Size(704, 170)
        pnlAntreanKosong.TabIndex = 1
        pnlAntreanKosong.Visible = False

        picEmptyApotek.Anchor = AnchorStyles.Bottom
        picEmptyApotek.BackColor = Color.Transparent
        picEmptyApotek.Name = "picEmptyApotek"
        picEmptyApotek.Size = New Size(112, 84)
        picEmptyApotek.SizeMode = PictureBoxSizeMode.Zoom
        picEmptyApotek.TabIndex = 0
        picEmptyApotek.TabStop = False

        lblAntreanKosong.BackColor = Color.Transparent
        lblAntreanKosong.Dock = DockStyle.Fill
        lblAntreanKosong.Name = "lblAntreanKosong"
        lblAntreanKosong.Size = New Size(704, 50)
        lblAntreanKosong.TabIndex = 1
        lblAntreanKosong.Text = "Tidak ada resep aktif yang menunggu."
        lblAntreanKosong.TextAlign = ContentAlignment.TopCenter

        ' pnlGridResep (Riwayat)
        pnlGridResep.Controls.Add(tlpRiwayat)
        pnlGridResep.Dock = DockStyle.Fill
        pnlGridResep.Margin = New Padding(0)
        pnlGridResep.Name = "pnlGridResep"
        pnlGridResep.Padding = New Padding(12)
        pnlGridResep.Size = New Size(728, 302)
        pnlGridResep.TabIndex = 2

        tlpRiwayat.ColumnCount = 1
        tlpRiwayat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpRiwayat.Controls.Add(lblJudulRiwayat, 0, 0)
        tlpRiwayat.Controls.Add(dgvResep, 0, 1)
        tlpRiwayat.Dock = DockStyle.Fill
        tlpRiwayat.Name = "tlpRiwayat"
        tlpRiwayat.RowCount = 2
        tlpRiwayat.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
        tlpRiwayat.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpRiwayat.Size = New Size(704, 278)
        tlpRiwayat.TabIndex = 0

        lblJudulRiwayat.AutoSize = True
        lblJudulRiwayat.BackColor = Color.Transparent
        lblJudulRiwayat.Dock = DockStyle.Left
        lblJudulRiwayat.Name = "lblJudulRiwayat"
        lblJudulRiwayat.Size = New Size(112, 28)
        lblJudulRiwayat.TabIndex = 0
        lblJudulRiwayat.Text = "Riwayat Resep"
        lblJudulRiwayat.TextAlign = ContentAlignment.MiddleLeft

        ' dgvResep
        dgvResep.AllowUserToAddRows = False
        dgvResep.AllowUserToDeleteRows = False
        dgvResep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvResep.Columns.AddRange(New DataGridViewColumn() {colIdResep, colTglResep, colTglIso, colNoAntrean, colNamaPasien, colPoli, colStatusResep, colTotalHarga})
        dgvResep.Dock = DockStyle.Fill
        dgvResep.Margin = New Padding(0, 4, 0, 0)
        dgvResep.Name = "dgvResep"
        dgvResep.ReadOnly = True
        dgvResep.RowHeadersVisible = False
        dgvResep.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvResep.Size = New Size(704, 246)
        dgvResep.TabIndex = 1
        colIdResep.DataPropertyName = "id_resep"
        colIdResep.HeaderText = "ID"
        colIdResep.Name = "colIdResep"
        colIdResep.Visible = False
        colTglResep.DataPropertyName = "tgl_tampil"
        colTglResep.HeaderText = "Tanggal"
        colTglResep.Name = "colTglResep"
        colTglIso.DataPropertyName = "tgl_resep"
        colTglIso.HeaderText = "ISO"
        colTglIso.Name = "colTglIso"
        colTglIso.Visible = False
        colNoAntrean.DataPropertyName = "no_antrean"
        colNoAntrean.HeaderText = "Antrean"
        colNoAntrean.Name = "colNoAntrean"
        colNamaPasien.DataPropertyName = "nama_pasien"
        colNamaPasien.HeaderText = "Pasien"
        colNamaPasien.Name = "colNamaPasien"
        colPoli.DataPropertyName = "poli_tujuan"
        colPoli.HeaderText = "Poli"
        colPoli.Name = "colPoli"
        colStatusResep.DataPropertyName = "status_resep"
        colStatusResep.HeaderText = "Status"
        colStatusResep.Name = "colStatusResep"
        colTotalHarga.DataPropertyName = "total_harga"
        colTotalHarga.HeaderText = "Total"
        colTotalHarga.Name = "colTotalHarga"

        ' pnlDetail (Right side)
        pnlDetail.Controls.Add(tlpDetail)
        pnlDetail.Dock = DockStyle.Fill
        pnlDetail.Margin = New Padding(0)
        pnlDetail.Name = "pnlDetail"
        pnlDetail.Padding = New Padding(16)
        pnlDetail.Size = New Size(416, 640)
        pnlDetail.TabIndex = 1

        ' tlpDetail
        tlpDetail.ColumnCount = 1
        tlpDetail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpDetail.Controls.Add(lblJudulDetail, 0, 0)
        tlpDetail.Controls.Add(lblInfoResep, 0, 1)
        tlpDetail.Controls.Add(dgvDetailResep, 0, 2)
        tlpDetail.Controls.Add(lblTotalResep, 0, 3)
        tlpDetail.Controls.Add(tlpAksi, 0, 4)
        tlpDetail.Dock = DockStyle.Fill
        tlpDetail.Name = "tlpDetail"
        tlpDetail.RowCount = 5
        tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpDetail.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpDetail.RowStyles.Add(New RowStyle(SizeType.Absolute, 92.0F))
        tlpDetail.Size = New Size(384, 608)
        tlpDetail.TabIndex = 0

        lblJudulDetail.AutoSize = True
        lblJudulDetail.BackColor = Color.Transparent
        lblJudulDetail.Margin = New Padding(0, 0, 0, 4)
        lblJudulDetail.Name = "lblJudulDetail"
        lblJudulDetail.Size = New Size(98, 21)
        lblJudulDetail.TabIndex = 0
        lblJudulDetail.Text = "Detail Resep"

        lblInfoResep.AutoSize = True
        lblInfoResep.BackColor = Color.Transparent
        lblInfoResep.Margin = New Padding(0, 0, 0, 10)
        lblInfoResep.Name = "lblInfoResep"
        lblInfoResep.Size = New Size(134, 19)
        lblInfoResep.TabIndex = 1
        lblInfoResep.Text = "Pilih resep di daftar."

        dgvDetailResep.AllowUserToAddRows = False
        dgvDetailResep.AllowUserToDeleteRows = False
        dgvDetailResep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDetailResep.Columns.AddRange(New DataGridViewColumn() {colDetailObat, colDetailJumlah, colDetailHarga, colDetailSubtotal, colDetailStok})
        dgvDetailResep.Dock = DockStyle.Fill
        dgvDetailResep.Margin = New Padding(0, 0, 0, 10)
        dgvDetailResep.Name = "dgvDetailResep"
        dgvDetailResep.ReadOnly = True
        dgvDetailResep.RowHeadersVisible = False
        dgvDetailResep.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDetailResep.Size = New Size(384, 424)
        dgvDetailResep.TabIndex = 2

        colDetailObat.DataPropertyName = "nama_obat"
        colDetailObat.HeaderText = "Obat"
        colDetailObat.Name = "colDetailObat"
        colDetailJumlah.DataPropertyName = "jumlah"
        colDetailJumlah.HeaderText = "Jml"
        colDetailJumlah.Name = "colDetailJumlah"
        colDetailHarga.DataPropertyName = "harga_satuan"
        colDetailHarga.HeaderText = "Harga"
        colDetailHarga.Name = "colDetailHarga"
        colDetailSubtotal.DataPropertyName = "subtotal"
        colDetailSubtotal.HeaderText = "Subtotal"
        colDetailSubtotal.Name = "colDetailSubtotal"
        colDetailStok.DataPropertyName = "stok"
        colDetailStok.HeaderText = "Stok"
        colDetailStok.Name = "colDetailStok"

        lblTotalResep.AutoSize = True
        lblTotalResep.BackColor = Color.Transparent
        lblTotalResep.Margin = New Padding(0, 0, 0, 10)
        lblTotalResep.Name = "lblTotalResep"
        lblTotalResep.Size = New Size(86, 21)
        lblTotalResep.TabIndex = 3
        lblTotalResep.Text = "Total: Rp0"

        ' tlpAksi
        tlpAksi.ColumnCount = 2
        tlpAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpAksi.Controls.Add(btnSiapkan, 0, 0)
        tlpAksi.Controls.Add(btnSelesaikan, 1, 0)
        tlpAksi.Controls.Add(btnBatalResep, 0, 1)
        tlpAksi.Controls.Add(btnCetakStrukObat, 1, 1)
        tlpAksi.Dock = DockStyle.Fill
        tlpAksi.Margin = New Padding(0)
        tlpAksi.Name = "tlpAksi"
        tlpAksi.RowCount = 2
        tlpAksi.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpAksi.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpAksi.Size = New Size(384, 92)
        tlpAksi.TabIndex = 4

        btnSiapkan.Dock = DockStyle.Fill
        btnSiapkan.Enabled = False
        btnSiapkan.Margin = New Padding(0, 0, 6, 6)
        btnSiapkan.Name = "btnSiapkan"
        btnSiapkan.Size = New Size(186, 40)
        btnSiapkan.TabIndex = 0
        btnSiapkan.Text = "Siapkan"

        btnSelesaikan.Dock = DockStyle.Fill
        btnSelesaikan.Enabled = False
        btnSelesaikan.Margin = New Padding(6, 0, 0, 6)
        btnSelesaikan.Name = "btnSelesaikan"
        btnSelesaikan.Size = New Size(186, 40)
        btnSelesaikan.TabIndex = 1
        btnSelesaikan.Text = "Selesaikan"

        btnBatalResep.Dock = DockStyle.Fill
        btnBatalResep.Enabled = False
        btnBatalResep.Margin = New Padding(0, 6, 6, 0)
        btnBatalResep.Name = "btnBatalResep"
        btnBatalResep.Size = New Size(186, 40)
        btnBatalResep.TabIndex = 2
        btnBatalResep.Text = "Batal Resep"

        btnCetakStrukObat.Dock = DockStyle.Fill
        btnCetakStrukObat.Enabled = False
        btnCetakStrukObat.Margin = New Padding(6, 6, 0, 0)
        btnCetakStrukObat.Name = "btnCetakStrukObat"
        btnCetakStrukObat.Size = New Size(186, 40)
        btnCetakStrukObat.TabIndex = 3
        btnCetakStrukObat.Text = "Cetak Struk"

        dlgSimpanStrukObat.DefaultExt = "pdf"
        dlgSimpanStrukObat.Filter = "PDF (*.pdf)|*.pdf"
        dlgSimpanStrukObat.Title = "Simpan Struk Resep Obat"

        dlgSimpanCsv.DefaultExt = "csv"
        dlgSimpanCsv.Filter = "CSV (*.csv)|*.csv"
        dlgSimpanCsv.Title = "Ekspor Laporan Apotek ke CSV"

        dlgSimpanPdf.DefaultExt = "pdf"
        dlgSimpanPdf.Filter = "PDF (*.pdf)|*.pdf"
        dlgSimpanPdf.Title = "Simpan Laporan Apotek"

        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 640)
        Controls.Add(tlpMain)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmApotek"
        Text = "Medika — Apotek"

        CType(dgvDetailResep, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvResep, ComponentModel.ISupportInitialize).EndInit()
        tlpAksi.ResumeLayout(False)
        tlpDetail.ResumeLayout(False)
        tlpDetail.PerformLayout()
        pnlDetail.ResumeLayout(False)
        tlpRiwayat.ResumeLayout(False)
        tlpRiwayat.PerformLayout()
        pnlGridResep.ResumeLayout(False)
        CType(picEmptyApotek, ComponentModel.ISupportInitialize).EndInit()
        pnlAntreanKosong.ResumeLayout(False)
        pnlAntreanBody.ResumeLayout(False)
        tlpAntrean.ResumeLayout(False)
        tlpAntrean.PerformLayout()
        pnlAntreanResep.ResumeLayout(False)
        pnlFilter.ResumeLayout(False)
        pnlFilter.PerformLayout()
        tlpKiri.ResumeLayout(False)
        tlpMain.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents tlpKiri As TableLayoutPanel
    Friend WithEvents pnlFilter As RoundedPanel
    Friend WithEvents lblDari As Label
    Friend WithEvents dtpDari As DateTimePicker
    Friend WithEvents lblSampai As Label
    Friend WithEvents dtpSampai As DateTimePicker
    Friend WithEvents lblFilterStatus As Label
    Friend WithEvents cmbFilterStatus As ComboBox
    Friend WithEvents btnTerapkanFilter As Guna2Button
    Friend WithEvents btnResetFilter As Guna2Button
    Friend WithEvents btnEksporApotekCsv As Guna2Button
    Friend WithEvents btnCetakApotekPdf As Guna2Button
    Friend WithEvents pnlAntreanResep As RoundedPanel
    Friend WithEvents tlpAntrean As TableLayoutPanel
    Friend WithEvents lblJudulAntreanResep As Label
    Friend WithEvents pnlAntreanBody As Panel
    Friend WithEvents pnlAntreanKosong As TableLayoutPanel
    Friend WithEvents picEmptyApotek As PictureBox
    Friend WithEvents flpAntreanResep As FlowLayoutPanel
    Friend WithEvents lblAntreanKosong As Label
    Friend WithEvents pnlGridResep As RoundedPanel
    Friend WithEvents tlpRiwayat As TableLayoutPanel
    Friend WithEvents lblJudulRiwayat As Label
    Friend WithEvents dgvResep As DataGridView
    Friend WithEvents colIdResep As DataGridViewTextBoxColumn
    Friend WithEvents colTglResep As DataGridViewTextBoxColumn
    Friend WithEvents colTglIso As DataGridViewTextBoxColumn
    Friend WithEvents colNoAntrean As DataGridViewTextBoxColumn
    Friend WithEvents colNamaPasien As DataGridViewTextBoxColumn
    Friend WithEvents colPoli As DataGridViewTextBoxColumn
    Friend WithEvents colStatusResep As DataGridViewTextBoxColumn
    Friend WithEvents colTotalHarga As DataGridViewTextBoxColumn
    Friend WithEvents pnlDetail As RoundedPanel
    Friend WithEvents tlpDetail As TableLayoutPanel
    Friend WithEvents lblJudulDetail As Label
    Friend WithEvents lblInfoResep As Label
    Friend WithEvents dgvDetailResep As DataGridView
    Friend WithEvents colDetailObat As DataGridViewTextBoxColumn
    Friend WithEvents colDetailJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colDetailHarga As DataGridViewTextBoxColumn
    Friend WithEvents colDetailSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents colDetailStok As DataGridViewTextBoxColumn
    Friend WithEvents lblTotalResep As Label
    Friend WithEvents tlpAksi As TableLayoutPanel
    Friend WithEvents btnSiapkan As Guna2Button
    Friend WithEvents btnSelesaikan As Guna2Button
    Friend WithEvents btnBatalResep As Guna2Button
    Friend WithEvents btnCetakStrukObat As Guna2Button
    Friend WithEvents dlgSimpanStrukObat As SaveFileDialog
    Friend WithEvents dlgSimpanCsv As SaveFileDialog
    Friend WithEvents dlgSimpanPdf As SaveFileDialog
End Class
End Namespace
