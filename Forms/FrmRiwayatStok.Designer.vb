Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmRiwayatStok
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
            tlpRoot = New TableLayoutPanel()
            pnlFilter = New RoundedPanel()
            tlpFilter = New TableLayoutPanel()
            tlpFilterInputs = New TableLayoutPanel()
            lblDari = New Label()
            dtpDari = New DateTimePicker()
            lblSampai = New Label()
            dtpSampai = New DateTimePicker()
            lblObat = New Label()
            cmbObat = New ComboBox()
            flpAksi = New FlowLayoutPanel()
            btnTerapkan = New Guna2Button()
            btnReset = New Guna2Button()
            btnEksporCsv = New Guna2Button()
            pnlGrid = New RoundedPanel()
            dgvRiwayatStok = New DataGridView()
            colTanggal = New DataGridViewTextBoxColumn()
            colKodeObat = New DataGridViewTextBoxColumn()
            colNamaObat = New DataGridViewTextBoxColumn()
            colPerubahan = New DataGridViewTextBoxColumn()
            colStokAkhir = New DataGridViewTextBoxColumn()
            colKeterangan = New DataGridViewTextBoxColumn()
            tlpFooter = New TableLayoutPanel()
            lblRingkasan = New Label()
            btnTutup = New Guna2Button()
            dlgSimpanCsv = New SaveFileDialog()

            tlpRoot.SuspendLayout()
            pnlFilter.SuspendLayout()
            tlpFilter.SuspendLayout()
            tlpFilterInputs.SuspendLayout()
            flpAksi.SuspendLayout()
            pnlGrid.SuspendLayout()
            CType(dgvRiwayatStok, ComponentModel.ISupportInitialize).BeginInit()
            tlpFooter.SuspendLayout()
            SuspendLayout()

            ' tlpRoot
            tlpRoot.ColumnCount = 1
            tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpRoot.Controls.Add(pnlFilter, 0, 0)
            tlpRoot.Controls.Add(pnlGrid, 0, 1)
            tlpRoot.Controls.Add(tlpFooter, 0, 2)
            tlpRoot.Dock = DockStyle.Fill
            tlpRoot.Margin = New Padding(0)
            tlpRoot.Name = "tlpRoot"
            tlpRoot.RowCount = 3
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 112.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F))
            tlpRoot.Size = New Size(948, 568)
            tlpRoot.TabIndex = 0

            ' pnlFilter
            pnlFilter.Controls.Add(tlpFilter)
            pnlFilter.Dock = DockStyle.Fill
            pnlFilter.Margin = New Padding(0, 0, 0, 12)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.Padding = New Padding(12, 10, 12, 10)
            pnlFilter.Size = New Size(948, 100)
            pnlFilter.TabIndex = 0

            ' tlpFilter
            tlpFilter.ColumnCount = 1
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFilter.Controls.Add(tlpFilterInputs, 0, 0)
            tlpFilter.Controls.Add(flpAksi, 0, 1)
            tlpFilter.Dock = DockStyle.Fill
            tlpFilter.Margin = New Padding(0)
            tlpFilter.Name = "tlpFilter"
            tlpFilter.RowCount = 2
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

            ' tlpFilterInputs
            tlpFilterInputs.ColumnCount = 6
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 136.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 136.0F))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFilterInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFilterInputs.Controls.Add(lblDari, 0, 0)
            tlpFilterInputs.Controls.Add(dtpDari, 1, 0)
            tlpFilterInputs.Controls.Add(lblSampai, 2, 0)
            tlpFilterInputs.Controls.Add(dtpSampai, 3, 0)
            tlpFilterInputs.Controls.Add(lblObat, 4, 0)
            tlpFilterInputs.Controls.Add(cmbObat, 5, 0)
            tlpFilterInputs.Dock = DockStyle.Fill
            tlpFilterInputs.Margin = New Padding(0)
            tlpFilterInputs.Name = "tlpFilterInputs"
            tlpFilterInputs.RowCount = 1
            tlpFilterInputs.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            lblDari.Anchor = AnchorStyles.Left
            lblDari.AutoSize = True
            lblDari.BackColor = Color.Transparent
            lblDari.Margin = New Padding(0, 0, 8, 0)
            lblDari.Name = "lblDari"
            lblDari.Text = "Dari"

            dtpDari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            dtpDari.Format = DateTimePickerFormat.Short
            dtpDari.Margin = New Padding(0, 3, 14, 3)
            dtpDari.Name = "dtpDari"
            dtpDari.TabIndex = 0

            lblSampai.Anchor = AnchorStyles.Left
            lblSampai.AutoSize = True
            lblSampai.BackColor = Color.Transparent
            lblSampai.Margin = New Padding(0, 0, 8, 0)
            lblSampai.Name = "lblSampai"
            lblSampai.Text = "Sampai"

            dtpSampai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            dtpSampai.Format = DateTimePickerFormat.Short
            dtpSampai.Margin = New Padding(0, 3, 14, 3)
            dtpSampai.Name = "dtpSampai"
            dtpSampai.TabIndex = 1

            lblObat.Anchor = AnchorStyles.Left
            lblObat.AutoSize = True
            lblObat.BackColor = Color.Transparent
            lblObat.Margin = New Padding(0, 0, 8, 0)
            lblObat.Name = "lblObat"
            lblObat.Text = "Obat"

            cmbObat.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            cmbObat.DropDownStyle = ComboBoxStyle.DropDownList
            cmbObat.Margin = New Padding(0, 3, 0, 3)
            cmbObat.Name = "cmbObat"
            cmbObat.TabIndex = 2

            ' flpAksi
            flpAksi.Controls.Add(btnTerapkan)
            flpAksi.Controls.Add(btnReset)
            flpAksi.Controls.Add(btnEksporCsv)
            flpAksi.Dock = DockStyle.Fill
            flpAksi.FlowDirection = FlowDirection.LeftToRight
            flpAksi.Margin = New Padding(0, 4, 0, 0)
            flpAksi.Name = "flpAksi"
            flpAksi.WrapContents = False

            btnTerapkan.Margin = New Padding(0, 0, 8, 0)
            btnTerapkan.Name = "btnTerapkan"
            btnTerapkan.Size = New Size(110, 32)
            btnTerapkan.TabIndex = 0
            btnTerapkan.Text = "Terapkan"

            btnReset.Margin = New Padding(0, 0, 8, 0)
            btnReset.Name = "btnReset"
            btnReset.Size = New Size(96, 32)
            btnReset.TabIndex = 1
            btnReset.Text = "Reset"

            btnEksporCsv.Margin = New Padding(0)
            btnEksporCsv.Name = "btnEksporCsv"
            btnEksporCsv.Size = New Size(134, 32)
            btnEksporCsv.TabIndex = 2
            btnEksporCsv.Text = "Ekspor CSV"

            ' pnlGrid
            pnlGrid.Controls.Add(dgvRiwayatStok)
            pnlGrid.Dock = DockStyle.Fill
            pnlGrid.Margin = New Padding(0, 0, 0, 12)
            pnlGrid.Name = "pnlGrid"
            pnlGrid.Padding = New Padding(12)
            pnlGrid.TabIndex = 1

            ' dgvRiwayatStok
            dgvRiwayatStok.AllowUserToAddRows = False
            dgvRiwayatStok.AllowUserToDeleteRows = False
            dgvRiwayatStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvRiwayatStok.Columns.AddRange(New DataGridViewColumn() {colTanggal, colKodeObat, colNamaObat, colPerubahan, colStokAkhir, colKeterangan})
            dgvRiwayatStok.Dock = DockStyle.Fill
            dgvRiwayatStok.Name = "dgvRiwayatStok"
            dgvRiwayatStok.ReadOnly = True
            dgvRiwayatStok.RowHeadersVisible = False
            dgvRiwayatStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvRiwayatStok.TabIndex = 0

            colTanggal.DataPropertyName = "tanggal_tampil"
            colTanggal.FillWeight = 80.0F
            colTanggal.HeaderText = "Tanggal"
            colTanggal.Name = "colTanggal"

            colKodeObat.DataPropertyName = "kode_obat"
            colKodeObat.FillWeight = 75.0F
            colKodeObat.HeaderText = "Kode Obat"
            colKodeObat.Name = "colKodeObat"

            colNamaObat.DataPropertyName = "nama_obat"
            colNamaObat.FillWeight = 140.0F
            colNamaObat.HeaderText = "Nama Obat"
            colNamaObat.Name = "colNamaObat"

            colPerubahan.DataPropertyName = "perubahan"
            colPerubahan.FillWeight = 70.0F
            colPerubahan.HeaderText = "Perubahan"
            colPerubahan.Name = "colPerubahan"

            colStokAkhir.DataPropertyName = "stok_akhir"
            colStokAkhir.FillWeight = 75.0F
            colStokAkhir.HeaderText = "Stok Akhir"
            colStokAkhir.Name = "colStokAkhir"

            colKeterangan.DataPropertyName = "keterangan"
            colKeterangan.FillWeight = 150.0F
            colKeterangan.HeaderText = "Keterangan"
            colKeterangan.Name = "colKeterangan"

            ' tlpFooter
            tlpFooter.ColumnCount = 2
            tlpFooter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFooter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130.0F))
            tlpFooter.Controls.Add(lblRingkasan, 0, 0)
            tlpFooter.Controls.Add(btnTutup, 1, 0)
            tlpFooter.Dock = DockStyle.Fill
            tlpFooter.Margin = New Padding(0)
            tlpFooter.Name = "tlpFooter"
            tlpFooter.RowCount = 1
            tlpFooter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            lblRingkasan.Anchor = AnchorStyles.Left
            lblRingkasan.AutoSize = True
            lblRingkasan.BackColor = Color.Transparent
            lblRingkasan.Name = "lblRingkasan"
            lblRingkasan.Text = "Total mutasi: 0"

            btnTutup.Anchor = AnchorStyles.Right
            btnTutup.Name = "btnTutup"
            btnTutup.Size = New Size(120, 36)
            btnTutup.TabIndex = 0
            btnTutup.Text = "Tutup"

            dlgSimpanCsv.Filter = "CSV (*.csv)|*.csv"
            dlgSimpanCsv.Title = "Ekspor Riwayat Mutasi Stok CSV"

            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            CancelButton = btnTutup
            ClientSize = New Size(980, 600)
            Controls.Add(tlpRoot)
            Font = New Font("Segoe UI", 10.0F)
            MinimumSize = New Size(860, 520)
            Name = "FrmRiwayatStok"
            Padding = New Padding(16)
            StartPosition = FormStartPosition.CenterParent
            Text = "Medika — Riwayat Mutasi Stok Obat"

            CType(dgvRiwayatStok, ComponentModel.ISupportInitialize).EndInit()
            tlpFooter.ResumeLayout(False)
            tlpFooter.PerformLayout()
            pnlGrid.ResumeLayout(False)
            flpAksi.ResumeLayout(False)
            tlpFilterInputs.ResumeLayout(False)
            tlpFilterInputs.PerformLayout()
            tlpFilter.ResumeLayout(False)
            pnlFilter.ResumeLayout(False)
            tlpRoot.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpRoot As TableLayoutPanel
        Friend WithEvents pnlFilter As RoundedPanel
        Friend WithEvents tlpFilter As TableLayoutPanel
        Friend WithEvents tlpFilterInputs As TableLayoutPanel
        Friend WithEvents lblDari As Label
        Friend WithEvents dtpDari As DateTimePicker
        Friend WithEvents lblSampai As Label
        Friend WithEvents dtpSampai As DateTimePicker
        Friend WithEvents lblObat As Label
        Friend WithEvents cmbObat As ComboBox
        Friend WithEvents flpAksi As FlowLayoutPanel
        Friend WithEvents btnTerapkan As Guna2Button
        Friend WithEvents btnReset As Guna2Button
        Friend WithEvents btnEksporCsv As Guna2Button
        Friend WithEvents pnlGrid As RoundedPanel
        Friend WithEvents dgvRiwayatStok As DataGridView
        Friend WithEvents colTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colKodeObat As DataGridViewTextBoxColumn
        Friend WithEvents colNamaObat As DataGridViewTextBoxColumn
        Friend WithEvents colPerubahan As DataGridViewTextBoxColumn
        Friend WithEvents colStokAkhir As DataGridViewTextBoxColumn
        Friend WithEvents colKeterangan As DataGridViewTextBoxColumn
        Friend WithEvents tlpFooter As TableLayoutPanel
        Friend WithEvents lblRingkasan As Label
        Friend WithEvents btnTutup As Guna2Button
        Friend WithEvents dlgSimpanCsv As SaveFileDialog
    End Class
End Namespace
