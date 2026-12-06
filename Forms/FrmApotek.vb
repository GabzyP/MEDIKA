Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Diagnostics
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmApotek
        Private _selectedResepId As Integer?
        Private _selectedStatus As String = String.Empty
        Private _selectedPasien As String = String.Empty
        Private _selectedTanggalIso As String = String.Empty
        Private _selectedTotal As Decimal
        Private _detailTable As DataTable
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            pnlKiri.BackColor = Theme.WarnaLatar
            pnlSpacerKiri.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlGridResep)
            Theme.StyleCard(pnlDetail)
            Theme.StyleGrid(dgvResep)
            Theme.StyleGrid(dgvDetailResep)

            For Each lbl As Label In New Label() {lblDari, lblSampai, lblFilterStatus}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next

            lblJudulDetail.Font = Theme.FontSubJudul
            lblJudulDetail.ForeColor = Theme.WarnaUtama
            lblInfoResep.Font = Theme.FontKecil
            lblInfoResep.ForeColor = Theme.WarnaTeksRedup
            lblTotalResep.Font = Theme.FontSubJudul
            lblTotalResep.ForeColor = Theme.WarnaHijauAksi

            Theme.StyleAccentButton(btnTerapkanFilter)
            btnTerapkanFilter.Height = 32
            Theme.StyleSecondaryButton(btnResetFilter)
            btnResetFilter.Height = 32

            Theme.StyleSecondaryButton(btnEksporApotekCsv)
            btnEksporApotekCsv.Height = 32
            btnEksporApotekCsv.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Ekspor, Theme.WarnaUtama, 15)
            btnEksporApotekCsv.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnCetakApotekPdf)
            btnCetakApotekPdf.Height = 32
            btnCetakApotekPdf.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 15)
            btnCetakApotekPdf.ImageOffset = New Point(-4, 0)

            Theme.StyleAccentButton(btnSiapkan)
            Theme.StyleSuccessButton(btnSelesaikan)
            Theme.StyleDangerButton(btnBatalResep)
            Theme.StyleSecondaryButton(btnCetakStrukObat)
            btnCetakStrukObat.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 16)
            btnCetakStrukObat.ImageOffset = New Point(-4, 0)
        End Sub

        Private Sub FrmApotek_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterStatus.SelectedIndex = 0
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today

            dgvResep.Columns(colTotalHarga.Name).DefaultCellStyle.Format = "C0"
            dgvResep.Columns(colTotalHarga.Name).DefaultCellStyle.FormatProvider = _idCulture
            dgvDetailResep.Columns(colDetailHarga.Name).DefaultCellStyle.Format = "C0"
            dgvDetailResep.Columns(colDetailHarga.Name).DefaultCellStyle.FormatProvider = _idCulture
            dgvDetailResep.Columns(colDetailSubtotal.Name).DefaultCellStyle.Format = "C0"
            dgvDetailResep.Columns(colDetailSubtotal.Name).DefaultCellStyle.FormatProvider = _idCulture

            ClearSelectionState()
            RefreshData()
        End Sub

        Public Sub RefreshData()
            Try
                If dtpDari.Value.Date > dtpSampai.Value.Date Then
                    dgvResep.DataSource = New DataTable()
                    ClearSelectionState()
                    Return
                End If

                Dim sql As String = "SELECT r.id_resep, strftime('%d/%m/%Y', r.tgl_resep) AS tgl_tampil, r.tgl_resep, a.no_antrean, p.nama_pasien, a.poli_tujuan, r.status_resep, r.total_harga " &
                    "FROM tb_resep r " &
                    "INNER JOIN tb_kunjungan k ON k.id_kunjungan = r.id_kunjungan " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                    "WHERE r.tgl_resep BETWEEN @dari AND @sampai"
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@dari", dtpDari.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@sampai", dtpSampai.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}
                }

                If cmbFilterStatus.SelectedIndex > 0 Then
                    sql &= " AND r.status_resep = @status"
                    parameters.Add("@status", Convert.ToString(cmbFilterStatus.SelectedItem))
                End If

                sql &= " ORDER BY r.tgl_resep DESC, r.id_resep DESC;"
                dgvResep.DataSource = Db.GetTable(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Data resep apotek tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadDetail(idResep As Integer)
            _detailTable = Db.GetTable("SELECT d.id_obat, o.nama_obat, d.jumlah, d.harga_satuan, d.subtotal, o.stok " &
                "FROM tb_resep_detail d " &
                "INNER JOIN tb_obat o ON o.id_obat = d.id_obat " &
                "WHERE d.id_resep = @id ORDER BY d.id_detail;",
                New Dictionary(Of String, Object) From {{"@id", idResep}})
            dgvDetailResep.DataSource = _detailTable
        End Sub

        Private Sub dgvResep_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResep.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvResep.Rows(e.RowIndex)
                _selectedResepId = Convert.ToInt32(row.Cells(colIdResep.Name).Value)
                _selectedStatus = Convert.ToString(row.Cells(colStatusResep.Name).Value)
                _selectedPasien = Convert.ToString(row.Cells(colNamaPasien.Name).Value)
                _selectedTanggalIso = Convert.ToString(row.Cells(colTglIso.Name).Value)
                _selectedTotal = Convert.ToDecimal(row.Cells(colTotalHarga.Name).Value, CultureInfo.InvariantCulture)

                lblInfoResep.Text = $"Resep #{_selectedResepId.Value} | {_selectedPasien} | {_selectedStatus}"
                lblTotalResep.Text = $"Total: {_selectedTotal.ToString("C0", _idCulture)}"
                LoadDetail(_selectedResepId.Value)

                btnSiapkan.Enabled = _selectedStatus = "Menunggu"
                btnSelesaikan.Enabled = _selectedStatus = "Disiapkan"
                btnBatalResep.Enabled = _selectedStatus = "Menunggu" OrElse _selectedStatus = "Disiapkan"
                btnCetakStrukObat.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Detail resep tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvResep_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvResep.CellFormatting
            Theme.FormatStatusCell(dgvResep, colStatusResep.Name, e)
        End Sub

        Private Sub btnSiapkan_Click(sender As Object, e As EventArgs) Handles btnSiapkan.Click
            If Not _selectedResepId.HasValue OrElse _selectedStatus <> "Menunggu" Then Return
            Try
                Db.ExecuteNonQuery("UPDATE tb_resep SET status_resep = 'Disiapkan' WHERE id_resep = @id AND status_resep = 'Menunggu';",
                    New Dictionary(Of String, Object) From {{"@id", _selectedResepId.Value}})
                RefreshData()
                ClearSelectionState()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Status resep tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnSelesaikan_Click(sender As Object, e As EventArgs) Handles btnSelesaikan.Click
            If Not _selectedResepId.HasValue OrElse _selectedStatus <> "Disiapkan" Then Return

            Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            Try
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim currentStatus As String = Convert.ToString(Db.ExecuteScalar("SELECT status_resep FROM tb_resep WHERE id_resep = @id;",
                        New Dictionary(Of String, Object) From {{"@id", _selectedResepId.Value}}, transaction))
                    If currentStatus <> "Disiapkan" Then
                        transaction.Rollback()
                        MessageBox.Show("Hanya resep berstatus Disiapkan yang dapat diselesaikan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If

                    Dim items As New List(Of (IdObat As Integer, NamaObat As String, Jumlah As Integer, StokSekarang As Integer))()
                    Using cmd As SqliteCommand = connection.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = "SELECT d.id_obat, o.nama_obat, d.jumlah, o.stok FROM tb_resep_detail d INNER JOIN tb_obat o ON o.id_obat = d.id_obat WHERE d.id_resep = @id;"
                        cmd.Parameters.AddWithValue("@id", _selectedResepId.Value)
                        Using reader As SqliteDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                items.Add((reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt32(3)))
                            End While
                        End Using
                    End Using

                    For Each item In items
                        If item.StokSekarang < item.Jumlah Then
                            transaction.Rollback()
                            MessageBox.Show($"Stok obat '{item.NamaObat}' tidak mencukupi. Tersedia: {item.StokSekarang}, diminta: {item.Jumlah}.", "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return
                        End If
                    Next

                    For Each item In items
                        Dim stokAkhir As Integer = item.StokSekarang - item.Jumlah
                        Db.ExecuteNonQuery("UPDATE tb_obat SET stok = @stok WHERE id_obat = @id;",
                            New Dictionary(Of String, Object) From {{"@stok", stokAkhir}, {"@id", item.IdObat}}, transaction)
                        Db.ExecuteNonQuery("INSERT INTO tb_stok_log (id_obat, perubahan, stok_akhir, keterangan, tanggal) VALUES (@id, @perubahan, @akhir, @ket, @tgl);",
                            New Dictionary(Of String, Object) From {
                                {"@id", item.IdObat},
                                {"@perubahan", -item.Jumlah},
                                {"@akhir", stokAkhir},
                                {"@ket", $"Resep #{_selectedResepId.Value}"},
                                {"@tgl", todayIso}
                            }, transaction)
                    Next

                    Db.ExecuteNonQuery("UPDATE tb_resep SET status_resep = 'Selesai' WHERE id_resep = @id;",
                        New Dictionary(Of String, Object) From {{"@id", _selectedResepId.Value}}, transaction)

                    transaction.Commit()
                End Using

                RefreshData()
                ClearSelectionState()
                AppEvents.RaiseDataChanged()
                MessageBox.Show("Resep selesai diproses dan stok obat telah diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Resep tidak dapat diselesaikan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnBatalResep_Click(sender As Object, e As EventArgs) Handles btnBatalResep.Click
            If Not _selectedResepId.HasValue Then Return
            If _selectedStatus <> "Menunggu" AndAlso _selectedStatus <> "Disiapkan" Then
                MessageBox.Show("Resep yang sudah selesai atau batal tidak dapat dibatalkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Batalkan resep yang dipilih? Stok obat tidak akan berubah.", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

            Try
                Db.ExecuteNonQuery("UPDATE tb_resep SET status_resep = 'Batal' WHERE id_resep = @id;",
                    New Dictionary(Of String, Object) From {{"@id", _selectedResepId.Value}})
                RefreshData()
                ClearSelectionState()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                MessageBox.Show("Resep tidak dapat dibatalkan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnCetakStrukObat_Click(sender As Object, e As EventArgs) Handles btnCetakStrukObat.Click
            If Not _selectedResepId.HasValue OrElse _detailTable Is Nothing Then Return
            dlgSimpanStrukObat.FileName = $"struk_obat_{_selectedResepId.Value}.pdf"
            If dlgSimpanStrukObat.ShowDialog() <> DialogResult.OK Then Return

            Try
                Dim tgl As DateTime = Date.Today
                Date.TryParseExact(_selectedTanggalIso, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, tgl)
                Exporter.BuatPdfStrukObat(dlgSimpanStrukObat.FileName, _selectedResepId.Value, _selectedPasien, tgl, _detailTable, _selectedTotal)
                If MessageBox.Show("Struk obat berhasil disimpan. Buka sekarang?", "Struk Obat", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo(dlgSimpanStrukObat.FileName) With {.UseShellExecute = True})
                End If
            Catch ex As Exception
                MessageBox.Show("Struk obat tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnTerapkanFilter_Click(sender As Object, e As EventArgs) Handles btnTerapkanFilter.Click
            RefreshData()
            ClearSelectionState()
        End Sub

        Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
            cmbFilterStatus.SelectedIndex = 0
            RefreshData()
            ClearSelectionState()
        End Sub

        Private Function GetCompletedReportTable() As DataTable
            If dtpDari.Value.Date > dtpSampai.Value.Date Then Return New DataTable()
            Return Db.GetTable("SELECT r.id_resep, strftime('%d/%m/%Y', r.tgl_resep) AS tanggal, a.no_antrean, p.nama_pasien, a.poli_tujuan, r.total_harga " &
                "FROM tb_resep r " &
                "INNER JOIN tb_kunjungan k ON k.id_kunjungan = r.id_kunjungan " &
                "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                "WHERE r.status_resep = 'Selesai' AND r.tgl_resep BETWEEN @dari AND @sampai " &
                "ORDER BY r.tgl_resep DESC, r.id_resep DESC;",
                New Dictionary(Of String, Object) From {
                    {"@dari", dtpDari.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@sampai", dtpSampai.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}
                })
        End Function

        Private Sub btnEksporApotekCsv_Click(sender As Object, e As EventArgs) Handles btnEksporApotekCsv.Click
            Dim reportData As DataTable = GetCompletedReportTable()
            If reportData.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada resep selesai pada rentang tanggal tersebut.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            dlgSimpanCsv.FileName = "apotek_" & Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".csv"
            If dlgSimpanCsv.ShowDialog() <> DialogResult.OK Then Return
            Try
                Exporter.ExportCsv(reportData, dlgSimpanCsv.FileName)
                MessageBox.Show("Laporan Apotek CSV berhasil diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("File CSV tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnCetakApotekPdf_Click(sender As Object, e As EventArgs) Handles btnCetakApotekPdf.Click
            Dim reportData As DataTable = GetCompletedReportTable()
            If reportData.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada resep selesai pada rentang tanggal tersebut.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            dlgSimpanPdf.FileName = "laporan_apotek_" & Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".pdf"
            If dlgSimpanPdf.ShowDialog() <> DialogResult.OK Then Return
            Try
                Dim periode As String = dtpDari.Value.ToString("dd/MM/yyyy", _idCulture) & " - " & dtpSampai.Value.ToString("dd/MM/yyyy", _idCulture)
                Exporter.BuatPdfLaporanApotek(reportData, dlgSimpanPdf.FileName, periode)
                If MessageBox.Show("Laporan Apotek PDF berhasil disimpan. Buka sekarang?", "Laporan PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo(dlgSimpanPdf.FileName) With {.UseShellExecute = True})
                End If
            Catch ex As Exception
                MessageBox.Show("Laporan PDF Apotek tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub ClearSelectionState()
            _selectedResepId = Nothing
            _selectedStatus = String.Empty
            _selectedPasien = String.Empty
            _selectedTanggalIso = String.Empty
            _selectedTotal = 0D
            _detailTable = Nothing
            dgvDetailResep.DataSource = Nothing
            lblInfoResep.Text = "Pilih resep di daftar."
            lblTotalResep.Text = "Total: Rp0"
            btnSiapkan.Enabled = False
            btnSelesaikan.Enabled = False
            btnBatalResep.Enabled = False
            btnCetakStrukObat.Enabled = False
        End Sub
    End Class
End Namespace
