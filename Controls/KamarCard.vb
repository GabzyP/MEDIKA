Imports KlinikRawatJalan.Helpers
Imports System.ComponentModel
Imports System.Globalization

Namespace Controls
    Public Class KamarCard
        Inherits RoundedPanel

        Public Event CardClicked(sender As Object, e As EventArgs)

        Private ReadOnly _idKamar As Integer
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property IdKamar As Integer
            Get
                Return _idKamar
            End Get
        End Property

        Public Sub New(idKamar As Integer, kodeKamar As String, namaKamar As String, kelas As String, terisi As Integer, kapasitas As Integer, tarifPerHari As Decimal, Optional cardWidth As Integer = 220, Optional cardHeight As Integer = 122)
            _idKamar = idKamar

            Dim statusBack As Color
            Dim statusFore As Color
            Dim statusText As String
            If terisi >= kapasitas Then
                statusBack = Theme.WarnaStatusBatalLatar
                statusFore = Theme.WarnaBahaya
                statusText = $"Penuh ({terisi}/{kapasitas} bed)"
            ElseIf terisi > 0 AndAlso (terisi * 2 >= kapasitas OrElse kapasitas - terisi = 1) Then
                statusBack = Theme.WarnaStatusMenungguLatar
                statusFore = Theme.WarnaPeringatan
                statusText = $"Terisi {terisi}/{kapasitas} bed"
            Else
                statusBack = Theme.WarnaStatusSelesaiLatar
                statusFore = Theme.WarnaHijauAksi
                statusText = $"Terisi {terisi}/{kapasitas} bed"
            End If

            Size = New Size(Math.Max(200, cardWidth), Math.Max(122, cardHeight))
            Margin = New Padding(0, 0, 10, 10)
            Padding = New Padding(0)
            CornerRadius = Theme.RadiusSedang
            FillColor = Theme.WarnaPermukaan
            BorderColor = statusFore
            BorderThickness = 1
            AccentColor = statusFore
            AccentWidth = 5
            Cursor = Cursors.Hand

            Dim layout As New TableLayoutPanel() With {
                .ColumnCount = 1,
                .RowCount = 4,
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0),
                .Padding = New Padding(12, 8, 10, 8),
                .Cursor = Cursors.Hand
            }
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 26.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 24.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 22.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 28.0F))

            Dim lblKodeNama As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontBiasaBold,
                .ForeColor = Theme.WarnaUtama,
                .Margin = New Padding(0),
                .Text = $"{kodeKamar} · {namaKamar}",
                .TextAlign = ContentAlignment.MiddleLeft,
                .Cursor = Cursors.Hand
            }

            Dim lblKelas As New Label() With {
                .AutoSize = True,
                .Anchor = AnchorStyles.Left,
                .BackColor = Theme.WarnaStatusBiruLatar,
                .ForeColor = Theme.WarnaAksenBiru,
                .Font = Theme.FontKecilBold,
                .Margin = New Padding(0, 1, 0, 1),
                .Padding = New Padding(6, 2, 6, 2),
                .Text = kelas,
                .Cursor = Cursors.Hand
            }

            Dim lblTarif As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecil,
                .ForeColor = Theme.WarnaTeksRedup,
                .Margin = New Padding(0),
                .Text = $"{tarifPerHari.ToString("C0", _idCulture)} / hari",
                .TextAlign = ContentAlignment.MiddleLeft,
                .Cursor = Cursors.Hand
            }

            Dim lblStatus As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = statusBack,
                .ForeColor = statusFore,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecilBold,
                .Margin = New Padding(0, 2, 0, 0),
                .Text = statusText,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Cursor = Cursors.Hand
            }

            layout.Controls.Add(lblKodeNama, 0, 0)
            layout.Controls.Add(lblKelas, 0, 1)
            layout.Controls.Add(lblTarif, 0, 2)
            layout.Controls.Add(lblStatus, 0, 3)
            Controls.Add(layout)

            WireClickRecursive(Me)
        End Sub

        Private Sub WireClickRecursive(ctrl As Control)
            AddHandler ctrl.Click, AddressOf RaiseCardClicked
            For Each child As Control In ctrl.Controls
                WireClickRecursive(child)
            Next
        End Sub

        Private Sub RaiseCardClicked(sender As Object, e As EventArgs)
            RaiseEvent CardClicked(Me, EventArgs.Empty)
        End Sub
    End Class
End Namespace
