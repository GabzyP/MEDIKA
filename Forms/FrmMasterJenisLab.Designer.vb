Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmMasterJenisLab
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
            lblKode = New Label()
            txtKode = New TextBox()
            lblNama = New Label()
            txtNama = New TextBox()
            lblRujukan = New Label()
            txtRujukan = New TextBox()
            lblSatuan = New Label()
            txtSatuan = New TextBox()
            lblTarif = New Label()
            txtTarif = New TextBox()
            chkAktif = New CheckBox()
            tlpTombol = New TableLayoutPanel()
            btnSimpan = New Guna2Button()
            btnHapus = New Guna2Button()
            btnBersihkan = New Guna2Button()
            tlpKanan = New TableLayoutPanel()
            pnlGrid = New RoundedPanel()
            dgvJenisLab = New DataGridView()
            colId = New DataGridViewTextBoxColumn()
            colKode = New DataGridViewTextBoxColumn()
            colNama = New DataGridViewTextBoxColumn()
            colRujukan = New DataGridViewTextBoxColumn()
            colSatuan = New DataGridViewTextBoxColumn()
            colTarif = New DataGridViewTextBoxColumn()
            colStatus = New DataGridViewTextBoxColumn()
            colAktif = New DataGridViewTextBoxColumn()
            btnTutup = New Guna2Button()
            errLab = New ErrorProvider(components)

            tlpMain.SuspendLayout()
            pnlEditor.SuspendLayout()
            tlpTombol.SuspendLayout()
            tlpKanan.SuspendLayout()
            pnlGrid.SuspendLayout()
            CType(dgvJenisLab, ComponentModel.ISupportInitialize).BeginInit()
            CType(errLab, ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()

            ' tlpMain
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 336.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpMain.Controls.Add(pnlEditor, 0, 0)
            tlpMain.Controls.Add(tlpKanan, 1, 0)
            tlpMain.Dock = DockStyle.Fill
            tlpMain.Margin = New Padding(0)
            tlpMain.Name = "tlpMain"
            tlpMain.RowCount = 1
            tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpMain.Size = New Size(948, 548)
            tlpMain.TabIndex = 0

            ' pnlEditor
            pnlEditor.AutoScroll = True
            pnlEditor.Controls.Add(tlpTombol)
            pnlEditor.Controls.Add(chkAktif)
            pnlEditor.Controls.Add(txtTarif)
            pnlEditor.Controls.Add(lblTarif)
            pnlEditor.Controls.Add(txtSatuan)
            pnlEditor.Controls.Add(lblSatuan)
            pnlEditor.Controls.Add(txtRujukan)
            pnlEditor.Controls.Add(lblRujukan)
            pnlEditor.Controls.Add(txtNama)
            pnlEditor.Controls.Add(lblNama)
            pnlEditor.Controls.Add(txtKode)
            pnlEditor.Controls.Add(lblKode)
            pnlEditor.Controls.Add(lblJudulEditor)
            pnlEditor.Dock = DockStyle.Fill
            pnlEditor.Margin = New Padding(0, 0, 14, 0)
            pnlEditor.Name = "pnlEditor"
            pnlEditor.TabIndex = 0

            lblJudulEditor.AutoSize = True
            lblJudulEditor.BackColor = Color.Transparent
            lblJudulEditor.Location = New Point(16, 14)
            lblJudulEditor.Name = "lblJudulEditor"
            lblJudulEditor.Text = "Master Jenis Lab"

            lblKode.AutoSize = True
            lblKode.BackColor = Color.Transparent
            lblKode.Location = New Point(16, 48)
            lblKode.Name = "lblKode"
            lblKode.Text = "Kode Lab"

            txtKode.Location = New Point(16, 70)
            txtKode.MaxLength = 20
            txtKode.Name = "txtKode"
            txtKode.PlaceholderText = "LAB-007"
            txtKode.Size = New Size(286, 25)
            txtKode.TabIndex = 0

            lblNama.AutoSize = True
            lblNama.BackColor = Color.Transparent
            lblNama.Location = New Point(16, 104)
            lblNama.Name = "lblNama"
            lblNama.Text = "Nama Pemeriksaan"

            txtNama.Location = New Point(16, 126)
            txtNama.MaxLength = 120
            txtNama.Name = "txtNama"
            txtNama.Size = New Size(286, 25)
            txtNama.TabIndex = 1

            lblRujukan.AutoSize = True
            lblRujukan.BackColor = Color.Transparent
            lblRujukan.Location = New Point(16, 160)
            lblRujukan.Name = "lblRujukan"
            lblRujukan.Text = "Nilai Rujukan"

            txtRujukan.Location = New Point(16, 182)
            txtRujukan.MaxLength = 80
            txtRujukan.Name = "txtRujukan"
            txtRujukan.Size = New Size(286, 25)
            txtRujukan.TabIndex = 2

            lblSatuan.AutoSize = True
            lblSatuan.BackColor = Color.Transparent
            lblSatuan.Location = New Point(16, 216)
            lblSatuan.Name = "lblSatuan"
            lblSatuan.Text = "Satuan"

            txtSatuan.Location = New Point(16, 238)
            txtSatuan.MaxLength = 30
            txtSatuan.Name = "txtSatuan"
            txtSatuan.Size = New Size(286, 25)
            txtSatuan.TabIndex = 3

            lblTarif.AutoSize = True
            lblTarif.BackColor = Color.Transparent
            lblTarif.Location = New Point(16, 272)
            lblTarif.Name = "lblTarif"
            lblTarif.Text = "Tarif (Rp)"

            txtTarif.Location = New Point(16, 294)
            txtTarif.Name = "txtTarif"
            txtTarif.Size = New Size(286, 25)
            txtTarif.TabIndex = 4
            txtTarif.Text = "0"

            chkAktif.AutoSize = True
            chkAktif.BackColor = Color.Transparent
            chkAktif.Checked = True
            chkAktif.CheckState = CheckState.Checked
            chkAktif.Location = New Point(16, 332)
            chkAktif.Name = "chkAktif"
            chkAktif.TabIndex = 5
            chkAktif.Text = "Pemeriksaan Aktif"
            chkAktif.UseVisualStyleBackColor = False

            tlpTombol.BackColor = Color.Transparent
            tlpTombol.ColumnCount = 2
            tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tlpTombol.Controls.Add(btnSimpan, 0, 0)
            tlpTombol.Controls.Add(btnBersihkan, 0, 1)
            tlpTombol.Controls.Add(btnHapus, 1, 1)
            tlpTombol.Location = New Point(16, 372)
            tlpTombol.Margin = New Padding(0)
            tlpTombol.Name = "tlpTombol"
            tlpTombol.RowCount = 2
            tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
            tlpTombol.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
            tlpTombol.SetColumnSpan(btnSimpan, 2)
            tlpTombol.Size = New Size(286, 80)
            tlpTombol.TabIndex = 6

            btnSimpan.Dock = DockStyle.Fill
            btnSimpan.Margin = New Padding(0, 0, 0, 8)
            btnSimpan.Name = "btnSimpan"
            btnSimpan.TabIndex = 0
            btnSimpan.Text = "Tambah Jenis Lab"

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
            tlpKanan.Controls.Add(pnlGrid, 0, 0)
            tlpKanan.Controls.Add(btnTutup, 0, 1)
            tlpKanan.Dock = DockStyle.Fill
            tlpKanan.Margin = New Padding(0)
            tlpKanan.Name = "tlpKanan"
            tlpKanan.RowCount = 2
            tlpKanan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpKanan.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0F))
            tlpKanan.TabIndex = 1

            pnlGrid.Controls.Add(dgvJenisLab)
            pnlGrid.Dock = DockStyle.Fill
            pnlGrid.Margin = New Padding(0, 0, 0, 10)
            pnlGrid.Name = "pnlGrid"
            pnlGrid.Padding = New Padding(12)

            dgvJenisLab.AllowUserToAddRows = False
            dgvJenisLab.AllowUserToDeleteRows = False
            dgvJenisLab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvJenisLab.Columns.AddRange(New DataGridViewColumn() {colId, colKode, colNama, colRujukan, colSatuan, colTarif, colStatus, colAktif})
            dgvJenisLab.Dock = DockStyle.Fill
            dgvJenisLab.Name = "dgvJenisLab"
            dgvJenisLab.ReadOnly = True
            dgvJenisLab.RowHeadersVisible = False
            dgvJenisLab.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvJenisLab.TabIndex = 0

            colId.DataPropertyName = "id_jenis_lab"
            colId.Name = "colId"
            colId.Visible = False
            colKode.DataPropertyName = "kode_lab"
            colKode.FillWeight = 70.0F
            colKode.HeaderText = "Kode"
            colKode.Name = "colKode"
            colNama.DataPropertyName = "nama_pemeriksaan"
            colNama.FillWeight = 140.0F
            colNama.HeaderText = "Pemeriksaan"
            colNama.Name = "colNama"
            colRujukan.DataPropertyName = "nilai_rujukan"
            colRujukan.FillWeight = 95.0F
            colRujukan.HeaderText = "Rujukan"
            colRujukan.Name = "colRujukan"
            colSatuan.DataPropertyName = "satuan"
            colSatuan.FillWeight = 60.0F
            colSatuan.HeaderText = "Satuan"
            colSatuan.Name = "colSatuan"
            colTarif.DataPropertyName = "tarif"
            colTarif.FillWeight = 85.0F
            colTarif.HeaderText = "Tarif"
            colTarif.Name = "colTarif"
            colStatus.DataPropertyName = "status_aktif"
            colStatus.FillWeight = 65.0F
            colStatus.HeaderText = "Status"
            colStatus.Name = "colStatus"
            colAktif.DataPropertyName = "aktif"
            colAktif.Name = "colAktif"
            colAktif.Visible = False

            btnTutup.Anchor = AnchorStyles.Right
            btnTutup.Name = "btnTutup"
            btnTutup.Size = New Size(120, 36)
            btnTutup.TabIndex = 1
            btnTutup.Text = "Tutup"

            errLab.ContainerControl = Me

            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            CancelButton = btnTutup
            ClientSize = New Size(980, 580)
            Controls.Add(tlpMain)
            MinimumSize = New Size(860, 520)
            Name = "FrmMasterJenisLab"
            Padding = New Padding(16)
            StartPosition = FormStartPosition.CenterParent
            Text = "Medika — Master Jenis Pemeriksaan Laboratorium"

            CType(errLab, ComponentModel.ISupportInitialize).EndInit()
            CType(dgvJenisLab, ComponentModel.ISupportInitialize).EndInit()
            pnlGrid.ResumeLayout(False)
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
        Friend WithEvents lblKode As Label
        Friend WithEvents txtKode As TextBox
        Friend WithEvents lblNama As Label
        Friend WithEvents txtNama As TextBox
        Friend WithEvents lblRujukan As Label
        Friend WithEvents txtRujukan As TextBox
        Friend WithEvents lblSatuan As Label
        Friend WithEvents txtSatuan As TextBox
        Friend WithEvents lblTarif As Label
        Friend WithEvents txtTarif As TextBox
        Friend WithEvents chkAktif As CheckBox
        Friend WithEvents tlpTombol As TableLayoutPanel
        Friend WithEvents btnSimpan As Guna2Button
        Friend WithEvents btnHapus As Guna2Button
        Friend WithEvents btnBersihkan As Guna2Button
        Friend WithEvents tlpKanan As TableLayoutPanel
        Friend WithEvents pnlGrid As RoundedPanel
        Friend WithEvents dgvJenisLab As DataGridView
        Friend WithEvents colId As DataGridViewTextBoxColumn
        Friend WithEvents colKode As DataGridViewTextBoxColumn
        Friend WithEvents colNama As DataGridViewTextBoxColumn
        Friend WithEvents colRujukan As DataGridViewTextBoxColumn
        Friend WithEvents colSatuan As DataGridViewTextBoxColumn
        Friend WithEvents colTarif As DataGridViewTextBoxColumn
        Friend WithEvents colStatus As DataGridViewTextBoxColumn
        Friend WithEvents colAktif As DataGridViewTextBoxColumn
        Friend WithEvents btnTutup As Guna2Button
        Friend WithEvents errLab As ErrorProvider
    End Class
End Namespace
