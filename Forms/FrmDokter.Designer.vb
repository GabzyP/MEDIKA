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
        components = New System.ComponentModel.Container()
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
        lblJudulEditor = New Label()
        lblNamaDokter = New Label()
        txtNamaDokter = New TextBox()
        lblPoli = New Label()
        cmbPoli = New ComboBox()
        lblJadwalHari = New Label()
        txtJadwalHari = New TextBox()
        lblJamMulai = New Label()
        txtJamMulai = New TextBox()
        lblJamSelesai = New Label()
        txtJamSelesai = New TextBox()
        chkAktif = New CheckBox()
        btnSimpan = New Guna2Button()
        btnUbah = New Guna2Button()
        btnHapus = New Guna2Button()
        btnBersihkan = New Guna2Button()
        errDokter = New ErrorProvider(components)
        CType(errDokter, ComponentModel.ISupportInitialize).BeginInit()
        tlpMain.SuspendLayout()
        tlpKiri.SuspendLayout()
        pnlGridAtas.SuspendLayout()
        tlpFilter.SuspendLayout()
        pnlDaftarDokter.SuspendLayout()
        pnlEditor.SuspendLayout()
        SuspendLayout()

        ' tlpMain
        tlpMain.ColumnCount = 2
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 360.0F))
        tlpMain.Controls.Add(tlpKiri, 0, 0)
        tlpMain.Controls.Add(pnlEditor, 1, 0)
        tlpMain.Dock = DockStyle.Fill
        tlpMain.Margin = New Padding(0)
        tlpMain.Name = "tlpMain"
        tlpMain.RowCount = 1
        tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpMain.Size = New Size(1160, 640)
        tlpMain.TabIndex = 0

        ' tlpKiri
        tlpKiri.ColumnCount = 1
        tlpKiri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpKiri.Controls.Add(pnlGridAtas, 0, 0)
        tlpKiri.Controls.Add(pnlDaftarDokter, 0, 1)
        tlpKiri.Dock = DockStyle.Fill
        tlpKiri.Margin = New Padding(0, 0, 16, 0)
        tlpKiri.Name = "tlpKiri"
        tlpKiri.RowCount = 2
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0F))
        tlpKiri.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKiri.Size = New Size(784, 640)
        tlpKiri.TabIndex = 0

        ' pnlGridAtas
        pnlGridAtas.Controls.Add(tlpFilter)
        pnlGridAtas.Dock = DockStyle.Fill
        pnlGridAtas.Margin = New Padding(0, 0, 0, 12)
        pnlGridAtas.Name = "pnlGridAtas"
        pnlGridAtas.Padding = New Padding(12, 8, 12, 8)
        pnlGridAtas.Size = New Size(784, 52)
        pnlGridAtas.TabIndex = 0

        ' tlpFilter
        tlpFilter.ColumnCount = 4
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 196.0F))
        tlpFilter.Controls.Add(lblCari, 0, 0)
        tlpFilter.Controls.Add(txtCari, 1, 0)
        tlpFilter.Controls.Add(lblFilterPoli, 2, 0)
        tlpFilter.Controls.Add(cmbFilterPoli, 3, 0)
        tlpFilter.Dock = DockStyle.Fill
        tlpFilter.Name = "tlpFilter"
        tlpFilter.RowCount = 1
        tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFilter.Size = New Size(760, 36)
        tlpFilter.TabIndex = 0

        lblCari.Anchor = AnchorStyles.Left
        lblCari.AutoSize = True
        lblCari.BackColor = Color.Transparent
        lblCari.Margin = New Padding(0, 0, 8, 0)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(39, 19)
        lblCari.TabIndex = 0
        lblCari.Text = "Cari"

        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.Margin = New Padding(0, 4, 16, 4)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Nama dokter..."
        txtCari.Size = New Size(455, 25)
        txtCari.TabIndex = 1

        lblFilterPoli.Anchor = AnchorStyles.Left
        lblFilterPoli.AutoSize = True
        lblFilterPoli.BackColor = Color.Transparent
        lblFilterPoli.Margin = New Padding(0, 0, 8, 0)
        lblFilterPoli.Name = "lblFilterPoli"
        lblFilterPoli.Size = New Size(30, 19)
        lblFilterPoli.TabIndex = 2
        lblFilterPoli.Text = "Poli"

        cmbFilterPoli.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterPoli.Margin = New Padding(0, 4, 0, 4)
        cmbFilterPoli.Name = "cmbFilterPoli"
        cmbFilterPoli.Size = New Size(190, 25)
        cmbFilterPoli.TabIndex = 3

        ' pnlDaftarDokter
        pnlDaftarDokter.Controls.Add(lblKosong)
        pnlDaftarDokter.Controls.Add(flpDokter)
        pnlDaftarDokter.Dock = DockStyle.Fill
        pnlDaftarDokter.Margin = New Padding(0)
        pnlDaftarDokter.Name = "pnlDaftarDokter"
        pnlDaftarDokter.Padding = New Padding(12)
        pnlDaftarDokter.Size = New Size(784, 576)
        pnlDaftarDokter.TabIndex = 1

        ' flpDokter
        flpDokter.AutoScroll = True
        flpDokter.Dock = DockStyle.Fill
        flpDokter.FlowDirection = FlowDirection.LeftToRight
        flpDokter.Name = "flpDokter"
        flpDokter.Padding = New Padding(4)
        flpDokter.Size = New Size(760, 552)
        flpDokter.TabIndex = 0
        flpDokter.WrapContents = True

        ' lblKosong
        lblKosong.BackColor = Color.Transparent
        lblKosong.Dock = DockStyle.Fill
        lblKosong.Name = "lblKosong"
        lblKosong.Size = New Size(760, 552)
        lblKosong.TabIndex = 1
        lblKosong.Text = "Tidak ada dokter yang sesuai filter."
        lblKosong.TextAlign = ContentAlignment.MiddleCenter
        lblKosong.Visible = False

        ' pnlEditor
        pnlEditor.AutoScroll = True
        pnlEditor.Controls.Add(btnBersihkan)
        pnlEditor.Controls.Add(btnHapus)
        pnlEditor.Controls.Add(btnUbah)
        pnlEditor.Controls.Add(btnSimpan)
        pnlEditor.Controls.Add(chkAktif)
        pnlEditor.Controls.Add(txtJamSelesai)
        pnlEditor.Controls.Add(lblJamSelesai)
        pnlEditor.Controls.Add(txtJamMulai)
        pnlEditor.Controls.Add(lblJamMulai)
        pnlEditor.Controls.Add(txtJadwalHari)
        pnlEditor.Controls.Add(lblJadwalHari)
        pnlEditor.Controls.Add(cmbPoli)
        pnlEditor.Controls.Add(lblPoli)
        pnlEditor.Controls.Add(txtNamaDokter)
        pnlEditor.Controls.Add(lblNamaDokter)
        pnlEditor.Controls.Add(lblJudulEditor)
        pnlEditor.Dock = DockStyle.Fill
        pnlEditor.Margin = New Padding(0)
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(360, 640)
        pnlEditor.TabIndex = 1

        lblJudulEditor.AutoSize = True
        lblJudulEditor.BackColor = Color.Transparent
        lblJudulEditor.Location = New Point(16, 16)
        lblJudulEditor.Name = "lblJudulEditor"
        lblJudulEditor.Size = New Size(110, 21)
        lblJudulEditor.TabIndex = 0
        lblJudulEditor.Text = "Detail Dokter"

        lblNamaDokter.AutoSize = True
        lblNamaDokter.BackColor = Color.Transparent
        lblNamaDokter.Location = New Point(16, 52)
        lblNamaDokter.Name = "lblNamaDokter"
        lblNamaDokter.Size = New Size(94, 19)
        lblNamaDokter.TabIndex = 1
        lblNamaDokter.Text = "Nama Dokter"

        txtNamaDokter.Location = New Point(16, 74)
        txtNamaDokter.Name = "txtNamaDokter"
        txtNamaDokter.Size = New Size(324, 25)
        txtNamaDokter.TabIndex = 2

        lblPoli.AutoSize = True
        lblPoli.BackColor = Color.Transparent
        lblPoli.Location = New Point(16, 110)
        lblPoli.Name = "lblPoli"
        lblPoli.Size = New Size(30, 19)
        lblPoli.TabIndex = 3
        lblPoli.Text = "Poli"

        cmbPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPoli.Location = New Point(16, 132)
        cmbPoli.Name = "cmbPoli"
        cmbPoli.Size = New Size(324, 25)
        cmbPoli.TabIndex = 4

        lblJadwalHari.AutoSize = True
        lblJadwalHari.BackColor = Color.Transparent
        lblJadwalHari.Location = New Point(16, 168)
        lblJadwalHari.Name = "lblJadwalHari"
        lblJadwalHari.Size = New Size(82, 19)
        lblJadwalHari.TabIndex = 5
        lblJadwalHari.Text = "Jadwal Hari"

        txtJadwalHari.Location = New Point(16, 190)
        txtJadwalHari.Name = "txtJadwalHari"
        txtJadwalHari.PlaceholderText = "Senin-Jumat"
        txtJadwalHari.Size = New Size(324, 25)
        txtJadwalHari.TabIndex = 6

        lblJamMulai.AutoSize = True
        lblJamMulai.BackColor = Color.Transparent
        lblJamMulai.Location = New Point(16, 226)
        lblJamMulai.Name = "lblJamMulai"
        lblJamMulai.Size = New Size(72, 19)
        lblJamMulai.TabIndex = 7
        lblJamMulai.Text = "Jam Mulai"

        txtJamMulai.Location = New Point(16, 248)
        txtJamMulai.Name = "txtJamMulai"
        txtJamMulai.PlaceholderText = "08:00"
        txtJamMulai.Size = New Size(156, 25)
        txtJamMulai.TabIndex = 8

        lblJamSelesai.AutoSize = True
        lblJamSelesai.BackColor = Color.Transparent
        lblJamSelesai.Location = New Point(184, 226)
        lblJamSelesai.Name = "lblJamSelesai"
        lblJamSelesai.Size = New Size(82, 19)
        lblJamSelesai.TabIndex = 9
        lblJamSelesai.Text = "Jam Selesai"

        txtJamSelesai.Location = New Point(184, 248)
        txtJamSelesai.Name = "txtJamSelesai"
        txtJamSelesai.PlaceholderText = "14:00"
        txtJamSelesai.Size = New Size(156, 25)
        txtJamSelesai.TabIndex = 10

        chkAktif.AutoSize = True
        chkAktif.BackColor = Color.Transparent
        chkAktif.Checked = True
        chkAktif.Location = New Point(16, 288)
        chkAktif.Name = "chkAktif"
        chkAktif.Size = New Size(105, 23)
        chkAktif.TabIndex = 11
        chkAktif.Text = "Dokter Aktif"
        chkAktif.UseVisualStyleBackColor = False

        btnSimpan.Location = New Point(16, 328)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(156, 36)
        btnSimpan.TabIndex = 12
        btnSimpan.Text = "Simpan"

        btnUbah.Enabled = False
        btnUbah.Location = New Point(184, 328)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(156, 36)
        btnUbah.TabIndex = 13
        btnUbah.Text = "Ubah"

        btnHapus.Enabled = False
        btnHapus.Location = New Point(16, 374)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(156, 36)
        btnHapus.TabIndex = 14
        btnHapus.Text = "Hapus"

        btnBersihkan.Location = New Point(184, 374)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(156, 36)
        btnBersihkan.TabIndex = 15
        btnBersihkan.Text = "Bersihkan"

        errDokter.ContainerControl = Me

        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 640)
        Controls.Add(tlpMain)
        Font = New Font("Segoe UI", 10.0F)
        MinimumSize = New Size(980, 600)
        Name = "FrmDokter"
        Text = "Medika — Data Dokter"

        CType(errDokter, ComponentModel.ISupportInitialize).EndInit()
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        pnlDaftarDokter.ResumeLayout(False)
        tlpFilter.ResumeLayout(False)
        tlpFilter.PerformLayout()
        pnlGridAtas.ResumeLayout(False)
        tlpKiri.ResumeLayout(False)
        tlpMain.ResumeLayout(False)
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
    Friend WithEvents lblJudulEditor As Label
    Friend WithEvents lblNamaDokter As Label
    Friend WithEvents txtNamaDokter As TextBox
    Friend WithEvents lblPoli As Label
    Friend WithEvents cmbPoli As ComboBox
    Friend WithEvents lblJadwalHari As Label
    Friend WithEvents txtJadwalHari As TextBox
    Friend WithEvents lblJamMulai As Label
    Friend WithEvents txtJamMulai As TextBox
    Friend WithEvents lblJamSelesai As Label
    Friend WithEvents txtJamSelesai As TextBox
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents btnSimpan As Guna2Button
    Friend WithEvents btnUbah As Guna2Button
    Friend WithEvents btnHapus As Guna2Button
    Friend WithEvents btnBersihkan As Guna2Button
    Friend WithEvents errDokter As ErrorProvider
End Class
End Namespace
