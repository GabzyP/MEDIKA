Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmDisplayAntrean
        Inherits System.Windows.Forms.Form

        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then components.Dispose()
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            components = New System.ComponentModel.Container()
            tlpRoot = New TableLayoutPanel()
            pnlHeader = New Panel()
            picLogo = New PictureBox()
            lblJudul = New Label()
            lblJam = New Label()
            btnFullscreen = New Guna2Button()
            pnlBannerWrap = New Panel()
            pnlBanner = New RoundedPanel()
            tlpBanner = New TableLayoutPanel()
            lblBannerCaption = New Label()
            lblBannerNomor = New Label()
            lblBannerPasien = New Label()
            lblBannerDetail = New Label()
            tlpPoli = New TableLayoutPanel()
            tmrJam = New Timer(components)
            tmrRefresh = New Timer(components)
            CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
            tlpRoot.SuspendLayout()
            pnlHeader.SuspendLayout()
            pnlBannerWrap.SuspendLayout()
            pnlBanner.SuspendLayout()
            tlpBanner.SuspendLayout()
            SuspendLayout()

            ' tlpRoot
            tlpRoot.ColumnCount = 1
            tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpRoot.Controls.Add(pnlHeader, 0, 0)
            tlpRoot.Controls.Add(pnlBannerWrap, 0, 1)
            tlpRoot.Controls.Add(tlpPoli, 0, 2)
            tlpRoot.Dock = DockStyle.Fill
            tlpRoot.Margin = New Padding(0)
            tlpRoot.Name = "tlpRoot"
            tlpRoot.RowCount = 3
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 76.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 200.0F))
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpRoot.Size = New Size(1120, 680)
            tlpRoot.TabIndex = 0

            ' pnlHeader
            pnlHeader.Controls.Add(btnFullscreen)
            pnlHeader.Controls.Add(lblJam)
            pnlHeader.Controls.Add(lblJudul)
            pnlHeader.Controls.Add(picLogo)
            pnlHeader.Dock = DockStyle.Fill
            pnlHeader.Margin = New Padding(0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Size = New Size(1120, 76)
            pnlHeader.TabIndex = 0

            picLogo.BackColor = Color.Transparent
            picLogo.Location = New Point(24, 20)
            picLogo.Name = "picLogo"
            picLogo.Size = New Size(36, 36)
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage
            picLogo.TabIndex = 0
            picLogo.TabStop = False

            lblJudul.AutoSize = True
            lblJudul.BackColor = Color.Transparent
            lblJudul.Location = New Point(68, 20)
            lblJudul.Name = "lblJudul"
            lblJudul.Size = New Size(340, 36)
            lblJudul.TabIndex = 1
            lblJudul.Text = "MEDIKA — LAYAR ANTREAN"

            lblJam.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblJam.AutoSize = False
            lblJam.BackColor = Color.Transparent
            lblJam.Location = New Point(520, 22)
            lblJam.Name = "lblJam"
            lblJam.Size = New Size(370, 32)
            lblJam.TabIndex = 2
            lblJam.Text = "-"
            lblJam.TextAlign = ContentAlignment.MiddleRight

            btnFullscreen.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnFullscreen.Location = New Point(906, 20)
            btnFullscreen.Name = "btnFullscreen"
            btnFullscreen.Size = New Size(190, 36)
            btnFullscreen.TabIndex = 3
            btnFullscreen.Text = "Layar Penuh (F11)"

            ' pnlBannerWrap
            pnlBannerWrap.Controls.Add(pnlBanner)
            pnlBannerWrap.Dock = DockStyle.Fill
            pnlBannerWrap.Margin = New Padding(0)
            pnlBannerWrap.Name = "pnlBannerWrap"
            pnlBannerWrap.Padding = New Padding(24, 18, 24, 8)
            pnlBannerWrap.Size = New Size(1120, 200)
            pnlBannerWrap.TabIndex = 1

            ' pnlBanner
            pnlBanner.AccentWidth = 8
            pnlBanner.Controls.Add(tlpBanner)
            pnlBanner.Dock = DockStyle.Fill
            pnlBanner.Name = "pnlBanner"
            pnlBanner.Padding = New Padding(28, 16, 28, 16)
            pnlBanner.Size = New Size(1072, 174)
            pnlBanner.TabIndex = 0

            ' tlpBanner
            tlpBanner.BackColor = Color.Transparent
            tlpBanner.ColumnCount = 2
            tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 320.0F))
            tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpBanner.Controls.Add(lblBannerCaption, 0, 0)
            tlpBanner.Controls.Add(lblBannerNomor, 0, 1)
            tlpBanner.Controls.Add(lblBannerPasien, 1, 0)
            tlpBanner.Controls.Add(lblBannerDetail, 1, 1)
            tlpBanner.Dock = DockStyle.Fill
            tlpBanner.Name = "tlpBanner"
            tlpBanner.RowCount = 2
            tlpBanner.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))
            tlpBanner.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
            tlpBanner.SetRowSpan(lblBannerNomor, 1)

            lblBannerCaption.BackColor = Color.Transparent
            lblBannerCaption.Dock = DockStyle.Fill
            lblBannerCaption.Name = "lblBannerCaption"
            lblBannerCaption.TabIndex = 0
            lblBannerCaption.Text = "SEDANG DIPANGGIL / DILAYANI"
            lblBannerCaption.TextAlign = ContentAlignment.BottomCenter

            lblBannerNomor.BackColor = Color.Transparent
            lblBannerNomor.Dock = DockStyle.Fill
            lblBannerNomor.Name = "lblBannerNomor"
            lblBannerNomor.TabIndex = 1
            lblBannerNomor.Text = "-"
            lblBannerNomor.TextAlign = ContentAlignment.MiddleCenter

            lblBannerPasien.BackColor = Color.Transparent
            lblBannerPasien.Dock = DockStyle.Fill
            lblBannerPasien.Name = "lblBannerPasien"
            lblBannerPasien.Padding = New Padding(20, 0, 0, 0)
            lblBannerPasien.TabIndex = 2
            lblBannerPasien.Text = "Menunggu panggilan berikutnya"
            lblBannerPasien.TextAlign = ContentAlignment.BottomLeft

            lblBannerDetail.BackColor = Color.Transparent
            lblBannerDetail.Dock = DockStyle.Fill
            lblBannerDetail.Name = "lblBannerDetail"
            lblBannerDetail.Padding = New Padding(20, 4, 0, 0)
            lblBannerDetail.TabIndex = 3
            lblBannerDetail.Text = "Silakan menunggu nomor antrean Anda dipanggil"
            lblBannerDetail.TextAlign = ContentAlignment.TopLeft

            ' tlpPoli
            tlpPoli.ColumnCount = 3
            tlpPoli.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
            tlpPoli.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
            tlpPoli.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
            tlpPoli.Dock = DockStyle.Fill
            tlpPoli.Margin = New Padding(0)
            tlpPoli.Name = "tlpPoli"
            tlpPoli.Padding = New Padding(16, 8, 16, 16)
            tlpPoli.RowCount = 2
            tlpPoli.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            tlpPoli.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            tlpPoli.Size = New Size(1120, 404)
            tlpPoli.TabIndex = 2

            ' Timers
            tmrJam.Interval = 1000
            tmrRefresh.Interval = 10000

            ' FrmDisplayAntrean
            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1120, 680)
            Controls.Add(tlpRoot)
            Font = New Font("Segoe UI", 10.0F)
            KeyPreview = True
            MinimumSize = New Size(1024, 640)
            Name = "FrmDisplayAntrean"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Medika — Layar Antrean"

            CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
            tlpBanner.ResumeLayout(False)
            pnlBanner.ResumeLayout(False)
            pnlBannerWrap.ResumeLayout(False)
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            tlpRoot.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpRoot As TableLayoutPanel
        Friend WithEvents pnlHeader As Panel
        Friend WithEvents picLogo As PictureBox
        Friend WithEvents lblJudul As Label
        Friend WithEvents lblJam As Label
        Friend WithEvents btnFullscreen As Guna2Button
        Friend WithEvents pnlBannerWrap As Panel
        Friend WithEvents pnlBanner As RoundedPanel
        Friend WithEvents tlpBanner As TableLayoutPanel
        Friend WithEvents lblBannerCaption As Label
        Friend WithEvents lblBannerNomor As Label
        Friend WithEvents lblBannerPasien As Label
        Friend WithEvents lblBannerDetail As Label
        Friend WithEvents tlpPoli As TableLayoutPanel
        Friend WithEvents tmrJam As Timer
        Friend WithEvents tmrRefresh As Timer
    End Class
End Namespace
