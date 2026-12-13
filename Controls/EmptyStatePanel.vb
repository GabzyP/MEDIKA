Imports System.Drawing
Imports System.Windows.Forms
Imports KlinikRawatJalan.Helpers

Namespace Controls
    Public Class EmptyStatePanel
        Inherits TableLayoutPanel

        Private ReadOnly _picIlustrasi As PictureBox
        Private ReadOnly _lblKeterangan As Label
        Private _assetImage As Image

        Public Sub New(assetFileName As String, fallbackIcon As IconHelper.AppIcon, message As String, Optional imageWidth As Integer = 120, Optional imageHeight As Integer = 90)
            MyBase.New()
            DoubleBuffered = True
            BackColor = Theme.WarnaPermukaan
            Dock = DockStyle.Fill
            Margin = New Padding(0)
            Padding = New Padding(12)
            ColumnCount = 1
            RowCount = 2
            ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            RowStyles.Add(New RowStyle(SizeType.Percent, 62.0F))
            RowStyles.Add(New RowStyle(SizeType.Percent, 38.0F))
            Visible = False

            Dim dpiScale As Single = Math.Max(1.0F, CSng(DeviceDpi) / 96.0F)
            Dim scaledW As Integer = CInt(Math.Round(imageWidth * dpiScale))
            Dim scaledH As Integer = CInt(Math.Round(imageHeight * dpiScale))

            Dim loaded As Image = IconHelper.LoadAssetImage(assetFileName)
            If loaded Is Nothing Then loaded = IconHelper.LoadAssetImage("empty_state.png")
            _assetImage = If(loaded, IconHelper.GetIconBitmap(fallbackIcon, Theme.WarnaAksenHijau, 48))

            _picIlustrasi = New PictureBox() With {
                .Anchor = AnchorStyles.Bottom,
                .BackColor = Color.Transparent,
                .Size = New Size(scaledW, scaledH),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Image = _assetImage,
                .Margin = New Padding(0, 0, 0, 6),
                .TabStop = False
            }

            _lblKeterangan = New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontBiasa,
                .ForeColor = Theme.WarnaTeksRedup,
                .Text = message,
                .TextAlign = ContentAlignment.TopCenter
            }

            Controls.Add(_picIlustrasi, 0, 0)
            Controls.Add(_lblKeterangan, 0, 1)
        End Sub

        Public Sub ReleaseImage()
            If _picIlustrasi IsNot Nothing Then
                _picIlustrasi.Image = Nothing
            End If
            If _assetImage IsNot Nothing Then
                _assetImage.Dispose()
                _assetImage = Nothing
            End If
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                ReleaseImage()
            End If
            MyBase.Dispose(disposing)
        End Sub
    End Class
End Namespace
