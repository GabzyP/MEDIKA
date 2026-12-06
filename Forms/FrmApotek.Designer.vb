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
        pnlKiri = New Panel()
        pnlGridResep = New RoundedPanel()
        dgvResep = New DataGridView()
        colIdResep = New DataGridViewTextBoxColumn()
        colTglResep = New DataGridViewTextBoxColumn()
        colTglIso = New DataGridViewTextBoxColumn()
        colNoAntrean = New DataGridViewTextBoxColumn()
        colNamaPasien = New DataGridViewTextBoxColumn()
        colPoli = New DataGridViewTextBoxColumn()
        colStatusResep = New DataGridViewTextBoxColumn()
        colTotalHarga = New DataGridViewTextBoxColumn()
        pnlSpacerKiri = New Panel()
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
        pnlDetail = New RoundedPanel()
        lblJudulDetail = New Label()
        lblInfoResep = New Label()
        dgvDetailResep = New DataGridView()
        colDetailObat = New DataGridViewTextBoxColumn()
        colDetailJumlah = New DataGridViewTextBoxColumn()
        colDetailHarga = New DataGridViewTextBoxColumn()
        colDetailSubtotal = New DataGridViewTextBoxColumn()
        colDetailStok = New DataGridViewTextBoxColumn()
        lblTotalResep = New Label()
        btnSiapkan = New Guna2Button()
        btnSelesaikan = New Guna2Button()
        btnBatalResep = New Guna2Button()
        btnCetakStrukObat = New Guna2Button()
        dlgSimpanStrukObat = New SaveFileDialog()
        dlgSimpanCsv = New SaveFileDialog()
        dlgSimpanPdf = New SaveFileDialog()
        pnlKiri.SuspendLayout()
        pnlGridResep.SuspendLayout()
        pnlFilter.SuspendLayout()
        pnlDetail.SuspendLayout()
        CType(dgvResep, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvDetailResep, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        ' pnlDetail (Right side)
        pnlDetail.Controls.Add(btnCetakStrukObat)
        pnlDetail.Controls.Add(btnBatalResep)
        pnlDetail.Controls.Add(btnSelesaikan)
        pnlDetail.Controls.Add(btnSiapkan)
        pnlDetail.Controls.Add(lblTotalResep)
        pnlDetail.Controls.Add(dgvDetailResep)
        pnlDetail.Controls.Add(lblInfoResep)
        pnlDetail.Controls.Add(lblJudulDetail)
        pnlDetail.Dock = DockStyle.Right
        pnlDetail.Name = "pnlDetail"
        pnlDetail.Size = New Size(428, 640)

        lblJudulDetail.AutoSize = True
        lblJudulDetail.BackColor = Color.Transparent
        lblJudulDetail.Location = New Point(16, 16)
        lblJudulDetail.Name = "lblJudulDetail"
        lblJudulDetail.Size = New Size(98, 21)
        lblJudulDetail.TabIndex = 0
        lblJudulDetail.Text = "Detail Resep"

        lblInfoResep.AutoSize = True
        lblInfoResep.BackColor = Color.Transparent
        lblInfoResep.Location = New Point(16, 44)
        lblInfoResep.Name = "lblInfoResep"
        lblInfoResep.Size = New Size(134, 19)
        lblInfoResep.TabIndex = 1
        lblInfoResep.Text = "Pilih resep di daftar."

        dgvDetailResep.AllowUserToAddRows = False
        dgvDetailResep.AllowUserToDeleteRows = False
        dgvDetailResep.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvDetailResep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDetailResep.Columns.AddRange(New DataGridViewColumn() {colDetailObat, colDetailJumlah, colDetailHarga, colDetailSubtotal, colDetailStok})
        dgvDetailResep.Location = New Point(16, 76)
        dgvDetailResep.Name = "dgvDetailResep"
        dgvDetailResep.ReadOnly = True
        dgvDetailResep.RowHeadersVisible = False
        dgvDetailResep.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDetailResep.Size = New Size(396, 404)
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

        lblTotalResep.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblTotalResep.AutoSize = True
        lblTotalResep.BackColor = Color.Transparent
        lblTotalResep.Location = New Point(16, 494)
        lblTotalResep.Name = "lblTotalResep"
        lblTotalResep.Size = New Size(86, 21)
        lblTotalResep.TabIndex = 3
        lblTotalResep.Text = "Total: Rp0"

        btnSiapkan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnSiapkan.Enabled = False
        btnSiapkan.Location = New Point(16, 532)
        btnSiapkan.Name = "btnSiapkan"
        btnSiapkan.Size = New Size(192, 36)
        btnSiapkan.TabIndex = 4
        btnSiapkan.Text = "Siapkan"

        btnSelesaikan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnSelesaikan.Enabled = False
        btnSelesaikan.Location = New Point(220, 532)
        btnSelesaikan.Name = "btnSelesaikan"
        btnSelesaikan.Size = New Size(192, 36)
        btnSelesaikan.TabIndex = 5
        btnSelesaikan.Text = "Selesaikan"

        btnBatalResep.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnBatalResep.Enabled = False
        btnBatalResep.Location = New Point(16, 578)
        btnBatalResep.Name = "btnBatalResep"
        btnBatalResep.Size = New Size(192, 36)
        btnBatalResep.TabIndex = 6
        btnBatalResep.Text = "Batal Resep"

        btnCetakStrukObat.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnCetakStrukObat.Enabled = False
        btnCetakStrukObat.Location = New Point(220, 578)
        btnCetakStrukObat.Name = "btnCetakStrukObat"
        btnCetakStrukObat.Size = New Size(192, 36)
        btnCetakStrukObat.TabIndex = 7
        btnCetakStrukObat.Text = "Cetak Struk"

        ' pnlKiri
        pnlKiri.Controls.Add(pnlGridResep)
        pnlKiri.Controls.Add(pnlSpacerKiri)
        pnlKiri.Controls.Add(pnlFilter)
        pnlKiri.Dock = DockStyle.Fill
        pnlKiri.Name = "pnlKiri"
        pnlKiri.Padding = New Padding(0, 0, 16, 0)
        pnlKiri.Size = New Size(732, 640)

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
        pnlFilter.Dock = DockStyle.Top
        pnlFilter.Name = "pnlFilter"
        pnlFilter.Size = New Size(716, 92)

        lblDari.AutoSize = True
        lblDari.BackColor = Color.Transparent
        lblDari.Location = New Point(14, 16)
        lblDari.Name = "lblDari"
        lblDari.Size = New Size(33, 19)
        lblDari.TabIndex = 0
        lblDari.Text = "Dari"

        dtpDari.Format = DateTimePickerFormat.Short
        dtpDari.Location = New Point(54, 13)
        dtpDari.Name = "dtpDari"
        dtpDari.Size = New Size(125, 25)
        dtpDari.TabIndex = 1

        lblSampai.AutoSize = True
        lblSampai.BackColor = Color.Transparent
        lblSampai.Location = New Point(190, 16)
        lblSampai.Name = "lblSampai"
        lblSampai.Size = New Size(47, 19)
        lblSampai.TabIndex = 2
        lblSampai.Text = "Sampai"

        dtpSampai.Format = DateTimePickerFormat.Short
        dtpSampai.Location = New Point(246, 13)
        dtpSampai.Name = "dtpSampai"
        dtpSampai.Size = New Size(125, 25)
        dtpSampai.TabIndex = 3

        lblFilterStatus.AutoSize = True
        lblFilterStatus.BackColor = Color.Transparent
        lblFilterStatus.Location = New Point(386, 16)
        lblFilterStatus.Name = "lblFilterStatus"
        lblFilterStatus.Size = New Size(45, 19)
        lblFilterStatus.TabIndex = 4
        lblFilterStatus.Text = "Status"

        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Disiapkan", "Selesai", "Batal"})
        cmbFilterStatus.Location = New Point(440, 13)
        cmbFilterStatus.Name = "cmbFilterStatus"
        cmbFilterStatus.Size = New Size(150, 25)
        cmbFilterStatus.TabIndex = 5

        btnTerapkanFilter.Location = New Point(14, 48)
        btnTerapkanFilter.Name = "btnTerapkanFilter"
        btnTerapkanFilter.Size = New Size(110, 32)
        btnTerapkanFilter.TabIndex = 6
        btnTerapkanFilter.Text = "Terapkan"

        btnResetFilter.Location = New Point(134, 48)
        btnResetFilter.Name = "btnResetFilter"
        btnResetFilter.Size = New Size(96, 32)
        btnResetFilter.TabIndex = 7
        btnResetFilter.Text = "Reset"

        btnEksporApotekCsv.Location = New Point(240, 48)
        btnEksporApotekCsv.Name = "btnEksporApotekCsv"
        btnEksporApotekCsv.Size = New Size(118, 32)
        btnEksporApotekCsv.TabIndex = 8
        btnEksporApotekCsv.Text = "Ekspor CSV"

        btnCetakApotekPdf.Location = New Point(368, 48)
        btnCetakApotekPdf.Name = "btnCetakApotekPdf"
        btnCetakApotekPdf.Size = New Size(118, 32)
        btnCetakApotekPdf.TabIndex = 9
        btnCetakApotekPdf.Text = "Cetak PDF"

        ' pnlSpacerKiri
        pnlSpacerKiri.Dock = DockStyle.Top
        pnlSpacerKiri.Name = "pnlSpacerKiri"
        pnlSpacerKiri.Size = New Size(716, 12)

        ' pnlGridResep
        pnlGridResep.Controls.Add(dgvResep)
        pnlGridResep.Dock = DockStyle.Fill
        pnlGridResep.Name = "pnlGridResep"
        pnlGridResep.Padding = New Padding(12)
        pnlGridResep.Size = New Size(716, 536)

        ' dgvResep
        dgvResep.AllowUserToAddRows = False
        dgvResep.AllowUserToDeleteRows = False
        dgvResep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvResep.Columns.AddRange(New DataGridViewColumn() {colIdResep, colTglResep, colTglIso, colNoAntrean, colNamaPasien, colPoli, colStatusResep, colTotalHarga})
        dgvResep.Dock = DockStyle.Fill
        dgvResep.Name = "dgvResep"
        dgvResep.ReadOnly = True
        dgvResep.RowHeadersVisible = False
        dgvResep.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvResep.Size = New Size(692, 512)
        dgvResep.TabIndex = 0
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
        Controls.Add(pnlKiri)
        Controls.Add(pnlDetail)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmApotek"
        Text = "Medika — Apotek"

        CType(dgvDetailResep, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvResep, ComponentModel.ISupportInitialize).EndInit()
        pnlDetail.ResumeLayout(False)
        pnlDetail.PerformLayout()
        pnlFilter.ResumeLayout(False)
        pnlFilter.PerformLayout()
        pnlGridResep.ResumeLayout(False)
        pnlKiri.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlKiri As Panel
    Friend WithEvents pnlFilter As RoundedPanel
    Friend WithEvents pnlSpacerKiri As Panel
    Friend WithEvents pnlGridResep As RoundedPanel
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
    Friend WithEvents lblJudulDetail As Label
    Friend WithEvents lblInfoResep As Label
    Friend WithEvents dgvDetailResep As DataGridView
    Friend WithEvents colDetailObat As DataGridViewTextBoxColumn
    Friend WithEvents colDetailJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colDetailHarga As DataGridViewTextBoxColumn
    Friend WithEvents colDetailSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents colDetailStok As DataGridViewTextBoxColumn
    Friend WithEvents lblTotalResep As Label
    Friend WithEvents btnSiapkan As Guna2Button
    Friend WithEvents btnSelesaikan As Guna2Button
    Friend WithEvents btnBatalResep As Guna2Button
    Friend WithEvents btnCetakStrukObat As Guna2Button
    Friend WithEvents dlgSimpanStrukObat As SaveFileDialog
    Friend WithEvents dlgSimpanCsv As SaveFileDialog
    Friend WithEvents dlgSimpanPdf As SaveFileDialog
End Class
End Namespace
