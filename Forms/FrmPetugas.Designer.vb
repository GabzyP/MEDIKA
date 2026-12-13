Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmPetugas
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
            tlpMain = New TableLayoutPanel()
            pnlEditor = New RoundedPanel()
            lblJudulEditor = New Label()
            lblUsername = New Label()
            txtUsername = New TextBox()
            lblNamaLengkap = New Label()
            txtNamaLengkap = New TextBox()
            lblRole = New Label()
            cmbRole = New ComboBox()
            lblPassword = New Label()
            txtPassword = New TextBox()
            lblHintPassword = New Label()
            chkAktif = New CheckBox()
            tlpTombol = New TableLayoutPanel()
            btnSimpan = New Guna2Button()
            btnHapus = New Guna2Button()
            btnBersihkan = New Guna2Button()
            tlpKanan = New TableLayoutPanel()
            pnlFilter = New RoundedPanel()
            lblCari = New Label()
            txtCari = New TextBox()
            lblFilterRole = New Label()
            cmbFilterRole = New ComboBox()
            pnlGridPetugas = New RoundedPanel()
            dgvPetugas = New DataGridView()
            colIdPetugas = New DataGridViewTextBoxColumn()
            colUsername = New DataGridViewTextBoxColumn()
            colNamaLengkap = New DataGridViewTextBoxColumn()
            colRole = New DataGridViewTextBoxColumn()
            colStatus = New DataGridViewTextBoxColumn()
            colAktif = New DataGridViewTextBoxColumn()
            errPetugas = New ErrorProvider(components)
            tlpMain.SuspendLayout()
            pnlEditor.SuspendLayout()
            tlpTombol.SuspendLayout()
            tlpKanan.SuspendLayout()
            pnlFilter.SuspendLayout()
            pnlGridPetugas.SuspendLayout()
            CType(dgvPetugas, ComponentModel.ISupportInitialize).BeginInit()
            CType(errPetugas, ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()

            ' tlpMain
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 356.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpMain.Controls.Add(pnlEditor, 0, 0)
            tlpMain.Controls.Add(tlpKanan, 1, 0)
            tlpMain.Dock = DockStyle.Fill
            tlpMain.Margin = New Padding(0)
            tlpMain.Name = "tlpMain"
            tlpMain.RowCount = 1
            tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpMain.Size = New Size(1120, 620)
            tlpMain.TabIndex = 0

            ' pnlEditor
            pnlEditor.AutoScroll = True
            pnlEditor.Controls.Add(tlpTombol)
            pnlEditor.Controls.Add(chkAktif)
            pnlEditor.Controls.Add(lblHintPassword)
            pnlEditor.Controls.Add(txtPassword)
            pnlEditor.Controls.Add(lblPassword)
            pnlEditor.Controls.Add(cmbRole)
            pnlEditor.Controls.Add(lblRole)
            pnlEditor.Controls.Add(txtNamaLengkap)
            pnlEditor.Controls.Add(lblNamaLengkap)
            pnlEditor.Controls.Add(txtUsername)
            pnlEditor.Controls.Add(lblUsername)
            pnlEditor.Controls.Add(lblJudulEditor)
            pnlEditor.Dock = DockStyle.Fill
            pnlEditor.Margin = New Padding(0, 0, 16, 0)
            pnlEditor.Name = "pnlEditor"
            pnlEditor.Size = New Size(340, 620)
            pnlEditor.TabIndex = 0

            lblJudulEditor.AutoSize = True
            lblJudulEditor.BackColor = Color.Transparent
            lblJudulEditor.Location = New Point(18, 16)
            lblJudulEditor.Name = "lblJudulEditor"
            lblJudulEditor.Size = New Size(140, 22)
            lblJudulEditor.TabIndex = 0
            lblJudulEditor.Text = "Data Akun Petugas"

            lblUsername.AutoSize = True
            lblUsername.BackColor = Color.Transparent
            lblUsername.Location = New Point(18, 52)
            lblUsername.Name = "lblUsername"
            lblUsername.Size = New Size(72, 19)
            lblUsername.TabIndex = 1
            lblUsername.Text = "Username"

            txtUsername.Location = New Point(18, 74)
            txtUsername.MaxLength = 50
            txtUsername.Name = "txtUsername"
            txtUsername.Size = New Size(298, 25)
            txtUsername.TabIndex = 2

            lblNamaLengkap.AutoSize = True
            lblNamaLengkap.BackColor = Color.Transparent
            lblNamaLengkap.Location = New Point(18, 110)
            lblNamaLengkap.Name = "lblNamaLengkap"
            lblNamaLengkap.Size = New Size(102, 19)
            lblNamaLengkap.TabIndex = 3
            lblNamaLengkap.Text = "Nama Lengkap"

            txtNamaLengkap.Location = New Point(18, 132)
            txtNamaLengkap.MaxLength = 100
            txtNamaLengkap.Name = "txtNamaLengkap"
            txtNamaLengkap.Size = New Size(298, 25)
            txtNamaLengkap.TabIndex = 4

            lblRole.AutoSize = True
            lblRole.BackColor = Color.Transparent
            lblRole.Location = New Point(18, 168)
            lblRole.Name = "lblRole"
            lblRole.Size = New Size(44, 19)
            lblRole.TabIndex = 5
            lblRole.Text = "Peran"

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
            cmbRole.Items.AddRange(New Object() {"Admin", "Perawat", "Apoteker"})
            cmbRole.Location = New Point(18, 190)
            cmbRole.Name = "cmbRole"
            cmbRole.Size = New Size(298, 25)
            cmbRole.TabIndex = 6

            lblPassword.AutoSize = True
            lblPassword.BackColor = Color.Transparent
            lblPassword.Location = New Point(18, 226)
            lblPassword.Name = "lblPassword"
            lblPassword.Size = New Size(68, 19)
            lblPassword.TabIndex = 7
            lblPassword.Text = "Password"

            txtPassword.Location = New Point(18, 248)
            txtPassword.MaxLength = 100
            txtPassword.Name = "txtPassword"
            txtPassword.Size = New Size(298, 25)
            txtPassword.TabIndex = 8
            txtPassword.UseSystemPasswordChar = True

            lblHintPassword.AutoSize = False
            lblHintPassword.BackColor = Color.Transparent
            lblHintPassword.Location = New Point(18, 277)
            lblHintPassword.Name = "lblHintPassword"
            lblHintPassword.Size = New Size(298, 34)
            lblHintPassword.TabIndex = 9
            lblHintPassword.Text = "Minimal 6 karakter. Saat ubah, kosongkan jika tidak ingin reset password."

            chkAktif.AutoSize = True
            chkAktif.BackColor = Color.Transparent
            chkAktif.Checked = True
            chkAktif.CheckState = CheckState.Checked
            chkAktif.Location = New Point(18, 320)
            chkAktif.Name = "chkAktif"
            chkAktif.Size = New Size(94, 23)
            chkAktif.TabIndex = 10
            chkAktif.Text = "Akun Aktif"
            chkAktif.UseVisualStyleBackColor = False

            tlpTombol.BackColor = Color.Transparent
            tlpTombol.ColumnCount = 2
            tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpTombol.Controls.Add(btnSimpan, 0, 0)
            tlpTombol.Controls.Add(btnBersihkan, 0, 1)
            tlpTombol.Controls.Add(btnHapus, 1, 1)
            tlpTombol.Location = New Point(18, 360)
            tlpTombol.Margin = New Padding(0)
            tlpTombol.Name = "tlpTombol"
            tlpTombol.RowCount = 2
            tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
            tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
            tlpTombol.SetColumnSpan(btnSimpan, 2)
            tlpTombol.Size = New Size(298, 80)
            tlpTombol.TabIndex = 11

            btnSimpan.Dock = DockStyle.Fill
            btnSimpan.Margin = New Padding(0, 0, 0, 8)
            btnSimpan.Name = "btnSimpan"
            btnSimpan.TabIndex = 0
            btnSimpan.Text = "Tambah Petugas"

            btnBersihkan.Dock = DockStyle.Fill
            btnBersihkan.Margin = New Padding(0, 0, 4, 0)
            btnBersihkan.Name = "btnBersihkan"
            btnBersihkan.TabIndex = 1
            btnBersihkan.Text = "Batal"

            btnHapus.Dock = DockStyle.Fill
            btnHapus.Enabled = False
            btnHapus.Margin = New Padding(4, 0, 0, 0)
            btnHapus.Name = "btnHapus"
            btnHapus.TabIndex = 2
            btnHapus.Text = "Hapus"

            ' tlpKanan
            tlpKanan.ColumnCount = 1
            tlpKanan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpKanan.Controls.Add(pnlFilter, 0, 0)
            tlpKanan.Controls.Add(pnlGridPetugas, 0, 1)
            tlpKanan.Dock = DockStyle.Fill
            tlpKanan.Margin = New Padding(0)
            tlpKanan.Name = "tlpKanan"
            tlpKanan.RowCount = 2
            tlpKanan.RowStyles.Add(New RowStyle(SizeType.Absolute, 68.0F))
            tlpKanan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpKanan.Size = New Size(764, 620)
            tlpKanan.TabIndex = 1

            ' pnlFilter
            pnlFilter.Controls.Add(cmbFilterRole)
            pnlFilter.Controls.Add(lblFilterRole)
            pnlFilter.Controls.Add(txtCari)
            pnlFilter.Controls.Add(lblCari)
            pnlFilter.Dock = DockStyle.Fill
            pnlFilter.Margin = New Padding(0, 0, 0, 12)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.Size = New Size(764, 56)
            pnlFilter.TabIndex = 0

            lblCari.AutoSize = True
            lblCari.BackColor = Color.Transparent
            lblCari.Location = New Point(16, 18)
            lblCari.Name = "lblCari"
            lblCari.Size = New Size(34, 19)
            lblCari.TabIndex = 0
            lblCari.Text = "Cari"

            txtCari.Location = New Point(58, 15)
            txtCari.Name = "txtCari"
            txtCari.PlaceholderText = "Username atau nama petugas..."
            txtCari.Size = New Size(320, 25)
            txtCari.TabIndex = 1

            lblFilterRole.AutoSize = True
            lblFilterRole.BackColor = Color.Transparent
            lblFilterRole.Location = New Point(400, 18)
            lblFilterRole.Name = "lblFilterRole"
            lblFilterRole.Size = New Size(44, 19)
            lblFilterRole.TabIndex = 2
            lblFilterRole.Text = "Peran"

            cmbFilterRole.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterRole.Items.AddRange(New Object() {"Semua", "Admin", "Perawat", "Apoteker"})
            cmbFilterRole.Location = New Point(454, 15)
            cmbFilterRole.Name = "cmbFilterRole"
            cmbFilterRole.Size = New Size(170, 25)
            cmbFilterRole.TabIndex = 3

            ' pnlGridPetugas
            pnlGridPetugas.Controls.Add(dgvPetugas)
            pnlGridPetugas.Dock = DockStyle.Fill
            pnlGridPetugas.Margin = New Padding(0)
            pnlGridPetugas.Name = "pnlGridPetugas"
            pnlGridPetugas.Padding = New Padding(12)
            pnlGridPetugas.Size = New Size(764, 552)
            pnlGridPetugas.TabIndex = 1

            ' dgvPetugas
            dgvPetugas.AllowUserToAddRows = False
            dgvPetugas.AllowUserToDeleteRows = False
            dgvPetugas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvPetugas.Columns.AddRange(New DataGridViewColumn() {colIdPetugas, colUsername, colNamaLengkap, colRole, colStatus, colAktif})
            dgvPetugas.Dock = DockStyle.Fill
            dgvPetugas.Name = "dgvPetugas"
            dgvPetugas.ReadOnly = True
            dgvPetugas.RowHeadersVisible = False
            dgvPetugas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvPetugas.Size = New Size(740, 528)
            dgvPetugas.TabIndex = 0

            colIdPetugas.DataPropertyName = "id_petugas"
            colIdPetugas.HeaderText = "ID"
            colIdPetugas.Name = "colIdPetugas"
            colIdPetugas.Visible = False

            colUsername.DataPropertyName = "username"
            colUsername.HeaderText = "Username"
            colUsername.Name = "colUsername"

            colNamaLengkap.DataPropertyName = "nama_lengkap"
            colNamaLengkap.HeaderText = "Nama Lengkap"
            colNamaLengkap.Name = "colNamaLengkap"

            colRole.DataPropertyName = "role"
            colRole.HeaderText = "Peran"
            colRole.Name = "colRole"

            colStatus.DataPropertyName = "status_aktif"
            colStatus.HeaderText = "Status"
            colStatus.Name = "colStatus"

            colAktif.DataPropertyName = "aktif"
            colAktif.HeaderText = "AktifRaw"
            colAktif.Name = "colAktif"
            colAktif.Visible = False

            errPetugas.ContainerControl = Me

            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            ClientSize = New Size(1120, 620)
            Controls.Add(tlpMain)
            Name = "FrmPetugas"
            Text = "Medika — Manajemen Petugas"

            CType(errPetugas, ComponentModel.ISupportInitialize).EndInit()
            CType(dgvPetugas, ComponentModel.ISupportInitialize).EndInit()
            pnlGridPetugas.ResumeLayout(False)
            pnlFilter.ResumeLayout(False)
            pnlFilter.PerformLayout()
            tlpKanan.ResumeLayout(False)
            tlpTombol.ResumeLayout(False)
            pnlEditor.ResumeLayout(False)
            pnlEditor.PerformLayout()
            tlpMain.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpMain As TableLayoutPanel
        Friend WithEvents pnlEditor As RoundedPanel
        Friend WithEvents lblJudulEditor As Label
        Friend WithEvents lblUsername As Label
        Friend WithEvents txtUsername As TextBox
        Friend WithEvents lblNamaLengkap As Label
        Friend WithEvents txtNamaLengkap As TextBox
        Friend WithEvents lblRole As Label
        Friend WithEvents cmbRole As ComboBox
        Friend WithEvents lblPassword As Label
        Friend WithEvents txtPassword As TextBox
        Friend WithEvents lblHintPassword As Label
        Friend WithEvents chkAktif As CheckBox
        Friend WithEvents tlpTombol As TableLayoutPanel
        Friend WithEvents btnSimpan As Guna2Button
        Friend WithEvents btnHapus As Guna2Button
        Friend WithEvents btnBersihkan As Guna2Button
        Friend WithEvents tlpKanan As TableLayoutPanel
        Friend WithEvents pnlFilter As RoundedPanel
        Friend WithEvents lblCari As Label
        Friend WithEvents txtCari As TextBox
        Friend WithEvents lblFilterRole As Label
        Friend WithEvents cmbFilterRole As ComboBox
        Friend WithEvents pnlGridPetugas As RoundedPanel
        Friend WithEvents dgvPetugas As DataGridView
        Friend WithEvents colIdPetugas As DataGridViewTextBoxColumn
        Friend WithEvents colUsername As DataGridViewTextBoxColumn
        Friend WithEvents colNamaLengkap As DataGridViewTextBoxColumn
        Friend WithEvents colRole As DataGridViewTextBoxColumn
        Friend WithEvents colStatus As DataGridViewTextBoxColumn
        Friend WithEvents colAktif As DataGridViewTextBoxColumn
        Friend WithEvents errPetugas As ErrorProvider
    End Class
End Namespace
