Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports System.Data

Namespace Forms
    Partial Public Class FrmDokter
        Private _selectedId As Integer?
        Private _currentFotoPath As String = String.Empty
        Private _pendingFotoSourcePath As String = String.Empty
        Private _fotoRemoved As Boolean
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
            tlpFilter.BackColor = Theme.WarnaPermukaan
            flpDokter.BackColor = Theme.WarnaPermukaan
            Theme.EnableDoubleBuffering(flpDokter)

            Theme.StyleCard(pnlEditor)
            Theme.StyleCard(pnlGridAtas)
            Theme.StyleCard(pnlDaftarDokter)

            lblJudulEditor.Font = Theme.FontSubJudul
            lblJudulEditor.ForeColor = Theme.WarnaUtama
            lblKosong.Font = Theme.FontBiasa
            lblKosong.ForeColor = Theme.WarnaTeksRedup

            picFotoDokter.BackColor = Theme.WarnaPanelLembut

            For Each lbl As Label In New Label() {lblFotoDokter, lblNamaDokter, lblPoli, lblJadwalHari, lblJamMulai, lblJamSelesai, lblCari, lblFilterPoli}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            chkAktif.Font = Theme.FontBiasa
            chkAktif.ForeColor = Theme.WarnaTeks

            Theme.StyleSecondaryButton(btnPilihFoto)
            btnPilihFoto.Font = Theme.FontKecilBold

            Theme.StyleDangerButton(btnHapusFoto)
            btnHapusFoto.Font = Theme.FontKecilBold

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

        Private Sub FrmDokter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbPoli.Items.Clear()
            cmbPoli.Items.AddRange(PoliHelper.GetAllPoli())

            cmbFilterPoli.Items.Clear()
            cmbFilterPoli.Items.Add("Semua")
            cmbFilterPoli.Items.AddRange(PoliHelper.GetAllPoli())
            cmbFilterPoli.SelectedIndex = 0

            ApplyRoleAccess()
            SetNewMode()
            RefreshData()
        End Sub

        Private Sub FrmDokter_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            ClearPreviewImage()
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
                btnSimpan.Text = "Tambah Dokter"
                btnSimpan.Image = _iconSimpanBaru
                btnSimpan.Enabled = True
                btnHapus.Enabled = False
            End If
        End Sub

        Private Function IsAdminRole() As Boolean
            Return String.Equals(SessionInfo.Role, "Admin", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Sub ApplyRoleAccess()
            Dim isAdmin As Boolean = IsAdminRole()
            Dim hasPhoto As Boolean = Not String.IsNullOrEmpty(_pendingFotoSourcePath) OrElse (Not String.IsNullOrEmpty(_currentFotoPath) AndAlso Not _fotoRemoved)
            btnPilihFoto.Visible = isAdmin
            btnPilihFoto.Enabled = isAdmin
            btnHapusFoto.Visible = isAdmin
            btnHapusFoto.Enabled = isAdmin AndAlso hasPhoto
        End Sub

        Private Sub ClearPreviewImage()
            Dim oldImage As Image = picFotoDokter.Image
            picFotoDokter.Image = Nothing
            If oldImage IsNot Nothing Then oldImage.Dispose()
        End Sub

        Private Sub SetPreviewPhoto(img As Image)
            ClearPreviewImage()
            If img IsNot Nothing Then
                picFotoDokter.SizeMode = PictureBoxSizeMode.Zoom
                picFotoDokter.Image = img
            Else
                picFotoDokter.SizeMode = PictureBoxSizeMode.CenterImage
                picFotoDokter.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Dokter, Theme.WarnaTeksRedup, 34)
            End If
        End Sub

        Private Function ComputeDokterCardWidth() As Integer
            Dim availableWidth As Integer = flpDokter.ClientSize.Width - flpDokter.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 6
            Return Math.Max(210, (availableWidth - (3 * 10)) \ 3)
        End Function

        Private Function ComputeDokterCardHeight() As Integer
            Dim dpiScale As Single = Math.Max(1.0F, CSng(flpDokter.DeviceDpi) / 96.0F)
            Return Math.Max(142, CInt(Math.Round(142.0F * dpiScale)))
        End Function

        Public Sub RefreshData()
            Try
                ApplyRoleAccess()
                Dim sql As String = "SELECT id_dokter, nama_dokter, poli, jadwal_hari, jam_mulai, jam_selesai, aktif, COALESCE(foto_path, '') AS foto_path FROM tb_dokter WHERE nama_dokter LIKE @cari"
                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCari.Text.Trim() & "%"}}
                If cmbFilterPoli.SelectedIndex > 0 Then
                    sql &= " AND poli = @poli"
                    parameters.Add("@poli", Convert.ToString(cmbFilterPoli.SelectedItem))
                End If
                sql &= " ORDER BY poli, nama_dokter;"
                Dim table As DataTable = Db.GetTable(sql, parameters)
                RenderDoctorCards(table)
            Catch ex As Exception
                AppLogger.LogError("FrmDokter.RefreshData", ex)
                MessageBox.Show("Data dokter tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RenderDoctorCards(table As DataTable)
            Dim cardWidth As Integer = ComputeDokterCardWidth()
            Dim cardHeight As Integer = ComputeDokterCardHeight()

            flpDokter.SuspendLayout()
            Try
                While flpDokter.Controls.Count > 0
                    flpDokter.Controls(0).Dispose()
                End While

                For Each row As DataRow In table.Rows
                    Dim id As Integer = Convert.ToInt32(row("id_dokter"))
                    Dim nama As String = Convert.ToString(row("nama_dokter"))
                    Dim poli As String = Convert.ToString(row("poli"))
                    Dim hari As String = If(row.IsNull("jadwal_hari"), String.Empty, Convert.ToString(row("jadwal_hari")))
                    Dim mulai As String = If(row.IsNull("jam_mulai"), String.Empty, Convert.ToString(row("jam_mulai")))
                    Dim selesai As String = If(row.IsNull("jam_selesai"), String.Empty, Convert.ToString(row("jam_selesai")))
                    Dim aktif As Boolean = Convert.ToInt32(row("aktif")) = 1
                    Dim fotoPath As String = If(row.IsNull("foto_path"), String.Empty, Convert.ToString(row("foto_path")))

                    Dim card As New DokterCard(id, nama, poli, hari, mulai, selesai, aktif, fotoPath, cardWidth, cardHeight)
                    card.IsSelected = _selectedId.HasValue AndAlso _selectedId.Value = id
                    AddHandler card.CardClicked, AddressOf DokterCard_Clicked
                    flpDokter.Controls.Add(card)
                Next

                lblKosong.Visible = table.Rows.Count = 0
                flpDokter.Visible = table.Rows.Count > 0
            Finally
                flpDokter.ResumeLayout()
            End Try
        End Sub

        Private Sub flpDokter_SizeChanged(sender As Object, e As EventArgs) Handles flpDokter.SizeChanged
            If Not IsHandleCreated OrElse flpDokter.Controls.Count = 0 Then Return
            Dim cardWidth As Integer = ComputeDokterCardWidth()
            Dim cardHeight As Integer = ComputeDokterCardHeight()
            flpDokter.SuspendLayout()
            Try
                For Each ctrl As Control In flpDokter.Controls
                    Dim card As DokterCard = TryCast(ctrl, DokterCard)
                    If card IsNot Nothing AndAlso (card.Width <> cardWidth OrElse card.Height <> cardHeight) Then
                        card.Size = New Size(cardWidth, cardHeight)
                    End If
                Next
            Finally
                flpDokter.ResumeLayout()
            End Try
        End Sub

        Private Sub DokterCard_Clicked(sender As Object, e As EventArgs)
            Dim clicked As DokterCard = TryCast(sender, DokterCard)
            If clicked Is Nothing Then Return
            LoadDoctorIntoEditor(clicked.DokterId)
        End Sub

        Private Sub LoadDoctorIntoEditor(id As Integer)
            Try
                Dim result As DataTable = Db.GetTable("SELECT id_dokter, nama_dokter, poli, jadwal_hari, jam_mulai, jam_selesai, aktif, COALESCE(foto_path, '') AS foto_path FROM tb_dokter WHERE id_dokter=@id;",
                    New Dictionary(Of String, Object) From {{"@id", id}})
                If result.Rows.Count = 0 Then Return
                Dim row As DataRow = result.Rows(0)
                _selectedId = id
                _currentFotoPath = Convert.ToString(row("foto_path"))
                _pendingFotoSourcePath = String.Empty
                _fotoRemoved = False

                txtNamaDokter.Text = Convert.ToString(row("nama_dokter"))
                cmbPoli.SelectedItem = Convert.ToString(row("poli"))
                txtJadwalHari.Text = If(row.IsNull("jadwal_hari"), String.Empty, Convert.ToString(row("jadwal_hari")))
                txtJamMulai.Text = If(row.IsNull("jam_mulai"), String.Empty, Convert.ToString(row("jam_mulai")))
                txtJamSelesai.Text = If(row.IsNull("jam_selesai"), String.Empty, Convert.ToString(row("jam_selesai")))
                chkAktif.Checked = Convert.ToInt32(row("aktif")) = 1

                SetPreviewPhoto(PhotoHelper.LoadPhoto(_currentFotoPath))
                ApplyRoleAccess()

                UpdateEditorButtonState()
                UpdateSelectedCardVisual()
            Catch ex As Exception
                AppLogger.LogError("FrmDokter.LoadDoctorIntoEditor", ex)
                MessageBox.Show("Data dokter yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdateSelectedCardVisual()
            For Each ctrl As Control In flpDokter.Controls
                Dim card As DokterCard = TryCast(ctrl, DokterCard)
                If card IsNot Nothing Then
                    card.IsSelected = _selectedId.HasValue AndAlso card.DokterId = _selectedId.Value
                End If
            Next
        End Sub

        Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
            If Not IsAdminRole() Then Return
            dlgPilihFoto.Filter = PhotoHelper.ImageFileFilter
            If dlgPilihFoto.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim previewImg As Image = PhotoHelper.LoadPhotoFromFile(dlgPilihFoto.FileName)
            If previewImg Is Nothing Then
                MessageBox.Show("File gambar tidak dapat dibaca. Pilih file JPG, PNG, atau BMP yang valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            _pendingFotoSourcePath = dlgPilihFoto.FileName
            _fotoRemoved = False
            SetPreviewPhoto(previewImg)
            ApplyRoleAccess()
        End Sub

        Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
            If Not IsAdminRole() Then Return
            _pendingFotoSourcePath = String.Empty
            _fotoRemoved = True
            SetPreviewPhoto(Nothing)
            ApplyRoleAccess()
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

        Private Function DokterParameters(fotoPath As String) As Dictionary(Of String, Object)
            Return New Dictionary(Of String, Object) From {
                {"@nama", txtNamaDokter.Text.Trim()},
                {"@poli", Convert.ToString(cmbPoli.SelectedItem)},
                {"@hari", txtJadwalHari.Text.Trim()},
                {"@mulai", txtJamMulai.Text.Trim()},
                {"@selesai", txtJamSelesai.Text.Trim()},
                {"@aktif", If(chkAktif.Checked, 1, 0)},
                {"@foto", If(String.IsNullOrWhiteSpace(fotoPath), CObj(DBNull.Value), fotoPath)}
            }
        End Function

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            If _selectedId.HasValue Then
                SimpanPerubahan()
            Else
                SimpanBaru()
            End If
        End Sub

        Private Sub SimpanBaru()
            If Not ValidateInput() Then Return
            Dim savedFotoPath As String = String.Empty
            Try
                If IsAdminRole() AndAlso Not String.IsNullOrEmpty(_pendingFotoSourcePath) Then
                    savedFotoPath = PhotoHelper.SavePhoto(_pendingFotoSourcePath, "dokter")
                End If
                Db.ExecuteNonQuery("INSERT INTO tb_dokter (nama_dokter, poli, jadwal_hari, jam_mulai, jam_selesai, aktif, foto_path) VALUES (@nama, @poli, @hari, @mulai, @selesai, @aktif, @foto);", DokterParameters(savedFotoPath))
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                If Not String.IsNullOrEmpty(savedFotoPath) Then PhotoHelper.DeletePhotoIfExists(savedFotoPath)
                AppLogger.LogError("FrmDokter.SimpanBaru", ex)
                MessageBox.Show("Data dokter tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SimpanPerubahan()
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Dim oldFotoPath As String = _currentFotoPath
            Dim newFotoPath As String = _currentFotoPath
            Dim newlySavedPath As String = String.Empty
            Try
                If IsAdminRole() Then
                    If Not String.IsNullOrEmpty(_pendingFotoSourcePath) Then
                        newlySavedPath = PhotoHelper.SavePhoto(_pendingFotoSourcePath, "dokter")
                        newFotoPath = newlySavedPath
                    ElseIf _fotoRemoved Then
                        newFotoPath = String.Empty
                    End If
                End If

                Dim parameters As Dictionary(Of String, Object) = DokterParameters(newFotoPath)
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery("UPDATE tb_dokter SET nama_dokter=@nama, poli=@poli, jadwal_hari=@hari, jam_mulai=@mulai, jam_selesai=@selesai, aktif=@aktif, foto_path=@foto WHERE id_dokter=@id;", parameters)

                If Not String.IsNullOrEmpty(oldFotoPath) AndAlso Not String.Equals(oldFotoPath, newFotoPath, StringComparison.OrdinalIgnoreCase) Then
                    PhotoHelper.DeletePhotoIfExists(oldFotoPath)
                End If

                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                If Not String.IsNullOrEmpty(newlySavedPath) Then PhotoHelper.DeletePhotoIfExists(newlySavedPath)
                AppLogger.LogError("FrmDokter.SimpanPerubahan", ex)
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
            Dim oldFotoPath As String = _currentFotoPath
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_dokter WHERE id_dokter=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                If Not String.IsNullOrEmpty(oldFotoPath) Then PhotoHelper.DeletePhotoIfExists(oldFotoPath)
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmDokter.btnHapus_Click", ex)
                MessageBox.Show("Data dokter tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            _currentFotoPath = String.Empty
            _pendingFotoSourcePath = String.Empty
            _fotoRemoved = False
            txtNamaDokter.Clear()
            If cmbPoli.Items.Count > 0 Then cmbPoli.SelectedIndex = 0
            txtJadwalHari.Clear()
            txtJamMulai.Clear()
            txtJamSelesai.Clear()
            chkAktif.Checked = True
            errDokter.Clear()
            SetPreviewPhoto(Nothing)
            ApplyRoleAccess()
            UpdateEditorButtonState()
            UpdateSelectedCardVisual()
        End Sub
    End Class
End Namespace
