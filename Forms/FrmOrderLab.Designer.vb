Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmOrderLab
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
            pnlHeader = New RoundedPanel()
            tlpHeader = New TableLayoutPanel()
            lblJudul = New Label()
            lblInfoKunjungan = New Label()
            pnlPilih = New RoundedPanel()
            tlpPilih = New TableLayoutPanel()
            lblJudulPilih = New Label()
            dgvJenisLab = New DataGridView()
            colPilih = New DataGridViewCheckBoxColumn()
            colIdJenisLab = New DataGridViewTextBoxColumn()
            colKodeLab = New DataGridViewTextBoxColumn()
            colNamaLab = New DataGridViewTextBoxColumn()
            colRujukan = New DataGridViewTextBoxColumn()
            colSatuan = New DataGridViewTextBoxColumn()
            colTarif = New DataGridViewTextBoxColumn()
            pnlExisting = New RoundedPanel()
            tlpExisting = New TableLayoutPanel()
            lblJudulExisting = New Label()
            dgvOrderExisting = New DataGridView()
            colExTanggal = New DataGridViewTextBoxColumn()
            colExNama = New DataGridViewTextBoxColumn()
            colExStatus = New DataGridViewTextBoxColumn()
            colExTarif = New DataGridViewTextBoxColumn()
            tlpFooter = New TableLayoutPanel()
            lblTotalPilihan = New Label()
            flpButtons = New FlowLayoutPanel()
            btnSimpanOrder = New Guna2Button()
            btnTutup = New Guna2Button()

            tlpRoot.SuspendLayout()
            pnlHeader.SuspendLayout()
            tlpHeader.SuspendLayout()
            pnlPilih.SuspendLayout()
            tlpPilih.SuspendLayout()
            CType(dgvJenisLab, ComponentModel.ISupportInitialize).BeginInit()
            pnlExisting.SuspendLayout()
            tlpExisting.SuspendLayout()
            CType(dgvOrderExisting, ComponentModel.ISupportInitialize).BeginInit()
            tlpFooter.SuspendLayout()
            flpButtons.SuspendLayout()
            SuspendLayout()

            ' tlpRoot
            tlpRoot.ColumnCount = 1
            tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpRoot.Controls.Add(pnlHeader, 0, 0)
            tlpRoot.Controls.Add(pnlPilih, 0, 1)
            tlpRoot.Controls.Add(pnlExisting, 0, 2)
            tlpRoot.Controls.Add(tlpFooter, 0, 3)
            tlpRoot.Dock = DockStyle.Fill
            tlpRoot.Margin = New Padding(0)
            tlpRoot.Name = "tlpRoot"
            tlpRoot.RowCount = 4
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 76.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 58.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 42.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F))
            tlpRoot.Size = New Size(828, 568)
            tlpRoot.TabIndex = 0

            ' pnlHeader
            pnlHeader.AccentWidth = 5
            pnlHeader.Controls.Add(tlpHeader)
            pnlHeader.Dock = DockStyle.Fill
            pnlHeader.Margin = New Padding(0, 0, 0, 12)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Padding = New Padding(16, 10, 16, 10)
            pnlHeader.TabIndex = 0

            tlpHeader.BackColor = Color.Transparent
            tlpHeader.ColumnCount = 1
            tlpHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpHeader.Controls.Add(lblJudul, 0, 0)
            tlpHeader.Controls.Add(lblInfoKunjungan, 0, 1)
            tlpHeader.Dock = DockStyle.Fill
            tlpHeader.Margin = New Padding(0)
            tlpHeader.Name = "tlpHeader"
            tlpHeader.RowCount = 2
            tlpHeader.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
            tlpHeader.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))

            lblJudul.Anchor = AnchorStyles.Left
            lblJudul.AutoSize = True
            lblJudul.BackColor = Color.Transparent
            lblJudul.Name = "lblJudul"
            lblJudul.Text = "Order Pemeriksaan Laboratorium"

            lblInfoKunjungan.Anchor = AnchorStyles.Left
            lblInfoKunjungan.AutoSize = True
            lblInfoKunjungan.BackColor = Color.Transparent
            lblInfoKunjungan.Name = "lblInfoKunjungan"
            lblInfoKunjungan.Text = "Pasien: -"

            ' pnlPilih
            pnlPilih.Controls.Add(tlpPilih)
            pnlPilih.Dock = DockStyle.Fill
            pnlPilih.Margin = New Padding(0, 0, 0, 12)
            pnlPilih.Name = "pnlPilih"
            pnlPilih.Padding = New Padding(12)
            pnlPilih.TabIndex = 1

            tlpPilih.ColumnCount = 1
            tlpPilih.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpPilih.Controls.Add(lblJudulPilih, 0, 0)
            tlpPilih.Controls.Add(dgvJenisLab, 0, 1)
            tlpPilih.Dock = DockStyle.Fill
            tlpPilih.Margin = New Padding(0)
            tlpPilih.Name = "tlpPilih"
            tlpPilih.RowCount = 2
            tlpPilih.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
            tlpPilih.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            lblJudulPilih.Anchor = AnchorStyles.Left
            lblJudulPilih.AutoSize = True
            lblJudulPilih.BackColor = Color.Transparent
            lblJudulPilih.Name = "lblJudulPilih"
            lblJudulPilih.Text = "Centang pemeriksaan yang akan diorder:"

            dgvJenisLab.AllowUserToAddRows = False
            dgvJenisLab.AllowUserToDeleteRows = False
            dgvJenisLab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvJenisLab.Columns.AddRange(New DataGridViewColumn() {colPilih, colIdJenisLab, colKodeLab, colNamaLab, colRujukan, colSatuan, colTarif})
            dgvJenisLab.Dock = DockStyle.Fill
            dgvJenisLab.Name = "dgvJenisLab"
            dgvJenisLab.RowHeadersVisible = False
            dgvJenisLab.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvJenisLab.TabIndex = 0

            colPilih.FillWeight = 36.0F
            colPilih.HeaderText = "Pilih"
            colPilih.Name = "colPilih"
            colPilih.ReadOnly = False

            colIdJenisLab.DataPropertyName = "id_jenis_lab"
            colIdJenisLab.Name = "colIdJenisLab"
            colIdJenisLab.ReadOnly = True
            colIdJenisLab.Visible = False

            colKodeLab.DataPropertyName = "kode_lab"
            colKodeLab.FillWeight = 75.0F
            colKodeLab.HeaderText = "Kode"
            colKodeLab.Name = "colKodeLab"
            colKodeLab.ReadOnly = True

            colNamaLab.DataPropertyName = "nama_pemeriksaan"
            colNamaLab.FillWeight = 160.0F
            colNamaLab.HeaderText = "Pemeriksaan"
            colNamaLab.Name = "colNamaLab"
            colNamaLab.ReadOnly = True

            colRujukan.DataPropertyName = "nilai_rujukan"
            colRujukan.FillWeight = 100.0F
            colRujukan.HeaderText = "Nilai Rujukan"
            colRujukan.Name = "colRujukan"
            colRujukan.ReadOnly = True

            colSatuan.DataPropertyName = "satuan"
            colSatuan.FillWeight = 65.0F
            colSatuan.HeaderText = "Satuan"
            colSatuan.Name = "colSatuan"
            colSatuan.ReadOnly = True

            colTarif.DataPropertyName = "tarif"
            colTarif.FillWeight = 90.0F
            colTarif.HeaderText = "Tarif"
            colTarif.Name = "colTarif"
            colTarif.ReadOnly = True

            ' pnlExisting
            pnlExisting.Controls.Add(tlpExisting)
            pnlExisting.Dock = DockStyle.Fill
            pnlExisting.Margin = New Padding(0, 0, 0, 12)
            pnlExisting.Name = "pnlExisting"
            pnlExisting.Padding = New Padding(12)
            pnlExisting.TabIndex = 2

            tlpExisting.ColumnCount = 1
            tlpExisting.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpExisting.Controls.Add(lblJudulExisting, 0, 0)
            tlpExisting.Controls.Add(dgvOrderExisting, 0, 1)
            tlpExisting.Dock = DockStyle.Fill
            tlpExisting.Margin = New Padding(0)
            tlpExisting.Name = "tlpExisting"
            tlpExisting.RowCount = 2
            tlpExisting.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
            tlpExisting.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            lblJudulExisting.Anchor = AnchorStyles.Left
            lblJudulExisting.AutoSize = True
            lblJudulExisting.BackColor = Color.Transparent
            lblJudulExisting.Name = "lblJudulExisting"
            lblJudulExisting.Text = "Order Lab yang Sudah Tercatat pada Kunjungan Ini:"

            dgvOrderExisting.AllowUserToAddRows = False
            dgvOrderExisting.AllowUserToDeleteRows = False
            dgvOrderExisting.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvOrderExisting.Columns.AddRange(New DataGridViewColumn() {colExTanggal, colExNama, colExStatus, colExTarif})
            dgvOrderExisting.Dock = DockStyle.Fill
            dgvOrderExisting.Name = "dgvOrderExisting"
            dgvOrderExisting.ReadOnly = True
            dgvOrderExisting.RowHeadersVisible = False
            dgvOrderExisting.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvOrderExisting.TabIndex = 0

            colExTanggal.DataPropertyName = "tgl_tampil"
            colExTanggal.FillWeight = 80.0F
            colExTanggal.HeaderText = "Tanggal"
            colExTanggal.Name = "colExTanggal"

            colExNama.DataPropertyName = "nama_pemeriksaan"
            colExNama.FillWeight = 180.0F
            colExNama.HeaderText = "Pemeriksaan"
            colExNama.Name = "colExNama"

            colExStatus.DataPropertyName = "status_lab"
            colExStatus.FillWeight = 80.0F
            colExStatus.HeaderText = "Status"
            colExStatus.Name = "colExStatus"

            colExTarif.DataPropertyName = "tarif_saat_order"
            colExTarif.FillWeight = 90.0F
            colExTarif.HeaderText = "Tarif Order"
            colExTarif.Name = "colExTarif"

            ' tlpFooter
            tlpFooter.ColumnCount = 2
            tlpFooter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpFooter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            tlpFooter.Controls.Add(lblTotalPilihan, 0, 0)
            tlpFooter.Controls.Add(flpButtons, 1, 0)
            tlpFooter.Dock = DockStyle.Fill
            tlpFooter.Margin = New Padding(0)
            tlpFooter.Name = "tlpFooter"
            tlpFooter.RowCount = 1
            tlpFooter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            lblTotalPilihan.Anchor = AnchorStyles.Left
            lblTotalPilihan.AutoSize = True
            lblTotalPilihan.BackColor = Color.Transparent
            lblTotalPilihan.Name = "lblTotalPilihan"
            lblTotalPilihan.Text = "Dipilih: 0 pemeriksaan (Rp0)"

            flpButtons.AutoSize = True
            flpButtons.Controls.Add(btnSimpanOrder)
            flpButtons.Controls.Add(btnTutup)
            flpButtons.FlowDirection = FlowDirection.LeftToRight
            flpButtons.Margin = New Padding(0)
            flpButtons.Name = "flpButtons"
            flpButtons.WrapContents = False

            btnSimpanOrder.Margin = New Padding(0, 4, 8, 0)
            btnSimpanOrder.Name = "btnSimpanOrder"
            btnSimpanOrder.Size = New Size(164, 36)
            btnSimpanOrder.TabIndex = 0
            btnSimpanOrder.Text = "Simpan Order Lab"

            btnTutup.Margin = New Padding(0, 4, 0, 0)
            btnTutup.Name = "btnTutup"
            btnTutup.Size = New Size(106, 36)
            btnTutup.TabIndex = 1
            btnTutup.Text = "Tutup"

            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            CancelButton = btnTutup
            ClientSize = New Size(860, 600)
            Controls.Add(tlpRoot)
            Font = New Font("Segoe UI", 10.0F)
            MinimumSize = New Size(760, 520)
            Name = "FrmOrderLab"
            Padding = New Padding(16)
            StartPosition = FormStartPosition.CenterParent
            Text = "Medika — Order Laboratorium"

            CType(dgvOrderExisting, ComponentModel.ISupportInitialize).EndInit()
            CType(dgvJenisLab, ComponentModel.ISupportInitialize).EndInit()
            flpButtons.ResumeLayout(False)
            tlpFooter.ResumeLayout(False)
            tlpFooter.PerformLayout()
            tlpExisting.ResumeLayout(False)
            tlpExisting.PerformLayout()
            pnlExisting.ResumeLayout(False)
            tlpPilih.ResumeLayout(False)
            tlpPilih.PerformLayout()
            pnlPilih.ResumeLayout(False)
            tlpHeader.ResumeLayout(False)
            tlpHeader.PerformLayout()
            pnlHeader.ResumeLayout(False)
            tlpRoot.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpRoot As TableLayoutPanel
        Friend WithEvents pnlHeader As RoundedPanel
        Friend WithEvents tlpHeader As TableLayoutPanel
        Friend WithEvents lblJudul As Label
        Friend WithEvents lblInfoKunjungan As Label
        Friend WithEvents pnlPilih As RoundedPanel
        Friend WithEvents tlpPilih As TableLayoutPanel
        Friend WithEvents lblJudulPilih As Label
        Friend WithEvents dgvJenisLab As DataGridView
        Friend WithEvents colPilih As DataGridViewCheckBoxColumn
        Friend WithEvents colIdJenisLab As DataGridViewTextBoxColumn
        Friend WithEvents colKodeLab As DataGridViewTextBoxColumn
        Friend WithEvents colNamaLab As DataGridViewTextBoxColumn
        Friend WithEvents colRujukan As DataGridViewTextBoxColumn
        Friend WithEvents colSatuan As DataGridViewTextBoxColumn
        Friend WithEvents colTarif As DataGridViewTextBoxColumn
        Friend WithEvents pnlExisting As RoundedPanel
        Friend WithEvents tlpExisting As TableLayoutPanel
        Friend WithEvents lblJudulExisting As Label
        Friend WithEvents dgvOrderExisting As DataGridView
        Friend WithEvents colExTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colExNama As DataGridViewTextBoxColumn
        Friend WithEvents colExStatus As DataGridViewTextBoxColumn
        Friend WithEvents colExTarif As DataGridViewTextBoxColumn
        Friend WithEvents tlpFooter As TableLayoutPanel
        Friend WithEvents lblTotalPilihan As Label
        Friend WithEvents flpButtons As FlowLayoutPanel
        Friend WithEvents btnSimpanOrder As Guna2Button
        Friend WithEvents btnTutup As Guna2Button
    End Class
End Namespace
