Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmRiwayatPasien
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
            pnlIdentitas = New RoundedPanel()
            tlpIdentitas = New TableLayoutPanel()
            lblNamaPasien = New Label()
            lblNoRm = New Label()
            lblNik = New Label()
            lblUsia = New Label()
            lblJenisKelamin = New Label()
            lblNoHp = New Label()
            pnlTabs = New RoundedPanel()
            tabRiwayat = New TabControl()
            tpKunjungan = New TabPage()
            dgvKunjungan = New DataGridView()
            colKunjTanggal = New DataGridViewTextBoxColumn()
            colKunjPoli = New DataGridViewTextBoxColumn()
            colKunjDokter = New DataGridViewTextBoxColumn()
            colKunjKeluhan = New DataGridViewTextBoxColumn()
            colKunjDiagnosa = New DataGridViewTextBoxColumn()
            colKunjTindakan = New DataGridViewTextBoxColumn()
            colKunjBiaya = New DataGridViewTextBoxColumn()
            tpResep = New TabPage()
            dgvResep = New DataGridView()
            colResTanggal = New DataGridViewTextBoxColumn()
            colResNo = New DataGridViewTextBoxColumn()
            colResStatus = New DataGridViewTextBoxColumn()
            colResObat = New DataGridViewTextBoxColumn()
            colResTotal = New DataGridViewTextBoxColumn()
            tpLab = New TabPage()
            dgvLab = New DataGridView()
            colLabTanggal = New DataGridViewTextBoxColumn()
            colLabKode = New DataGridViewTextBoxColumn()
            colLabNama = New DataGridViewTextBoxColumn()
            colLabStatus = New DataGridViewTextBoxColumn()
            colLabHasil = New DataGridViewTextBoxColumn()
            colLabRujukan = New DataGridViewTextBoxColumn()
            colLabSatuan = New DataGridViewTextBoxColumn()
            colLabKeterangan = New DataGridViewTextBoxColumn()
            colLabTarif = New DataGridViewTextBoxColumn()
            tpRawatInap = New TabPage()
            dgvRawatInap = New DataGridView()
            colInapMasuk = New DataGridViewTextBoxColumn()
            colInapKeluar = New DataGridViewTextBoxColumn()
            colInapKamar = New DataGridViewTextBoxColumn()
            colInapKelas = New DataGridViewTextBoxColumn()
            colInapLama = New DataGridViewTextBoxColumn()
            colInapDiagnosa = New DataGridViewTextBoxColumn()
            colInapStatus = New DataGridViewTextBoxColumn()
            colInapTotal = New DataGridViewTextBoxColumn()
            tlpFooter = New TableLayoutPanel()
            lblRingkasan = New Label()
            btnTutup = New Guna2Button()

            tlpRoot.SuspendLayout()
            pnlIdentitas.SuspendLayout()
            tlpIdentitas.SuspendLayout()
            pnlTabs.SuspendLayout()
            tabRiwayat.SuspendLayout()
            tpKunjungan.SuspendLayout()
            CType(dgvKunjungan, ComponentModel.ISupportInitialize).BeginInit()
            tpResep.SuspendLayout()
            CType(dgvResep, ComponentModel.ISupportInitialize).BeginInit()
            tpLab.SuspendLayout()
            CType(dgvLab, ComponentModel.ISupportInitialize).BeginInit()
            tpRawatInap.SuspendLayout()
            CType(dgvRawatInap, ComponentModel.ISupportInitialize).BeginInit()
            tlpFooter.SuspendLayout()
            SuspendLayout()

            ' tlpRoot
            tlpRoot.ColumnCount = 1
            tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpRoot.Controls.Add(pnlIdentitas, 0, 0)
            tlpRoot.Controls.Add(pnlTabs, 0, 1)
            tlpRoot.Controls.Add(tlpFooter, 0, 2)
            tlpRoot.Dock = DockStyle.Fill
            tlpRoot.Margin = New Padding(0)
            tlpRoot.Name = "tlpRoot"
            tlpRoot.RowCount = 3
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 118.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F))
            tlpRoot.Size = New Size(988, 608)
            tlpRoot.TabIndex = 0

            ' pnlIdentitas
            pnlIdentitas.AccentWidth = 5
            pnlIdentitas.Controls.Add(tlpIdentitas)
            pnlIdentitas.Dock = DockStyle.Fill
            pnlIdentitas.Margin = New Padding(0, 0, 0, 12)
            pnlIdentitas.Name = "pnlIdentitas"
            pnlIdentitas.Padding = New Padding(18, 10, 16, 10)
            pnlIdentitas.TabIndex = 0

            ' tlpIdentitas
            tlpIdentitas.BackColor = Color.Transparent
            tlpIdentitas.ColumnCount = 3
            tlpIdentitas.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.0F))
            tlpIdentitas.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 29.0F))
            tlpIdentitas.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 29.0F))
            tlpIdentitas.Controls.Add(lblNamaPasien, 0, 0)
            tlpIdentitas.Controls.Add(lblNoRm, 1, 0)
            tlpIdentitas.Controls.Add(lblNik, 2, 0)
            tlpIdentitas.Controls.Add(lblUsia, 0, 1)
            tlpIdentitas.Controls.Add(lblJenisKelamin, 1, 1)
            tlpIdentitas.Controls.Add(lblNoHp, 2, 1)
            tlpIdentitas.Dock = DockStyle.Fill
            tlpIdentitas.Margin = New Padding(0)
            tlpIdentitas.Name = "tlpIdentitas"
            tlpIdentitas.RowCount = 2
            tlpIdentitas.RowStyles.Add(New RowStyle(SizeType.Percent, 58.0F))
            tlpIdentitas.RowStyles.Add(New RowStyle(SizeType.Percent, 42.0F))

            lblNamaPasien.AutoEllipsis = True
            lblNamaPasien.AutoSize = False
            lblNamaPasien.BackColor = Color.Transparent
            lblNamaPasien.Dock = DockStyle.Fill
            lblNamaPasien.Name = "lblNamaPasien"
            lblNamaPasien.Text = "Nama Pasien"
            lblNamaPasien.TextAlign = ContentAlignment.MiddleLeft

            lblNoRm.AutoEllipsis = True
            lblNoRm.AutoSize = False
            lblNoRm.BackColor = Color.Transparent
            lblNoRm.Dock = DockStyle.Fill
            lblNoRm.Name = "lblNoRm"
            lblNoRm.Text = "No. RM: -"
            lblNoRm.TextAlign = ContentAlignment.MiddleLeft

            lblNik.AutoEllipsis = True
            lblNik.AutoSize = False
            lblNik.BackColor = Color.Transparent
            lblNik.Dock = DockStyle.Fill
            lblNik.Name = "lblNik"
            lblNik.Text = "NIK: -"
            lblNik.TextAlign = ContentAlignment.MiddleLeft

            lblUsia.AutoEllipsis = True
            lblUsia.AutoSize = False
            lblUsia.BackColor = Color.Transparent
            lblUsia.Dock = DockStyle.Fill
            lblUsia.Name = "lblUsia"
            lblUsia.Text = "Usia: -"
            lblUsia.TextAlign = ContentAlignment.MiddleLeft

            lblJenisKelamin.AutoEllipsis = True
            lblJenisKelamin.AutoSize = False
            lblJenisKelamin.BackColor = Color.Transparent
            lblJenisKelamin.Dock = DockStyle.Fill
            lblJenisKelamin.Name = "lblJenisKelamin"
            lblJenisKelamin.Text = "Jenis Kelamin: -"
            lblJenisKelamin.TextAlign = ContentAlignment.MiddleLeft

            lblNoHp.AutoEllipsis = True
            lblNoHp.AutoSize = False
            lblNoHp.BackColor = Color.Transparent
            lblNoHp.Dock = DockStyle.Fill
            lblNoHp.Name = "lblNoHp"
            lblNoHp.Text = "No. HP: -"
            lblNoHp.TextAlign = ContentAlignment.MiddleLeft

            ' pnlTabs
            pnlTabs.Controls.Add(tabRiwayat)
            pnlTabs.Dock = DockStyle.Fill
            pnlTabs.Margin = New Padding(0, 0, 0, 12)
            pnlTabs.Name = "pnlTabs"
            pnlTabs.Padding = New Padding(12)
            pnlTabs.TabIndex = 1

            ' tabRiwayat
            tabRiwayat.Controls.Add(tpKunjungan)
            tabRiwayat.Controls.Add(tpResep)
            tabRiwayat.Controls.Add(tpLab)
            tabRiwayat.Controls.Add(tpRawatInap)
            tabRiwayat.Dock = DockStyle.Fill
            tabRiwayat.Name = "tabRiwayat"
            tabRiwayat.SelectedIndex = 0
            tabRiwayat.TabIndex = 0

            ' tpKunjungan
            tpKunjungan.Controls.Add(dgvKunjungan)
            tpKunjungan.Name = "tpKunjungan"
            tpKunjungan.Padding = New Padding(6)
            tpKunjungan.TabIndex = 0
            tpKunjungan.Text = "Kunjungan"

            dgvKunjungan.AllowUserToAddRows = False
            dgvKunjungan.AllowUserToDeleteRows = False
            dgvKunjungan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvKunjungan.Columns.AddRange(New DataGridViewColumn() {colKunjTanggal, colKunjPoli, colKunjDokter, colKunjKeluhan, colKunjDiagnosa, colKunjTindakan, colKunjBiaya})
            dgvKunjungan.Dock = DockStyle.Fill
            dgvKunjungan.Name = "dgvKunjungan"
            dgvKunjungan.ReadOnly = True
            dgvKunjungan.RowHeadersVisible = False
            dgvKunjungan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvKunjungan.TabIndex = 0

            colKunjTanggal.DataPropertyName = "tgl_tampil"
            colKunjTanggal.FillWeight = 75.0F
            colKunjTanggal.HeaderText = "Tanggal"
            colKunjTanggal.Name = "colKunjTanggal"

            colKunjPoli.DataPropertyName = "poli_tujuan"
            colKunjPoli.FillWeight = 80.0F
            colKunjPoli.HeaderText = "Poli"
            colKunjPoli.Name = "colKunjPoli"

            colKunjDokter.DataPropertyName = "nama_dokter"
            colKunjDokter.FillWeight = 110.0F
            colKunjDokter.HeaderText = "Dokter"
            colKunjDokter.Name = "colKunjDokter"

            colKunjKeluhan.DataPropertyName = "keluhan"
            colKunjKeluhan.FillWeight = 120.0F
            colKunjKeluhan.HeaderText = "Keluhan"
            colKunjKeluhan.Name = "colKunjKeluhan"

            colKunjDiagnosa.DataPropertyName = "diagnosa"
            colKunjDiagnosa.FillWeight = 120.0F
            colKunjDiagnosa.HeaderText = "Diagnosa"
            colKunjDiagnosa.Name = "colKunjDiagnosa"

            colKunjTindakan.DataPropertyName = "tindakan"
            colKunjTindakan.FillWeight = 110.0F
            colKunjTindakan.HeaderText = "Tindakan"
            colKunjTindakan.Name = "colKunjTindakan"

            colKunjBiaya.DataPropertyName = "biaya"
            colKunjBiaya.FillWeight = 85.0F
            colKunjBiaya.HeaderText = "Biaya"
            colKunjBiaya.Name = "colKunjBiaya"

            ' tpResep
            tpResep.Controls.Add(dgvResep)
            tpResep.Name = "tpResep"
            tpResep.Padding = New Padding(6)
            tpResep.TabIndex = 1
            tpResep.Text = "Resep Obat"

            dgvResep.AllowUserToAddRows = False
            dgvResep.AllowUserToDeleteRows = False
            dgvResep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvResep.Columns.AddRange(New DataGridViewColumn() {colResTanggal, colResNo, colResStatus, colResObat, colResTotal})
            dgvResep.Dock = DockStyle.Fill
            dgvResep.Name = "dgvResep"
            dgvResep.ReadOnly = True
            dgvResep.RowHeadersVisible = False
            dgvResep.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvResep.TabIndex = 0

            colResTanggal.DataPropertyName = "tgl_tampil"
            colResTanggal.FillWeight = 75.0F
            colResTanggal.HeaderText = "Tanggal"
            colResTanggal.Name = "colResTanggal"

            colResNo.DataPropertyName = "no_resep"
            colResNo.FillWeight = 70.0F
            colResNo.HeaderText = "No. Resep"
            colResNo.Name = "colResNo"

            colResStatus.DataPropertyName = "status_resep"
            colResStatus.FillWeight = 80.0F
            colResStatus.HeaderText = "Status"
            colResStatus.Name = "colResStatus"

            colResObat.DataPropertyName = "daftar_obat"
            colResObat.FillWeight = 220.0F
            colResObat.HeaderText = "Daftar Obat & Jumlah"
            colResObat.Name = "colResObat"

            colResTotal.DataPropertyName = "total_harga"
            colResTotal.FillWeight = 90.0F
            colResTotal.HeaderText = "Total Harga"
            colResTotal.Name = "colResTotal"

            ' tpLab
            tpLab.Controls.Add(dgvLab)
            tpLab.Name = "tpLab"
            tpLab.Padding = New Padding(6)
            tpLab.TabIndex = 2
            tpLab.Text = "Laboratorium"

            dgvLab.AllowUserToAddRows = False
            dgvLab.AllowUserToDeleteRows = False
            dgvLab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvLab.Columns.AddRange(New DataGridViewColumn() {colLabTanggal, colLabKode, colLabNama, colLabStatus, colLabHasil, colLabRujukan, colLabSatuan, colLabKeterangan, colLabTarif})
            dgvLab.Dock = DockStyle.Fill
            dgvLab.Name = "dgvLab"
            dgvLab.ReadOnly = True
            dgvLab.RowHeadersVisible = False
            dgvLab.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvLab.TabIndex = 0

            colLabTanggal.DataPropertyName = "tgl_tampil"
            colLabTanggal.FillWeight = 72.0F
            colLabTanggal.HeaderText = "Tanggal"
            colLabTanggal.Name = "colLabTanggal"

            colLabKode.DataPropertyName = "kode_lab"
            colLabKode.FillWeight = 65.0F
            colLabKode.HeaderText = "Kode"
            colLabKode.Name = "colLabKode"

            colLabNama.DataPropertyName = "nama_pemeriksaan"
            colLabNama.FillWeight = 125.0F
            colLabNama.HeaderText = "Pemeriksaan"
            colLabNama.Name = "colLabNama"

            colLabStatus.DataPropertyName = "status_lab"
            colLabStatus.FillWeight = 72.0F
            colLabStatus.HeaderText = "Status"
            colLabStatus.Name = "colLabStatus"

            colLabHasil.DataPropertyName = "hasil_nilai"
            colLabHasil.FillWeight = 80.0F
            colLabHasil.HeaderText = "Hasil"
            colLabHasil.Name = "colLabHasil"

            colLabRujukan.DataPropertyName = "nilai_rujukan"
            colLabRujukan.FillWeight = 85.0F
            colLabRujukan.HeaderText = "Rujukan"
            colLabRujukan.Name = "colLabRujukan"

            colLabSatuan.DataPropertyName = "satuan"
            colLabSatuan.FillWeight = 55.0F
            colLabSatuan.HeaderText = "Satuan"
            colLabSatuan.Name = "colLabSatuan"

            colLabKeterangan.DataPropertyName = "keterangan_hasil"
            colLabKeterangan.FillWeight = 115.0F
            colLabKeterangan.HeaderText = "Keterangan"
            colLabKeterangan.Name = "colLabKeterangan"

            colLabTarif.DataPropertyName = "tarif_saat_order"
            colLabTarif.FillWeight = 80.0F
            colLabTarif.HeaderText = "Tarif"
            colLabTarif.Name = "colLabTarif"

            ' tpRawatInap
            tpRawatInap.Controls.Add(dgvRawatInap)
            tpRawatInap.Name = "tpRawatInap"
            tpRawatInap.Padding = New Padding(6)
            tpRawatInap.TabIndex = 3
            tpRawatInap.Text = "Rawat Inap"

            dgvRawatInap.AllowUserToAddRows = False
            dgvRawatInap.AllowUserToDeleteRows = False
            dgvRawatInap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvRawatInap.Columns.AddRange(New DataGridViewColumn() {colInapMasuk, colInapKeluar, colInapKamar, colInapKelas, colInapLama, colInapDiagnosa, colInapStatus, colInapTotal})
            dgvRawatInap.Dock = DockStyle.Fill
            dgvRawatInap.Name = "dgvRawatInap"
            dgvRawatInap.ReadOnly = True
            dgvRawatInap.RowHeadersVisible = False
            dgvRawatInap.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvRawatInap.TabIndex = 0

            colInapMasuk.DataPropertyName = "tgl_masuk_tampil"
            colInapMasuk.FillWeight = 78.0F
            colInapMasuk.HeaderText = "Masuk"
            colInapMasuk.Name = "colInapMasuk"

            colInapKeluar.DataPropertyName = "tgl_keluar_tampil"
            colInapKeluar.FillWeight = 78.0F
            colInapKeluar.HeaderText = "Keluar"
            colInapKeluar.Name = "colInapKeluar"

            colInapKamar.DataPropertyName = "nama_kamar"
            colInapKamar.FillWeight = 100.0F
            colInapKamar.HeaderText = "Kamar"
            colInapKamar.Name = "colInapKamar"

            colInapKelas.DataPropertyName = "kelas"
            colInapKelas.FillWeight = 72.0F
            colInapKelas.HeaderText = "Kelas"
            colInapKelas.Name = "colInapKelas"

            colInapLama.DataPropertyName = "lama_inap"
            colInapLama.FillWeight = 55.0F
            colInapLama.HeaderText = "Hari"
            colInapLama.Name = "colInapLama"

            colInapDiagnosa.DataPropertyName = "diagnosa_masuk"
            colInapDiagnosa.FillWeight = 130.0F
            colInapDiagnosa.HeaderText = "Diagnosa"
            colInapDiagnosa.Name = "colInapDiagnosa"

            colInapStatus.DataPropertyName = "status_inap"
            colInapStatus.FillWeight = 72.0F
            colInapStatus.HeaderText = "Status"
            colInapStatus.Name = "colInapStatus"

            colInapTotal.DataPropertyName = "total_biaya_inap"
            colInapTotal.FillWeight = 90.0F
            colInapTotal.HeaderText = "Total Biaya"
            colInapTotal.Name = "colInapTotal"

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
            lblRingkasan.Text = "Kunjungan: 0  ·  Resep Obat: 0"

            btnTutup.Anchor = AnchorStyles.Right
            btnTutup.Name = "btnTutup"
            btnTutup.Size = New Size(120, 36)
            btnTutup.TabIndex = 0
            btnTutup.Text = "Tutup"

            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            CancelButton = btnTutup
            ClientSize = New Size(1020, 640)
            Controls.Add(tlpRoot)
            MinimumSize = New Size(880, 540)
            Name = "FrmRiwayatPasien"
            Padding = New Padding(16)
            StartPosition = FormStartPosition.CenterParent
            Text = "Medika — Riwayat Rekam Medis Pasien"

            CType(dgvRawatInap, ComponentModel.ISupportInitialize).EndInit()
            CType(dgvLab, ComponentModel.ISupportInitialize).EndInit()
            CType(dgvResep, ComponentModel.ISupportInitialize).EndInit()
            CType(dgvKunjungan, ComponentModel.ISupportInitialize).EndInit()
            tlpFooter.ResumeLayout(False)
            tlpFooter.PerformLayout()
            tpRawatInap.ResumeLayout(False)
            tpLab.ResumeLayout(False)
            tpResep.ResumeLayout(False)
            tpKunjungan.ResumeLayout(False)
            tabRiwayat.ResumeLayout(False)
            pnlTabs.ResumeLayout(False)
            tlpIdentitas.ResumeLayout(False)
            pnlIdentitas.ResumeLayout(False)
            tlpRoot.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpRoot As TableLayoutPanel
        Friend WithEvents pnlIdentitas As RoundedPanel
        Friend WithEvents tlpIdentitas As TableLayoutPanel
        Friend WithEvents lblNamaPasien As Label
        Friend WithEvents lblNoRm As Label
        Friend WithEvents lblNik As Label
        Friend WithEvents lblUsia As Label
        Friend WithEvents lblJenisKelamin As Label
        Friend WithEvents lblNoHp As Label
        Friend WithEvents pnlTabs As RoundedPanel
        Friend WithEvents tabRiwayat As TabControl
        Friend WithEvents tpKunjungan As TabPage
        Friend WithEvents dgvKunjungan As DataGridView
        Friend WithEvents colKunjTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colKunjPoli As DataGridViewTextBoxColumn
        Friend WithEvents colKunjDokter As DataGridViewTextBoxColumn
        Friend WithEvents colKunjKeluhan As DataGridViewTextBoxColumn
        Friend WithEvents colKunjDiagnosa As DataGridViewTextBoxColumn
        Friend WithEvents colKunjTindakan As DataGridViewTextBoxColumn
        Friend WithEvents colKunjBiaya As DataGridViewTextBoxColumn
        Friend WithEvents tpResep As TabPage
        Friend WithEvents dgvResep As DataGridView
        Friend WithEvents colResTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colResNo As DataGridViewTextBoxColumn
        Friend WithEvents colResStatus As DataGridViewTextBoxColumn
        Friend WithEvents colResObat As DataGridViewTextBoxColumn
        Friend WithEvents colResTotal As DataGridViewTextBoxColumn
        Friend WithEvents tpLab As TabPage
        Friend WithEvents dgvLab As DataGridView
        Friend WithEvents colLabTanggal As DataGridViewTextBoxColumn
        Friend WithEvents colLabKode As DataGridViewTextBoxColumn
        Friend WithEvents colLabNama As DataGridViewTextBoxColumn
        Friend WithEvents colLabStatus As DataGridViewTextBoxColumn
        Friend WithEvents colLabHasil As DataGridViewTextBoxColumn
        Friend WithEvents colLabRujukan As DataGridViewTextBoxColumn
        Friend WithEvents colLabSatuan As DataGridViewTextBoxColumn
        Friend WithEvents colLabKeterangan As DataGridViewTextBoxColumn
        Friend WithEvents colLabTarif As DataGridViewTextBoxColumn
        Friend WithEvents tpRawatInap As TabPage
        Friend WithEvents dgvRawatInap As DataGridView
        Friend WithEvents colInapMasuk As DataGridViewTextBoxColumn
        Friend WithEvents colInapKeluar As DataGridViewTextBoxColumn
        Friend WithEvents colInapKamar As DataGridViewTextBoxColumn
        Friend WithEvents colInapKelas As DataGridViewTextBoxColumn
        Friend WithEvents colInapLama As DataGridViewTextBoxColumn
        Friend WithEvents colInapDiagnosa As DataGridViewTextBoxColumn
        Friend WithEvents colInapStatus As DataGridViewTextBoxColumn
        Friend WithEvents colInapTotal As DataGridViewTextBoxColumn
        Friend WithEvents tlpFooter As TableLayoutPanel
        Friend WithEvents lblRingkasan As Label
        Friend WithEvents btnTutup As Guna2Button
    End Class
End Namespace
