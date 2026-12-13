Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmMasterJenisLab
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
            Theme.StyleGrid(dgvJenisLab)

            lblJudulEditor.Font = Theme.FontSubJudul
            lblJudulEditor.ForeColor = Theme.WarnaUtama

            For Each lbl As Label In New Label() {lblKode, lblNama, lblRujukan, lblSatuan, lblTarif}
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

        Private Sub FrmMasterJenisLab_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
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
                btnSimpan.Text = "Tambah Jenis Lab"
                btnSimpan.Image = _iconSimpanBaru
                btnSimpan.Enabled = True
                btnHapus.Enabled = False
            End If
        End Sub

        Private Sub FrmMasterJenisLab_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            dgvJenisLab.Columns(colTarif.Name).DefaultCellStyle.Format = "C0"
            dgvJenisLab.Columns(colTarif.Name).DefaultCellStyle.FormatProvider = _idCulture
            SetNewMode()
            RefreshData()
        End Sub

        Private Sub RefreshData()
            Try
                Dim sql As String =
                    "SELECT id_jenis_lab, kode_lab, nama_pemeriksaan, COALESCE(nilai_rujukan, '') AS nilai_rujukan, " &
                    "COALESCE(satuan, '') AS satuan, tarif, aktif, " &
                    "CASE WHEN aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS status_aktif " &
                    "FROM tb_jenis_lab ORDER BY kode_lab;"
                dgvJenisLab.DataSource = Db.GetTable(sql)
            Catch ex As Exception
                AppLogger.LogError("FrmMasterJenisLab.RefreshData", ex)
                MessageBox.Show("Master jenis pemeriksaan lab tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function TryParseTarif(ByRef tarif As Decimal) As Boolean
            Dim raw As String = txtTarif.Text.Trim()
            If Decimal.TryParse(raw, NumberStyles.Number Or NumberStyles.AllowCurrencySymbol, _idCulture, tarif) Then Return True
            Return Decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, tarif)
        End Function

        Private Function ValidateInput() As Boolean
            errLab.Clear()
            Dim kode As String = txtKode.Text.Trim()
            If Not Validator.IsRequired(kode) Then Return ShowValidationError(txtKode, "Kode lab wajib diisi.")
            If Not Validator.IsRequired(txtNama.Text) Then Return ShowValidationError(txtNama, "Nama pemeriksaan wajib diisi.")

            Dim tarif As Decimal
            If Not TryParseTarif(tarif) OrElse tarif < 0D Then
                Return ShowValidationError(txtTarif, "Tarif harus berupa angka >= 0.")
            End If

            Dim dupSql As String = "SELECT COUNT(*) FROM tb_jenis_lab WHERE LOWER(kode_lab) = LOWER(@kode)"
            Dim dupParams As New Dictionary(Of String, Object) From {{"@kode", kode}}
            If _selectedId.HasValue Then
                dupSql &= " AND id_jenis_lab <> @id"
                dupParams.Add("@id", _selectedId.Value)
            End If
            If Convert.ToInt32(Db.ExecuteScalar(dupSql, dupParams)) > 0 Then
                Return ShowValidationError(txtKode, "Kode lab sudah digunakan.")
            End If

            Return True
        End Function

        Private Function ShowValidationError(control As Control, message As String) As Boolean
            errLab.SetError(control, message)
            control.Focus()
            Return False
        End Function

        Private Function BuildParameters() As Dictionary(Of String, Object)
            Dim tarif As Decimal
            TryParseTarif(tarif)
            Return New Dictionary(Of String, Object) From {
                {"@kode", txtKode.Text.Trim()},
                {"@nama", txtNama.Text.Trim()},
                {"@rujukan", txtRujukan.Text.Trim()},
                {"@satuan", txtSatuan.Text.Trim()},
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
                    "INSERT INTO tb_jenis_lab (kode_lab, nama_pemeriksaan, nilai_rujukan, satuan, tarif, aktif) VALUES (@kode, @nama, @rujukan, @satuan, @tarif, @aktif);",
                    BuildParameters())
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterJenisLab.SimpanBaru", ex)
                MessageBox.Show("Jenis pemeriksaan lab tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SimpanPerubahan()
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = BuildParameters()
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery(
                    "UPDATE tb_jenis_lab SET kode_lab=@kode, nama_pemeriksaan=@nama, nilai_rujukan=@rujukan, satuan=@satuan, tarif=@tarif, aktif=@aktif WHERE id_jenis_lab=@id;",
                    parameters)
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterJenisLab.SimpanPerubahan", ex)
                MessageBox.Show("Jenis pemeriksaan lab tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_order_lab WHERE id_jenis_lab = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Jenis pemeriksaan tidak dapat dihapus karena sudah memiliki riwayat order laboratorium.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus jenis pemeriksaan yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

            Try
                Db.ExecuteNonQuery("DELETE FROM tb_jenis_lab WHERE id_jenis_lab = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterJenisLab.btnHapus_Click", ex)
                MessageBox.Show("Jenis pemeriksaan lab tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvJenisLab_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvJenisLab.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvJenisLab.Rows(e.RowIndex)
                _selectedId = Convert.ToInt32(row.Cells(colId.Name).Value)
                txtKode.Text = Convert.ToString(row.Cells(colKode.Name).Value)
                txtNama.Text = Convert.ToString(row.Cells(colNama.Name).Value)
                txtRujukan.Text = Convert.ToString(row.Cells(colRujukan.Name).Value)
                txtSatuan.Text = Convert.ToString(row.Cells(colSatuan.Name).Value)
                txtTarif.Text = Convert.ToDecimal(row.Cells(colTarif.Name).Value, CultureInfo.InvariantCulture).ToString("N0", _idCulture)
                chkAktif.Checked = Convert.ToInt32(row.Cells(colAktif.Name).Value) = 1
                errLab.Clear()
                UpdateEditorButtonState()
            Catch ex As Exception
                AppLogger.LogError("FrmMasterJenisLab.dgvJenisLab_CellClick", ex)
            End Try
        End Sub

        Private Sub dgvJenisLab_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvJenisLab.CellFormatting
            Theme.FormatStatusCell(dgvJenisLab, colStatus.Name, e)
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
            txtRujukan.Clear()
            txtSatuan.Clear()
            txtTarif.Text = "0"
            chkAktif.Checked = True
            errLab.Clear()
            UpdateEditorButtonState()
        End Sub
    End Class
End Namespace
