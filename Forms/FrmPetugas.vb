Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports System.Data

Namespace Forms
    Partial Public Class FrmPetugas
        Private _selectedId As Integer?
        Private _selectedRole As String = String.Empty
        Private _selectedAktif As Boolean
        Private _iconSimpanBaru As Bitmap
        Private _iconSimpanUbah As Bitmap

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKanan.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlEditor)
            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlGridPetugas)
            Theme.StyleGrid(dgvPetugas)

            lblJudulEditor.Font = Theme.FontSubJudul
            lblJudulEditor.ForeColor = Theme.WarnaUtama
            lblHintPassword.Font = Theme.FontKecil
            lblHintPassword.ForeColor = Theme.WarnaTeksRedup

            For Each lbl As Label In New Label() {lblUsername, lblNamaLengkap, lblRole, lblPassword, lblCari, lblFilterRole}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            chkAktif.Font = Theme.FontBiasa
            chkAktif.ForeColor = Theme.WarnaTeks

            _iconSimpanBaru = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            _iconSimpanUbah = IconHelper.GetIconBitmap(IconHelper.AppIcon.Edit, Color.White, 16)

            Theme.StylePrimaryButton(btnSimpan)
            btnSimpan.ImageOffset = New Point(-4, 0)

            Theme.StyleDangerButton(btnHapus)
            btnHapus.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hapus, Color.White, 16)
            btnHapus.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnBersihkan)
            UpdateEditorButtonState()
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmPetugas_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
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
                btnSimpan.Text = "Tambah Petugas"
                btnSimpan.Image = _iconSimpanBaru
                btnSimpan.Enabled = True
                btnHapus.Enabled = False
            End If
        End Sub

        Private Sub FrmPetugas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterRole.SelectedIndex = 0
            SetNewMode()
            RefreshData()
        End Sub

        Public Sub RefreshData()
            Try
                Dim sql As String = "SELECT id_petugas, username, nama_lengkap, role, aktif, CASE WHEN aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS status_aktif " &
                    "FROM tb_petugas WHERE (username LIKE @cari OR nama_lengkap LIKE @cari)"
                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCari.Text.Trim() & "%"}}
                If cmbFilterRole.SelectedIndex > 0 Then
                    sql &= " AND role = @role"
                    parameters.Add("@role", Convert.ToString(cmbFilterRole.SelectedItem))
                End If
                sql &= " ORDER BY role ASC, nama_lengkap ASC;"
                dgvPetugas.DataSource = Db.GetTable(sql, parameters)
            Catch ex As Exception
                AppLogger.LogError("FrmPetugas.RefreshData", ex)
                MessageBox.Show("Data petugas tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function ValidateInput(isNew As Boolean) As Boolean
            errPetugas.Clear()
            Dim username As String = txtUsername.Text.Trim()
            If Not Validator.IsRequired(username) Then
                Return ShowValidationError(txtUsername, "Username wajib diisi.")
            End If
            If username.Any(AddressOf Char.IsWhiteSpace) Then
                Return ShowValidationError(txtUsername, "Username tidak boleh mengandung spasi.")
            End If

            Dim dupSql As String = "SELECT COUNT(*) FROM tb_petugas WHERE LOWER(username) = LOWER(@username)"
            Dim dupParams As New Dictionary(Of String, Object) From {{"@username", username}}
            If _selectedId.HasValue Then
                dupSql &= " AND id_petugas <> @id"
                dupParams.Add("@id", _selectedId.Value)
            End If
            If Convert.ToInt32(Db.ExecuteScalar(dupSql, dupParams)) > 0 Then
                Return ShowValidationError(txtUsername, "Username sudah digunakan.")
            End If

            If Not Validator.IsRequired(txtNamaLengkap.Text) Then
                Return ShowValidationError(txtNamaLengkap, "Nama lengkap wajib diisi.")
            End If
            If cmbRole.SelectedIndex < 0 Then
                Return ShowValidationError(cmbRole, "Pilih peran petugas.")
            End If

            Dim password As String = txtPassword.Text
            If isNew Then
                If password.Length < 6 Then
                    Return ShowValidationError(txtPassword, "Password wajib minimal 6 karakter.")
                End If
            ElseIf password.Length > 0 AndAlso password.Length < 6 Then
                Return ShowValidationError(txtPassword, "Password baru minimal 6 karakter.")
            End If

            Return True
        End Function

        Private Function ShowValidationError(control As Control, message As String) As Boolean
            errPetugas.SetError(control, message)
            control.Focus()
            Return False
        End Function

        Private Function CountOtherActiveAdmins(excludeId As Integer) As Integer
            Return Convert.ToInt32(Db.ExecuteScalar(
                "SELECT COUNT(*) FROM tb_petugas WHERE role = 'Admin' AND aktif = 1 AND id_petugas <> @id;",
                New Dictionary(Of String, Object) From {{"@id", excludeId}}))
        End Function

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            If _selectedId.HasValue Then
                SimpanPerubahan()
            Else
                SimpanBaru()
            End If
        End Sub

        Private Sub SimpanBaru()
            If Not ValidateInput(True) Then Return
            Try
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@username", txtUsername.Text.Trim()},
                    {"@hash", Security.HashPassword(txtPassword.Text)},
                    {"@nama", txtNamaLengkap.Text.Trim()},
                    {"@role", Convert.ToString(cmbRole.SelectedItem)},
                    {"@aktif", If(chkAktif.Checked, 1, 0)}
                }
                Db.ExecuteNonQuery("INSERT INTO tb_petugas (username, password_hash, nama_lengkap, role, aktif) VALUES (@username, @hash, @nama, @role, @aktif);", parameters)
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
                MessageBox.Show("Akun petugas berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmPetugas.SimpanBaru", ex)
                MessageBox.Show("Data petugas tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SimpanPerubahan()
            If Not _selectedId.HasValue OrElse Not ValidateInput(False) Then Return

            Dim targetId As Integer = _selectedId.Value
            Dim newRole As String = Convert.ToString(cmbRole.SelectedItem)
            Dim newAktif As Boolean = chkAktif.Checked

            ' Proteksi akun yang sedang login
            If targetId = SessionInfo.IdPetugas AndAlso Not newAktif Then
                MessageBox.Show("Anda tidak dapat menonaktifkan akun yang sedang dipakai login.", "Proteksi Keamanan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Proteksi satu-satunya Admin aktif
            Dim wasActiveAdmin As Boolean = String.Equals(_selectedRole, "Admin", StringComparison.OrdinalIgnoreCase) AndAlso _selectedAktif
            Dim willRemainActiveAdmin As Boolean = String.Equals(newRole, "Admin", StringComparison.OrdinalIgnoreCase) AndAlso newAktif
            If wasActiveAdmin AndAlso Not willRemainActiveAdmin Then
                If CountOtherActiveAdmins(targetId) = 0 Then
                    MessageBox.Show("Tidak dapat menurunkan peran atau menonaktifkan satu-satunya akun Admin aktif.", "Proteksi Keamanan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            Try
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@username", txtUsername.Text.Trim()},
                    {"@nama", txtNamaLengkap.Text.Trim()},
                    {"@role", newRole},
                    {"@aktif", If(newAktif, 1, 0)},
                    {"@id", targetId}
                }
                If txtPassword.Text.Length > 0 Then
                    parameters.Add("@hash", Security.HashPassword(txtPassword.Text))
                    Db.ExecuteNonQuery("UPDATE tb_petugas SET username=@username, nama_lengkap=@nama, role=@role, aktif=@aktif, password_hash=@hash WHERE id_petugas=@id;", parameters)
                Else
                    Db.ExecuteNonQuery("UPDATE tb_petugas SET username=@username, nama_lengkap=@nama, role=@role, aktif=@aktif WHERE id_petugas=@id;", parameters)
                End If

                If targetId = SessionInfo.IdPetugas Then
                    SessionInfo.Username = txtUsername.Text.Trim()
                    SessionInfo.NamaPetugas = txtNamaLengkap.Text.Trim()
                    SessionInfo.Role = newRole
                End If

                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
                MessageBox.Show("Data petugas berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmPetugas.SimpanPerubahan", ex)
                MessageBox.Show("Data petugas tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            Dim targetId As Integer = _selectedId.Value

            If targetId = SessionInfo.IdPetugas Then
                MessageBox.Show("Anda tidak dapat menghapus akun yang sedang dipakai login.", "Proteksi Keamanan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If String.Equals(_selectedRole, "Admin", StringComparison.OrdinalIgnoreCase) AndAlso _selectedAktif Then
                If CountOtherActiveAdmins(targetId) = 0 Then
                    MessageBox.Show("Tidak dapat menghapus satu-satunya akun Admin aktif.", "Proteksi Keamanan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            If MessageBox.Show("Hapus akun petugas yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

            Try
                Db.ExecuteNonQuery("DELETE FROM tb_petugas WHERE id_petugas=@id;", New Dictionary(Of String, Object) From {{"@id", targetId}})
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmPetugas.btnHapus_Click", ex)
                MessageBox.Show("Data petugas tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvPetugas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPetugas.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvPetugas.Rows(e.RowIndex)
                _selectedId = Convert.ToInt32(row.Cells(colIdPetugas.Name).Value)
                _selectedRole = Convert.ToString(row.Cells(colRole.Name).Value)
                _selectedAktif = Convert.ToInt32(row.Cells(colAktif.Name).Value) = 1

                txtUsername.Text = Convert.ToString(row.Cells(colUsername.Name).Value)
                txtNamaLengkap.Text = Convert.ToString(row.Cells(colNamaLengkap.Name).Value)
                cmbRole.SelectedItem = _selectedRole
                If cmbRole.SelectedIndex < 0 AndAlso cmbRole.Items.Count > 0 Then cmbRole.SelectedIndex = 0
                txtPassword.Clear()
                chkAktif.Checked = _selectedAktif
                errPetugas.Clear()

                UpdateEditorButtonState()
            Catch ex As Exception
                AppLogger.LogError("FrmPetugas.dgvPetugas_CellClick", ex)
                MessageBox.Show("Data petugas yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvPetugas_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPetugas.CellFormatting
            Theme.FormatStatusCell(dgvPetugas, colStatus.Name, e)
        End Sub

        Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
            RefreshData()
        End Sub

        Private Sub cmbFilterRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterRole.SelectedIndexChanged
            If IsHandleCreated Then RefreshData()
        End Sub

        Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
            SetNewMode()
        End Sub

        Private Sub SetNewMode()
            _selectedId = Nothing
            _selectedRole = String.Empty
            _selectedAktif = True
            txtUsername.Clear()
            txtNamaLengkap.Clear()
            If cmbRole.Items.Count > 0 Then cmbRole.SelectedIndex = 1 ' Default Perawat
            txtPassword.Clear()
            chkAktif.Checked = True
            errPetugas.Clear()
            UpdateEditorButtonState()
        End Sub
    End Class
End Namespace
