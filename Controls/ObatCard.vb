Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Windows.Forms
Imports KlinikRawatJalan.Helpers

Namespace Controls
    Public Class ObatCard
        Inherits RoundedPanel

        Public Event CardClicked(sender As Object, e As EventArgs)

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _idObat As Integer
        Private ReadOnly _kodeObat As String
        Private ReadOnly _namaObat As String
        Private ReadOnly _satuan As String
        Private ReadOnly _stok As Integer
        Private ReadOnly _stokMin As Integer
        Private ReadOnly _hargaText As String
        Private ReadOnly _expText As String
        Private ReadOnly _statusText As String
        Private ReadOnly _statusBack As Color
        Private ReadOnly _statusFore As Color
        Private ReadOnly _iconBitmap As Bitmap
        Private _isSelected As Boolean
        Private _isHovered As Boolean

        Public Sub New(idObat As Integer, kodeObat As String, namaObat As String, satuan As String, stok As Integer, stokMin As Integer, harga As Decimal, tglKedaluwarsaIso As String)
            MyBase.New()
            _idObat = idObat
            _kodeObat = kodeObat
            _namaObat = namaObat
            _satuan = satuan
            _stok = stok
            _stokMin = stokMin
            _hargaText = harga.ToString("C0", IdCulture)

            Dim expDate As Date
            Dim hasExp As Boolean = Date.TryParseExact(If(tglKedaluwarsaIso, String.Empty), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, expDate)
            _expText = If(hasExp, $"Exp {expDate.ToString("dd/MM/yyyy", IdCulture)}", "Exp -")

            If hasExp AndAlso expDate.Date < Date.Today Then
                _statusText = "Kedaluwarsa"
                _statusBack = Theme.WarnaStatusAbuLatar
                _statusFore = Theme.WarnaTeksRedup
            ElseIf stok <= 0 Then
                _statusText = "Habis"
                _statusBack = Theme.WarnaStatusBatalLatar
                _statusFore = Theme.WarnaBahaya
            ElseIf stok <= stokMin Then
                _statusText = "Menipis"
                _statusBack = Theme.WarnaStatusMenungguLatar
                _statusFore = Theme.WarnaPeringatan
            Else
                _statusText = "Aman"
                _statusBack = Theme.WarnaStatusSelesaiLatar
                _statusFore = Theme.WarnaHijauAksi
            End If

            _iconBitmap = IconHelper.GetSatuanIconBitmap(satuan, _statusFore, 18)

            Size = New Size(248, 158)
            Margin = New Padding(0, 0, 12, 12)
            Cursor = Cursors.Hand
            Theme.StyleCard(Me)
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso _iconBitmap IsNot Nothing Then
                _iconBitmap.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property ObatId As Integer
            Get
                Return _idObat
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
            ElseIf _isHovered Then
                BorderColor = Theme.WarnaAksenBiru
                BorderThickness = 1
                AccentColor = Color.Empty
                AccentWidth = 0
            Else
                BorderColor = Theme.WarnaGaris
                BorderThickness = 1
                AccentColor = Color.Empty
                AccentWidth = 0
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

            ' Tile ikon kategori
            Dim iconTileRect As New Rectangle(16, 14, 38, 38)
            Using path As GraphicsPath = CreatePillPath(iconTileRect, 10)
                Using tileBrush As New SolidBrush(_statusBack)
                    g.FillPath(tileBrush, path)
                End Using
            End Using
            If _iconBitmap IsNot Nothing Then
                g.DrawImage(_iconBitmap, iconTileRect.X + (iconTileRect.Width - _iconBitmap.Width) \ 2, iconTileRect.Y + (iconTileRect.Height - _iconBitmap.Height) \ 2)
            End If

            ' Nama obat & kode
            Using sfEllipsis As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                Dim nameRect As New RectangleF(62, 13, Width - 74, 22)
                Using nameBrush As New SolidBrush(Theme.WarnaTeks)
                    g.DrawString(_namaObat, Theme.FontBiasaBold, nameBrush, nameRect, sfEllipsis)
                End Using

                Dim subRect As New RectangleF(62, 34, Width - 74, 18)
                Using subBrush As New SolidBrush(Theme.WarnaTeksRedup)
                    g.DrawString($"{_kodeObat} · {_satuan}", Theme.FontKecil, subBrush, subRect, sfEllipsis)
                End Using
            End Using

            ' Stok besar + info min & exp
            Dim stokText As String = _stok.ToString(CultureInfo.InvariantCulture)
            Dim stokSize As SizeF = g.MeasureString(stokText, Theme.FontAngkaKpi)
            Using stokBrush As New SolidBrush(_statusFore)
                g.DrawString(stokText, Theme.FontAngkaKpi, stokBrush, 14.0F, 60.0F)
            End Using

            Dim metaX As Single = Math.Min(132.0F, 18.0F + stokSize.Width + 4.0F)
            Using metaBrush As New SolidBrush(Theme.WarnaTeksRedup)
                g.DrawString($"Min {_stokMin}", Theme.FontKecil, metaBrush, metaX, 68.0F)
                g.DrawString(_expText, Theme.FontKecil, metaBrush, metaX, 85.0F)
            End Using

            ' Garis pemisah tipis
            Using sepPen As New Pen(Theme.WarnaGaris, 1.0F)
                g.DrawLine(sepPen, 16, 114, Width - 16, 114)
            End Using

            ' Harga di kiri bawah
            Using priceBrush As New SolidBrush(Theme.WarnaUtama)
                g.DrawString(_hargaText, Theme.FontBiasaBold, priceBrush, 16.0F, 124.0F)
            End Using

            ' Badge status berwarna di kanan bawah
            Dim badgeSize As SizeF = g.MeasureString(_statusText, Theme.FontKecil)
            Dim badgeW As Integer = CInt(Math.Ceiling(badgeSize.Width)) + 16
            Dim badgeRect As New Rectangle(Width - badgeW - 14, 122, badgeW, 22)
            Using pillPath As GraphicsPath = CreatePillPath(badgeRect, 10)
                Using bgBrush As New SolidBrush(_statusBack)
                    g.FillPath(bgBrush, pillPath)
                End Using
            End Using
            Using sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Using fgBrush As New SolidBrush(_statusFore)
                    g.DrawString(_statusText, Theme.FontKecil, fgBrush, badgeRect, sfCenter)
                End Using
            End Using
        End Sub

        Private Shared Function CreatePillPath(rect As Rectangle, diameter As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90)
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90)
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90)
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class
End Namespace
