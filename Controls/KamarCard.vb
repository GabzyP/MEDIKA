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

        Public Sub New(idKamar As Integer, kodeKamar As String, namaKamar As String, kelas As String, terisi As Integer, kapasitas As Integer, tarifPerHari As Decimal)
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

            Size = New Size(192, 102)
            Margin = New Padding(0, 0, 10, 8)
            CornerRadius = Theme.RadiusSedang
            FillColor = Theme.WarnaPermukaan
            BorderColor = statusFore
            BorderThickness = 1
            AccentColor = statusFore
            AccentWidth = 5
            Cursor = Cursors.Hand

            Dim lblKodeNama As New Label() With {
                .AutoSize = False,
                .BackColor = Color.Transparent,
                .Font = Theme.FontBiasaBold,
                .ForeColor = Theme.WarnaUtama,
                .Location = New Point(12, 8),
                .Size = New Size(172, 20),
                .Text = $"{kodeKamar} · {namaKamar}",
                .Cursor = Cursors.Hand
            }

            Dim lblKelas As New Label() With {
                .AutoSize = True,
                .BackColor = Theme.WarnaStatusBiruLatar,
                .ForeColor = Theme.WarnaAksenBiru,
                .Font = Theme.FontKecil,
                .Location = New Point(12, 32),
                .Padding = New Padding(5, 1, 5, 1),
                .Text = kelas,
                .Cursor = Cursors.Hand
            }

            Dim lblTarif As New Label() With {
                .AutoSize = False,
                .BackColor = Color.Transparent,
                .Font = Theme.FontKecil,
                .ForeColor = Theme.WarnaTeksRedup,
                .Location = New Point(12, 54),
                .Size = New Size(172, 18),
                .Text = $"{tarifPerHari.ToString("C0", _idCulture)} / hari",
                .Cursor = Cursors.Hand
            }

            Dim lblStatus As New Label() With {
                .AutoSize = False,
                .BackColor = statusBack,
                .ForeColor = statusFore,
                .Font = Theme.FontKecil,
                .Location = New Point(12, 74),
                .Size = New Size(170, 20),
                .Text = statusText,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Cursor = Cursors.Hand
            }

            Controls.Add(lblStatus)
            Controls.Add(lblTarif)
            Controls.Add(lblKelas)
            Controls.Add(lblKodeNama)

            AddHandler Me.Click, AddressOf RaiseCardClicked
            For Each child As Control In Controls
                AddHandler child.Click, AddressOf RaiseCardClicked
            Next
        End Sub

        Private Sub RaiseCardClicked(sender As Object, e As EventArgs)
            RaiseEvent CardClicked(Me, EventArgs.Empty)
        End Sub
    End Class
End Namespace
