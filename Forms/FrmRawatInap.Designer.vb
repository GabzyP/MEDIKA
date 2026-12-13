Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmRawatInap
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
            tlpKiri = New TableLayoutPanel()
            pnlKamar = New RoundedPanel()
            tlpKamar = New TableLayoutPanel()
            tlpKamarHeader = New TableLayoutPanel()
            lblJudulKamar = New Label()
            btnMasterKamar = New Guna2Button()
            flpKamar = New FlowLayoutPanel()
            pnlFilter = New RoundedPanel()
            tlpFilter = New TableLayoutPanel()
            lblFilterStatus = New Label()
            cmbFilterStatus = New ComboBox()
            lblCari = New Label()
            txtCari = New TextBox()
            pnlGrid = New RoundedPanel()
            dgvRawatInap = New DataGridView()
            colIdInap = New DataGridViewTextBoxColumn()
            colNoRm = New DataGridViewTextBoxColumn()
            colPasien = New DataGridViewTextBoxColumn()
            colKamar = New DataGridViewTextBoxColumn()
            colKelas = New DataGridViewTextBoxColumn()
            colTglMasuk = New DataGridViewTextBoxColumn()
            colTglMasukIso = New DataGridViewTextBoxColumn()
            colTglKeluar = New DataGridViewTextBoxColumn()
            colLama = New DataGridViewTextBoxColumn()
            colTarifHarian = New DataGridViewTextBoxColumn()
            colTotalBiaya = New DataGridViewTextBoxColumn()
            colStatus = New DataGridViewTextBoxColumn()
            colDiagnosa = New DataGridViewTextBoxColumn()
            pnlEditor = New RoundedPanel()
            lblJudulAdmisi = New Label()
            lblKunjungan = New Label()
            cmbKunjungan = New ComboBox()
            lblPasienInfo = New Label()
            txtPasienInfo = New TextBox()
            lblKamarPilih = New Label()
            cmbKamar = New ComboBox()
            lblTglMasuk = New Label()
            dtpTglMasuk = New DateTimePicker()
            lblDiagnosa = New Label()
            txtDiagnosaMasuk = New TextBox()
            lblCatatan = New Label()
            txtCatatan = New TextBox()
            btnCheckIn = New Guna2Button()
            pnlCheckout = New RoundedPanel()
            lblJudulCheckout = New Label()
            lblCheckoutInfo = New Label()
            lblTglKeluar = New Label()
            dtpTglKeluar = New DateTimePicker()
            lblEstimasiBiaya = New Label()
            btnPulang = New Guna2Button()
            btnBatalInap = New Guna2Button()
            btnBersihkan = New Guna2Button()

            tlpMain.SuspendLayout()
            tlpKiri.SuspendLayout()
            pnlKamar.SuspendLayout()
            tlpKamar.SuspendLayout()
            tlpKamarHeader.SuspendLayout()
            pnlFilter.SuspendLayout()
            tlpFilter.SuspendLayout()
            pnlGrid.SuspendLayout()
            CType(dgvRawatInap, ComponentModel.ISupportInitialize).BeginInit()
            pnlEditor.SuspendLayout()
            pnlCheckout.SuspendLayout()
            SuspendLayout()

            ' tlpMain
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 376.0F))
            tlpMain.Controls.Add(tlpKiri, 0, 0)
            tlpMain.Controls.Add(pnlEditor, 1, 0)
            tlpMain.Dock = DockStyle.Fill
            tlpMain.Margin = New Padding(0)
            tlpMain.Name = "tlpMain"
            tlpMain.RowCount = 1
            tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpMain.Size = New Size(1160, 640)
            tlpMain.TabIndex = 0

            ' tlpKiri
            tlpKiri.ColumnCount = 1
            tlpKiri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpKiri.Controls.Add(pnlKamar, 0, 0)
            tlpKiri.Controls.Add(pnlFilter, 0, 1)
            tlpKiri.Controls.Add(pnlGrid, 0, 2)
            tlpKiri.Dock = DockStyle.Fill
            tlpKiri.Margin = New Padding(0, 0, 16, 0)
            tlpKiri.Name = "tlpKiri"
            tlpKiri.RowCount = 3
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 182.0F))
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 62.0F))
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpKiri.TabIndex = 0

            ' pnlKamar
            pnlKamar.Controls.Add(tlpKamar)
            pnlKamar.Dock = DockStyle.Fill
            pnlKamar.Margin = New Padding(0, 0, 0, 12)
            pnlKamar.Name = "pnlKamar"
            pnlKamar.Padding = New Padding(12, 10, 12, 8)

            tlpKamar.ColumnCount = 1
            tlpKamar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpKamar.Controls.Add(tlpKamarHeader, 0, 0)
            tlpKamar.Controls.Add(flpKamar, 0, 1)
            tlpKamar.Dock = DockStyle.Fill
            tlpKamar.Margin = New Padding(0)
            tlpKamar.Name = "tlpKamar"
            tlpKamar.RowCount = 2
            tlpKamar.RowStyles.Add(New RowStyle(SizeType.Absolute, 38.0F))
            tlpKamar.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            tlpKamarHeader.ColumnCount = 2
            tlpKamarHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpKamarHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 148.0F))
            tlpKamarHeader.Controls.Add(lblJudulKamar, 0, 0)
            tlpKamarHeader.Controls.Add(btnMasterKamar, 1, 0)
            tlpKamarHeader.Dock = DockStyle.Fill
            tlpKamarHeader.Margin = New Padding(0)
            tlpKamarHeader.Name = "tlpKamarHeader"
            tlpKamarHeader.RowCount = 1
            tlpKamarHeader.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            lblJudulKamar.Anchor = AnchorStyles.Left
            lblJudulKamar.AutoSize = True
            lblJudulKamar.BackColor = Color.Transparent
            lblJudulKamar.Name = "lblJudulKamar"
            lblJudulKamar.Text = "Papan Status Kamar & Bed"

            btnMasterKamar.Anchor = AnchorStyles.Right
            btnMasterKamar.Name = "btnMasterKamar"
            btnMasterKamar.Size = New Size(140, 32)
            btnMasterKamar.TabIndex = 0
            btnMasterKamar.Text = "Master Kamar"

            flpKamar.AutoScroll = True
            flpKamar.Dock = DockStyle.Fill
            flpKamar.FlowDirection = FlowDirection.LeftToRight
            flpKamar.Name = "flpKamar"
            flpKamar.Padding = New Padding(0, 4, 0, 0)
            flpKamar.TabIndex = 1
            flpKamar.WrapContents = False

            ' pnlFilter
            pnlFilter.Controls.Add(tlpFilter)
            pnlFilter.Dock = DockStyle.Fill
            pnlFilter.Margin = New Padding(0, 0, 0, 12)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.Padding = New Padding(12, 8, 12, 8)

            tlpFilter.ColumnCount = 4
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150.0F))
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFilter.Controls.Add(lblFilterStatus, 0, 0)
            tlpFilter.Controls.Add(cmbFilterStatus, 1, 0)
            tlpFilter.Controls.Add(lblCari, 2, 0)
            tlpFilter.Controls.Add(txtCari, 3, 0)
            tlpFilter.Dock = DockStyle.Fill
            tlpFilter.Name = "tlpFilter"
            tlpFilter.RowCount = 1
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            lblFilterStatus.Anchor = AnchorStyles.Left
            lblFilterStatus.AutoSize = True
            lblFilterStatus.BackColor = Color.Transparent
            lblFilterStatus.Margin = New Padding(0, 0, 8, 0)
            lblFilterStatus.Name = "lblFilterStatus"
            lblFilterStatus.Text = "Status"

            cmbFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Dirawat", "Pulang", "Batal"})
            cmbFilterStatus.Margin = New Padding(0, 3, 16, 3)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.TabIndex = 0

            lblCari.Anchor = AnchorStyles.Left
            lblCari.AutoSize = True
            lblCari.BackColor = Color.Transparent
            lblCari.Margin = New Padding(0, 0, 8, 0)
            lblCari.Name = "lblCari"
            lblCari.Text = "Cari"

            txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            txtCari.Margin = New Padding(0, 3, 0, 3)
            txtCari.Name = "txtCari"
            txtCari.PlaceholderText = "Nama pasien, No. RM, atau kamar..."
            txtCari.TabIndex = 1

            ' pnlGrid
            pnlGrid.Controls.Add(dgvRawatInap)
            pnlGrid.Dock = DockStyle.Fill
            pnlGrid.Margin = New Padding(0)
            pnlGrid.Name = "pnlGrid"
            pnlGrid.Padding = New Padding(12)

            dgvRawatInap.AllowUserToAddRows = False
            dgvRawatInap.AllowUserToDeleteRows = False
            dgvRawatInap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvRawatInap.Columns.AddRange(New DataGridViewColumn() {colIdInap, colNoRm, colPasien, colKamar, colKelas, colTglMasuk, colTglMasukIso, colTglKeluar, colLama, colTarifHarian, colTotalBiaya, colStatus, colDiagnosa})
            dgvRawatInap.Dock = DockStyle.Fill
            dgvRawatInap.Name = "dgvRawatInap"
            dgvRawatInap.ReadOnly = True
            dgvRawatInap.RowHeadersVisible = False
            dgvRawatInap.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvRawatInap.TabIndex = 0

            colIdInap.DataPropertyName = "id_rawat_inap"
            colIdInap.Name = "colIdInap"
            colIdInap.Visible = False
            colNoRm.DataPropertyName = "no_rm"
            colNoRm.FillWeight = 85.0F
            colNoRm.HeaderText = "No. RM"
            colNoRm.Name = "colNoRm"
            colPasien.DataPropertyName = "nama_pasien"
            colPasien.FillWeight = 115.0F
            colPasien.HeaderText = "Pasien"
            colPasien.Name = "colPasien"
            colKamar.DataPropertyName = "nama_kamar"
            colKamar.FillWeight = 90.0F
            colKamar.HeaderText = "Kamar"
            colKamar.Name = "colKamar"
            colKelas.DataPropertyName = "kelas"
            colKelas.FillWeight = 70.0F
            colKelas.HeaderText = "Kelas"
            colKelas.Name = "colKelas"
            colTglMasuk.DataPropertyName = "tgl_masuk_tampil"
            colTglMasuk.FillWeight = 78.0F
            colTglMasuk.HeaderText = "Masuk"
            colTglMasuk.Name = "colTglMasuk"
            colTglMasukIso.DataPropertyName = "tgl_masuk"
            colTglMasukIso.Name = "colTglMasukIso"
            colTglMasukIso.Visible = False
            colTglKeluar.DataPropertyName = "tgl_keluar_tampil"
            colTglKeluar.FillWeight = 78.0F
            colTglKeluar.HeaderText = "Keluar"
            colTglKeluar.Name = "colTglKeluar"
            colLama.DataPropertyName = "lama_inap"
            colLama.FillWeight = 55.0F
            colLama.HeaderText = "Hari"
            colLama.Name = "colLama"
            colTarifHarian.DataPropertyName = "tarif_harian"
            colTarifHarian.Name = "colTarifHarian"
            colTarifHarian.Visible = False
            colTotalBiaya.DataPropertyName = "total_biaya_inap"
            colTotalBiaya.FillWeight = 90.0F
            colTotalBiaya.HeaderText = "Total Biaya"
            colTotalBiaya.Name = "colTotalBiaya"
            colStatus.DataPropertyName = "status_inap"
            colStatus.FillWeight = 72.0F
            colStatus.HeaderText = "Status"
            colStatus.Name = "colStatus"
            colDiagnosa.DataPropertyName = "diagnosa_masuk"
            colDiagnosa.Name = "colDiagnosa"
            colDiagnosa.Visible = False

            ' pnlEditor
            pnlEditor.AutoScroll = True
            pnlEditor.Controls.Add(btnBersihkan)
            pnlEditor.Controls.Add(pnlCheckout)
            pnlEditor.Controls.Add(btnCheckIn)
            pnlEditor.Controls.Add(txtCatatan)
            pnlEditor.Controls.Add(lblCatatan)
            pnlEditor.Controls.Add(txtDiagnosaMasuk)
            pnlEditor.Controls.Add(lblDiagnosa)
            pnlEditor.Controls.Add(dtpTglMasuk)
            pnlEditor.Controls.Add(lblTglMasuk)
            pnlEditor.Controls.Add(cmbKamar)
            pnlEditor.Controls.Add(lblKamarPilih)
            pnlEditor.Controls.Add(txtPasienInfo)
            pnlEditor.Controls.Add(lblPasienInfo)
            pnlEditor.Controls.Add(cmbKunjungan)
            pnlEditor.Controls.Add(lblKunjungan)
            pnlEditor.Controls.Add(lblJudulAdmisi)
            pnlEditor.Dock = DockStyle.Fill
            pnlEditor.Margin = New Padding(0)
            pnlEditor.Name = "pnlEditor"
            pnlEditor.TabIndex = 1

            lblJudulAdmisi.AutoSize = True
            lblJudulAdmisi.BackColor = Color.Transparent
            lblJudulAdmisi.Location = New Point(16, 14)
            lblJudulAdmisi.Name = "lblJudulAdmisi"
            lblJudulAdmisi.Text = "Admisi / Check-In Rawat Inap"

            lblKunjungan.AutoSize = True
            lblKunjungan.BackColor = Color.Transparent
            lblKunjungan.Location = New Point(16, 46)
            lblKunjungan.Name = "lblKunjungan"
            lblKunjungan.Text = "Kunjungan Asal"

            cmbKunjungan.DropDownStyle = ComboBoxStyle.DropDownList
            cmbKunjungan.Location = New Point(16, 68)
            cmbKunjungan.Name = "cmbKunjungan"
            cmbKunjungan.Size = New Size(326, 25)
            cmbKunjungan.TabIndex = 0

            lblPasienInfo.AutoSize = True
            lblPasienInfo.BackColor = Color.Transparent
            lblPasienInfo.Location = New Point(16, 100)
            lblPasienInfo.Name = "lblPasienInfo"
            lblPasienInfo.Text = "Pasien"

            txtPasienInfo.Location = New Point(16, 122)
            txtPasienInfo.Name = "txtPasienInfo"
            txtPasienInfo.ReadOnly = True
            txtPasienInfo.Size = New Size(326, 25)
            txtPasienInfo.TabIndex = 1
            txtPasienInfo.TabStop = False

            lblKamarPilih.AutoSize = True
            lblKamarPilih.BackColor = Color.Transparent
            lblKamarPilih.Location = New Point(16, 154)
            lblKamarPilih.Name = "lblKamarPilih"
            lblKamarPilih.Text = "Kamar Tersedia"

            cmbKamar.DropDownStyle = ComboBoxStyle.DropDownList
            cmbKamar.Location = New Point(16, 176)
            cmbKamar.Name = "cmbKamar"
            cmbKamar.Size = New Size(326, 25)
            cmbKamar.TabIndex = 2

            lblTglMasuk.AutoSize = True
            lblTglMasuk.BackColor = Color.Transparent
            lblTglMasuk.Location = New Point(16, 208)
            lblTglMasuk.Name = "lblTglMasuk"
            lblTglMasuk.Text = "Tanggal Masuk"

            dtpTglMasuk.Format = DateTimePickerFormat.Short
            dtpTglMasuk.Location = New Point(16, 230)
            dtpTglMasuk.Name = "dtpTglMasuk"
            dtpTglMasuk.Size = New Size(326, 25)
            dtpTglMasuk.TabIndex = 3

            lblDiagnosa.AutoSize = True
            lblDiagnosa.BackColor = Color.Transparent
            lblDiagnosa.Location = New Point(16, 262)
            lblDiagnosa.Name = "lblDiagnosa"
            lblDiagnosa.Text = "Diagnosa Masuk"

            txtDiagnosaMasuk.Location = New Point(16, 284)
            txtDiagnosaMasuk.Multiline = True
            txtDiagnosaMasuk.Name = "txtDiagnosaMasuk"
            txtDiagnosaMasuk.Size = New Size(326, 50)
            txtDiagnosaMasuk.TabIndex = 4

            lblCatatan.AutoSize = True
            lblCatatan.BackColor = Color.Transparent
            lblCatatan.Location = New Point(16, 342)
            lblCatatan.Name = "lblCatatan"
            lblCatatan.Text = "Catatan"

            txtCatatan.Location = New Point(16, 364)
            txtCatatan.Multiline = True
            txtCatatan.Name = "txtCatatan"
            txtCatatan.Size = New Size(326, 46)
            txtCatatan.TabIndex = 5

            btnCheckIn.Location = New Point(16, 420)
            btnCheckIn.Name = "btnCheckIn"
            btnCheckIn.Size = New Size(326, 36)
            btnCheckIn.TabIndex = 6
            btnCheckIn.Text = "Check-In Rawat Inap"

            ' pnlCheckout
            pnlCheckout.Controls.Add(btnBatalInap)
            pnlCheckout.Controls.Add(btnPulang)
            pnlCheckout.Controls.Add(lblEstimasiBiaya)
            pnlCheckout.Controls.Add(dtpTglKeluar)
            pnlCheckout.Controls.Add(lblTglKeluar)
            pnlCheckout.Controls.Add(lblCheckoutInfo)
            pnlCheckout.Controls.Add(lblJudulCheckout)
            pnlCheckout.Enabled = False
            pnlCheckout.Location = New Point(16, 468)
            pnlCheckout.Name = "pnlCheckout"
            pnlCheckout.Size = New Size(326, 214)

            lblJudulCheckout.AutoSize = True
            lblJudulCheckout.BackColor = Color.Transparent
            lblJudulCheckout.Location = New Point(12, 10)
            lblJudulCheckout.Name = "lblJudulCheckout"
            lblJudulCheckout.Text = "Pemulangan / Check-Out"

            lblCheckoutInfo.AutoSize = False
            lblCheckoutInfo.BackColor = Color.Transparent
            lblCheckoutInfo.Location = New Point(12, 34)
            lblCheckoutInfo.Name = "lblCheckoutInfo"
            lblCheckoutInfo.Size = New Size(302, 34)
            lblCheckoutInfo.Text = "Pilih pasien berstatus Dirawat pada tabel."

            lblTglKeluar.AutoSize = True
            lblTglKeluar.BackColor = Color.Transparent
            lblTglKeluar.Location = New Point(12, 74)
            lblTglKeluar.Name = "lblTglKeluar"
            lblTglKeluar.Text = "Tanggal Keluar"

            dtpTglKeluar.Format = DateTimePickerFormat.Short
            dtpTglKeluar.Location = New Point(12, 96)
            dtpTglKeluar.Name = "dtpTglKeluar"
            dtpTglKeluar.Size = New Size(302, 25)
            dtpTglKeluar.TabIndex = 0

            lblEstimasiBiaya.AutoSize = False
            lblEstimasiBiaya.BackColor = Color.Transparent
            lblEstimasiBiaya.Location = New Point(12, 128)
            lblEstimasiBiaya.Name = "lblEstimasiBiaya"
            lblEstimasiBiaya.Size = New Size(302, 22)
            lblEstimasiBiaya.Text = "Lama inap: 0 hari · Total: Rp0"

            btnPulang.Location = New Point(12, 162)
            btnPulang.Name = "btnPulang"
            btnPulang.Size = New Size(146, 36)
            btnPulang.TabIndex = 1
            btnPulang.Text = "Pulangkan"

            btnBatalInap.Location = New Point(168, 162)
            btnBatalInap.Name = "btnBatalInap"
            btnBatalInap.Size = New Size(146, 36)
            btnBatalInap.TabIndex = 2
            btnBatalInap.Text = "Batalkan"

            btnBersihkan.Location = New Point(16, 692)
            btnBersihkan.Name = "btnBersihkan"
            btnBersihkan.Size = New Size(326, 36)
            btnBersihkan.TabIndex = 8
            btnBersihkan.Text = "Mode Admisi Baru"

            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1160, 640)
            Controls.Add(tlpMain)
            Font = New Font("Segoe UI", 10.0F)
            Name = "FrmRawatInap"
            Text = "Medika — Rawat Inap"

            pnlCheckout.ResumeLayout(False)
            pnlCheckout.PerformLayout()
            pnlEditor.ResumeLayout(False)
            pnlEditor.PerformLayout()
            CType(dgvRawatInap, ComponentModel.ISupportInitialize).EndInit()
            pnlGrid.ResumeLayout(False)
            tlpFilter.ResumeLayout(False)
            tlpFilter.PerformLayout()
            pnlFilter.ResumeLayout(False)
            tlpKamarHeader.ResumeLayout(False)
            tlpKamarHeader.PerformLayout()
            tlpKamar.ResumeLayout(False)
            pnlKamar.ResumeLayout(False)
            tlpKiri.ResumeLayout(False)
            tlpMain.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpMain As TableLayoutPanel
        Friend WithEvents tlpKiri As TableLayoutPanel
        Friend WithEvents pnlKamar As RoundedPanel
        Friend WithEvents tlpKamar As TableLayoutPanel
        Friend WithEvents tlpKamarHeader As TableLayoutPanel
        Friend WithEvents lblJudulKamar As Label
        Friend WithEvents btnMasterKamar As Guna2Button
        Friend WithEvents flpKamar As FlowLayoutPanel
        Friend WithEvents pnlFilter As RoundedPanel
        Friend WithEvents tlpFilter As TableLayoutPanel
        Friend WithEvents lblFilterStatus As Label
        Friend WithEvents cmbFilterStatus As ComboBox
        Friend WithEvents lblCari As Label
        Friend WithEvents txtCari As TextBox
        Friend WithEvents pnlGrid As RoundedPanel
        Friend WithEvents dgvRawatInap As DataGridView
        Friend WithEvents colIdInap As DataGridViewTextBoxColumn
        Friend WithEvents colNoRm As DataGridViewTextBoxColumn
        Friend WithEvents colPasien As DataGridViewTextBoxColumn
        Friend WithEvents colKamar As DataGridViewTextBoxColumn
        Friend WithEvents colKelas As DataGridViewTextBoxColumn
        Friend WithEvents colTglMasuk As DataGridViewTextBoxColumn
        Friend WithEvents colTglMasukIso As DataGridViewTextBoxColumn
        Friend WithEvents colTglKeluar As DataGridViewTextBoxColumn
        Friend WithEvents colLama As DataGridViewTextBoxColumn
        Friend WithEvents colTarifHarian As DataGridViewTextBoxColumn
        Friend WithEvents colTotalBiaya As DataGridViewTextBoxColumn
        Friend WithEvents colStatus As DataGridViewTextBoxColumn
        Friend WithEvents colDiagnosa As DataGridViewTextBoxColumn
        Friend WithEvents pnlEditor As RoundedPanel
        Friend WithEvents lblJudulAdmisi As Label
        Friend WithEvents lblKunjungan As Label
        Friend WithEvents cmbKunjungan As ComboBox
        Friend WithEvents lblPasienInfo As Label
        Friend WithEvents txtPasienInfo As TextBox
        Friend WithEvents lblKamarPilih As Label
        Friend WithEvents cmbKamar As ComboBox
        Friend WithEvents lblTglMasuk As Label
        Friend WithEvents dtpTglMasuk As DateTimePicker
        Friend WithEvents lblDiagnosa As Label
        Friend WithEvents txtDiagnosaMasuk As TextBox
        Friend WithEvents lblCatatan As Label
        Friend WithEvents txtCatatan As TextBox
        Friend WithEvents btnCheckIn As Guna2Button
        Friend WithEvents pnlCheckout As RoundedPanel
        Friend WithEvents lblJudulCheckout As Label
        Friend WithEvents lblCheckoutInfo As Label
        Friend WithEvents lblTglKeluar As Label
        Friend WithEvents dtpTglKeluar As DateTimePicker
        Friend WithEvents lblEstimasiBiaya As Label
        Friend WithEvents btnPulang As Guna2Button
        Friend WithEvents btnBatalInap As Guna2Button
        Friend WithEvents btnBersihkan As Guna2Button
    End Class
End Namespace
