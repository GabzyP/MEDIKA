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
        Private ReadOnly _fotoImage As Image
        Private ReadOnly _avatarHost As Panel
        Private _isSelected As Boolean
        Private _isHovered As Boolean

        Public Sub New(idDokter As Integer, namaDokter As String, poli As String, jadwalHari As String, jamMulai As String, jamSelesai As String, aktif As Boolean, Optional fotoPath As String = "", Optional cardWidth As Integer = 248, Optional cardHeight As Integer = 142)
            MyBase.New()
            _idDokter = idDokter
            _inisial = ExtractInitials(namaDokter)
            Dim loadedPhoto As Image = PhotoHelper.LoadPhoto(fotoPath)
            _fotoImage = If(loadedPhoto, IconHelper.LoadAssetImage("dokter_placeholder.png"))

            Dim hariStr As String = If(String.IsNullOrWhiteSpace(jadwalHari), "Jadwal belum diatur", jadwalHari.Trim())
            Dim jamStr As String = If(String.IsNullOrWhiteSpace(jamMulai) AndAlso String.IsNullOrWhiteSpace(jamSelesai), String.Empty, $"{jamMulai.Trim()}–{jamSelesai.Trim()}")
            Dim jadwalText As String = If(String.IsNullOrEmpty(jamStr), hariStr, $"{hariStr} · {jamStr}")

            Dim statusText As String
            Dim statusBack As Color
            Dim statusFore As Color
            If Not aktif Then
                statusText = "Nonaktif"
                statusBack = Theme.WarnaStatusBatalLatar
                statusFore = Theme.WarnaBahaya
            ElseIf IsScheduledToday(jadwalHari) Then
                statusText = "Praktik Hari Ini"
                statusBack = Theme.WarnaStatusSelesaiLatar
                statusFore = Theme.WarnaHijauAksi
            Else
                statusText = "Tidak Praktik Hari Ini"
                statusBack = Theme.WarnaStatusMenungguLatar
                statusFore = Theme.WarnaPeringatan
            End If

            Size = New Size(Math.Max(210, cardWidth), Math.Max(138, cardHeight))
            Margin = New Padding(0, 0, 10, 10)
            Padding = New Padding(0)
            Cursor = Cursors.Hand
            Theme.StyleCard(Me)

            Dim dpiRatio As Single = Math.Max(1.0F, CSng(Math.Max(138, cardHeight)) / 142.0F)
            Dim avatarColWidth As Single = CSng(Math.Round(66.0F * dpiRatio))

            Dim rootLayout As New TableLayoutPanel() With {
                .ColumnCount = 2,
                .RowCount = 1,
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0),
                .Padding = New Padding(10, 8, 10, 8),
                .Cursor = Cursors.Hand
            }
            rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, avatarColWidth))
            rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            _avatarHost = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0, 0, 8, 0),
                .Cursor = Cursors.Hand
            }
            AddHandler _avatarHost.Paint, AddressOf AvatarHost_Paint

            Dim infoLayout As New TableLayoutPanel() With {
                .ColumnCount = 1,
                .RowCount = 4,
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0),
                .Padding = New Padding(0),
                .Cursor = Cursors.Hand
            }
            infoLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            infoLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 27.0F))
            infoLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 24.0F))
            infoLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 24.0F))
            infoLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))

            Dim lblNama As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontBiasaBold,
                .ForeColor = Theme.WarnaTeks,
                .Margin = New Padding(0),
                .Text = namaDokter,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Cursor = Cursors.Hand
            }

            Dim lblPoli As New Label() With {
                .AutoSize = True,
                .Anchor = AnchorStyles.Left,
                .BackColor = Theme.PoliBackColor(poli),
                .ForeColor = Theme.PoliForeColor(poli),
                .Font = Theme.FontKecilBold,
                .Margin = New Padding(0, 1, 0, 1),
                .Padding = New Padding(6, 2, 6, 2),
                .Text = poli,
                .Cursor = Cursors.Hand
            }

            Dim lblJadwal As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecil,
                .ForeColor = Theme.WarnaTeksRedup,
                .Margin = New Padding(0),
                .Text = jadwalText,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Cursor = Cursors.Hand
            }

            Dim lblStatus As New Label() With {
                .AutoSize = True,
                .Anchor = AnchorStyles.Left,
                .BackColor = statusBack,
                .ForeColor = statusFore,
                .Font = Theme.FontKecilBold,
                .Margin = New Padding(0, 1, 0, 0),
                .Padding = New Padding(6, 2, 6, 2),
                .Text = statusText,
                .Cursor = Cursors.Hand
            }

            infoLayout.Controls.Add(lblNama, 0, 0)
            infoLayout.Controls.Add(lblPoli, 0, 1)
            infoLayout.Controls.Add(lblJadwal, 0, 2)
            infoLayout.Controls.Add(lblStatus, 0, 3)

            rootLayout.Controls.Add(_avatarHost, 0, 0)
            rootLayout.Controls.Add(infoLayout, 1, 0)
            Controls.Add(rootLayout)

            WireInteractionRecursive(Me)
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso _fotoImage IsNot Nothing Then
                _fotoImage.Dispose()
            End If
            MyBase.Dispose(disposing)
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

        Private Sub WireInteractionRecursive(ctrl As Control)
            AddHandler ctrl.Click, AddressOf Child_Click
            AddHandler ctrl.MouseEnter, AddressOf Child_MouseEnter
            AddHandler ctrl.MouseLeave, AddressOf Child_MouseLeave
            For Each child As Control In ctrl.Controls
                WireInteractionRecursive(child)
            Next
        End Sub

        Private Sub Child_Click(sender As Object, e As EventArgs)
            RaiseEvent CardClicked(Me, EventArgs.Empty)
        End Sub

        Private Sub Child_MouseEnter(sender As Object, e As EventArgs)
            If Not _isHovered Then
                _isHovered = True
                UpdateCardChrome()
            End If
        End Sub

        Private Sub Child_MouseLeave(sender As Object, e As EventArgs)
            If _isHovered AndAlso Not ClientRectangle.Contains(PointToClient(Cursor.Position)) Then
                _isHovered = False
                UpdateCardChrome()
            End If
        End Sub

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

        Private Sub AvatarHost_Paint(sender As Object, e As PaintEventArgs)
            Dim host As Panel = DirectCast(sender, Panel)
            If host.Width <= 4 OrElse host.Height <= 4 Then Return

            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

            Dim diameter As Integer = Math.Max(40, Math.Min(host.Width - 2, host.Height - 4))
            Dim x As Integer = (host.Width - diameter) \ 2
            Dim y As Integer = (host.Height - diameter) \ 2
            Dim circleRect As New Rectangle(x, y, diameter, diameter)

            If _fotoImage IsNot Nothing Then
                Dim state As GraphicsState = g.Save()
                Using clipPath As New GraphicsPath()
                    clipPath.AddEllipse(circleRect)
                    g.SetClip(clipPath)

                    ' Center-crop agar foto tidak gepeng saat rasio tidak 1:1
                    Dim side As Integer = Math.Min(_fotoImage.Width, _fotoImage.Height)
                    Dim srcX As Integer = (_fotoImage.Width - side) \ 2
                    Dim srcY As Integer = (_fotoImage.Height - side) \ 2
                    Dim srcRect As New Rectangle(srcX, srcY, side, side)
                    g.DrawImage(_fotoImage, circleRect, srcRect, GraphicsUnit.Pixel)
                End Using
                g.Restore(state)

                Using borderPen As New Pen(Theme.WarnaGaris, 1.5F)
                    g.DrawEllipse(borderPen, circleRect)
                End Using
            Else
                Using avatarBrush As New SolidBrush(Theme.WarnaUtama)
                    g.FillEllipse(avatarBrush, circleRect)
                End Using
                Using sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    Using initBrush As New SolidBrush(Color.White)
                        g.DrawString(_inisial, Theme.FontSubJudul, initBrush, circleRect, sfCenter)
                    End Using
                End Using
            End If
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
