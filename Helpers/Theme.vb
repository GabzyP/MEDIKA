Imports System.Drawing
Imports System.Windows.Forms
Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Helpers
    Public Module Theme
        ' Palet utama Medika RS (Biru Tua + Hijau Muda)
        Public ReadOnly WarnaUtama As Color = Color.FromArgb(14, 58, 93)         ' #0E3A5D
        Public ReadOnly WarnaUtamaHover As Color = Color.FromArgb(20, 80, 127)   ' #14507F
        Public ReadOnly WarnaAksenBiru As Color = Color.FromArgb(29, 111, 184)   ' #1D6FB8
        Public ReadOnly WarnaAksenBiruHover As Color = Color.FromArgb(23, 92, 154)
        Public ReadOnly WarnaAksenHijau As Color = Color.FromArgb(169, 229, 187) ' #A9E5BB
        Public ReadOnly WarnaHijauAksi As Color = Color.FromArgb(47, 168, 79)    ' #2FA84F
        Public ReadOnly WarnaHijauAksiHover As Color = Color.FromArgb(38, 141, 65)
        Public ReadOnly WarnaLatar As Color = Color.FromArgb(242, 247, 243)      ' #F2F7F3
        Public ReadOnly WarnaPermukaan As Color = Color.White                    ' #FFFFFF
        Public ReadOnly WarnaPanelLembut As Color = Color.FromArgb(228, 244, 233) ' #E4F4E9
        Public ReadOnly WarnaGaris As Color = Color.FromArgb(213, 229, 218)      ' #D5E5DA
        Public ReadOnly WarnaTeks As Color = Color.FromArgb(19, 46, 66)          ' #132E42
        Public ReadOnly WarnaTeksRedup As Color = Color.FromArgb(90, 113, 128)   ' #5A7180
        Public ReadOnly WarnaTeksSidebarRedup As Color = Color.FromArgb(148, 179, 205) ' #94B3CD
        Public ReadOnly WarnaBahaya As Color = Color.FromArgb(192, 57, 43)       ' #C0392B
        Public ReadOnly WarnaBahayaHover As Color = Color.FromArgb(165, 46, 34)
        Public ReadOnly WarnaPeringatan As Color = Color.FromArgb(200, 116, 30)  ' #C8741E

        ' Warna lembut status & seleksi grid
        Public ReadOnly WarnaSeleksiGrid As Color = Color.FromArgb(207, 232, 245)    ' #CFE8F5
        Public ReadOnly WarnaStatusMenungguLatar As Color = Color.FromArgb(255, 243, 223) ' #FFF3DF
        Public ReadOnly WarnaStatusBiruLatar As Color = Color.FromArgb(227, 236, 253)     ' #E3ECFD
        Public ReadOnly WarnaStatusSelesaiLatar As Color = WarnaPanelLembut               ' #E4F4E9
        Public ReadOnly WarnaStatusBatalLatar As Color = Color.FromArgb(253, 236, 236)    ' #FDECEC
        Public ReadOnly WarnaStatusAbuLatar As Color = Color.FromArgb(234, 239, 242)      ' #EAEFF2

        ' Skala radius & spasi
        Public Const RadiusKecil As Integer = 6
        Public Const RadiusSedang As Integer = 8
        Public Const RadiusBesar As Integer = 12
        Public Const TinggiTombol As Integer = 36

        ' Hierarki font (Segoe UI)
        Public ReadOnly FontBrand As New Font("Segoe UI", 22.0F, FontStyle.Bold)
        Public ReadOnly FontJudul As New Font("Segoe UI", 16.0F, FontStyle.Bold)
        Public ReadOnly FontSubJudul As New Font("Segoe UI", 12.0F, FontStyle.Bold)
        Public ReadOnly FontBiasa As New Font("Segoe UI", 10.0F, FontStyle.Regular)
        Public ReadOnly FontBiasaBold As New Font("Segoe UI", 10.0F, FontStyle.Bold)
        Public ReadOnly FontKecil As New Font("Segoe UI", 9.0F, FontStyle.Regular)
        Public ReadOnly FontKecilBold As New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Public ReadOnly FontAngkaKpi As New Font("Segoe UI", 24.0F, FontStyle.Bold)
        Public ReadOnly FontAngkaKpiSedang As New Font("Segoe UI", 18.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayJudul As New Font("Segoe UI", 20.0F, FontStyle.Bold)
        Public ReadOnly FontDisplaySub As New Font("Segoe UI", 14.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayJam As New Font("Segoe UI", 13.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayNomorBesar As New Font("Segoe UI", 48.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayNomorKartu As New Font("Segoe UI", 28.0F, FontStyle.Bold)

        Public Sub StylePrimaryButton(btn As Button)
            If btn Is Nothing Then Return
            ConfigureBaseStandardButton(btn, WarnaUtama, Color.White, WarnaUtamaHover)
        End Sub

        Public Sub StylePrimaryButton(btn As Guna2Button)
            If btn Is Nothing Then Return
            ConfigureBaseGunaButton(btn, WarnaUtama, Color.White, WarnaUtamaHover, 0, Color.Transparent)
        End Sub

        Public Sub StyleSecondaryButton(btn As Button)
            If btn Is Nothing Then Return
            ConfigureBaseStandardButton(btn, WarnaPermukaan, WarnaUtama, WarnaPanelLembut)
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = WarnaUtama
        End Sub

        Public Sub StyleSecondaryButton(btn As Guna2Button)
            If btn Is Nothing Then Return
            ConfigureBaseGunaButton(btn, WarnaPermukaan, WarnaUtama, WarnaPanelLembut, 1, WarnaUtama)
        End Sub

        Public Sub StyleAccentButton(btn As Button)
            If btn Is Nothing Then Return
            ConfigureBaseStandardButton(btn, WarnaAksenBiru, Color.White, WarnaAksenBiruHover)
        End Sub

        Public Sub StyleAccentButton(btn As Guna2Button)
            If btn Is Nothing Then Return
            ConfigureBaseGunaButton(btn, WarnaAksenBiru, Color.White, WarnaAksenBiruHover, 0, Color.Transparent)
        End Sub

        Public Sub StyleSuccessButton(btn As Button)
            If btn Is Nothing Then Return
            ConfigureBaseStandardButton(btn, WarnaHijauAksi, Color.White, WarnaHijauAksiHover)
        End Sub

        Public Sub StyleSuccessButton(btn As Guna2Button)
            If btn Is Nothing Then Return
            ConfigureBaseGunaButton(btn, WarnaHijauAksi, Color.White, WarnaHijauAksiHover, 0, Color.Transparent)
        End Sub

        Public Sub StyleDangerButton(btn As Button)
            If btn Is Nothing Then Return
            ConfigureBaseStandardButton(btn, WarnaBahaya, Color.White, WarnaBahayaHover)
        End Sub

        Public Sub StyleDangerButton(btn As Guna2Button)
            If btn Is Nothing Then Return
            ConfigureBaseGunaButton(btn, WarnaBahaya, Color.White, WarnaBahayaHover, 0, Color.Transparent)
        End Sub

        Public Sub StyleSidebarButton(btn As Guna2Button, isActive As Boolean)
            If btn Is Nothing Then Return
            btn.BorderRadius = RadiusSedang
            btn.Font = FontBiasaBold
            btn.Cursor = Cursors.Hand
            btn.TextAlign = HorizontalAlignment.Left
            btn.ImageAlign = HorizontalAlignment.Left
            btn.ImageSize = New Size(18, 18)
            btn.ImageOffset = New Point(6, 0)
            btn.TextOffset = New Point(10, 0)
            btn.BorderThickness = 0

            If isActive Then
                btn.FillColor = WarnaAksenBiru
                btn.ForeColor = Color.White
                btn.HoverState.FillColor = WarnaAksenBiru
                btn.CustomBorderThickness = New Padding(4, 0, 0, 0)
                btn.CustomBorderColor = WarnaAksenHijau
            Else
                btn.FillColor = WarnaUtama
                btn.ForeColor = Color.White
                btn.HoverState.FillColor = WarnaUtamaHover
                btn.CustomBorderThickness = New Padding(0)
                btn.CustomBorderColor = Color.Transparent
            End If
        End Sub

        Public Sub EnableDoubleBuffering(ctrl As Control)
            If ctrl Is Nothing Then Return
            Dim prop As System.Reflection.PropertyInfo = GetType(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
            prop?.SetValue(ctrl, True, Nothing)
        End Sub

        Public Sub StyleGrid(grid As DataGridView)
            If grid Is Nothing Then Return
            EnableDoubleBuffering(grid)
            grid.BackgroundColor = WarnaPermukaan
            grid.BorderStyle = BorderStyle.None
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            grid.EnableHeadersVisualStyles = False
            grid.GridColor = WarnaGaris
            grid.RowHeadersVisible = False
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.MultiSelect = False
            grid.RowTemplate.Height = 30
            grid.ColumnHeadersHeight = 36
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            grid.ColumnHeadersDefaultCellStyle.BackColor = WarnaUtama
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            grid.ColumnHeadersDefaultCellStyle.Font = FontBiasaBold
            grid.ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = WarnaUtama
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White

            grid.DefaultCellStyle.BackColor = WarnaPermukaan
            grid.DefaultCellStyle.ForeColor = WarnaTeks
            grid.DefaultCellStyle.Font = FontBiasa
            grid.DefaultCellStyle.SelectionBackColor = WarnaSeleksiGrid
            grid.DefaultCellStyle.SelectionForeColor = WarnaTeks
            grid.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)

            grid.AlternatingRowsDefaultCellStyle.BackColor = WarnaPanelLembut
            grid.AlternatingRowsDefaultCellStyle.ForeColor = WarnaTeks
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = WarnaSeleksiGrid
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = WarnaTeks
        End Sub

        Public Sub StyleCard(panel As Panel)
            If panel Is Nothing Then Return
            If TypeOf panel Is RoundedPanel Then
                Dim rp = DirectCast(panel, RoundedPanel)
                rp.FillColor = WarnaPermukaan
                rp.BorderColor = WarnaGaris
                rp.BorderThickness = 1
                rp.CornerRadius = RadiusBesar
            Else
                panel.BackColor = WarnaPermukaan
                panel.BorderStyle = BorderStyle.FixedSingle
            End If
        End Sub

        Public Sub StyleTextBox(txt As Guna2TextBox)
            If txt Is Nothing Then Return
            txt.BorderRadius = RadiusKecil
            txt.BorderThickness = 1
            txt.BorderColor = WarnaGaris
            txt.FocusedState.BorderColor = WarnaAksenBiru
            txt.HoverState.BorderColor = WarnaAksenBiru
            txt.FillColor = WarnaPermukaan
            txt.ForeColor = WarnaTeks
            txt.Font = FontBiasa
            txt.Height = 38
        End Sub

        Public Function StatusBackColor(status As String) As Color
            Select Case If(status, String.Empty).Trim().ToLowerInvariant()
                Case "menunggu"
                    Return WarnaStatusMenungguLatar
                Case "diperiksa", "disiapkan", "diproses", "dirawat"
                    Return WarnaStatusBiruLatar
                Case "selesai", "lunas", "aktif", "pulang"
                    Return WarnaStatusSelesaiLatar
                Case "batal", "nonaktif"
                    Return WarnaStatusBatalLatar
                Case Else
                    Return WarnaPermukaan
            End Select
        End Function

        Public Function StatusForeColor(status As String) As Color
            Select Case If(status, String.Empty).Trim().ToLowerInvariant()
                Case "menunggu"
                    Return WarnaPeringatan
                Case "diperiksa", "disiapkan", "diproses", "dirawat"
                    Return WarnaAksenBiru
                Case "selesai", "lunas", "aktif", "pulang"
                    Return WarnaHijauAksi
                Case "batal", "nonaktif"
                    Return WarnaBahaya
                Case Else
                    Return WarnaTeks
            End Select
        End Function

        Public Function PoliBackColor(poli As String) As Color
            Select Case If(poli, String.Empty).Trim().ToLowerInvariant()
                Case "umum", "penyakit dalam"
                    Return WarnaStatusBiruLatar
                Case "gigi", "mata"
                    Return WarnaStatusSelesaiLatar
                Case "anak", "kia"
                    Return WarnaStatusMenungguLatar
                Case Else
                    Return WarnaPanelLembut
            End Select
        End Function

        Public Function PoliForeColor(poli As String) As Color
            Select Case If(poli, String.Empty).Trim().ToLowerInvariant()
                Case "umum", "penyakit dalam"
                    Return WarnaAksenBiru
                Case "gigi", "mata"
                    Return WarnaHijauAksi
                Case "anak", "kia"
                    Return WarnaPeringatan
                Case Else
                    Return WarnaUtama
            End Select
        End Function

        Public Sub FormatStatusCell(grid As DataGridView, statusColumnName As String, e As DataGridViewCellFormattingEventArgs)
            If grid Is Nothing OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If grid.Columns(e.ColumnIndex).Name <> statusColumnName Then Return

            Dim status As String = Convert.ToString(e.Value)
            Dim back As Color = StatusBackColor(status)
            Dim fore As Color = StatusForeColor(status)
            e.CellStyle.BackColor = back
            e.CellStyle.ForeColor = fore
            e.CellStyle.SelectionBackColor = back
            e.CellStyle.SelectionForeColor = fore
            e.CellStyle.Font = FontBiasaBold
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End Sub

        Private Sub ConfigureBaseStandardButton(btn As Button, back As Color, fore As Color, hover As Color)
            btn.UseVisualStyleBackColor = False
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = hover
            btn.BackColor = back
            btn.ForeColor = fore
            btn.Font = FontBiasaBold
            btn.Height = TinggiTombol
            btn.Cursor = Cursors.Hand
        End Sub

        Private Sub ConfigureBaseGunaButton(btn As Guna2Button, fill As Color, fore As Color, hover As Color, borderThickness As Integer, borderColor As Color)
            btn.FillColor = fill
            btn.ForeColor = fore
            btn.HoverState.FillColor = hover
            btn.HoverState.ForeColor = fore
            btn.BorderRadius = RadiusSedang
            btn.BorderThickness = borderThickness
            btn.BorderColor = borderColor
            btn.Font = FontBiasaBold
            btn.Height = TinggiTombol
            btn.Cursor = Cursors.Hand
        End Sub
    End Module
End Namespace
