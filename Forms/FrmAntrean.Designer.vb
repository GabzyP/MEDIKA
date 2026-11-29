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
            pnlEditor = New Panel()
            btnCetakStruk = New Button()
            btnHapus = New Button()
            btnUbah = New Button()
            btnBatalAntrean = New Button()
            btnSelesai = New Button()
            btnPanggil = New Button()
            btnAmbilAntrean = New Button()
            lblNoAntrean = New Label()
            lblNomor = New Label()
            cmbStatus = New ComboBox()
            lblStatus = New Label()
            cmbPoli = New ComboBox()
            lblPoli = New Label()
            dtpTglAntrean = New DateTimePicker()
            lblTglAntrean = New Label()
            cmbPasien = New ComboBox()
            lblPasien = New Label()
            txtCariPasien = New TextBox()
            lblCariPasien = New Label()
            pnlFilter = New Panel()
            lblFilterStatus = New Label()
            cmbFilterStatus = New ComboBox()
            lblFilterPoli = New Label()
            cmbFilterPoli = New ComboBox()
            grpRentang = New GroupBox()
            rdoSemuaTanggal = New RadioButton()
            rdoHariIni = New RadioButton()
            dgvAntrean = New DataGridView()
            colIdAntrean = New DataGridViewTextBoxColumn()
            colIdPasien = New DataGridViewTextBoxColumn()
            colNoAntrean = New DataGridViewTextBoxColumn()
            colNoRm = New DataGridViewTextBoxColumn()
            colNamaPasien = New DataGridViewTextBoxColumn()
            colPoli = New DataGridViewTextBoxColumn()
            colTanggal = New DataGridViewTextBoxColumn()
            colStatusAntrean = New DataGridViewTextBoxColumn()
            dlgSimpanStruk = New SaveFileDialog()
            pnlEditor.SuspendLayout()
            pnlFilter.SuspendLayout()
            grpRentang.SuspendLayout()
            CType(dgvAntrean, ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()
            ' 
            ' pnlEditor
            ' 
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
            pnlEditor.Controls.Add(cmbPoli)
            pnlEditor.Controls.Add(lblPoli)
            pnlEditor.Controls.Add(dtpTglAntrean)
            pnlEditor.Controls.Add(lblTglAntrean)
            pnlEditor.Controls.Add(cmbPasien)
            pnlEditor.Controls.Add(lblPasien)
            pnlEditor.Controls.Add(txtCariPasien)
            pnlEditor.Controls.Add(lblCariPasien)
            pnlEditor.Dock = DockStyle.Left
            pnlEditor.Location = New Point(0, 0)
            pnlEditor.Name = "pnlEditor"
            pnlEditor.Size = New Size(345, 640)
            pnlEditor.TabIndex = 3
            ' 
            ' btnCetakStruk
            ' 
            btnCetakStruk.Location = New Point(180, 556)
            btnCetakStruk.Name = "btnCetakStruk"
            btnCetakStruk.Size = New Size(150, 34)
            btnCetakStruk.TabIndex = 18
            btnCetakStruk.Text = "Cetak Struk"
            btnCetakStruk.UseVisualStyleBackColor = True
            ' 
            ' btnHapus
            ' 
            btnHapus.Location = New Point(18, 556)
            btnHapus.Name = "btnHapus"
            btnHapus.Size = New Size(150, 34)
            btnHapus.TabIndex = 17
            btnHapus.Text = "Hapus"
            btnHapus.UseVisualStyleBackColor = True
            ' 
            ' btnUbah
            ' 
            btnUbah.Location = New Point(180, 516)
            btnUbah.Name = "btnUbah"
            btnUbah.Size = New Size(150, 34)
            btnUbah.TabIndex = 16
            btnUbah.Text = "Ubah Poli/Status"
            btnUbah.UseVisualStyleBackColor = True
            ' 
            ' btnBatalAntrean
            ' 
            btnBatalAntrean.Location = New Point(18, 516)
            btnBatalAntrean.Name = "btnBatalAntrean"
            btnBatalAntrean.Size = New Size(150, 34)
            btnBatalAntrean.TabIndex = 15
            btnBatalAntrean.Text = "Batal Antrean"
            btnBatalAntrean.UseVisualStyleBackColor = True
            ' 
            ' btnSelesai
            ' 
            btnSelesai.Location = New Point(180, 474)
            btnSelesai.Name = "btnSelesai"
            btnSelesai.Size = New Size(150, 36)
            btnSelesai.TabIndex = 14
            btnSelesai.Text = "Selesai"
            btnSelesai.UseVisualStyleBackColor = True
            ' 
            ' btnPanggil
            ' 
            btnPanggil.Location = New Point(18, 474)
            btnPanggil.Name = "btnPanggil"
            btnPanggil.Size = New Size(150, 36)
            btnPanggil.TabIndex = 13
            btnPanggil.Text = "Panggil"
            btnPanggil.UseVisualStyleBackColor = True
            ' 
            ' btnAmbilAntrean
            ' 
            btnAmbilAntrean.Location = New Point(18, 432)
            btnAmbilAntrean.Name = "btnAmbilAntrean"
            btnAmbilAntrean.Size = New Size(312, 36)
            btnAmbilAntrean.TabIndex = 12
            btnAmbilAntrean.Text = "Ambil Antrean"
            btnAmbilAntrean.UseVisualStyleBackColor = True
            ' 
            ' lblNoAntrean
            ' 
            lblNoAntrean.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
            lblNoAntrean.Location = New Point(18, 391)
            lblNoAntrean.Name = "lblNoAntrean"
            lblNoAntrean.Size = New Size(312, 38)
            lblNoAntrean.TabIndex = 11
            lblNoAntrean.Text = "-"
            ' 
            ' lblNomor
            ' 
            lblNomor.AutoSize = True
            lblNomor.Location = New Point(18, 363)
            lblNomor.Name = "lblNomor"
            lblNomor.Size = New Size(146, 28)
            lblNomor.TabIndex = 10
            lblNomor.Text = "Nomor antrean"
            ' 
            ' cmbStatus
            ' 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbStatus.Items.AddRange(New Object() {"Menunggu", "Diperiksa", "Selesai", "Batal"})
            cmbStatus.Location = New Point(18, 324)
            cmbStatus.Name = "cmbStatus"
            cmbStatus.Size = New Size(312, 36)
            cmbStatus.TabIndex = 9
            ' 
            ' lblStatus
            ' 
            lblStatus.AutoSize = True
            lblStatus.Location = New Point(14, 293)
            lblStatus.Name = "lblStatus"
            lblStatus.Size = New Size(65, 28)
            lblStatus.TabIndex = 8
            lblStatus.Text = "Status"
            ' 
            ' cmbPoli
            ' 
            cmbPoli.DropDownStyle = ComboBoxStyle.DropDownList
            cmbPoli.Items.AddRange(New Object() {"Umum", "Gigi", "Anak", "KIA", "Penyakit Dalam", "Mata"})
            cmbPoli.Location = New Point(18, 254)
            cmbPoli.Name = "cmbPoli"
            cmbPoli.Size = New Size(312, 36)
            cmbPoli.TabIndex = 7
            ' 
            ' lblPoli
            ' 
            lblPoli.AutoSize = True
            lblPoli.Location = New Point(18, 223)
            lblPoli.Name = "lblPoli"
            lblPoli.Size = New Size(44, 28)
            lblPoli.TabIndex = 6
            lblPoli.Text = "Poli"
            ' 
            ' dtpTglAntrean
            ' 
            dtpTglAntrean.Format = DateTimePickerFormat.Short
            dtpTglAntrean.Location = New Point(18, 186)
            dtpTglAntrean.MinDate = New Date(2026, 11, 29, 0, 0, 0, 0)
            dtpTglAntrean.Name = "dtpTglAntrean"
            dtpTglAntrean.Size = New Size(312, 34)
            dtpTglAntrean.TabIndex = 5
            ' 
            ' lblTglAntrean
            ' 
            lblTglAntrean.AutoSize = True
            lblTglAntrean.Location = New Point(18, 155)
            lblTglAntrean.Name = "lblTglAntrean"
            lblTglAntrean.Size = New Size(154, 28)
            lblTglAntrean.TabIndex = 4
            lblTglAntrean.Text = "Tanggal Antrean"
            ' 
            ' cmbPasien
            ' 
            cmbPasien.DropDownStyle = ComboBoxStyle.DropDownList
            cmbPasien.Location = New Point(18, 116)
            cmbPasien.Name = "cmbPasien"
            cmbPasien.Size = New Size(312, 36)
            cmbPasien.TabIndex = 3
            ' 
            ' lblPasien
            ' 
            lblPasien.AutoSize = True
            lblPasien.Location = New Point(14, 85)
            lblPasien.Name = "lblPasien"
            lblPasien.Size = New Size(66, 28)
            lblPasien.TabIndex = 2
            lblPasien.Text = "Pasien"
            ' 
            ' txtCariPasien
            ' 
            txtCariPasien.Location = New Point(18, 38)
            txtCariPasien.Name = "txtCariPasien"
            txtCariPasien.Size = New Size(312, 34)
            txtCariPasien.TabIndex = 1
            ' 
            ' lblCariPasien
            ' 
            lblCariPasien.AutoSize = True
            lblCariPasien.Location = New Point(14, 7)
            lblCariPasien.Name = "lblCariPasien"
            lblCariPasien.Size = New Size(105, 28)
            lblCariPasien.TabIndex = 0
            lblCariPasien.Text = "Cari Pasien"
            ' 
            ' pnlFilter
            ' 
            pnlFilter.Controls.Add(lblFilterStatus)
            pnlFilter.Controls.Add(cmbFilterStatus)
            pnlFilter.Controls.Add(lblFilterPoli)
            pnlFilter.Controls.Add(cmbFilterPoli)
            pnlFilter.Controls.Add(grpRentang)
            pnlFilter.Dock = DockStyle.Top
            pnlFilter.Location = New Point(345, 0)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.Size = New Size(815, 66)
            pnlFilter.TabIndex = 2
            ' 
            ' lblFilterStatus
            ' 
            lblFilterStatus.AutoSize = True
            lblFilterStatus.Location = New Point(541, 25)
            lblFilterStatus.Name = "lblFilterStatus"
            lblFilterStatus.Size = New Size(65, 28)
            lblFilterStatus.TabIndex = 3
            lblFilterStatus.Text = "Status"
            ' 
            ' cmbFilterStatus
            ' 
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Diperiksa", "Selesai", "Batal"})
            cmbFilterStatus.Location = New Point(623, 22)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.Size = New Size(180, 36)
            cmbFilterStatus.TabIndex = 4
            ' 
            ' lblFilterPoli
            ' 
            lblFilterPoli.AutoSize = True
            lblFilterPoli.Location = New Point(295, 25)
            lblFilterPoli.Name = "lblFilterPoli"
            lblFilterPoli.Size = New Size(44, 28)
            lblFilterPoli.TabIndex = 1
            lblFilterPoli.Text = "Poli"
            ' 
            ' cmbFilterPoli
            ' 
            cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterPoli.Items.AddRange(New Object() {"Semua", "Umum", "Gigi", "Anak", "KIA", "Penyakit Dalam", "Mata"})
            cmbFilterPoli.Location = New Point(345, 24)
            cmbFilterPoli.Name = "cmbFilterPoli"
            cmbFilterPoli.Size = New Size(190, 36)
            cmbFilterPoli.TabIndex = 2
            ' 
            ' grpRentang
            ' 
            grpRentang.Controls.Add(rdoSemuaTanggal)
            grpRentang.Controls.Add(rdoHariIni)
            grpRentang.Location = New Point(8, 5)
            grpRentang.Name = "grpRentang"
            grpRentang.Size = New Size(264, 54)
            grpRentang.TabIndex = 0
            grpRentang.TabStop = False
            grpRentang.Text = "Tanggal"
            ' 
            ' rdoSemuaTanggal
            ' 
            rdoSemuaTanggal.AutoSize = True
            rdoSemuaTanggal.Location = New Point(114, 22)
            rdoSemuaTanggal.Name = "rdoSemuaTanggal"
            rdoSemuaTanggal.Size = New Size(96, 32)
            rdoSemuaTanggal.TabIndex = 1
            rdoSemuaTanggal.Text = "Semua"
            rdoSemuaTanggal.UseVisualStyleBackColor = True
            ' 
            ' rdoHariIni
            ' 
            rdoHariIni.AutoSize = True
            rdoHariIni.Checked = True
            rdoHariIni.Location = New Point(9, 23)
            rdoHariIni.Name = "rdoHariIni"
            rdoHariIni.Size = New Size(99, 32)
            rdoHariIni.TabIndex = 0
            rdoHariIni.TabStop = True
            rdoHariIni.Text = "Hari ini"
            rdoHariIni.UseVisualStyleBackColor = True
            ' 
            ' dgvAntrean
            ' 
            dgvAntrean.AllowUserToAddRows = False
            dgvAntrean.AllowUserToDeleteRows = False
            dgvAntrean.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvAntrean.ColumnHeadersHeight = 34
            dgvAntrean.Columns.AddRange(New DataGridViewColumn() {colIdAntrean, colIdPasien, colNoAntrean, colNoRm, colNamaPasien, colPoli, colTanggal, colStatusAntrean})
            dgvAntrean.Dock = DockStyle.Fill
            dgvAntrean.Location = New Point(345, 66)
            dgvAntrean.Name = "dgvAntrean"
            dgvAntrean.ReadOnly = True
            dgvAntrean.RowHeadersVisible = False
            dgvAntrean.RowHeadersWidth = 62
            dgvAntrean.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvAntrean.Size = New Size(815, 574)
            dgvAntrean.TabIndex = 1
            ' 
            ' colIdAntrean
            ' 
            colIdAntrean.DataPropertyName = "id_antrean"
            colIdAntrean.HeaderText = "ID"
            colIdAntrean.MinimumWidth = 8
            colIdAntrean.Name = "colIdAntrean"
            colIdAntrean.ReadOnly = True
            colIdAntrean.Visible = False
            ' 
            ' colIdPasien
            ' 
            colIdPasien.DataPropertyName = "id_pasien"
            colIdPasien.HeaderText = "ID Pasien"
            colIdPasien.MinimumWidth = 8
            colIdPasien.Name = "colIdPasien"
            colIdPasien.ReadOnly = True
            colIdPasien.Visible = False
            ' 
            ' colNoAntrean
            ' 
            colNoAntrean.DataPropertyName = "no_antrean"
            colNoAntrean.HeaderText = "No Antrean"
            colNoAntrean.MinimumWidth = 8
            colNoAntrean.Name = "colNoAntrean"
            colNoAntrean.ReadOnly = True
            ' 
            ' colNoRm
            ' 
            colNoRm.DataPropertyName = "no_rm"
            colNoRm.HeaderText = "No RM"
            colNoRm.MinimumWidth = 8
            colNoRm.Name = "colNoRm"
            colNoRm.ReadOnly = True
            ' 
            ' colNamaPasien
            ' 
            colNamaPasien.DataPropertyName = "nama_pasien"
            colNamaPasien.HeaderText = "Nama"
            colNamaPasien.MinimumWidth = 8
            colNamaPasien.Name = "colNamaPasien"
            colNamaPasien.ReadOnly = True
            ' 
            ' colPoli
            ' 
            colPoli.DataPropertyName = "poli_tujuan"
            colPoli.HeaderText = "Poli"
            colPoli.MinimumWidth = 8
            colPoli.Name = "colPoli"
            colPoli.ReadOnly = True
            ' 
            ' colTanggal
            ' 
            colTanggal.DataPropertyName = "tgl_antrean"
            colTanggal.HeaderText = "Tanggal"
            colTanggal.MinimumWidth = 8
            colTanggal.Name = "colTanggal"
            colTanggal.ReadOnly = True
            ' 
            ' colStatusAntrean
            ' 
            colStatusAntrean.DataPropertyName = "status_antrean"
            colStatusAntrean.HeaderText = "Status"
            colStatusAntrean.MinimumWidth = 8
            colStatusAntrean.Name = "colStatusAntrean"
            colStatusAntrean.ReadOnly = True
            ' 
            ' dlgSimpanStruk
            ' 
            dlgSimpanStruk.Filter = "PDF (*.pdf)|*.pdf"
            dlgSimpanStruk.Title = "Simpan Struk Antrean"
            ' 
            ' FrmAntrean
            ' 
            AutoScaleDimensions = New SizeF(11F, 28F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1160, 640)
            Controls.Add(dgvAntrean)
            Controls.Add(pnlFilter)
            Controls.Add(pnlEditor)
            Font = New Font("Segoe UI", 10F)
            MinimumSize = New Size(1050, 600)
            Name = "FrmAntrean"
            Text = "Pendaftaran dan Antrean"
            pnlEditor.ResumeLayout(False)
            pnlEditor.PerformLayout()
            pnlFilter.ResumeLayout(False)
            pnlFilter.PerformLayout()
            grpRentang.ResumeLayout(False)
            grpRentang.PerformLayout()
            CType(dgvAntrean, ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
        End Sub
        Friend WithEvents pnlEditor As Panel
        Friend WithEvents lblCariPasien As Label
        Friend WithEvents txtCariPasien As TextBox
        Friend WithEvents lblPasien As Label
        Friend WithEvents cmbPasien As ComboBox
        Friend WithEvents lblTglAntrean As Label
        Friend WithEvents dtpTglAntrean As DateTimePicker
        Friend WithEvents lblPoli As Label
        Friend WithEvents cmbPoli As ComboBox
        Friend WithEvents lblStatus As Label
        Friend WithEvents cmbStatus As ComboBox
        Friend WithEvents lblNomor As Label
        Friend WithEvents lblNoAntrean As Label
        Friend WithEvents btnAmbilAntrean As Button
        Friend WithEvents btnPanggil As Button
        Friend WithEvents btnSelesai As Button
        Friend WithEvents btnBatalAntrean As Button
        Friend WithEvents btnUbah As Button
        Friend WithEvents btnHapus As Button
        Friend WithEvents btnCetakStruk As Button
        Friend WithEvents pnlFilter As Panel
        Friend WithEvents grpRentang As GroupBox
        Friend WithEvents rdoHariIni As RadioButton
        Friend WithEvents rdoSemuaTanggal As RadioButton
        Friend WithEvents lblFilterPoli As Label
        Friend WithEvents cmbFilterPoli As ComboBox
        Friend WithEvents lblFilterStatus As Label
        Friend WithEvents cmbFilterStatus As ComboBox
        Friend WithEvents dgvAntrean As DataGridView
        Friend WithEvents colIdAntrean As DataGridViewTextBoxColumn
        Friend WithEvents colIdPasien As DataGridViewTextBoxColumn
        Friend WithEvents colNoAntrean As DataGridViewTextBoxColumn
        Friend WithEvents colNoRm As DataGridViewTextBoxColumn
        Friend WithEvents colNamaPasien As DataGridViewTextBoxColumn
        Friend WithEvents colPoli As DataGridViewTextBoxColumn
        Friend WithEvents colTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colStatusAntrean As DataGridViewTextBoxColumn
        Friend WithEvents dlgSimpanStruk As SaveFileDialog
    End Class
End Namespace
