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
        pnlEditor = New Panel()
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
        btnSimpan = New Button()
        btnUbah = New Button()
        btnHapus = New Button()
        btnBersihkan = New Button()
        pnlFilter = New Panel()
        lblDari = New Label()
        dtpDari = New DateTimePicker()
        lblSampai = New Label()
        dtpSampai = New DateTimePicker()
        lblFilterPoli = New Label()
        cmbFilterPoli = New ComboBox()
        lblCari = New Label()
        txtCari = New TextBox()
        btnTerapkanFilter = New Button()
        btnResetFilter = New Button()
        btnEksporCsv = New Button()
        btnCetakPdf = New Button()
        lblTotalData = New Label()
        lblTotalBiaya = New Label()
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
        dlgSimpanCsv = New SaveFileDialog()
        dlgSimpanPdf = New SaveFileDialog()
        errKunjungan = New ErrorProvider(components)
        CType(dgvKunjungan, ComponentModel.ISupportInitialize).BeginInit()
        CType(errKunjungan, ComponentModel.ISupportInitialize).BeginInit()
        pnlEditor.SuspendLayout()
        pnlFilter.SuspendLayout()
        SuspendLayout()
        pnlEditor.Controls.Add(btnBersihkan)
        pnlEditor.Controls.Add(btnHapus)
        pnlEditor.Controls.Add(btnUbah)
        pnlEditor.Controls.Add(btnSimpan)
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
        pnlEditor.Size = New Size(365, 700)
        lblAntrean.AutoSize = True
        lblAntrean.Location = New Point(14, 12)
        lblAntrean.Name = "lblAntrean"
        lblAntrean.Size = New Size(54, 19)
        lblAntrean.TabIndex = 0
        lblAntrean.Text = "Antrean"
        cmbAntrean.DropDownStyle = ComboBoxStyle.DropDownList
        cmbAntrean.Location = New Point(18, 36)
        cmbAntrean.Name = "cmbAntrean"
        cmbAntrean.Size = New Size(330, 25)
        cmbAntrean.TabIndex = 1
        lblPasienInfo.AutoSize = True
        lblPasienInfo.Location = New Point(14, 70)
        lblPasienInfo.Name = "lblPasienInfo"
        lblPasienInfo.Size = New Size(48, 19)
        lblPasienInfo.TabIndex = 2
        lblPasienInfo.Text = "Pasien"
        txtPasienInfo.Location = New Point(18, 94)
        txtPasienInfo.Name = "txtPasienInfo"
        txtPasienInfo.ReadOnly = True
        txtPasienInfo.Size = New Size(330, 25)
        txtPasienInfo.TabIndex = 3
        lblPoliInfo.AutoSize = True
        lblPoliInfo.Location = New Point(14, 128)
        lblPoliInfo.Name = "lblPoliInfo"
        lblPoliInfo.Size = New Size(30, 19)
        lblPoliInfo.TabIndex = 4
        lblPoliInfo.Text = "Poli"
        txtPoliInfo.Location = New Point(18, 152)
        txtPoliInfo.Name = "txtPoliInfo"
        txtPoliInfo.ReadOnly = True
        txtPoliInfo.Size = New Size(330, 25)
        txtPoliInfo.TabIndex = 5
        lblTglKunjungan.AutoSize = True
        lblTglKunjungan.Location = New Point(14, 186)
        lblTglKunjungan.Name = "lblTglKunjungan"
        lblTglKunjungan.Size = New Size(119, 19)
        lblTglKunjungan.TabIndex = 6
        lblTglKunjungan.Text = "Tanggal Kunjungan"
        dtpTglKunjungan.Format = DateTimePickerFormat.Short
        dtpTglKunjungan.Location = New Point(18, 210)
        dtpTglKunjungan.Name = "dtpTglKunjungan"
        dtpTglKunjungan.Size = New Size(330, 25)
        dtpTglKunjungan.TabIndex = 7
        lblKeluhan.AutoSize = True
        lblKeluhan.Location = New Point(14, 244)
        lblKeluhan.Name = "lblKeluhan"
        lblKeluhan.Size = New Size(59, 19)
        lblKeluhan.TabIndex = 8
        lblKeluhan.Text = "Keluhan"
        txtKeluhan.Location = New Point(18, 268)
        txtKeluhan.Multiline = True
        txtKeluhan.Name = "txtKeluhan"
        txtKeluhan.Size = New Size(330, 56)
        txtKeluhan.TabIndex = 9
        lblDiagnosa.AutoSize = True
        lblDiagnosa.Location = New Point(14, 330)
        lblDiagnosa.Name = "lblDiagnosa"
        lblDiagnosa.Size = New Size(68, 19)
        lblDiagnosa.TabIndex = 10
        lblDiagnosa.Text = "Diagnosa"
        txtDiagnosa.Location = New Point(18, 354)
        txtDiagnosa.Multiline = True
        txtDiagnosa.Name = "txtDiagnosa"
        txtDiagnosa.Size = New Size(330, 56)
        txtDiagnosa.TabIndex = 11
        lblTindakan.AutoSize = True
        lblTindakan.Location = New Point(14, 416)
        lblTindakan.Name = "lblTindakan"
        lblTindakan.Size = New Size(63, 19)
        lblTindakan.TabIndex = 12
        lblTindakan.Text = "Tindakan"
        txtTindakan.Location = New Point(18, 440)
        txtTindakan.Multiline = True
        txtTindakan.Name = "txtTindakan"
        txtTindakan.Size = New Size(330, 56)
        txtTindakan.TabIndex = 13
        lblBiaya.AutoSize = True
        lblBiaya.Location = New Point(14, 502)
        lblBiaya.Name = "lblBiaya"
        lblBiaya.Size = New Size(42, 19)
        lblBiaya.TabIndex = 14
        lblBiaya.Text = "Biaya"
        txtBiaya.Location = New Point(18, 526)
        txtBiaya.Name = "txtBiaya"
        txtBiaya.Size = New Size(330, 25)
        txtBiaya.TabIndex = 15
        txtBiaya.Text = "0"
        btnSimpan.Location = New Point(18, 568)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(155, 36)
        btnSimpan.TabIndex = 16
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        btnUbah.Enabled = False
        btnUbah.Location = New Point(190, 568)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(158, 36)
        btnUbah.TabIndex = 17
        btnUbah.Text = "Ubah"
        btnUbah.UseVisualStyleBackColor = True
        btnHapus.Enabled = False
        btnHapus.Location = New Point(18, 612)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(155, 36)
        btnHapus.TabIndex = 18
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        btnBersihkan.Location = New Point(190, 612)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(158, 36)
        btnBersihkan.TabIndex = 19
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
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
        pnlFilter.Size = New Size(795, 118)
        lblDari.AutoSize = True
        lblDari.Location = New Point(10, 12)
        lblDari.Name = "lblDari"
        lblDari.Size = New Size(33, 19)
        lblDari.TabIndex = 0
        lblDari.Text = "Dari"
        dtpDari.Format = DateTimePickerFormat.Short
        dtpDari.Location = New Point(50, 9)
        dtpDari.Name = "dtpDari"
        dtpDari.Size = New Size(130, 25)
        dtpDari.TabIndex = 1
        lblSampai.AutoSize = True
        lblSampai.Location = New Point(187, 12)
        lblSampai.Name = "lblSampai"
        lblSampai.Size = New Size(47, 19)
        lblSampai.TabIndex = 2
        lblSampai.Text = "Sampai"
        dtpSampai.Format = DateTimePickerFormat.Short
        dtpSampai.Location = New Point(238, 9)
        dtpSampai.Name = "dtpSampai"
        dtpSampai.Size = New Size(130, 25)
        dtpSampai.TabIndex = 3
        lblFilterPoli.AutoSize = True
        lblFilterPoli.Location = New Point(375, 12)
        lblFilterPoli.Name = "lblFilterPoli"
        lblFilterPoli.Size = New Size(30, 19)
        lblFilterPoli.TabIndex = 4
        lblFilterPoli.Text = "Poli"
        cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterPoli.Items.AddRange(New Object() {"Semua", "Umum", "Gigi", "Anak", "KIA", "Penyakit Dalam", "Mata"})
        cmbFilterPoli.Location = New Point(410, 9)
        cmbFilterPoli.Name = "cmbFilterPoli"
        cmbFilterPoli.Size = New Size(150, 25)
        cmbFilterPoli.TabIndex = 5
        lblCari.AutoSize = True
        lblCari.Location = New Point(10, 48)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(39, 19)
        lblCari.TabIndex = 6
        lblCari.Text = "Cari"
        txtCari.Location = New Point(50, 45)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(260, 25)
        txtCari.TabIndex = 7
        btnTerapkanFilter.Location = New Point(319, 43)
        btnTerapkanFilter.Name = "btnTerapkanFilter"
        btnTerapkanFilter.Size = New Size(104, 31)
        btnTerapkanFilter.TabIndex = 8
        btnTerapkanFilter.Text = "Terapkan"
        btnTerapkanFilter.UseVisualStyleBackColor = True
        btnResetFilter.Location = New Point(429, 43)
        btnResetFilter.Name = "btnResetFilter"
        btnResetFilter.Size = New Size(90, 31)
        btnResetFilter.TabIndex = 9
        btnResetFilter.Text = "Reset"
        btnResetFilter.UseVisualStyleBackColor = True
        btnEksporCsv.Location = New Point(526, 43)
        btnEksporCsv.Name = "btnEksporCsv"
        btnEksporCsv.Size = New Size(100, 31)
        btnEksporCsv.TabIndex = 10
        btnEksporCsv.Text = "Ekspor CSV"
        btnEksporCsv.UseVisualStyleBackColor = True
        btnCetakPdf.Location = New Point(633, 43)
        btnCetakPdf.Name = "btnCetakPdf"
        btnCetakPdf.Size = New Size(120, 31)
        btnCetakPdf.TabIndex = 11
        btnCetakPdf.Text = "Cetak PDF"
        btnCetakPdf.UseVisualStyleBackColor = True
        lblTotalData.AutoSize = True
        lblTotalData.Location = New Point(10, 83)
        lblTotalData.Name = "lblTotalData"
        lblTotalData.Size = New Size(85, 19)
        lblTotalData.TabIndex = 12
        lblTotalData.Text = "Total data: 0"
        lblTotalBiaya.AutoSize = True
        lblTotalBiaya.Location = New Point(150, 83)
        lblTotalBiaya.Name = "lblTotalBiaya"
        lblTotalBiaya.Size = New Size(108, 19)
        lblTotalBiaya.TabIndex = 13
        lblTotalBiaya.Text = "Total biaya: Rp0"
        dgvKunjungan.AllowUserToAddRows = False
        dgvKunjungan.AllowUserToDeleteRows = False
        dgvKunjungan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvKunjungan.Columns.AddRange(New DataGridViewColumn() {colIdKunjungan, colTgl, colNoAntrean, colNoRm, colNama, colPoli, colKeluhan, colDiagnosa, colTindakan, colBiaya})
        dgvKunjungan.Dock = DockStyle.Fill
        dgvKunjungan.Name = "dgvKunjungan"
        dgvKunjungan.ReadOnly = True
        dgvKunjungan.RowHeadersVisible = False
        dgvKunjungan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKunjungan.Size = New Size(795, 582)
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
        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 700)
        Controls.Add(dgvKunjungan)
        Controls.Add(pnlFilter)
        Controls.Add(pnlEditor)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(1080, 650)
        Name = "FrmKunjungan"
        Text = "Data Kunjungan"
        CType(dgvKunjungan, ComponentModel.ISupportInitialize).EndInit()
        CType(errKunjungan, ComponentModel.ISupportInitialize).EndInit()
        pnlFilter.ResumeLayout(False)
        pnlFilter.PerformLayout()
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents pnlEditor As Panel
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
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents pnlFilter As Panel
    Friend WithEvents lblDari As Label
    Friend WithEvents dtpDari As DateTimePicker
    Friend WithEvents lblSampai As Label
    Friend WithEvents dtpSampai As DateTimePicker
    Friend WithEvents lblFilterPoli As Label
    Friend WithEvents cmbFilterPoli As ComboBox
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnTerapkanFilter As Button
    Friend WithEvents btnResetFilter As Button
    Friend WithEvents btnEksporCsv As Button
    Friend WithEvents btnCetakPdf As Button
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
