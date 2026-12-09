Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports KlinikRawatJalan.Helpers

Namespace Controls
    Public Class DokterCard
        Inherits RoundedPanel

        Public Event CardClicked(sender As Object, e As EventArgs)

        Private ReadOnly _idDokter As Integer
        Private ReadOnly _inisial As String
        Private ReadOnly _namaDokter As String
        Private ReadOnly _poli As String
        Private ReadOnly _jadwalText As String
        Private ReadOnly _statusText As String
        Private ReadOnly _statusBack As Color
        Private ReadOnly _statusFore As Color
        Private _isSelected As Boolean
        Private _isHovered As Boolean

        Public Sub New(idDokter As Integer, namaDokter As String, poli As String, jadwalHari As String, jamMulai As String, jamSelesai As String, aktif As Boolean)
            MyBase.New()
            _idDokter = idDokter
            _namaDokter = namaDokter
            _poli = poli
            _inisial = ExtractInitials(namaDokter)

            Dim hariStr As String = If(String.IsNullOrWhiteSpace(jadwalHari), "Jadwal belum diatur", jadwalHari.Trim())
            Dim jamStr As String = If(String.IsNullOrWhiteSpace(jamMulai) AndAlso String.IsNullOrWhiteSpace(jamSelesai), String.Empty, $"{jamMulai.Trim()}–{jamSelesai.Trim()}")
            _jadwalText = If(String.IsNullOrEmpty(jamStr), hariStr, $"{hariStr} · {jamStr}")

            If Not aktif Then
                _statusText = "Nonaktif"
                _statusBack = Theme.WarnaStatusBatalLatar
                _statusFore = Theme.WarnaBahaya
            ElseIf IsScheduledToday(jadwalHari) Then
                _statusText = "Praktik Hari Ini"
                _statusBack = Theme.WarnaStatusSelesaiLatar
                _statusFore = Theme.WarnaHijauAksi
            Else
                _statusText = "Tidak Praktik Hari Ini"
                _statusBack = Theme.WarnaStatusMenungguLatar
                _statusFore = Theme.WarnaPeringatan
            End If

            Size = New Size(248, 146)
            Margin = New Padding(0, 0, 12, 12)
            Cursor = Cursors.Hand
            Theme.StyleCard(Me)
        End Sub

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property DokterId As Integer
            Get
                Return _idDokter
            End Get
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property IsSelected As Boolean
            Get
                Return _isSelected
            End Get
            Set(value As Boolean)
                _isSelected = value
                UpdateCardChrome()
            End Set
        End Property

        Private Sub UpdateCardChrome()
            If _isSelected Then
                BorderColor = Theme.WarnaAksenBiru
                BorderThickness = 2
                AccentColor = Theme.WarnaAksenBiru
                AccentWidth = 4
                FillColor = Theme.WarnaPermukaan
            ElseIf _isHovered Then
                BorderColor = Theme.WarnaAksenBiru
                BorderThickness = 1
                AccentColor = Color.Empty
                AccentWidth = 0
                FillColor = Theme.WarnaPermukaan
            Else
                BorderColor = Theme.WarnaGaris
                BorderThickness = 1
                AccentColor = Color.Empty
                AccentWidth = 0
                FillColor = Theme.WarnaPermukaan
            End If
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            _isHovered = True
            UpdateCardChrome()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            _isHovered = False
            UpdateCardChrome()
        End Sub

        Protected Overrides Sub OnClick(e As EventArgs)
            MyBase.OnClick(e)
            RaiseEvent CardClicked(Me, EventArgs.Empty)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

            ' Avatar lingkaran inisial
            Dim avatarRect As New Rectangle(16, 16, 44, 44)
            Using avatarBrush As New SolidBrush(Theme.WarnaUtama)
                g.FillEllipse(avatarBrush, avatarRect)
            End Using
            Using sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Using initBrush As New SolidBrush(Color.White)
                    g.DrawString(_inisial, Theme.FontBiasaBold, initBrush, avatarRect, sfCenter)
                End Using
            End Using

            ' Nama dokter
            Dim nameRect As New RectangleF(70, 14, Width - 84, 24)
            Using sfEllipsis As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                Using nameBrush As New SolidBrush(Theme.WarnaTeks)
                    g.DrawString(_namaDokter, Theme.FontBiasaBold, nameBrush, nameRect, sfEllipsis)
                End Using
            End Using

            ' Chip poli berwarna
            Dim poliSize As SizeF = g.MeasureString(_poli, Theme.FontKecil)
            Dim poliRect As New Rectangle(70, 40, CInt(Math.Ceiling(poliSize.Width)) + 16, 22)
            DrawPill(g, poliRect, _poli, Theme.PoliBackColor(_poli), Theme.PoliForeColor(_poli))

            ' Jadwal praktik
            Dim jadwalRect As New RectangleF(16, 76, Width - 32, 22)
            Using sfEllipsis As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                Using jadwalBrush As New SolidBrush(Theme.WarnaTeksRedup)
                    g.DrawString(_jadwalText, Theme.FontKecil, jadwalBrush, jadwalRect, sfEllipsis)
                End Using
            End Using

            ' Badge status hari ini
            Dim statusSize As SizeF = g.MeasureString(_statusText, Theme.FontKecil)
            Dim statusRect As New Rectangle(16, 108, CInt(Math.Ceiling(statusSize.Width)) + 16, 22)
            DrawPill(g, statusRect, _statusText, _statusBack, _statusFore)
        End Sub

        Private Shared Sub DrawPill(g As Graphics, rect As Rectangle, text As String, back As Color, fore As Color)
            Using path As New GraphicsPath()
                Dim d As Integer = 10
                path.AddArc(rect.X, rect.Y, d, d, 180, 90)
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
                path.CloseFigure()
                Using bgBrush As New SolidBrush(back)
                    g.FillPath(bgBrush, path)
                End Using
            End Using
            Using sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Using fgBrush As New SolidBrush(fore)
                    g.DrawString(text, Theme.FontKecil, fgBrush, rect, sfCenter)
                End Using
            End Using
        End Sub

        Private Shared Function ExtractInitials(fullName As String) As String
            If String.IsNullOrWhiteSpace(fullName) Then Return "DR"
            Dim cleaned As String = fullName.Split(","c)(0).Trim()
            Dim parts As String() = cleaned.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
            Dim meaningful As New List(Of String)()
            For Each part In parts
                Dim lower As String = part.ToLowerInvariant().TrimEnd("."c)
                If lower = "dr" OrElse lower = "drg" OrElse lower = "prof" Then Continue For
                meaningful.Add(part)
            Next
            If meaningful.Count = 0 Then Return cleaned.Substring(0, Math.Min(2, cleaned.Length)).ToUpperInvariant()
            If meaningful.Count = 1 Then Return meaningful(0).Substring(0, Math.Min(2, meaningful(0).Length)).ToUpperInvariant()
            Return (meaningful(0).Substring(0, 1) & meaningful(1).Substring(0, 1)).ToUpperInvariant()
        End Function

        Private Shared Function IsScheduledToday(jadwalHari As String) As Boolean
            If String.IsNullOrWhiteSpace(jadwalHari) Then Return False
            Dim daysOrder As String() = {"senin", "selasa", "rabu", "kamis", "jumat", "sabtu", "minggu"}
            Dim todayIdx As Integer
            Select Case Date.Today.DayOfWeek
                Case DayOfWeek.Monday : todayIdx = 0
                Case DayOfWeek.Tuesday : todayIdx = 1
                Case DayOfWeek.Wednesday : todayIdx = 2
                Case DayOfWeek.Thursday : todayIdx = 3
                Case DayOfWeek.Friday : todayIdx = 4
                Case DayOfWeek.Saturday : todayIdx = 5
                Case Else : todayIdx = 6
            End Select

            Dim normalized As String = jadwalHari.ToLowerInvariant().Replace("–", "-").Replace("—", "-").Replace("s/d", "-").Replace("s.d.", "-")
            If normalized.Contains("setiap hari") OrElse normalized.Contains("tiap hari") Then Return True

            For Each segment As String In normalized.Split(New Char() {","c, ";"c}, StringSplitOptions.RemoveEmptyEntries)
                Dim part As String = segment.Trim()
                If part.Contains("-"c) Then
                    Dim bounds As String() = part.Split("-"c)
                    If bounds.Length = 2 Then
                        Dim startIdx As Integer = Array.IndexOf(daysOrder, bounds(0).Trim())
                        Dim endIdx As Integer = Array.IndexOf(daysOrder, bounds(1).Trim())
                        If startIdx >= 0 AndAlso endIdx >= 0 Then
                            If startIdx <= endIdx Then
                                If todayIdx >= startIdx AndAlso todayIdx <= endIdx Then Return True
                            Else
                                If todayIdx >= startIdx OrElse todayIdx <= endIdx Then Return True
                            End If
                        End If
                    End If
                Else
                    If Array.IndexOf(daysOrder, part) = todayIdx Then Return True
                End If
            Next
            Return False
        End Function
    End Class
End Namespace
