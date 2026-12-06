Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data

Namespace Forms
    Partial Public Class FrmPasien
        Private _selectedId As Integer?

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            pnlKanan.BackColor = Theme.WarnaLatar
            pnlSpacerGrid.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlEditor)
            Theme.StyleCard(pnlGridAtas)
            Theme.StyleCard(pnlGridPasien)
            Theme.StyleGrid(dgvPasien)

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

            Theme.StylePrimaryButton(btnSimpan)
            btnSimpan.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            btnSimpan.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnUbah)
            btnUbah.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Edit, Theme.WarnaUtama, 16)
            btnUbah.ImageOffset = New Point(-4, 0)

            Theme.StyleDangerButton(btnHapus)
            btnHapus.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hapus, Color.White, 16)
            btnHapus.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnBersihkan)
            Theme.StyleSecondaryButton(btnGenerateRm)
            btnGenerateRm.Height = 30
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
                MessageBox.Show("Data pasien tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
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
                {"@lahir", dtpTglLahir.Value.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)},
                {"@jk", If(rdoLaki.Checked, "Laki-laki", "Perempuan")},
                {"@alamat", txtAlamat.Text.Trim()}, {"@hp", txtNoHp.Text.Trim()}
            }
        End Function

        Private Sub btnGenerateRm_Click(sender As Object, e As EventArgs) Handles btnGenerateRm.Click
            Try
                Dim year As String = Date.Today.Year.ToString(Globalization.CultureInfo.InvariantCulture)
                Dim count As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_pasien WHERE no_rm LIKE @prefix;",
                    New Dictionary(Of String, Object) From {{"@prefix", "RM-" & year & "-%"}}))
                txtNoRm.Text = $"RM-{year}-{count + 1:0000}"
            Catch ex As Exception
                MessageBox.Show("Nomor rekam medis tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            If Not ValidateInput() Then Return
            Try
                Db.ExecuteNonQuery("INSERT INTO tb_pasien (no_rm, nik, nama_pasien, tgl_lahir, jenis_kelamin, alamat, no_hp) VALUES (@rm, @nik, @nama, @lahir, @jk, @alamat, @hp);", PatientParameters())
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data pasien tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = PatientParameters()
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery("UPDATE tb_pasien SET no_rm=@rm, nik=@nik, nama_pasien=@nama, tgl_lahir=@lahir, jenis_kelamin=@jk, alamat=@alamat, no_hp=@hp WHERE id_pasien=@id;", parameters)
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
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
                txtNoRm.Text = Convert.ToString(row("no_rm"))
                txtNik.Text = Convert.ToString(row("nik"))
                txtNama.Text = Convert.ToString(row("nama_pasien"))
                dtpTglLahir.Value = Date.ParseExact(Convert.ToString(row("tgl_lahir")), "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                rdoLaki.Checked = Convert.ToString(row("jenis_kelamin")) = "Laki-laki"
                rdoPerempuan.Checked = Not rdoLaki.Checked
                txtAlamat.Text = If(row.IsNull("alamat"), String.Empty, Convert.ToString(row("alamat")))
                txtNoHp.Text = If(row.IsNull("no_hp"), String.Empty, Convert.ToString(row("no_hp")))
                btnSimpan.Enabled = False
                btnUbah.Enabled = True
                btnHapus.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Data pasien yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
            RefreshData()
        End Sub

        Private Sub cmbFilterJk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterJk.SelectedIndexChanged
            If IsHandleCreated Then RefreshData()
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
            btnSimpan.Enabled = True
            btnUbah.Enabled = False
            btnHapus.Enabled = False
        End Sub
    End Class
End Namespace
