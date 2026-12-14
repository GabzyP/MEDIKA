Imports System.Drawing
Imports System.Drawing.Text
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices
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
        Public ReadOnly WarnaSidebarDivider As Color = Color.FromArgb(30, 73, 107)       ' #1E496B
        Public ReadOnly WarnaSidebarSection As Color = Color.FromArgb(127, 163, 194)     ' #7FA3C2
        Public ReadOnly WarnaTeksSidebarPasif As Color = Color.FromArgb(184, 206, 224)   ' #B8CEE0
        Public ReadOnly WarnaLogoutSubtleLatar As Color = Color.FromArgb(62, 36, 44)     ' #3E242C
        Public ReadOnly WarnaLogoutSubtleTeks As Color = Color.FromArgb(245, 165, 165)   ' #F5A5A5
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

        ' Pemuatan font lokal (Plus Jakarta Sans) ke GDI+ dan GDI tanpa mengunci file disk
        <DllImport("gdi32.dll", ExactSpelling:=True)>
        Private Function AddFontMemResourceEx(pbFont As IntPtr, cbFont As UInteger, pdv As IntPtr, ByRef pcFonts As UInteger) As IntPtr
        End Function

        Private ReadOnly _fontCollection As New PrivateFontCollection()
        Private ReadOnly _fontMemoryBuffers As New List(Of IntPtr)()
        Private ReadOnly _jakartaFamily As FontFamily = LoadJakartaFontFamily()

        Private Function ReadEmbeddedFontBytes(fileName As String) As Byte()
            Dim asm As Assembly = Assembly.GetExecutingAssembly()
            Dim suffix As String = "." & fileName
            For Each resName As String In asm.GetManifestResourceNames()
                If resName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(resName, fileName, StringComparison.OrdinalIgnoreCase) Then
                    Using resStream As Stream = asm.GetManifestResourceStream(resName)
                        If resStream IsNot Nothing Then
                            Using ms As New MemoryStream()
                                resStream.CopyTo(ms)
                                Return ms.ToArray()
                            End Using
                        End If
                    End Using
                End If
            Next
            Return Nothing
        End Function

        Private Function LoadJakartaFontFamily() As FontFamily
            Try
                Dim fontDir As String = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts")
                Dim fontNames As String() = {
                    "PlusJakartaSans-Regular.ttf",
                    "PlusJakartaSans-Bold.ttf"
                }

                Dim loadedAny As Boolean = False
                For Each fontName As String In fontNames
                    Dim fontPath As String = Path.Combine(fontDir, fontName)
                    Dim bytes As Byte() = If(File.Exists(fontPath), File.ReadAllBytes(fontPath), ReadEmbeddedFontBytes(fontName))
                    If bytes Is Nothing OrElse bytes.Length = 0 Then Continue For

                    Dim memPtr As IntPtr = Marshal.AllocCoTaskMem(bytes.Length)
                    Marshal.Copy(bytes, 0, memPtr, bytes.Length)
                    _fontMemoryBuffers.Add(memPtr)
                    _fontCollection.AddMemoryFont(memPtr, bytes.Length)

                    Dim installedCount As UInteger = 0UI
                    AddFontMemResourceEx(memPtr, CUInt(bytes.Length), IntPtr.Zero, installedCount)
                    loadedAny = True
                Next

                If loadedAny AndAlso _fontCollection.Families.Length > 0 Then
                    For Each fam As FontFamily In _fontCollection.Families
                        If String.Equals(fam.Name, "Plus Jakarta Sans", StringComparison.OrdinalIgnoreCase) Then
                            Return fam
                        End If
                    Next
                    Return _fontCollection.Families(0)
                End If
            Catch ex As Exception
                AppLogger.LogError("Theme.LoadJakartaFontFamily", ex)
            End Try
            Return Nothing
        End Function

        Private Function CreateAppFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
            Try
                If _jakartaFamily IsNot Nothing AndAlso _jakartaFamily.IsStyleAvailable(style) Then
                    Return New Font(_jakartaFamily, size, style)
                End If
            Catch ex As Exception
                AppLogger.LogError("Theme.CreateAppFont", ex)
            End Try
            Return New Font("Segoe UI", size, style)
        End Function

        ' Hierarki font (Plus Jakarta Sans, fallback otomatis ke Segoe UI)
        Public ReadOnly FontBrand As Font = CreateAppFont(22.0F, FontStyle.Bold)
        Public ReadOnly FontJudul As Font = CreateAppFont(16.0F, FontStyle.Bold)
        Public ReadOnly FontSubJudul As Font = CreateAppFont(12.0F, FontStyle.Bold)
        Public ReadOnly FontBiasa As Font = CreateAppFont(9.25F, FontStyle.Regular)
        Public ReadOnly FontBiasaBold As Font = CreateAppFont(9.25F, FontStyle.Bold)
        Public ReadOnly FontKecil As Font = CreateAppFont(8.0F, FontStyle.Regular)
        Public ReadOnly FontKecilBold As Font = CreateAppFont(8.0F, FontStyle.Bold)
        Public ReadOnly FontSidebarSection As Font = CreateAppFont(7.75F, FontStyle.Bold)
        Public ReadOnly FontAngkaKpi As Font = CreateAppFont(24.0F, FontStyle.Bold)
        Public ReadOnly FontAngkaKpiSedang As Font = CreateAppFont(18.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayJudul As Font = CreateAppFont(20.0F, FontStyle.Bold)
        Public ReadOnly FontDisplaySub As Font = CreateAppFont(14.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayJam As Font = CreateAppFont(13.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayNomorBesar As Font = CreateAppFont(48.0F, FontStyle.Bold)
        Public ReadOnly FontDisplayNomorKartu As Font = CreateAppFont(28.0F, FontStyle.Bold)
        ' Font khusus kontrol input Win32 native (DateTimePicker, TextBox 1-baris, NumericUpDown)
        ' agar bebas bug offset/overlap subfield pada Plus Jakarta Sans
        Public ReadOnly FontInputNative As New Font("Segoe UI", 9.5F, FontStyle.Regular)

        Private Function GetVerticalTextOffset(ctrl As Control, baseOffset As Integer) As Integer
            If _jakartaFamily Is Nothing OrElse ctrl Is Nothing Then Return 0
            Dim scale As Single = Math.Max(1.0F, ctrl.DeviceDpi / 96.0F)
            Return -Math.Max(baseOffset, CInt(Math.Round(baseOffset * scale)))
        End Function

        Public Sub NormalizeNativeInputs(root As Control)
            If root Is Nothing Then Return
            For Each ctrl As Control In root.Controls
                If TypeOf ctrl Is Guna2TextBox Then
                    Continue For
                End If

                If TypeOf ctrl Is DateTimePicker OrElse TypeOf ctrl Is NumericUpDown Then
                    ctrl.Font = FontInputNative
                    Continue For
                End If

                If TypeOf ctrl Is TextBox Then
                    Dim tb As TextBox = DirectCast(ctrl, TextBox)
                    If Not tb.Multiline Then
                        tb.Font = FontInputNative
                    End If
                    Continue For
                End If

                If ctrl.HasChildren Then
                    NormalizeNativeInputs(ctrl)
                End If
            Next
        End Sub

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

        Public Sub StyleSubtleDangerButton(btn As Guna2Button)
            If btn Is Nothing Then Return
            btn.FillColor = WarnaLogoutSubtleLatar
            btn.ForeColor = WarnaLogoutSubtleTeks
            btn.HoverState.FillColor = WarnaBahaya
            btn.HoverState.ForeColor = Color.White
            btn.BorderRadius = RadiusSedang
            btn.BorderThickness = 0
            btn.BorderColor = Color.Transparent
            btn.Font = FontBiasaBold
            btn.TextOffset = New Point(10, GetVerticalTextOffset(btn, 1))
            btn.Cursor = Cursors.Hand
        End Sub

        Public Sub StyleSidebarButton(btn As Guna2Button, isActive As Boolean)
            If btn Is Nothing Then Return
            btn.BorderRadius = RadiusSedang
            btn.Cursor = Cursors.Hand
            btn.TextAlign = HorizontalAlignment.Left
            btn.ImageAlign = HorizontalAlignment.Left
            btn.ImageSize = New Size(17, 17)
            btn.ImageOffset = New Point(6, 0)
            btn.TextOffset = New Point(10, GetVerticalTextOffset(btn, 1))
            btn.BorderThickness = 0

            If isActive Then
                btn.Font = FontBiasaBold
                btn.FillColor = WarnaAksenBiru
                btn.ForeColor = Color.White
                btn.HoverState.FillColor = WarnaAksenBiru
                btn.HoverState.ForeColor = Color.White
                btn.CustomBorderThickness = New Padding(4, 0, 0, 0)
                btn.CustomBorderColor = WarnaAksenHijau
            Else
                btn.Font = FontBiasa
                btn.FillColor = WarnaUtama
                btn.ForeColor = WarnaTeksSidebarPasif
                btn.HoverState.FillColor = WarnaUtamaHover
                btn.HoverState.ForeColor = Color.White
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
            txt.Font = FontInputNative
            txt.TextOffset = Point.Empty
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
            btn.TextOffset = New Point(0, GetVerticalTextOffset(btn, 1))
            btn.Cursor = Cursors.Hand
        End Sub
    End Module
End Namespace
