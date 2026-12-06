Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports KlinikRawatJalan.Helpers

Namespace Controls
    Public Class GrafikBatang
        Inherits Panel

        Private _items As New List(Of KeyValuePair(Of String, Integer))()
        Private _judul As String = "Kunjungan 7 Hari Terakhir"

        Public Sub New()
            DoubleBuffered = True
            ResizeRedraw = True
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer, True)
            BackColor = Theme.WarnaPermukaan
        End Sub

        <Category("Appearance")>
        <DefaultValue("Kunjungan 7 Hari Terakhir")>
        Public Property Judul As String
            Get
                Return _judul
            End Get
            Set(value As String)
                _judul = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        Public Sub SetData(items As IEnumerable(Of KeyValuePair(Of String, Integer)))
            _items.Clear()
            If items IsNot Nothing Then
                _items.AddRange(items)
            End If
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            If Width <= 40 OrElse Height <= 40 Then Return

            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.Clear(Theme.WarnaPermukaan)

            Using titleBrush As New SolidBrush(Theme.WarnaUtama)
                g.DrawString(_judul, Theme.FontSubJudul, titleBrush, 12.0F, 10.0F)
            End Using

            If _items.Count = 0 Then Return

            Dim leftPad As Integer = 16
            Dim rightPad As Integer = 16
            Dim topPad As Integer = 48
            Dim bottomPad As Integer = 34
            Dim chartWidth As Integer = Math.Max(1, Width - leftPad - rightPad)
            Dim chartHeight As Integer = Math.Max(1, Height - topPad - bottomPad)

            Dim maxVal As Integer = 1
            For Each item In _items
                If item.Value > maxVal Then maxVal = item.Value
            Next

            Dim baselineY As Integer = topPad + chartHeight
            Using axisPen As New Pen(Theme.WarnaGaris, 1.0F)
                g.DrawLine(axisPen, leftPad, baselineY, leftPad + chartWidth, baselineY)
            End Using

            Dim slotWidth As Single = CSng(chartWidth) / CSng(_items.Count)
            Dim barWidth As Single = Math.Min(34.0F, Math.Max(12.0F, slotWidth * 0.52F))

            Using sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center}
                For i As Integer = 0 To _items.Count - 1
                    Dim item = _items(i)
                    Dim centerX As Single = leftPad + (i + 0.5F) * slotWidth
                    Dim barHeight As Single = If(item.Value <= 0, 0.0F, Math.Max(4.0F, CSng(item.Value) / CSng(maxVal) * (chartHeight - 18)))
                    Dim barX As Single = centerX - (barWidth / 2.0F)
                    Dim barY As Single = baselineY - barHeight

                    Dim barColor As Color = If(i = _items.Count - 1, Theme.WarnaHijauAksi, Theme.WarnaAksenBiru)
                    If barHeight > 0 Then
                        Using barBrush As New SolidBrush(barColor)
                            g.FillRectangle(barBrush, barX, barY, barWidth, barHeight)
                        End Using
                    End If

                    Using valBrush As New SolidBrush(Theme.WarnaTeks)
                        g.DrawString(item.Value.ToString(), Theme.FontKecil, valBrush, centerX, barY - 16.0F, sfCenter)
                    End Using

                    Using lblBrush As New SolidBrush(Theme.WarnaTeksRedup)
                        g.DrawString(item.Key, Theme.FontKecil, lblBrush, centerX, baselineY + 6.0F, sfCenter)
                    End Using
                Next
            End Using
        End Sub
    End Class
End Namespace
