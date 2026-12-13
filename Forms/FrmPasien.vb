Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmPasien
        Private _selectedId As Integer?
        Private _iconSimpanBaru As Bitmap
        Private _iconSimpanUbah As Bitmap

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKiri.BackColor = Theme.WarnaLatar
            tlpKanan.BackColor = Theme.WarnaLatar
            tlpFilter.BackColor = Theme.WarnaPermukaan

            Theme.StyleCard(pnlGridAtas)
            Theme.StyleCard(pnlGridPasien)
            Theme.StyleCard(pnlRingkasanPasien)
            pnlRingkasanPasien.AccentColor = Theme.WarnaAksenBiru
            Theme.StyleCard(pnlEditor)
            Theme.StyleGrid(dgvPasien)

            lblRingkasanJudul.Font = Theme.FontSubJudul
            lblRingkasanJudul.ForeColor = Theme.WarnaUtama
            lblRingkasanNama.Font = Theme.FontBiasaBold
            lblRingkasanNama.ForeColor = Theme.WarnaTeks
            lblRingkasanInfo.Font = Theme.FontKecil
            lblRingkasanInfo.ForeColor = Theme.WarnaTeksRedup
            lblRingkasanKunjungan.Font = Theme.FontKecil
            lblRingkasanKunjungan.ForeColor = Theme.WarnaAksenBiru
            lblRingkasanDiagnosa.Font = Theme.FontKecil
            lblRingkasanDiagnosa.ForeColor = Theme.WarnaTeksRedup

            For Each lbl As Label In New Label() {lblNoRm, lblNik, lblNama, lblTglLahir, lblAlamat, lblNoHp, lblCari, lblFilterJk}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            grpJenisKelamin.Font = Theme.FontBiasaBold
            grpJenisKelamin.ForeColor = Theme.WarnaTeks
            rdoLaki.Font = Theme.FontBiasa
            rdoLaki.ForeColor = Theme.WarnaTeks
            rdoPerempuan.Font = Theme.FontBiasa
            rdoPerempuan.ForeColor = Theme.WarnaTeks

            _iconSimpanBaru = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            _iconSimpanUbah = IconHelper.GetIconBitmap(IconHelper.AppIcon.Edit, Color.White, 16)

            Theme.StylePrimaryButton(btnSimpan)
            btnSimpan.ImageOffset = New Point(-4, 0)

            Theme.StyleDangerButton(btnHapus)
            btnHapus.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hapus, Color.White, 16)
            btnHapus.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnBersihkan)
            Theme.StyleSecondaryButton(btnGenerateRm)

            Theme.StyleAccentButton(btnLihatRiwayat)
            btnLihatRiwayat.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.RekamMedis, Color.White, 15)
            btnLihatRiwayat.ImageOffset = New Point(-4, 0)
            UpdateEditorButtonState()
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmPasien_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            btnSimpan.Image = Nothing
            If _iconSimpanBaru IsNot Nothing Then _iconSimpanBaru.Dispose()
            If _iconSimpanUbah IsNot Nothing Then _iconSimpanUbah.Dispose()
            Dim oldHapus As Image = btnHapus.Image
            btnHapus.Image = Nothing
            If oldHapus IsNot Nothing Then oldHapus.Dispose()
        End Sub

        Private Sub UpdateEditorButtonState()
            If _selectedId.HasValue Then
                btnSimpan.Text = "Simpan Perubahan"
                btnSimpan.Image = _iconSimpanUbah
                btnSimpan.Enabled = True
                btnHapus.Enabled = True
            Else
                btnSimpan.Text = "Tambah Pasien"
                btnSimpan.Image = _iconSimpanBaru
                btnSimpan.Enabled = True
                btnHapus.Enabled = False
            End If
        End Sub

        Private Sub FrmPasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterJk.SelectedIndex = 0
            SetNewMode()
            RefreshData()
        End Sub

        Public Sub RefreshData()
            Try
                Dim sql As String = "SELECT id_pasien, no_rm, nik, nama_pasien, strftime('%d/%m/%Y', tgl_lahir) AS tgl_lahir, jenis_kelamin, alamat, no_hp FROM tb_pasien WHERE (nama_pasien LIKE @cari OR no_rm LIKE @cari)"
                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCari.Text.Trim() & "%"}}
                If cmbFilterJk.SelectedIndex > 0 Then
                    sql &= " AND jenis_kelamin = @jk"
                    parameters.Add("@jk", Convert.ToString(cmbFilterJk.SelectedItem))
                End If
                sql &= " ORDER BY nama_pasien;"
                dgvPasien.DataSource = Db.GetTable(sql, parameters)
            Catch ex As Exception
                AppLogger.LogError("FrmPasien.RefreshData", ex)
                MessageBox.Show("Data pasien tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdatePatientSummary(idPasien As Integer, nama As String, noRm As String, tglLahir As Date, jk As String)
            Dim usia As Integer = Date.Today.Year - tglLahir.Year
            If tglLahir.Date > Date.Today.AddYears(-usia) Then usia -= 1

            lblRingkasanNama.Text = $"{nama} ({jk})"
            lblRingkasanInfo.Text = $"No. RM: {noRm} · Usia: {Math.Max(0, usia)} th"

            Dim visitCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_kunjungan WHERE id_pasien=@id;",
                New Dictionary(Of String, Object) From {{"@id", idPasien}}))
            Dim lastVisit As DataTable = Db.GetTable("SELECT strftime('%d/%m/%Y', tgl_kunjungan) AS tgl, diagnosa FROM tb_kunjungan WHERE id_pasien=@id ORDER BY tgl_kunjungan DESC, id_kunjungan DESC LIMIT 1;",
                New Dictionary(Of String, Object) From {{"@id", idPasien}})

            If lastVisit.Rows.Count > 0 Then
                Dim tglStr As String = Convert.ToString(lastVisit.Rows(0)("tgl"))
                Dim diagStr As String = Convert.ToString(lastVisit.Rows(0)("diagnosa"))
                lblRingkasanKunjungan.Text = $"Total kunjungan: {visitCount} · Terakhir: {tglStr}"
                lblRingkasanDiagnosa.Text = $"Diagnosa terakhir: {diagStr}"
            Else
                lblRingkasanKunjungan.Text = "Total kunjungan: 0 · Belum ada kunjungan"
                lblRingkasanDiagnosa.Text = "Diagnosa terakhir: -"
            End If
        End Sub

        Private Sub ResetPatientSummary()
            lblRingkasanNama.Text = "Pilih pasien di tabel"
            lblRingkasanInfo.Text = "No. RM: - · Usia: -"
            lblRingkasanKunjungan.Text = "Kunjungan: 0 · Terakhir: -"
            lblRingkasanDiagnosa.Text = "Diagnosa terakhir: -"
        End Sub

        Private Function ValidateInput() As Boolean
            errPasien.Clear()
            If Not Validator.IsRequired(txtNoRm.Text) Then Return ShowValidationError(txtNoRm, "Nomor rekam medis wajib diisi.")
            If Not Validator.IsValidNik(txtNik.Text.Trim()) Then Return ShowValidationError(txtNik, "NIK harus terdiri dari 16 digit angka.")
            If Not Validator.IsRequired(txtNama.Text) Then Return ShowValidationError(txtNama, "Nama pasien wajib diisi.")
            If Not rdoLaki.Checked AndAlso Not rdoPerempuan.Checked Then Return ShowValidationError(grpJenisKelamin, "Pilih jenis kelamin.")
            If txtNoHp.Text.Trim() <> String.Empty AndAlso Not Validator.IsValidNoHp(txtNoHp.Text.Trim()) Then Return ShowValidationError(txtNoHp, "Nomor HP harus 8-15 digit dan dapat diawali tanda +.")
            If dtpTglLahir.Value.Date > Date.Today Then Return ShowValidationError(dtpTglLahir, "Tanggal lahir tidak boleh di masa depan.")
            If Validator.IsDuplicateNoRm(txtNoRm.Text.Trim(), _selectedId) Then Return ShowValidationError(txtNoRm, "Nomor rekam medis sudah digunakan.")
            If Validator.IsDuplicateNik(txtNik.Text.Trim(), _selectedId) Then Return ShowValidationError(txtNik, "NIK sudah terdaftar.")
            Return True
        End Function

        Private Function ShowValidationError(control As Control, message As String) As Boolean
            errPasien.SetError(control, message)
            control.Focus()
            Return False
        End Function

        Private Function PatientParameters() As Dictionary(Of String, Object)
            Return New Dictionary(Of String, Object) From {
                {"@rm", txtNoRm.Text.Trim()}, {"@nik", txtNik.Text.Trim()}, {"@nama", txtNama.Text.Trim()},
                {"@lahir", dtpTglLahir.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                {"@jk", If(rdoLaki.Checked, "Laki-laki", "Perempuan")},
                {"@alamat", txtAlamat.Text.Trim()}, {"@hp", txtNoHp.Text.Trim()}
            }
        End Function

        Private Sub btnGenerateRm_Click(sender As Object, e As EventArgs) Handles btnGenerateRm.Click
            Try
                Dim year As String = Date.Today.Year.ToString(CultureInfo.InvariantCulture)
                Dim maxVal As Object = Db.ExecuteScalar("SELECT MAX(CAST(substr(no_rm, 9) AS INTEGER)) FROM tb_pasien WHERE no_rm LIKE @prefix;",
                    New Dictionary(Of String, Object) From {{"@prefix", "RM-" & year & "-%"}})
                Dim nextNumber As Integer = If(maxVal Is Nothing OrElse Convert.IsDBNull(maxVal), 1, Convert.ToInt32(maxVal) + 1)
                txtNoRm.Text = $"RM-{year}-{nextNumber:0000}"
            Catch ex As Exception
                AppLogger.LogError("FrmPasien.btnGenerateRm_Click", ex)
                MessageBox.Show("Nomor rekam medis tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            If _selectedId.HasValue Then
                SimpanPerubahan()
            Else
                SimpanBaru()
            End If
        End Sub

        Private Sub SimpanBaru()
            If Not ValidateInput() Then Return
            Try
                Db.ExecuteNonQuery("INSERT INTO tb_pasien (no_rm, nik, nama_pasien, tgl_lahir, jenis_kelamin, alamat, no_hp) VALUES (@rm, @nik, @nama, @lahir, @jk, @alamat, @hp);", PatientParameters())
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmPasien.SimpanBaru", ex)
                MessageBox.Show("Data pasien tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SimpanPerubahan()
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = PatientParameters()
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery("UPDATE tb_pasien SET no_rm=@rm, nik=@nik, nama_pasien=@nama, tgl_lahir=@lahir, jenis_kelamin=@jk, alamat=@alamat, no_hp=@hp WHERE id_pasien=@id;", parameters)
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmPasien.SimpanPerubahan", ex)
                MessageBox.Show("Data pasien tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE id_pasien=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Pasien tidak dapat dihapus karena sudah memiliki data antrean atau kunjungan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus data pasien yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_pasien WHERE id_pasien=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmPasien.btnHapus_Click", ex)
                MessageBox.Show("Data pasien tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvPasien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPasien.CellClick
            If e.RowIndex < 0 Then Return
            Dim id As Integer = Convert.ToInt32(dgvPasien.Rows(e.RowIndex).Cells(colIdPasien.Name).Value)
            Try
                Dim result As DataTable = Db.GetTable("SELECT * FROM tb_pasien WHERE id_pasien=@id;", New Dictionary(Of String, Object) From {{"@id", id}})
                If result.Rows.Count = 0 Then Return
                Dim row As DataRow = result.Rows(0)
                _selectedId = id
                Dim noRm As String = Convert.ToString(row("no_rm"))
                Dim nama As String = Convert.ToString(row("nama_pasien"))
                Dim tglLahir As Date = Date.ParseExact(Convert.ToString(row("tgl_lahir")), "yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim jk As String = Convert.ToString(row("jenis_kelamin"))

                txtNoRm.Text = noRm
                txtNik.Text = Convert.ToString(row("nik"))
                txtNama.Text = nama
                dtpTglLahir.Value = tglLahir
                rdoLaki.Checked = jk = "Laki-laki"
                rdoPerempuan.Checked = Not rdoLaki.Checked
                txtAlamat.Text = If(row.IsNull("alamat"), String.Empty, Convert.ToString(row("alamat")))
                txtNoHp.Text = If(row.IsNull("no_hp"), String.Empty, Convert.ToString(row("no_hp")))
                btnLihatRiwayat.Enabled = True
                UpdateEditorButtonState()
                UpdatePatientSummary(id, nama, noRm, tglLahir, jk)
            Catch ex As Exception
                AppLogger.LogError("FrmPasien.dgvPasien_CellClick", ex)
                MessageBox.Show("Data pasien yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
            RefreshData()
        End Sub

        Private Sub cmbFilterJk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterJk.SelectedIndexChanged
            If IsHandleCreated Then RefreshData()
        End Sub

        Private Sub btnLihatRiwayat_Click(sender As Object, e As EventArgs) Handles btnLihatRiwayat.Click
            If Not _selectedId.HasValue Then Return
            Using dlg As New FrmRiwayatPasien(_selectedId.Value)
                dlg.ShowDialog(Me)
            End Using
        End Sub

        Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
            SetNewMode()
        End Sub

        Private Sub SetNewMode()
            _selectedId = Nothing
            txtNoRm.Clear()
            txtNik.Clear()
            txtNama.Clear()
            txtAlamat.Clear()
            txtNoHp.Clear()
            dtpTglLahir.Value = Date.Today
            rdoLaki.Checked = False
            rdoPerempuan.Checked = False
            errPasien.Clear()
            btnLihatRiwayat.Enabled = False
            UpdateEditorButtonState()
            ResetPatientSummary()
        End Sub
    End Class
End Namespace
