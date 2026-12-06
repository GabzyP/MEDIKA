Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Diagnostics
Imports System.Globalization

Namespace Forms
    Public Partial Class FrmKunjungan
        Private _selectedId As Integer?
        Private _filteredTable As DataTable
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            pnlKanan.BackColor = Theme.WarnaLatar
            pnlSpacerGrid.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlEditor)
            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlGridKunjungan)
            Theme.StyleGrid(dgvKunjungan)

            For Each lbl As Label In New Label() {lblAntrean, lblPasienInfo, lblPoliInfo, lblTglKunjungan, lblKeluhan, lblDiagnosa, lblTindakan, lblBiaya, lblDari, lblSampai, lblFilterPoli, lblCari}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            lblTotalData.Font = Theme.FontBiasaBold
            lblTotalData.ForeColor = Theme.WarnaUtama
            lblTotalBiaya.Font = Theme.FontBiasaBold
            lblTotalBiaya.ForeColor = Theme.WarnaHijauAksi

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

            Theme.StyleAccentButton(btnTerapkanFilter)
            btnTerapkanFilter.Height = 32
            Theme.StyleSecondaryButton(btnResetFilter)
            btnResetFilter.Height = 32

            Theme.StyleSecondaryButton(btnEksporCsv)
            btnEksporCsv.Height = 32
            btnEksporCsv.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Ekspor, Theme.WarnaUtama, 15)
            btnEksporCsv.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnCetakPdf)
            btnCetakPdf.Height = 32
            btnCetakPdf.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 15)
            btnCetakPdf.ImageOffset = New Point(-4, 0)
        End Sub

        Private Sub FrmKunjungan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterPoli.SelectedIndex = 0
            dtpDari.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
            dtpSampai.Value = Date.Today
            dgvKunjungan.Columns(colBiaya.Name).DefaultCellStyle.Format = "C0"
            dgvKunjungan.Columns(colBiaya.Name).DefaultCellStyle.FormatProvider = _idCulture
            RefreshAvailableQueues()
            RefreshData()
            SetNewMode()
        End Sub

        Public Sub RefreshData()
            Try
                If dtpDari.Value.Date > dtpSampai.Value.Date Then
                    _filteredTable = New DataTable()
                    dgvKunjungan.DataSource = _filteredTable
                    UpdateSummary()
                    Return
                End If
                Dim sql As String = "SELECT k.id_kunjungan, k.id_antrean, strftime('%d/%m/%Y',k.tgl_kunjungan) AS tgl_kunjungan, a.no_antrean, p.no_rm, p.nama_pasien, a.poli_tujuan, k.keluhan, k.diagnosa, k.tindakan, k.biaya FROM tb_kunjungan k INNER JOIN tb_antrean a ON a.id_antrean=k.id_antrean INNER JOIN tb_pasien p ON p.id_pasien=k.id_pasien WHERE k.tgl_kunjungan BETWEEN @dari AND @sampai AND (p.nama_pasien LIKE @cari OR p.no_rm LIKE @cari OR k.diagnosa LIKE @cari)"
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@dari", dtpDari.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@sampai", dtpSampai.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@cari", "%" & txtCari.Text.Trim() & "%"}
                }
                If cmbFilterPoli.SelectedIndex > 0 Then
                    sql &= " AND a.poli_tujuan=@poli"
                    parameters.Add("@poli", Convert.ToString(cmbFilterPoli.SelectedItem))
                End If
                sql &= " ORDER BY k.tgl_kunjungan DESC, a.no_antrean;"
                _filteredTable = Db.GetTable(sql, parameters)
                dgvKunjungan.DataSource = _filteredTable
                UpdateSummary()
            Catch ex As Exception
                MessageBox.Show("Data kunjungan tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdateSummary()
            Dim total As Decimal = 0D
            If _filteredTable IsNot Nothing AndAlso _filteredTable.Columns.Contains("biaya") Then
                For Each row As DataRow In _filteredTable.Rows
                    If Not row.IsNull("biaya") Then total += Convert.ToDecimal(row("biaya"), CultureInfo.InvariantCulture)
                Next
            End If
            lblTotalData.Text = $"Total data: {If(_filteredTable Is Nothing, 0, _filteredTable.Rows.Count)}"
            lblTotalBiaya.Text = $"Total biaya: {total.ToString("C0", _idCulture)}"
        End Sub

        Private Sub RefreshAvailableQueues()
            Try
                Dim sql As String = "SELECT a.id_antrean, a.no_antrean || ' - ' || p.nama_pasien || ' - ' || a.poli_tujuan AS tampilan FROM tb_antrean a INNER JOIN tb_pasien p ON p.id_pasien=a.id_pasien WHERE a.status_antrean='Selesai' AND (NOT EXISTS (SELECT 1 FROM tb_kunjungan k WHERE k.id_antrean=a.id_antrean)"
                Dim parameters As New Dictionary(Of String, Object)()
                If _selectedId.HasValue Then
                    sql &= " OR a.id_antrean=(SELECT id_antrean FROM tb_kunjungan WHERE id_kunjungan=@id)"
                    parameters.Add("@id", _selectedId.Value)
                End If
                sql &= ") ORDER BY a.tgl_antrean DESC, a.no_antrean;"
                Dim queues As DataTable = Db.GetTable(sql, parameters)
                cmbAntrean.DataSource = queues
                cmbAntrean.DisplayMember = "tampilan"
                cmbAntrean.ValueMember = "id_antrean"
                If queues.Rows.Count > 0 Then cmbAntrean.SelectedIndex = 0
            Catch ex As Exception
                MessageBox.Show("Daftar antrean selesai tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmbAntrean_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAntrean.SelectedIndexChanged
            If cmbAntrean.SelectedValue Is Nothing OrElse TypeOf cmbAntrean.SelectedValue Is DataRowView Then Return
            Try
                Dim info As DataTable = Db.GetTable("SELECT a.id_pasien, p.no_rm || ' - ' || p.nama_pasien AS pasien, a.poli_tujuan, a.tgl_antrean FROM tb_antrean a INNER JOIN tb_pasien p ON p.id_pasien=a.id_pasien WHERE a.id_antrean=@id;",
                    New Dictionary(Of String, Object) From {{"@id", Convert.ToInt32(cmbAntrean.SelectedValue)}})
                If info.Rows.Count = 0 Then Return
                txtPasienInfo.Text = Convert.ToString(info.Rows(0)("pasien"))
                txtPoliInfo.Text = Convert.ToString(info.Rows(0)("poli_tujuan"))
                dtpTglKunjungan.Value = Date.ParseExact(Convert.ToString(info.Rows(0)("tgl_antrean")), "yyyy-MM-dd", CultureInfo.InvariantCulture)
            Catch ex As Exception
                MessageBox.Show("Informasi antrean tidak dapat dibaca.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function ValidateInput() As Boolean
            errKunjungan.Clear()
            If cmbAntrean.SelectedValue Is Nothing OrElse TypeOf cmbAntrean.SelectedValue Is DataRowView Then Return ShowValidationError(cmbAntrean, "Pilih antrean yang sudah selesai.")
            If String.IsNullOrWhiteSpace(txtKeluhan.Text) Then Return ShowValidationError(txtKeluhan, "Keluhan wajib diisi.")
            If String.IsNullOrWhiteSpace(txtDiagnosa.Text) Then Return ShowValidationError(txtDiagnosa, "Diagnosa wajib diisi.")
            Dim biaya As Decimal
            If Not Decimal.TryParse(txtBiaya.Text.Trim(), NumberStyles.Number Or NumberStyles.AllowCurrencySymbol, _idCulture, biaya) AndAlso
               Not Decimal.TryParse(txtBiaya.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, biaya) Then
                Return ShowValidationError(txtBiaya, "Biaya harus berupa angka yang valid.")
            End If
            If biaya < 0D Then Return ShowValidationError(txtBiaya, "Biaya tidak boleh negatif.")
            Return True
        End Function

        Private Function ShowValidationError(control As Control, message As String) As Boolean
            errKunjungan.SetError(control, message)
            control.Focus()
            Return False
        End Function

        Private Function VisitParameters() As Dictionary(Of String, Object)
            Dim biaya As Decimal
            Decimal.TryParse(txtBiaya.Text.Trim(), NumberStyles.Number Or NumberStyles.AllowCurrencySymbol, _idCulture, biaya)
            If biaya = 0D Then Decimal.TryParse(txtBiaya.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, biaya)
            Dim queueId As Integer = Convert.ToInt32(cmbAntrean.SelectedValue)
            Dim patientId As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT id_pasien FROM tb_antrean WHERE id_antrean=@id;", New Dictionary(Of String, Object) From {{"@id", queueId}}))
            Return New Dictionary(Of String, Object) From {
                {"@antrean", queueId}, {"@pasien", patientId},
                {"@tanggal", dtpTglKunjungan.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                {"@keluhan", txtKeluhan.Text.Trim()}, {"@diagnosa", txtDiagnosa.Text.Trim()},
                {"@tindakan", txtTindakan.Text.Trim()}, {"@biaya", biaya}
            }
        End Function

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            If Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = VisitParameters()
                Dim exists As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_kunjungan WHERE id_antrean=@antrean;", New Dictionary(Of String, Object) From {{"@antrean", parameters("@antrean")}}))
                If exists > 0 Then
                    MessageBox.Show("Antrean tersebut sudah memiliki data kunjungan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                Db.ExecuteNonQuery("INSERT INTO tb_kunjungan (id_antrean,id_pasien,tgl_kunjungan,keluhan,diagnosa,tindakan,biaya) VALUES (@antrean,@pasien,@tanggal,@keluhan,@diagnosa,@tindakan,@biaya);", parameters)
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data kunjungan tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = VisitParameters()
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery("UPDATE tb_kunjungan SET id_pasien=@pasien,tgl_kunjungan=@tanggal,keluhan=@keluhan,diagnosa=@diagnosa,tindakan=@tindakan,biaya=@biaya WHERE id_kunjungan=@id;", parameters)
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data kunjungan tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            If MessageBox.Show("Hapus data kunjungan yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_kunjungan WHERE id_kunjungan=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data kunjungan tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvKunjungan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKunjungan.CellClick
            If e.RowIndex < 0 Then Return
            Try
                _selectedId = Convert.ToInt32(dgvKunjungan.Rows(e.RowIndex).Cells(colIdKunjungan.Name).Value)
                RefreshAvailableQueues()
                Dim visit As DataTable = Db.GetTable("SELECT * FROM tb_kunjungan WHERE id_kunjungan=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                If visit.Rows.Count = 0 Then Return
                Dim row As DataRow = visit.Rows(0)
                cmbAntrean.SelectedValue = Convert.ToInt32(row("id_antrean"))
                cmbAntrean.Enabled = False
                dtpTglKunjungan.Value = Date.ParseExact(Convert.ToString(row("tgl_kunjungan")), "yyyy-MM-dd", CultureInfo.InvariantCulture)
                txtKeluhan.Text = Convert.ToString(row("keluhan"))
                txtDiagnosa.Text = Convert.ToString(row("diagnosa"))
                txtTindakan.Text = If(row.IsNull("tindakan"), String.Empty, Convert.ToString(row("tindakan")))
                txtBiaya.Text = Convert.ToDecimal(row("biaya"), CultureInfo.InvariantCulture).ToString("N0", _idCulture)
                btnSimpan.Enabled = False
                btnUbah.Enabled = True
                btnHapus.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Data kunjungan yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnTerapkanFilter_Click(sender As Object, e As EventArgs) Handles btnTerapkanFilter.Click
            RefreshData()
        End Sub

        Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
            dtpDari.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
            dtpSampai.Value = Date.Today
            cmbFilterPoli.SelectedIndex = 0
            txtCari.Clear()
            RefreshData()
        End Sub

        Private Sub btnEksporCsv_Click(sender As Object, e As EventArgs) Handles btnEksporCsv.Click
            If _filteredTable Is Nothing OrElse _filteredTable.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada data untuk diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            dlgSimpanCsv.FileName = "kunjungan_" & Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".csv"
            If dlgSimpanCsv.ShowDialog() <> DialogResult.OK Then Return
            Try
                Exporter.ExportCsv(GetExportTable(), dlgSimpanCsv.FileName)
                MessageBox.Show("Data berhasil diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("File CSV tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnCetakPdf_Click(sender As Object, e As EventArgs) Handles btnCetakPdf.Click
            If _filteredTable Is Nothing OrElse _filteredTable.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada data untuk dicetak.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            dlgSimpanPdf.FileName = "laporan_kunjungan_" & Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".pdf"
            If dlgSimpanPdf.ShowDialog() <> DialogResult.OK Then Return
            Try
                Exporter.BuatPdfLaporanKunjungan(GetExportTable(), dlgSimpanPdf.FileName,
                    dtpDari.Value.ToString("dd/MM/yyyy", _idCulture) & " - " & dtpSampai.Value.ToString("dd/MM/yyyy", _idCulture),
                    If(cmbFilterPoli.SelectedIndex = 0, "Semua", Convert.ToString(cmbFilterPoli.SelectedItem)))
                If MessageBox.Show("Laporan berhasil disimpan. Buka sekarang?", "Laporan PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo(dlgSimpanPdf.FileName) With {.UseShellExecute = True})
                End If
            Catch ex As Exception
                MessageBox.Show("Laporan PDF tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function GetExportTable() As DataTable
            Dim result As DataTable = _filteredTable.Copy()
            If result.Columns.Contains("id_kunjungan") Then result.Columns.Remove("id_kunjungan")
            If result.Columns.Contains("id_antrean") Then result.Columns.Remove("id_antrean")
            Return result
        End Function

        Private Sub SetNewMode()
            _selectedId = Nothing
            cmbAntrean.Enabled = True
            txtPasienInfo.Clear()
            txtPoliInfo.Clear()
            txtKeluhan.Clear()
            txtDiagnosa.Clear()
            txtTindakan.Clear()
            txtBiaya.Text = "0"
            errKunjungan.Clear()
            btnSimpan.Enabled = True
            btnUbah.Enabled = False
            btnHapus.Enabled = False
            RefreshAvailableQueues()
        End Sub
    End Class
End Namespace
