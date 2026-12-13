Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models

Namespace Forms
    Partial Public Class FrmMain
        Private _frmPasien As FrmPasien
        Private _frmAntrean As FrmAntrean
        Private _frmKunjungan As FrmKunjungan
        Private _frmDokter As FrmDokter
        Private _frmLab As FrmLab
        Private _frmRawatInap As FrmRawatInap
        Private _frmObat As FrmObat
        Private _frmApotek As FrmApotek
        Private _frmKasir As FrmKasir
        Private _frmPetugas As FrmPetugas
        Private _menuIconMap As Dictionary(Of Guna2Button, IconHelper.AppIcon)

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Protected Overrides ReadOnly Property CreateParams As CreateParams
            Get
                Dim cp As CreateParams = MyBase.CreateParams
                cp.ExStyle = cp.ExStyle Or &H2000000 ' WS_EX_COMPOSITED
                Return cp
            End Get
        End Property

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon
            BackColor = Theme.WarnaLatar
            pnlContent.BackColor = Theme.WarnaLatar
            Theme.EnableDoubleBuffering(pnlContent)
            Theme.EnableDoubleBuffering(flpBedList)
            pnlDashboard.BackColor = Theme.WarnaLatar
            tlpDashboard.BackColor = Theme.WarnaLatar
            tlpKpi.BackColor = Theme.WarnaLatar
            tlpBottom.BackColor = Theme.WarnaLatar

            pnlBanner.FillColor = Theme.WarnaUtama
            pnlBanner.BorderColor = Theme.WarnaUtama
            pnlBanner.CornerRadius = Theme.RadiusBesar
            picBanner.BackColor = Theme.WarnaUtama
            Dim bannerImg As Image = IconHelper.LoadAssetImage("dashboard_banner.png")
            If bannerImg IsNot Nothing Then picBanner.Image = bannerImg
            lblSapaan.Font = Theme.FontSubJudul
            lblSapaan.ForeColor = Color.White
            lblSubSapaan.Font = Theme.FontKecil
            lblSubSapaan.ForeColor = Theme.WarnaAksenHijau

            pnlSidebar.BackColor = Theme.WarnaUtama
            Dim logoImg As Image = IconHelper.LoadAssetImage("logo_medika.png")
            picLogo.SizeMode = PictureBoxSizeMode.Zoom
            picLogo.Image = If(logoImg, IconHelper.GetIconBitmap(IconHelper.AppIcon.Hospital, Theme.WarnaAksenHijau, 26))
            lblAppName.Font = Theme.FontJudul
            lblAppName.ForeColor = Color.White
            lblAppSub.Font = Theme.FontKecil
            lblAppSub.ForeColor = Theme.WarnaTeksSidebarRedup
            pnlBrandDivider.BackColor = Theme.WarnaSidebarDivider
            pnlBrandDivider.Height = 1

            lblMenuUtama.Font = Theme.FontSidebarSection
            lblMenuUtama.ForeColor = Theme.WarnaSidebarSection
            pnlMasterDivider.BackColor = Theme.WarnaSidebarDivider
            pnlMasterDivider.Height = 1
            lblMenuMaster.Font = Theme.FontSidebarSection
            lblMenuMaster.ForeColor = Theme.WarnaSidebarSection

            _menuIconMap = New Dictionary(Of Guna2Button, IconHelper.AppIcon) From {
                {btnDashboard, IconHelper.AppIcon.Dashboard},
                {btnAntrean, IconHelper.AppIcon.Antrean},
                {btnKunjungan, IconHelper.AppIcon.Kunjungan},
                {btnLab, IconHelper.AppIcon.Laboratorium},
                {btnRawatInap, IconHelper.AppIcon.RawatInap},
                {btnApotek, IconHelper.AppIcon.Apotek},
                {btnKasir, IconHelper.AppIcon.Kasir},
                {btnPasien, IconHelper.AppIcon.Pasien},
                {btnDokter, IconHelper.AppIcon.Dokter},
                {btnObat, IconHelper.AppIcon.Obat},
                {btnPetugas, IconHelper.AppIcon.Petugas}
            }

            StyleSidebarIconButton(btnBackupDb, IconHelper.AppIcon.Backup)
            StyleSidebarIconButton(btnRestoreDb, IconHelper.AppIcon.Restore)
            StyleSidebarIconButton(btnGantiPassword, IconHelper.AppIcon.GantiPassword)

            ttSidebar.SetToolTip(btnBackupDb, "Backup Database")
            ttSidebar.SetToolTip(btnRestoreDb, "Restore Database")
            ttSidebar.SetToolTip(btnGantiPassword, "Ganti Password")

            Theme.StyleSubtleDangerButton(btnLogout)
            btnLogout.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Logout, Theme.WarnaLogoutSubtleTeks, 17)
            btnLogout.ImageAlign = HorizontalAlignment.Left
            btnLogout.ImageSize = New Size(17, 17)
            btnLogout.ImageOffset = New Point(6, 0)
            btnLogout.TextAlign = HorizontalAlignment.Left

            pnlHeader.BackColor = Theme.WarnaPermukaan
            lblJudulHalaman.Font = Theme.FontJudul
            lblJudulHalaman.ForeColor = Theme.WarnaUtama
            lblPetugas.Font = Theme.FontBiasaBold
            lblPetugas.ForeColor = Theme.WarnaTeks
            lblTanggal.Font = Theme.FontKecil
            lblTanggal.ForeColor = Theme.WarnaTeksRedup

            Theme.StyleCard(pnlKartuPasien)
            pnlKartuPasien.AccentColor = Theme.WarnaAksenBiru
            picKartuPasien.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Pasien, Theme.WarnaAksenBiru, 28)
            lblKartuPasien.Font = Theme.FontKecil
            lblKartuPasien.ForeColor = Theme.WarnaTeksRedup
            lblTotalPasien.Font = Theme.FontAngkaKpi
            lblTotalPasien.ForeColor = Theme.WarnaTeks

            Theme.StyleCard(pnlKartuAktif)
            pnlKartuAktif.AccentColor = Theme.WarnaPeringatan
            picKartuAktif.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Antrean, Theme.WarnaPeringatan, 28)
            lblKartuAktif.Font = Theme.FontKecil
            lblKartuAktif.ForeColor = Theme.WarnaTeksRedup
            lblAntreanAktif.Font = Theme.FontAngkaKpi
            lblAntreanAktif.ForeColor = Theme.WarnaTeks

            Theme.StyleCard(pnlKartuSelesai)
            pnlKartuSelesai.AccentColor = Theme.WarnaHijauAksi
            picKartuSelesai.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Kunjungan, Theme.WarnaHijauAksi, 28)
            lblKartuSelesai.Font = Theme.FontKecil
            lblKartuSelesai.ForeColor = Theme.WarnaTeksRedup
            lblKunjunganSelesai.Font = Theme.FontAngkaKpi
            lblKunjunganSelesai.ForeColor = Theme.WarnaTeks

            Theme.StyleCard(pnlKartuResep)
            pnlKartuResep.AccentColor = Theme.WarnaAksenBiru
            picKartuResep.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Apotek, Theme.WarnaAksenBiru, 28)
            lblKartuResep.Font = Theme.FontKecil
            lblKartuResep.ForeColor = Theme.WarnaTeksRedup
            lblResepMenunggu.Font = Theme.FontAngkaKpi
            lblResepMenunggu.ForeColor = Theme.WarnaTeks

            Theme.StyleCard(pnlKartuStok)
            pnlKartuStok.AccentColor = Theme.WarnaBahaya
            picKartuStok.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Obat, Theme.WarnaBahaya, 28)
            lblKartuStok.Font = Theme.FontKecil
            lblKartuStok.ForeColor = Theme.WarnaTeksRedup
            lblStokMenipis.Font = Theme.FontAngkaKpi
            lblStokMenipis.ForeColor = Theme.WarnaTeks

            Theme.StyleCard(pnlKartuPendapatan)
            pnlKartuPendapatan.AccentColor = Theme.WarnaHijauAksi
            picKartuPendapatan.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hospital, Theme.WarnaHijauAksi, 28)
            lblKartuPendapatan.Font = Theme.FontKecil
            lblKartuPendapatan.ForeColor = Theme.WarnaTeksRedup
            lblPendapatanHariIni.Font = Theme.FontAngkaKpiSedang
            lblPendapatanHariIni.ForeColor = Theme.WarnaTeks

            Theme.StyleCard(pnlGrafik)
            flpBedList.BackColor = Theme.WarnaPermukaan
            lblJudulBed.Font = Theme.FontSubJudul
            lblJudulBed.ForeColor = Theme.WarnaUtama
            lblRingkasanBed.Font = Theme.FontBiasaBold
            lblRingkasanBed.ForeColor = Theme.WarnaAksenBiru
            lblJudulLayanan.Font = Theme.FontBiasaBold
            lblJudulLayanan.ForeColor = Theme.WarnaUtama

            For Each miniCard As RoundedPanel In New RoundedPanel() {pnlLayananLab, pnlLayananInap, pnlLayananTagihan}
                miniCard.FillColor = Theme.WarnaPanelLembut
                miniCard.BorderColor = Theme.WarnaGaris
                miniCard.BorderThickness = 1
                miniCard.CornerRadius = Theme.RadiusSedang
            Next

            lblValLabAktif.Font = Theme.FontAngkaKpiSedang
            lblValLabAktif.ForeColor = Theme.WarnaAksenBiru
            lblValPasienDirawat.Font = Theme.FontAngkaKpiSedang
            lblValPasienDirawat.ForeColor = Theme.WarnaUtama
            lblValTagihanBelum.Font = Theme.FontAngkaKpiSedang
            lblValTagihanBelum.ForeColor = Theme.WarnaPeringatan

            For Each caption As Label In New Label() {lblCaptionLabAktif, lblCaptionPasienDirawat, lblCaptionTagihanBelum}
                caption.Font = Theme.FontKecil
                caption.ForeColor = Theme.WarnaTeksRedup
            Next

            lblJudulAntrean.Font = Theme.FontSubJudul
            lblJudulAntrean.ForeColor = Theme.WarnaUtama
            Theme.StyleCard(pnlGridAntrean)
            Theme.StyleGrid(dgvAntreanAktif)
            pnlEmptyAntrean.BackColor = Theme.WarnaPermukaan
            lblEmptyAntrean.Font = Theme.FontBiasa
            lblEmptyAntrean.ForeColor = Theme.WarnaTeksRedup
            Dim emptyImg As Image = If(IconHelper.LoadAssetImage("empty_antrean.png"), IconHelper.LoadAssetImage("empty_state.png"))
            picEmptyAntrean.SizeMode = PictureBoxSizeMode.Zoom
            picEmptyAntrean.Image = If(emptyImg, IconHelper.GetIconBitmap(IconHelper.AppIcon.Antrean, Theme.WarnaAksenHijau, 48))

            SetActiveMenu(btnDashboard)
        End Sub

        Private Sub StyleSidebarIconButton(btn As Guna2Button, icon As IconHelper.AppIcon)
            btn.Text = String.Empty
            btn.BorderRadius = Theme.RadiusSedang
            btn.BorderThickness = 0
            btn.FillColor = Theme.WarnaUtamaHover
            btn.HoverState.FillColor = Theme.WarnaAksenBiru
            btn.Image = IconHelper.GetIconBitmap(icon, Color.White, 17)
            btn.ImageSize = New Size(17, 17)
            btn.ImageAlign = HorizontalAlignment.Center
            btn.ImageOffset = New Point(0, 0)
            btn.Cursor = Cursors.Hand
        End Sub

        Private Sub SetActiveMenu(activeBtn As Guna2Button)
            If _menuIconMap Is Nothing Then Return
            For Each kvp As KeyValuePair(Of Guna2Button, IconHelper.AppIcon) In _menuIconMap
                Dim btn As Guna2Button = kvp.Key
                Dim isActive As Boolean = (btn Is activeBtn)
                Theme.StyleSidebarButton(btn, isActive)

                Dim iconColor As Color = If(isActive, Color.White, Theme.WarnaTeksSidebarPasif)
                Dim oldImg As Image = btn.Image
                btn.Image = IconHelper.GetIconBitmap(kvp.Value, iconColor, 17)
                If oldImg IsNot Nothing Then oldImg.Dispose()
            Next
        End Sub

        Private Sub ApplyRoleAccess()
            btnDashboard.Visible = SessionInfo.BolehAkses("Dashboard")
            btnAntrean.Visible = SessionInfo.BolehAkses("Antrean")
            btnKunjungan.Visible = SessionInfo.BolehAkses("Kunjungan")
            btnLab.Visible = SessionInfo.BolehAkses("Laboratorium")
            btnRawatInap.Visible = SessionInfo.BolehAkses("RawatInap")
            btnApotek.Visible = SessionInfo.BolehAkses("Apotek")
            btnKasir.Visible = SessionInfo.BolehAkses("Kasir")

            Dim bolehPasien As Boolean = SessionInfo.BolehAkses("Pasien")
            Dim bolehDokter As Boolean = SessionInfo.BolehAkses("Dokter")
            Dim bolehObat As Boolean = SessionInfo.BolehAkses("Obat")
            Dim bolehPetugas As Boolean = SessionInfo.BolehAkses("Petugas")
            btnPasien.Visible = bolehPasien
            btnDokter.Visible = bolehDokter
            btnObat.Visible = bolehObat
            btnPetugas.Visible = bolehPetugas
            btnPetugas.Enabled = bolehPetugas

            Dim bolehMaster As Boolean = (bolehPasien OrElse bolehDokter OrElse bolehObat OrElse bolehPetugas)
            lblMenuMaster.Visible = bolehMaster
            pnlMasterDivider.Visible = bolehMaster

            btnBackupDb.Visible = SessionInfo.BolehAkses("BackupDb")
            btnRestoreDb.Visible = SessionInfo.BolehAkses("RestoreDb")
            btnGantiPassword.Visible = SessionInfo.BolehAkses("GantiPassword")
            lblPetugas.Text = $"Petugas: {SessionInfo.NamaPetugas} ({SessionInfo.Role})"
        End Sub

        Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
            Using pen As New Pen(Theme.WarnaGaris, 1)
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
            End Using
        End Sub

        Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AddHandler AppEvents.DataChanged, AddressOf AppEvents_DataChanged
            ApplyRoleAccess()
            tmrJam.Start()
            RefreshDashboard()
        End Sub

        Private Sub FrmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            RemoveHandler AppEvents.DataChanged, AddressOf AppEvents_DataChanged
            If _menuIconMap IsNot Nothing Then
                For Each btn As Guna2Button In _menuIconMap.Keys
                    Dim oldImg As Image = btn.Image
                    btn.Image = Nothing
                    If oldImg IsNot Nothing Then oldImg.Dispose()
                Next
            End If
            For Each pic As PictureBox In New PictureBox() {picLogo, picBanner, picEmptyAntrean}
                Dim oldPic As Image = pic.Image
                pic.Image = Nothing
                If oldPic IsNot Nothing Then oldPic.Dispose()
            Next
        End Sub

        Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
            lblTanggal.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm", Globalization.CultureInfo.GetCultureInfo("id-ID"))
        End Sub

        Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
            If Not SessionInfo.BolehAkses("Dashboard") Then Return
            ShowDashboard()
        End Sub

        Private Sub btnPasien_Click(sender As Object, e As EventArgs) Handles btnPasien.Click
            If Not SessionInfo.BolehAkses("Pasien") Then Return
            Dim isNew As Boolean = (_frmPasien Is Nothing OrElse _frmPasien.IsDisposed)
            If isNew Then _frmPasien = New FrmPasien()
            SetActiveMenu(btnPasien)
            OpenChild(_frmPasien, "Data Pasien")
            If Not isNew Then _frmPasien.RefreshData()
        End Sub

        Private Sub btnAntrean_Click(sender As Object, e As EventArgs) Handles btnAntrean.Click
            If Not SessionInfo.BolehAkses("Antrean") Then Return
            Dim isNew As Boolean = (_frmAntrean Is Nothing OrElse _frmAntrean.IsDisposed)
            If isNew Then _frmAntrean = New FrmAntrean()
            SetActiveMenu(btnAntrean)
            OpenChild(_frmAntrean, "Antrean Pasien")
            If Not isNew Then _frmAntrean.RefreshData()
        End Sub

        Private Sub btnKunjungan_Click(sender As Object, e As EventArgs) Handles btnKunjungan.Click
            If Not SessionInfo.BolehAkses("Kunjungan") Then Return
            Dim isNew As Boolean = (_frmKunjungan Is Nothing OrElse _frmKunjungan.IsDisposed)
            If isNew Then _frmKunjungan = New FrmKunjungan()
            SetActiveMenu(btnKunjungan)
            OpenChild(_frmKunjungan, "Data Kunjungan")
            If Not isNew Then _frmKunjungan.RefreshData()
        End Sub

        Private Sub btnDokter_Click(sender As Object, e As EventArgs) Handles btnDokter.Click
            If Not SessionInfo.BolehAkses("Dokter") Then Return
            Dim isNew As Boolean = (_frmDokter Is Nothing OrElse _frmDokter.IsDisposed)
            If isNew Then _frmDokter = New FrmDokter()
            SetActiveMenu(btnDokter)
            OpenChild(_frmDokter, "Data Dokter")
            If Not isNew Then _frmDokter.RefreshData()
        End Sub

        Private Sub btnLab_Click(sender As Object, e As EventArgs) Handles btnLab.Click
            If Not SessionInfo.BolehAkses("Laboratorium") Then Return
            Dim isNew As Boolean = (_frmLab Is Nothing OrElse _frmLab.IsDisposed)
            If isNew Then _frmLab = New FrmLab()
            SetActiveMenu(btnLab)
            OpenChild(_frmLab, "Laboratorium")
            If Not isNew Then _frmLab.RefreshData()
        End Sub

        Private Sub btnRawatInap_Click(sender As Object, e As EventArgs) Handles btnRawatInap.Click
            If Not SessionInfo.BolehAkses("RawatInap") Then Return
            Dim isNew As Boolean = (_frmRawatInap Is Nothing OrElse _frmRawatInap.IsDisposed)
            If isNew Then _frmRawatInap = New FrmRawatInap()
            SetActiveMenu(btnRawatInap)
            OpenChild(_frmRawatInap, "Rawat Inap")
            If Not isNew Then _frmRawatInap.RefreshData()
        End Sub

        Private Sub btnObat_Click(sender As Object, e As EventArgs) Handles btnObat.Click
            If Not SessionInfo.BolehAkses("Obat") Then Return
            Dim isNew As Boolean = (_frmObat Is Nothing OrElse _frmObat.IsDisposed)
            If isNew Then _frmObat = New FrmObat()
            SetActiveMenu(btnObat)
            OpenChild(_frmObat, "Data Obat")
            If Not isNew Then _frmObat.RefreshData()
        End Sub

        Private Sub btnApotek_Click(sender As Object, e As EventArgs) Handles btnApotek.Click
            If Not SessionInfo.BolehAkses("Apotek") Then Return
            Dim isNew As Boolean = (_frmApotek Is Nothing OrElse _frmApotek.IsDisposed)
            If isNew Then _frmApotek = New FrmApotek()
            SetActiveMenu(btnApotek)
            OpenChild(_frmApotek, "Apotek")
            If Not isNew Then _frmApotek.RefreshData()
        End Sub

        Private Sub btnKasir_Click(sender As Object, e As EventArgs) Handles btnKasir.Click
            If Not SessionInfo.BolehAkses("Kasir") Then Return
            Dim isNew As Boolean = (_frmKasir Is Nothing OrElse _frmKasir.IsDisposed)
            If isNew Then _frmKasir = New FrmKasir()
            SetActiveMenu(btnKasir)
            OpenChild(_frmKasir, "Kasir")
            If Not isNew Then _frmKasir.RefreshData()
        End Sub

        Private Sub btnPetugas_Click(sender As Object, e As EventArgs) Handles btnPetugas.Click
            If Not SessionInfo.BolehAkses("Petugas") Then Return
            Dim isNew As Boolean = (_frmPetugas Is Nothing OrElse _frmPetugas.IsDisposed)
            If isNew Then _frmPetugas = New FrmPetugas()
            SetActiveMenu(btnPetugas)
            OpenChild(_frmPetugas, "Manajemen Petugas")
            If Not isNew Then _frmPetugas.RefreshData()
        End Sub

        Private Sub btnGantiPassword_Click(sender As Object, e As EventArgs) Handles btnGantiPassword.Click
            If Not SessionInfo.BolehAkses("GantiPassword") Then Return
            Using dlg As New FrmGantiPassword()
                dlg.ShowDialog(Me)
            End Using
        End Sub

        Private Sub btnBackupDb_Click(sender As Object, e As EventArgs) Handles btnBackupDb.Click
            If Not SessionInfo.BolehAkses("BackupDb") Then Return
            dlgBackupDb.FileName = $"medika_backup_{DateTime.Now.ToString("yyyyMMdd_HHmm", Globalization.CultureInfo.InvariantCulture)}.db"
            If dlgBackupDb.ShowDialog(Me) <> DialogResult.OK Then Return

            Try
                Db.BackupDatabase(dlgBackupDb.FileName)
                MessageBox.Show($"Backup database berhasil disimpan ke:{Environment.NewLine}{dlgBackupDb.FileName}", "Backup Database", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmMain.btnBackupDb_Click", ex)
                MessageBox.Show("Backup database gagal: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnRestoreDb_Click(sender As Object, e As EventArgs) Handles btnRestoreDb.Click
            If Not SessionInfo.BolehAkses("RestoreDb") Then Return
            If MessageBox.Show("Restore database akan menimpa seluruh data yang ada saat ini dengan file backup yang dipilih. Lanjutkan?", "Konfirmasi Restore Database", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            If dlgRestoreDb.ShowDialog(Me) <> DialogResult.OK Then Return

            Try
                Db.RestoreDatabase(dlgRestoreDb.FileName)
                AppEvents.RaiseDataChanged()
                ShowDashboard()
                MessageBox.Show("Restore database berhasil. Seluruh data telah dimuat ulang.", "Restore Database", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmMain.btnRestoreDb_Click", ex)
                MessageBox.Show("Restore database gagal: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub OpenChild(child As Form, title As String)
            pnlContent.SuspendLayout()
            Try
                pnlDashboard.Visible = False
                For Each control As Control In pnlContent.Controls
                    If TypeOf control Is Form Then control.Visible = False
                Next
                If Not pnlContent.Controls.Contains(child) Then
                    child.TopLevel = False
                    child.FormBorderStyle = FormBorderStyle.None
                    child.Dock = DockStyle.Fill
                    pnlContent.Controls.Add(child)
                End If
                child.Visible = True
                child.BringToFront()
            Finally
                pnlContent.ResumeLayout(True)
            End Try
            lblJudulHalaman.Text = title
            Text = $"Medika — {title}"
        End Sub

        Private Sub ShowDashboard()
            pnlContent.SuspendLayout()
            Try
                For Each control As Control In pnlContent.Controls
                    If TypeOf control Is Form Then control.Visible = False
                Next
                pnlDashboard.Visible = True
                pnlDashboard.BringToFront()
            Finally
                pnlContent.ResumeLayout(True)
            End Try
            SetActiveMenu(btnDashboard)
            lblJudulHalaman.Text = "Dashboard"
            Text = "Medika — Dashboard"
            RefreshDashboard()
        End Sub

        Public Sub RefreshDashboard()
            Try
                Dim today As String = Date.Today.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                lblTotalPasien.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_pasien;"))
                lblAntreanAktif.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE tgl_antrean = @tanggal AND status_antrean IN ('Menunggu','Diperiksa');",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}}))
                lblKunjunganSelesai.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE tgl_antrean = @tanggal AND status_antrean = 'Selesai';",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}}))
                lblResepMenunggu.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_resep WHERE tgl_resep = @tanggal AND status_resep = 'Menunggu';",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}}))
                lblStokMenipis.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_obat WHERE stok <= stok_minimum;"))

                Dim idCulture As Globalization.CultureInfo = Globalization.CultureInfo.GetCultureInfo("id-ID")
                Dim pendapatanLunas As Decimal = Convert.ToDecimal(Db.ExecuteScalar(
                    "SELECT COALESCE(SUM(total_bayar), 0) FROM tb_pembayaran WHERE tgl_bayar = @tanggal AND status_bayar = 'Lunas';",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}}), Globalization.CultureInfo.InvariantCulture)
                lblPendapatanHariIni.Text = pendapatanLunas.ToString("C0", idCulture)

                RefreshOperationalSummary()
                lblSapaan.Text = $"Selamat bertugas, {SessionInfo.NamaPetugas}"
                Dim antreanAktifTable As DataTable = Db.GetTable("SELECT a.no_antrean, p.nama_pasien, a.poli_tujuan, a.status_antrean FROM tb_antrean a INNER JOIN tb_pasien p ON p.id_pasien = a.id_pasien WHERE a.tgl_antrean = @tanggal AND a.status_antrean IN ('Menunggu','Diperiksa') ORDER BY a.poli_tujuan, a.no_antrean;",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}})
                dgvAntreanAktif.DataSource = antreanAktifTable
                pnlEmptyAntrean.Visible = antreanAktifTable.Rows.Count = 0
                dgvAntreanAktif.Visible = antreanAktifTable.Rows.Count > 0
            Catch ex As Exception
                AppLogger.LogError("FrmMain.RefreshDashboard", ex)
                MessageBox.Show("Data dashboard tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RefreshOperationalSummary()
            Dim rooms As DataTable = Db.GetTable(
                "SELECT k.kode_kamar, k.nama_kamar, k.kapasitas_bed, " &
                "(SELECT COUNT(*) FROM tb_rawat_inap ri WHERE ri.id_kamar = k.id_kamar AND ri.status_inap = 'Dirawat') AS terisi " &
                "FROM tb_kamar k WHERE k.aktif = 1 ORDER BY k.kode_kamar;")

            Dim totalTerisi As Integer = 0
            Dim totalKapasitas As Integer = 0
            Dim rowWidth As Integer = Math.Max(220, flpBedList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6)

            flpBedList.SuspendLayout()
            Try
                While flpBedList.Controls.Count > 0
                    flpBedList.Controls(0).Dispose()
                End While

                For Each row As DataRow In rooms.Rows
                    Dim terisi As Integer = Convert.ToInt32(row("terisi"))
                    Dim kapasitas As Integer = Convert.ToInt32(row("kapasitas_bed"))
                    totalTerisi += terisi
                    totalKapasitas += kapasitas
                    flpBedList.Controls.Add(New BedOccupancyRow(
                        Convert.ToString(row("kode_kamar")),
                        Convert.ToString(row("nama_kamar")),
                        terisi,
                        kapasitas,
                        rowWidth))
                Next
            Finally
                flpBedList.ResumeLayout()
            End Try

            lblRingkasanBed.Text = $"{totalTerisi} / {totalKapasitas} Bed Terisi"
            lblValLabAktif.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_order_lab WHERE status_lab IN ('Menunggu','Diproses');"))
            lblValPasienDirawat.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_rawat_inap WHERE status_inap = 'Dirawat';"))
            lblValTagihanBelum.Text = Convert.ToString(Db.ExecuteScalar(
                "SELECT COUNT(*) FROM tb_kunjungan k WHERE NOT EXISTS (SELECT 1 FROM tb_pembayaran b WHERE b.id_kunjungan = k.id_kunjungan AND b.status_bayar = 'Lunas');"))
        End Sub

        Private Sub flpBedList_SizeChanged(sender As Object, e As EventArgs) Handles flpBedList.SizeChanged
            If Not IsHandleCreated OrElse flpBedList.Controls.Count = 0 Then Return
            Dim rowWidth As Integer = Math.Max(220, flpBedList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6)
            flpBedList.SuspendLayout()
            Try
                For Each ctrl As Control In flpBedList.Controls
                    If ctrl.Width <> rowWidth Then ctrl.Width = rowWidth
                Next
            Finally
                flpBedList.ResumeLayout()
            End Try
        End Sub

        Private Sub AppEvents_DataChanged()
            ApplyRoleAccess()
            If pnlDashboard.Visible Then RefreshDashboard()
        End Sub

        Private Sub dgvAntreanAktif_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvAntreanAktif.CellFormatting
            Theme.FormatStatusCell(dgvAntreanAktif, colStatus.Name, e)
        End Sub

        Private Sub ResetChildForms()
            FrmDisplayAntrean.CloseDisplay()
            Dim childForms As Form() = {_frmPasien, _frmAntrean, _frmKunjungan, _frmDokter, _frmLab, _frmRawatInap, _frmObat, _frmApotek, _frmKasir, _frmPetugas}
            For Each frm As Form In childForms
                If frm IsNot Nothing Then
                    If pnlContent.Controls.Contains(frm) Then
                        pnlContent.Controls.Remove(frm)
                    End If
                    If Not frm.IsDisposed Then
                        frm.Dispose()
                    End If
                End If
            Next
            _frmPasien = Nothing
            _frmAntrean = Nothing
            _frmKunjungan = Nothing
            _frmDokter = Nothing
            _frmLab = Nothing
            _frmRawatInap = Nothing
            _frmObat = Nothing
            _frmApotek = Nothing
            _frmKasir = Nothing
            _frmPetugas = Nothing
        End Sub

        Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            If MessageBox.Show("Keluar dari sesi saat ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            ResetChildForms()
            Hide()
            Using login As New FrmLogin()
                If login.ShowDialog() = DialogResult.OK Then
                    ApplyRoleAccess()
                    ShowDashboard()
                    Show()
                Else
                    Close()
                End If
            End Using
        End Sub
    End Class
End Namespace
