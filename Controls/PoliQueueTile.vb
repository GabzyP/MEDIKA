Imports KlinikRawatJalan.Helpers

Namespace Controls
    Public Class PoliQueueTile
        Inherits RoundedPanel

        Public Sub New(poli As String, noAntrean As String, namaPasien As String, hasActive As Boolean)
            Dock = DockStyle.Fill
            Margin = New Padding(4)
            Padding = New Padding(0)
            CornerRadius = Theme.RadiusSedang
            FillColor = If(hasActive, Theme.WarnaStatusBiruLatar, Theme.WarnaPanelLembut)
            BorderColor = If(hasActive, Theme.WarnaAksenBiru, Theme.WarnaGaris)
            BorderThickness = 1

            Dim layout As New TableLayoutPanel() With {
                .ColumnCount = 1,
                .RowCount = 3,
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0),
                .Padding = New Padding(8, 5, 8, 5)
            }
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 30.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 42.0F))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 28.0F))

            Dim lblPoli As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecilBold,
                .ForeColor = If(hasActive, Theme.WarnaUtama, Theme.WarnaTeksRedup),
                .Margin = New Padding(0),
                .Text = poli,
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim lblNomor As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontDisplaySub,
                .ForeColor = If(hasActive, Theme.WarnaAksenBiru, Theme.WarnaTeksRedup),
                .Margin = New Padding(0),
                .Text = If(hasActive, noAntrean, "-"),
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim lblPasien As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecil,
                .ForeColor = If(hasActive, Theme.WarnaTeks, Theme.WarnaTeksRedup),
                .Margin = New Padding(0),
                .Text = If(hasActive, namaPasien, "Kosong"),
                .TextAlign = ContentAlignment.MiddleLeft
            }

            layout.Controls.Add(lblPoli, 0, 0)
            layout.Controls.Add(lblNomor, 0, 1)
            layout.Controls.Add(lblPasien, 0, 2)
            Controls.Add(layout)
        End Sub
    End Class
End Namespace
