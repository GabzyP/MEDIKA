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
        pnlEditor = New RoundedPanel()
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
        pnlKanan = New Panel()
        pnlGridObat = New RoundedPanel()
        dgvObat = New DataGridView()
        colIdObat = New DataGridViewTextBoxColumn()
        colKodeObat = New DataGridViewTextBoxColumn()
        colNamaObat = New DataGridViewTextBoxColumn()
        colSatuan = New DataGridViewTextBoxColumn()
        colStok = New DataGridViewTextBoxColumn()
        colStokMinimum = New DataGridViewTextBoxColumn()
        colHarga = New DataGridViewTextBoxColumn()
        colKedaluwarsa = New DataGridViewTextBoxColumn()
        colKedaluwarsaIso = New DataGridViewTextBoxColumn()
        pnlSpacerGrid = New Panel()
        pnlGridAtas = New RoundedPanel()
        lblCari = New Label()
        txtCari = New TextBox()
        lblFilterStatus = New Label()
        cmbFilterStatus = New ComboBox()
        errObat = New ErrorProvider(components)
        CType(dgvObat, ComponentModel.ISupportInitialize).BeginInit()
        CType(errObat, ComponentModel.ISupportInitialize).BeginInit()
        pnlEditor.SuspendLayout()
        pnlKanan.SuspendLayout()
        pnlGridObat.SuspendLayout()
        pnlGridAtas.SuspendLayout()
        SuspendLayout()

        ' pnlEditor
        pnlEditor.AutoScroll = True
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
        pnlEditor.Dock = DockStyle.Left
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(352, 640)

        lblKodeObat.AutoSize = True
        lblKodeObat.BackColor = Color.Transparent
        lblKodeObat.Location = New Point(16, 16)
        lblKodeObat.Name = "lblKodeObat"
        lblKodeObat.Size = New Size(76, 19)
        lblKodeObat.TabIndex = 0
        lblKodeObat.Text = "Kode Obat"

        txtKodeObat.Location = New Point(16, 38)
        txtKodeObat.Name = "txtKodeObat"
        txtKodeObat.PlaceholderText = "OBT-001"
        txtKodeObat.Size = New Size(318, 25)
        txtKodeObat.TabIndex = 1

        lblNamaObat.AutoSize = True
        lblNamaObat.BackColor = Color.Transparent
        lblNamaObat.Location = New Point(16, 74)
        lblNamaObat.Name = "lblNamaObat"
        lblNamaObat.Size = New Size(82, 19)
        lblNamaObat.TabIndex = 2
        lblNamaObat.Text = "Nama Obat"

        txtNamaObat.Location = New Point(16, 96)
        txtNamaObat.Name = "txtNamaObat"
        txtNamaObat.Size = New Size(318, 25)
        txtNamaObat.TabIndex = 3

        lblSatuan.AutoSize = True
        lblSatuan.BackColor = Color.Transparent
        lblSatuan.Location = New Point(16, 132)
        lblSatuan.Name = "lblSatuan"
        lblSatuan.Size = New Size(52, 19)
        lblSatuan.TabIndex = 4
        lblSatuan.Text = "Satuan"

        cmbSatuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSatuan.Items.AddRange(New Object() {"Tablet", "Kapsul", "Sirup", "Botol", "Sachet", "Pcs"})
        cmbSatuan.Location = New Point(16, 154)
        cmbSatuan.Name = "cmbSatuan"
        cmbSatuan.Size = New Size(318, 25)
        cmbSatuan.TabIndex = 5

        lblStok.AutoSize = True
        lblStok.BackColor = Color.Transparent
        lblStok.Location = New Point(16, 190)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(36, 19)
        lblStok.TabIndex = 6
        lblStok.Text = "Stok"

        txtStok.Location = New Point(16, 212)
        txtStok.Name = "txtStok"
        txtStok.ReadOnly = True
        txtStok.Size = New Size(153, 25)
        txtStok.TabIndex = 7
        txtStok.TabStop = False
        txtStok.Text = "0"

        lblStokMin.AutoSize = True
        lblStokMin.BackColor = Color.Transparent
        lblStokMin.Location = New Point(181, 190)
        lblStokMin.Name = "lblStokMin"
        lblStokMin.Size = New Size(96, 19)
        lblStokMin.TabIndex = 8
        lblStokMin.Text = "Stok Minimum"

        txtStokMin.Location = New Point(181, 212)
        txtStokMin.Name = "txtStokMin"
        txtStokMin.Size = New Size(153, 25)
        txtStokMin.TabIndex = 9
        txtStokMin.Text = "10"

        lblHarga.AutoSize = True
        lblHarga.BackColor = Color.Transparent
        lblHarga.Location = New Point(16, 248)
        lblHarga.Name = "lblHarga"
        lblHarga.Size = New Size(86, 19)
        lblHarga.TabIndex = 10
        lblHarga.Text = "Harga Satuan"

        txtHarga.Location = New Point(16, 270)
        txtHarga.Name = "txtHarga"
        txtHarga.Size = New Size(318, 25)
        txtHarga.TabIndex = 11
        txtHarga.Text = "0"

        lblKedaluwarsa.AutoSize = True
        lblKedaluwarsa.BackColor = Color.Transparent
        lblKedaluwarsa.Location = New Point(16, 306)
        lblKedaluwarsa.Name = "lblKedaluwarsa"
        lblKedaluwarsa.Size = New Size(128, 19)
        lblKedaluwarsa.TabIndex = 12
        lblKedaluwarsa.Text = "Tanggal Kedaluwarsa"

        dtpKedaluwarsa.Format = DateTimePickerFormat.Short
        dtpKedaluwarsa.Location = New Point(16, 328)
        dtpKedaluwarsa.Name = "dtpKedaluwarsa"
        dtpKedaluwarsa.Size = New Size(318, 25)
        dtpKedaluwarsa.TabIndex = 13

        btnSimpan.Location = New Point(16, 372)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(153, 36)
        btnSimpan.TabIndex = 14
        btnSimpan.Text = "Simpan"

        btnUbah.Enabled = False
        btnUbah.Location = New Point(181, 372)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(153, 36)
        btnUbah.TabIndex = 15
        btnUbah.Text = "Ubah"

        btnHapus.Enabled = False
        btnHapus.Location = New Point(16, 418)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(153, 36)
        btnHapus.TabIndex = 16
        btnHapus.Text = "Hapus"

        btnBersihkan.Location = New Point(181, 418)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(153, 36)
        btnBersihkan.TabIndex = 17
        btnBersihkan.Text = "Bersihkan"

        btnObatMasuk.Enabled = False
        btnObatMasuk.Location = New Point(16, 464)
        btnObatMasuk.Name = "btnObatMasuk"
        btnObatMasuk.Size = New Size(318, 36)
        btnObatMasuk.TabIndex = 18
        btnObatMasuk.Text = "Obat Masuk"

        ' pnlKanan
        pnlKanan.Controls.Add(pnlGridObat)
        pnlKanan.Controls.Add(pnlSpacerGrid)
        pnlKanan.Controls.Add(pnlGridAtas)
        pnlKanan.Dock = DockStyle.Fill
        pnlKanan.Name = "pnlKanan"
        pnlKanan.Padding = New Padding(16, 0, 0, 0)
        pnlKanan.Size = New Size(808, 640)

        ' pnlGridAtas
        pnlGridAtas.Controls.Add(cmbFilterStatus)
        pnlGridAtas.Controls.Add(lblFilterStatus)
        pnlGridAtas.Controls.Add(txtCari)
        pnlGridAtas.Controls.Add(lblCari)
        pnlGridAtas.Dock = DockStyle.Top
        pnlGridAtas.Name = "pnlGridAtas"
        pnlGridAtas.Size = New Size(792, 56)

        lblCari.AutoSize = True
        lblCari.BackColor = Color.Transparent
        lblCari.Location = New Point(16, 18)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(39, 19)
        lblCari.TabIndex = 0
        lblCari.Text = "Cari"

        txtCari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtCari.Location = New Point(64, 15)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(412, 25)
        txtCari.TabIndex = 1

        lblFilterStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblFilterStatus.AutoSize = True
        lblFilterStatus.BackColor = Color.Transparent
        lblFilterStatus.Location = New Point(496, 18)
        lblFilterStatus.Name = "lblFilterStatus"
        lblFilterStatus.Size = New Size(45, 19)
        lblFilterStatus.TabIndex = 2
        lblFilterStatus.Text = "Filter"

        cmbFilterStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Stok Menipis", "Mendekati Kedaluwarsa", "Kedaluwarsa"})
        cmbFilterStatus.Location = New Point(550, 15)
        cmbFilterStatus.Name = "cmbFilterStatus"
        cmbFilterStatus.Size = New Size(226, 25)
        cmbFilterStatus.TabIndex = 3

        ' pnlSpacerGrid
        pnlSpacerGrid.Dock = DockStyle.Top
        pnlSpacerGrid.Name = "pnlSpacerGrid"
        pnlSpacerGrid.Size = New Size(792, 12)

        ' pnlGridObat
        pnlGridObat.Controls.Add(dgvObat)
        pnlGridObat.Dock = DockStyle.Fill
        pnlGridObat.Name = "pnlGridObat"
        pnlGridObat.Padding = New Padding(12)
        pnlGridObat.Size = New Size(792, 572)

        ' dgvObat
        dgvObat.AllowUserToAddRows = False
        dgvObat.AllowUserToDeleteRows = False
        dgvObat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvObat.Columns.AddRange(New DataGridViewColumn() {colIdObat, colKodeObat, colNamaObat, colSatuan, colStok, colStokMinimum, colHarga, colKedaluwarsa, colKedaluwarsaIso})
        dgvObat.Dock = DockStyle.Fill
        dgvObat.Name = "dgvObat"
        dgvObat.ReadOnly = True
        dgvObat.RowHeadersVisible = False
        dgvObat.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvObat.Size = New Size(768, 548)
        dgvObat.TabIndex = 1
        colIdObat.DataPropertyName = "id_obat"
        colIdObat.HeaderText = "ID"
        colIdObat.Name = "colIdObat"
        colIdObat.Visible = False
        colKodeObat.DataPropertyName = "kode_obat"
        colKodeObat.HeaderText = "Kode"
        colKodeObat.Name = "colKodeObat"
        colNamaObat.DataPropertyName = "nama_obat"
        colNamaObat.HeaderText = "Nama Obat"
        colNamaObat.Name = "colNamaObat"
        colSatuan.DataPropertyName = "satuan"
        colSatuan.HeaderText = "Satuan"
        colSatuan.Name = "colSatuan"
        colStok.DataPropertyName = "stok"
        colStok.HeaderText = "Stok"
        colStok.Name = "colStok"
        colStokMinimum.DataPropertyName = "stok_minimum"
        colStokMinimum.HeaderText = "Min"
        colStokMinimum.Name = "colStokMinimum"
        colHarga.DataPropertyName = "harga"
        colHarga.HeaderText = "Harga"
        colHarga.Name = "colHarga"
        colKedaluwarsa.DataPropertyName = "tgl_kedaluwarsa_tampil"
        colKedaluwarsa.HeaderText = "Kedaluwarsa"
        colKedaluwarsa.Name = "colKedaluwarsa"
        colKedaluwarsaIso.DataPropertyName = "tgl_kedaluwarsa"
        colKedaluwarsaIso.HeaderText = "ISO"
        colKedaluwarsaIso.Name = "colKedaluwarsaIso"
        colKedaluwarsaIso.Visible = False

        errObat.ContainerControl = Me

        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 640)
        Controls.Add(pnlKanan)
        Controls.Add(pnlEditor)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmObat"
        Text = "Medika — Data Obat"

        CType(dgvObat, ComponentModel.ISupportInitialize).EndInit()
        CType(errObat, ComponentModel.ISupportInitialize).EndInit()
        pnlGridAtas.ResumeLayout(False)
        pnlGridAtas.PerformLayout()
        pnlGridObat.ResumeLayout(False)
        pnlKanan.ResumeLayout(False)
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlEditor As RoundedPanel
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
    Friend WithEvents pnlKanan As Panel
    Friend WithEvents pnlGridAtas As RoundedPanel
    Friend WithEvents pnlSpacerGrid As Panel
    Friend WithEvents pnlGridObat As RoundedPanel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterStatus As Label
    Friend WithEvents cmbFilterStatus As ComboBox
    Friend WithEvents dgvObat As DataGridView
    Friend WithEvents colIdObat As DataGridViewTextBoxColumn
    Friend WithEvents colKodeObat As DataGridViewTextBoxColumn
    Friend WithEvents colNamaObat As DataGridViewTextBoxColumn
    Friend WithEvents colSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colStok As DataGridViewTextBoxColumn
    Friend WithEvents colStokMinimum As DataGridViewTextBoxColumn
    Friend WithEvents colHarga As DataGridViewTextBoxColumn
    Friend WithEvents colKedaluwarsa As DataGridViewTextBoxColumn
    Friend WithEvents colKedaluwarsaIso As DataGridViewTextBoxColumn
    Friend WithEvents errObat As ErrorProvider
End Class
End Namespace
