Imports KlinikRawatJalan.Helpers
Imports System.Drawing.Drawing2D

Namespace Controls
    Public Class BedOccupancyRow
        Inherits Panel

        Private ReadOnly _ratio As Single
        Private ReadOnly _barColor As Color

        Public Sub New(kodeKamar As String, namaKamar As String, terisi As Integer, kapasitas As Integer, rowWidth As Integer)
            DoubleBuffered = True
            BackColor = Theme.WarnaPermukaan
            Size = New Size(Math.Max(220, rowWidth), 36)
            Margin = New Padding(0, 0, 0, 6)

            Dim safeCap As Integer = Math.Max(1, kapasitas)
            _ratio = Math.Min(1.0F, Math.Max(0.0F, CSng(terisi) / CSng(safeCap)))

            If terisi >= safeCap Then
                _barColor = Theme.WarnaBahaya
            ElseIf terisi > 0 AndAlso (terisi * 2 >= safeCap OrElse safeCap - terisi = 1) Then
                _barColor = Theme.WarnaPeringatan
            Else
                _barColor = Theme.WarnaHijauAksi
            End If

            Dim layout As New TableLayoutPanel() With {
                .ColumnCount = 2,
                .RowCount = 2,
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0),
                .Padding = New Padding(2, 0, 2, 0)
            }
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 72.0F))
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 65.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 35.0F))

            Dim lblNama As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecil,
                .ForeColor = Theme.WarnaTeks,
                .Text = $"{kodeKamar} · {namaKamar}",
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim lblCount As New Label() With {
                .AutoSize = False,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecil,
                .ForeColor = _barColor,
                .Text = $"{terisi}/{kapasitas}",
                .TextAlign = ContentAlignment.MiddleRight
            }

            Dim barHost As New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0, 2, 0, 2)
            }
            AddHandler barHost.Paint, AddressOf BarHost_Paint

            layout.Controls.Add(lblNama, 0, 0)
            layout.Controls.Add(lblCount, 1, 0)
            layout.Controls.Add(barHost, 0, 1)
            layout.SetColumnSpan(barHost, 2)
            Controls.Add(layout)
        End Sub

        Private Sub BarHost_Paint(sender As Object, e As PaintEventArgs)
            Dim host As Panel = DirectCast(sender, Panel)
            If host.Width <= 2 OrElse host.Height <= 2 Then Return

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Dim barHeight As Integer = Math.Max(6, Math.Min(8, host.Height))
            Dim y As Integer = (host.Height - barHeight) \ 2
            Dim trackRect As New Rectangle(0, y, host.Width - 1, barHeight)

            Using trackBrush As New SolidBrush(Theme.WarnaStatusAbuLatar)
                e.Graphics.FillRectangle(trackBrush, trackRect)
            End Using

            Dim fillWidth As Integer = CInt(Math.Round(trackRect.Width * _ratio))
            If fillWidth > 0 Then
                Dim fillRect As New Rectangle(0, y, Math.Max(4, fillWidth), barHeight)
                Using fillBrush As New SolidBrush(_barColor)
                    e.Graphics.FillRectangle(fillBrush, fillRect)
                End Using
            End If
        End Sub
    End Class
End Namespace
