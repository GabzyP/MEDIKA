Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Diagnostics
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmKasir
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private _selectedKunjunganId As Integer?
        Private _selectedResepId As Integer?
        Private _selectedStatusResep As String = String.Empty
        Private _selectedBiayaJasa As Decimal
        Private _selectedBiayaObat As Decimal
        Private _selectedBiayaLab As Decimal
        Private _selectedLabPending As Integer
        Private _selectedBiayaInap As Decimal
        Private _selectedStatusInap As String = String.Empty
        Private _selectedTotalTagihan As Decimal
        Private _selectedHistoryPaymentId As Integer?
        Private _riwayatTable As DataTable
        Private _pnlEmptyTagihan As EmptyStatePanel
        Private _pnlEmptyRiwayat As EmptyStatePanel

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKiri.BackColor = Theme.WarnaLatar
            tlpTagihan.BackColor = Theme.WarnaPermukaan
            pnlTagihanHeader.BackColor = Theme.WarnaPermukaan
            tlpRiwayat.BackColor = Theme.WarnaPermukaan
            pnlRiwayatFilter.BackColor = Theme.WarnaPermukaan

            Theme.StyleCard(pnlTagihan)
            Theme.StyleCard(pnlRiwayat)
            Theme.StyleCard(pnlBayar)
            Theme.StyleGrid(dgvTagihan)
            Theme.StyleGrid(dgvRiwayat)

            pnlRincian.FillColor = Theme.WarnaPanelLembut
            pnlRincian.BorderColor = Theme.WarnaGaris
            pnlRincian.BorderThickness = 1
            pnlRincian.CornerRadius = Theme.RadiusSedang

            lblJudulTagihan.Font = Theme.FontSubJudul
            lblJudulTagihan.ForeColor = Theme.WarnaUtama
            lblJudulRiwayat.Font = Theme.FontSubJudul
            lblJudulRiwayat.ForeColor = Theme.WarnaUtama
            lblJudulBayar.Font = Theme.FontSubJudul
            lblJudulBayar.ForeColor = Theme.WarnaUtama

            lblRingkasanTransaksi.Font = Theme.FontBiasaBold
            lblRingkasanTransaksi.ForeColor = Theme.WarnaUtama
            lblRingkasanTotal.Font = Theme.FontBiasaBold
            lblRingkasanTotal.ForeColor = Theme.WarnaHijauAksi

            For Each lbl As Label In New Label() {lblDari, lblSampai, lblFilterMetode, lblMetodeBayar, lblJumlahDibayar, lblCaptionKembalian, lblCaptionTotal}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next

            lblInfoPasien.Font = Theme.FontBiasaBold
            lblInfoPasien.ForeColor = Theme.WarnaTeks
            For Each lbl As Label In New Label() {lblInfoNoRm, lblInfoPoli, lblInfoStatusResep, lblCaptionJasa, lblCaptionObat, lblCaptionLab, lblCaptionInap}
                lbl.Font = Theme.FontKecil
                lbl.ForeColor = Theme.WarnaTeksRedup
            Next
            lblValBiayaJasa.Font = Theme.FontBiasaBold
            lblValBiayaJasa.ForeColor = Theme.WarnaTeks
            lblValBiayaObat.Font = Theme.FontBiasaBold
            lblValBiayaObat.ForeColor = Theme.WarnaTeks
            lblValBiayaLab.Font = Theme.FontBiasaBold
            lblValBiayaLab.ForeColor = Theme.WarnaTeks
            lblValBiayaInap.Font = Theme.FontBiasaBold
            lblValBiayaInap.ForeColor = Theme.WarnaTeks
            lblValTotalTagihan.Font = Theme.FontAngkaKpiSedang
            lblValTotalTagihan.ForeColor = Theme.WarnaUtama
            lblValKembalian.Font = Theme.FontSubJudul
            lblValKembalian.ForeColor = Theme.WarnaHijauAksi

            Theme.StyleAccentButton(btnTerapkanFilter)
            Theme.StyleSecondaryButton(btnResetFilter)

            Theme.StyleSecondaryButton(btnCetakKwitansi)
            btnCetakKwitansi.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 15)
            btnCetakKwitansi.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnEksporCsv)
            btnEksporCsv.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Ekspor, Theme.WarnaUtama, 15)
            btnEksporCsv.ImageOffset = New Point(-4, 0)

            Theme.StyleSuccessButton(btnBayarLunas)
            btnBayarLunas.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Kasir, Color.White, 16)
            btnBayarLunas.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnBatalPilih)

            _pnlEmptyTagihan = New EmptyStatePanel("empty_kasir.png", IconHelper.AppIcon.Kasir, "Tidak ada tagihan yang belum lunas.", 110, 82)
            WrapGridWithEmptyState(tlpTagihan, dgvTagihan, _pnlEmptyTagihan)

            _pnlEmptyRiwayat = New EmptyStatePanel("empty_kasir.png", IconHelper.AppIcon.Kasir, "Belum ada riwayat pembayaran pada rentang tanggal ini.", 110, 82)
            WrapGridWithEmptyState(tlpRiwayat, dgvRiwayat, _pnlEmptyRiwayat)

            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Shared Sub WrapGridWithEmptyState(parentLayout As TableLayoutPanel, grid As DataGridView, emptyPanel As EmptyStatePanel)
            Dim pos As TableLayoutPanelCellPosition = parentLayout.GetPositionFromControl(grid)
            parentLayout.Controls.Remove(grid)
            Dim host As New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Theme.WarnaPermukaan,
                .Margin = New Padding(0)
            }
            grid.Dock = DockStyle.Fill
            host.Controls.Add(grid)
            host.Controls.Add(emptyPanel)
            emptyPanel.BringToFront()
            parentLayout.Controls.Add(host, pos.Column, pos.Row)
        End Sub

        Private Sub FrmKasir_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            If _pnlEmptyTagihan IsNot Nothing Then _pnlEmptyTagihan.ReleaseImage()
            If _pnlEmptyRiwayat IsNot Nothing Then _pnlEmptyRiwayat.ReleaseImage()
        End Sub

        Private Sub FrmKasir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbMetodeBayar.SelectedIndex = 0
            cmbFilterMetode.SelectedIndex = 0
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today

            FormatCurrencyColumn(dgvTagihan, colTagJasa.Name)
            FormatCurrencyColumn(dgvTagihan, colTagObat.Name)
            FormatCurrencyColumn(dgvTagihan, colTagLab.Name)
            FormatCurrencyColumn(dgvTagihan, colTagInap.Name)
            FormatCurrencyColumn(dgvTagihan, colTagTotal.Name)
            FormatCurrencyColumn(dgvRiwayat, colRiwJasa.Name)
            FormatCurrencyColumn(dgvRiwayat, colRiwObat.Name)
            FormatCurrencyColumn(dgvRiwayat, colRiwLab.Name)
            FormatCurrencyColumn(dgvRiwayat, colRiwInap.Name)
            FormatCurrencyColumn(dgvRiwayat, colRiwTotal.Name)

            ClearPaymentSelection()
            RefreshData()
        End Sub

        Private Sub FormatCurrencyColumn(grid As DataGridView, columnName As String)
            grid.Columns(columnName).DefaultCellStyle.Format = "C0"
            grid.Columns(columnName).DefaultCellStyle.FormatProvider = _idCulture
        End Sub

        Public Sub RefreshData()
            RefreshUnpaidBills()
            RefreshPaymentHistory()
        End Sub

        Private Sub RefreshUnpaidBills()
            Try
                Dim sql As String =
                    "SELECT k.id_kunjungan, " &
                    "COALESCE(r.id_resep, 0) AS id_resep, " &
                    "strftime('%d/%m/%Y', k.tgl_kunjungan) AS tgl_tampil, " &
                    "a.no_antrean, p.no_rm, p.nama_pasien, a.poli_tujuan, " &
                    "k.biaya AS biaya_jasa, " &
                    "CASE WHEN r.id_resep IS NOT NULL AND r.status_resep <> 'Batal' THEN r.total_harga ELSE 0 END AS biaya_obat, " &
                    "COALESCE((SELECT SUM(ol.tarif_saat_order) FROM tb_order_lab ol WHERE ol.id_kunjungan = k.id_kunjungan AND ol.status_lab <> 'Batal'), 0) AS biaya_lab, " &
                    "(SELECT COUNT(*) FROM tb_order_lab ol WHERE ol.id_kunjungan = k.id_kunjungan AND ol.status_lab IN ('Menunggu','Diproses')) AS lab_pending, " &
                    "CASE WHEN ri.id_rawat_inap IS NOT NULL AND ri.status_inap = 'Pulang' THEN ri.total_biaya_inap ELSE 0 END AS biaya_inap, " &
                    "COALESCE(ri.status_inap, '') AS status_inap, " &
                    "k.biaya + CASE WHEN r.id_resep IS NOT NULL AND r.status_resep <> 'Batal' THEN r.total_harga ELSE 0 END + COALESCE((SELECT SUM(ol.tarif_saat_order) FROM tb_order_lab ol WHERE ol.id_kunjungan = k.id_kunjungan AND ol.status_lab <> 'Batal'), 0) + CASE WHEN ri.id_rawat_inap IS NOT NULL AND ri.status_inap = 'Pulang' THEN ri.total_biaya_inap ELSE 0 END AS total_tagihan, " &
                    "COALESCE(r.status_resep, 'Tidak ada resep') AS status_resep " &
                    "FROM tb_kunjungan k " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                    "LEFT JOIN tb_resep r ON r.id_kunjungan = k.id_kunjungan " &
                    "LEFT JOIN tb_rawat_inap ri ON ri.id_kunjungan = k.id_kunjungan " &
                    "WHERE NOT EXISTS (SELECT 1 FROM tb_pembayaran b WHERE b.id_kunjungan = k.id_kunjungan AND b.status_bayar = 'Lunas') " &
                    "AND (p.nama_pasien LIKE @cari OR p.no_rm LIKE @cari OR a.no_antrean LIKE @cari) " &
                    "ORDER BY k.tgl_kunjungan DESC, k.id_kunjungan DESC;"

                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCariTagihan.Text.Trim() & "%"}}
                Dim tagihanTable As DataTable = Db.GetTable(sql, parameters)
                dgvTagihan.DataSource = tagihanTable
                Dim isEmpty As Boolean = (tagihanTable.Rows.Count = 0)
                If _pnlEmptyTagihan IsNot Nothing Then _pnlEmptyTagihan.Visible = isEmpty
                dgvTagihan.Visible = Not isEmpty
            Catch ex As Exception
                AppLogger.LogError("FrmKasir.RefreshUnpaidBills", ex)
                MessageBox.Show("Daftar tagihan belum lunas tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RefreshPaymentHistory()
            Try
                _selectedHistoryPaymentId = Nothing
                btnCetakKwitansi.Enabled = False

                If dtpDari.Value.Date > dtpSampai.Value.Date Then
                    _riwayatTable = New DataTable()
                    dgvRiwayat.DataSource = _riwayatTable
                    If _pnlEmptyRiwayat IsNot Nothing Then _pnlEmptyRiwayat.Visible = True
                    dgvRiwayat.Visible = False
                    UpdateHistorySummary()
                    Return
                End If

                Dim sql As String =
                    "SELECT b.id_pembayaran, b.id_kunjungan, COALESCE(b.id_resep, 0) AS id_resep, " &
                    "strftime('%d/%m/%Y', b.tgl_bayar) AS tgl_tampil, b.tgl_bayar, " &
                    "p.no_rm, p.nama_pasien, a.poli_tujuan, " &
                    "b.biaya_jasa, b.biaya_obat, b.biaya_lab, b.biaya_inap, b.total_bayar, b.jumlah_dibayar, b.kembalian, " &
                    "b.metode_bayar, b.status_bayar, COALESCE(b.nama_petugas, '-') AS nama_petugas " &
                    "FROM tb_pembayaran b " &
                    "INNER JOIN tb_kunjungan k ON k.id_kunjungan = b.id_kunjungan " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                    "WHERE b.tgl_bayar BETWEEN @dari AND @sampai " &
                    "AND (p.nama_pasien LIKE @cari OR p.no_rm LIKE @cari)"

                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@dari", dtpDari.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@sampai", dtpSampai.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@cari", "%" & txtCariRiwayat.Text.Trim() & "%"}
                }

                If cmbFilterMetode.SelectedIndex > 0 Then
                    sql &= " AND b.metode_bayar = @metode"
                    parameters.Add("@metode", Convert.ToString(cmbFilterMetode.SelectedItem))
                End If

                sql &= " ORDER BY b.tgl_bayar DESC, b.id_pembayaran DESC;"
                _riwayatTable = Db.GetTable(sql, parameters)
                dgvRiwayat.DataSource = _riwayatTable
                Dim isRiwayatEmpty As Boolean = (_riwayatTable.Rows.Count = 0)
                If _pnlEmptyRiwayat IsNot Nothing Then _pnlEmptyRiwayat.Visible = isRiwayatEmpty
                dgvRiwayat.Visible = Not isRiwayatEmpty
                UpdateHistorySummary()
            Catch ex As Exception
                AppLogger.LogError("FrmKasir.RefreshPaymentHistory", ex)
                MessageBox.Show("Riwayat pembayaran tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdateHistorySummary()
            Dim count As Integer = If(_riwayatTable Is Nothing, 0, _riwayatTable.Rows.Count)
            Dim total As Decimal = 0D
            If _riwayatTable IsNot Nothing AndAlso _riwayatTable.Columns.Contains("total_bayar") Then
                For Each row As DataRow In _riwayatTable.Rows
                    Dim status As String = Convert.ToString(row("status_bayar"))
                    If status = "Lunas" AndAlso Not row.IsNull("total_bayar") Then
                        total += Convert.ToDecimal(row("total_bayar"), CultureInfo.InvariantCulture)
                    End If
                Next
            End If
            lblRingkasanTransaksi.Text = $"Transaksi: {count}"
            lblRingkasanTotal.Text = $"Total Pemasukan: {total.ToString("C0", _idCulture)}"
        End Sub

        Private Sub dgvTagihan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTagihan.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvTagihan.Rows(e.RowIndex)
                _selectedKunjunganId = Convert.ToInt32(row.Cells(colTagIdKunjungan.Name).Value)
                Dim rawResepId As Integer = Convert.ToInt32(row.Cells(colTagIdResep.Name).Value)
                _selectedResepId = If(rawResepId > 0, rawResepId, CType(Nothing, Integer?))
                _selectedStatusResep = Convert.ToString(row.Cells(colTagStatusResep.Name).Value)
                _selectedBiayaJasa = Convert.ToDecimal(row.Cells(colTagJasa.Name).Value, CultureInfo.InvariantCulture)
                _selectedBiayaObat = Convert.ToDecimal(row.Cells(colTagObat.Name).Value, CultureInfo.InvariantCulture)
                _selectedBiayaLab = Convert.ToDecimal(row.Cells(colTagLab.Name).Value, CultureInfo.InvariantCulture)
                _selectedLabPending = Convert.ToInt32(row.Cells(colTagLabPending.Name).Value)
                _selectedBiayaInap = Convert.ToDecimal(row.Cells(colTagInap.Name).Value, CultureInfo.InvariantCulture)
                _selectedStatusInap = Convert.ToString(row.Cells(colTagStatusInap.Name).Value)
                _selectedTotalTagihan = Convert.ToDecimal(row.Cells(colTagTotal.Name).Value, CultureInfo.InvariantCulture)

                lblInfoPasien.Text = $"Pasien: {Convert.ToString(row.Cells(colTagPasien.Name).Value)}"
                lblInfoNoRm.Text = $"No. RM: {Convert.ToString(row.Cells(colTagNoRm.Name).Value)}"
                lblInfoPoli.Text = $"Poli: {Convert.ToString(row.Cells(colTagPoli.Name).Value)}"
                lblInfoStatusResep.Text = If(String.IsNullOrEmpty(_selectedStatusInap), $"Status Resep: {_selectedStatusResep}", $"Resep: {_selectedStatusResep} · Inap: {_selectedStatusInap}")
                lblValBiayaJasa.Text = _selectedBiayaJasa.ToString("C0", _idCulture)
                lblValBiayaObat.Text = _selectedBiayaObat.ToString("C0", _idCulture)
                lblValBiayaLab.Text = _selectedBiayaLab.ToString("C0", _idCulture)
                lblValBiayaInap.Text = _selectedBiayaInap.ToString("C0", _idCulture)
                lblValTotalTagihan.Text = _selectedTotalTagihan.ToString("C0", _idCulture)

                ApplyPaymentMethodBehavior()
                btnBayarLunas.Enabled = True
            Catch ex As Exception
                AppLogger.LogError("FrmKasir.dgvTagihan_CellClick", ex)
                MessageBox.Show("Tagihan yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvTagihan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvTagihan.CellFormatting
            Theme.FormatStatusCell(dgvTagihan, colTagStatusResep.Name, e)
        End Sub

        Private Sub dgvRiwayat_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRiwayat.CellClick
            If e.RowIndex < 0 Then Return
            Try
                _selectedHistoryPaymentId = Convert.ToInt32(dgvRiwayat.Rows(e.RowIndex).Cells(colRiwIdPembayaran.Name).Value)
                btnCetakKwitansi.Enabled = True
            Catch ex As Exception
                AppLogger.LogError("FrmKasir.dgvRiwayat_CellClick", ex)
            End Try
        End Sub

        Private Sub dgvRiwayat_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRiwayat.CellFormatting
            Theme.FormatStatusCell(dgvRiwayat, colRiwStatus.Name, e)
        End Sub

        Private Sub cmbMetodeBayar_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMetodeBayar.SelectedIndexChanged
            ApplyPaymentMethodBehavior()
        End Sub

        Private Sub ApplyPaymentMethodBehavior()
            Dim metode As String = Convert.ToString(cmbMetodeBayar.SelectedItem)
            Dim isTunai As Boolean = String.Equals(metode, "Tunai", StringComparison.OrdinalIgnoreCase)

            If Not isTunai Then
                txtJumlahDibayar.ReadOnly = True
                txtJumlahDibayar.Text = _selectedTotalTagihan.ToString("N0", _idCulture)
                lblValKembalian.Text = 0D.ToString("C0", _idCulture)
                lblValKembalian.ForeColor = Theme.WarnaHijauAksi
            Else
                txtJumlahDibayar.ReadOnly = False
                If _selectedKunjunganId.HasValue Then
                    txtJumlahDibayar.Text = _selectedTotalTagihan.ToString("N0", _idCulture)
                Else
                    txtJumlahDibayar.Text = "0"
                End If
                UpdateKembalianRealtime()
            End If
        End Sub

        Private Function TryParseAmount(text As String, ByRef amount As Decimal) As Boolean
            Dim cleaned As String = If(text, String.Empty).Trim()
            If Decimal.TryParse(cleaned, NumberStyles.Number Or NumberStyles.AllowCurrencySymbol, _idCulture, amount) Then Return True
            Return Decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, amount)
        End Function

        Private Sub UpdateKembalianRealtime()
            Dim metode As String = Convert.ToString(cmbMetodeBayar.SelectedItem)
            If Not String.Equals(metode, "Tunai", StringComparison.OrdinalIgnoreCase) Then
                lblValKembalian.Text = 0D.ToString("C0", _idCulture)
                lblValKembalian.ForeColor = Theme.WarnaHijauAksi
                Return
            End If

            Dim dibayar As Decimal
            If Not TryParseAmount(txtJumlahDibayar.Text, dibayar) Then
                lblValKembalian.Text = "Nominal tidak valid"
                lblValKembalian.ForeColor = Theme.WarnaBahaya
                Return
            End If

            Dim selisih As Decimal = dibayar - _selectedTotalTagihan
            If selisih < 0D Then
                lblValKembalian.Text = $"Kurang {Math.Abs(selisih).ToString("C0", _idCulture)}"
                lblValKembalian.ForeColor = Theme.WarnaBahaya
            Else
                lblValKembalian.Text = selisih.ToString("C0", _idCulture)
                lblValKembalian.ForeColor = Theme.WarnaHijauAksi
            End If
        End Sub

        Private Sub txtJumlahDibayar_TextChanged(sender As Object, e As EventArgs) Handles txtJumlahDibayar.TextChanged
            UpdateKembalianRealtime()
        End Sub

        Private Sub btnBayarLunas_Click(sender As Object, e As EventArgs) Handles btnBayarLunas.Click
            If Not _selectedKunjunganId.HasValue Then Return

            ' Peringatan jika pasien masih berstatus Dirawat
            If String.Equals(_selectedStatusInap, "Dirawat", StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show(
                    "Pasien ini masih berstatus 'Dirawat' pada Rawat Inap. Pulangkan pasien terlebih dahulu di modul Rawat Inap sebelum melakukan pelunasan.",
                    "Pasien Masih Dirawat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
                Return
            End If

            ' Peringatan jika resep belum selesai diserahkan
            If _selectedStatusResep = "Menunggu" OrElse _selectedStatusResep = "Disiapkan" Then
                Dim confirmResep As DialogResult = MessageBox.Show(
                    $"Resep untuk kunjungan ini masih berstatus '{_selectedStatusResep}' dan belum selesai diserahkan di Apotek. Lanjutkan pelunasan?",
                    "Peringatan Status Resep",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)
                If confirmResep <> DialogResult.Yes Then Return
            End If

            ' Peringatan jika masih ada pemeriksaan lab Menunggu/Diproses
            If _selectedLabPending > 0 Then
                Dim confirmLab As DialogResult = MessageBox.Show(
                    $"Masih terdapat {_selectedLabPending} pemeriksaan laboratorium berstatus Menunggu/Diproses pada kunjungan ini. Lanjutkan pelunasan?",
                    "Peringatan Status Laboratorium",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)
                If confirmLab <> DialogResult.Yes Then Return
            End If

            Dim metode As String = Convert.ToString(cmbMetodeBayar.SelectedItem)
            Dim jumlahDibayar As Decimal
            Dim kembalian As Decimal

            If String.Equals(metode, "Tunai", StringComparison.OrdinalIgnoreCase) Then
                If Not TryParseAmount(txtJumlahDibayar.Text, jumlahDibayar) Then
                    MessageBox.Show("Jumlah dibayar harus berupa angka yang valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtJumlahDibayar.Focus()
                    Return
                End If
                If jumlahDibayar < _selectedTotalTagihan Then
                    MessageBox.Show("Jumlah dibayar tidak boleh kurang dari total tagihan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtJumlahDibayar.Focus()
                    Return
                End If
                kembalian = jumlahDibayar - _selectedTotalTagihan
            Else
                jumlahDibayar = _selectedTotalTagihan
                kembalian = 0D
            End If

            Dim newPaymentId As Integer = 0
            Try
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim alreadyPaid As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM tb_pembayaran WHERE id_kunjungan = @kunjungan AND status_bayar = 'Lunas';",
                        New Dictionary(Of String, Object) From {{"@kunjungan", _selectedKunjunganId.Value}},
                        transaction))
                    If alreadyPaid > 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Tagihan kunjungan ini sudah lunas sebelumnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ClearPaymentSelection()
                        RefreshData()
                        Return
                    End If

                    Dim resepParam As Object = If(_selectedResepId.HasValue AndAlso _selectedResepId.Value > 0 AndAlso _selectedStatusResep <> "Batal",
                        CObj(_selectedResepId.Value), DBNull.Value)

                    Db.ExecuteNonQuery(
                        "INSERT INTO tb_pembayaran (id_kunjungan, id_resep, biaya_jasa, biaya_obat, biaya_lab, biaya_inap, total_bayar, jumlah_dibayar, kembalian, metode_bayar, status_bayar, tgl_bayar, nama_petugas) " &
                        "VALUES (@kunjungan, @resep, @jasa, @obat, @lab, @inap, @total, @dibayar, @kembalian, @metode, 'Lunas', @tgl, @petugas);",
                        New Dictionary(Of String, Object) From {
                            {"@kunjungan", _selectedKunjunganId.Value},
                            {"@resep", resepParam},
                            {"@jasa", _selectedBiayaJasa},
                            {"@obat", _selectedBiayaObat},
                            {"@lab", _selectedBiayaLab},
                            {"@inap", _selectedBiayaInap},
                            {"@total", _selectedTotalTagihan},
                            {"@dibayar", jumlahDibayar},
                            {"@kembalian", kembalian},
                            {"@metode", metode},
                            {"@tgl", Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                            {"@petugas", SessionInfo.NamaPetugas}
                        }, transaction)

                    newPaymentId = Convert.ToInt32(Db.ExecuteScalar("SELECT last_insert_rowid();", Nothing, transaction))
                    transaction.Commit()
                End Using

                ClearPaymentSelection()
                RefreshData()
                AppEvents.RaiseDataChanged()

                If MessageBox.Show("Pembayaran berhasil disimpan (LUNAS). Cetak kwitansi PDF sekarang?", "Pembayaran Berhasil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    PrintReceiptPdf(newPaymentId)
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmKasir.btnBayarLunas_Click", ex)
                MessageBox.Show("Pembayaran tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub PrintReceiptPdf(idPembayaran As Integer)
            Try
                Dim headerTable As DataTable = Db.GetTable(
                    "SELECT b.id_pembayaran, b.id_kunjungan, b.id_resep, b.biaya_jasa, b.biaya_obat, b.biaya_lab, b.biaya_inap, b.total_bayar, b.jumlah_dibayar, b.kembalian, b.metode_bayar, b.tgl_bayar, COALESCE(b.nama_petugas, '-') AS nama_petugas, " &
                    "p.nama_pasien, p.no_rm, a.poli_tujuan " &
                    "FROM tb_pembayaran b " &
                    "INNER JOIN tb_kunjungan k ON k.id_kunjungan = b.id_kunjungan " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                    "WHERE b.id_pembayaran = @id LIMIT 1;",
                    New Dictionary(Of String, Object) From {{"@id", idPembayaran}})

                If headerTable.Rows.Count = 0 Then Return
                Dim row As DataRow = headerTable.Rows(0)

                Dim detailObat As DataTable = Nothing
                If Not row.IsNull("id_resep") Then
                    Dim idResep As Integer = Convert.ToInt32(row("id_resep"))
                    detailObat = Db.GetTable(
                        "SELECT o.nama_obat, d.jumlah, d.harga_satuan, d.subtotal " &
                        "FROM tb_resep_detail d INNER JOIN tb_obat o ON o.id_obat = d.id_obat " &
                        "WHERE d.id_resep = @resep ORDER BY d.id_detail;",
                        New Dictionary(Of String, Object) From {{"@resep", idResep}})
                End If

                Dim idKunjungan As Integer = Convert.ToInt32(row("id_kunjungan"))
                Dim detailLab As DataTable = Db.GetTable(
                    "SELECT j.nama_pemeriksaan, o.status_lab, o.tarif_saat_order " &
                    "FROM tb_order_lab o INNER JOIN tb_jenis_lab j ON j.id_jenis_lab = o.id_jenis_lab " &
                    "WHERE o.id_kunjungan = @kunjungan AND o.status_lab <> 'Batal' ORDER BY o.id_order_lab;",
                    New Dictionary(Of String, Object) From {{"@kunjungan", idKunjungan}})

                Dim infoInap As String = String.Empty
                Dim inapRows As DataTable = Db.GetTable(
                    "SELECT km.nama_kamar, km.kelas, MAX(1, CAST(julianday(ri.tgl_keluar) - julianday(ri.tgl_masuk) AS INTEGER)) AS lama_inap " &
                    "FROM tb_rawat_inap ri INNER JOIN tb_kamar km ON km.id_kamar = ri.id_kamar " &
                    "WHERE ri.id_kunjungan = @kunjungan AND ri.status_inap = 'Pulang' LIMIT 1;",
                    New Dictionary(Of String, Object) From {{"@kunjungan", idKunjungan}})
                If inapRows.Rows.Count > 0 Then
                    Dim rInap As DataRow = inapRows.Rows(0)
                    infoInap = $"{Convert.ToString(rInap("nama_kamar"))} · {Convert.ToString(rInap("kelas"))} · {Convert.ToInt32(rInap("lama_inap"))} hari"
                End If

                dlgSimpanKwitansi.FileName = $"kwitansi_{idPembayaran}.pdf"
                If dlgSimpanKwitansi.ShowDialog() <> DialogResult.OK Then Return

                Dim tglBayar As DateTime = Date.Today
                Date.TryParseExact(Convert.ToString(row("tgl_bayar")), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, tglBayar)

                Exporter.BuatPdfKwitansi(
                    dlgSimpanKwitansi.FileName,
                    idPembayaran,
                    tglBayar,
                    Convert.ToString(row("nama_pasien")),
                    Convert.ToString(row("no_rm")),
                    Convert.ToString(row("poli_tujuan")),
                    Convert.ToDecimal(row("biaya_jasa"), CultureInfo.InvariantCulture),
                    Convert.ToDecimal(row("biaya_obat"), CultureInfo.InvariantCulture),
                    Convert.ToDecimal(row("total_bayar"), CultureInfo.InvariantCulture),
                    Convert.ToString(row("metode_bayar")),
                    Convert.ToDecimal(row("jumlah_dibayar"), CultureInfo.InvariantCulture),
                    Convert.ToDecimal(row("kembalian"), CultureInfo.InvariantCulture),
                    Convert.ToString(row("nama_petugas")),
                    detailObat,
                    Convert.ToDecimal(row("biaya_lab"), CultureInfo.InvariantCulture),
                    detailLab,
                    Convert.ToDecimal(row("biaya_inap"), CultureInfo.InvariantCulture),
                    infoInap)

                If MessageBox.Show("Kwitansi PDF berhasil disimpan. Buka sekarang?", "Kwitansi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo(dlgSimpanKwitansi.FileName) With {.UseShellExecute = True})
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmKasir.PrintReceiptPdf", ex)
                MessageBox.Show("Kwitansi PDF tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnCetakKwitansi_Click(sender As Object, e As EventArgs) Handles btnCetakKwitansi.Click
            If Not _selectedHistoryPaymentId.HasValue Then Return
            PrintReceiptPdf(_selectedHistoryPaymentId.Value)
        End Sub

        Private Sub btnEksporCsv_Click(sender As Object, e As EventArgs) Handles btnEksporCsv.Click
            If _riwayatTable Is Nothing OrElse _riwayatTable.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada data riwayat pembayaran untuk diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            dlgSimpanCsv.FileName = "pembayaran_" & Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".csv"
            If dlgSimpanCsv.ShowDialog() <> DialogResult.OK Then Return

            Try
                Dim exportTable As DataTable = _riwayatTable.Copy()
                For Each colName As String In New String() {"id_kunjungan", "id_resep", "tgl_bayar"}
                    If exportTable.Columns.Contains(colName) Then exportTable.Columns.Remove(colName)
                Next
                Exporter.ExportCsv(exportTable, dlgSimpanCsv.FileName)
                MessageBox.Show("Riwayat pembayaran CSV berhasil diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmKasir.btnEksporCsv_Click", ex)
                MessageBox.Show("File CSV tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtCariTagihan_TextChanged(sender As Object, e As EventArgs) Handles txtCariTagihan.TextChanged
            RefreshUnpaidBills()
        End Sub

        Private Sub btnTerapkanFilter_Click(sender As Object, e As EventArgs) Handles btnTerapkanFilter.Click
            RefreshPaymentHistory()
        End Sub

        Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
            cmbFilterMetode.SelectedIndex = 0
            txtCariRiwayat.Clear()
            RefreshPaymentHistory()
        End Sub

        Private Sub btnBatalPilih_Click(sender As Object, e As EventArgs) Handles btnBatalPilih.Click
            ClearPaymentSelection()
        End Sub

        Private Sub ClearPaymentSelection()
            _selectedKunjunganId = Nothing
            _selectedResepId = Nothing
            _selectedStatusResep = String.Empty
            _selectedBiayaJasa = 0D
            _selectedBiayaObat = 0D
            _selectedBiayaLab = 0D
            _selectedLabPending = 0
            _selectedBiayaInap = 0D
            _selectedStatusInap = String.Empty
            _selectedTotalTagihan = 0D

            lblInfoPasien.Text = "Pasien: Pilih tagihan di daftar"
            lblInfoNoRm.Text = "No. RM: -"
            lblInfoPoli.Text = "Poli: -"
            lblInfoStatusResep.Text = "Status Resep: -"
            lblValBiayaJasa.Text = "Rp0"
            lblValBiayaObat.Text = "Rp0"
            lblValBiayaLab.Text = "Rp0"
            lblValBiayaInap.Text = "Rp0"
            lblValTotalTagihan.Text = "Rp0"
            If cmbMetodeBayar.Items.Count > 0 Then cmbMetodeBayar.SelectedIndex = 0
            txtJumlahDibayar.ReadOnly = False
            txtJumlahDibayar.Text = "0"
            lblValKembalian.Text = "Rp0"
            lblValKembalian.ForeColor = Theme.WarnaHijauAksi
            btnBayarLunas.Enabled = False
        End Sub
    End Class
End Namespace
