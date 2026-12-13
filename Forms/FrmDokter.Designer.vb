Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDokter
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
            components = New ComponentModel.Container()
            Dim CustomizableEdges1 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges2 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges3 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges4 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges5 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges6 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges7 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges8 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges9 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges10 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges11 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            Dim CustomizableEdges12 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Suite.CustomizableEdges()
            tlpMain = New TableLayoutPanel()
            tlpKiri = New TableLayoutPanel()
            pnlGridAtas = New RoundedPanel()
            tlpFilter = New TableLayoutPanel()
            lblCari = New Label()
            txtCari = New TextBox()
            lblFilterPoli = New Label()
            cmbFilterPoli = New ComboBox()
            pnlDaftarDokter = New RoundedPanel()
            lblKosong = New Label()
            flpDokter = New FlowLayoutPanel()
            pnlEditor = New RoundedPanel()
            tlpEditor = New TableLayoutPanel()
            lblJudulEditor = New Label()
            tlpFoto = New TableLayoutPanel()
            picFotoDokter = New PictureBox()
            tlpFotoActions = New TableLayoutPanel()
            lblFotoDokter = New Label()
            btnPilihFoto = New Guna2Button()
            btnHapusFoto = New Guna2Button()
            lblNamaDokter = New Label()
            txtNamaDokter = New TextBox()
            lblPoli = New Label()
            cmbPoli = New ComboBox()
            lblJadwalHari = New Label()
            txtJadwalHari = New TextBox()
            tlpJam = New TableLayoutPanel()
            lblJamMulai = New Label()
            lblJamSelesai = New Label()
            txtJamMulai = New TextBox()
            txtJamSelesai = New TextBox()
            chkAktif = New CheckBox()
            tlpTombol = New TableLayoutPanel()
            btnSimpan = New Guna2Button()
            btnUbah = New Guna2Button()
            btnHapus = New Guna2Button()
            btnBersihkan = New Guna2Button()
            errDokter = New ErrorProvider(components)
            dlgPilihFoto = New OpenFileDialog()
            tlpMain.SuspendLayout()
            tlpKiri.SuspendLayout()
            pnlGridAtas.SuspendLayout()
            tlpFilter.SuspendLayout()
            pnlDaftarDokter.SuspendLayout()
            pnlEditor.SuspendLayout()
            tlpEditor.SuspendLayout()
            tlpFoto.SuspendLayout()
            CType(picFotoDokter, ComponentModel.ISupportInitialize).BeginInit()
            tlpFotoActions.SuspendLayout()
            tlpJam.SuspendLayout()
            tlpTombol.SuspendLayout()
            CType(errDokter, ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()
            ' 
            ' tlpMain
            ' 
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 360F))
            tlpMain.Controls.Add(tlpKiri, 0, 0)
            tlpMain.Controls.Add(pnlEditor, 1, 0)
            tlpMain.Dock = DockStyle.Fill
            tlpMain.Location = New Point(0, 0)
            tlpMain.Margin = New Padding(0)
            tlpMain.Name = "tlpMain"
            tlpMain.RowCount = 1
            tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
            tlpMain.Size = New Size(1160, 640)
            tlpMain.TabIndex = 0
            ' 
            ' tlpKiri
            ' 
            tlpKiri.ColumnCount = 1
            tlpKiri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpKiri.Controls.Add(pnlGridAtas, 0, 0)
            tlpKiri.Controls.Add(pnlDaftarDokter, 0, 1)
            tlpKiri.Dock = DockStyle.Fill
            tlpKiri.Location = New Point(0, 0)
            tlpKiri.Margin = New Padding(0, 0, 16, 0)
            tlpKiri.Name = "tlpKiri"
            tlpKiri.RowCount = 2
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 64F))
            tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
            tlpKiri.Size = New Size(784, 640)
            tlpKiri.TabIndex = 0
            ' 
            ' pnlGridAtas
            ' 
            pnlGridAtas.BackColor = Color.Transparent
            pnlGridAtas.Controls.Add(tlpFilter)
            pnlGridAtas.Dock = DockStyle.Fill
            pnlGridAtas.Location = New Point(0, 0)
            pnlGridAtas.Margin = New Padding(0, 0, 0, 12)
            pnlGridAtas.Name = "pnlGridAtas"
            pnlGridAtas.Padding = New Padding(12, 8, 12, 8)
            pnlGridAtas.Size = New Size(784, 52)
            pnlGridAtas.TabIndex = 0
            ' 
            ' tlpFilter
            ' 
            tlpFilter.ColumnCount = 4
            tlpFilter.ColumnStyles.Add(New ColumnStyle())
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpFilter.ColumnStyles.Add(New ColumnStyle())
            tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 196F))
            tlpFilter.Controls.Add(lblCari, 0, 0)
            tlpFilter.Controls.Add(txtCari, 1, 0)
            tlpFilter.Controls.Add(lblFilterPoli, 2, 0)
            tlpFilter.Controls.Add(cmbFilterPoli, 3, 0)
            tlpFilter.Dock = DockStyle.Fill
            tlpFilter.Location = New Point(12, 8)
            tlpFilter.Name = "tlpFilter"
            tlpFilter.RowCount = 1
            tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
            tlpFilter.Size = New Size(760, 36)
            tlpFilter.TabIndex = 0
            ' 
            ' lblCari
            ' 
            lblCari.Anchor = AnchorStyles.Left
            lblCari.AutoSize = True
            lblCari.BackColor = Color.Transparent
            lblCari.Location = New Point(0, 4)
            lblCari.Margin = New Padding(0, 0, 8, 0)
            lblCari.Name = "lblCari"
            lblCari.Size = New Size(46, 28)
            lblCari.TabIndex = 0
            lblCari.Text = "Cari"
            ' 
            ' txtCari
            ' 
            txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            txtCari.Location = New Point(54, 4)
            txtCari.Margin = New Padding(0, 4, 16, 4)
            txtCari.Name = "txtCari"
            txtCari.PlaceholderText = "Nama dokter..."
            txtCari.Size = New Size(442, 34)
            txtCari.TabIndex = 1
            ' 
            ' lblFilterPoli
            ' 
            lblFilterPoli.Anchor = AnchorStyles.Left
            lblFilterPoli.AutoSize = True
            lblFilterPoli.BackColor = Color.Transparent
            lblFilterPoli.Location = New Point(512, 4)
            lblFilterPoli.Margin = New Padding(0, 0, 8, 0)
            lblFilterPoli.Name = "lblFilterPoli"
            lblFilterPoli.Size = New Size(44, 28)
            lblFilterPoli.TabIndex = 2
            lblFilterPoli.Text = "Poli"
            ' 
            ' cmbFilterPoli
            ' 
            cmbFilterPoli.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterPoli.Location = New Point(564, 4)
            cmbFilterPoli.Margin = New Padding(0, 4, 0, 4)
            cmbFilterPoli.Name = "cmbFilterPoli"
            cmbFilterPoli.Size = New Size(196, 36)
            cmbFilterPoli.TabIndex = 3
            ' 
            ' pnlDaftarDokter
            ' 
            pnlDaftarDokter.BackColor = Color.Transparent
            pnlDaftarDokter.Controls.Add(lblKosong)
            pnlDaftarDokter.Controls.Add(flpDokter)
            pnlDaftarDokter.Dock = DockStyle.Fill
            pnlDaftarDokter.Location = New Point(0, 64)
            pnlDaftarDokter.Margin = New Padding(0)
            pnlDaftarDokter.Name = "pnlDaftarDokter"
            pnlDaftarDokter.Padding = New Padding(12)
            pnlDaftarDokter.Size = New Size(784, 576)
            pnlDaftarDokter.TabIndex = 1
            ' 
            ' lblKosong
            ' 
            lblKosong.BackColor = Color.Transparent
            lblKosong.Dock = DockStyle.Fill
            lblKosong.Location = New Point(12, 12)
            lblKosong.Name = "lblKosong"
            lblKosong.Size = New Size(760, 552)
            lblKosong.TabIndex = 1
            lblKosong.Text = "Tidak ada dokter yang sesuai filter."
            lblKosong.TextAlign = ContentAlignment.MiddleCenter
            lblKosong.Visible = False
            ' 
            ' flpDokter
            ' 
            flpDokter.AutoScroll = True
            flpDokter.Dock = DockStyle.Fill
            flpDokter.Location = New Point(12, 12)
            flpDokter.Name = "flpDokter"
            flpDokter.Padding = New Padding(4)
            flpDokter.Size = New Size(760, 552)
            flpDokter.TabIndex = 0
            ' 
            ' pnlEditor
            ' 
            pnlEditor.AutoScroll = True
            pnlEditor.BackColor = Color.Transparent
            pnlEditor.Controls.Add(tlpEditor)
            pnlEditor.Dock = DockStyle.Fill
            pnlEditor.Location = New Point(800, 0)
            pnlEditor.Margin = New Padding(0)
            pnlEditor.Name = "pnlEditor"
            pnlEditor.Padding = New Padding(16, 14, 18, 16)
            pnlEditor.Size = New Size(360, 640)
            pnlEditor.TabIndex = 1
            ' 
            ' tlpEditor
            ' 
            tlpEditor.AutoSize = True
            tlpEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpEditor.BackColor = Color.Transparent
            tlpEditor.ColumnCount = 1
            tlpEditor.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpEditor.Controls.Add(lblJudulEditor, 0, 0)
            tlpEditor.Controls.Add(tlpFoto, 0, 1)
            tlpEditor.Controls.Add(lblNamaDokter, 0, 2)
            tlpEditor.Controls.Add(txtNamaDokter, 0, 3)
            tlpEditor.Controls.Add(lblPoli, 0, 4)
            tlpEditor.Controls.Add(cmbPoli, 0, 5)
            tlpEditor.Controls.Add(lblJadwalHari, 0, 6)
            tlpEditor.Controls.Add(txtJadwalHari, 0, 7)
            tlpEditor.Controls.Add(tlpJam, 0, 8)
            tlpEditor.Controls.Add(chkAktif, 0, 9)
            tlpEditor.Controls.Add(tlpTombol, 0, 10)
            tlpEditor.Dock = DockStyle.Top
            tlpEditor.Location = New Point(16, 14)
            tlpEditor.Margin = New Padding(0)
            tlpEditor.Name = "tlpEditor"
            tlpEditor.RowCount = 11
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.RowStyles.Add(New RowStyle())
            tlpEditor.Size = New Size(326, 610)
            tlpEditor.TabIndex = 0
            ' 
            ' lblJudulEditor
            ' 
            lblJudulEditor.AutoSize = True
            lblJudulEditor.BackColor = Color.Transparent
            lblJudulEditor.Location = New Point(0, 0)
            lblJudulEditor.Margin = New Padding(0, 0, 0, 12)
            lblJudulEditor.Name = "lblJudulEditor"
            lblJudulEditor.Size = New Size(128, 28)
            lblJudulEditor.TabIndex = 0
            lblJudulEditor.Text = "Detail Dokter"
            ' 
            ' tlpFoto
            ' 
            tlpFoto.AutoSize = True
            tlpFoto.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpFoto.BackColor = Color.Transparent
            tlpFoto.ColumnCount = 2
            tlpFoto.ColumnStyles.Add(New ColumnStyle())
            tlpFoto.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpFoto.Controls.Add(picFotoDokter, 0, 0)
            tlpFoto.Controls.Add(tlpFotoActions, 1, 0)
            tlpFoto.Dock = DockStyle.Top
            tlpFoto.Location = New Point(0, 40)
            tlpFoto.Margin = New Padding(0, 0, 0, 14)
            tlpFoto.Name = "tlpFoto"
            tlpFoto.RowCount = 1
            tlpFoto.RowStyles.Add(New RowStyle())
            tlpFoto.Size = New Size(326, 104)
            tlpFoto.TabIndex = 1
            ' 
            ' picFotoDokter
            ' 
            picFotoDokter.BorderStyle = BorderStyle.FixedSingle
            picFotoDokter.Location = New Point(0, 2)
            picFotoDokter.Margin = New Padding(0, 2, 12, 0)
            picFotoDokter.Name = "picFotoDokter"
            picFotoDokter.Size = New Size(86, 86)
            picFotoDokter.SizeMode = PictureBoxSizeMode.Zoom
            picFotoDokter.TabIndex = 0
            picFotoDokter.TabStop = False
            ' 
            ' tlpFotoActions
            ' 
            tlpFotoActions.AutoSize = True
            tlpFotoActions.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpFotoActions.BackColor = Color.Transparent
            tlpFotoActions.ColumnCount = 1
            tlpFotoActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpFotoActions.Controls.Add(lblFotoDokter, 0, 0)
            tlpFotoActions.Controls.Add(btnPilihFoto, 0, 1)
            tlpFotoActions.Controls.Add(btnHapusFoto, 0, 2)
            tlpFotoActions.Dock = DockStyle.Fill
            tlpFotoActions.Location = New Point(98, 0)
            tlpFotoActions.Margin = New Padding(0)
            tlpFotoActions.Name = "tlpFotoActions"
            tlpFotoActions.RowCount = 3
            tlpFotoActions.RowStyles.Add(New RowStyle())
            tlpFotoActions.RowStyles.Add(New RowStyle())
            tlpFotoActions.RowStyles.Add(New RowStyle())
            tlpFotoActions.Size = New Size(228, 104)
            tlpFotoActions.TabIndex = 1
            ' 
            ' lblFotoDokter
            ' 
            lblFotoDokter.AutoSize = True
            lblFotoDokter.BackColor = Color.Transparent
            lblFotoDokter.Location = New Point(0, 0)
            lblFotoDokter.Margin = New Padding(0, 0, 0, 6)
            lblFotoDokter.Name = "lblFotoDokter"
            lblFotoDokter.Size = New Size(104, 28)
            lblFotoDokter.TabIndex = 0
            lblFotoDokter.Text = "Foto Profil"
            ' 
            ' btnPilihFoto
            ' 
            btnPilihFoto.CustomizableEdges = CustomizableEdges1
            btnPilihFoto.Dock = DockStyle.Top
            btnPilihFoto.Font = New Font("Segoe UI", 9F)
            btnPilihFoto.ForeColor = Color.White
            btnPilihFoto.Location = New Point(0, 34)
            btnPilihFoto.Margin = New Padding(0, 0, 0, 6)
            btnPilihFoto.Name = "btnPilihFoto"
            btnPilihFoto.ShadowDecoration.CustomizableEdges = CustomizableEdges2
            btnPilihFoto.Size = New Size(228, 32)
            btnPilihFoto.TabIndex = 1
            btnPilihFoto.Text = "Pilih Foto"
            ' 
            ' btnHapusFoto
            ' 
            btnHapusFoto.CustomizableEdges = CustomizableEdges3
            btnHapusFoto.Dock = DockStyle.Top
            btnHapusFoto.Font = New Font("Segoe UI", 9F)
            btnHapusFoto.ForeColor = Color.White
            btnHapusFoto.Location = New Point(0, 72)
            btnHapusFoto.Margin = New Padding(0)
            btnHapusFoto.Name = "btnHapusFoto"
            btnHapusFoto.ShadowDecoration.CustomizableEdges = CustomizableEdges4
            btnHapusFoto.Size = New Size(228, 32)
            btnHapusFoto.TabIndex = 2
            btnHapusFoto.Text = "Hapus Foto"
            ' 
            ' lblNamaDokter
            ' 
            lblNamaDokter.AutoSize = True
            lblNamaDokter.BackColor = Color.Transparent
            lblNamaDokter.Location = New Point(0, 158)
            lblNamaDokter.Margin = New Padding(0, 0, 0, 5)
            lblNamaDokter.Name = "lblNamaDokter"
            lblNamaDokter.Size = New Size(129, 28)
            lblNamaDokter.TabIndex = 2
            lblNamaDokter.Text = "Nama Dokter"
            ' 
            ' txtNamaDokter
            ' 
            txtNamaDokter.Dock = DockStyle.Top
            txtNamaDokter.Location = New Point(0, 191)
            txtNamaDokter.Margin = New Padding(0, 0, 0, 12)
            txtNamaDokter.Name = "txtNamaDokter"
            txtNamaDokter.Size = New Size(326, 34)
            txtNamaDokter.TabIndex = 3
            ' 
            ' lblPoli
            ' 
            lblPoli.AutoSize = True
            lblPoli.BackColor = Color.Transparent
            lblPoli.Location = New Point(0, 237)
            lblPoli.Margin = New Padding(0, 0, 0, 5)
            lblPoli.Name = "lblPoli"
            lblPoli.Size = New Size(44, 28)
            lblPoli.TabIndex = 4
            lblPoli.Text = "Poli"
            ' 
            ' cmbPoli
            ' 
            cmbPoli.Dock = DockStyle.Top
            cmbPoli.DropDownStyle = ComboBoxStyle.DropDownList
            cmbPoli.Location = New Point(0, 270)
            cmbPoli.Margin = New Padding(0, 0, 0, 12)
            cmbPoli.Name = "cmbPoli"
            cmbPoli.Size = New Size(326, 36)
            cmbPoli.TabIndex = 5
            ' 
            ' lblJadwalHari
            ' 
            lblJadwalHari.AutoSize = True
            lblJadwalHari.BackColor = Color.Transparent
            lblJadwalHari.Location = New Point(0, 318)
            lblJadwalHari.Margin = New Padding(0, 0, 0, 5)
            lblJadwalHari.Name = "lblJadwalHari"
            lblJadwalHari.Size = New Size(111, 28)
            lblJadwalHari.TabIndex = 6
            lblJadwalHari.Text = "Jadwal Hari"
            ' 
            ' txtJadwalHari
            ' 
            txtJadwalHari.Dock = DockStyle.Top
            txtJadwalHari.Location = New Point(0, 351)
            txtJadwalHari.Margin = New Padding(0, 0, 0, 12)
            txtJadwalHari.Name = "txtJadwalHari"
            txtJadwalHari.PlaceholderText = "Senin-Jumat"
            txtJadwalHari.Size = New Size(326, 34)
            txtJadwalHari.TabIndex = 7
            ' 
            ' tlpJam
            ' 
            tlpJam.AutoSize = True
            tlpJam.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpJam.BackColor = Color.Transparent
            tlpJam.ColumnCount = 2
            tlpJam.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
            tlpJam.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
            tlpJam.Controls.Add(lblJamMulai, 0, 0)
            tlpJam.Controls.Add(lblJamSelesai, 1, 0)
            tlpJam.Controls.Add(txtJamMulai, 0, 1)
            tlpJam.Controls.Add(txtJamSelesai, 1, 1)
            tlpJam.Dock = DockStyle.Top
            tlpJam.Location = New Point(0, 397)
            tlpJam.Margin = New Padding(0, 0, 0, 12)
            tlpJam.Name = "tlpJam"
            tlpJam.RowCount = 2
            tlpJam.RowStyles.Add(New RowStyle())
            tlpJam.RowStyles.Add(New RowStyle())
            tlpJam.Size = New Size(326, 67)
            tlpJam.TabIndex = 8
            ' 
            ' lblJamMulai
            ' 
            lblJamMulai.AutoSize = True
            lblJamMulai.BackColor = Color.Transparent
            lblJamMulai.Location = New Point(0, 0)
            lblJamMulai.Margin = New Padding(0, 0, 6, 5)
            lblJamMulai.Name = "lblJamMulai"
            lblJamMulai.Size = New Size(100, 28)
            lblJamMulai.TabIndex = 0
            lblJamMulai.Text = "Jam Mulai"
            ' 
            ' lblJamSelesai
            ' 
            lblJamSelesai.AutoSize = True
            lblJamSelesai.BackColor = Color.Transparent
            lblJamSelesai.Location = New Point(169, 0)
            lblJamSelesai.Margin = New Padding(6, 0, 0, 5)
            lblJamSelesai.Name = "lblJamSelesai"
            lblJamSelesai.Size = New Size(110, 28)
            lblJamSelesai.TabIndex = 1
            lblJamSelesai.Text = "Jam Selesai"
            ' 
            ' txtJamMulai
            ' 
            txtJamMulai.Dock = DockStyle.Top
            txtJamMulai.Location = New Point(0, 33)
            txtJamMulai.Margin = New Padding(0, 0, 6, 0)
            txtJamMulai.Name = "txtJamMulai"
            txtJamMulai.PlaceholderText = "08:00"
            txtJamMulai.Size = New Size(157, 34)
            txtJamMulai.TabIndex = 2
            ' 
            ' txtJamSelesai
            ' 
            txtJamSelesai.Dock = DockStyle.Top
            txtJamSelesai.Location = New Point(169, 33)
            txtJamSelesai.Margin = New Padding(6, 0, 0, 0)
            txtJamSelesai.Name = "txtJamSelesai"
            txtJamSelesai.PlaceholderText = "14:00"
            txtJamSelesai.Size = New Size(157, 34)
            txtJamSelesai.TabIndex = 3
            ' 
            ' chkAktif
            ' 
            chkAktif.AutoSize = True
            chkAktif.BackColor = Color.Transparent
            chkAktif.Checked = True
            chkAktif.CheckState = CheckState.Checked
            chkAktif.Location = New Point(0, 478)
            chkAktif.Margin = New Padding(0, 2, 0, 14)
            chkAktif.Name = "chkAktif"
            chkAktif.Size = New Size(144, 32)
            chkAktif.TabIndex = 9
            chkAktif.Text = "Dokter Aktif"
            chkAktif.UseVisualStyleBackColor = False
            ' 
            ' tlpTombol
            ' 
            tlpTombol.AutoSize = True
            tlpTombol.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpTombol.BackColor = Color.Transparent
            tlpTombol.ColumnCount = 2
            tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
            tlpTombol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
            tlpTombol.Controls.Add(btnSimpan, 0, 0)
            tlpTombol.Controls.Add(btnUbah, 1, 0)
            tlpTombol.Controls.Add(btnHapus, 0, 1)
            tlpTombol.Controls.Add(btnBersihkan, 1, 1)
            tlpTombol.Dock = DockStyle.Top
            tlpTombol.Location = New Point(0, 524)
            tlpTombol.Margin = New Padding(0, 0, 0, 6)
            tlpTombol.Name = "tlpTombol"
            tlpTombol.RowCount = 2
            tlpTombol.RowStyles.Add(New RowStyle())
            tlpTombol.RowStyles.Add(New RowStyle())
            tlpTombol.Size = New Size(326, 80)
            tlpTombol.TabIndex = 10
            ' 
            ' btnSimpan
            ' 
            btnSimpan.CustomizableEdges = CustomizableEdges5
            btnSimpan.Dock = DockStyle.Top
            btnSimpan.Font = New Font("Segoe UI", 9F)
            btnSimpan.ForeColor = Color.White
            btnSimpan.Location = New Point(0, 0)
            btnSimpan.Margin = New Padding(0, 0, 6, 8)
            btnSimpan.Name = "btnSimpan"
            btnSimpan.ShadowDecoration.CustomizableEdges = CustomizableEdges6
            btnSimpan.Size = New Size(157, 36)
            btnSimpan.TabIndex = 0
            btnSimpan.Text = "Simpan"
            ' 
            ' btnUbah
            ' 
            btnUbah.CustomizableEdges = CustomizableEdges7
            btnUbah.Dock = DockStyle.Top
            btnUbah.Enabled = False
            btnUbah.Font = New Font("Segoe UI", 9F)
            btnUbah.ForeColor = Color.White
            btnUbah.Location = New Point(169, 0)
            btnUbah.Margin = New Padding(6, 0, 0, 8)
            btnUbah.Name = "btnUbah"
            btnUbah.ShadowDecoration.CustomizableEdges = CustomizableEdges8
            btnUbah.Size = New Size(157, 36)
            btnUbah.TabIndex = 1
            btnUbah.Text = "Ubah"
            ' 
            ' btnHapus
            ' 
            btnHapus.CustomizableEdges = CustomizableEdges9
            btnHapus.Dock = DockStyle.Top
            btnHapus.Enabled = False
            btnHapus.Font = New Font("Segoe UI", 9F)
            btnHapus.ForeColor = Color.White
            btnHapus.Location = New Point(0, 44)
            btnHapus.Margin = New Padding(0, 0, 6, 0)
            btnHapus.Name = "btnHapus"
            btnHapus.ShadowDecoration.CustomizableEdges = CustomizableEdges10
            btnHapus.Size = New Size(157, 36)
            btnHapus.TabIndex = 2
            btnHapus.Text = "Hapus"
            ' 
            ' btnBersihkan
            ' 
            btnBersihkan.CustomizableEdges = CustomizableEdges11
            btnBersihkan.Dock = DockStyle.Top
            btnBersihkan.Font = New Font("Segoe UI", 9F)
            btnBersihkan.ForeColor = Color.White
            btnBersihkan.Location = New Point(169, 44)
            btnBersihkan.Margin = New Padding(6, 0, 0, 0)
            btnBersihkan.Name = "btnBersihkan"
            btnBersihkan.ShadowDecoration.CustomizableEdges = CustomizableEdges12
            btnBersihkan.Size = New Size(157, 36)
            btnBersihkan.TabIndex = 3
            btnBersihkan.Text = "Bersihkan"
            ' 
            ' errDokter
            ' 
            errDokter.ContainerControl = Me
            ' 
            ' dlgPilihFoto
            ' 
            dlgPilihFoto.Filter = "File Gambar (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
            dlgPilihFoto.Title = "Pilih Foto Profil Dokter"
            ' 
            ' FrmDokter
            ' 
            AutoScaleDimensions = New SizeF(11F, 28F)
            AutoScaleMode = AutoScaleMode.Font
            ClientSize = New Size(1160, 640)
            Controls.Add(tlpMain)
            Font = New Font("Segoe UI", 10F)
            MinimumSize = New Size(980, 600)
            Name = "FrmDokter"
            Text = "Medika — Data Dokter"
            tlpMain.ResumeLayout(False)
            tlpKiri.ResumeLayout(False)
            pnlGridAtas.ResumeLayout(False)
            tlpFilter.ResumeLayout(False)
            tlpFilter.PerformLayout()
            pnlDaftarDokter.ResumeLayout(False)
            pnlEditor.ResumeLayout(False)
            pnlEditor.PerformLayout()
            tlpEditor.ResumeLayout(False)
            tlpEditor.PerformLayout()
            tlpFoto.ResumeLayout(False)
            tlpFoto.PerformLayout()
            CType(picFotoDokter, ComponentModel.ISupportInitialize).EndInit()
            tlpFotoActions.ResumeLayout(False)
            tlpFotoActions.PerformLayout()
            tlpJam.ResumeLayout(False)
            tlpJam.PerformLayout()
            tlpTombol.ResumeLayout(False)
            CType(errDokter, ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents tlpKiri As TableLayoutPanel
    Friend WithEvents pnlGridAtas As RoundedPanel
    Friend WithEvents tlpFilter As TableLayoutPanel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterPoli As Label
    Friend WithEvents cmbFilterPoli As ComboBox
    Friend WithEvents pnlDaftarDokter As RoundedPanel
    Friend WithEvents flpDokter As FlowLayoutPanel
    Friend WithEvents lblKosong As Label
    Friend WithEvents pnlEditor As RoundedPanel
    Friend WithEvents tlpEditor As TableLayoutPanel
    Friend WithEvents lblJudulEditor As Label
    Friend WithEvents tlpFoto As TableLayoutPanel
    Friend WithEvents picFotoDokter As PictureBox
    Friend WithEvents tlpFotoActions As TableLayoutPanel
    Friend WithEvents lblFotoDokter As Label
    Friend WithEvents btnPilihFoto As Guna2Button
    Friend WithEvents btnHapusFoto As Guna2Button
    Friend WithEvents lblNamaDokter As Label
    Friend WithEvents txtNamaDokter As TextBox
    Friend WithEvents lblPoli As Label
    Friend WithEvents cmbPoli As ComboBox
    Friend WithEvents lblJadwalHari As Label
    Friend WithEvents txtJadwalHari As TextBox
    Friend WithEvents tlpJam As TableLayoutPanel
    Friend WithEvents lblJamMulai As Label
    Friend WithEvents txtJamMulai As TextBox
    Friend WithEvents lblJamSelesai As Label
    Friend WithEvents txtJamSelesai As TextBox
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents tlpTombol As TableLayoutPanel
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnUbah As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents errDokter As ErrorProvider
    Friend WithEvents dlgPilihFoto As OpenFileDialog
End Class
End Namespace
