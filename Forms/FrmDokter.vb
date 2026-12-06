Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data

Namespace Forms
    Partial Public Class FrmDokter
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
            Theme.StyleCard(pnlGridDokter)
            Theme.StyleGrid(dgvDokter)

            For Each lbl As Label In New Label() {lblNamaDokter, lblPoli, lblJadwalHari, lblJamMulai, lblJamSelesai, lblCari, lblFilterPoli}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            chkAktif.Font = Theme.FontBiasa
            chkAktif.ForeColor = Theme.WarnaTeks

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
        End Sub

        Private Sub FrmDokter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbPoli.Items.Clear()
            cmbPoli.Items.AddRange(PoliHelper.GetAllPoli())

            cmbFilterPoli.Items.Clear()
            cmbFilterPoli.Items.Add("Semua")
            cmbFilterPoli.Items.AddRange(PoliHelper.GetAllPoli())
            cmbFilterPoli.SelectedIndex = 0

            SetNewMode()
            RefreshData()
        End Sub

        Public Sub RefreshData()
            Try
                Dim sql As String = "SELECT id_dokter, nama_dokter, poli, jadwal_hari, jam_mulai, jam_selesai, CASE WHEN aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS status_aktif FROM tb_dokter WHERE nama_dokter LIKE @cari"
                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCari.Text.Trim() & "%"}}
                If cmbFilterPoli.SelectedIndex > 0 Then
                    sql &= " AND poli = @poli"
                    parameters.Add("@poli", Convert.ToString(cmbFilterPoli.SelectedItem))
                End If
                sql &= " ORDER BY poli, nama_dokter;"
                dgvDokter.DataSource = Db.GetTable(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Data dokter tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function ValidateInput() As Boolean
            errDokter.Clear()
            If Not Validator.IsRequired(txtNamaDokter.Text) Then Return ShowValidationError(txtNamaDokter, "Nama dokter wajib diisi.")
            If cmbPoli.SelectedIndex < 0 Then Return ShowValidationError(cmbPoli, "Pilih poli praktik.")
            Return True
        End Function

        Private Function ShowValidationError(control As Control, message As String) As Boolean
            errDokter.SetError(control, message)
            control.Focus()
            Return False
        End Function

        Private Function DokterParameters() As Dictionary(Of String, Object)
            Return New Dictionary(Of String, Object) From {
                {"@nama", txtNamaDokter.Text.Trim()},
                {"@poli", Convert.ToString(cmbPoli.SelectedItem)},
                {"@hari", txtJadwalHari.Text.Trim()},
                {"@mulai", txtJamMulai.Text.Trim()},
                {"@selesai", txtJamSelesai.Text.Trim()},
                {"@aktif", If(chkAktif.Checked, 1, 0)}
            }
        End Function

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            If Not ValidateInput() Then Return
            Try
                Db.ExecuteNonQuery("INSERT INTO tb_dokter (nama_dokter, poli, jadwal_hari, jam_mulai, jam_selesai, aktif) VALUES (@nama, @poli, @hari, @mulai, @selesai, @aktif);", DokterParameters())
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data dokter tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = DokterParameters()
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery("UPDATE tb_dokter SET nama_dokter=@nama, poli=@poli, jadwal_hari=@hari, jam_mulai=@mulai, jam_selesai=@selesai, aktif=@aktif WHERE id_dokter=@id;", parameters)
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data dokter tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean WHERE id_dokter=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Dokter tidak dapat dihapus karena sudah tercatat pada data antrean.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus data dokter yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_dokter WHERE id_dokter=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data dokter tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvDokter_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDokter.CellClick
            If e.RowIndex < 0 Then Return
            Dim id As Integer = Convert.ToInt32(dgvDokter.Rows(e.RowIndex).Cells(colIdDokter.Name).Value)
            Try
                Dim result As DataTable = Db.GetTable("SELECT * FROM tb_dokter WHERE id_dokter=@id;", New Dictionary(Of String, Object) From {{"@id", id}})
                If result.Rows.Count = 0 Then Return
                Dim row As DataRow = result.Rows(0)
                _selectedId = id
                txtNamaDokter.Text = Convert.ToString(row("nama_dokter"))
                cmbPoli.SelectedItem = Convert.ToString(row("poli"))
                txtJadwalHari.Text = If(row.IsNull("jadwal_hari"), String.Empty, Convert.ToString(row("jadwal_hari")))
                txtJamMulai.Text = If(row.IsNull("jam_mulai"), String.Empty, Convert.ToString(row("jam_mulai")))
                txtJamSelesai.Text = If(row.IsNull("jam_selesai"), String.Empty, Convert.ToString(row("jam_selesai")))
                chkAktif.Checked = Convert.ToInt32(row("aktif")) = 1
                btnSimpan.Enabled = False
                btnUbah.Enabled = True
                btnHapus.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Data dokter yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
            RefreshData()
        End Sub

        Private Sub cmbFilterPoli_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterPoli.SelectedIndexChanged
            If IsHandleCreated Then RefreshData()
        End Sub

        Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
            SetNewMode()
        End Sub

        Private Sub SetNewMode()
            _selectedId = Nothing
            txtNamaDokter.Clear()
            If cmbPoli.Items.Count > 0 Then cmbPoli.SelectedIndex = 0
            txtJadwalHari.Clear()
            txtJamMulai.Clear()
            txtJamSelesai.Clear()
            chkAktif.Checked = True
            errDokter.Clear()
            btnSimpan.Enabled = True
            btnUbah.Enabled = False
            btnHapus.Enabled = False
        End Sub
    End Class
End Namespace
