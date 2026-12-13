Imports KlinikRawatJalan.Controls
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
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKiri.BackColor = Theme.WarnaLatar
            tlpAntrean.BackColor = Theme.WarnaPermukaan
            pnlAntreanBody.BackColor = Theme.WarnaPermukaan
            pnlAntreanKosong.BackColor = Theme.WarnaPermukaan
            flpAntreanResep.BackColor = Theme.WarnaPermukaan
            Theme.EnableDoubleBuffering(flpAntreanResep)
            Dim emptyImg As Image = If(IconHelper.LoadAssetImage("empty_apotek.png"), IconHelper.LoadAssetImage("empty_state.png"))
            picEmptyApotek.SizeMode = PictureBoxSizeMode.Zoom
            picEmptyApotek.Image = If(emptyImg, IconHelper.GetIconBitmap(IconHelper.AppIcon.Apotek, Theme.WarnaAksenHijau, 48))
            tlpRiwayat.BackColor = Theme.WarnaPermukaan
            tlpDetail.BackColor = Theme.WarnaPermukaan
            tlpAksi.BackColor = Theme.WarnaPermukaan

            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlAntreanResep)
            Theme.StyleCard(pnlGridResep)
            Theme.StyleCard(pnlDetail)
            Theme.StyleGrid(dgvResep)
            Theme.StyleGrid(dgvDetailResep)

            For Each lbl As Label In New Label() {lblDari, lblSampai, lblFilterStatus}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next

            lblJudulAntreanResep.Font = Theme.FontSubJudul
            lblJudulAntreanResep.ForeColor = Theme.WarnaUtama
            lblJudulRiwayat.Font = Theme.FontSubJudul
            lblJudulRiwayat.ForeColor = Theme.WarnaUtama
            lblAntreanKosong.Font = Theme.FontBiasa
            lblAntreanKosong.ForeColor = Theme.WarnaTeksRedup

            lblJudulDetail.Font = Theme.FontSubJudul
            lblJudulDetail.ForeColor = Theme.WarnaUtama
            lblInfoResep.Font = Theme.FontKecil
            lblInfoResep.ForeColor = Theme.WarnaTeksRedup
            lblTotalResep.Font = Theme.FontSubJudul
            lblTotalResep.ForeColor = Theme.WarnaHijauAksi

            Theme.StyleAccentButton(btnTerapkanFilter)
            Theme.StyleSecondaryButton(btnResetFilter)

            Theme.StyleSecondaryButton(btnEksporApotekCsv)
            btnEksporApotekCsv.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Ekspor, Theme.WarnaUtama, 15)
            btnEksporApotekCsv.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnCetakApotekPdf)
            btnCetakApotekPdf.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 15)
            btnCetakApotekPdf.ImageOffset = New Point(-4, 0)

            Theme.StyleAccentButton(btnSiapkan)
            Theme.StyleSuccessButton(btnSelesaikan)
            Theme.StyleDangerButton(btnBatalResep)
            Theme.StyleSecondaryButton(btnCetakStrukObat)
            btnCetakStrukObat.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 16)
            btnCetakStrukObat.ImageOffset = New Point(-4, 0)
            Theme.NormalizeNativeInputs(Me)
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

        Private Sub FrmApotek_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            Dim oldEmpty As Image = picEmptyApotek.Image
            picEmptyApotek.Image = Nothing
            If oldEmpty IsNot Nothing Then oldEmpty.Dispose()
        End Sub

        Public Sub RefreshData()
            Try
                If dtpDari.Value.Date > dtpSampai.Value.Date Then
                    RenderActiveCards(New DataTable())
                    dgvResep.DataSource = New DataTable()
                    ClearSelectionState()
                    Return
                End If

                Dim dariIso As String = dtpDari.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim sampaiIso As String = dtpSampai.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim selectedFilter As String = If(cmbFilterStatus.SelectedIndex > 0, Convert.ToString(cmbFilterStatus.SelectedItem), String.Empty)

                ' 1. Daftar kartu resep aktif (Menunggu / Disiapkan)
                If String.IsNullOrEmpty(selectedFilter) OrElse selectedFilter = "Menunggu" OrElse selectedFilter = "Disiapkan" Then
                    Dim activeSql As String = "SELECT r.id_resep, r.tgl_resep, a.no_antrean, p.nama_pasien, a.poli_tujuan, r.status_resep, r.total_harga, COUNT(d.id_detail) AS jumlah_item " &
                        "FROM tb_resep r " &
                        "INNER JOIN tb_kunjungan k ON k.id_kunjungan = r.id_kunjungan " &
                        "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                        "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                        "LEFT JOIN tb_resep_detail d ON d.id_resep = r.id_resep " &
                        "WHERE r.tgl_resep BETWEEN @dari AND @sampai"
                    Dim activeParams As New Dictionary(Of String, Object) From {{"@dari", dariIso}, {"@sampai", sampaiIso}}
                    If String.IsNullOrEmpty(selectedFilter) Then
                        activeSql &= " AND r.status_resep IN ('Menunggu', 'Disiapkan')"
                    Else
                        activeSql &= " AND r.status_resep = @status"
                        activeParams.Add("@status", selectedFilter)
                    End If
                    activeSql &= " GROUP BY r.id_resep, r.tgl_resep, a.no_antrean, p.nama_pasien, a.poli_tujuan, r.status_resep, r.total_harga ORDER BY r.tgl_resep ASC, r.id_resep ASC;"
                    RenderActiveCards(Db.GetTable(activeSql, activeParams))
                Else
                    RenderActiveCards(New DataTable())
                End If

                ' 2. Tabel riwayat resep (Selesai / Batal)
                If String.IsNullOrEmpty(selectedFilter) OrElse selectedFilter = "Selesai" OrElse selectedFilter = "Batal" Then
                    Dim historySql As String = "SELECT r.id_resep, strftime('%d/%m/%Y', r.tgl_resep) AS tgl_tampil, r.tgl_resep, a.no_antrean, p.nama_pasien, a.poli_tujuan, r.status_resep, r.total_harga " &
                        "FROM tb_resep r " &
                        "INNER JOIN tb_kunjungan k ON k.id_kunjungan = r.id_kunjungan " &
                        "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                        "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                        "WHERE r.tgl_resep BETWEEN @dari AND @sampai"
                    Dim historyParams As New Dictionary(Of String, Object) From {{"@dari", dariIso}, {"@sampai", sampaiIso}}
                    If String.IsNullOrEmpty(selectedFilter) Then
                        historySql &= " AND r.status_resep IN ('Selesai', 'Batal')"
                    Else
                        historySql &= " AND r.status_resep = @status"
                        historyParams.Add("@status", selectedFilter)
                    End If
                    historySql &= " ORDER BY r.tgl_resep DESC, r.id_resep DESC;"
                    dgvResep.DataSource = Db.GetTable(historySql, historyParams)
                Else
                    dgvResep.DataSource = New DataTable()
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmApotek.RefreshData", ex)
                MessageBox.Show("Data resep apotek tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RenderActiveCards(table As DataTable)
            flpAntreanResep.SuspendLayout()
            Try
                While flpAntreanResep.Controls.Count > 0
                    flpAntreanResep.Controls(0).Dispose()
                End While

                For Each row As DataRow In table.Rows
                    Dim id As Integer = Convert.ToInt32(row("id_resep"))
                    Dim noAntrean As String = Convert.ToString(row("no_antrean"))
                    Dim namaPasien As String = Convert.ToString(row("nama_pasien"))
                    Dim poli As String = Convert.ToString(row("poli_tujuan"))
                    Dim status As String = Convert.ToString(row("status_resep"))
                    Dim tglIso As String = Convert.ToString(row("tgl_resep"))
                    Dim jumlahItem As Integer = Convert.ToInt32(row("jumlah_item"))
                    Dim totalHarga As Decimal = Convert.ToDecimal(row("total_harga"), CultureInfo.InvariantCulture)

                    Dim card As New ResepCard(id, noAntrean, namaPasien, poli, status, tglIso, jumlahItem, totalHarga)
                    card.IsSelected = _selectedResepId.HasValue AndAlso _selectedResepId.Value = id
                    AddHandler card.CardClicked, AddressOf ResepCard_Clicked
                    AddHandler card.CompleteClicked, AddressOf ResepCard_CompleteClicked
                    flpAntreanResep.Controls.Add(card)
                Next

                pnlAntreanKosong.Visible = table.Rows.Count = 0
                flpAntreanResep.Visible = table.Rows.Count > 0
            Finally
                flpAntreanResep.ResumeLayout()
            End Try
        End Sub

        Private Sub ResepCard_Clicked(sender As Object, e As EventArgs)
            Dim card As ResepCard = TryCast(sender, ResepCard)
            If card Is Nothing Then Return
            SelectRecipe(card.ResepId, card.StatusResep, card.NamaPasien, card.TanggalIso, card.TotalHarga)
        End Sub

        Private Sub ResepCard_CompleteClicked(sender As Object, e As EventArgs)
            Dim card As ResepCard = TryCast(sender, ResepCard)
            If card Is Nothing Then Return
            SelectRecipe(card.ResepId, card.StatusResep, card.NamaPasien, card.TanggalIso, card.TotalHarga)
            CompletePrescription(card.ResepId)
        End Sub

        Private Sub SelectRecipe(idResep As Integer, status As String, namaPasien As String, tanggalIso As String, totalHarga As Decimal)
            Try
                _selectedResepId = idResep
                _selectedStatus = status
                _selectedPasien = namaPasien
                _selectedTanggalIso = tanggalIso
                _selectedTotal = totalHarga

                lblInfoResep.Text = $"Resep #{idResep} | {namaPasien} | {status}"
                lblTotalResep.Text = $"Total: {totalHarga.ToString("C0", _idCulture)}"
                LoadDetail(idResep)

                btnSiapkan.Enabled = status = "Menunggu"
                btnSelesaikan.Enabled = status = "Menunggu" OrElse status = "Disiapkan"
                btnBatalResep.Enabled = status = "Menunggu" OrElse status = "Disiapkan"
                btnCetakStrukObat.Enabled = True
                UpdateSelectedCardVisual()
            Catch ex As Exception
                AppLogger.LogError("FrmApotek.SelectRecipe", ex)
                MessageBox.Show("Detail resep tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdateSelectedCardVisual()
            For Each ctrl As Control In flpAntreanResep.Controls
                Dim card As ResepCard = TryCast(ctrl, ResepCard)
                If card IsNot Nothing Then
                    card.IsSelected = _selectedResepId.HasValue AndAlso card.ResepId = _selectedResepId.Value
                End If
            Next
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
            Dim row As DataGridViewRow = dgvResep.Rows(e.RowIndex)
            SelectRecipe(
                Convert.ToInt32(row.Cells(colIdResep.Name).Value),
                Convert.ToString(row.Cells(colStatusResep.Name).Value),
                Convert.ToString(row.Cells(colNamaPasien.Name).Value),
                Convert.ToString(row.Cells(colTglIso.Name).Value),
                Convert.ToDecimal(row.Cells(colTotalHarga.Name).Value, CultureInfo.InvariantCulture))
        End Sub

        Private Sub dgvResep_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvResep.CellFormatting
            Theme.FormatStatusCell(dgvResep, colStatusResep.Name, e)
        End Sub

        Private Sub btnSiapkan_Click(sender As Object, e As EventArgs) Handles btnSiapkan.Click
            If Not _selectedResepId.HasValue OrElse _selectedStatus <> "Menunggu" Then Return
            Try
                Db.ExecuteNonQuery("UPDATE tb_resep SET status_resep = 'Disiapkan' WHERE id_resep = @id AND status_resep = 'Menunggu';",
                    New Dictionary(Of String, Object) From {{"@id", _selectedResepId.Value}})
                ClearSelectionState()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmApotek.btnSiapkan_Click", ex)
                MessageBox.Show("Status resep tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnSelesaikan_Click(sender As Object, e As EventArgs) Handles btnSelesaikan.Click
            If Not _selectedResepId.HasValue Then Return
            CompletePrescription(_selectedResepId.Value)
        End Sub

        Private Sub CompletePrescription(idResep As Integer)
            Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            Try
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim currentStatus As String = Convert.ToString(Db.ExecuteScalar("SELECT status_resep FROM tb_resep WHERE id_resep = @id;",
                        New Dictionary(Of String, Object) From {{"@id", idResep}}, transaction))
                    If currentStatus <> "Menunggu" AndAlso currentStatus <> "Disiapkan" Then
                        transaction.Rollback()
                        MessageBox.Show("Resep yang sudah selesai atau batal tidak dapat diproses lagi.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If

                    Dim items As New List(Of (IdObat As Integer, NamaObat As String, Jumlah As Integer))()
                    Using cmd As SqliteCommand = connection.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = "SELECT d.id_obat, o.nama_obat, d.jumlah FROM tb_resep_detail d INNER JOIN tb_obat o ON o.id_obat = d.id_obat WHERE d.id_resep = @id;"
                        cmd.Parameters.AddWithValue("@id", idResep)
                        Using reader As SqliteDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                items.Add((reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2)))
                            End While
                        End Using
                    End Using

                    For Each item In items
                        Dim rowsAffected As Integer = Db.ExecuteNonQuery("UPDATE tb_obat SET stok = stok - @jumlah WHERE id_obat = @id AND stok >= @jumlah;",
                            New Dictionary(Of String, Object) From {{"@jumlah", item.Jumlah}, {"@id", item.IdObat}}, transaction)
                        If rowsAffected = 0 Then
                            Dim stokTersedia As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT stok FROM tb_obat WHERE id_obat = @id;",
                                New Dictionary(Of String, Object) From {{"@id", item.IdObat}}, transaction))
                            transaction.Rollback()
                            MessageBox.Show($"Stok obat '{item.NamaObat}' tidak mencukupi. Tersedia: {stokTersedia}, diminta: {item.Jumlah}.", "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return
                        End If

                        Dim stokAkhir As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT stok FROM tb_obat WHERE id_obat = @id;",
                            New Dictionary(Of String, Object) From {{"@id", item.IdObat}}, transaction))
                        Db.ExecuteNonQuery("INSERT INTO tb_stok_log (id_obat, perubahan, stok_akhir, keterangan, tanggal) VALUES (@id, @perubahan, @akhir, @ket, @tgl);",
                            New Dictionary(Of String, Object) From {
                                {"@id", item.IdObat},
                                {"@perubahan", -item.Jumlah},
                                {"@akhir", stokAkhir},
                                {"@ket", $"Resep #{idResep}"},
                                {"@tgl", todayIso}
                            }, transaction)
                    Next

                    Db.ExecuteNonQuery("UPDATE tb_resep SET status_resep = 'Selesai' WHERE id_resep = @id;",
                        New Dictionary(Of String, Object) From {{"@id", idResep}}, transaction)

                    transaction.Commit()
                End Using

                ClearSelectionState()
                RefreshData()
                AppEvents.RaiseDataChanged()
                MessageBox.Show("Resep selesai diproses dan stok obat telah diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmApotek.CompletePrescription", ex)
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
                ClearSelectionState()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmApotek.btnBatalResep_Click", ex)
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
                AppLogger.LogError("FrmApotek.btnCetakStrukObat_Click", ex)
                MessageBox.Show("Struk obat tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnTerapkanFilter_Click(sender As Object, e As EventArgs) Handles btnTerapkanFilter.Click
            ClearSelectionState()
            RefreshData()
        End Sub

        Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
            cmbFilterStatus.SelectedIndex = 0
            ClearSelectionState()
            RefreshData()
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
                AppLogger.LogError("FrmApotek.btnEksporApotekCsv_Click", ex)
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
                AppLogger.LogError("FrmApotek.btnCetakApotekPdf_Click", ex)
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
            UpdateSelectedCardVisual()
        End Sub
    End Class
End Namespace
