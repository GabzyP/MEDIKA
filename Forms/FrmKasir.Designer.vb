Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmKasir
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
            pnlTagihan = New RoundedPanel()
            tlpTagihan = New TableLayoutPanel()
            pnlTagihanHeader = New Panel()
            lblJudulTagihan = New Label()
            txtCariTagihan = New TextBox()
            dgvTagihan = New DataGridView()
            colTagIdKunjungan = New DataGridViewTextBoxColumn()
            colTagIdResep = New DataGridViewTextBoxColumn()
            colTagTanggal = New DataGridViewTextBoxColumn()
            colTagNoAntrean = New DataGridViewTextBoxColumn()
            colTagNoRm = New DataGridViewTextBoxColumn()
            colTagPasien = New DataGridViewTextBoxColumn()
            colTagPoli = New DataGridViewTextBoxColumn()
            colTagJasa = New DataGridViewTextBoxColumn()
            colTagObat = New DataGridViewTextBoxColumn()
            colTagLab = New DataGridViewTextBoxColumn()
            colTagLabPending = New DataGridViewTextBoxColumn()
            colTagInap = New DataGridViewTextBoxColumn()
            colTagStatusInap = New DataGridViewTextBoxColumn()
            colTagTotal = New DataGridViewTextBoxColumn()
            colTagStatusResep = New DataGridViewTextBoxColumn()
            pnlRiwayat = New RoundedPanel()
            tlpRiwayat = New TableLayoutPanel()
            pnlRiwayatFilter = New Panel()
            lblJudulRiwayat = New Label()
            lblDari = New Label()
            dtpDari = New DateTimePicker()
            lblSampai = New Label()
            dtpSampai = New DateTimePicker()
            lblFilterMetode = New Label()
            cmbFilterMetode = New ComboBox()
            txtCariRiwayat = New TextBox()
            btnTerapkanFilter = New Guna2Button()
            btnResetFilter = New Guna2Button()
            btnCetakKwitansi = New Guna2Button()
            btnEksporCsv = New Guna2Button()
            lblRingkasanTransaksi = New Label()
            lblRingkasanTotal = New Label()
            dgvRiwayat = New DataGridView()
            colRiwIdPembayaran = New DataGridViewTextBoxColumn()
            colRiwIdKunjungan = New DataGridViewTextBoxColumn()
            colRiwIdResep = New DataGridViewTextBoxColumn()
            colRiwTanggal = New DataGridViewTextBoxColumn()
            colRiwTglIso = New DataGridViewTextBoxColumn()
            colRiwNoRm = New DataGridViewTextBoxColumn()
            colRiwPasien = New DataGridViewTextBoxColumn()
            colRiwPoli = New DataGridViewTextBoxColumn()
            colRiwJasa = New DataGridViewTextBoxColumn()
            colRiwObat = New DataGridViewTextBoxColumn()
            colRiwLab = New DataGridViewTextBoxColumn()
            colRiwInap = New DataGridViewTextBoxColumn()
            colRiwTotal = New DataGridViewTextBoxColumn()
            colRiwDibayar = New DataGridViewTextBoxColumn()
            colRiwKembalian = New DataGridViewTextBoxColumn()
            colRiwMetode = New DataGridViewTextBoxColumn()
            colRiwStatus = New DataGridViewTextBoxColumn()
            colRiwPetugas = New DataGridViewTextBoxColumn()
            pnlBayar = New RoundedPanel()
            lblJudulBayar = New Label()
            lblInfoPasien = New Label()
            lblInfoNoRm = New Label()
            lblInfoPoli = New Label()
            lblInfoStatusResep = New Label()
            pnlRincian = New RoundedPanel()
            lblCaptionJasa = New Label()
            lblValBiayaJasa = New Label()
            lblCaptionObat = New Label()
            lblValBiayaObat = New Label()
            lblCaptionLab = New Label()
            lblValBiayaLab = New Label()
            lblCaptionInap = New Label()
            lblValBiayaInap = New Label()
            lblCaptionTotal = New Label()
            lblValTotalTagihan = New Label()
            lblMetodeBayar = New Label()
            cmbMetodeBayar = New ComboBox()
            lblJumlahDibayar = New Label()
            txtJumlahDibayar = New TextBox()
            lblCaptionKembalian = New Label()
            lblValKembalian = New Label()
            btnBayarLunas = New Guna2Button()
            btnBatalPilih = New Guna2Button()
            dlgSimpanKwitansi = New SaveFileDialog()
            dlgSimpanCsv = New SaveFileDialog()

            tlpMain.SuspendLayout()
            tlpKiri.SuspendLayout()
            pnlTagihan.SuspendLayout()
            tlpTagihan.SuspendLayout()
            pnlTagihanHeader.SuspendLayout()
            CType(dgvTagihan, ComponentModel.ISupportInitialize).BeginInit()
            pnlRiwayat.SuspendLayout()
            tlpRiwayat.SuspendLayout()
            pnlRiwayatFilter.SuspendLayout()
            CType(dgvRiwayat, ComponentModel.ISupportInitialize).BeginInit()
            pnlBayar.SuspendLayout()
            pnlRincian.SuspendLayout()
            SuspendLayout()

            ' tlpMain
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 360.0F))
            tlpMain.Controls.Add(tlpKiri, 0, 0)
            tlpMain.Controls.Add(pnlBayar, 1, 0)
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
            tlpKiri.Controls.Add(pnlTagihan, 0, 0)
            tlpKiri.Controls.Add(pnlRiwayat, 0, 1)
            tlpKiri.Dock = DockStyle.Fill
            tlpKiri.Margin = New Padding(0, 0, 16, 0)
            tlpKiri.Name = "tlpKiri"
            tlpKiri.RowCount = 2
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 46.0F))
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 54.0F))
            tlpKiri.Size = New Size(784, 640)
            tlpKiri.TabIndex = 0

            ' pnlTagihan
            pnlTagihan.Controls.Add(tlpTagihan)
            pnlTagihan.Dock = DockStyle.Fill
            pnlTagihan.Margin = New Padding(0, 0, 0, 12)
            pnlTagihan.Name = "pnlTagihan"
            pnlTagihan.Padding = New Padding(12)
            pnlTagihan.Size = New Size(784, 282)
            pnlTagihan.TabIndex = 0

            tlpTagihan.ColumnCount = 1
            tlpTagihan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpTagihan.Controls.Add(pnlTagihanHeader, 0, 0)
            tlpTagihan.Controls.Add(dgvTagihan, 0, 1)
            tlpTagihan.Dock = DockStyle.Fill
            tlpTagihan.Margin = New Padding(0)
            tlpTagihan.Name = "tlpTagihan"
            tlpTagihan.RowCount = 2
            tlpTagihan.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
            tlpTagihan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            pnlTagihanHeader.Controls.Add(txtCariTagihan)
            pnlTagihanHeader.Controls.Add(lblJudulTagihan)
            pnlTagihanHeader.Dock = DockStyle.Fill
            pnlTagihanHeader.Margin = New Padding(0)
            pnlTagihanHeader.Name = "pnlTagihanHeader"

            lblJudulTagihan.AutoSize = True
            lblJudulTagihan.BackColor = Color.Transparent
            lblJudulTagihan.Location = New Point(0, 4)
            lblJudulTagihan.Name = "lblJudulTagihan"
            lblJudulTagihan.Size = New Size(165, 22)
            lblJudulTagihan.TabIndex = 0
            lblJudulTagihan.Text = "Tagihan Belum Lunas"

            txtCariTagihan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            txtCariTagihan.Location = New Point(500, 2)
            txtCariTagihan.Name = "txtCariTagihan"
            txtCariTagihan.PlaceholderText = "Cari pasien / No. RM / antrean..."
            txtCariTagihan.Size = New Size(256, 25)
            txtCariTagihan.TabIndex = 1

            dgvTagihan.AllowUserToAddRows = False
            dgvTagihan.AllowUserToDeleteRows = False
            dgvTagihan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvTagihan.Columns.AddRange(New DataGridViewColumn() {colTagIdKunjungan, colTagIdResep, colTagTanggal, colTagNoAntrean, colTagNoRm, colTagPasien, colTagPoli, colTagJasa, colTagObat, colTagLab, colTagLabPending, colTagInap, colTagStatusInap, colTagTotal, colTagStatusResep})
            dgvTagihan.Dock = DockStyle.Fill
            dgvTagihan.Name = "dgvTagihan"
            dgvTagihan.ReadOnly = True
            dgvTagihan.RowHeadersVisible = False
            dgvTagihan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvTagihan.TabIndex = 1

            colTagIdKunjungan.DataPropertyName = "id_kunjungan"
            colTagIdKunjungan.Name = "colTagIdKunjungan"
            colTagIdKunjungan.Visible = False
            colTagIdResep.DataPropertyName = "id_resep"
            colTagIdResep.Name = "colTagIdResep"
            colTagIdResep.Visible = False
            colTagTanggal.DataPropertyName = "tgl_tampil"
            colTagTanggal.HeaderText = "Tanggal"
            colTagTanggal.Name = "colTagTanggal"
            colTagNoAntrean.DataPropertyName = "no_antrean"
            colTagNoAntrean.HeaderText = "Antrean"
            colTagNoAntrean.Name = "colTagNoAntrean"
            colTagNoRm.DataPropertyName = "no_rm"
            colTagNoRm.HeaderText = "No. RM"
            colTagNoRm.Name = "colTagNoRm"
            colTagPasien.DataPropertyName = "nama_pasien"
            colTagPasien.HeaderText = "Pasien"
            colTagPasien.Name = "colTagPasien"
            colTagPoli.DataPropertyName = "poli_tujuan"
            colTagPoli.HeaderText = "Poli"
            colTagPoli.Name = "colTagPoli"
            colTagJasa.DataPropertyName = "biaya_jasa"
            colTagJasa.HeaderText = "Jasa"
            colTagJasa.Name = "colTagJasa"
            colTagObat.DataPropertyName = "biaya_obat"
            colTagObat.HeaderText = "Obat"
            colTagObat.Name = "colTagObat"
            colTagLab.DataPropertyName = "biaya_lab"
            colTagLab.HeaderText = "Lab"
            colTagLab.Name = "colTagLab"
            colTagLabPending.DataPropertyName = "lab_pending"
            colTagLabPending.Name = "colTagLabPending"
            colTagLabPending.Visible = False
            colTagInap.DataPropertyName = "biaya_inap"
            colTagInap.HeaderText = "Inap"
            colTagInap.Name = "colTagInap"
            colTagStatusInap.DataPropertyName = "status_inap"
            colTagStatusInap.Name = "colTagStatusInap"
            colTagStatusInap.Visible = False
            colTagTotal.DataPropertyName = "total_tagihan"
            colTagTotal.HeaderText = "Total"
            colTagTotal.Name = "colTagTotal"
            colTagStatusResep.DataPropertyName = "status_resep"
            colTagStatusResep.HeaderText = "Resep"
            colTagStatusResep.Name = "colTagStatusResep"

            ' pnlRiwayat
            pnlRiwayat.Controls.Add(tlpRiwayat)
            pnlRiwayat.Dock = DockStyle.Fill
            pnlRiwayat.Margin = New Padding(0)
            pnlRiwayat.Name = "pnlRiwayat"
            pnlRiwayat.Padding = New Padding(12)
            pnlRiwayat.Size = New Size(784, 346)
            pnlRiwayat.TabIndex = 1

            tlpRiwayat.ColumnCount = 1
            tlpRiwayat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpRiwayat.Controls.Add(pnlRiwayatFilter, 0, 0)
            tlpRiwayat.Controls.Add(dgvRiwayat, 0, 1)
            tlpRiwayat.Dock = DockStyle.Fill
            tlpRiwayat.Margin = New Padding(0)
            tlpRiwayat.Name = "tlpRiwayat"
            tlpRiwayat.RowCount = 2
            tlpRiwayat.RowStyles.Add(New RowStyle(SizeType.Absolute, 104.0F))
            tlpRiwayat.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            pnlRiwayatFilter.Controls.Add(lblRingkasanTotal)
            pnlRiwayatFilter.Controls.Add(lblRingkasanTransaksi)
            pnlRiwayatFilter.Controls.Add(btnEksporCsv)
            pnlRiwayatFilter.Controls.Add(btnCetakKwitansi)
            pnlRiwayatFilter.Controls.Add(btnResetFilter)
            pnlRiwayatFilter.Controls.Add(btnTerapkanFilter)
            pnlRiwayatFilter.Controls.Add(txtCariRiwayat)
            pnlRiwayatFilter.Controls.Add(cmbFilterMetode)
            pnlRiwayatFilter.Controls.Add(lblFilterMetode)
            pnlRiwayatFilter.Controls.Add(dtpSampai)
            pnlRiwayatFilter.Controls.Add(lblSampai)
            pnlRiwayatFilter.Controls.Add(dtpDari)
            pnlRiwayatFilter.Controls.Add(lblDari)
            pnlRiwayatFilter.Controls.Add(lblJudulRiwayat)
            pnlRiwayatFilter.Dock = DockStyle.Fill
            pnlRiwayatFilter.Margin = New Padding(0)
            pnlRiwayatFilter.Name = "pnlRiwayatFilter"

            lblJudulRiwayat.AutoSize = True
            lblJudulRiwayat.BackColor = Color.Transparent
            lblJudulRiwayat.Location = New Point(0, 0)
            lblJudulRiwayat.Name = "lblJudulRiwayat"
            lblJudulRiwayat.Text = "Riwayat Pembayaran"

            lblRingkasanTransaksi.AutoSize = True
            lblRingkasanTransaksi.BackColor = Color.Transparent
            lblRingkasanTransaksi.Location = New Point(210, 3)
            lblRingkasanTransaksi.Name = "lblRingkasanTransaksi"
            lblRingkasanTransaksi.Text = "Transaksi: 0"

            lblRingkasanTotal.AutoSize = True
            lblRingkasanTotal.BackColor = Color.Transparent
            lblRingkasanTotal.Location = New Point(330, 3)
            lblRingkasanTotal.Name = "lblRingkasanTotal"
            lblRingkasanTotal.Text = "Total Pemasukan: Rp0"

            lblDari.AutoSize = True
            lblDari.BackColor = Color.Transparent
            lblDari.Location = New Point(0, 32)
            lblDari.Name = "lblDari"
            lblDari.Text = "Dari"

            dtpDari.Format = DateTimePickerFormat.Short
            dtpDari.Location = New Point(38, 29)
            dtpDari.Name = "dtpDari"
            dtpDari.Size = New Size(112, 25)
            dtpDari.TabIndex = 1

            lblSampai.AutoSize = True
            lblSampai.BackColor = Color.Transparent
            lblSampai.Location = New Point(158, 32)
            lblSampai.Name = "lblSampai"
            lblSampai.Text = "Sampai"

            dtpSampai.Format = DateTimePickerFormat.Short
            dtpSampai.Location = New Point(216, 29)
            dtpSampai.Name = "dtpSampai"
            dtpSampai.Size = New Size(112, 25)
            dtpSampai.TabIndex = 2

            lblFilterMetode.AutoSize = True
            lblFilterMetode.BackColor = Color.Transparent
            lblFilterMetode.Location = New Point(336, 32)
            lblFilterMetode.Name = "lblFilterMetode"
            lblFilterMetode.Text = "Metode"

            cmbFilterMetode.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterMetode.Items.AddRange(New Object() {"Semua", "Tunai", "QRIS", "Transfer", "Debit"})
            cmbFilterMetode.Location = New Point(394, 29)
            cmbFilterMetode.Name = "cmbFilterMetode"
            cmbFilterMetode.Size = New Size(112, 25)
            cmbFilterMetode.TabIndex = 3

            txtCariRiwayat.Location = New Point(516, 29)
            txtCariRiwayat.Name = "txtCariRiwayat"
            txtCariRiwayat.PlaceholderText = "Cari pasien / No. RM..."
            txtCariRiwayat.Size = New Size(236, 25)
            txtCariRiwayat.TabIndex = 4

            btnTerapkanFilter.Location = New Point(0, 64)
            btnTerapkanFilter.Name = "btnTerapkanFilter"
            btnTerapkanFilter.Size = New Size(94, 32)
            btnTerapkanFilter.TabIndex = 5
            btnTerapkanFilter.Text = "Terapkan"

            btnResetFilter.Location = New Point(102, 64)
            btnResetFilter.Name = "btnResetFilter"
            btnResetFilter.Size = New Size(82, 32)
            btnResetFilter.TabIndex = 6
            btnResetFilter.Text = "Reset"

            btnCetakKwitansi.Enabled = False
            btnCetakKwitansi.Location = New Point(196, 64)
            btnCetakKwitansi.Name = "btnCetakKwitansi"
            btnCetakKwitansi.Size = New Size(156, 32)
            btnCetakKwitansi.TabIndex = 7
            btnCetakKwitansi.Text = "Cetak Kwitansi"

            btnEksporCsv.Location = New Point(360, 64)
            btnEksporCsv.Name = "btnEksporCsv"
            btnEksporCsv.Size = New Size(124, 32)
            btnEksporCsv.TabIndex = 8
            btnEksporCsv.Text = "Ekspor CSV"

            dgvRiwayat.AllowUserToAddRows = False
            dgvRiwayat.AllowUserToDeleteRows = False
            dgvRiwayat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvRiwayat.Columns.AddRange(New DataGridViewColumn() {colRiwIdPembayaran, colRiwIdKunjungan, colRiwIdResep, colRiwTanggal, colRiwTglIso, colRiwNoRm, colRiwPasien, colRiwPoli, colRiwJasa, colRiwObat, colRiwLab, colRiwInap, colRiwTotal, colRiwDibayar, colRiwKembalian, colRiwMetode, colRiwStatus, colRiwPetugas})
            dgvRiwayat.Dock = DockStyle.Fill
            dgvRiwayat.Name = "dgvRiwayat"
            dgvRiwayat.ReadOnly = True
            dgvRiwayat.RowHeadersVisible = False
            dgvRiwayat.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvRiwayat.TabIndex = 1

            colRiwIdPembayaran.DataPropertyName = "id_pembayaran"
            colRiwIdPembayaran.HeaderText = "No."
            colRiwIdPembayaran.Name = "colRiwIdPembayaran"
            colRiwIdKunjungan.DataPropertyName = "id_kunjungan"
            colRiwIdKunjungan.Name = "colRiwIdKunjungan"
            colRiwIdKunjungan.Visible = False
            colRiwIdResep.DataPropertyName = "id_resep"
            colRiwIdResep.Name = "colRiwIdResep"
            colRiwIdResep.Visible = False
            colRiwTanggal.DataPropertyName = "tgl_tampil"
            colRiwTanggal.HeaderText = "Tanggal"
            colRiwTanggal.Name = "colRiwTanggal"
            colRiwTglIso.DataPropertyName = "tgl_bayar"
            colRiwTglIso.Name = "colRiwTglIso"
            colRiwTglIso.Visible = False
            colRiwNoRm.DataPropertyName = "no_rm"
            colRiwNoRm.HeaderText = "No. RM"
            colRiwNoRm.Name = "colRiwNoRm"
            colRiwPasien.DataPropertyName = "nama_pasien"
            colRiwPasien.HeaderText = "Pasien"
            colRiwPasien.Name = "colRiwPasien"
            colRiwPoli.DataPropertyName = "poli_tujuan"
            colRiwPoli.HeaderText = "Poli"
            colRiwPoli.Name = "colRiwPoli"
            colRiwJasa.DataPropertyName = "biaya_jasa"
            colRiwJasa.HeaderText = "Jasa"
            colRiwJasa.Name = "colRiwJasa"
            colRiwObat.DataPropertyName = "biaya_obat"
            colRiwObat.HeaderText = "Obat"
            colRiwObat.Name = "colRiwObat"
            colRiwLab.DataPropertyName = "biaya_lab"
            colRiwLab.HeaderText = "Lab"
            colRiwLab.Name = "colRiwLab"
            colRiwInap.DataPropertyName = "biaya_inap"
            colRiwInap.HeaderText = "Inap"
            colRiwInap.Name = "colRiwInap"
            colRiwTotal.DataPropertyName = "total_bayar"
            colRiwTotal.HeaderText = "Total"
            colRiwTotal.Name = "colRiwTotal"
            colRiwDibayar.DataPropertyName = "jumlah_dibayar"
            colRiwDibayar.Name = "colRiwDibayar"
            colRiwDibayar.Visible = False
            colRiwKembalian.DataPropertyName = "kembalian"
            colRiwKembalian.Name = "colRiwKembalian"
            colRiwKembalian.Visible = False
            colRiwMetode.DataPropertyName = "metode_bayar"
            colRiwMetode.HeaderText = "Metode"
            colRiwMetode.Name = "colRiwMetode"
            colRiwStatus.DataPropertyName = "status_bayar"
            colRiwStatus.HeaderText = "Status"
            colRiwStatus.Name = "colRiwStatus"
            colRiwPetugas.DataPropertyName = "nama_petugas"
            colRiwPetugas.HeaderText = "Kasir"
            colRiwPetugas.Name = "colRiwPetugas"

            ' pnlBayar
            pnlBayar.AutoScroll = True
            pnlBayar.Controls.Add(btnBatalPilih)
            pnlBayar.Controls.Add(btnBayarLunas)
            pnlBayar.Controls.Add(lblValKembalian)
            pnlBayar.Controls.Add(lblCaptionKembalian)
            pnlBayar.Controls.Add(txtJumlahDibayar)
            pnlBayar.Controls.Add(lblJumlahDibayar)
            pnlBayar.Controls.Add(cmbMetodeBayar)
            pnlBayar.Controls.Add(lblMetodeBayar)
            pnlBayar.Controls.Add(pnlRincian)
            pnlBayar.Controls.Add(lblInfoStatusResep)
            pnlBayar.Controls.Add(lblInfoPoli)
            pnlBayar.Controls.Add(lblInfoNoRm)
            pnlBayar.Controls.Add(lblInfoPasien)
            pnlBayar.Controls.Add(lblJudulBayar)
            pnlBayar.Dock = DockStyle.Fill
            pnlBayar.Margin = New Padding(0)
            pnlBayar.Name = "pnlBayar"
            pnlBayar.Size = New Size(360, 640)
            pnlBayar.TabIndex = 1

            lblJudulBayar.AutoSize = True
            lblJudulBayar.BackColor = Color.Transparent
            lblJudulBayar.Location = New Point(18, 16)
            lblJudulBayar.Name = "lblJudulBayar"
            lblJudulBayar.Text = "Proses Pembayaran"

            lblInfoPasien.AutoSize = False
            lblInfoPasien.BackColor = Color.Transparent
            lblInfoPasien.Location = New Point(18, 52)
            lblInfoPasien.Name = "lblInfoPasien"
            lblInfoPasien.Size = New Size(320, 22)
            lblInfoPasien.Text = "Pasien: Pilih tagihan di daftar"

            lblInfoNoRm.AutoSize = False
            lblInfoNoRm.BackColor = Color.Transparent
            lblInfoNoRm.Location = New Point(18, 76)
            lblInfoNoRm.Name = "lblInfoNoRm"
            lblInfoNoRm.Size = New Size(320, 20)
            lblInfoNoRm.Text = "No. RM: -"

            lblInfoPoli.AutoSize = False
            lblInfoPoli.BackColor = Color.Transparent
            lblInfoPoli.Location = New Point(18, 98)
            lblInfoPoli.Name = "lblInfoPoli"
            lblInfoPoli.Size = New Size(320, 20)
            lblInfoPoli.Text = "Poli: -"

            lblInfoStatusResep.AutoSize = False
            lblInfoStatusResep.BackColor = Color.Transparent
            lblInfoStatusResep.Location = New Point(18, 120)
            lblInfoStatusResep.Name = "lblInfoStatusResep"
            lblInfoStatusResep.Size = New Size(320, 20)
            lblInfoStatusResep.Text = "Status Resep: -"

            ' pnlRincian
            pnlRincian.Controls.Add(lblValTotalTagihan)
            pnlRincian.Controls.Add(lblCaptionTotal)
            pnlRincian.Controls.Add(lblValBiayaInap)
            pnlRincian.Controls.Add(lblCaptionInap)
            pnlRincian.Controls.Add(lblValBiayaLab)
            pnlRincian.Controls.Add(lblCaptionLab)
            pnlRincian.Controls.Add(lblValBiayaObat)
            pnlRincian.Controls.Add(lblCaptionObat)
            pnlRincian.Controls.Add(lblValBiayaJasa)
            pnlRincian.Controls.Add(lblCaptionJasa)
            pnlRincian.Location = New Point(18, 152)
            pnlRincian.Name = "pnlRincian"
            pnlRincian.Size = New Size(320, 184)

            lblCaptionJasa.AutoSize = True
            lblCaptionJasa.BackColor = Color.Transparent
            lblCaptionJasa.Location = New Point(14, 14)
            lblCaptionJasa.Name = "lblCaptionJasa"
            lblCaptionJasa.Text = "Biaya Jasa"

            lblValBiayaJasa.AutoSize = False
            lblValBiayaJasa.BackColor = Color.Transparent
            lblValBiayaJasa.Location = New Point(140, 14)
            lblValBiayaJasa.Name = "lblValBiayaJasa"
            lblValBiayaJasa.Size = New Size(166, 20)
            lblValBiayaJasa.Text = "Rp0"
            lblValBiayaJasa.TextAlign = ContentAlignment.MiddleRight

            lblCaptionObat.AutoSize = True
            lblCaptionObat.BackColor = Color.Transparent
            lblCaptionObat.Location = New Point(14, 42)
            lblCaptionObat.Name = "lblCaptionObat"
            lblCaptionObat.Text = "Biaya Obat"

            lblValBiayaObat.AutoSize = False
            lblValBiayaObat.BackColor = Color.Transparent
            lblValBiayaObat.Location = New Point(140, 42)
            lblValBiayaObat.Name = "lblValBiayaObat"
            lblValBiayaObat.Size = New Size(166, 20)
            lblValBiayaObat.Text = "Rp0"
            lblValBiayaObat.TextAlign = ContentAlignment.MiddleRight

            lblCaptionLab.AutoSize = True
            lblCaptionLab.BackColor = Color.Transparent
            lblCaptionLab.Location = New Point(14, 70)
            lblCaptionLab.Name = "lblCaptionLab"
            lblCaptionLab.Text = "Biaya Lab"

            lblValBiayaLab.AutoSize = False
            lblValBiayaLab.BackColor = Color.Transparent
            lblValBiayaLab.Location = New Point(140, 70)
            lblValBiayaLab.Name = "lblValBiayaLab"
            lblValBiayaLab.Size = New Size(166, 20)
            lblValBiayaLab.Text = "Rp0"
            lblValBiayaLab.TextAlign = ContentAlignment.MiddleRight

            lblCaptionInap.AutoSize = True
            lblCaptionInap.BackColor = Color.Transparent
            lblCaptionInap.Location = New Point(14, 98)
            lblCaptionInap.Name = "lblCaptionInap"
            lblCaptionInap.Text = "Biaya Rawat Inap"

            lblValBiayaInap.AutoSize = False
            lblValBiayaInap.BackColor = Color.Transparent
            lblValBiayaInap.Location = New Point(140, 98)
            lblValBiayaInap.Name = "lblValBiayaInap"
            lblValBiayaInap.Size = New Size(166, 20)
            lblValBiayaInap.Text = "Rp0"
            lblValBiayaInap.TextAlign = ContentAlignment.MiddleRight

            lblCaptionTotal.AutoSize = True
            lblCaptionTotal.BackColor = Color.Transparent
            lblCaptionTotal.Location = New Point(14, 134)
            lblCaptionTotal.Name = "lblCaptionTotal"
            lblCaptionTotal.Text = "Total Tagihan"

            lblValTotalTagihan.AutoSize = False
            lblValTotalTagihan.BackColor = Color.Transparent
            lblValTotalTagihan.Location = New Point(120, 128)
            lblValTotalTagihan.Name = "lblValTotalTagihan"
            lblValTotalTagihan.Size = New Size(186, 36)
            lblValTotalTagihan.Text = "Rp0"
            lblValTotalTagihan.TextAlign = ContentAlignment.MiddleRight

            lblMetodeBayar.AutoSize = True
            lblMetodeBayar.BackColor = Color.Transparent
            lblMetodeBayar.Location = New Point(18, 350)
            lblMetodeBayar.Name = "lblMetodeBayar"
            lblMetodeBayar.Text = "Metode Pembayaran"

            cmbMetodeBayar.DropDownStyle = ComboBoxStyle.DropDownList
            cmbMetodeBayar.Items.AddRange(New Object() {"Tunai", "QRIS", "Transfer", "Debit"})
            cmbMetodeBayar.Location = New Point(18, 372)
            cmbMetodeBayar.Name = "cmbMetodeBayar"
            cmbMetodeBayar.Size = New Size(320, 25)
            cmbMetodeBayar.TabIndex = 0

            lblJumlahDibayar.AutoSize = True
            lblJumlahDibayar.BackColor = Color.Transparent
            lblJumlahDibayar.Location = New Point(18, 410)
            lblJumlahDibayar.Name = "lblJumlahDibayar"
            lblJumlahDibayar.Text = "Jumlah Dibayar (Rp)"

            txtJumlahDibayar.Location = New Point(18, 432)
            txtJumlahDibayar.Name = "txtJumlahDibayar"
            txtJumlahDibayar.Size = New Size(320, 25)
            txtJumlahDibayar.TabIndex = 1
            txtJumlahDibayar.Text = "0"

            lblCaptionKembalian.AutoSize = True
            lblCaptionKembalian.BackColor = Color.Transparent
            lblCaptionKembalian.Location = New Point(18, 472)
            lblCaptionKembalian.Name = "lblCaptionKembalian"
            lblCaptionKembalian.Text = "Kembalian"

            lblValKembalian.AutoSize = False
            lblValKembalian.BackColor = Color.Transparent
            lblValKembalian.Location = New Point(18, 494)
            lblValKembalian.Name = "lblValKembalian"
            lblValKembalian.Size = New Size(320, 32)
            lblValKembalian.Text = "Rp0"

            btnBayarLunas.Enabled = False
            btnBayarLunas.Location = New Point(18, 542)
            btnBayarLunas.Name = "btnBayarLunas"
            btnBayarLunas.Size = New Size(320, 40)
            btnBayarLunas.TabIndex = 2
            btnBayarLunas.Text = "Bayar & Lunas"

            btnBatalPilih.Location = New Point(18, 592)
            btnBatalPilih.Name = "btnBatalPilih"
            btnBatalPilih.Size = New Size(320, 36)
            btnBatalPilih.TabIndex = 3
            btnBatalPilih.Text = "Bersihkan"

            dlgSimpanKwitansi.Filter = "PDF (*.pdf)|*.pdf"
            dlgSimpanKwitansi.Title = "Simpan Kwitansi Pembayaran"

            dlgSimpanCsv.Filter = "CSV (*.csv)|*.csv"
            dlgSimpanCsv.Title = "Ekspor Riwayat Pembayaran CSV"

            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1160, 640)
            Controls.Add(tlpMain)
            Font = New Font("Segoe UI", 10.0F)
            Name = "FrmKasir"
            Text = "Medika — Kasir"

            pnlRincian.ResumeLayout(False)
            pnlRincian.PerformLayout()
            pnlBayar.ResumeLayout(False)
            pnlBayar.PerformLayout()
            CType(dgvRiwayat, ComponentModel.ISupportInitialize).EndInit()
            pnlRiwayatFilter.ResumeLayout(False)
            pnlRiwayatFilter.PerformLayout()
            tlpRiwayat.ResumeLayout(False)
            pnlRiwayat.ResumeLayout(False)
            CType(dgvTagihan, ComponentModel.ISupportInitialize).EndInit()
            pnlTagihanHeader.ResumeLayout(False)
            pnlTagihanHeader.PerformLayout()
            tlpTagihan.ResumeLayout(False)
            pnlTagihan.ResumeLayout(False)
            tlpKiri.ResumeLayout(False)
            tlpMain.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpMain As TableLayoutPanel
        Friend WithEvents tlpKiri As TableLayoutPanel
        Friend WithEvents pnlTagihan As RoundedPanel
        Friend WithEvents tlpTagihan As TableLayoutPanel
        Friend WithEvents pnlTagihanHeader As Panel
        Friend WithEvents lblJudulTagihan As Label
        Friend WithEvents txtCariTagihan As TextBox
        Friend WithEvents dgvTagihan As DataGridView
        Friend WithEvents colTagIdKunjungan As DataGridViewTextBoxColumn
        Friend WithEvents colTagIdResep As DataGridViewTextBoxColumn
        Friend WithEvents colTagTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colTagNoAntrean As DataGridViewTextBoxColumn
        Friend WithEvents colTagNoRm As DataGridViewTextBoxColumn
        Friend WithEvents colTagPasien As DataGridViewTextBoxColumn
        Friend WithEvents colTagPoli As DataGridViewTextBoxColumn
        Friend WithEvents colTagJasa As DataGridViewTextBoxColumn
        Friend WithEvents colTagObat As DataGridViewTextBoxColumn
        Friend WithEvents colTagLab As DataGridViewTextBoxColumn
        Friend WithEvents colTagLabPending As DataGridViewTextBoxColumn
        Friend WithEvents colTagInap As DataGridViewTextBoxColumn
        Friend WithEvents colTagStatusInap As DataGridViewTextBoxColumn
        Friend WithEvents colTagTotal As DataGridViewTextBoxColumn
        Friend WithEvents colTagStatusResep As DataGridViewTextBoxColumn
        Friend WithEvents pnlRiwayat As RoundedPanel
        Friend WithEvents tlpRiwayat As TableLayoutPanel
        Friend WithEvents pnlRiwayatFilter As Panel
        Friend WithEvents lblJudulRiwayat As Label
        Friend WithEvents lblDari As Label
        Friend WithEvents dtpDari As DateTimePicker
        Friend WithEvents lblSampai As Label
        Friend WithEvents dtpSampai As DateTimePicker
        Friend WithEvents lblFilterMetode As Label
        Friend WithEvents cmbFilterMetode As ComboBox
        Friend WithEvents txtCariRiwayat As TextBox
        Friend WithEvents btnTerapkanFilter As Guna2Button
        Friend WithEvents btnResetFilter As Guna2Button
        Friend WithEvents btnCetakKwitansi As Guna2Button
        Friend WithEvents btnEksporCsv As Guna2Button
        Friend WithEvents lblRingkasanTransaksi As Label
        Friend WithEvents lblRingkasanTotal As Label
        Friend WithEvents dgvRiwayat As DataGridView
        Friend WithEvents colRiwIdPembayaran As DataGridViewTextBoxColumn
        Friend WithEvents colRiwIdKunjungan As DataGridViewTextBoxColumn
        Friend WithEvents colRiwIdResep As DataGridViewTextBoxColumn
        Friend WithEvents colRiwTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colRiwTglIso As DataGridViewTextBoxColumn
        Friend WithEvents colRiwNoRm As DataGridViewTextBoxColumn
        Friend WithEvents colRiwPasien As DataGridViewTextBoxColumn
        Friend WithEvents colRiwPoli As DataGridViewTextBoxColumn
        Friend WithEvents colRiwJasa As DataGridViewTextBoxColumn
        Friend WithEvents colRiwObat As DataGridViewTextBoxColumn
        Friend WithEvents colRiwLab As DataGridViewTextBoxColumn
        Friend WithEvents colRiwInap As DataGridViewTextBoxColumn
        Friend WithEvents colRiwTotal As DataGridViewTextBoxColumn
        Friend WithEvents colRiwDibayar As DataGridViewTextBoxColumn
        Friend WithEvents colRiwKembalian As DataGridViewTextBoxColumn
        Friend WithEvents colRiwMetode As DataGridViewTextBoxColumn
        Friend WithEvents colRiwStatus As DataGridViewTextBoxColumn
        Friend WithEvents colRiwPetugas As DataGridViewTextBoxColumn
        Friend WithEvents pnlBayar As RoundedPanel
        Friend WithEvents lblJudulBayar As Label
        Friend WithEvents lblInfoPasien As Label
        Friend WithEvents lblInfoNoRm As Label
        Friend WithEvents lblInfoPoli As Label
        Friend WithEvents lblInfoStatusResep As Label
        Friend WithEvents pnlRincian As RoundedPanel
        Friend WithEvents lblCaptionJasa As Label
        Friend WithEvents lblValBiayaJasa As Label
        Friend WithEvents lblCaptionObat As Label
        Friend WithEvents lblValBiayaObat As Label
        Friend WithEvents lblCaptionLab As Label
        Friend WithEvents lblValBiayaLab As Label
        Friend WithEvents lblCaptionInap As Label
        Friend WithEvents lblValBiayaInap As Label
        Friend WithEvents lblCaptionTotal As Label
        Friend WithEvents lblValTotalTagihan As Label
        Friend WithEvents lblMetodeBayar As Label
        Friend WithEvents cmbMetodeBayar As ComboBox
        Friend WithEvents lblJumlahDibayar As Label
        Friend WithEvents txtJumlahDibayar As TextBox
        Friend WithEvents lblCaptionKembalian As Label
        Friend WithEvents lblValKembalian As Label
        Friend WithEvents btnBayarLunas As Guna2Button
        Friend WithEvents btnBatalPilih As Guna2Button
        Friend WithEvents dlgSimpanKwitansi As SaveFileDialog
        Friend WithEvents dlgSimpanCsv As SaveFileDialog
    End Class
End Namespace
