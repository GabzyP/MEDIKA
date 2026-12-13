Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmMasterKamar
        Private _selectedId As Integer?
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private _iconSimpanBaru As Bitmap
        Private _iconSimpanUbah As Bitmap

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon

            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKanan.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlEditor)
            Theme.StyleCard(pnlGrid)
            Theme.StyleGrid(dgvKamar)

            lblJudulEditor.Font = Theme.FontSubJudul
            lblJudulEditor.ForeColor = Theme.WarnaUtama

            For Each lbl As Label In New Label() {lblKode, lblNama, lblKelas, lblKapasitas, lblTarif}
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
            Theme.StyleSecondaryButton(btnTutup)
            UpdateEditorButtonState()
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmMasterKamar_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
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
                btnSimpan.Text = "Tambah Kamar"
                btnSimpan.Image = _iconSimpanBaru
                btnSimpan.Enabled = True
                btnHapus.Enabled = False
            End If
        End Sub

        Private Sub FrmMasterKamar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            dgvKamar.Columns(colTarif.Name).DefaultCellStyle.Format = "C0"
            dgvKamar.Columns(colTarif.Name).DefaultCellStyle.FormatProvider = _idCulture
            SetNewMode()
            RefreshData()
        End Sub

        Private Sub RefreshData()
            Try
                Dim sql As String =
                    "SELECT id_kamar, kode_kamar, nama_kamar, kelas, kapasitas_bed, tarif_per_hari, aktif, " &
                    "CASE WHEN aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS status_aktif " &
                    "FROM tb_kamar ORDER BY kode_kamar;"
                dgvKamar.DataSource = Db.GetTable(sql)
            Catch ex As Exception
                AppLogger.LogError("FrmMasterKamar.RefreshData", ex)
                MessageBox.Show("Master kamar tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function TryParseTarif(ByRef tarif As Decimal) As Boolean
            Dim raw As String = txtTarif.Text.Trim()
            If Decimal.TryParse(raw, NumberStyles.Number Or NumberStyles.AllowCurrencySymbol, _idCulture, tarif) Then Return True
            Return Decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, tarif)
        End Function

        Private Function ValidateInput() As Boolean
            errKamar.Clear()
            Dim kode As String = txtKode.Text.Trim()
            If Not Validator.IsRequired(kode) Then Return ShowValidationError(txtKode, "Kode kamar wajib diisi.")
            If Not Validator.IsRequired(txtNama.Text) Then Return ShowValidationError(txtNama, "Nama kamar wajib diisi.")
            If cmbKelas.SelectedIndex < 0 Then Return ShowValidationError(cmbKelas, "Pilih kelas kamar.")

            Dim tarif As Decimal
            If Not TryParseTarif(tarif) OrElse tarif < 0D Then
                Return ShowValidationError(txtTarif, "Tarif harus berupa angka >= 0.")
            End If

            Dim dupSql As String = "SELECT COUNT(*) FROM tb_kamar WHERE LOWER(kode_kamar) = LOWER(@kode)"
            Dim dupParams As New Dictionary(Of String, Object) From {{"@kode", kode}}
            If _selectedId.HasValue Then
                dupSql &= " AND id_kamar <> @id"
                dupParams.Add("@id", _selectedId.Value)
            End If
            If Convert.ToInt32(Db.ExecuteScalar(dupSql, dupParams)) > 0 Then
                Return ShowValidationError(txtKode, "Kode kamar sudah digunakan.")
            End If

            Return True
        End Function

        Private Function ShowValidationError(control As Control, message As String) As Boolean
            errKamar.SetError(control, message)
            control.Focus()
            Return False
        End Function

        Private Function BuildParameters() As Dictionary(Of String, Object)
            Dim tarif As Decimal
            TryParseTarif(tarif)
            Return New Dictionary(Of String, Object) From {
                {"@kode", txtKode.Text.Trim()},
                {"@nama", txtNama.Text.Trim()},
                {"@kelas", Convert.ToString(cmbKelas.SelectedItem)},
                {"@kapasitas", Convert.ToInt32(nudKapasitas.Value)},
                {"@tarif", tarif},
                {"@aktif", If(chkAktif.Checked, 1, 0)}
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
            Try
                Db.ExecuteNonQuery(
                    "INSERT INTO tb_kamar (kode_kamar, nama_kamar, kelas, kapasitas_bed, tarif_per_hari, aktif) VALUES (@kode, @nama, @kelas, @kapasitas, @tarif, @aktif);",
                    BuildParameters())
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterKamar.SimpanBaru", ex)
                MessageBox.Show("Data kamar tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SimpanPerubahan()
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim terisi As Integer = Convert.ToInt32(Db.ExecuteScalar(
                    "SELECT COUNT(*) FROM tb_rawat_inap WHERE id_kamar = @id AND status_inap = 'Dirawat';",
                    New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}}))
                If Not chkAktif.Checked AndAlso terisi > 0 Then
                    MessageBox.Show($"Kamar tidak dapat dinonaktifkan selama masih ada {terisi} pasien yang sedang dirawat.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    chkAktif.Checked = True
                    Return
                End If
                If Convert.ToInt32(nudKapasitas.Value) < terisi Then
                    MessageBox.Show($"Kapasitas bed tidak boleh lebih kecil dari jumlah pasien yang sedang dirawat saat ini ({terisi}).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim parameters As Dictionary(Of String, Object) = BuildParameters()
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery(
                    "UPDATE tb_kamar SET kode_kamar=@kode, nama_kamar=@nama, kelas=@kelas, kapasitas_bed=@kapasitas, tarif_per_hari=@tarif, aktif=@aktif WHERE id_kamar=@id;",
                    parameters)
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterKamar.SimpanPerubahan", ex)
                MessageBox.Show("Data kamar tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_rawat_inap WHERE id_kamar = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Kamar tidak dapat dihapus karena sudah memiliki riwayat rawat inap.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus data kamar yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

            Try
                Db.ExecuteNonQuery("DELETE FROM tb_kamar WHERE id_kamar = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterKamar.btnHapus_Click", ex)
                MessageBox.Show("Data kamar tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvKamar_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKamar.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvKamar.Rows(e.RowIndex)
                _selectedId = Convert.ToInt32(row.Cells(colId.Name).Value)
                txtKode.Text = Convert.ToString(row.Cells(colKode.Name).Value)
                txtNama.Text = Convert.ToString(row.Cells(colNama.Name).Value)
                cmbKelas.SelectedItem = Convert.ToString(row.Cells(colKelas.Name).Value)
                nudKapasitas.Value = Math.Max(1, Convert.ToInt32(row.Cells(colKapasitas.Name).Value))
                txtTarif.Text = Convert.ToDecimal(row.Cells(colTarif.Name).Value, CultureInfo.InvariantCulture).ToString("N0", _idCulture)
                chkAktif.Checked = Convert.ToInt32(row.Cells(colAktif.Name).Value) = 1
                errKamar.Clear()
                UpdateEditorButtonState()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterKamar.dgvKamar_CellClick", ex)
            End Try
        End Sub

        Private Sub dgvKamar_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvKamar.CellFormatting
            Theme.FormatStatusCell(dgvKamar, colStatus.Name, e)
        End Sub

        Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
            SetNewMode()
        End Sub

        Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
            Close()
        End Sub

        Private Sub SetNewMode()
            _selectedId = Nothing
            txtKode.Clear()
            txtNama.Clear()
            If cmbKelas.Items.Count > 0 Then cmbKelas.SelectedIndex = 0
            nudKapasitas.Value = 1
            txtTarif.Text = "150000"
            chkAktif.Checked = True
            errKamar.Clear()
            UpdateEditorButtonState()
        End Sub
    End Class
End Namespace
