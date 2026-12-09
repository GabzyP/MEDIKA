Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Windows.Forms
Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Helpers

Namespace Controls
    Public Class ResepCard
        Inherits RoundedPanel

        Public Event CardClicked(sender As Object, e As EventArgs)
        Public Event CompleteClicked(sender As Object, e As EventArgs)

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _idResep As Integer
        Private ReadOnly _noAntrean As String
        Private ReadOnly _namaPasien As String
        Private ReadOnly _poli As String
        Private ReadOnly _statusResep As String
        Private ReadOnly _tglIso As String
        Private ReadOnly _jumlahItem As Integer
        Private ReadOnly _totalHarga As Decimal
        Private ReadOnly _btnSelesaikan As Guna2Button
        Private _isSelected As Boolean
        Private _isHovered As Boolean

        Public Sub New(idResep As Integer, noAntrean As String, namaPasien As String, poli As String, statusResep As String, tglIso As String, jumlahItem As Integer, totalHarga As Decimal)
            MyBase.New()
            _idResep = idResep
            _noAntrean = noAntrean
            _namaPasien = namaPasien
            _poli = poli
            _statusResep = statusResep
            _tglIso = tglIso
            _jumlahItem = jumlahItem
            _totalHarga = totalHarga

            Size = New Size(242, 166)
            Margin = New Padding(0, 0, 12, 12)
            Cursor = Cursors.Hand
            Theme.StyleCard(Me)

            _btnSelesaikan = New Guna2Button() With {
                .Text = "Selesaikan",
                .Size = New Size(Width - 32, 34),
                .Location = New Point(16, Height - 46)
            }
            Theme.StyleSuccessButton(_btnSelesaikan)
            _btnSelesaikan.Height = 34
            AddHandler _btnSelesaikan.Click, Sub(s, e) RaiseEvent CompleteClicked(Me, EventArgs.Empty)
            Controls.Add(_btnSelesaikan)
        End Sub

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property ResepId As Integer
            Get
                Return _idResep
            End Get
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property StatusResep As String
            Get
                Return _statusResep
            End Get
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property NamaPasien As String
            Get
                Return _namaPasien
            End Get
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property TanggalIso As String
            Get
                Return _tglIso
            End Get
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property TotalHarga As Decimal
            Get
                Return _totalHarga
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

            ' Nomor antrean di kiri atas
            Using antreanBrush As New SolidBrush(Theme.WarnaUtama)
                g.DrawString(_noAntrean, Theme.FontSubJudul, antreanBrush, 16.0F, 12.0F)
            End Using

            ' Badge status di kanan atas
            Dim statusSize As SizeF = g.MeasureString(_statusResep, Theme.FontKecil)
            Dim statusW As Integer = CInt(Math.Ceiling(statusSize.Width)) + 14
            Dim statusRect As New Rectangle(Width - statusW - 14, 12, statusW, 22)
            Using path As GraphicsPath = CreatePillPath(statusRect, 10)
                Using bgBrush As New SolidBrush(Theme.StatusBackColor(_statusResep))
                    g.FillPath(bgBrush, path)
                End Using
            End Using
            Using sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Using fgBrush As New SolidBrush(Theme.StatusForeColor(_statusResep))
                    g.DrawString(_statusResep, Theme.FontKecil, fgBrush, statusRect, sfCenter)
                End Using
            End Using

            ' Nama pasien & poli
            Using sfEllipsis As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                Dim nameRect As New RectangleF(16, 40, Width - 32, 22)
                Using nameBrush As New SolidBrush(Theme.WarnaTeks)
                    g.DrawString(_namaPasien, Theme.FontBiasaBold, nameBrush, nameRect, sfEllipsis)
                End Using

                Dim metaRect As New RectangleF(16, 62, Width - 32, 18)
                Using metaBrush As New SolidBrush(Theme.WarnaTeksRedup)
                    g.DrawString($"{_poli} · {_jumlahItem} item", Theme.FontKecil, metaBrush, metaRect, sfEllipsis)
                End Using
            End Using

            ' Total harga
            Using totalBrush As New SolidBrush(Theme.WarnaHijauAksi)
                g.DrawString(_totalHarga.ToString("C0", IdCulture), Theme.FontSubJudul, totalBrush, 16.0F, 86.0F)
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
