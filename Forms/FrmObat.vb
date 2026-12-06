Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmObat
        Private _selectedId As Integer?
        Private _selectedStok As Integer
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
            Theme.StyleCard(pnlGridAtas)
            Theme.StyleCard(pnlGridObat)
            Theme.StyleGrid(dgvObat)

            For Each lbl As Label In New Label() {lblKodeObat, lblNamaObat, lblSatuan, lblStok, lblStokMin, lblHarga, lblKedaluwarsa, lblCari, lblFilterStatus}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next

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

            Theme.StyleSuccessButton(btnObatMasuk)
            btnObatMasuk.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            btnObatMasuk.ImageOffset = New Point(-4, 0)
        End Sub

        Private Sub FrmObat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterStatus.SelectedIndex = 0
            dgvObat.Columns(colHarga.Name).DefaultCellStyle.Format = "C0"
            dgvObat.Columns(colHarga.Name).DefaultCellStyle.FormatProvider = _idCulture
            SetNewMode()
            RefreshData()
        End Sub

        Public Sub RefreshData()
            Try
                Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim limitIso As String = Date.Today.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim sql As String = "SELECT id_obat, kode_obat, nama_obat, satuan, stok, stok_minimum, harga, COALESCE(strftime('%d/%m/%Y', tgl_kedaluwarsa), '-') AS tgl_kedaluwarsa_tampil, COALESCE(tgl_kedaluwarsa, '') AS tgl_kedaluwarsa FROM tb_obat WHERE (nama_obat LIKE @cari OR kode_obat LIKE @cari)"
                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCari.Text.Trim() & "%"}}

                Select Case cmbFilterStatus.SelectedIndex
                    Case 1 ' Stok Menipis
                        sql &= " AND stok <= stok_minimum"
                    Case 2 ' Mendekati Kedaluwarsa
                        sql &= " AND tgl_kedaluwarsa >= @today AND tgl_kedaluwarsa <= @limit"
                        parameters.Add("@today", todayIso)
                        parameters.Add("@limit", limitIso)
                    Case 3 ' Kedaluwarsa
                        sql &= " AND tgl_kedaluwarsa <> '' AND tgl_kedaluwarsa < @today"
                        parameters.Add("@today", todayIso)
                End Select

                sql &= " ORDER BY nama_obat;"
                dgvObat.DataSource = Db.GetTable(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Data obat tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function ValidateInput() As Boolean
            errObat.Clear()
            If Not Validator.IsRequired(txtKodeObat.Text) Then Return ShowValidationError(txtKodeObat, "Kode obat wajib diisi.")
            If Not Validator.IsRequired(txtNamaObat.Text) Then Return ShowValidationError(txtNamaObat, "Nama obat wajib diisi.")
            If cmbSatuan.SelectedIndex < 0 Then Return ShowValidationError(cmbSatuan, "Pilih satuan obat.")

            Dim stokMin As Integer
            If Not Integer.TryParse(txtStokMin.Text.Trim(), stokMin) OrElse stokMin < 0 Then
                Return ShowValidationError(txtStokMin, "Stok minimum harus angka >= 0.")
            End If

            Dim harga As Decimal
            If Not Decimal.TryParse(txtHarga.Text.Trim(), NumberStyles.Number Or NumberStyles.AllowCurrencySymbol, _idCulture, harga) AndAlso
               Not Decimal.TryParse(txtHarga.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, harga) Then
                Return ShowValidationError(txtHarga, "Harga harus berupa angka yang valid.")
            End If
            If harga < 0D Then Return ShowValidationError(txtHarga, "Harga tidak boleh negatif.")

            Dim dupSql As String = "SELECT COUNT(*) FROM tb_obat WHERE kode_obat = @kode"
            Dim dupParams As New Dictionary(Of String, Object) From {{"@kode", txtKodeObat.Text.Trim()}}
            If _selectedId.HasValue Then
                dupSql &= " AND id_obat <> @id"
                dupParams.Add("@id", _selectedId.Value)
            End If
            If Convert.ToInt32(Db.ExecuteScalar(dupSql, dupParams)) > 0 Then
                Return ShowValidationError(txtKodeObat, "Kode obat sudah digunakan.")
            End If

            Return True
        End Function

        Private Function ShowValidationError(control As Control, message As String) As Boolean
            errObat.SetError(control, message)
            control.Focus()
            Return False
        End Function

        Private Function ObatParameters() As Dictionary(Of String, Object)
            Dim harga As Decimal
            If Not Decimal.TryParse(txtHarga.Text.Trim(), NumberStyles.Number Or NumberStyles.AllowCurrencySymbol, _idCulture, harga) Then
                Decimal.TryParse(txtHarga.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, harga)
            End If
            Return New Dictionary(Of String, Object) From {
                {"@kode", txtKodeObat.Text.Trim()},
                {"@nama", txtNamaObat.Text.Trim()},
                {"@satuan", Convert.ToString(cmbSatuan.SelectedItem)},
                {"@min", Convert.ToInt32(txtStokMin.Text.Trim())},
                {"@harga", harga},
                {"@exp", dtpKedaluwarsa.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}
            }
        End Function

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            If Not ValidateInput() Then Return
            Try
                Db.ExecuteNonQuery("INSERT INTO tb_obat (kode_obat, nama_obat, satuan, stok, stok_minimum, harga, tgl_kedaluwarsa) VALUES (@kode, @nama, @satuan, 0, @min, @harga, @exp);", ObatParameters())
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data obat tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = ObatParameters()
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery("UPDATE tb_obat SET kode_obat=@kode, nama_obat=@nama, satuan=@satuan, stok_minimum=@min, harga=@harga, tgl_kedaluwarsa=@exp WHERE id_obat=@id;", parameters)
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data obat tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            Dim usedInResep As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_resep_detail WHERE id_obat=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}}))
            Dim usedInLog As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_stok_log WHERE id_obat=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}}))
            If usedInResep > 0 OrElse usedInLog > 0 Then
                MessageBox.Show("Obat tidak dapat dihapus karena sudah memiliki riwayat resep atau mutasi stok.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus data obat yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_obat WHERE id_obat=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Data obat tidak dapat dihapus.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnObatMasuk_Click(sender As Object, e As EventArgs) Handles btnObatMasuk.Click
            If Not _selectedId.HasValue Then Return
            Using dlg As New FrmObatMasuk(_selectedId.Value, txtNamaObat.Text, Convert.ToString(cmbSatuan.SelectedItem), _selectedStok)
                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    RefreshData()
                    Dim newStock As Object = Db.ExecuteScalar("SELECT stok FROM tb_obat WHERE id_obat=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                    _selectedStok = Convert.ToInt32(newStock)
                    txtStok.Text = _selectedStok.ToString(CultureInfo.InvariantCulture)
                End If
            End Using
        End Sub

        Private Sub dgvObat_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvObat.CellClick
            If e.RowIndex < 0 Then Return
            Dim id As Integer = Convert.ToInt32(dgvObat.Rows(e.RowIndex).Cells(colIdObat.Name).Value)
            Try
                Dim result As DataTable = Db.GetTable("SELECT * FROM tb_obat WHERE id_obat=@id;", New Dictionary(Of String, Object) From {{"@id", id}})
                If result.Rows.Count = 0 Then Return
                Dim row As DataRow = result.Rows(0)
                _selectedId = id
                _selectedStok = Convert.ToInt32(row("stok"))
                txtKodeObat.Text = Convert.ToString(row("kode_obat"))
                txtNamaObat.Text = Convert.ToString(row("nama_obat"))
                cmbSatuan.SelectedItem = Convert.ToString(row("satuan"))
                txtStok.Text = _selectedStok.ToString(CultureInfo.InvariantCulture)
                txtStokMin.Text = Convert.ToString(row("stok_minimum"))
                txtHarga.Text = Convert.ToDecimal(row("harga"), CultureInfo.InvariantCulture).ToString("N0", _idCulture)
                Dim expStr As String = If(row.IsNull("tgl_kedaluwarsa"), String.Empty, Convert.ToString(row("tgl_kedaluwarsa")))
                Dim expDate As Date
                If Date.TryParseExact(expStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, expDate) Then
                    dtpKedaluwarsa.Value = expDate
                End If
                btnSimpan.Enabled = False
                btnUbah.Enabled = True
                btnHapus.Enabled = True
                btnObatMasuk.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Data obat yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvObat_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvObat.CellFormatting
            If e.RowIndex < 0 Then Return
            Dim row As DataGridViewRow = dgvObat.Rows(e.RowIndex)
            Dim stok As Integer = Convert.ToInt32(row.Cells(colStok.Name).Value)
            Dim stokMin As Integer = Convert.ToInt32(row.Cells(colStokMinimum.Name).Value)
            Dim expIso As String = Convert.ToString(row.Cells(colKedaluwarsaIso.Name).Value)
            Dim expDate As Date
            Dim hasExp As Boolean = Date.TryParseExact(expIso, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, expDate)

            If hasExp AndAlso expDate.Date < Date.Today Then
                e.CellStyle.BackColor = Theme.WarnaStatusBatalLatar
                e.CellStyle.ForeColor = Theme.WarnaBahaya
            ElseIf stok <= stokMin OrElse (hasExp AndAlso expDate.Date <= Date.Today.AddDays(30)) Then
                e.CellStyle.BackColor = Theme.WarnaStatusMenungguLatar
                e.CellStyle.ForeColor = Theme.WarnaPeringatan
            End If
        End Sub

        Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
            RefreshData()
        End Sub

        Private Sub cmbFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterStatus.SelectedIndexChanged
            If IsHandleCreated Then RefreshData()
        End Sub

        Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
            SetNewMode()
        End Sub

        Private Sub SetNewMode()
            _selectedId = Nothing
            _selectedStok = 0
            txtKodeObat.Clear()
            txtNamaObat.Clear()
            If cmbSatuan.Items.Count > 0 Then cmbSatuan.SelectedIndex = 0
            txtStok.Text = "0"
            txtStokMin.Text = "10"
            txtHarga.Text = "0"
            dtpKedaluwarsa.Value = Date.Today.AddYears(1)
            errObat.Clear()
            btnSimpan.Enabled = True
            btnUbah.Enabled = False
            btnHapus.Enabled = False
            btnObatMasuk.Enabled = False
        End Sub
    End Class
End Namespace
