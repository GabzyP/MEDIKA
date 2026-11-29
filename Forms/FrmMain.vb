Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models

Namespace Forms
    Partial Public Class FrmMain
        Private _frmPasien As FrmPasien
        Private _frmAntrean As FrmAntrean
        Private _frmKunjungan As FrmKunjungan

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AddHandler AppEvents.DataChanged, AddressOf AppEvents_DataChanged
            lblPetugas.Text = $"Petugas: {SessionInfo.NamaPetugas}"
            tmrJam.Start()
            RefreshDashboard()
        End Sub

        Private Sub FrmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            RemoveHandler AppEvents.DataChanged, AddressOf AppEvents_DataChanged
        End Sub

        Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
            lblTanggal.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm", Globalization.CultureInfo.GetCultureInfo("id-ID"))
        End Sub

        Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
            ShowDashboard()
        End Sub

        Private Sub btnPasien_Click(sender As Object, e As EventArgs) Handles btnPasien.Click
            If _frmPasien Is Nothing OrElse _frmPasien.IsDisposed Then _frmPasien = New FrmPasien()
            OpenChild(_frmPasien, "Data Pasien")
            _frmPasien.RefreshData()
        End Sub

        Private Sub btnAntrean_Click(sender As Object, e As EventArgs) Handles btnAntrean.Click
            If _frmAntrean Is Nothing OrElse _frmAntrean.IsDisposed Then _frmAntrean = New FrmAntrean()
            OpenChild(_frmAntrean, "Antrean Pasien")
            _frmAntrean.RefreshData()
        End Sub

        Private Sub btnKunjungan_Click(sender As Object, e As EventArgs) Handles btnKunjungan.Click
            If _frmKunjungan Is Nothing OrElse _frmKunjungan.IsDisposed Then _frmKunjungan = New FrmKunjungan()
            OpenChild(_frmKunjungan, "Data Kunjungan")
            _frmKunjungan.RefreshData()
        End Sub

        Private Sub OpenChild(child As Form, title As String)
            pnlDashboard.Visible = False
            For Each control As Control In pnlContent.Controls
                If TypeOf control Is Form Then control.Visible = False
            Next
            If Not pnlContent.Controls.Contains(child) Then
                child.TopLevel = False
                child.FormBorderStyle = FormBorderStyle.None
                child.Dock = DockStyle.Fill
                pnlContent.Controls.Add(child)
            End If
            child.Visible = True
            child.BringToFront()
            lblJudulHalaman.Text = title
        End Sub

        Private Sub ShowDashboard()
            For Each control As Control In pnlContent.Controls
                If TypeOf control Is Form Then control.Visible = False
            Next
            pnlDashboard.Visible = True
            pnlDashboard.BringToFront()
            lblJudulHalaman.Text = "Dashboard"
            RefreshDashboard()
        End Sub

        Public Sub RefreshDashboard()
            Try
                Dim today As String = Date.Today.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                lblTotalPasien.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_pasien;"))
                lblAntreanAktif.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE tgl_antrean = @tanggal AND status_antrean IN ('Menunggu','Diperiksa');",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}}))
                lblKunjunganSelesai.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE tgl_antrean = @tanggal AND status_antrean = 'Selesai';",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}}))
                dgvAntreanAktif.DataSource = Db.GetTable("SELECT a.no_antrean, p.nama_pasien, a.poli_tujuan, a.status_antrean FROM tb_antrean a INNER JOIN tb_pasien p ON p.id_pasien = a.id_pasien WHERE a.tgl_antrean = @tanggal AND a.status_antrean IN ('Menunggu','Diperiksa') ORDER BY a.poli_tujuan, a.no_antrean;",
                    New Dictionary(Of String, Object) From {{"@tanggal", today}})
            Catch ex As Exception
                MessageBox.Show("Data dashboard tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub AppEvents_DataChanged()
            If pnlDashboard.Visible Then RefreshDashboard()
        End Sub

        Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            If MessageBox.Show("Keluar dari sesi saat ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Hide()
            Using login As New FrmLogin()
                If login.ShowDialog() = DialogResult.OK Then
                    lblPetugas.Text = $"Petugas: {SessionInfo.NamaPetugas}"
                    ShowDashboard()
                    Show()
                Else
                    Close()
                End If
            End Using
        End Sub
    End Class
End Namespace
