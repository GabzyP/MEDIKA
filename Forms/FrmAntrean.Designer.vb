Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmAntrean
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
            pnlEditor = New RoundedPanel()
            btnCetakStruk = New Guna2Button()
            btnLayarAntrean = New Guna2Button()
            btnHapus = New Guna2Button()
            btnUbah = New Guna2Button()
            btnBatalAntrean = New Guna2Button()
            btnSelesai = New Guna2Button()
            btnPanggil = New Guna2Button()
            btnAmbilAntrean = New Guna2Button()
            lblNoAntrean = New Label()
            lblNomor = New Label()
            cmbStatus = New ComboBox()
            lblStatus = New Label()
            cmbDokter = New ComboBox()
            lblDokter = New Label()
            cmbPoli = New ComboBox()
            lblPoli = New Label()
            dtpTglAntrean = New DateTimePicker()
            lblTglAntrean = New Label()
            cmbPasien = New ComboBox()
            lblPasien = New Label()
            txtCariPasien = New TextBox()
            lblCariPasien = New Label()
            tlpKanan = New TableLayoutPanel()
            pnlSedangDilayani = New RoundedPanel()
            lblJudulSedangDilayani = New Label()
            tlpSedangDilayani = New TableLayoutPanel()
            pnlFilter = New RoundedPanel()
            lblFilterStatus = New Label()
            cmbFilterStatus = New ComboBox()
            lblFilterPoli = New Label()
            cmbFilterPoli = New ComboBox()
            grpRentang = New GroupBox()
            rdoSemuaTanggal = New RadioButton()
            rdoHariIni = New RadioButton()
            pnlGridAntrean = New RoundedPanel()
            dgvAntrean = New DataGridView()
            colIdAntrean = New DataGridViewTextBoxColumn()
            colIdPasien = New DataGridViewTextBoxColumn()
            colIdDokter = New DataGridViewTextBoxColumn()
            colNoAntrean = New DataGridViewTextBoxColumn()
            colNoRm = New DataGridViewTextBoxColumn()
            colNamaPasien = New DataGridViewTextBoxColumn()
            colPoli = New DataGridViewTextBoxColumn()
            colDokter = New DataGridViewTextBoxColumn()
            colTanggal = New DataGridViewTextBoxColumn()
            colStatusAntrean = New DataGridViewTextBoxColumn()
            dlgSimpanStruk = New SaveFileDialog()
            tlpMain.SuspendLayout()
            pnlEditor.SuspendLayout()
            tlpKanan.SuspendLayout()
            pnlSedangDilayani.SuspendLayout()
            pnlFilter.SuspendLayout()
            grpRentang.SuspendLayout()
            pnlGridAntrean.SuspendLayout()
            CType(dgvAntrean, ComponentModel.ISupportInitialize).BeginInit()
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
            tlpMain.Size = New Size(1160, 640)
            tlpMain.TabIndex = 0

            ' pnlEditor
            pnlEditor.AutoScroll = True
            pnlEditor.Controls.Add(btnLayarAntrean)
            pnlEditor.Controls.Add(btnCetakStruk)
            pnlEditor.Controls.Add(btnHapus)
            pnlEditor.Controls.Add(btnUbah)
            pnlEditor.Controls.Add(btnBatalAntrean)
            pnlEditor.Controls.Add(btnSelesai)
            pnlEditor.Controls.Add(btnPanggil)
            pnlEditor.Controls.Add(btnAmbilAntrean)
            pnlEditor.Controls.Add(lblNoAntrean)
            pnlEditor.Controls.Add(lblNomor)
            pnlEditor.Controls.Add(cmbStatus)
            pnlEditor.Controls.Add(lblStatus)
            pnlEditor.Controls.Add(cmbDokter)
            pnlEditor.Controls.Add(lblDokter)
            pnlEditor.Controls.Add(cmbPoli)
            pnlEditor.Controls.Add(lblPoli)
            pnlEditor.Controls.Add(dtpTglAntrean)
            pnlEditor.Controls.Add(lblTglAntrean)
            pnlEditor.Controls.Add(cmbPasien)
            pnlEditor.Controls.Add(lblPasien)
            pnlEditor.Controls.Add(txtCariPasien)
            pnlEditor.Controls.Add(lblCariPasien)
            pnlEditor.Dock = DockStyle.Fill
            pnlEditor.Margin = New Padding(0, 0, 16, 0)
            pnlEditor.Name = "pnlEditor"
            pnlEditor.Size = New Size(340, 640)
            pnlEditor.TabIndex = 0

            lblCariPasien.AutoSize = True
            lblCariPasien.BackColor = Color.Transparent
            lblCariPasien.Location = New Point(16, 14)
            lblCariPasien.Name = "lblCariPasien"
            lblCariPasien.Size = New Size(78, 19)
            lblCariPasien.TabIndex = 0
            lblCariPasien.Text = "Cari Pasien"

            txtCariPasien.Location = New Point(16, 36)
            txtCariPasien.Name = "txtCariPasien"
            txtCariPasien.Size = New Size(306, 25)
            txtCariPasien.TabIndex = 1

            lblPasien.AutoSize = True
            lblPasien.BackColor = Color.Transparent
            lblPasien.Location = New Point(16, 70)
            lblPasien.Name = "lblPasien"
            lblPasien.Size = New Size(48, 19)
            lblPasien.TabIndex = 2
            lblPasien.Text = "Pasien"

            cmbPasien.DropDownStyle = ComboBoxStyle.DropDownList
            cmbPasien.Location = New Point(16, 92)
            cmbPasien.Name = "cmbPasien"
            cmbPasien.Size = New Size(306, 25)
            cmbPasien.TabIndex = 3

            lblTglAntrean.AutoSize = True
            lblTglAntrean.BackColor = Color.Transparent
            lblTglAntrean.Location = New Point(16, 126)
            lblTglAntrean.Name = "lblTglAntrean"
            lblTglAntrean.Size = New Size(112, 19)
            lblTglAntrean.TabIndex = 4
            lblTglAntrean.Text = "Tanggal Antrean"

            dtpTglAntrean.Format = DateTimePickerFormat.Short
            dtpTglAntrean.Location = New Point(16, 148)
            dtpTglAntrean.MinDate = New Date(2026, 1, 1, 0, 0, 0, 0)
            dtpTglAntrean.Name = "dtpTglAntrean"
            dtpTglAntrean.Size = New Size(306, 25)
            dtpTglAntrean.TabIndex = 5

            lblPoli.AutoSize = True
            lblPoli.BackColor = Color.Transparent
            lblPoli.Location = New Point(16, 182)
            lblPoli.Name = "lblPoli"
            lblPoli.Size = New Size(30, 19)
            lblPoli.TabIndex = 6
            lblPoli.Text = "Poli"

            cmbPoli.DropDownStyle = ComboBoxStyle.DropDownList
            cmbPoli.Items.AddRange(New Object() {"Umum", "Gigi", "Anak", "KIA", "Penyakit Dalam", "Mata"})
            cmbPoli.Location = New Point(16, 204)
            cmbPoli.Name = "cmbPoli"
            cmbPoli.Size = New Size(306, 25)
            cmbPoli.TabIndex = 7

            lblDokter.AutoSize = True
            lblDokter.BackColor = Color.Transparent
            lblDokter.Location = New Point(16, 238)
            lblDokter.Name = "lblDokter"
            lblDokter.Size = New Size(49, 19)
            lblDokter.TabIndex = 8
            lblDokter.Text = "Dokter"

            cmbDokter.DropDownStyle = ComboBoxStyle.DropDownList
            cmbDokter.Location = New Point(16, 260)
            cmbDokter.Name = "cmbDokter"
            cmbDokter.Size = New Size(306, 25)
            cmbDokter.TabIndex = 9

            lblStatus.AutoSize = True
            lblStatus.BackColor = Color.Transparent
            lblStatus.Location = New Point(16, 294)
            lblStatus.Name = "lblStatus"
            lblStatus.Size = New Size(45, 19)
            lblStatus.TabIndex = 10
            lblStatus.Text = "Status"

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbStatus.Items.AddRange(New Object() {"Menunggu", "Diperiksa", "Selesai", "Batal"})
            cmbStatus.Location = New Point(16, 316)
            cmbStatus.Name = "cmbStatus"
            cmbStatus.Size = New Size(306, 25)
            cmbStatus.TabIndex = 11

            lblNomor.AutoSize = True
            lblNomor.BackColor = Color.Transparent
            lblNomor.Location = New Point(16, 350)
            lblNomor.Name = "lblNomor"
            lblNomor.Size = New Size(106, 19)
            lblNomor.TabIndex = 12
            lblNomor.Text = "Nomor Antrean"

            lblNoAntrean.BackColor = Color.Transparent
            lblNoAntrean.Location = New Point(16, 372)
            lblNoAntrean.Name = "lblNoAntrean"
            lblNoAntrean.Size = New Size(306, 34)
            lblNoAntrean.TabIndex = 13
            lblNoAntrean.Text = "-"

            btnAmbilAntrean.Location = New Point(16, 414)
            btnAmbilAntrean.Name = "btnAmbilAntrean"
            btnAmbilAntrean.Size = New Size(306, 36)
            btnAmbilAntrean.TabIndex = 14
            btnAmbilAntrean.Text = "Ambil Antrean"

            btnPanggil.Location = New Point(16, 458)
            btnPanggil.Name = "btnPanggil"
            btnPanggil.Size = New Size(147, 36)
            btnPanggil.TabIndex = 15
            btnPanggil.Text = "Panggil"

            btnSelesai.Location = New Point(175, 458)
            btnSelesai.Name = "btnSelesai"
            btnSelesai.Size = New Size(147, 36)
            btnSelesai.TabIndex = 16
            btnSelesai.Text = "Selesai"

            btnBatalAntrean.Location = New Point(16, 502)
            btnBatalAntrean.Name = "btnBatalAntrean"
            btnBatalAntrean.Size = New Size(147, 36)
            btnBatalAntrean.TabIndex = 17
            btnBatalAntrean.Text = "Batal Antrean"

            btnUbah.Location = New Point(175, 502)
            btnUbah.Name = "btnUbah"
            btnUbah.Size = New Size(147, 36)
            btnUbah.TabIndex = 18
            btnUbah.Text = "Ubah"

            btnHapus.Location = New Point(16, 546)
            btnHapus.Name = "btnHapus"
            btnHapus.Size = New Size(147, 36)
            btnHapus.TabIndex = 19
            btnHapus.Text = "Hapus"

            btnCetakStruk.Location = New Point(175, 546)
            btnCetakStruk.Name = "btnCetakStruk"
            btnCetakStruk.Size = New Size(147, 36)
            btnCetakStruk.TabIndex = 20
            btnCetakStruk.Text = "Cetak Struk"

            btnLayarAntrean.Location = New Point(16, 590)
            btnLayarAntrean.Name = "btnLayarAntrean"
            btnLayarAntrean.Size = New Size(306, 36)
            btnLayarAntrean.TabIndex = 21
            btnLayarAntrean.Text = "Layar Antrean"

            ' tlpKanan
            tlpKanan.ColumnCount = 1
            tlpKanan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpKanan.Controls.Add(pnlSedangDilayani, 0, 0)
            tlpKanan.Controls.Add(pnlFilter, 0, 1)
            tlpKanan.Controls.Add(pnlGridAntrean, 0, 2)
            tlpKanan.Dock = DockStyle.Fill
            tlpKanan.Margin = New Padding(0)
            tlpKanan.Name = "tlpKanan"
            tlpKanan.RowCount = 3
            tlpKanan.RowStyles.Add(New RowStyle(SizeType.Absolute, 152.0F))
            tlpKanan.RowStyles.Add(New RowStyle(SizeType.Absolute, 76.0F))
            tlpKanan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpKanan.Size = New Size(804, 640)
            tlpKanan.TabIndex = 1

            ' pnlSedangDilayani
            pnlSedangDilayani.Controls.Add(tlpSedangDilayani)
            pnlSedangDilayani.Controls.Add(lblJudulSedangDilayani)
            pnlSedangDilayani.Dock = DockStyle.Fill
            pnlSedangDilayani.Margin = New Padding(0, 0, 0, 12)
            pnlSedangDilayani.Name = "pnlSedangDilayani"
            pnlSedangDilayani.Padding = New Padding(12, 8, 12, 8)
            pnlSedangDilayani.Size = New Size(804, 140)
            pnlSedangDilayani.TabIndex = 0

            lblJudulSedangDilayani.AutoSize = True
            lblJudulSedangDilayani.BackColor = Color.Transparent
            lblJudulSedangDilayani.Dock = DockStyle.Top
            lblJudulSedangDilayani.Name = "lblJudulSedangDilayani"
            lblJudulSedangDilayani.Size = New Size(165, 21)
            lblJudulSedangDilayani.TabIndex = 0
            lblJudulSedangDilayani.Text = "Sedang Dilayani Hari Ini"

            tlpSedangDilayani.ColumnCount = 6
            tlpSedangDilayani.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.66667F))
            tlpSedangDilayani.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.66667F))
            tlpSedangDilayani.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.66667F))
            tlpSedangDilayani.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.66667F))
            tlpSedangDilayani.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.66667F))
            tlpSedangDilayani.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.66667F))
            tlpSedangDilayani.Dock = DockStyle.Fill
            tlpSedangDilayani.Margin = New Padding(0)
            tlpSedangDilayani.Name = "tlpSedangDilayani"
            tlpSedangDilayani.Padding = New Padding(0, 6, 0, 0)
            tlpSedangDilayani.RowCount = 1
            tlpSedangDilayani.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpSedangDilayani.Size = New Size(780, 103)
            tlpSedangDilayani.TabIndex = 1

            ' pnlFilter
            pnlFilter.Controls.Add(lblFilterStatus)
            pnlFilter.Controls.Add(cmbFilterStatus)
            pnlFilter.Controls.Add(lblFilterPoli)
            pnlFilter.Controls.Add(cmbFilterPoli)
            pnlFilter.Controls.Add(grpRentang)
            pnlFilter.Dock = DockStyle.Fill
            pnlFilter.Margin = New Padding(0, 0, 0, 12)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.Size = New Size(804, 64)
            pnlFilter.TabIndex = 1

            grpRentang.BackColor = Color.Transparent
            grpRentang.Controls.Add(rdoSemuaTanggal)
            grpRentang.Controls.Add(rdoHariIni)
            grpRentang.Location = New Point(14, 6)
            grpRentang.Name = "grpRentang"
            grpRentang.Size = New Size(216, 48)
            grpRentang.TabIndex = 0
            grpRentang.TabStop = False
            grpRentang.Text = "Tanggal"

            rdoHariIni.AutoSize = True
            rdoHariIni.Checked = True
            rdoHariIni.Location = New Point(12, 19)
            rdoHariIni.Name = "rdoHariIni"
            rdoHariIni.Size = New Size(72, 23)
            rdoHariIni.TabIndex = 0
            rdoHariIni.TabStop = True
            rdoHariIni.Text = "Hari ini"
            rdoHariIni.UseVisualStyleBackColor = False

            rdoSemuaTanggal.AutoSize = True
            rdoSemuaTanggal.Location = New Point(108, 19)
            rdoSemuaTanggal.Name = "rdoSemuaTanggal"
            rdoSemuaTanggal.Size = New Size(70, 23)
            rdoSemuaTanggal.TabIndex = 1
            rdoSemuaTanggal.Text = "Semua"
            rdoSemuaTanggal.UseVisualStyleBackColor = False

            lblFilterPoli.AutoSize = True
            lblFilterPoli.BackColor = Color.Transparent
            lblFilterPoli.Location = New Point(246, 22)
            lblFilterPoli.Name = "lblFilterPoli"
            lblFilterPoli.Size = New Size(30, 19)
            lblFilterPoli.TabIndex = 1
            lblFilterPoli.Text = "Poli"

            cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterPoli.Items.AddRange(New Object() {"Semua", "Umum", "Gigi", "Anak", "KIA", "Penyakit Dalam", "Mata"})
            cmbFilterPoli.Location = New Point(284, 19)
            cmbFilterPoli.Name = "cmbFilterPoli"
            cmbFilterPoli.Size = New Size(176, 25)
            cmbFilterPoli.TabIndex = 2

            lblFilterStatus.AutoSize = True
            lblFilterStatus.BackColor = Color.Transparent
            lblFilterStatus.Location = New Point(478, 22)
            lblFilterStatus.Name = "lblFilterStatus"
            lblFilterStatus.Size = New Size(45, 19)
            lblFilterStatus.TabIndex = 3
            lblFilterStatus.Text = "Status"

            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Diperiksa", "Selesai", "Batal"})
            cmbFilterStatus.Location = New Point(530, 19)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.Size = New Size(166, 25)
            cmbFilterStatus.TabIndex = 4

            ' pnlGridAntrean
            pnlGridAntrean.Controls.Add(dgvAntrean)
            pnlGridAntrean.Dock = DockStyle.Fill
            pnlGridAntrean.Margin = New Padding(0)
            pnlGridAntrean.Name = "pnlGridAntrean"
            pnlGridAntrean.Padding = New Padding(12)
            pnlGridAntrean.Size = New Size(804, 436)
            pnlGridAntrean.TabIndex = 2

            ' dgvAntrean
            dgvAntrean.AllowUserToAddRows = False
            dgvAntrean.AllowUserToDeleteRows = False
            dgvAntrean.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvAntrean.Columns.AddRange(New DataGridViewColumn() {colIdAntrean, colIdPasien, colIdDokter, colNoAntrean, colNoRm, colNamaPasien, colPoli, colDokter, colTanggal, colStatusAntrean})
            dgvAntrean.Dock = DockStyle.Fill
            dgvAntrean.Name = "dgvAntrean"
            dgvAntrean.ReadOnly = True
            dgvAntrean.RowHeadersVisible = False
            dgvAntrean.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvAntrean.Size = New Size(780, 412)
            dgvAntrean.TabIndex = 0
            colIdAntrean.DataPropertyName = "id_antrean"
            colIdAntrean.HeaderText = "ID"
            colIdAntrean.Name = "colIdAntrean"
            colIdAntrean.ReadOnly = True
            colIdAntrean.Visible = False
            colIdPasien.DataPropertyName = "id_pasien"
            colIdPasien.HeaderText = "ID Pasien"
            colIdPasien.Name = "colIdPasien"
            colIdPasien.ReadOnly = True
            colIdPasien.Visible = False
            colIdDokter.DataPropertyName = "id_dokter"
            colIdDokter.HeaderText = "ID Dokter"
            colIdDokter.Name = "colIdDokter"
            colIdDokter.ReadOnly = True
            colIdDokter.Visible = False
            colNoAntrean.DataPropertyName = "no_antrean"
            colNoAntrean.HeaderText = "No Antrean"
            colNoAntrean.Name = "colNoAntrean"
            colNoAntrean.ReadOnly = True
            colNoRm.DataPropertyName = "no_rm"
            colNoRm.HeaderText = "No RM"
            colNoRm.Name = "colNoRm"
            colNoRm.ReadOnly = True
            colNamaPasien.DataPropertyName = "nama_pasien"
            colNamaPasien.HeaderText = "Nama"
            colNamaPasien.Name = "colNamaPasien"
            colNamaPasien.ReadOnly = True
            colPoli.DataPropertyName = "poli_tujuan"
            colPoli.HeaderText = "Poli"
            colPoli.Name = "colPoli"
            colPoli.ReadOnly = True
            colDokter.DataPropertyName = "nama_dokter"
            colDokter.HeaderText = "Dokter"
            colDokter.Name = "colDokter"
            colDokter.ReadOnly = True
            colTanggal.DataPropertyName = "tgl_antrean"
            colTanggal.HeaderText = "Tanggal"
            colTanggal.Name = "colTanggal"
            colTanggal.ReadOnly = True
            colStatusAntrean.DataPropertyName = "status_antrean"
            colStatusAntrean.HeaderText = "Status"
            colStatusAntrean.Name = "colStatusAntrean"
            colStatusAntrean.ReadOnly = True

            dlgSimpanStruk.Filter = "PDF (*.pdf)|*.pdf"
            dlgSimpanStruk.Title = "Simpan Struk Antrean"

            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1160, 640)
            Controls.Add(tlpMain)
            Font = New Font("Segoe UI", 10.0F)
            MinimumSize = New Size(1050, 600)
            Name = "FrmAntrean"
            Text = "Medika — Pendaftaran dan Antrean"

            CType(dgvAntrean, ComponentModel.ISupportInitialize).EndInit()
            pnlGridAntrean.ResumeLayout(False)
            grpRentang.ResumeLayout(False)
            grpRentang.PerformLayout()
            pnlFilter.ResumeLayout(False)
            pnlFilter.PerformLayout()
            pnlSedangDilayani.ResumeLayout(False)
            pnlSedangDilayani.PerformLayout()
            tlpKanan.ResumeLayout(False)
            pnlEditor.ResumeLayout(False)
            pnlEditor.PerformLayout()
            tlpMain.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpMain As TableLayoutPanel
        Friend WithEvents pnlEditor As RoundedPanel
        Friend WithEvents lblCariPasien As Label
        Friend WithEvents txtCariPasien As TextBox
        Friend WithEvents lblPasien As Label
        Friend WithEvents cmbPasien As ComboBox
        Friend WithEvents lblTglAntrean As Label
        Friend WithEvents dtpTglAntrean As DateTimePicker
        Friend WithEvents lblPoli As Label
        Friend WithEvents cmbPoli As ComboBox
        Friend WithEvents lblDokter As Label
        Friend WithEvents cmbDokter As ComboBox
        Friend WithEvents lblStatus As Label
        Friend WithEvents cmbStatus As ComboBox
        Friend WithEvents lblNomor As Label
        Friend WithEvents lblNoAntrean As Label
        Friend WithEvents btnAmbilAntrean As Guna2Button
        Friend WithEvents btnPanggil As Guna2Button
        Friend WithEvents btnSelesai As Guna2Button
        Friend WithEvents btnBatalAntrean As Guna2Button
        Friend WithEvents btnUbah As Guna2Button
        Friend WithEvents btnHapus As Guna2Button
        Friend WithEvents btnCetakStruk As Guna2Button
        Friend WithEvents btnLayarAntrean As Guna2Button
        Friend WithEvents tlpKanan As TableLayoutPanel
        Friend WithEvents pnlSedangDilayani As RoundedPanel
        Friend WithEvents lblJudulSedangDilayani As Label
        Friend WithEvents tlpSedangDilayani As TableLayoutPanel
        Friend WithEvents pnlFilter As RoundedPanel
        Friend WithEvents grpRentang As GroupBox
        Friend WithEvents rdoHariIni As RadioButton
        Friend WithEvents rdoSemuaTanggal As RadioButton
        Friend WithEvents lblFilterPoli As Label
        Friend WithEvents cmbFilterPoli As ComboBox
        Friend WithEvents lblFilterStatus As Label
        Friend WithEvents cmbFilterStatus As ComboBox
        Friend WithEvents pnlGridAntrean As RoundedPanel
        Friend WithEvents dgvAntrean As DataGridView
        Friend WithEvents colIdAntrean As DataGridViewTextBoxColumn
        Friend WithEvents colIdPasien As DataGridViewTextBoxColumn
        Friend WithEvents colIdDokter As DataGridViewTextBoxColumn
        Friend WithEvents colNoAntrean As DataGridViewTextBoxColumn
        Friend WithEvents colNoRm As DataGridViewTextBoxColumn
        Friend WithEvents colNamaPasien As DataGridViewTextBoxColumn
        Friend WithEvents colPoli As DataGridViewTextBoxColumn
        Friend WithEvents colDokter As DataGridViewTextBoxColumn
        Friend WithEvents colTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colStatusAntrean As DataGridViewTextBoxColumn
        Friend WithEvents dlgSimpanStruk As SaveFileDialog
    End Class
End Namespace
