Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDokter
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
        lblNamaDokter = New Label()
        txtNamaDokter = New TextBox()
        lblPoli = New Label()
        cmbPoli = New ComboBox()
        lblJadwalHari = New Label()
        txtJadwalHari = New TextBox()
        lblJamMulai = New Label()
        txtJamMulai = New TextBox()
        lblJamSelesai = New Label()
        txtJamSelesai = New TextBox()
        chkAktif = New CheckBox()
        btnSimpan = New Guna2Button()
        btnUbah = New Guna2Button()
        btnHapus = New Guna2Button()
        btnBersihkan = New Guna2Button()
        pnlKanan = New Panel()
        pnlGridDokter = New RoundedPanel()
        dgvDokter = New DataGridView()
        colIdDokter = New DataGridViewTextBoxColumn()
        colNamaDokter = New DataGridViewTextBoxColumn()
        colPoli = New DataGridViewTextBoxColumn()
        colJadwalHari = New DataGridViewTextBoxColumn()
        colJamMulai = New DataGridViewTextBoxColumn()
        colJamSelesai = New DataGridViewTextBoxColumn()
        colStatusAktif = New DataGridViewTextBoxColumn()
        pnlSpacerGrid = New Panel()
        pnlGridAtas = New RoundedPanel()
        lblCari = New Label()
        txtCari = New TextBox()
        lblFilterPoli = New Label()
        cmbFilterPoli = New ComboBox()
        errDokter = New ErrorProvider(components)
        CType(dgvDokter, ComponentModel.ISupportInitialize).BeginInit()
        CType(errDokter, ComponentModel.ISupportInitialize).BeginInit()
        pnlEditor.SuspendLayout()
        pnlKanan.SuspendLayout()
        pnlGridDokter.SuspendLayout()
        pnlGridAtas.SuspendLayout()
        SuspendLayout()

        ' pnlEditor
        pnlEditor.Controls.Add(btnBersihkan)
        pnlEditor.Controls.Add(btnHapus)
        pnlEditor.Controls.Add(btnUbah)
        pnlEditor.Controls.Add(btnSimpan)
        pnlEditor.Controls.Add(chkAktif)
        pnlEditor.Controls.Add(txtJamSelesai)
        pnlEditor.Controls.Add(lblJamSelesai)
        pnlEditor.Controls.Add(txtJamMulai)
        pnlEditor.Controls.Add(lblJamMulai)
        pnlEditor.Controls.Add(txtJadwalHari)
        pnlEditor.Controls.Add(lblJadwalHari)
        pnlEditor.Controls.Add(cmbPoli)
        pnlEditor.Controls.Add(lblPoli)
        pnlEditor.Controls.Add(txtNamaDokter)
        pnlEditor.Controls.Add(lblNamaDokter)
        pnlEditor.Dock = DockStyle.Left
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(352, 640)

        lblNamaDokter.AutoSize = True
        lblNamaDokter.BackColor = Color.Transparent
        lblNamaDokter.Location = New Point(16, 16)
        lblNamaDokter.Name = "lblNamaDokter"
        lblNamaDokter.Size = New Size(94, 19)
        lblNamaDokter.TabIndex = 0
        lblNamaDokter.Text = "Nama Dokter"

        txtNamaDokter.Location = New Point(16, 38)
        txtNamaDokter.Name = "txtNamaDokter"
        txtNamaDokter.Size = New Size(318, 25)
        txtNamaDokter.TabIndex = 1

        lblPoli.AutoSize = True
        lblPoli.BackColor = Color.Transparent
        lblPoli.Location = New Point(16, 74)
        lblPoli.Name = "lblPoli"
        lblPoli.Size = New Size(30, 19)
        lblPoli.TabIndex = 2
        lblPoli.Text = "Poli"

        cmbPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPoli.Location = New Point(16, 96)
        cmbPoli.Name = "cmbPoli"
        cmbPoli.Size = New Size(318, 25)
        cmbPoli.TabIndex = 3

        lblJadwalHari.AutoSize = True
        lblJadwalHari.BackColor = Color.Transparent
        lblJadwalHari.Location = New Point(16, 132)
        lblJadwalHari.Name = "lblJadwalHari"
        lblJadwalHari.Size = New Size(82, 19)
        lblJadwalHari.TabIndex = 4
        lblJadwalHari.Text = "Jadwal Hari"

        txtJadwalHari.Location = New Point(16, 154)
        txtJadwalHari.Name = "txtJadwalHari"
        txtJadwalHari.PlaceholderText = "Senin-Jumat"
        txtJadwalHari.Size = New Size(318, 25)
        txtJadwalHari.TabIndex = 5

        lblJamMulai.AutoSize = True
        lblJamMulai.BackColor = Color.Transparent
        lblJamMulai.Location = New Point(16, 190)
        lblJamMulai.Name = "lblJamMulai"
        lblJamMulai.Size = New Size(72, 19)
        lblJamMulai.TabIndex = 6
        lblJamMulai.Text = "Jam Mulai"

        txtJamMulai.Location = New Point(16, 212)
        txtJamMulai.Name = "txtJamMulai"
        txtJamMulai.PlaceholderText = "08:00"
        txtJamMulai.Size = New Size(153, 25)
        txtJamMulai.TabIndex = 7

        lblJamSelesai.AutoSize = True
        lblJamSelesai.BackColor = Color.Transparent
        lblJamSelesai.Location = New Point(181, 190)
        lblJamSelesai.Name = "lblJamSelesai"
        lblJamSelesai.Size = New Size(82, 19)
        lblJamSelesai.TabIndex = 8
        lblJamSelesai.Text = "Jam Selesai"

        txtJamSelesai.Location = New Point(181, 212)
        txtJamSelesai.Name = "txtJamSelesai"
        txtJamSelesai.PlaceholderText = "14:00"
        txtJamSelesai.Size = New Size(153, 25)
        txtJamSelesai.TabIndex = 9

        chkAktif.AutoSize = True
        chkAktif.BackColor = Color.Transparent
        chkAktif.Checked = True
        chkAktif.Location = New Point(16, 252)
        chkAktif.Name = "chkAktif"
        chkAktif.Size = New Size(105, 23)
        chkAktif.TabIndex = 10
        chkAktif.Text = "Dokter Aktif"
        chkAktif.UseVisualStyleBackColor = False

        btnSimpan.Location = New Point(16, 294)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(153, 36)
        btnSimpan.TabIndex = 11
        btnSimpan.Text = "Simpan"

        btnUbah.Enabled = False
        btnUbah.Location = New Point(181, 294)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(153, 36)
        btnUbah.TabIndex = 12
        btnUbah.Text = "Ubah"

        btnHapus.Enabled = False
        btnHapus.Location = New Point(16, 340)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(153, 36)
        btnHapus.TabIndex = 13
        btnHapus.Text = "Hapus"

        btnBersihkan.Location = New Point(181, 340)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(153, 36)
        btnBersihkan.TabIndex = 14
        btnBersihkan.Text = "Bersihkan"

        ' pnlKanan
        pnlKanan.Controls.Add(pnlGridDokter)
        pnlKanan.Controls.Add(pnlSpacerGrid)
        pnlKanan.Controls.Add(pnlGridAtas)
        pnlKanan.Dock = DockStyle.Fill
        pnlKanan.Name = "pnlKanan"
        pnlKanan.Padding = New Padding(16, 0, 0, 0)
        pnlKanan.Size = New Size(808, 640)

        ' pnlGridAtas
        pnlGridAtas.Controls.Add(cmbFilterPoli)
        pnlGridAtas.Controls.Add(lblFilterPoli)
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
        txtCari.Size = New Size(452, 25)
        txtCari.TabIndex = 1

        lblFilterPoli.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblFilterPoli.AutoSize = True
        lblFilterPoli.BackColor = Color.Transparent
        lblFilterPoli.Location = New Point(536, 18)
        lblFilterPoli.Name = "lblFilterPoli"
        lblFilterPoli.Size = New Size(30, 19)
        lblFilterPoli.TabIndex = 2
        lblFilterPoli.Text = "Poli"

        cmbFilterPoli.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterPoli.Location = New Point(574, 15)
        cmbFilterPoli.Name = "cmbFilterPoli"
        cmbFilterPoli.Size = New Size(202, 25)
        cmbFilterPoli.TabIndex = 3

        ' pnlSpacerGrid
        pnlSpacerGrid.Dock = DockStyle.Top
        pnlSpacerGrid.Name = "pnlSpacerGrid"
        pnlSpacerGrid.Size = New Size(792, 12)

        ' pnlGridDokter
        pnlGridDokter.Controls.Add(dgvDokter)
        pnlGridDokter.Dock = DockStyle.Fill
        pnlGridDokter.Name = "pnlGridDokter"
        pnlGridDokter.Padding = New Padding(12)
        pnlGridDokter.Size = New Size(792, 572)

        ' dgvDokter
        dgvDokter.AllowUserToAddRows = False
        dgvDokter.AllowUserToDeleteRows = False
        dgvDokter.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDokter.Columns.AddRange(New DataGridViewColumn() {colIdDokter, colNamaDokter, colPoli, colJadwalHari, colJamMulai, colJamSelesai, colStatusAktif})
        dgvDokter.Dock = DockStyle.Fill
        dgvDokter.Name = "dgvDokter"
        dgvDokter.ReadOnly = True
        dgvDokter.RowHeadersVisible = False
        dgvDokter.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDokter.Size = New Size(768, 548)
        dgvDokter.TabIndex = 1
        colIdDokter.DataPropertyName = "id_dokter"
        colIdDokter.HeaderText = "ID"
        colIdDokter.Name = "colIdDokter"
        colIdDokter.Visible = False
        colNamaDokter.DataPropertyName = "nama_dokter"
        colNamaDokter.HeaderText = "Nama Dokter"
        colNamaDokter.Name = "colNamaDokter"
        colPoli.DataPropertyName = "poli"
        colPoli.HeaderText = "Poli"
        colPoli.Name = "colPoli"
        colJadwalHari.DataPropertyName = "jadwal_hari"
        colJadwalHari.HeaderText = "Jadwal Hari"
        colJadwalHari.Name = "colJadwalHari"
        colJamMulai.DataPropertyName = "jam_mulai"
        colJamMulai.HeaderText = "Mulai"
        colJamMulai.Name = "colJamMulai"
        colJamSelesai.DataPropertyName = "jam_selesai"
        colJamSelesai.HeaderText = "Selesai"
        colJamSelesai.Name = "colJamSelesai"
        colStatusAktif.DataPropertyName = "status_aktif"
        colStatusAktif.HeaderText = "Status"
        colStatusAktif.Name = "colStatusAktif"

        errDokter.ContainerControl = Me

        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 640)
        Controls.Add(pnlKanan)
        Controls.Add(pnlEditor)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmDokter"
        Text = "Medika — Data Dokter"

        CType(dgvDokter, ComponentModel.ISupportInitialize).EndInit()
        CType(errDokter, ComponentModel.ISupportInitialize).EndInit()
        pnlGridAtas.ResumeLayout(False)
        pnlGridAtas.PerformLayout()
        pnlGridDokter.ResumeLayout(False)
        pnlKanan.ResumeLayout(False)
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlEditor As RoundedPanel
    Friend WithEvents lblNamaDokter As Label
    Friend WithEvents txtNamaDokter As TextBox
    Friend WithEvents lblPoli As Label
    Friend WithEvents cmbPoli As ComboBox
    Friend WithEvents lblJadwalHari As Label
    Friend WithEvents txtJadwalHari As TextBox
    Friend WithEvents lblJamMulai As Label
    Friend WithEvents txtJamMulai As TextBox
    Friend WithEvents lblJamSelesai As Label
    Friend WithEvents txtJamSelesai As TextBox
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnUbah As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents pnlKanan As Panel
    Friend WithEvents pnlGridAtas As RoundedPanel
    Friend WithEvents pnlSpacerGrid As Panel
    Friend WithEvents pnlGridDokter As RoundedPanel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterPoli As Label
    Friend WithEvents cmbFilterPoli As ComboBox
    Friend WithEvents dgvDokter As DataGridView
    Friend WithEvents colIdDokter As DataGridViewTextBoxColumn
    Friend WithEvents colNamaDokter As DataGridViewTextBoxColumn
    Friend WithEvents colPoli As DataGridViewTextBoxColumn
    Friend WithEvents colJadwalHari As DataGridViewTextBoxColumn
    Friend WithEvents colJamMulai As DataGridViewTextBoxColumn
    Friend WithEvents colJamSelesai As DataGridViewTextBoxColumn
    Friend WithEvents colStatusAktif As DataGridViewTextBoxColumn
    Friend WithEvents errDokter As ErrorProvider
End Class
End Namespace
