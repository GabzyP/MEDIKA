Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMain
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
        pnlSidebar = New Panel()
        lblAppName = New Label()
        btnDashboard = New Button()
        btnPasien = New Button()
        btnAntrean = New Button()
        btnKunjungan = New Button()
        btnLogout = New Button()
        pnlHeader = New Panel()
        lblJudulHalaman = New Label()
        lblPetugas = New Label()
        lblTanggal = New Label()
        pnlContent = New Panel()
        pnlDashboard = New Panel()
        lblKartuPasien = New Label()
        lblTotalPasien = New Label()
        lblKartuAktif = New Label()
        lblAntreanAktif = New Label()
        lblKartuSelesai = New Label()
        lblKunjunganSelesai = New Label()
        dgvAntreanAktif = New DataGridView()
        colNoAntrean = New DataGridViewTextBoxColumn()
        colNama = New DataGridViewTextBoxColumn()
        colPoli = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        lblJudulAntrean = New Label()
        tmrJam = New Timer(components)
        CType(dgvAntreanAktif, ComponentModel.ISupportInitialize).BeginInit()
        pnlSidebar.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlContent.SuspendLayout()
        pnlDashboard.SuspendLayout()
        SuspendLayout()
        pnlSidebar.BackColor = Color.FromArgb(22, 75, 91)
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnKunjungan)
        pnlSidebar.Controls.Add(btnAntrean)
        pnlSidebar.Controls.Add(btnPasien)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(lblAppName)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(220, 720)
        lblAppName.AutoSize = True
        lblAppName.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblAppName.ForeColor = Color.White
        lblAppName.Location = New Point(20, 25)
        lblAppName.Name = "lblAppName"
        lblAppName.Size = New Size(176, 30)
        lblAppName.TabIndex = 0
        lblAppName.Text = "Klinik Medika"
        btnDashboard.Location = New Point(12, 100)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(196, 44)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "Dashboard"
        btnDashboard.UseVisualStyleBackColor = True
        btnPasien.Location = New Point(12, 154)
        btnPasien.Name = "btnPasien"
        btnPasien.Size = New Size(196, 44)
        btnPasien.TabIndex = 2
        btnPasien.Text = "Data Pasien"
        btnPasien.UseVisualStyleBackColor = True
        btnAntrean.Location = New Point(12, 208)
        btnAntrean.Name = "btnAntrean"
        btnAntrean.Size = New Size(196, 44)
        btnAntrean.TabIndex = 3
        btnAntrean.Text = "Antrean"
        btnAntrean.UseVisualStyleBackColor = True
        btnKunjungan.Location = New Point(12, 262)
        btnKunjungan.Name = "btnKunjungan"
        btnKunjungan.Size = New Size(196, 44)
        btnKunjungan.TabIndex = 4
        btnKunjungan.Text = "Kunjungan"
        btnKunjungan.UseVisualStyleBackColor = True
        btnLogout.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        btnLogout.Location = New Point(12, 655)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(196, 44)
        btnLogout.TabIndex = 5
        btnLogout.Text = "Keluar / Logout"
        btnLogout.UseVisualStyleBackColor = True
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblTanggal)
        pnlHeader.Controls.Add(lblPetugas)
        pnlHeader.Controls.Add(lblJudulHalaman)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(980, 72)
        lblJudulHalaman.AutoSize = True
        lblJudulHalaman.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblJudulHalaman.Location = New Point(22, 17)
        lblJudulHalaman.Name = "lblJudulHalaman"
        lblJudulHalaman.Size = New Size(132, 30)
        lblJudulHalaman.TabIndex = 0
        lblJudulHalaman.Text = "Dashboard"
        lblPetugas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblPetugas.AutoSize = True
        lblPetugas.Location = New Point(665, 17)
        lblPetugas.Name = "lblPetugas"
        lblPetugas.Size = New Size(85, 19)
        lblPetugas.TabIndex = 1
        lblPetugas.Text = "Petugas: -"
        lblTanggal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblTanggal.AutoSize = True
        lblTanggal.Location = New Point(665, 41)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(70, 19)
        lblTanggal.TabIndex = 2
        lblTanggal.Text = "Tanggal: -"
        pnlContent.Controls.Add(pnlDashboard)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Name = "pnlContent"
        pnlContent.Padding = New Padding(18)
        pnlContent.Size = New Size(980, 648)
        pnlDashboard.Controls.Add(dgvAntreanAktif)
        pnlDashboard.Controls.Add(lblJudulAntrean)
        pnlDashboard.Controls.Add(lblKunjunganSelesai)
        pnlDashboard.Controls.Add(lblKartuSelesai)
        pnlDashboard.Controls.Add(lblAntreanAktif)
        pnlDashboard.Controls.Add(lblKartuAktif)
        pnlDashboard.Controls.Add(lblTotalPasien)
        pnlDashboard.Controls.Add(lblKartuPasien)
        pnlDashboard.Dock = DockStyle.Fill
        pnlDashboard.Name = "pnlDashboard"
        pnlDashboard.Size = New Size(944, 612)
        lblKartuPasien.BackColor = Color.FromArgb(226, 242, 240)
        lblKartuPasien.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblKartuPasien.Location = New Point(10, 12)
        lblKartuPasien.Name = "lblKartuPasien"
        lblKartuPasien.Size = New Size(285, 96)
        lblKartuPasien.TabIndex = 0
        lblKartuPasien.Text = "Total Pasien Terdaftar"
        lblKartuPasien.TextAlign = ContentAlignment.TopLeft
        lblTotalPasien.AutoSize = True
        lblTotalPasien.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblTotalPasien.Location = New Point(28, 43)
        lblTotalPasien.Name = "lblTotalPasien"
        lblTotalPasien.Size = New Size(38, 45)
        lblTotalPasien.TabIndex = 1
        lblTotalPasien.Text = "0"
        lblKartuAktif.BackColor = Color.FromArgb(226, 242, 240)
        lblKartuAktif.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblKartuAktif.Location = New Point(315, 12)
        lblKartuAktif.Name = "lblKartuAktif"
        lblKartuAktif.Size = New Size(285, 96)
        lblKartuAktif.TabIndex = 2
        lblKartuAktif.Text = "Antrean Aktif Hari Ini"
        lblAntreanAktif.AutoSize = True
        lblAntreanAktif.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblAntreanAktif.Location = New Point(333, 43)
        lblAntreanAktif.Name = "lblAntreanAktif"
        lblAntreanAktif.Size = New Size(38, 45)
        lblAntreanAktif.TabIndex = 3
        lblAntreanAktif.Text = "0"
        lblKartuSelesai.BackColor = Color.FromArgb(226, 242, 240)
        lblKartuSelesai.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblKartuSelesai.Location = New Point(620, 12)
        lblKartuSelesai.Name = "lblKartuSelesai"
        lblKartuSelesai.Size = New Size(285, 96)
        lblKartuSelesai.TabIndex = 4
        lblKartuSelesai.Text = "Antrean Selesai Hari Ini"
        lblKunjunganSelesai.AutoSize = True
        lblKunjunganSelesai.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblKunjunganSelesai.Location = New Point(638, 43)
        lblKunjunganSelesai.Name = "lblKunjunganSelesai"
        lblKunjunganSelesai.Size = New Size(38, 45)
        lblKunjunganSelesai.TabIndex = 5
        lblKunjunganSelesai.Text = "0"
        lblJudulAntrean.AutoSize = True
        lblJudulAntrean.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblJudulAntrean.Location = New Point(10, 128)
        lblJudulAntrean.Name = "lblJudulAntrean"
        lblJudulAntrean.Size = New Size(148, 21)
        lblJudulAntrean.TabIndex = 6
        lblJudulAntrean.Text = "Antrean aktif hari ini"
        dgvAntreanAktif.AllowUserToAddRows = False
        dgvAntreanAktif.AllowUserToDeleteRows = False
        dgvAntreanAktif.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvAntreanAktif.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAntreanAktif.Columns.AddRange(New DataGridViewColumn() {colNoAntrean, colNama, colPoli, colStatus})
        dgvAntreanAktif.Location = New Point(10, 162)
        dgvAntreanAktif.Name = "dgvAntreanAktif"
        dgvAntreanAktif.ReadOnly = True
        dgvAntreanAktif.RowHeadersVisible = False
        dgvAntreanAktif.Size = New Size(895, 420)
        dgvAntreanAktif.TabIndex = 7
        colNoAntrean.DataPropertyName = "no_antrean"
        colNoAntrean.HeaderText = "No Antrean"
        colNoAntrean.Name = "colNoAntrean"
        colNama.DataPropertyName = "nama_pasien"
        colNama.HeaderText = "Nama Pasien"
        colNama.Name = "colNama"
        colPoli.DataPropertyName = "poli_tujuan"
        colPoli.HeaderText = "Poli"
        colPoli.Name = "colPoli"
        colStatus.DataPropertyName = "status_antrean"
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        tmrJam.Interval = 1000
        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1200, 720)
        Controls.Add(pnlContent)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(1100, 680)
        Name = "FrmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Manajemen Administrasi Klinik"
        WindowState = FormWindowState.Maximized
        CType(dgvAntreanAktif, ComponentModel.ISupportInitialize).EndInit()
        pnlDashboard.ResumeLayout(False)
        pnlDashboard.PerformLayout()
        pnlContent.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents lblAppName As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnPasien As Button
    Friend WithEvents btnAntrean As Button
    Friend WithEvents btnKunjungan As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudulHalaman As Label
    Friend WithEvents lblPetugas As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlDashboard As Panel
    Friend WithEvents lblTotalPasien As Label
    Friend WithEvents lblAntreanAktif As Label
    Friend WithEvents lblKunjunganSelesai As Label
    Friend WithEvents lblKartuPasien As Label
    Friend WithEvents lblKartuAktif As Label
    Friend WithEvents lblKartuSelesai As Label
    Friend WithEvents lblJudulAntrean As Label
    Friend WithEvents dgvAntreanAktif As DataGridView
    Friend WithEvents colNoAntrean As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colPoli As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents tmrJam As Timer
End Class
End Namespace
