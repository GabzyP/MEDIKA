Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPasien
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
        lblNoRm = New Label()
        txtNoRm = New TextBox()
        btnGenerateRm = New Guna2Button()
        lblNik = New Label()
        txtNik = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblTglLahir = New Label()
        dtpTglLahir = New DateTimePicker()
        grpJenisKelamin = New GroupBox()
        rdoLaki = New RadioButton()
        rdoPerempuan = New RadioButton()
        lblAlamat = New Label()
        txtAlamat = New TextBox()
        lblNoHp = New Label()
        txtNoHp = New TextBox()
        btnSimpan = New Guna2Button()
        btnUbah = New Guna2Button()
        btnHapus = New Guna2Button()
        btnBersihkan = New Guna2Button()
        pnlKanan = New Panel()
        pnlGridPasien = New RoundedPanel()
        dgvPasien = New DataGridView()
        colIdPasien = New DataGridViewTextBoxColumn()
        colNoRm = New DataGridViewTextBoxColumn()
        colNik = New DataGridViewTextBoxColumn()
        colNamaPasien = New DataGridViewTextBoxColumn()
        colTglLahir = New DataGridViewTextBoxColumn()
        colJenisKelamin = New DataGridViewTextBoxColumn()
        colAlamat = New DataGridViewTextBoxColumn()
        colNoHp = New DataGridViewTextBoxColumn()
        pnlSpacerGrid = New Panel()
        pnlGridAtas = New RoundedPanel()
        lblCari = New Label()
        txtCari = New TextBox()
        lblFilterJk = New Label()
        cmbFilterJk = New ComboBox()
        errPasien = New ErrorProvider(components)
        CType(dgvPasien, ComponentModel.ISupportInitialize).BeginInit()
        CType(errPasien, ComponentModel.ISupportInitialize).BeginInit()
        pnlEditor.SuspendLayout()
        grpJenisKelamin.SuspendLayout()
        pnlKanan.SuspendLayout()
        pnlGridPasien.SuspendLayout()
        pnlGridAtas.SuspendLayout()
        SuspendLayout()

        ' pnlEditor
        pnlEditor.Controls.Add(btnBersihkan)
        pnlEditor.Controls.Add(btnHapus)
        pnlEditor.Controls.Add(btnUbah)
        pnlEditor.Controls.Add(btnSimpan)
        pnlEditor.Controls.Add(lblNoHp)
        pnlEditor.Controls.Add(txtNoHp)
        pnlEditor.Controls.Add(txtAlamat)
        pnlEditor.Controls.Add(lblAlamat)
        pnlEditor.Controls.Add(grpJenisKelamin)
        pnlEditor.Controls.Add(dtpTglLahir)
        pnlEditor.Controls.Add(lblTglLahir)
        pnlEditor.Controls.Add(txtNama)
        pnlEditor.Controls.Add(lblNama)
        pnlEditor.Controls.Add(txtNik)
        pnlEditor.Controls.Add(lblNik)
        pnlEditor.Controls.Add(btnGenerateRm)
        pnlEditor.Controls.Add(txtNoRm)
        pnlEditor.Controls.Add(lblNoRm)
        pnlEditor.Dock = DockStyle.Left
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(352, 640)

        lblNoRm.AutoSize = True
        lblNoRm.BackColor = Color.Transparent
        lblNoRm.Location = New Point(16, 16)
        lblNoRm.Name = "lblNoRm"
        lblNoRm.Size = New Size(96, 19)
        lblNoRm.TabIndex = 0
        lblNoRm.Text = "No. Rekam Medis"

        txtNoRm.Location = New Point(16, 38)
        txtNoRm.Name = "txtNoRm"
        txtNoRm.Size = New Size(200, 25)
        txtNoRm.TabIndex = 1

        btnGenerateRm.Location = New Point(224, 34)
        btnGenerateRm.Name = "btnGenerateRm"
        btnGenerateRm.Size = New Size(110, 32)
        btnGenerateRm.TabIndex = 2
        btnGenerateRm.Text = "Buat No RM"

        lblNik.AutoSize = True
        lblNik.BackColor = Color.Transparent
        lblNik.Location = New Point(16, 74)
        lblNik.Name = "lblNik"
        lblNik.Size = New Size(30, 19)
        lblNik.TabIndex = 3
        lblNik.Text = "NIK"

        txtNik.Location = New Point(16, 96)
        txtNik.MaxLength = 16
        txtNik.Name = "txtNik"
        txtNik.Size = New Size(318, 25)
        txtNik.TabIndex = 4

        lblNama.AutoSize = True
        lblNama.BackColor = Color.Transparent
        lblNama.Location = New Point(16, 132)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(91, 19)
        lblNama.TabIndex = 5
        lblNama.Text = "Nama Pasien"

        txtNama.Location = New Point(16, 154)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(318, 25)
        txtNama.TabIndex = 6

        lblTglLahir.AutoSize = True
        lblTglLahir.BackColor = Color.Transparent
        lblTglLahir.Location = New Point(16, 190)
        lblTglLahir.Name = "lblTglLahir"
        lblTglLahir.Size = New Size(83, 19)
        lblTglLahir.TabIndex = 7
        lblTglLahir.Text = "Tanggal Lahir"

        dtpTglLahir.Format = DateTimePickerFormat.Custom
        dtpTglLahir.CustomFormat = "dd MMMM yyyy"
        dtpTglLahir.Location = New Point(16, 212)
        dtpTglLahir.MaxDate = Date.Today
        dtpTglLahir.Name = "dtpTglLahir"
        dtpTglLahir.Size = New Size(318, 25)
        dtpTglLahir.TabIndex = 8

        grpJenisKelamin.BackColor = Color.Transparent
        grpJenisKelamin.Controls.Add(rdoPerempuan)
        grpJenisKelamin.Controls.Add(rdoLaki)
        grpJenisKelamin.Location = New Point(16, 248)
        grpJenisKelamin.Name = "grpJenisKelamin"
        grpJenisKelamin.Size = New Size(318, 56)
        grpJenisKelamin.TabIndex = 9
        grpJenisKelamin.TabStop = False
        grpJenisKelamin.Text = "Jenis Kelamin"

        rdoLaki.AutoSize = True
        rdoLaki.Location = New Point(14, 23)
        rdoLaki.Name = "rdoLaki"
        rdoLaki.Size = New Size(79, 23)
        rdoLaki.TabIndex = 0
        rdoLaki.TabStop = True
        rdoLaki.Text = "Laki-laki"
        rdoLaki.UseVisualStyleBackColor = False

        rdoPerempuan.AutoSize = True
        rdoPerempuan.Location = New Point(136, 23)
        rdoPerempuan.Name = "rdoPerempuan"
        rdoPerempuan.Size = New Size(95, 23)
        rdoPerempuan.TabIndex = 1
        rdoPerempuan.TabStop = True
        rdoPerempuan.Text = "Perempuan"
        rdoPerempuan.UseVisualStyleBackColor = False

        lblAlamat.AutoSize = True
        lblAlamat.BackColor = Color.Transparent
        lblAlamat.Location = New Point(16, 312)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(49, 19)
        lblAlamat.TabIndex = 10
        lblAlamat.Text = "Alamat"

        txtAlamat.Location = New Point(16, 334)
        txtAlamat.Multiline = True
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(318, 56)
        txtAlamat.TabIndex = 11

        lblNoHp.AutoSize = True
        lblNoHp.BackColor = Color.Transparent
        lblNoHp.Location = New Point(16, 400)
        lblNoHp.Name = "lblNoHp"
        lblNoHp.Size = New Size(49, 19)
        lblNoHp.TabIndex = 12
        lblNoHp.Text = "No. HP"

        txtNoHp.Location = New Point(16, 422)
        txtNoHp.Name = "txtNoHp"
        txtNoHp.Size = New Size(318, 25)
        txtNoHp.TabIndex = 13

        btnSimpan.Location = New Point(16, 468)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(153, 36)
        btnSimpan.TabIndex = 14
        btnSimpan.Text = "Simpan"

        btnUbah.Enabled = False
        btnUbah.Location = New Point(181, 468)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(153, 36)
        btnUbah.TabIndex = 15
        btnUbah.Text = "Ubah"

        btnHapus.Enabled = False
        btnHapus.Location = New Point(16, 514)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(153, 36)
        btnHapus.TabIndex = 16
        btnHapus.Text = "Hapus"

        btnBersihkan.Location = New Point(181, 514)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(153, 36)
        btnBersihkan.TabIndex = 17
        btnBersihkan.Text = "Bersihkan"

        ' pnlKanan
        pnlKanan.Controls.Add(pnlGridPasien)
        pnlKanan.Controls.Add(pnlSpacerGrid)
        pnlKanan.Controls.Add(pnlGridAtas)
        pnlKanan.Dock = DockStyle.Fill
        pnlKanan.Name = "pnlKanan"
        pnlKanan.Padding = New Padding(16, 0, 0, 0)
        pnlKanan.Size = New Size(808, 640)

        ' pnlGridAtas
        pnlGridAtas.Controls.Add(cmbFilterJk)
        pnlGridAtas.Controls.Add(lblFilterJk)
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

        lblFilterJk.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblFilterJk.AutoSize = True
        lblFilterJk.BackColor = Color.Transparent
        lblFilterJk.Location = New Point(496, 18)
        lblFilterJk.Name = "lblFilterJk"
        lblFilterJk.Size = New Size(86, 19)
        lblFilterJk.TabIndex = 2
        lblFilterJk.Text = "Jenis Kelamin"

        cmbFilterJk.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cmbFilterJk.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterJk.Items.AddRange(New Object() {"Semua", "Laki-laki", "Perempuan"})
        cmbFilterJk.Location = New Point(590, 15)
        cmbFilterJk.Name = "cmbFilterJk"
        cmbFilterJk.Size = New Size(186, 25)
        cmbFilterJk.TabIndex = 3

        ' pnlSpacerGrid
        pnlSpacerGrid.Dock = DockStyle.Top
        pnlSpacerGrid.Name = "pnlSpacerGrid"
        pnlSpacerGrid.Size = New Size(792, 12)

        ' pnlGridPasien
        pnlGridPasien.Controls.Add(dgvPasien)
        pnlGridPasien.Dock = DockStyle.Fill
        pnlGridPasien.Name = "pnlGridPasien"
        pnlGridPasien.Padding = New Padding(12)
        pnlGridPasien.Size = New Size(792, 572)

        ' dgvPasien
        dgvPasien.AllowUserToAddRows = False
        dgvPasien.AllowUserToDeleteRows = False
        dgvPasien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPasien.Columns.AddRange(New DataGridViewColumn() {colIdPasien, colNoRm, colNik, colNamaPasien, colTglLahir, colJenisKelamin, colAlamat, colNoHp})
        dgvPasien.Dock = DockStyle.Fill
        dgvPasien.Name = "dgvPasien"
        dgvPasien.ReadOnly = True
        dgvPasien.RowHeadersVisible = False
        dgvPasien.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPasien.Size = New Size(768, 548)
        dgvPasien.TabIndex = 1
        colIdPasien.DataPropertyName = "id_pasien"
        colIdPasien.HeaderText = "ID"
        colIdPasien.Name = "colIdPasien"
        colIdPasien.Visible = False
        colNoRm.DataPropertyName = "no_rm"
        colNoRm.HeaderText = "No RM"
        colNoRm.Name = "colNoRm"
        colNik.DataPropertyName = "nik"
        colNik.HeaderText = "NIK"
        colNik.Name = "colNik"
        colNamaPasien.DataPropertyName = "nama_pasien"
        colNamaPasien.HeaderText = "Nama"
        colNamaPasien.Name = "colNamaPasien"
        colTglLahir.DataPropertyName = "tgl_lahir"
        colTglLahir.HeaderText = "Tanggal Lahir"
        colTglLahir.Name = "colTglLahir"
        colJenisKelamin.DataPropertyName = "jenis_kelamin"
        colJenisKelamin.HeaderText = "Jenis Kelamin"
        colJenisKelamin.Name = "colJenisKelamin"
        colAlamat.DataPropertyName = "alamat"
        colAlamat.HeaderText = "Alamat"
        colAlamat.Name = "colAlamat"
        colNoHp.DataPropertyName = "no_hp"
        colNoHp.HeaderText = "No HP"
        colNoHp.Name = "colNoHp"

        errPasien.ContainerControl = Me

        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 640)
        Controls.Add(pnlKanan)
        Controls.Add(pnlEditor)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmPasien"
        Text = "Medika — Data Pasien"

        CType(dgvPasien, ComponentModel.ISupportInitialize).EndInit()
        CType(errPasien, ComponentModel.ISupportInitialize).EndInit()
        pnlGridAtas.ResumeLayout(False)
        pnlGridAtas.PerformLayout()
        pnlGridPasien.ResumeLayout(False)
        pnlKanan.ResumeLayout(False)
        grpJenisKelamin.ResumeLayout(False)
        grpJenisKelamin.PerformLayout()
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlEditor As RoundedPanel
    Friend WithEvents lblNoRm As Label
    Friend WithEvents txtNoRm As TextBox
    Friend WithEvents btnGenerateRm As Guna2Button
    Friend WithEvents lblNik As Label
    Friend WithEvents txtNik As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblTglLahir As Label
    Friend WithEvents dtpTglLahir As DateTimePicker
    Friend WithEvents grpJenisKelamin As GroupBox
    Friend WithEvents rdoLaki As RadioButton
    Friend WithEvents rdoPerempuan As RadioButton
    Friend WithEvents lblAlamat As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents lblNoHp As Label
    Friend WithEvents txtNoHp As TextBox
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnUbah As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents pnlKanan As Panel
    Friend WithEvents pnlGridAtas As RoundedPanel
    Friend WithEvents pnlSpacerGrid As Panel
    Friend WithEvents pnlGridPasien As RoundedPanel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterJk As Label
    Friend WithEvents cmbFilterJk As ComboBox
    Friend WithEvents dgvPasien As DataGridView
    Friend WithEvents colIdPasien As DataGridViewTextBoxColumn
    Friend WithEvents colNoRm As DataGridViewTextBoxColumn
    Friend WithEvents colNik As DataGridViewTextBoxColumn
    Friend WithEvents colNamaPasien As DataGridViewTextBoxColumn
    Friend WithEvents colTglLahir As DataGridViewTextBoxColumn
    Friend WithEvents colJenisKelamin As DataGridViewTextBoxColumn
    Friend WithEvents colAlamat As DataGridViewTextBoxColumn
    Friend WithEvents colNoHp As DataGridViewTextBoxColumn
    Friend WithEvents errPasien As ErrorProvider
End Class
End Namespace
