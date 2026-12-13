Imports System.ComponentModel
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports KlinikRawatJalan.Helpers

Namespace Controls
    Public Class ObatCard
        Inherits RoundedPanel

        Public Event CardClicked(sender As Object, e As EventArgs)

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _idObat As Integer
        Private ReadOnly _picFoto As PictureBox
        Private ReadOnly _cardImage As Image
        Private _isSelected As Boolean
        Private _isHovered As Boolean

        Public Sub New(idObat As Integer, kodeObat As String, namaObat As String, satuan As String, stok As Integer, stokMin As Integer, harga As Decimal, tglKedaluwarsaIso As String, Optional fotoPath As String = "", Optional cardWidth As Integer = 178, Optional cardHeight As Integer = 184)
            MyBase.New()
            _idObat = idObat

            Dim hargaText As String = harga.ToString("C0", IdCulture)
            Dim stokColor As Color
            If stok <= 9 Then
                stokColor = Theme.WarnaBahaya
            ElseIf stok <= 24 Then
                stokColor = Theme.WarnaPeringatan
            Else
                stokColor = Theme.WarnaHijauAksi
            End If

            Dim loadedPhoto As Image = PhotoHelper.LoadPhoto(fotoPath)
            _cardImage = If(loadedPhoto, IconHelper.GetSatuanAssetImage(satuan))

            Size = New Size(Math.Max(150, cardWidth), Math.Max(180, cardHeight))
            Margin = New Padding(0, 0, 10, 10)
            Padding = New Padding(0)
            Cursor = Cursors.Hand
            Theme.StyleCard(Me)

            Dim rootLayout As New TableLayoutPanel() With {
                .ColumnCount = 1,
                .RowCount = 4,
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0),
                .Padding = New Padding(10, 10, 10, 10),
                .Cursor = Cursors.Hand
            }
            rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 58.0F))
            rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 16.0F))
            rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 11.0F))
            rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 15.0F))

            _picFoto = New PictureBox() With {
                .Dock = DockStyle.Fill,
                .BackColor = Theme.WarnaPanelLembut,
                .Image = _cardImage,
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Margin = New Padding(0, 0, 0, 6),
                .Cursor = Cursors.Hand
            }

            Dim lblNama As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontBiasaBold,
                .ForeColor = Theme.WarnaTeks,
                .Margin = New Padding(0),
                .Text = namaObat,
                .TextAlign = ContentAlignment.BottomLeft,
                .Cursor = Cursors.Hand
            }

            Dim lblSatuan As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecil,
                .ForeColor = Theme.WarnaTeksRedup,
                .Margin = New Padding(0, 0, 0, 2),
                .Text = If(satuan, String.Empty).Trim(),
                .TextAlign = ContentAlignment.TopLeft,
                .Cursor = Cursors.Hand
            }

            Dim footerLayout As New TableLayoutPanel() With {
                .ColumnCount = 2,
                .RowCount = 1,
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0),
                .Padding = New Padding(0),
                .Cursor = Cursors.Hand
            }
            footerLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 56.0F))
            footerLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 44.0F))
            footerLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            Dim lblHarga As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecilBold,
                .ForeColor = Theme.WarnaUtama,
                .Margin = New Padding(0),
                .Text = hargaText,
                .TextAlign = ContentAlignment.BottomLeft,
                .Cursor = Cursors.Hand
            }

            Dim lblStok As New Label() With {
                .AutoSize = False,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontKecilBold,
                .ForeColor = stokColor,
                .Margin = New Padding(0),
                .Text = $"Stok {stok.ToString(CultureInfo.InvariantCulture)}",
                .TextAlign = ContentAlignment.BottomRight,
                .Cursor = Cursors.Hand
            }

            footerLayout.Controls.Add(lblHarga, 0, 0)
            footerLayout.Controls.Add(lblStok, 1, 0)

            rootLayout.Controls.Add(_picFoto, 0, 0)
            rootLayout.Controls.Add(lblNama, 0, 1)
            rootLayout.Controls.Add(lblSatuan, 0, 2)
            rootLayout.Controls.Add(footerLayout, 0, 3)
            Controls.Add(rootLayout)

            WireInteractionRecursive(Me)
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                If _picFoto IsNot Nothing Then _picFoto.Image = Nothing
                If _cardImage IsNot Nothing Then _cardImage.Dispose()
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
    End Class
End Namespace
