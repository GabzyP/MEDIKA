Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmMasterKamar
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
            lblKelas = New Label()
            cmbKelas = New ComboBox()
            lblKapasitas = New Label()
            nudKapasitas = New NumericUpDown()
            lblTarif = New Label()
            txtTarif = New TextBox()
            chkAktif = New CheckBox()
            tlpTombol = New TableLayoutPanel()
            btnSimpan = New Guna2Button()
            btnHapus = New Guna2Button()
            btnBersihkan = New Guna2Button()
            tlpKanan = New TableLayoutPanel()
            pnlGrid = New RoundedPanel()
            dgvKamar = New DataGridView()
            colId = New DataGridViewTextBoxColumn()
            colKode = New DataGridViewTextBoxColumn()
            colNama = New DataGridViewTextBoxColumn()
            colKelas = New DataGridViewTextBoxColumn()
            colKapasitas = New DataGridViewTextBoxColumn()
            colTarif = New DataGridViewTextBoxColumn()
            colStatus = New DataGridViewTextBoxColumn()
            colAktif = New DataGridViewTextBoxColumn()
            btnTutup = New Guna2Button()
            errKamar = New ErrorProvider(components)

            tlpMain.SuspendLayout()
            pnlEditor.SuspendLayout()
            tlpTombol.SuspendLayout()
            CType(nudKapasitas, ComponentModel.ISupportInitialize).BeginInit()
            tlpKanan.SuspendLayout()
            pnlGrid.SuspendLayout()
            CType(dgvKamar, ComponentModel.ISupportInitialize).BeginInit()
            CType(errKamar, ComponentModel.ISupportInitialize).BeginInit()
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
            pnlEditor.Controls.Add(nudKapasitas)
            pnlEditor.Controls.Add(lblKapasitas)
            pnlEditor.Controls.Add(cmbKelas)
            pnlEditor.Controls.Add(lblKelas)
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
            lblJudulEditor.Text = "Master Kamar Rawat Inap"

            lblKode.AutoSize = True
            lblKode.BackColor = Color.Transparent
            lblKode.Location = New Point(16, 48)
            lblKode.Name = "lblKode"
            lblKode.Text = "Kode Kamar"

            txtKode.Location = New Point(16, 70)
            txtKode.MaxLength = 20
            txtKode.Name = "txtKode"
            txtKode.PlaceholderText = "KMR-102"
            txtKode.Size = New Size(286, 25)
            txtKode.TabIndex = 0

            lblNama.AutoSize = True
            lblNama.BackColor = Color.Transparent
            lblNama.Location = New Point(16, 104)
            lblNama.Name = "lblNama"
            lblNama.Text = "Nama Kamar"

            txtNama.Location = New Point(16, 126)
            txtNama.MaxLength = 80
            txtNama.Name = "txtNama"
            txtNama.Size = New Size(286, 25)
            txtNama.TabIndex = 1

            lblKelas.AutoSize = True
            lblKelas.BackColor = Color.Transparent
            lblKelas.Location = New Point(16, 160)
            lblKelas.Name = "lblKelas"
            lblKelas.Text = "Kelas"

            cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList
            cmbKelas.Items.AddRange(New Object() {"Kelas III", "Kelas II", "Kelas I", "VIP"})
            cmbKelas.Location = New Point(16, 182)
            cmbKelas.Name = "cmbKelas"
            cmbKelas.Size = New Size(286, 25)
            cmbKelas.TabIndex = 2

            lblKapasitas.AutoSize = True
            lblKapasitas.BackColor = Color.Transparent
            lblKapasitas.Location = New Point(16, 216)
            lblKapasitas.Name = "lblKapasitas"
            lblKapasitas.Text = "Kapasitas Bed"

            nudKapasitas.Location = New Point(16, 238)
            nudKapasitas.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
            nudKapasitas.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudKapasitas.Name = "nudKapasitas"
            nudKapasitas.Size = New Size(286, 25)
            nudKapasitas.TabIndex = 3
            nudKapasitas.Value = New Decimal(New Integer() {1, 0, 0, 0})

            lblTarif.AutoSize = True
            lblTarif.BackColor = Color.Transparent
            lblTarif.Location = New Point(16, 272)
            lblTarif.Name = "lblTarif"
            lblTarif.Text = "Tarif per Hari (Rp)"

            txtTarif.Location = New Point(16, 294)
            txtTarif.Name = "txtTarif"
            txtTarif.Size = New Size(286, 25)
            txtTarif.TabIndex = 4
            txtTarif.Text = "150000"

            chkAktif.AutoSize = True
            chkAktif.BackColor = Color.Transparent
            chkAktif.Checked = True
            chkAktif.CheckState = CheckState.Checked
            chkAktif.Location = New Point(16, 332)
            chkAktif.Name = "chkAktif"
            chkAktif.TabIndex = 5
            chkAktif.Text = "Kamar Aktif"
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
            btnSimpan.Text = "Tambah Kamar"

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

            pnlGrid.Controls.Add(dgvKamar)
            pnlGrid.Dock = DockStyle.Fill
            pnlGrid.Margin = New Padding(0, 0, 0, 10)
            pnlGrid.Name = "pnlGrid"
            pnlGrid.Padding = New Padding(12)

            dgvKamar.AllowUserToAddRows = False
            dgvKamar.AllowUserToDeleteRows = False
            dgvKamar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvKamar.Columns.AddRange(New DataGridViewColumn() {colId, colKode, colNama, colKelas, colKapasitas, colTarif, colStatus, colAktif})
            dgvKamar.Dock = DockStyle.Fill
            dgvKamar.Name = "dgvKamar"
            dgvKamar.ReadOnly = True
            dgvKamar.RowHeadersVisible = False
            dgvKamar.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvKamar.TabIndex = 0

            colId.DataPropertyName = "id_kamar"
            colId.Name = "colId"
            colId.Visible = False
            colKode.DataPropertyName = "kode_kamar"
            colKode.FillWeight = 75.0F
            colKode.HeaderText = "Kode"
            colKode.Name = "colKode"
            colNama.DataPropertyName = "nama_kamar"
            colNama.FillWeight = 130.0F
            colNama.HeaderText = "Nama Kamar"
            colNama.Name = "colNama"
            colKelas.DataPropertyName = "kelas"
            colKelas.FillWeight = 80.0F
            colKelas.HeaderText = "Kelas"
            colKelas.Name = "colKelas"
            colKapasitas.DataPropertyName = "kapasitas_bed"
            colKapasitas.FillWeight = 70.0F
            colKapasitas.HeaderText = "Bed"
            colKapasitas.Name = "colKapasitas"
            colTarif.DataPropertyName = "tarif_per_hari"
            colTarif.FillWeight = 95.0F
            colTarif.HeaderText = "Tarif/Hari"
            colTarif.Name = "colTarif"
            colStatus.DataPropertyName = "status_aktif"
            colStatus.FillWeight = 70.0F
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

            errKamar.ContainerControl = Me

            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            CancelButton = btnTutup
            ClientSize = New Size(980, 580)
            Controls.Add(tlpMain)
            MinimumSize = New Size(860, 520)
            Name = "FrmMasterKamar"
            Padding = New Padding(16)
            StartPosition = FormStartPosition.CenterParent
            Text = "Medika — Master Kamar Rawat Inap"

            CType(errKamar, ComponentModel.ISupportInitialize).EndInit()
            CType(dgvKamar, ComponentModel.ISupportInitialize).EndInit()
            CType(nudKapasitas, ComponentModel.ISupportInitialize).EndInit()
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
        Friend WithEvents lblKelas As Label
        Friend WithEvents cmbKelas As ComboBox
        Friend WithEvents lblKapasitas As Label
        Friend WithEvents nudKapasitas As NumericUpDown
        Friend WithEvents lblTarif As Label
        Friend WithEvents txtTarif As TextBox
        Friend WithEvents chkAktif As CheckBox
        Friend WithEvents tlpTombol As TableLayoutPanel
        Friend WithEvents btnSimpan As Guna2Button
        Friend WithEvents btnHapus As Guna2Button
        Friend WithEvents btnBersihkan As Guna2Button
        Friend WithEvents tlpKanan As TableLayoutPanel
        Friend WithEvents pnlGrid As RoundedPanel
        Friend WithEvents dgvKamar As DataGridView
        Friend WithEvents colId As DataGridViewTextBoxColumn
        Friend WithEvents colKode As DataGridViewTextBoxColumn
        Friend WithEvents colNama As DataGridViewTextBoxColumn
        Friend WithEvents colKelas As DataGridViewTextBoxColumn
        Friend WithEvents colKapasitas As DataGridViewTextBoxColumn
        Friend WithEvents colTarif As DataGridViewTextBoxColumn
        Friend WithEvents colStatus As DataGridViewTextBoxColumn
        Friend WithEvents colAktif As DataGridViewTextBoxColumn
        Friend WithEvents btnTutup As Guna2Button
        Friend WithEvents errKamar As ErrorProvider
    End Class
End Namespace
