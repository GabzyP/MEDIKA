Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports System.Data
Imports Microsoft.Data.Sqlite

Namespace Forms
    Partial Public Class FrmAntrean
        Private _selectedId As Integer?
        Private _selectedPatientId As Integer?
        Private _selectedStatus As String = String.Empty
        Private _selectedPatientName As String = String.Empty
        Private _selectedPoli As String = String.Empty

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKanan.BackColor = Theme.WarnaLatar
            flpSedangDilayani.BackColor = Theme.WarnaPermukaan

            Theme.StyleCard(pnlEditor)
            Theme.StyleCard(pnlSedangDilayani)
            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlGridAntrean)
            Theme.StyleGrid(dgvAntrean)

            lblJudulSedangDilayani.Font = Theme.FontSubJudul
            lblJudulSedangDilayani.ForeColor = Theme.WarnaUtama

            For Each lbl As Label In New Label() {lblCariPasien, lblPasien, lblTglAntrean, lblPoli, lblDokter, lblStatus, lblNomor, lblFilterPoli, lblFilterStatus}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            lblNoAntrean.Font = Theme.FontJudul
            lblNoAntrean.ForeColor = Theme.WarnaUtama

            grpRentang.Font = Theme.FontBiasaBold
            grpRentang.ForeColor = Theme.WarnaTeks
            rdoHariIni.Font = Theme.FontBiasa
            rdoHariIni.ForeColor = Theme.WarnaTeks
            rdoSemuaTanggal.Font = Theme.FontBiasa
            rdoSemuaTanggal.ForeColor = Theme.WarnaTeks

            Theme.StylePrimaryButton(btnAmbilAntrean)
            btnAmbilAntrean.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            btnAmbilAntrean.ImageOffset = New Point(-4, 0)

            Theme.StyleAccentButton(btnPanggil)
            Theme.StyleSuccessButton(btnSelesai)
            Theme.StyleDangerButton(btnBatalAntrean)

            Theme.StyleSecondaryButton(btnUbah)
            btnUbah.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Edit, Theme.WarnaUtama, 16)
            btnUbah.ImageOffset = New Point(-4, 0)

            Theme.StyleDangerButton(btnHapus)
            btnHapus.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hapus, Color.White, 16)
            btnHapus.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnCetakStruk)
            btnCetakStruk.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 16)
            btnCetakStruk.ImageOffset = New Point(-4, 0)

            Theme.StyleAccentButton(btnLayarAntrean)
            btnLayarAntrean.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.LayarAntrean, Color.White, 16)
            btnLayarAntrean.ImageOffset = New Point(-4, 0)
        End Sub

        Private Sub FrmAntrean_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbPoli.SelectedIndex = 0
            cmbStatus.SelectedIndex = 0
            cmbFilterPoli.SelectedIndex = 0
            cmbFilterStatus.SelectedIndex = 0
            RefreshPatientList()
            RefreshDoctorList()
            RefreshData()
            SetNewMode()
        End Sub

        Public Sub RefreshData()
            Try
                Dim sql As String = "SELECT a.id_antrean, a.id_pasien, COALESCE(a.id_dokter, 0) AS id_dokter, a.no_antrean, p.no_rm, p.nama_pasien, a.poli_tujuan, COALESCE(d.nama_dokter, '-') AS nama_dokter, a.tgl_antrean, a.status_antrean " &
                    "FROM tb_antrean a INNER JOIN tb_pasien p ON p.id_pasien=a.id_pasien LEFT JOIN tb_dokter d ON d.id_dokter=a.id_dokter WHERE 1=1"
                Dim parameters As New Dictionary(Of String, Object)()
                If rdoHariIni.Checked Then
                    sql &= " AND a.tgl_antrean=@tanggal"
                    parameters.Add("@tanggal", Date.Today.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture))
                End If
                If cmbFilterPoli.SelectedIndex > 0 Then
                    sql &= " AND a.poli_tujuan=@poli"
                    parameters.Add("@poli", Convert.ToString(cmbFilterPoli.SelectedItem))
                End If
                If cmbFilterStatus.SelectedIndex > 0 Then
                    sql &= " AND a.status_antrean=@status"
                    parameters.Add("@status", Convert.ToString(cmbFilterStatus.SelectedItem))
                End If
                sql &= " ORDER BY a.tgl_antrean DESC, a.poli_tujuan, a.no_antrean;"
                dgvAntrean.DataSource = Db.GetTable(sql, parameters)
                RefreshSedangDilayaniBoard()
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.RefreshData", ex)
                MessageBox.Show("Data antrean tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RefreshSedangDilayaniBoard()
            Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
            Dim activeRows As DataTable = Db.GetTable("SELECT a.poli_tujuan, a.no_antrean, p.nama_pasien FROM tb_antrean a INNER JOIN tb_pasien p ON p.id_pasien=a.id_pasien WHERE a.tgl_antrean=@tgl AND a.status_antrean='Diperiksa' ORDER BY a.id_antrean ASC;",
                New Dictionary(Of String, Object) From {{"@tgl", todayIso}})

            Dim activeByPoli As New Dictionary(Of String, (NoAntrean As String, Nama As String))(StringComparer.OrdinalIgnoreCase)
            For Each row As DataRow In activeRows.Rows
                Dim poli As String = Convert.ToString(row("poli_tujuan"))
                If Not activeByPoli.ContainsKey(poli) Then
                    activeByPoli(poli) = (Convert.ToString(row("no_antrean")), Convert.ToString(row("nama_pasien")))
                End If
            Next

            flpSedangDilayani.SuspendLayout()
            Try
                While flpSedangDilayani.Controls.Count > 0
                    flpSedangDilayani.Controls(0).Dispose()
                End While

                For Each poli As String In PoliHelper.GetAllPoli()
                    Dim hasActive As Boolean = activeByPoli.ContainsKey(poli)
                    Dim tile As New RoundedPanel() With {
                        .Size = New Size(122, 68),
                        .Margin = New Padding(0, 0, 8, 0),
                        .CornerRadius = Theme.RadiusSedang,
                        .FillColor = If(hasActive, Theme.WarnaStatusBiruLatar, Theme.WarnaPanelLembut),
                        .BorderColor = If(hasActive, Theme.WarnaAksenBiru, Theme.WarnaGaris),
                        .BorderThickness = 1
                    }

                    Dim lblP As New Label() With {
                        .AutoSize = False,
                        .Text = poli,
                        .Font = Theme.FontKecil,
                        .ForeColor = Theme.WarnaTeksRedup,
                        .BackColor = Color.Transparent,
                        .Location = New Point(8, 6),
                        .Size = New Size(106, 16)
                    }
                    Dim lblNo As New Label() With {
                        .AutoSize = False,
                        .Text = If(hasActive, activeByPoli(poli).NoAntrean, "-"),
                        .Font = Theme.FontSubJudul,
                        .ForeColor = If(hasActive, Theme.WarnaAksenBiru, Theme.WarnaTeksRedup),
                        .BackColor = Color.Transparent,
                        .Location = New Point(8, 22),
                        .Size = New Size(106, 22)
                    }
                    Dim lblNm As New Label() With {
                        .AutoSize = False,
                        .Text = If(hasActive, activeByPoli(poli).Nama, "Kosong"),
                        .Font = Theme.FontKecil,
                        .ForeColor = Theme.WarnaTeks,
                        .BackColor = Color.Transparent,
                        .Location = New Point(8, 45),
                        .Size = New Size(106, 16)
                    }
                    tile.Controls.Add(lblNm)
                    tile.Controls.Add(lblNo)
                    tile.Controls.Add(lblP)
                    flpSedangDilayani.Controls.Add(tile)
                Next
            Finally
                flpSedangDilayani.ResumeLayout()
            End Try
        End Sub

        Private Sub RefreshPatientList()
            Try
                Dim patients As DataTable = Db.GetTable("SELECT id_pasien, no_rm || ' - ' || nama_pasien AS tampilan FROM tb_pasien WHERE nama_pasien LIKE @cari OR no_rm LIKE @cari ORDER BY nama_pasien;",
                    New Dictionary(Of String, Object) From {{"@cari", "%" & txtCariPasien.Text.Trim() & "%"}})
                cmbPasien.DataSource = patients
                cmbPasien.DisplayMember = "tampilan"
                cmbPasien.ValueMember = "id_pasien"
                If patients.Rows.Count > 0 Then cmbPasien.SelectedIndex = 0
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.RefreshPatientList", ex)
                MessageBox.Show("Daftar pasien tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RefreshDoctorList()
            Try
                Dim list As New DataTable()
                list.Columns.Add("id_dokter", GetType(Integer))
                list.Columns.Add("nama_dokter", GetType(String))
                list.Rows.Add(0, "Dokter mana saja")

                If cmbPoli.SelectedIndex >= 0 Then
                    Dim poli As String = Convert.ToString(cmbPoli.SelectedItem)
                    Dim doctors As DataTable = Db.GetTable("SELECT id_dokter, nama_dokter FROM tb_dokter WHERE aktif = 1 AND poli = @poli ORDER BY nama_dokter;",
                        New Dictionary(Of String, Object) From {{"@poli", poli}})
                    For Each row As DataRow In doctors.Rows
                        list.Rows.Add(Convert.ToInt32(row("id_dokter")), Convert.ToString(row("nama_dokter")))
                    Next
                End If

                cmbDokter.DataSource = list
                cmbDokter.DisplayMember = "nama_dokter"
                cmbDokter.ValueMember = "id_dokter"
                cmbDokter.SelectedIndex = 0
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.RefreshDoctorList", ex)
                MessageBox.Show("Daftar dokter tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmbPoli_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPoli.SelectedIndexChanged
            If IsHandleCreated Then RefreshDoctorList()
        End Sub

        Private Sub btnAmbilAntrean_Click(sender As Object, e As EventArgs) Handles btnAmbilAntrean.Click
            If cmbPasien.SelectedValue Is Nothing OrElse cmbPoli.SelectedIndex < 0 Then
                MessageBox.Show("Pilih pasien dan poli terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If dtpTglAntrean.Value.Date < Date.Today Then
                MessageBox.Show("Antrean baru hanya dapat didaftarkan untuk hari ini atau tanggal mendatang.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim patientId As Integer = Convert.ToInt32(cmbPasien.SelectedValue)
                Dim poli As String = Convert.ToString(cmbPoli.SelectedItem)
                Dim tanggal As String = dtpTglAntrean.Value.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim active As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE id_pasien=@pasien AND poli_tujuan=@poli AND tgl_antrean=@tanggal AND status_antrean IN ('Menunggu','Diperiksa');",
                        New Dictionary(Of String, Object) From {{"@pasien", patientId}, {"@poli", poli}, {"@tanggal", tanggal}}, transaction))
                    If active > 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Pasien sudah memiliki antrean aktif pada poli dan tanggal tersebut.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If
                    Dim code As String = PoliHelper.GetKode(poli)
                    Dim maxNumber As Object = Db.ExecuteScalar("SELECT MAX(CAST(substr(no_antrean, 4) AS INTEGER)) FROM tb_antrean WHERE tgl_antrean=@tanggal AND poli_tujuan=@poli;",
                        New Dictionary(Of String, Object) From {{"@tanggal", tanggal}, {"@poli", poli}}, transaction)
                    Dim nextNumber As Integer = If(maxNumber Is Nothing OrElse maxNumber Is DBNull.Value, 1, Convert.ToInt32(maxNumber) + 1)
                    Dim ticket As String = $"{code}-{nextNumber:000}"
                    Dim dokterId As Object = If(cmbDokter.SelectedValue IsNot Nothing AndAlso Convert.ToInt32(cmbDokter.SelectedValue) > 0, CObj(Convert.ToInt32(cmbDokter.SelectedValue)), DBNull.Value)
                    Db.ExecuteNonQuery("INSERT INTO tb_antrean (id_pasien, id_dokter, no_antrean, tgl_antrean, poli_tujuan, status_antrean) VALUES (@pasien,@dokter,@nomor,@tanggal,@poli,'Menunggu');",
                        New Dictionary(Of String, Object) From {{"@pasien", patientId}, {"@dokter", dokterId}, {"@nomor", ticket}, {"@tanggal", tanggal}, {"@poli", poli}}, transaction)
                    transaction.Commit()
                    lblNoAntrean.Text = ticket
                End Using
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.btnAmbilAntrean_Click", ex)
                MessageBox.Show("Antrean tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdateStatus(newStatus As String, allowedCurrent As String())
            If Not _selectedId.HasValue Then Return
            If Not allowedCurrent.Contains(_selectedStatus) Then
                MessageBox.Show("Status antrean ini sudah final atau tidak dapat diubah melalui aksi tersebut.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Try
                Db.ExecuteNonQuery("UPDATE tb_antrean SET status_antrean=@status WHERE id_antrean=@id;",
                    New Dictionary(Of String, Object) From {{"@status", newStatus}, {"@id", _selectedId.Value}})
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.UpdateStatus", ex)
                MessageBox.Show("Status antrean tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnPanggil_Click(sender As Object, e As EventArgs) Handles btnPanggil.Click
            UpdateStatus("Diperiksa", {"Menunggu"})
        End Sub

        Private Sub btnSelesai_Click(sender As Object, e As EventArgs) Handles btnSelesai.Click
            UpdateStatus("Selesai", {"Diperiksa"})
        End Sub

        Private Sub btnBatalAntrean_Click(sender As Object, e As EventArgs) Handles btnBatalAntrean.Click
            If Not _selectedId.HasValue Then Return
            If Not {"Menunggu", "Diperiksa"}.Contains(_selectedStatus) Then
                MessageBox.Show("Antrean yang selesai atau batal tidak dapat dibatalkan lagi.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Batalkan antrean yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            UpdateStatus("Batal", {"Menunggu", "Diperiksa"})
        End Sub

        Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
            If Not _selectedId.HasValue Then Return
            If _selectedStatus = "Selesai" OrElse _selectedStatus = "Batal" Then
                MessageBox.Show("Status selesai dan batal bersifat final.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Try
                Dim newStatus As String = Convert.ToString(cmbStatus.SelectedItem)
                Dim valid As Boolean = newStatus = _selectedStatus OrElse
                    (_selectedStatus = "Menunggu" AndAlso (newStatus = "Diperiksa" OrElse newStatus = "Batal")) OrElse
                    (_selectedStatus = "Diperiksa" AndAlso (newStatus = "Selesai" OrElse newStatus = "Batal"))
                If Not valid Then
                    MessageBox.Show("Perubahan status tidak sesuai alur antrean.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                Dim poliBaru As String = Convert.ToString(cmbPoli.SelectedItem)
                Dim tanggal As String = dtpTglAntrean.Value.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                Dim dokterId As Object = If(cmbDokter.SelectedValue IsNot Nothing AndAlso Convert.ToInt32(cmbDokter.SelectedValue) > 0, CObj(Convert.ToInt32(cmbDokter.SelectedValue)), DBNull.Value)

                If Not String.Equals(poliBaru, _selectedPoli, StringComparison.OrdinalIgnoreCase) Then
                    Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                        Dim duplicate As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE id_antrean<>@id AND id_pasien=@pasien AND poli_tujuan=@poli AND tgl_antrean=@tanggal AND status_antrean IN ('Menunggu','Diperiksa');",
                            New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}, {"@pasien", _selectedPatientId.Value}, {"@poli", poliBaru}, {"@tanggal", tanggal}}, transaction))
                        If duplicate > 0 Then
                            transaction.Rollback()
                            MessageBox.Show("Pasien sudah memiliki antrean aktif pada poli dan tanggal tersebut.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If

                        Dim code As String = PoliHelper.GetKode(poliBaru)
                        Dim maxNumber As Object = Db.ExecuteScalar("SELECT MAX(CAST(substr(no_antrean, 4) AS INTEGER)) FROM tb_antrean WHERE tgl_antrean=@tanggal AND poli_tujuan=@poli;",
                            New Dictionary(Of String, Object) From {{"@tanggal", tanggal}, {"@poli", poliBaru}}, transaction)
                        Dim nextNumber As Integer = If(maxNumber Is Nothing OrElse Convert.IsDBNull(maxNumber), 1, Convert.ToInt32(maxNumber) + 1)
                        Dim ticket As String = $"{code}-{nextNumber:000}"

                        Db.ExecuteNonQuery("UPDATE tb_antrean SET no_antrean=@nomor, poli_tujuan=@poli, id_dokter=@dokter, status_antrean=@status WHERE id_antrean=@id;",
                            New Dictionary(Of String, Object) From {{"@nomor", ticket}, {"@poli", poliBaru}, {"@dokter", dokterId}, {"@status", newStatus}, {"@id", _selectedId.Value}}, transaction)
                        transaction.Commit()
                        lblNoAntrean.Text = ticket
                    End Using
                Else
                    Dim duplicate As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE id_antrean<>@id AND id_pasien=@pasien AND poli_tujuan=@poli AND tgl_antrean=@tanggal AND status_antrean IN ('Menunggu','Diperiksa');",
                        New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}, {"@pasien", _selectedPatientId.Value}, {"@poli", poliBaru}, {"@tanggal", tanggal}}))
                    If duplicate > 0 Then
                        MessageBox.Show("Pasien sudah memiliki antrean aktif pada poli dan tanggal tersebut.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If
                    Db.ExecuteNonQuery("UPDATE tb_antrean SET poli_tujuan=@poli, id_dokter=@dokter, status_antrean=@status WHERE id_antrean=@id;",
                        New Dictionary(Of String, Object) From {{"@poli", poliBaru}, {"@dokter", dokterId}, {"@status", newStatus}, {"@id", _selectedId.Value}})
                End If
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.btnUbah_Click", ex)
                MessageBox.Show("Data antrean tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_kunjungan WHERE id_antrean=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Antrean tidak dapat dihapus karena sudah memiliki data kunjungan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus antrean yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_antrean WHERE id_antrean=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.btnHapus_Click", ex)
                MessageBox.Show("Antrean tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnCetakStruk_Click(sender As Object, e As EventArgs) Handles btnCetakStruk.Click
            If Not _selectedId.HasValue Then Return
            dlgSimpanStruk.FileName = "struk_" & lblNoAntrean.Text.Replace("-", "_") & ".pdf"
            If dlgSimpanStruk.ShowDialog() <> DialogResult.OK Then Return
            Try
                Exporter.BuatPdfStrukAntrean(dlgSimpanStruk.FileName, lblNoAntrean.Text, _selectedPatientName, Convert.ToString(cmbPoli.SelectedItem), dtpTglAntrean.Value)
                MessageBox.Show("Struk berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.btnCetakStruk_Click", ex)
                MessageBox.Show("Struk antrean tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnLayarAntrean_Click(sender As Object, e As EventArgs) Handles btnLayarAntrean.Click
            If Not SessionInfo.BolehAkses("DisplayAntrean") Then Return
            FrmDisplayAntrean.ShowDisplay()
        End Sub

        Private Sub dgvAntrean_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAntrean.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvAntrean.Rows(e.RowIndex)
                _selectedId = Convert.ToInt32(row.Cells(colIdAntrean.Name).Value)
                _selectedPatientId = Convert.ToInt32(row.Cells(colIdPasien.Name).Value)
                _selectedPatientName = Convert.ToString(row.Cells(colNamaPasien.Name).Value)
                _selectedStatus = Convert.ToString(row.Cells(colStatusAntrean.Name).Value)
                _selectedPoli = Convert.ToString(row.Cells(colPoli.Name).Value)
                cmbPasien.SelectedValue = _selectedPatientId.Value
                cmbPoli.SelectedItem = _selectedPoli
                RefreshDoctorList()
                Dim dokterId As Integer = Convert.ToInt32(row.Cells(colIdDokter.Name).Value)
                cmbDokter.SelectedValue = dokterId
                If cmbDokter.SelectedValue Is Nothing Then cmbDokter.SelectedIndex = 0
                cmbStatus.SelectedItem = _selectedStatus
                dtpTglAntrean.MinDate = New Date(1753, 1, 1)
                dtpTglAntrean.Value = Date.ParseExact(Convert.ToString(row.Cells(colTanggal.Name).Value), "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                lblNoAntrean.Text = Convert.ToString(row.Cells(colNoAntrean.Name).Value)
                btnPanggil.Enabled = _selectedStatus = "Menunggu"
                btnSelesai.Enabled = _selectedStatus = "Diperiksa"
                btnBatalAntrean.Enabled = _selectedStatus = "Menunggu" OrElse _selectedStatus = "Diperiksa"
                btnUbah.Enabled = btnBatalAntrean.Enabled
                btnHapus.Enabled = True
                btnCetakStruk.Enabled = True
            Catch ex As Exception
                AppLogger.LogError("FrmAntrean.dgvAntrean_CellClick", ex)
                MessageBox.Show("Data antrean yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvAntrean_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvAntrean.CellFormatting
            Theme.FormatStatusCell(dgvAntrean, colStatusAntrean.Name, e)
        End Sub

        Private Sub txtCariPasien_TextChanged(sender As Object, e As EventArgs) Handles txtCariPasien.TextChanged
            RefreshPatientList()
        End Sub

        Private Sub FilterChanged(sender As Object, e As EventArgs) Handles rdoHariIni.CheckedChanged, rdoSemuaTanggal.CheckedChanged, cmbFilterPoli.SelectedIndexChanged, cmbFilterStatus.SelectedIndexChanged
            If IsHandleCreated Then RefreshData()
        End Sub

        Private Sub SetNewMode()
            _selectedId = Nothing
            _selectedPatientId = Nothing
            _selectedStatus = String.Empty
            _selectedPatientName = String.Empty
            _selectedPoli = String.Empty
            dtpTglAntrean.MinDate = Date.Today
            dtpTglAntrean.Value = Date.Today
            lblNoAntrean.Text = "-"
            btnPanggil.Enabled = False
            btnSelesai.Enabled = False
            btnBatalAntrean.Enabled = False
            btnUbah.Enabled = False
            btnHapus.Enabled = False
            btnCetakStruk.Enabled = False
        End Sub
    End Class
End Namespace
