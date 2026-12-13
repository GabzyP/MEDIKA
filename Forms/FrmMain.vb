Imports Guna.UI2.WinForms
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

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon
            BackColor = Theme.WarnaLatar
            pnlContent.BackColor = Theme.WarnaLatar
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
            picLogo.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hospital, Theme.WarnaAksenHijau, 26)
            lblAppName.Font = Theme.FontJudul
            lblAppName.ForeColor = Color.White

            btnDashboard.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Dashboard, Color.White, 18)
            btnPasien.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Pasien, Color.White, 18)
            btnAntrean.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Antrean, Color.White, 18)
            btnKunjungan.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Kunjungan, Color.White, 18)
            btnDokter.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Dokter, Color.White, 18)
            btnLab.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Laboratorium, Color.White, 18)
            btnRawatInap.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.RawatInap, Color.White, 18)
            btnObat.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Obat, Color.White, 18)
            btnApotek.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Apotek, Color.White, 18)
            btnKasir.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Kasir, Color.White, 18)
            btnPetugas.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Petugas, Color.White, 18)

            Theme.StyleSidebarButton(btnBackupDb, False)
            btnBackupDb.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Backup, Color.White, 17)
            Theme.StyleSidebarButton(btnRestoreDb, False)
            btnRestoreDb.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Restore, Color.White, 17)

            Theme.StyleSidebarButton(btnGantiPassword, False)
            btnGantiPassword.FillColor = Theme.WarnaUtamaHover
            btnGantiPassword.HoverState.FillColor = Theme.WarnaAksenBiru
            btnGantiPassword.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.GantiPassword, Color.White, 16)

            Theme.StyleDangerButton(btnLogout)
            btnLogout.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Logout, Color.White, 18)
            btnLogout.ImageAlign = HorizontalAlignment.Left
            btnLogout.ImageSize = New Size(18, 18)
            btnLogout.ImageOffset = New Point(6, 0)
            btnLogout.TextAlign = HorizontalAlignment.Left
            btnLogout.TextOffset = New Point(10, 0)

            pnlHeader.BackColor = Theme.WarnaPermukaan
            lblJudulHalaman.Font = Theme.FontJudul
            lblJudulHalaman.ForeColor = Theme.WarnaUtama
            Theme.StyleSecondaryButton(btnLayarAntrean)
            btnLayarAntrean.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.LayarAntrean, Theme.WarnaUtama, 16)
            btnLayarAntrean.ImageOffset = New Point(-4, 0)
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

            lblJudulAntrean.Font = Theme.FontSubJudul
            lblJudulAntrean.ForeColor = Theme.WarnaUtama
            Theme.StyleCard(pnlGridAntrean)
            Theme.StyleGrid(dgvAntreanAktif)
            pnlEmptyAntrean.BackColor = Theme.WarnaPermukaan
            lblEmptyAntrean.Font = Theme.FontBiasa
            lblEmptyAntrean.ForeColor = Theme.WarnaTeksRedup
            Dim emptyImg As Image = IconHelper.LoadAssetImage("empty_state.png")
            picEmptyAntrean.Image = If(emptyImg, IconHelper.GetIconBitmap(IconHelper.AppIcon.Antrean, Theme.WarnaAksenHijau, 48))

            SetActiveMenu(btnDashboard)
        End Sub

        Private Sub SetActiveMenu(activeBtn As Guna2Button)
            Dim menuButtons As Guna2Button() = {btnDashboard, btnPasien, btnAntrean, btnKunjungan, btnDokter, btnLab, btnRawatInap, btnObat, btnApotek, btnKasir, btnPetugas}
            For Each btn As Guna2Button In menuButtons
                Theme.StyleSidebarButton(btn, btn Is activeBtn)
            Next
        End Sub

        Private Sub ApplyRoleAccess()
            btnDashboard.Visible = SessionInfo.BolehAkses("Dashboard")
            btnPasien.Visible = SessionInfo.BolehAkses("Pasien")
            btnAntrean.Visible = SessionInfo.BolehAkses("Antrean")
            btnKunjungan.Visible = SessionInfo.BolehAkses("Kunjungan")
            btnDokter.Visible = SessionInfo.BolehAkses("Dokter")
            btnLab.Visible = SessionInfo.BolehAkses("Laboratorium")
            btnRawatInap.Visible = SessionInfo.BolehAkses("RawatInap")
            btnObat.Visible = SessionInfo.BolehAkses("Obat")
            btnApotek.Visible = SessionInfo.BolehAkses("Apotek")
            btnKasir.Visible = SessionInfo.BolehAkses("Kasir")
            btnPetugas.Visible = SessionInfo.BolehAkses("Petugas")
            btnPetugas.Enabled = btnPetugas.Visible
            btnBackupDb.Visible = SessionInfo.BolehAkses("BackupDb")
            btnRestoreDb.Visible = SessionInfo.BolehAkses("RestoreDb")
            btnGantiPassword.Visible = SessionInfo.BolehAkses("GantiPassword")
            btnLayarAntrean.Visible = SessionInfo.BolehAkses("DisplayAntrean")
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
            If _frmPasien Is Nothing OrElse _frmPasien.IsDisposed Then _frmPasien = New FrmPasien()
            SetActiveMenu(btnPasien)
            OpenChild(_frmPasien, "Data Pasien")
            _frmPasien.RefreshData()
        End Sub

        Private Sub btnAntrean_Click(sender As Object, e As EventArgs) Handles btnAntrean.Click
            If Not SessionInfo.BolehAkses("Antrean") Then Return
            If _frmAntrean Is Nothing OrElse _frmAntrean.IsDisposed Then _frmAntrean = New FrmAntrean()
            SetActiveMenu(btnAntrean)
            OpenChild(_frmAntrean, "Antrean Pasien")
            _frmAntrean.RefreshData()
        End Sub

        Private Sub btnKunjungan_Click(sender As Object, e As EventArgs) Handles btnKunjungan.Click
            If Not SessionInfo.BolehAkses("Kunjungan") Then Return
            If _frmKunjungan Is Nothing OrElse _frmKunjungan.IsDisposed Then _frmKunjungan = New FrmKunjungan()
            SetActiveMenu(btnKunjungan)
            OpenChild(_frmKunjungan, "Data Kunjungan")
            _frmKunjungan.RefreshData()
        End Sub

        Private Sub btnDokter_Click(sender As Object, e As EventArgs) Handles btnDokter.Click
            If Not SessionInfo.BolehAkses("Dokter") Then Return
            If _frmDokter Is Nothing OrElse _frmDokter.IsDisposed Then _frmDokter = New FrmDokter()
            SetActiveMenu(btnDokter)
            OpenChild(_frmDokter, "Data Dokter")
            _frmDokter.RefreshData()
        End Sub

        Private Sub btnLab_Click(sender As Object, e As EventArgs) Handles btnLab.Click
            If Not SessionInfo.BolehAkses("Laboratorium") Then Return
            If _frmLab Is Nothing OrElse _frmLab.IsDisposed Then _frmLab = New FrmLab()
            SetActiveMenu(btnLab)
            OpenChild(_frmLab, "Laboratorium")
            _frmLab.RefreshData()
        End Sub

        Private Sub btnRawatInap_Click(sender As Object, e As EventArgs) Handles btnRawatInap.Click
            If Not SessionInfo.BolehAkses("RawatInap") Then Return
            If _frmRawatInap Is Nothing OrElse _frmRawatInap.IsDisposed Then _frmRawatInap = New FrmRawatInap()
            SetActiveMenu(btnRawatInap)
            OpenChild(_frmRawatInap, "Rawat Inap")
            _frmRawatInap.RefreshData()
        End Sub

        Private Sub btnObat_Click(sender As Object, e As EventArgs) Handles btnObat.Click
            If Not SessionInfo.BolehAkses("Obat") Then Return
            If _frmObat Is Nothing OrElse _frmObat.IsDisposed Then _frmObat = New FrmObat()
            SetActiveMenu(btnObat)
            OpenChild(_frmObat, "Data Obat")
            _frmObat.RefreshData()
        End Sub

        Private Sub btnApotek_Click(sender As Object, e As EventArgs) Handles btnApotek.Click
            If Not SessionInfo.BolehAkses("Apotek") Then Return
            If _frmApotek Is Nothing OrElse _frmApotek.IsDisposed Then _frmApotek = New FrmApotek()
            SetActiveMenu(btnApotek)
            OpenChild(_frmApotek, "Apotek")
            _frmApotek.RefreshData()
        End Sub

        Private Sub btnKasir_Click(sender As Object, e As EventArgs) Handles btnKasir.Click
            If Not SessionInfo.BolehAkses("Kasir") Then Return
            If _frmKasir Is Nothing OrElse _frmKasir.IsDisposed Then _frmKasir = New FrmKasir()
            SetActiveMenu(btnKasir)
            OpenChild(_frmKasir, "Kasir")
            _frmKasir.RefreshData()
        End Sub

        Private Sub btnPetugas_Click(sender As Object, e As EventArgs) Handles btnPetugas.Click
            If Not SessionInfo.BolehAkses("Petugas") Then Return
            If _frmPetugas Is Nothing OrElse _frmPetugas.IsDisposed Then _frmPetugas = New FrmPetugas()
            SetActiveMenu(btnPetugas)
            OpenChild(_frmPetugas, "Manajemen Petugas")
            _frmPetugas.RefreshData()
        End Sub

        Private Sub btnGantiPassword_Click(sender As Object, e As EventArgs) Handles btnGantiPassword.Click
            If Not SessionInfo.BolehAkses("GantiPassword") Then Return
            Using dlg As New FrmGantiPassword()
                dlg.ShowDialog(Me)
            End Using
        End Sub

        Private Sub btnLayarAntrean_Click(sender As Object, e As EventArgs) Handles btnLayarAntrean.Click
            If Not SessionInfo.BolehAkses("DisplayAntrean") Then Return
            FrmDisplayAntrean.ShowDisplay()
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
            lblJudulHalaman.Text = title
            Text = $"Medika — {title}"
        End Sub

        Private Sub ShowDashboard()
            For Each control As Control In pnlContent.Controls
                If TypeOf control Is Form Then control.Visible = False
            Next
            pnlDashboard.Visible = True
            pnlDashboard.BringToFront()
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

                Dim startDate As Date = Date.Today.AddDays(-6)
                Dim chartRows As DataTable = Db.GetTable("SELECT tgl_kunjungan, COUNT(*) AS jumlah FROM tb_kunjungan WHERE tgl_kunjungan BETWEEN @dari AND @sampai GROUP BY tgl_kunjungan;",
                    New Dictionary(Of String, Object) From {
                        {"@dari", startDate.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)},
                        {"@sampai", today}
                    })
                Dim countsByDate As New Dictionary(Of String, Integer)()
                For Each r As DataRow In chartRows.Rows
                    countsByDate(Convert.ToString(r("tgl_kunjungan"))) = Convert.ToInt32(r("jumlah"))
                Next
                Dim series As New List(Of KeyValuePair(Of String, Integer))()
                For offset As Integer = 0 To 6
                    Dim d As Date = startDate.AddDays(offset)
                    Dim iso As String = d.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                    Dim count As Integer = If(countsByDate.ContainsKey(iso), countsByDate(iso), 0)
                    series.Add(New KeyValuePair(Of String, Integer)(d.ToString("dd/MM", idCulture), count))
                Next
                grafikKunjungan.SetData(series)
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
