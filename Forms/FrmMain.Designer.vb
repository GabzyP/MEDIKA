Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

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
        picLogo = New PictureBox()
        lblAppName = New Label()
        lblAppSub = New Label()
        pnlBrandDivider = New Panel()
        flpMenu = New FlowLayoutPanel()
        lblMenuUtama = New Label()
        btnDashboard = New Guna2Button()
        btnAntrean = New Guna2Button()
        btnKunjungan = New Guna2Button()
        btnLab = New Guna2Button()
        btnRawatInap = New Guna2Button()
        btnApotek = New Guna2Button()
        btnKasir = New Guna2Button()
        pnlMasterDivider = New Panel()
        lblMenuMaster = New Label()
        btnPasien = New Guna2Button()
        btnDokter = New Guna2Button()
        btnObat = New Guna2Button()
        btnPetugas = New Guna2Button()
        tlpSidebarActions = New TableLayoutPanel()
        btnBackupDb = New Guna2Button()
        btnRestoreDb = New Guna2Button()
        btnGantiPassword = New Guna2Button()
        btnLogout = New Guna2Button()
        pnlHeader = New Panel()
        lblJudulHalaman = New Label()
        lblPetugas = New Label()
        lblTanggal = New Label()
        pnlContent = New Panel()
        pnlDashboard = New Panel()
        tlpDashboard = New TableLayoutPanel()
        pnlBanner = New RoundedPanel()
        picBanner = New PictureBox()
        lblSapaan = New Label()
        lblSubSapaan = New Label()
        tlpKpi = New TableLayoutPanel()
        pnlKartuPasien = New RoundedPanel()
        picKartuPasien = New PictureBox()
        lblKartuPasien = New Label()
        lblTotalPasien = New Label()
        pnlKartuAktif = New RoundedPanel()
        picKartuAktif = New PictureBox()
        lblKartuAktif = New Label()
        lblAntreanAktif = New Label()
        pnlKartuSelesai = New RoundedPanel()
        picKartuSelesai = New PictureBox()
        lblKartuSelesai = New Label()
        lblKunjunganSelesai = New Label()
        pnlKartuResep = New RoundedPanel()
        picKartuResep = New PictureBox()
        lblKartuResep = New Label()
        lblResepMenunggu = New Label()
        pnlKartuStok = New RoundedPanel()
        picKartuStok = New PictureBox()
        lblKartuStok = New Label()
        lblStokMenipis = New Label()
        pnlKartuPendapatan = New RoundedPanel()
        picKartuPendapatan = New PictureBox()
        lblKartuPendapatan = New Label()
        lblPendapatanHariIni = New Label()
        lblJudulAntrean = New Label()
        tlpBottom = New TableLayoutPanel()
        pnlGridAntrean = New RoundedPanel()
        pnlEmptyAntrean = New TableLayoutPanel()
        picEmptyAntrean = New PictureBox()
        lblEmptyAntrean = New Label()
        dgvAntreanAktif = New DataGridView()
        pnlGrafik = New RoundedPanel()
        tlpOperasional = New TableLayoutPanel()
        tlpBedHeader = New TableLayoutPanel()
        lblJudulBed = New Label()
        lblRingkasanBed = New Label()
        flpBedList = New FlowLayoutPanel()
        lblJudulLayanan = New Label()
        tlpLayanan = New TableLayoutPanel()
        pnlLayananLab = New RoundedPanel()
        tlpLayananLab = New TableLayoutPanel()
        lblValLabAktif = New Label()
        lblCaptionLabAktif = New Label()
        pnlLayananInap = New RoundedPanel()
        tlpLayananInap = New TableLayoutPanel()
        lblValPasienDirawat = New Label()
        lblCaptionPasienDirawat = New Label()
        pnlLayananTagihan = New RoundedPanel()
        tlpLayananTagihan = New TableLayoutPanel()
        lblValTagihanBelum = New Label()
        lblCaptionTagihanBelum = New Label()
        colNoAntrean = New DataGridViewTextBoxColumn()
        colNama = New DataGridViewTextBoxColumn()
        colPoli = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        tmrJam = New Timer(components)
        ttSidebar = New ToolTip(components)
        dlgBackupDb = New SaveFileDialog()
        dlgRestoreDb = New OpenFileDialog()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        CType(picBanner, ComponentModel.ISupportInitialize).BeginInit()
        CType(picKartuPasien, ComponentModel.ISupportInitialize).BeginInit()
        CType(picKartuAktif, ComponentModel.ISupportInitialize).BeginInit()
        CType(picKartuSelesai, ComponentModel.ISupportInitialize).BeginInit()
        CType(picKartuResep, ComponentModel.ISupportInitialize).BeginInit()
        CType(picKartuStok, ComponentModel.ISupportInitialize).BeginInit()
        CType(picKartuPendapatan, ComponentModel.ISupportInitialize).BeginInit()
        CType(picEmptyAntrean, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvAntreanAktif, ComponentModel.ISupportInitialize).BeginInit()
        pnlSidebar.SuspendLayout()
        flpMenu.SuspendLayout()
        tlpSidebarActions.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlContent.SuspendLayout()
        pnlDashboard.SuspendLayout()
        tlpDashboard.SuspendLayout()
        pnlBanner.SuspendLayout()
        tlpKpi.SuspendLayout()
        pnlKartuPasien.SuspendLayout()
        pnlKartuAktif.SuspendLayout()
        pnlKartuSelesai.SuspendLayout()
        pnlKartuResep.SuspendLayout()
        pnlKartuStok.SuspendLayout()
        pnlKartuPendapatan.SuspendLayout()
        tlpBottom.SuspendLayout()
        pnlGridAntrean.SuspendLayout()
        pnlEmptyAntrean.SuspendLayout()
        pnlGrafik.SuspendLayout()
        tlpOperasional.SuspendLayout()
        tlpBedHeader.SuspendLayout()
        tlpLayanan.SuspendLayout()
        pnlLayananLab.SuspendLayout()
        tlpLayananLab.SuspendLayout()
        pnlLayananInap.SuspendLayout()
        tlpLayananInap.SuspendLayout()
        pnlLayananTagihan.SuspendLayout()
        tlpLayananTagihan.SuspendLayout()
        SuspendLayout()

        ' pnlSidebar
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(tlpSidebarActions)
        pnlSidebar.Controls.Add(flpMenu)
        pnlSidebar.Controls.Add(pnlBrandDivider)
        pnlSidebar.Controls.Add(lblAppSub)
        pnlSidebar.Controls.Add(lblAppName)
        pnlSidebar.Controls.Add(picLogo)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(228, 720)

        picLogo.BackColor = Color.Transparent
        picLogo.Location = New Point(16, 13)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(32, 32)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False

        lblAppName.AutoSize = True
        lblAppName.ForeColor = Color.White
        lblAppName.Location = New Point(54, 12)
        lblAppName.Name = "lblAppName"
        lblAppName.Size = New Size(86, 30)
        lblAppName.TabIndex = 1
        lblAppName.Text = "Medika"

        lblAppSub.AutoEllipsis = True
        lblAppSub.AutoSize = False
        lblAppSub.BackColor = Color.Transparent
        lblAppSub.Location = New Point(18, 50)
        lblAppSub.Name = "lblAppSub"
        lblAppSub.Size = New Size(198, 20)
        lblAppSub.TabIndex = 2
        lblAppSub.Text = "Sistem Informasi Rumah Sakit"
        lblAppSub.TextAlign = ContentAlignment.MiddleLeft

        pnlBrandDivider.BackColor = Color.FromArgb(30, 73, 107)
        pnlBrandDivider.Location = New Point(12, 76)
        pnlBrandDivider.Margin = New Padding(0)
        pnlBrandDivider.Name = "pnlBrandDivider"
        pnlBrandDivider.Size = New Size(204, 1)
        pnlBrandDivider.TabIndex = 3

        flpMenu.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        flpMenu.AutoScroll = True
        flpMenu.BackColor = Color.Transparent
        flpMenu.Controls.Add(lblMenuUtama)
        flpMenu.Controls.Add(btnDashboard)
        flpMenu.Controls.Add(btnAntrean)
        flpMenu.Controls.Add(btnKunjungan)
        flpMenu.Controls.Add(btnLab)
        flpMenu.Controls.Add(btnRawatInap)
        flpMenu.Controls.Add(btnApotek)
        flpMenu.Controls.Add(btnKasir)
        flpMenu.Controls.Add(pnlMasterDivider)
        flpMenu.Controls.Add(lblMenuMaster)
        flpMenu.Controls.Add(btnPasien)
        flpMenu.Controls.Add(btnDokter)
        flpMenu.Controls.Add(btnObat)
        flpMenu.Controls.Add(btnPetugas)
        flpMenu.FlowDirection = FlowDirection.TopDown
        flpMenu.Location = New Point(12, 84)
        flpMenu.Margin = New Padding(0)
        flpMenu.Name = "flpMenu"
        flpMenu.Padding = New Padding(0)
        flpMenu.Size = New Size(204, 520)
        flpMenu.TabIndex = 4
        flpMenu.WrapContents = False

        lblMenuUtama.AutoSize = False
        lblMenuUtama.BackColor = Color.Transparent
        lblMenuUtama.Margin = New Padding(0, 2, 0, 4)
        lblMenuUtama.Name = "lblMenuUtama"
        lblMenuUtama.Padding = New Padding(6, 0, 0, 0)
        lblMenuUtama.Size = New Size(204, 20)
        lblMenuUtama.TabIndex = 0
        lblMenuUtama.Text = "LAYANAN"
        lblMenuUtama.TextAlign = ContentAlignment.BottomLeft

        btnDashboard.Margin = New Padding(0, 0, 0, 3)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(204, 36)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "Dashboard"

        btnAntrean.Margin = New Padding(0, 0, 0, 3)
        btnAntrean.Name = "btnAntrean"
        btnAntrean.Size = New Size(204, 36)
        btnAntrean.TabIndex = 2
        btnAntrean.Text = "Antrean"

        btnKunjungan.Margin = New Padding(0, 0, 0, 3)
        btnKunjungan.Name = "btnKunjungan"
        btnKunjungan.Size = New Size(204, 36)
        btnKunjungan.TabIndex = 3
        btnKunjungan.Text = "Kunjungan"

        btnLab.Margin = New Padding(0, 0, 0, 3)
        btnLab.Name = "btnLab"
        btnLab.Size = New Size(204, 36)
        btnLab.TabIndex = 4
        btnLab.Text = "Laboratorium"

        btnRawatInap.Margin = New Padding(0, 0, 0, 3)
        btnRawatInap.Name = "btnRawatInap"
        btnRawatInap.Size = New Size(204, 36)
        btnRawatInap.TabIndex = 5
        btnRawatInap.Text = "Rawat Inap"

        btnApotek.Margin = New Padding(0, 0, 0, 3)
        btnApotek.Name = "btnApotek"
        btnApotek.Size = New Size(204, 36)
        btnApotek.TabIndex = 6
        btnApotek.Text = "Apotek"

        btnKasir.Margin = New Padding(0, 0, 0, 3)
        btnKasir.Name = "btnKasir"
        btnKasir.Size = New Size(204, 36)
        btnKasir.TabIndex = 7
        btnKasir.Text = "Kasir"

        pnlMasterDivider.BackColor = Color.FromArgb(30, 73, 107)
        pnlMasterDivider.Margin = New Padding(0, 10, 0, 6)
        pnlMasterDivider.Name = "pnlMasterDivider"
        pnlMasterDivider.Size = New Size(204, 1)
        pnlMasterDivider.TabIndex = 8

        lblMenuMaster.AutoSize = False
        lblMenuMaster.BackColor = Color.Transparent
        lblMenuMaster.Margin = New Padding(0, 0, 0, 4)
        lblMenuMaster.Name = "lblMenuMaster"
        lblMenuMaster.Padding = New Padding(6, 0, 0, 0)
        lblMenuMaster.Size = New Size(204, 20)
        lblMenuMaster.TabIndex = 9
        lblMenuMaster.Text = "DATA MASTER"
        lblMenuMaster.TextAlign = ContentAlignment.BottomLeft

        btnPasien.Margin = New Padding(0, 0, 0, 3)
        btnPasien.Name = "btnPasien"
        btnPasien.Size = New Size(204, 36)
        btnPasien.TabIndex = 10
        btnPasien.Text = "Data Pasien"

        btnDokter.Margin = New Padding(0, 0, 0, 3)
        btnDokter.Name = "btnDokter"
        btnDokter.Size = New Size(204, 36)
        btnDokter.TabIndex = 11
        btnDokter.Text = "Data Dokter"

        btnObat.Margin = New Padding(0, 0, 0, 3)
        btnObat.Name = "btnObat"
        btnObat.Size = New Size(204, 36)
        btnObat.TabIndex = 12
        btnObat.Text = "Data Obat"

        btnPetugas.Margin = New Padding(0, 0, 0, 3)
        btnPetugas.Name = "btnPetugas"
        btnPetugas.Size = New Size(204, 36)
        btnPetugas.TabIndex = 13
        btnPetugas.Text = "Data Petugas"

        ' tlpSidebarActions
        tlpSidebarActions.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        tlpSidebarActions.BackColor = Color.Transparent
        tlpSidebarActions.ColumnCount = 3
        tlpSidebarActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpSidebarActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpSidebarActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tlpSidebarActions.Controls.Add(btnBackupDb, 0, 0)
        tlpSidebarActions.Controls.Add(btnRestoreDb, 1, 0)
        tlpSidebarActions.Controls.Add(btnGantiPassword, 2, 0)
        tlpSidebarActions.Location = New Point(12, 614)
        tlpSidebarActions.Margin = New Padding(0)
        tlpSidebarActions.Name = "tlpSidebarActions"
        tlpSidebarActions.RowCount = 1
        tlpSidebarActions.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpSidebarActions.Size = New Size(204, 38)
        tlpSidebarActions.TabIndex = 11

        btnBackupDb.Dock = DockStyle.Fill
        btnBackupDb.Margin = New Padding(0, 0, 4, 0)
        btnBackupDb.Name = "btnBackupDb"
        btnBackupDb.TabIndex = 0
        btnBackupDb.Text = ""

        btnRestoreDb.Dock = DockStyle.Fill
        btnRestoreDb.Margin = New Padding(2, 0, 2, 0)
        btnRestoreDb.Name = "btnRestoreDb"
        btnRestoreDb.TabIndex = 1
        btnRestoreDb.Text = ""

        btnGantiPassword.Dock = DockStyle.Fill
        btnGantiPassword.Margin = New Padding(4, 0, 0, 0)
        btnGantiPassword.Name = "btnGantiPassword"
        btnGantiPassword.TabIndex = 2
        btnGantiPassword.Text = ""

        btnLogout.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        btnLogout.Location = New Point(12, 660)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(204, 36)
        btnLogout.TabIndex = 12
        btnLogout.Text = "Keluar"

        ' pnlHeader
        pnlHeader.Controls.Add(lblTanggal)
        pnlHeader.Controls.Add(lblPetugas)
        pnlHeader.Controls.Add(lblJudulHalaman)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(972, 68)

        lblJudulHalaman.AutoSize = True
        lblJudulHalaman.Location = New Point(24, 19)
        lblJudulHalaman.Name = "lblJudulHalaman"
        lblJudulHalaman.Size = New Size(132, 30)
        lblJudulHalaman.TabIndex = 0
        lblJudulHalaman.Text = "Dashboard"

        lblPetugas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblPetugas.AutoSize = False
        lblPetugas.Location = New Point(676, 12)
        lblPetugas.Name = "lblPetugas"
        lblPetugas.Size = New Size(272, 22)
        lblPetugas.TabIndex = 1
        lblPetugas.Text = "Petugas: -"
        lblPetugas.TextAlign = ContentAlignment.MiddleRight

        lblTanggal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblTanggal.AutoSize = False
        lblTanggal.Location = New Point(676, 36)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(272, 20)
        lblTanggal.TabIndex = 2
        lblTanggal.Text = "Tanggal: -"
        lblTanggal.TextAlign = ContentAlignment.MiddleRight

        ' pnlContent
        pnlContent.Controls.Add(pnlDashboard)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Name = "pnlContent"
        pnlContent.Padding = New Padding(24)
        pnlContent.Size = New Size(972, 652)

        ' pnlDashboard
        pnlDashboard.Controls.Add(tlpDashboard)
        pnlDashboard.Dock = DockStyle.Fill
        pnlDashboard.Name = "pnlDashboard"
        pnlDashboard.Size = New Size(924, 604)

        ' tlpDashboard
        tlpDashboard.ColumnCount = 1
        tlpDashboard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpDashboard.Controls.Add(pnlBanner, 0, 0)
        tlpDashboard.Controls.Add(tlpKpi, 0, 1)
        tlpDashboard.Controls.Add(lblJudulAntrean, 0, 2)
        tlpDashboard.Controls.Add(tlpBottom, 0, 3)
        tlpDashboard.Dock = DockStyle.Fill
        tlpDashboard.Name = "tlpDashboard"
        tlpDashboard.RowCount = 4
        tlpDashboard.RowStyles.Add(New RowStyle(SizeType.Absolute, 90.0F))
        tlpDashboard.RowStyles.Add(New RowStyle(SizeType.Absolute, 200.0F))
        tlpDashboard.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tlpDashboard.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpDashboard.Size = New Size(924, 604)
        tlpDashboard.TabIndex = 0

        ' pnlBanner
        pnlBanner.Controls.Add(lblSubSapaan)
        pnlBanner.Controls.Add(lblSapaan)
        pnlBanner.Controls.Add(picBanner)
        pnlBanner.Dock = DockStyle.Fill
        pnlBanner.Margin = New Padding(0, 0, 0, 12)
        pnlBanner.Name = "pnlBanner"
        pnlBanner.Size = New Size(924, 78)
        pnlBanner.TabIndex = 0

        picBanner.Dock = DockStyle.Right
        picBanner.Name = "picBanner"
        picBanner.Size = New Size(460, 78)
        picBanner.SizeMode = PictureBoxSizeMode.Zoom
        picBanner.TabIndex = 0
        picBanner.TabStop = False

        lblSapaan.AutoSize = True
        lblSapaan.BackColor = Color.Transparent
        lblSapaan.Location = New Point(22, 16)
        lblSapaan.Name = "lblSapaan"
        lblSapaan.Size = New Size(220, 24)
        lblSapaan.TabIndex = 1
        lblSapaan.Text = "Selamat bertugas"

        lblSubSapaan.AutoSize = True
        lblSubSapaan.BackColor = Color.Transparent
        lblSubSapaan.Location = New Point(22, 44)
        lblSubSapaan.Name = "lblSubSapaan"
        lblSubSapaan.Size = New Size(240, 18)
        lblSubSapaan.TabIndex = 2
        lblSubSapaan.Text = "Ringkasan operasional Medika hari ini"

        ' tlpKpi
        tlpKpi.ColumnCount = 3
        tlpKpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpKpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpKpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tlpKpi.Controls.Add(pnlKartuPasien, 0, 0)
        tlpKpi.Controls.Add(pnlKartuAktif, 1, 0)
        tlpKpi.Controls.Add(pnlKartuSelesai, 2, 0)
        tlpKpi.Controls.Add(pnlKartuResep, 0, 1)
        tlpKpi.Controls.Add(pnlKartuStok, 1, 1)
        tlpKpi.Controls.Add(pnlKartuPendapatan, 2, 1)
        tlpKpi.Dock = DockStyle.Fill
        tlpKpi.Margin = New Padding(0, 0, 0, 8)
        tlpKpi.Name = "tlpKpi"
        tlpKpi.RowCount = 2
        tlpKpi.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpKpi.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpKpi.Size = New Size(924, 192)
        tlpKpi.TabIndex = 1

        ' pnlKartuPasien
        pnlKartuPasien.AccentWidth = 5
        pnlKartuPasien.Controls.Add(picKartuPasien)
        pnlKartuPasien.Controls.Add(lblTotalPasien)
        pnlKartuPasien.Controls.Add(lblKartuPasien)
        pnlKartuPasien.Dock = DockStyle.Fill
        pnlKartuPasien.Margin = New Padding(0, 0, 8, 8)
        pnlKartuPasien.Name = "pnlKartuPasien"
        pnlKartuPasien.Size = New Size(300, 88)
        pnlKartuPasien.TabIndex = 0

        lblKartuPasien.AutoSize = True
        lblKartuPasien.BackColor = Color.Transparent
        lblKartuPasien.Location = New Point(18, 12)
        lblKartuPasien.Name = "lblKartuPasien"
        lblKartuPasien.Size = New Size(156, 17)
        lblKartuPasien.TabIndex = 0
        lblKartuPasien.Text = "Total Pasien Terdaftar"

        lblTotalPasien.AutoSize = True
        lblTotalPasien.BackColor = Color.Transparent
        lblTotalPasien.Location = New Point(16, 26)
        lblTotalPasien.Name = "lblTotalPasien"
        lblTotalPasien.Size = New Size(38, 45)
        lblTotalPasien.TabIndex = 1
        lblTotalPasien.Text = "0"

        picKartuPasien.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        picKartuPasien.BackColor = Color.Transparent
        picKartuPasien.Location = New Point(248, 12)
        picKartuPasien.Name = "picKartuPasien"
        picKartuPasien.Size = New Size(36, 36)
        picKartuPasien.SizeMode = PictureBoxSizeMode.CenterImage
        picKartuPasien.TabIndex = 2
        picKartuPasien.TabStop = False

        ' pnlKartuAktif
        pnlKartuAktif.AccentWidth = 5
        pnlKartuAktif.Controls.Add(picKartuAktif)
        pnlKartuAktif.Controls.Add(lblAntreanAktif)
        pnlKartuAktif.Controls.Add(lblKartuAktif)
        pnlKartuAktif.Dock = DockStyle.Fill
        pnlKartuAktif.Margin = New Padding(4, 0, 4, 8)
        pnlKartuAktif.Name = "pnlKartuAktif"
        pnlKartuAktif.Size = New Size(300, 88)
        pnlKartuAktif.TabIndex = 1

        lblKartuAktif.AutoSize = True
        lblKartuAktif.BackColor = Color.Transparent
        lblKartuAktif.Location = New Point(18, 12)
        lblKartuAktif.Name = "lblKartuAktif"
        lblKartuAktif.Size = New Size(140, 17)
        lblKartuAktif.TabIndex = 0
        lblKartuAktif.Text = "Antrean Aktif Hari Ini"

        lblAntreanAktif.AutoSize = True
        lblAntreanAktif.BackColor = Color.Transparent
        lblAntreanAktif.Location = New Point(16, 26)
        lblAntreanAktif.Name = "lblAntreanAktif"
        lblAntreanAktif.Size = New Size(38, 45)
        lblAntreanAktif.TabIndex = 1
        lblAntreanAktif.Text = "0"

        picKartuAktif.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        picKartuAktif.BackColor = Color.Transparent
        picKartuAktif.Location = New Point(248, 12)
        picKartuAktif.Name = "picKartuAktif"
        picKartuAktif.Size = New Size(36, 36)
        picKartuAktif.SizeMode = PictureBoxSizeMode.CenterImage
        picKartuAktif.TabIndex = 2
        picKartuAktif.TabStop = False

        ' pnlKartuSelesai
        pnlKartuSelesai.AccentWidth = 5
        pnlKartuSelesai.Controls.Add(picKartuSelesai)
        pnlKartuSelesai.Controls.Add(lblKunjunganSelesai)
        pnlKartuSelesai.Controls.Add(lblKartuSelesai)
        pnlKartuSelesai.Dock = DockStyle.Fill
        pnlKartuSelesai.Margin = New Padding(8, 0, 0, 8)
        pnlKartuSelesai.Name = "pnlKartuSelesai"
        pnlKartuSelesai.Size = New Size(300, 88)
        pnlKartuSelesai.TabIndex = 2

        lblKartuSelesai.AutoSize = True
        lblKartuSelesai.BackColor = Color.Transparent
        lblKartuSelesai.Location = New Point(18, 12)
        lblKartuSelesai.Name = "lblKartuSelesai"
        lblKartuSelesai.Size = New Size(156, 17)
        lblKartuSelesai.TabIndex = 0
        lblKartuSelesai.Text = "Antrean Selesai Hari Ini"

        lblKunjunganSelesai.AutoSize = True
        lblKunjunganSelesai.BackColor = Color.Transparent
        lblKunjunganSelesai.Location = New Point(16, 26)
        lblKunjunganSelesai.Name = "lblKunjunganSelesai"
        lblKunjunganSelesai.Size = New Size(38, 45)
        lblKunjunganSelesai.TabIndex = 1
        lblKunjunganSelesai.Text = "0"

        picKartuSelesai.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        picKartuSelesai.BackColor = Color.Transparent
        picKartuSelesai.Location = New Point(248, 12)
        picKartuSelesai.Name = "picKartuSelesai"
        picKartuSelesai.Size = New Size(36, 36)
        picKartuSelesai.SizeMode = PictureBoxSizeMode.CenterImage
        picKartuSelesai.TabIndex = 2
        picKartuSelesai.TabStop = False

        ' pnlKartuResep
        pnlKartuResep.AccentWidth = 5
        pnlKartuResep.Controls.Add(picKartuResep)
        pnlKartuResep.Controls.Add(lblResepMenunggu)
        pnlKartuResep.Controls.Add(lblKartuResep)
        pnlKartuResep.Dock = DockStyle.Fill
        pnlKartuResep.Margin = New Padding(0, 4, 8, 4)
        pnlKartuResep.Name = "pnlKartuResep"
        pnlKartuResep.Size = New Size(300, 88)
        pnlKartuResep.TabIndex = 3

        lblKartuResep.AutoSize = True
        lblKartuResep.BackColor = Color.Transparent
        lblKartuResep.Location = New Point(18, 12)
        lblKartuResep.Name = "lblKartuResep"
        lblKartuResep.Size = New Size(156, 17)
        lblKartuResep.TabIndex = 0
        lblKartuResep.Text = "Resep Menunggu Hari Ini"

        lblResepMenunggu.AutoSize = True
        lblResepMenunggu.BackColor = Color.Transparent
        lblResepMenunggu.Location = New Point(16, 26)
        lblResepMenunggu.Name = "lblResepMenunggu"
        lblResepMenunggu.Size = New Size(38, 45)
        lblResepMenunggu.TabIndex = 1
        lblResepMenunggu.Text = "0"

        picKartuResep.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        picKartuResep.BackColor = Color.Transparent
        picKartuResep.Location = New Point(248, 12)
        picKartuResep.Name = "picKartuResep"
        picKartuResep.Size = New Size(36, 36)
        picKartuResep.SizeMode = PictureBoxSizeMode.CenterImage
        picKartuResep.TabIndex = 2
        picKartuResep.TabStop = False

        ' pnlKartuStok
        pnlKartuStok.AccentWidth = 5
        pnlKartuStok.Controls.Add(picKartuStok)
        pnlKartuStok.Controls.Add(lblStokMenipis)
        pnlKartuStok.Controls.Add(lblKartuStok)
        pnlKartuStok.Dock = DockStyle.Fill
        pnlKartuStok.Margin = New Padding(4, 4, 4, 4)
        pnlKartuStok.Name = "pnlKartuStok"
        pnlKartuStok.Size = New Size(300, 88)
        pnlKartuStok.TabIndex = 4

        lblKartuStok.AutoSize = True
        lblKartuStok.BackColor = Color.Transparent
        lblKartuStok.Location = New Point(18, 12)
        lblKartuStok.Name = "lblKartuStok"
        lblKartuStok.Size = New Size(128, 17)
        lblKartuStok.TabIndex = 0
        lblKartuStok.Text = "Obat Stok Menipis"

        lblStokMenipis.AutoSize = True
        lblStokMenipis.BackColor = Color.Transparent
        lblStokMenipis.Location = New Point(16, 26)
        lblStokMenipis.Name = "lblStokMenipis"
        lblStokMenipis.Size = New Size(38, 45)
        lblStokMenipis.TabIndex = 1
        lblStokMenipis.Text = "0"

        picKartuStok.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        picKartuStok.BackColor = Color.Transparent
        picKartuStok.Location = New Point(248, 12)
        picKartuStok.Name = "picKartuStok"
        picKartuStok.Size = New Size(36, 36)
        picKartuStok.SizeMode = PictureBoxSizeMode.CenterImage
        picKartuStok.TabIndex = 2
        picKartuStok.TabStop = False

        ' pnlKartuPendapatan
        pnlKartuPendapatan.AccentWidth = 5
        pnlKartuPendapatan.Controls.Add(picKartuPendapatan)
        pnlKartuPendapatan.Controls.Add(lblPendapatanHariIni)
        pnlKartuPendapatan.Controls.Add(lblKartuPendapatan)
        pnlKartuPendapatan.Dock = DockStyle.Fill
        pnlKartuPendapatan.Margin = New Padding(8, 4, 0, 4)
        pnlKartuPendapatan.Name = "pnlKartuPendapatan"
        pnlKartuPendapatan.Size = New Size(300, 88)
        pnlKartuPendapatan.TabIndex = 5

        lblKartuPendapatan.AutoSize = True
        lblKartuPendapatan.BackColor = Color.Transparent
        lblKartuPendapatan.Location = New Point(18, 12)
        lblKartuPendapatan.Name = "lblKartuPendapatan"
        lblKartuPendapatan.Size = New Size(134, 17)
        lblKartuPendapatan.TabIndex = 0
        lblKartuPendapatan.Text = "Pendapatan Hari Ini"

        lblPendapatanHariIni.AutoSize = True
        lblPendapatanHariIni.BackColor = Color.Transparent
        lblPendapatanHariIni.Location = New Point(16, 32)
        lblPendapatanHariIni.Name = "lblPendapatanHariIni"
        lblPendapatanHariIni.Size = New Size(56, 36)
        lblPendapatanHariIni.TabIndex = 1
        lblPendapatanHariIni.Text = "Rp0"

        picKartuPendapatan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        picKartuPendapatan.BackColor = Color.Transparent
        picKartuPendapatan.Location = New Point(248, 12)
        picKartuPendapatan.Name = "picKartuPendapatan"
        picKartuPendapatan.Size = New Size(36, 36)
        picKartuPendapatan.SizeMode = PictureBoxSizeMode.CenterImage
        picKartuPendapatan.TabIndex = 2
        picKartuPendapatan.TabStop = False

        ' lblJudulAntrean
        lblJudulAntrean.AutoSize = True
        lblJudulAntrean.Dock = DockStyle.Left
        lblJudulAntrean.Margin = New Padding(0, 4, 0, 4)
        lblJudulAntrean.Name = "lblJudulAntrean"
        lblJudulAntrean.Size = New Size(168, 22)
        lblJudulAntrean.TabIndex = 2
        lblJudulAntrean.Text = "Antrean Aktif Hari Ini"
        lblJudulAntrean.TextAlign = ContentAlignment.MiddleLeft

        ' tlpBottom
        tlpBottom.ColumnCount = 2
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58.0F))
        tlpBottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.0F))
        tlpBottom.Controls.Add(pnlGridAntrean, 0, 0)
        tlpBottom.Controls.Add(pnlGrafik, 1, 0)
        tlpBottom.Dock = DockStyle.Fill
        tlpBottom.Margin = New Padding(0)
        tlpBottom.Name = "tlpBottom"
        tlpBottom.RowCount = 1
        tlpBottom.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpBottom.Size = New Size(924, 284)
        tlpBottom.TabIndex = 3

        ' pnlGridAntrean
        pnlGridAntrean.Controls.Add(pnlEmptyAntrean)
        pnlGridAntrean.Controls.Add(dgvAntreanAktif)
        pnlGridAntrean.Dock = DockStyle.Fill
        pnlGridAntrean.Margin = New Padding(0, 0, 8, 0)
        pnlGridAntrean.Name = "pnlGridAntrean"
        pnlGridAntrean.Padding = New Padding(12)
        pnlGridAntrean.Size = New Size(528, 284)
        pnlGridAntrean.TabIndex = 0

        ' pnlEmptyAntrean
        pnlEmptyAntrean.ColumnCount = 1
        pnlEmptyAntrean.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pnlEmptyAntrean.Controls.Add(picEmptyAntrean, 0, 0)
        pnlEmptyAntrean.Controls.Add(lblEmptyAntrean, 0, 1)
        pnlEmptyAntrean.Dock = DockStyle.Fill
        pnlEmptyAntrean.Name = "pnlEmptyAntrean"
        pnlEmptyAntrean.RowCount = 2
        pnlEmptyAntrean.RowStyles.Add(New RowStyle(SizeType.Percent, 68.0F))
        pnlEmptyAntrean.RowStyles.Add(New RowStyle(SizeType.Percent, 32.0F))
        pnlEmptyAntrean.Size = New Size(504, 260)
        pnlEmptyAntrean.TabIndex = 1
        pnlEmptyAntrean.Visible = False

        picEmptyAntrean.Anchor = AnchorStyles.Bottom
        picEmptyAntrean.BackColor = Color.Transparent
        picEmptyAntrean.Name = "picEmptyAntrean"
        picEmptyAntrean.Size = New Size(136, 102)
        picEmptyAntrean.SizeMode = PictureBoxSizeMode.Zoom
        picEmptyAntrean.TabIndex = 0
        picEmptyAntrean.TabStop = False

        lblEmptyAntrean.BackColor = Color.Transparent
        lblEmptyAntrean.Dock = DockStyle.Fill
        lblEmptyAntrean.Name = "lblEmptyAntrean"
        lblEmptyAntrean.Size = New Size(504, 80)
        lblEmptyAntrean.TabIndex = 1
        lblEmptyAntrean.Text = "Belum ada antrean aktif hari ini."
        lblEmptyAntrean.TextAlign = ContentAlignment.TopCenter

        ' dgvAntreanAktif
        dgvAntreanAktif.AllowUserToAddRows = False
        dgvAntreanAktif.AllowUserToDeleteRows = False
        dgvAntreanAktif.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAntreanAktif.Columns.AddRange(New DataGridViewColumn() {colNoAntrean, colNama, colPoli, colStatus})
        dgvAntreanAktif.Dock = DockStyle.Fill
        dgvAntreanAktif.Name = "dgvAntreanAktif"
        dgvAntreanAktif.ReadOnly = True
        dgvAntreanAktif.RowHeadersVisible = False
        dgvAntreanAktif.Size = New Size(504, 260)
        dgvAntreanAktif.TabIndex = 0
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

        ' pnlGrafik (Ringkasan Operasional Hari Ini)
        pnlGrafik.Controls.Add(tlpOperasional)
        pnlGrafik.Dock = DockStyle.Fill
        pnlGrafik.Margin = New Padding(8, 0, 0, 0)
        pnlGrafik.Name = "pnlGrafik"
        pnlGrafik.Padding = New Padding(14)
        pnlGrafik.Size = New Size(380, 284)
        pnlGrafik.TabIndex = 1

        tlpOperasional.BackColor = Color.Transparent
        tlpOperasional.ColumnCount = 1
        tlpOperasional.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpOperasional.Controls.Add(tlpBedHeader, 0, 0)
        tlpOperasional.Controls.Add(flpBedList, 0, 1)
        tlpOperasional.Controls.Add(lblJudulLayanan, 0, 2)
        tlpOperasional.Controls.Add(tlpLayanan, 0, 3)
        tlpOperasional.Dock = DockStyle.Fill
        tlpOperasional.Margin = New Padding(0)
        tlpOperasional.Name = "tlpOperasional"
        tlpOperasional.RowCount = 4
        tlpOperasional.RowStyles.Add(New RowStyle(SizeType.Absolute, 26.0F))
        tlpOperasional.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpOperasional.RowStyles.Add(New RowStyle(SizeType.Absolute, 26.0F))
        tlpOperasional.RowStyles.Add(New RowStyle(SizeType.Absolute, 78.0F))

        tlpBedHeader.BackColor = Color.Transparent
        tlpBedHeader.ColumnCount = 2
        tlpBedHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60.0F))
        tlpBedHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F))
        tlpBedHeader.Controls.Add(lblJudulBed, 0, 0)
        tlpBedHeader.Controls.Add(lblRingkasanBed, 1, 0)
        tlpBedHeader.Dock = DockStyle.Fill
        tlpBedHeader.Margin = New Padding(0)
        tlpBedHeader.Name = "tlpBedHeader"
        tlpBedHeader.RowCount = 1
        tlpBedHeader.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        lblJudulBed.AutoEllipsis = True
        lblJudulBed.BackColor = Color.Transparent
        lblJudulBed.Dock = DockStyle.Fill
        lblJudulBed.Name = "lblJudulBed"
        lblJudulBed.Text = "Keterisian Bed Rawat Inap"
        lblJudulBed.TextAlign = ContentAlignment.MiddleLeft

        lblRingkasanBed.AutoEllipsis = True
        lblRingkasanBed.BackColor = Color.Transparent
        lblRingkasanBed.Dock = DockStyle.Fill
        lblRingkasanBed.Name = "lblRingkasanBed"
        lblRingkasanBed.Text = "0 / 0 Bed Terisi"
        lblRingkasanBed.TextAlign = ContentAlignment.MiddleRight

        flpBedList.AutoScroll = True
        flpBedList.Dock = DockStyle.Fill
        flpBedList.FlowDirection = FlowDirection.TopDown
        flpBedList.Margin = New Padding(0, 6, 0, 4)
        flpBedList.Name = "flpBedList"
        flpBedList.Padding = New Padding(0)
        flpBedList.WrapContents = False

        lblJudulLayanan.AutoEllipsis = True
        lblJudulLayanan.BackColor = Color.Transparent
        lblJudulLayanan.Dock = DockStyle.Fill
        lblJudulLayanan.Margin = New Padding(0, 2, 0, 0)
        lblJudulLayanan.Name = "lblJudulLayanan"
        lblJudulLayanan.Text = "Status Layanan Aktif"
        lblJudulLayanan.TextAlign = ContentAlignment.BottomLeft

        tlpLayanan.BackColor = Color.Transparent
        tlpLayanan.ColumnCount = 3
        tlpLayanan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpLayanan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpLayanan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tlpLayanan.Controls.Add(pnlLayananLab, 0, 0)
        tlpLayanan.Controls.Add(pnlLayananInap, 1, 0)
        tlpLayanan.Controls.Add(pnlLayananTagihan, 2, 0)
        tlpLayanan.Dock = DockStyle.Fill
        tlpLayanan.Margin = New Padding(0, 6, 0, 0)
        tlpLayanan.Name = "tlpLayanan"
        tlpLayanan.RowCount = 1
        tlpLayanan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        pnlLayananLab.Controls.Add(tlpLayananLab)
        pnlLayananLab.Dock = DockStyle.Fill
        pnlLayananLab.Margin = New Padding(0, 0, 4, 0)
        pnlLayananLab.Name = "pnlLayananLab"
        pnlLayananLab.Padding = New Padding(6)

        tlpLayananLab.BackColor = Color.Transparent
        tlpLayananLab.ColumnCount = 1
        tlpLayananLab.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpLayananLab.Controls.Add(lblValLabAktif, 0, 0)
        tlpLayananLab.Controls.Add(lblCaptionLabAktif, 0, 1)
        tlpLayananLab.Dock = DockStyle.Fill
        tlpLayananLab.Margin = New Padding(0)
        tlpLayananLab.Name = "tlpLayananLab"
        tlpLayananLab.RowCount = 2
        tlpLayananLab.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
        tlpLayananLab.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))

        lblValLabAktif.BackColor = Color.Transparent
        lblValLabAktif.Dock = DockStyle.Fill
        lblValLabAktif.Name = "lblValLabAktif"
        lblValLabAktif.Text = "0"
        lblValLabAktif.TextAlign = ContentAlignment.BottomCenter

        lblCaptionLabAktif.AutoEllipsis = True
        lblCaptionLabAktif.BackColor = Color.Transparent
        lblCaptionLabAktif.Dock = DockStyle.Fill
        lblCaptionLabAktif.Name = "lblCaptionLabAktif"
        lblCaptionLabAktif.Text = "Order Lab Aktif"
        lblCaptionLabAktif.TextAlign = ContentAlignment.TopCenter

        pnlLayananInap.Controls.Add(tlpLayananInap)
        pnlLayananInap.Dock = DockStyle.Fill
        pnlLayananInap.Margin = New Padding(2, 0, 2, 0)
        pnlLayananInap.Name = "pnlLayananInap"
        pnlLayananInap.Padding = New Padding(6)

        tlpLayananInap.BackColor = Color.Transparent
        tlpLayananInap.ColumnCount = 1
        tlpLayananInap.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpLayananInap.Controls.Add(lblValPasienDirawat, 0, 0)
        tlpLayananInap.Controls.Add(lblCaptionPasienDirawat, 0, 1)
        tlpLayananInap.Dock = DockStyle.Fill
        tlpLayananInap.Margin = New Padding(0)
        tlpLayananInap.Name = "tlpLayananInap"
        tlpLayananInap.RowCount = 2
        tlpLayananInap.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
        tlpLayananInap.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))

        lblValPasienDirawat.BackColor = Color.Transparent
        lblValPasienDirawat.Dock = DockStyle.Fill
        lblValPasienDirawat.Name = "lblValPasienDirawat"
        lblValPasienDirawat.Text = "0"
        lblValPasienDirawat.TextAlign = ContentAlignment.BottomCenter

        lblCaptionPasienDirawat.AutoEllipsis = True
        lblCaptionPasienDirawat.BackColor = Color.Transparent
        lblCaptionPasienDirawat.Dock = DockStyle.Fill
        lblCaptionPasienDirawat.Name = "lblCaptionPasienDirawat"
        lblCaptionPasienDirawat.Text = "Pasien Dirawat"
        lblCaptionPasienDirawat.TextAlign = ContentAlignment.TopCenter

        pnlLayananTagihan.Controls.Add(tlpLayananTagihan)
        pnlLayananTagihan.Dock = DockStyle.Fill
        pnlLayananTagihan.Margin = New Padding(4, 0, 0, 0)
        pnlLayananTagihan.Name = "pnlLayananTagihan"
        pnlLayananTagihan.Padding = New Padding(6)

        tlpLayananTagihan.BackColor = Color.Transparent
        tlpLayananTagihan.ColumnCount = 1
        tlpLayananTagihan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpLayananTagihan.Controls.Add(lblValTagihanBelum, 0, 0)
        tlpLayananTagihan.Controls.Add(lblCaptionTagihanBelum, 0, 1)
        tlpLayananTagihan.Dock = DockStyle.Fill
        tlpLayananTagihan.Margin = New Padding(0)
        tlpLayananTagihan.Name = "tlpLayananTagihan"
        tlpLayananTagihan.RowCount = 2
        tlpLayananTagihan.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
        tlpLayananTagihan.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))

        lblValTagihanBelum.BackColor = Color.Transparent
        lblValTagihanBelum.Dock = DockStyle.Fill
        lblValTagihanBelum.Name = "lblValTagihanBelum"
        lblValTagihanBelum.Text = "0"
        lblValTagihanBelum.TextAlign = ContentAlignment.BottomCenter

        lblCaptionTagihanBelum.AutoEllipsis = True
        lblCaptionTagihanBelum.BackColor = Color.Transparent
        lblCaptionTagihanBelum.Dock = DockStyle.Fill
        lblCaptionTagihanBelum.Name = "lblCaptionTagihanBelum"
        lblCaptionTagihanBelum.Text = "Tagihan Belum Lunas"
        lblCaptionTagihanBelum.TextAlign = ContentAlignment.TopCenter

        ' tmrJam
        tmrJam.Interval = 1000

        ' Dialogs
        dlgBackupDb.Filter = "Database SQLite (*.db)|*.db"
        dlgBackupDb.Title = "Simpan Backup Database MEDIKA"
        dlgRestoreDb.Filter = "Database SQLite (*.db)|*.db"
        dlgRestoreDb.Title = "Pilih File Backup Database MEDIKA"

        ' FrmMain
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1200, 720)
        Controls.Add(pnlContent)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        MinimumSize = New Size(1100, 680)
        Name = "FrmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Medika — Dashboard"
        WindowState = FormWindowState.Maximized

        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        CType(picBanner, ComponentModel.ISupportInitialize).EndInit()
        CType(picKartuPasien, ComponentModel.ISupportInitialize).EndInit()
        CType(picKartuAktif, ComponentModel.ISupportInitialize).EndInit()
        CType(picKartuSelesai, ComponentModel.ISupportInitialize).EndInit()
        CType(picKartuResep, ComponentModel.ISupportInitialize).EndInit()
        CType(picKartuStok, ComponentModel.ISupportInitialize).EndInit()
        CType(picKartuPendapatan, ComponentModel.ISupportInitialize).EndInit()
        CType(picEmptyAntrean, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvAntreanAktif, ComponentModel.ISupportInitialize).EndInit()
        tlpLayananTagihan.ResumeLayout(False)
        pnlLayananTagihan.ResumeLayout(False)
        tlpLayananInap.ResumeLayout(False)
        pnlLayananInap.ResumeLayout(False)
        tlpLayananLab.ResumeLayout(False)
        pnlLayananLab.ResumeLayout(False)
        tlpLayanan.ResumeLayout(False)
        tlpBedHeader.ResumeLayout(False)
        tlpOperasional.ResumeLayout(False)
        pnlGrafik.ResumeLayout(False)
        pnlEmptyAntrean.ResumeLayout(False)
        pnlGridAntrean.ResumeLayout(False)
        tlpBottom.ResumeLayout(False)
        pnlKartuPendapatan.ResumeLayout(False)
        pnlKartuPendapatan.PerformLayout()
        pnlKartuStok.ResumeLayout(False)
        pnlKartuStok.PerformLayout()
        pnlKartuResep.ResumeLayout(False)
        pnlKartuResep.PerformLayout()
        pnlKartuSelesai.ResumeLayout(False)
        pnlKartuSelesai.PerformLayout()
        pnlKartuAktif.ResumeLayout(False)
        pnlKartuAktif.PerformLayout()
        pnlKartuPasien.ResumeLayout(False)
        pnlKartuPasien.PerformLayout()
        tlpKpi.ResumeLayout(False)
        pnlBanner.ResumeLayout(False)
        pnlBanner.PerformLayout()
        tlpDashboard.ResumeLayout(False)
        tlpDashboard.PerformLayout()
        pnlDashboard.ResumeLayout(False)
        pnlContent.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tlpSidebarActions.ResumeLayout(False)
        flpMenu.ResumeLayout(False)
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblAppName As Label
    Friend WithEvents lblAppSub As Label
    Friend WithEvents pnlBrandDivider As Panel
    Friend WithEvents flpMenu As FlowLayoutPanel
    Friend WithEvents lblMenuUtama As Label
    Friend WithEvents btnDashboard As Guna2Button
    Friend WithEvents btnAntrean As Guna2Button
    Friend WithEvents btnKunjungan As Guna2Button
    Friend WithEvents btnLab As Guna2Button
    Friend WithEvents btnRawatInap As Guna2Button
    Friend WithEvents btnApotek As Guna2Button
    Friend WithEvents btnKasir As Guna2Button
    Friend WithEvents pnlMasterDivider As Panel
    Friend WithEvents lblMenuMaster As Label
    Friend WithEvents btnPasien As Guna2Button
    Friend WithEvents btnDokter As Guna2Button
    Friend WithEvents btnObat As Guna2Button
    Friend WithEvents btnPetugas As Guna2Button
    Friend WithEvents tlpSidebarActions As TableLayoutPanel
    Friend WithEvents btnBackupDb As Guna2Button
    Friend WithEvents btnRestoreDb As Guna2Button
    Friend WithEvents btnGantiPassword As Guna2Button
    Friend WithEvents btnLogout As Guna2Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudulHalaman As Label
    Friend WithEvents lblPetugas As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlDashboard As Panel
    Friend WithEvents tlpDashboard As TableLayoutPanel
    Friend WithEvents pnlBanner As RoundedPanel
    Friend WithEvents picBanner As PictureBox
    Friend WithEvents lblSapaan As Label
    Friend WithEvents lblSubSapaan As Label
    Friend WithEvents tlpKpi As TableLayoutPanel
    Friend WithEvents pnlKartuPasien As RoundedPanel
    Friend WithEvents picKartuPasien As PictureBox
    Friend WithEvents lblTotalPasien As Label
    Friend WithEvents lblKartuPasien As Label
    Friend WithEvents pnlKartuAktif As RoundedPanel
    Friend WithEvents picKartuAktif As PictureBox
    Friend WithEvents lblAntreanAktif As Label
    Friend WithEvents lblKartuAktif As Label
    Friend WithEvents pnlKartuSelesai As RoundedPanel
    Friend WithEvents picKartuSelesai As PictureBox
    Friend WithEvents lblKunjunganSelesai As Label
    Friend WithEvents lblKartuSelesai As Label
    Friend WithEvents pnlKartuResep As RoundedPanel
    Friend WithEvents picKartuResep As PictureBox
    Friend WithEvents lblResepMenunggu As Label
    Friend WithEvents lblKartuResep As Label
    Friend WithEvents pnlKartuStok As RoundedPanel
    Friend WithEvents picKartuStok As PictureBox
    Friend WithEvents lblStokMenipis As Label
    Friend WithEvents lblKartuStok As Label
    Friend WithEvents pnlKartuPendapatan As RoundedPanel
    Friend WithEvents picKartuPendapatan As PictureBox
    Friend WithEvents lblPendapatanHariIni As Label
    Friend WithEvents lblKartuPendapatan As Label
    Friend WithEvents lblJudulAntrean As Label
    Friend WithEvents tlpBottom As TableLayoutPanel
    Friend WithEvents pnlGridAntrean As RoundedPanel
    Friend WithEvents pnlEmptyAntrean As TableLayoutPanel
    Friend WithEvents picEmptyAntrean As PictureBox
    Friend WithEvents lblEmptyAntrean As Label
    Friend WithEvents dgvAntreanAktif As DataGridView
    Friend WithEvents pnlGrafik As RoundedPanel
    Friend WithEvents tlpOperasional As TableLayoutPanel
    Friend WithEvents tlpBedHeader As TableLayoutPanel
    Friend WithEvents lblJudulBed As Label
    Friend WithEvents lblRingkasanBed As Label
    Friend WithEvents flpBedList As FlowLayoutPanel
    Friend WithEvents lblJudulLayanan As Label
    Friend WithEvents tlpLayanan As TableLayoutPanel
    Friend WithEvents pnlLayananLab As RoundedPanel
    Friend WithEvents tlpLayananLab As TableLayoutPanel
    Friend WithEvents lblValLabAktif As Label
    Friend WithEvents lblCaptionLabAktif As Label
    Friend WithEvents pnlLayananInap As RoundedPanel
    Friend WithEvents tlpLayananInap As TableLayoutPanel
    Friend WithEvents lblValPasienDirawat As Label
    Friend WithEvents lblCaptionPasienDirawat As Label
    Friend WithEvents pnlLayananTagihan As RoundedPanel
    Friend WithEvents tlpLayananTagihan As TableLayoutPanel
    Friend WithEvents lblValTagihanBelum As Label
    Friend WithEvents lblCaptionTagihanBelum As Label
    Friend WithEvents colNoAntrean As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colPoli As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents tmrJam As Timer
    Friend WithEvents ttSidebar As ToolTip
    Friend WithEvents dlgBackupDb As SaveFileDialog
    Friend WithEvents dlgRestoreDb As OpenFileDialog
End Class
End Namespace
