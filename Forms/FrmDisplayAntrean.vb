Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmDisplayAntrean
        Private Shared _instance As FrmDisplayAntrean

        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private _isFullscreen As Boolean
        Private _prevBorderStyle As FormBorderStyle = FormBorderStyle.Sizable
        Private _prevWindowState As FormWindowState = FormWindowState.Normal
        Private _prevBounds As Rectangle

        Public Shared Sub ShowDisplay()
            If _instance Is Nothing OrElse _instance.IsDisposed Then
                _instance = New FrmDisplayAntrean()
                _instance.Show()
            Else
                If _instance.WindowState = FormWindowState.Minimized Then
                    _instance.WindowState = FormWindowState.Normal
                End If
                _instance.BringToFront()
                _instance.Focus()
                _instance.RefreshDisplay()
            End If
        End Sub

        Public Shared Sub CloseDisplay()
            If _instance IsNot Nothing AndAlso Not _instance.IsDisposed Then
                _instance.Close()
            End If
            _instance = Nothing
        End Sub

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon

            BackColor = Theme.WarnaLatar
            tlpRoot.BackColor = Theme.WarnaLatar
            pnlBannerWrap.BackColor = Theme.WarnaLatar
            tlpPoli.BackColor = Theme.WarnaLatar

            pnlHeader.BackColor = Theme.WarnaUtama
            Dim displayBannerImg As Image = IconHelper.LoadAssetImage("display_banner.png")
            If displayBannerImg IsNot Nothing Then
                pnlHeader.BackgroundImage = displayBannerImg
                pnlHeader.BackgroundImageLayout = ImageLayout.Stretch
            End If

            picLogo.BackColor = Color.Transparent
            picLogo.SizeMode = PictureBoxSizeMode.Zoom
            Dim logoImg As Image = IconHelper.LoadAssetImage("logo_medika.png")
            picLogo.Image = If(logoImg, IconHelper.GetIconBitmap(IconHelper.AppIcon.Hospital, Theme.WarnaAksenHijau, 32))
            lblJudul.BackColor = Color.Transparent
            lblJudul.Font = Theme.FontDisplayJudul
            lblJudul.ForeColor = Color.White
            lblJam.BackColor = Color.Transparent
            lblJam.Font = Theme.FontDisplayJam
            lblJam.ForeColor = Theme.WarnaAksenHijau

            Theme.StyleAccentButton(btnFullscreen)
            btnFullscreen.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Fullscreen, Color.White, 15)
            btnFullscreen.ImageOffset = New Point(-4, 0)

            pnlBanner.FillColor = Theme.WarnaUtama
            pnlBanner.BorderColor = Theme.WarnaAksenBiru
            pnlBanner.BorderThickness = 2
            pnlBanner.CornerRadius = Theme.RadiusBesar
            pnlBanner.AccentColor = Theme.WarnaAksenHijau

            lblBannerCaption.Font = Theme.FontSubJudul
            lblBannerCaption.ForeColor = Theme.WarnaAksenHijau
            lblBannerNomor.Font = Theme.FontDisplayNomorBesar
            lblBannerNomor.ForeColor = Color.White
            lblBannerPasien.Font = Theme.FontDisplayJudul
            lblBannerPasien.ForeColor = Color.White
            lblBannerDetail.Font = Theme.FontDisplaySub
            lblBannerDetail.ForeColor = Theme.WarnaAksenHijau
        End Sub

        Private Sub FrmDisplayAntrean_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AddHandler AppEvents.DataChanged, AddressOf OnAppDataChanged
            UpdateClock()
            RefreshDisplay()
            tmrJam.Start()
            tmrRefresh.Start()
        End Sub

        Private Sub FrmDisplayAntrean_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            RemoveHandler AppEvents.DataChanged, AddressOf OnAppDataChanged
            tmrJam.Stop()
            tmrRefresh.Stop()
            Dim oldHeaderBg As Image = pnlHeader.BackgroundImage
            pnlHeader.BackgroundImage = Nothing
            If oldHeaderBg IsNot Nothing Then oldHeaderBg.Dispose()
            Dim oldLogo As Image = picLogo.Image
            picLogo.Image = Nothing
            If oldLogo IsNot Nothing Then oldLogo.Dispose()
            If Object.ReferenceEquals(_instance, Me) Then _instance = Nothing
        End Sub

        Private Sub OnAppDataChanged()
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(New Action(AddressOf RefreshDisplay))
            Else
                RefreshDisplay()
            End If
        End Sub

        Private Sub UpdateClock()
            lblJam.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  |  HH:mm:ss", _idCulture)
        End Sub

        Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
            UpdateClock()
        End Sub

        Private Sub tmrRefresh_Tick(sender As Object, e As EventArgs) Handles tmrRefresh.Tick
            RefreshDisplay()
        End Sub

        Public Sub RefreshDisplay()
            Try
                Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim activeRows As DataTable = Db.GetTable(
                    "SELECT a.id_antrean, a.poli_tujuan, a.no_antrean, p.nama_pasien, COALESCE(d.nama_dokter, '') AS nama_dokter " &
                    "FROM tb_antrean a " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = a.id_pasien " &
                    "LEFT JOIN tb_dokter d ON d.id_dokter = a.id_dokter " &
                    "WHERE a.tgl_antrean = @tgl AND a.status_antrean = 'Diperiksa' " &
                    "ORDER BY a.id_antrean DESC;",
                    New Dictionary(Of String, Object) From {{"@tgl", todayIso}})

                Dim waitingRows As DataTable = Db.GetTable(
                    "SELECT poli_tujuan, COUNT(*) AS jumlah " &
                    "FROM tb_antrean " &
                    "WHERE tgl_antrean = @tgl AND status_antrean = 'Menunggu' " &
                    "GROUP BY poli_tujuan;",
                    New Dictionary(Of String, Object) From {{"@tgl", todayIso}})

                Dim activeByPoli As New Dictionary(Of String, (NoAntrean As String, NamaPasien As String, NamaDokter As String))(StringComparer.OrdinalIgnoreCase)
                For Each row As DataRow In activeRows.Rows
                    Dim poli As String = Convert.ToString(row("poli_tujuan"))
                    If Not activeByPoli.ContainsKey(poli) Then
                        activeByPoli(poli) = (
                            Convert.ToString(row("no_antrean")),
                            Convert.ToString(row("nama_pasien")),
                            Convert.ToString(row("nama_dokter")))
                    End If
                Next

                Dim waitingByPoli As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
                For Each row As DataRow In waitingRows.Rows
                    waitingByPoli(Convert.ToString(row("poli_tujuan"))) = Convert.ToInt32(row("jumlah"))
                Next

                ' Banner Panggilan Utama
                If activeRows.Rows.Count > 0 Then
                    Dim latest As DataRow = activeRows.Rows(0)
                    Dim noAntrean As String = Convert.ToString(latest("no_antrean"))
                    Dim namaPasien As String = Convert.ToString(latest("nama_pasien"))
                    Dim poli As String = Convert.ToString(latest("poli_tujuan"))
                    Dim dokter As String = Convert.ToString(latest("nama_dokter"))

                    lblBannerNomor.Text = noAntrean
                    lblBannerPasien.Text = namaPasien
                    lblBannerDetail.Text = If(String.IsNullOrWhiteSpace(dokter),
                        $"Poli {poli}",
                        $"Poli {poli}  ·  {dokter}")
                Else
                    lblBannerNomor.Text = "-"
                    lblBannerPasien.Text = "Menunggu panggilan berikutnya"
                    lblBannerDetail.Text = "Silakan menunggu nomor antrean Anda dipanggil"
                End If

                ' Render ulang 6 kartu poli secara aman
                RenderPoliCards(activeByPoli, waitingByPoli)
            Catch ex As Exception
                AppLogger.LogError("FrmDisplayAntrean.RefreshDisplay", ex)
            End Try
        End Sub

        Private Sub RenderPoliCards(
            activeByPoli As Dictionary(Of String, (NoAntrean As String, NamaPasien As String, NamaDokter As String)),
            waitingByPoli As Dictionary(Of String, Integer))

            tlpPoli.SuspendLayout()
            Try
                While tlpPoli.Controls.Count > 0
                    tlpPoli.Controls(0).Dispose()
                End While

                Dim polis As String() = PoliHelper.GetAllPoli()
                For i As Integer = 0 To polis.Length - 1
                    Dim poli As String = polis(i)
                    Dim hasActive As Boolean = activeByPoli.ContainsKey(poli)
                    Dim waitingCount As Integer = If(waitingByPoli.ContainsKey(poli), waitingByPoli(poli), 0)
                    Dim badgeBack As Color = Theme.PoliBackColor(poli)
                    Dim badgeFore As Color = Theme.PoliForeColor(poli)

                    Dim card As New RoundedPanel() With {
                        .Dock = DockStyle.Fill,
                        .Margin = New Padding(8),
                        .Padding = New Padding(16, 12, 16, 12),
                        .CornerRadius = Theme.RadiusBesar,
                        .FillColor = Theme.WarnaPermukaan,
                        .BorderColor = If(hasActive, badgeFore, Theme.WarnaGaris),
                        .BorderThickness = If(hasActive, 2, 1),
                        .AccentColor = badgeFore,
                        .AccentWidth = 6
                    }

                    Dim cardLayout As New TableLayoutPanel() With {
                        .BackColor = Color.Transparent,
                        .ColumnCount = 1,
                        .RowCount = 4,
                        .Dock = DockStyle.Fill,
                        .Margin = New Padding(0)
                    }
                    cardLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
                    cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 32.0F))
                    cardLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
                    cardLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))
                    cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26.0F))

                    Dim lblPoliBadge As New Label() With {
                        .AutoSize = False,
                        .Dock = DockStyle.Fill,
                        .Text = $"  {poli}",
                        .Font = Theme.FontBiasaBold,
                        .BackColor = badgeBack,
                        .ForeColor = badgeFore,
                        .TextAlign = ContentAlignment.MiddleLeft
                    }

                    Dim lblNomor As New Label() With {
                        .AutoSize = False,
                        .Dock = DockStyle.Fill,
                        .BackColor = Color.Transparent,
                        .Text = If(hasActive, activeByPoli(poli).NoAntrean, "-"),
                        .Font = Theme.FontDisplayNomorKartu,
                        .ForeColor = If(hasActive, Theme.WarnaUtama, Theme.WarnaTeksRedup),
                        .TextAlign = ContentAlignment.MiddleCenter
                    }

                    Dim lblPasien As New Label() With {
                        .AutoSize = False,
                        .Dock = DockStyle.Fill,
                        .BackColor = Color.Transparent,
                        .Text = If(hasActive, activeByPoli(poli).NamaPasien, "Kosong"),
                        .Font = Theme.FontSubJudul,
                        .ForeColor = If(hasActive, Theme.WarnaTeks, Theme.WarnaTeksRedup),
                        .TextAlign = ContentAlignment.TopCenter
                    }

                    Dim lblMenunggu As New Label() With {
                        .AutoSize = False,
                        .Dock = DockStyle.Fill,
                        .BackColor = Color.Transparent,
                        .Text = $"Menunggu: {waitingCount}",
                        .Font = Theme.FontBiasaBold,
                        .ForeColor = If(waitingCount > 0, Theme.WarnaPeringatan, Theme.WarnaTeksRedup),
                        .TextAlign = ContentAlignment.MiddleCenter
                    }

                    cardLayout.Controls.Add(lblPoliBadge, 0, 0)
                    cardLayout.Controls.Add(lblNomor, 0, 1)
                    cardLayout.Controls.Add(lblPasien, 0, 2)
                    cardLayout.Controls.Add(lblMenunggu, 0, 3)
                    card.Controls.Add(cardLayout)

                    Dim col As Integer = i Mod 3
                    Dim row As Integer = i \ 3
                    tlpPoli.Controls.Add(card, col, row)
                Next
            Finally
                tlpPoli.ResumeLayout()
            End Try
        End Sub

        Private Sub ToggleFullscreen()
            If Not _isFullscreen Then
                _prevBorderStyle = FormBorderStyle
                _prevWindowState = WindowState
                _prevBounds = Bounds
                FormBorderStyle = FormBorderStyle.None
                WindowState = FormWindowState.Maximized
                _isFullscreen = True
                btnFullscreen.Text = "Keluar Penuh (Esc)"
            Else
                FormBorderStyle = _prevBorderStyle
                WindowState = _prevWindowState
                If _prevWindowState = FormWindowState.Normal Then
                    Bounds = _prevBounds
                End If
                _isFullscreen = False
                btnFullscreen.Text = "Layar Penuh (F11)"
            End If
        End Sub

        Private Sub btnFullscreen_Click(sender As Object, e As EventArgs) Handles btnFullscreen.Click
            ToggleFullscreen()
        End Sub

        Private Sub FrmDisplayAntrean_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
            If e.KeyCode = Keys.F11 Then
                ToggleFullscreen()
                e.Handled = True
            ElseIf e.KeyCode = Keys.Escape AndAlso _isFullscreen Then
                ToggleFullscreen()
                e.Handled = True
            End If
        End Sub
    End Class
End Namespace
