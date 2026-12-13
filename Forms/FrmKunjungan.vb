Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Diagnostics
Imports System.Globalization

Namespace Forms
    Public Partial Class FrmKunjungan
        Private _selectedId As Integer?
        Private _selectedIsPaid As Boolean
        Private _selectedResepId As Integer?
        Private _selectedResepStatus As String = String.Empty
        Private _filteredTable As DataTable
        Private _obatTable As DataTable
        Private _resepTable As DataTable
        Private _iconSimpanBaru As Bitmap
        Private _iconSimpanUbah As Bitmap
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

            _iconSimpanBaru = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            _iconSimpanUbah = IconHelper.GetIconBitmap(IconHelper.AppIcon.Edit, Color.White, 16)

            Theme.StylePrimaryButton(btnSimpan)
            btnSimpan.ImageOffset = New Point(-4, 0)

            Theme.StyleDangerButton(btnHapus)
            btnHapus.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hapus, Color.White, 16)
            btnHapus.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnBersihkan)

            Theme.StyleAccentButton(btnOrderLab)
            btnOrderLab.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Laboratorium, Color.White, 16)
            btnOrderLab.ImageOffset = New Point(-4, 0)

            Theme.StyleAccentButton(btnTerapkanFilter)
            Theme.StyleSecondaryButton(btnResetFilter)

            Theme.StyleSecondaryButton(btnEksporCsv)
            btnEksporCsv.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Ekspor, Theme.WarnaUtama, 15)
            btnEksporCsv.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnCetakPdf)
            btnCetakPdf.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 15)
            btnCetakPdf.ImageOffset = New Point(-4, 0)

            Theme.StyleCard(pnlResep)
            Theme.StyleGrid(dgvResepDetail)
            lblJudulResep.Font = Theme.FontSubJudul
            lblJudulResep.ForeColor = Theme.WarnaUtama
            lblObat.Font = Theme.FontBiasaBold
            lblObat.ForeColor = Theme.WarnaTeks
            lblJumlahResep.Font = Theme.FontBiasaBold
            lblJumlahResep.ForeColor = Theme.WarnaTeks
            lblTotalResep.Font = Theme.FontBiasaBold
            lblTotalResep.ForeColor = Theme.WarnaHijauAksi
            Theme.StyleAccentButton(btnTambahResep)
            Theme.StyleDangerButton(btnHapusBarisResep)
            UpdateEditorButtonState()
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmKunjungan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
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
                btnSimpan.Enabled = Not _selectedIsPaid
                btnHapus.Enabled = Not _selectedIsPaid
            Else
                btnSimpan.Text = "Simpan Kunjungan"
                btnSimpan.Image = _iconSimpanBaru
                btnSimpan.Enabled = True
                btnHapus.Enabled = False
            End If
            btnBersihkan.Enabled = True
        End Sub

        Private Sub FrmKunjungan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterPoli.SelectedIndex = 0
            dtpDari.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
            dtpSampai.Value = Date.Today
            dgvKunjungan.Columns(colBiaya.Name).DefaultCellStyle.Format = "C0"
            dgvKunjungan.Columns(colBiaya.Name).DefaultCellStyle.FormatProvider = _idCulture
            InitResepTable()
            dgvResepDetail.Columns(colResepHarga.Name).DefaultCellStyle.Format = "C0"
            dgvResepDetail.Columns(colResepHarga.Name).DefaultCellStyle.FormatProvider = _idCulture
            dgvResepDetail.Columns(colResepSubtotal.Name).DefaultCellStyle.Format = "C0"
            dgvResepDetail.Columns(colResepSubtotal.Name).DefaultCellStyle.FormatProvider = _idCulture
            RefreshAvailableQueues()
            RefreshAvailableMedicines()
            RefreshData()
            SetNewMode()
        End Sub

        Private Sub InitResepTable()
            _resepTable = New DataTable()
            _resepTable.Columns.Add("id_obat", GetType(Integer))
            _resepTable.Columns.Add("nama_obat", GetType(String))
            _resepTable.Columns.Add("jumlah", GetType(Integer))
            _resepTable.Columns.Add("harga_satuan", GetType(Decimal))
            _resepTable.Columns.Add("subtotal", GetType(Decimal))
            dgvResepDetail.DataSource = _resepTable
        End Sub

        Private Sub RefreshAvailableMedicines()
            Try
                Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                _obatTable = Db.GetTable("SELECT id_obat, nama_obat, harga, stok, nama_obat || ' — stok ' || stok AS tampilan FROM tb_obat WHERE (tgl_kedaluwarsa IS NULL OR tgl_kedaluwarsa = '' OR tgl_kedaluwarsa >= @today) ORDER BY nama_obat;",
                    New Dictionary(Of String, Object) From {{"@today", todayIso}})
                cmbObat.DataSource = _obatTable
                cmbObat.DisplayMember = "tampilan"
                cmbObat.ValueMember = "id_obat"
                If _obatTable.Rows.Count > 0 Then cmbObat.SelectedIndex = 0
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.RefreshAvailableMedicines", ex)
                MessageBox.Show("Daftar obat tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdateResepTotal()
            Dim total As Decimal = 0D
            If _resepTable IsNot Nothing Then
                For Each row As DataRow In _resepTable.Rows
                    total += Convert.ToDecimal(row("subtotal"), CultureInfo.InvariantCulture)
                Next
            End If
            lblTotalResep.Text = $"Total Resep: {total.ToString("C0", _idCulture)}"
        End Sub

        Private Sub LoadResepForVisit(idKunjungan As Integer)
            _resepTable.Clear()
            _selectedResepId = Nothing
            _selectedResepStatus = String.Empty

            Dim header As DataTable = Db.GetTable("SELECT id_resep, status_resep FROM tb_resep WHERE id_kunjungan = @id LIMIT 1;",
                New Dictionary(Of String, Object) From {{"@id", idKunjungan}})
            If header.Rows.Count > 0 Then
                _selectedResepId = Convert.ToInt32(header.Rows(0)("id_resep"))
                _selectedResepStatus = Convert.ToString(header.Rows(0)("status_resep"))
                Dim details As DataTable = Db.GetTable("SELECT d.id_obat, o.nama_obat, d.jumlah, d.harga_satuan, d.subtotal FROM tb_resep_detail d INNER JOIN tb_obat o ON o.id_obat = d.id_obat WHERE d.id_resep = @resep ORDER BY d.id_detail;",
                    New Dictionary(Of String, Object) From {{"@resep", _selectedResepId.Value}})
                For Each row As DataRow In details.Rows
                    _resepTable.Rows.Add(
                        Convert.ToInt32(row("id_obat")),
                        Convert.ToString(row("nama_obat")),
                        Convert.ToInt32(row("jumlah")),
                        Convert.ToDecimal(row("harga_satuan"), CultureInfo.InvariantCulture),
                        Convert.ToDecimal(row("subtotal"), CultureInfo.InvariantCulture))
                Next
            End If

            UpdateResepTotal()
            Dim isPaid As Boolean = IsVisitPaid(idKunjungan)
            If isPaid Then
                lblJudulResep.Text = If(String.IsNullOrEmpty(_selectedResepStatus), "Resep Obat (Lunas)", $"Resep Obat ({_selectedResepStatus} · Lunas)")
            Else
                lblJudulResep.Text = If(String.IsNullOrEmpty(_selectedResepStatus), "Resep Obat", $"Resep Obat ({_selectedResepStatus})")
            End If
            pnlResep.Enabled = (Not isPaid) AndAlso (String.IsNullOrEmpty(_selectedResepStatus) OrElse _selectedResepStatus = "Menunggu")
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
                If _selectedId.HasValue Then
                    LoadResepForVisit(_selectedId.Value)
                    Dim isPaid As Boolean = IsVisitPaid(_selectedId.Value)
                    ApplyVisitLockState(isPaid)
                    UpdateOrderLabButtonLabel(_selectedId.Value, isPaid)
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.RefreshData", ex)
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
                AppLogger.LogError("FrmKunjungan.RefreshAvailableQueues", ex)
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
                AppLogger.LogError("FrmKunjungan.cmbAntrean_SelectedIndexChanged", ex)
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
            If _selectedId.HasValue Then
                SimpanPerubahan()
            Else
                SimpanBaru()
            End If
        End Sub

        Private Sub SimpanBaru()
            If Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = VisitParameters()
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim exists As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_kunjungan WHERE id_antrean=@antrean;",
                        New Dictionary(Of String, Object) From {{"@antrean", parameters("@antrean")}}, transaction))
                    If exists > 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Antrean tersebut sudah memiliki data kunjungan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If
                    Db.ExecuteNonQuery("INSERT INTO tb_kunjungan (id_antrean,id_pasien,tgl_kunjungan,keluhan,diagnosa,tindakan,biaya) VALUES (@antrean,@pasien,@tanggal,@keluhan,@diagnosa,@tindakan,@biaya);", parameters, transaction)
                    Dim newKunjunganId As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT last_insert_rowid();", Nothing, transaction))
                    SavePrescriptionInTransaction(newKunjunganId, Convert.ToString(parameters("@tanggal")), transaction)
                    transaction.Commit()
                End Using
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.SimpanBaru", ex)
                MessageBox.Show("Data kunjungan tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SimpanPerubahan()
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Try
                Dim parameters As Dictionary(Of String, Object) = VisitParameters()
                parameters.Add("@id", _selectedId.Value)

                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim sudahLunas As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM tb_pembayaran WHERE id_kunjungan = @id AND status_bayar = 'Lunas';",
                        New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}},
                        transaction))
                    If sudahLunas > 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Kunjungan ini sudah dibayar lunas sehingga data kunjungan dan resep tidak dapat diubah.", "Kunjungan Sudah Lunas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        SetNewMode()
                        RefreshData()
                        Return
                    End If

                    Db.ExecuteNonQuery("UPDATE tb_kunjungan SET id_pasien=@pasien,tgl_kunjungan=@tanggal,keluhan=@keluhan,diagnosa=@diagnosa,tindakan=@tindakan,biaya=@biaya WHERE id_kunjungan=@id;", parameters, transaction)
                    SavePrescriptionInTransaction(_selectedId.Value, Convert.ToString(parameters("@tanggal")), transaction)
                    transaction.Commit()
                End Using

                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.SimpanPerubahan", ex)
                MessageBox.Show("Data kunjungan tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SavePrescriptionInTransaction(idKunjungan As Integer, tglResep As String, transaction As SqliteTransaction)
            Dim sudahLunas As Integer = Convert.ToInt32(Db.ExecuteScalar(
                "SELECT COUNT(*) FROM tb_pembayaran WHERE id_kunjungan = @id AND status_bayar = 'Lunas';",
                New Dictionary(Of String, Object) From {{"@id", idKunjungan}},
                transaction))
            If sudahLunas > 0 Then Return

            Dim canEditResep As Boolean = String.IsNullOrEmpty(_selectedResepStatus) OrElse _selectedResepStatus = "Menunggu"
            If Not canEditResep Then Return

            Dim totalResep As Decimal = 0D
            For Each row As DataRow In _resepTable.Rows
                Dim jumlah As Integer = Convert.ToInt32(row("jumlah"))
                Dim harga As Decimal = Convert.ToDecimal(row("harga_satuan"), CultureInfo.InvariantCulture)
                totalResep += jumlah * harga
            Next

            If _selectedResepId.HasValue Then
                If _resepTable.Rows.Count = 0 Then
                    Db.ExecuteNonQuery("DELETE FROM tb_resep WHERE id_resep = @resep;",
                        New Dictionary(Of String, Object) From {{"@resep", _selectedResepId.Value}}, transaction)
                    Return
                End If

                Db.ExecuteNonQuery("UPDATE tb_resep SET total_harga = @total WHERE id_resep = @resep;",
                    New Dictionary(Of String, Object) From {{"@total", totalResep}, {"@resep", _selectedResepId.Value}}, transaction)
                Db.ExecuteNonQuery("DELETE FROM tb_resep_detail WHERE id_resep = @resep;",
                    New Dictionary(Of String, Object) From {{"@resep", _selectedResepId.Value}}, transaction)
                InsertResepDetails(_selectedResepId.Value, transaction)
            ElseIf _resepTable.Rows.Count > 0 Then
                Db.ExecuteNonQuery("INSERT INTO tb_resep (id_kunjungan, tgl_resep, status_resep, total_harga) VALUES (@kunjungan, @tgl, 'Menunggu', @total);",
                    New Dictionary(Of String, Object) From {{"@kunjungan", idKunjungan}, {"@tgl", tglResep}, {"@total", totalResep}}, transaction)
                Dim newResepId As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT last_insert_rowid();", Nothing, transaction))
                InsertResepDetails(newResepId, transaction)
            End If
        End Sub

        Private Sub InsertResepDetails(idResep As Integer, transaction As SqliteTransaction)
            For Each row As DataRow In _resepTable.Rows
                Dim jumlah As Integer = Convert.ToInt32(row("jumlah"))
                Dim harga As Decimal = Convert.ToDecimal(row("harga_satuan"), CultureInfo.InvariantCulture)
                Dim subtotal As Decimal = jumlah * harga
                Db.ExecuteNonQuery("INSERT INTO tb_resep_detail (id_resep, id_obat, jumlah, harga_satuan, subtotal) VALUES (@resep, @obat, @jumlah, @harga, @subtotal);",
                    New Dictionary(Of String, Object) From {
                        {"@resep", idResep},
                        {"@obat", Convert.ToInt32(row("id_obat"))},
                        {"@jumlah", jumlah},
                        {"@harga", harga},
                        {"@subtotal", subtotal}
                    }, transaction)
            Next
        End Sub

        Private Sub btnTambahResep_Click(sender As Object, e As EventArgs) Handles btnTambahResep.Click
            If _obatTable Is Nothing OrElse cmbObat.SelectedValue Is Nothing OrElse TypeOf cmbObat.SelectedValue Is DataRowView Then
                MessageBox.Show("Pilih obat terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim jumlah As Integer
            If Not Integer.TryParse(txtJumlahResep.Text.Trim(), jumlah) OrElse jumlah <= 0 Then
                MessageBox.Show("Jumlah resep harus berupa angka lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtJumlahResep.Focus()
                Return
            End If

            Dim idObat As Integer = Convert.ToInt32(cmbObat.SelectedValue)
            Dim selectedRows As DataRow() = _obatTable.Select($"id_obat = {idObat}")
            If selectedRows.Length = 0 Then Return

            Dim namaObat As String = Convert.ToString(selectedRows(0)("nama_obat"))
            Dim harga As Decimal = Convert.ToDecimal(selectedRows(0)("harga"), CultureInfo.InvariantCulture)
            Dim stokTersedia As Integer = Convert.ToInt32(selectedRows(0)("stok"))

            Dim existingRow As DataRow = Nothing
            Dim existingQty As Integer = 0
            For Each row As DataRow In _resepTable.Rows
                If Convert.ToInt32(row("id_obat")) = idObat Then
                    existingRow = row
                    existingQty = Convert.ToInt32(row("jumlah"))
                    Exit For
                End If
            Next

            Dim totalQty As Integer = existingQty + jumlah
            If totalQty > stokTersedia Then
                MessageBox.Show($"Jumlah obat '{namaObat}' ({totalQty}) melebihi stok tersedia ({stokTersedia}).", "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtJumlahResep.Focus()
                Return
            End If

            If existingRow IsNot Nothing Then
                existingRow("jumlah") = totalQty
                existingRow("subtotal") = totalQty * Convert.ToDecimal(existingRow("harga_satuan"), CultureInfo.InvariantCulture)
            Else
                _resepTable.Rows.Add(idObat, namaObat, jumlah, harga, jumlah * harga)
            End If

            UpdateResepTotal()
            txtJumlahResep.Text = "1"
        End Sub

        Private Sub btnHapusBarisResep_Click(sender As Object, e As EventArgs) Handles btnHapusBarisResep.Click
            If dgvResepDetail.CurrentRow Is Nothing Then Return
            Dim idx As Integer = dgvResepDetail.CurrentRow.Index
            If idx >= 0 AndAlso idx < _resepTable.Rows.Count Then
                _resepTable.Rows.RemoveAt(idx)
                UpdateResepTotal()
            End If
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If Not _selectedId.HasValue Then Return
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_pembayaran WHERE id_kunjungan=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Kunjungan tidak dapat dihapus karena sudah tercatat pada data pembayaran kasir.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_order_lab WHERE id_kunjungan=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Kunjungan tidak dapat dihapus karena sudah memiliki order laboratorium.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_rawat_inap WHERE id_kunjungan=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Kunjungan tidak dapat dihapus karena sudah tercatat pada data rawat inap.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_resep WHERE id_kunjungan=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})) > 0 Then
                MessageBox.Show("Kunjungan tidak dapat dihapus karena sudah memiliki resep.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus data kunjungan yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_kunjungan WHERE id_kunjungan=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                RefreshData()
                SetNewMode()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.btnHapus_Click", ex)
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
                RefreshAvailableMedicines()
                LoadResepForVisit(_selectedId.Value)
                Dim isPaid As Boolean = IsVisitPaid(_selectedId.Value)
                ApplyVisitLockState(isPaid)
                UpdateOrderLabButtonLabel(_selectedId.Value, isPaid)
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.dgvKunjungan_CellClick", ex)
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
                AppLogger.LogError("FrmKunjungan.btnEksporCsv_Click", ex)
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
                AppLogger.LogError("FrmKunjungan.btnCetakPdf_Click", ex)
                MessageBox.Show("Laporan PDF tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function GetExportTable() As DataTable
            Dim result As DataTable = _filteredTable.Copy()
            If result.Columns.Contains("id_kunjungan") Then result.Columns.Remove("id_kunjungan")
            If result.Columns.Contains("id_antrean") Then result.Columns.Remove("id_antrean")
            Return result
        End Function

        Private Function IsVisitPaid(idKunjungan As Integer) As Boolean
            Return Convert.ToInt32(Db.ExecuteScalar(
                "SELECT COUNT(*) FROM tb_pembayaran WHERE id_kunjungan = @id AND status_bayar = 'Lunas';",
                New Dictionary(Of String, Object) From {{"@id", idKunjungan}})) > 0
        End Function

        Private Sub UpdateOrderLabButtonLabel(idKunjungan As Integer, Optional isPaid As Boolean = False)
            Try
                Dim labCount As Integer = Convert.ToInt32(Db.ExecuteScalar(
                    "SELECT COUNT(*) FROM tb_order_lab WHERE id_kunjungan = @id AND status_lab <> 'Batal';",
                    New Dictionary(Of String, Object) From {{"@id", idKunjungan}}))
                If isPaid Then
                    btnOrderLab.Text = If(labCount > 0, $"Order Lab ({labCount} · Lunas)", "Order Lab (Lunas)")
                Else
                    btnOrderLab.Text = If(labCount > 0, $"Order Lab ({labCount})", "Order Lab")
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.UpdateOrderLabButtonLabel", ex)
                btnOrderLab.Text = "Order Lab"
            End Try
        End Sub

        Private Sub btnOrderLab_Click(sender As Object, e As EventArgs) Handles btnOrderLab.Click
            If Not _selectedId.HasValue Then Return
            Try
                If IsVisitPaid(_selectedId.Value) Then
                    btnOrderLab.Enabled = False
                    UpdateOrderLabButtonLabel(_selectedId.Value, True)
                    MessageBox.Show("Kunjungan ini sudah dibayar lunas sehingga order laboratorium tidak dapat ditambahkan.", "Kunjungan Sudah Lunas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                Using dlg As New FrmOrderLab(_selectedId.Value, txtPasienInfo.Text, dtpTglKunjungan.Value)
                    dlg.ShowDialog(Me)
                End Using
                Dim paidAfter As Boolean = IsVisitPaid(_selectedId.Value)
                btnOrderLab.Enabled = Not paidAfter
                UpdateOrderLabButtonLabel(_selectedId.Value, paidAfter)
            Catch ex As Exception
                AppLogger.LogError("FrmKunjungan.btnOrderLab_Click", ex)
                MessageBox.Show("Form order laboratorium tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
            SetNewMode()
        End Sub

        Private Sub ApplyVisitLockState(isPaid As Boolean)
            _selectedIsPaid = isPaid
            UpdateEditorButtonState()
            btnOrderLab.Enabled = Not isPaid
            txtKeluhan.ReadOnly = isPaid
            txtDiagnosa.ReadOnly = isPaid
            txtTindakan.ReadOnly = isPaid
            txtBiaya.ReadOnly = isPaid
            dtpTglKunjungan.Enabled = Not isPaid
        End Sub

        Private Sub SetNewMode()
            _selectedId = Nothing
            _selectedIsPaid = False
            _selectedResepId = Nothing
            _selectedResepStatus = String.Empty
            cmbAntrean.Enabled = True
            txtKeluhan.ReadOnly = False
            txtDiagnosa.ReadOnly = False
            txtTindakan.ReadOnly = False
            txtBiaya.ReadOnly = False
            dtpTglKunjungan.Enabled = True
            txtPasienInfo.Clear()
            txtPoliInfo.Clear()
            txtKeluhan.Clear()
            txtDiagnosa.Clear()
            txtTindakan.Clear()
            txtBiaya.Text = "0"
            txtJumlahResep.Text = "1"
            If _resepTable IsNot Nothing Then _resepTable.Clear()
            UpdateResepTotal()
            lblJudulResep.Text = "Resep Obat"
            pnlResep.Enabled = True
            errKunjungan.Clear()
            UpdateEditorButtonState()
            btnOrderLab.Enabled = False
            btnOrderLab.Text = "Order Lab"
            RefreshAvailableQueues()
            RefreshAvailableMedicines()
        End Sub
    End Class
End Namespace
