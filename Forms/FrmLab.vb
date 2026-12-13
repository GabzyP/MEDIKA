Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports System.Data
Imports System.Diagnostics
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmLab
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private _selectedOrderId As Integer?
        Private _selectedKunjunganId As Integer?
        Private _selectedStatus As String = String.Empty
        Private _pnlEmptyLab As EmptyStatePanel

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKiri.BackColor = Theme.WarnaLatar
            tlpFilter.BackColor = Theme.WarnaPermukaan
            tlpFilterInputs.BackColor = Theme.WarnaPermukaan
            flpFilterAksi.BackColor = Theme.WarnaPermukaan

            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlGrid)
            Theme.StyleCard(pnlDetail)
            Theme.StyleGrid(dgvOrderLab)

            lblJudulDetail.Font = Theme.FontSubJudul
            lblJudulDetail.ForeColor = Theme.WarnaUtama
            lblInfoPasien.Font = Theme.FontBiasaBold
            lblInfoPasien.ForeColor = Theme.WarnaTeks
            lblInfoPemeriksaan.Font = Theme.FontBiasaBold
            lblInfoPemeriksaan.ForeColor = Theme.WarnaUtama

            For Each lbl As Label In New Label() {lblInfoOrder, lblInfoRujukan, lblInfoTarif}
                lbl.Font = Theme.FontKecil
                lbl.ForeColor = Theme.WarnaTeksRedup
            Next
            For Each lbl As Label In New Label() {lblDari, lblSampai, lblFilterStatus, lblCari, lblHasilNilai, lblKeteranganHasil}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next

            Theme.StyleAccentButton(btnTerapkan)
            Theme.StyleSecondaryButton(btnReset)
            Theme.StyleSecondaryButton(btnMasterJenisLab)
            btnMasterJenisLab.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Laboratorium, Theme.WarnaUtama, 15)
            btnMasterJenisLab.ImageOffset = New Point(-4, 0)

            Theme.StyleAccentButton(btnProses)
            Theme.StyleSuccessButton(btnSelesaikan)
            Theme.StyleDangerButton(btnBatal)
            Theme.StyleSecondaryButton(btnCetakPdf)
            btnCetakPdf.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Cetak, Theme.WarnaUtama, 16)
            btnCetakPdf.ImageOffset = New Point(-4, 0)

            _pnlEmptyLab = New EmptyStatePanel("empty_lab.png", IconHelper.AppIcon.Laboratorium, "Belum ada order laboratorium untuk filter yang dipilih.")
            pnlGrid.Controls.Add(_pnlEmptyLab)
            _pnlEmptyLab.BringToFront()

            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmLab_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            If _pnlEmptyLab IsNot Nothing Then _pnlEmptyLab.ReleaseImage()
        End Sub

        Private Sub FrmLab_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterStatus.SelectedIndex = 0
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
            dgvOrderLab.Columns(colTarif.Name).DefaultCellStyle.Format = "C0"
            dgvOrderLab.Columns(colTarif.Name).DefaultCellStyle.FormatProvider = _idCulture

            ApplyRoleAccess()
            ClearSelectionState()
            RefreshData()
        End Sub

        Private Sub ApplyRoleAccess()
            Dim isAdmin As Boolean = SessionInfo.BolehAkses("MasterJenisLab")
            btnMasterJenisLab.Visible = isAdmin
            btnMasterJenisLab.Enabled = isAdmin
        End Sub

        Public Sub RefreshData()
            ApplyRoleAccess()
            Try
                If dtpDari.Value.Date > dtpSampai.Value.Date Then
                    dgvOrderLab.DataSource = New DataTable()
                    If _pnlEmptyLab IsNot Nothing Then _pnlEmptyLab.Visible = True
                    dgvOrderLab.Visible = False
                    ClearSelectionState()
                    Return
                End If

                Dim sql As String =
                    "SELECT o.id_order_lab, o.id_kunjungan, strftime('%d/%m/%Y', o.tgl_order) AS tgl_tampil, " &
                    "a.no_antrean, p.no_rm, p.nama_pasien, a.poli_tujuan, j.nama_pemeriksaan, " &
                    "o.status_lab, COALESCE(o.hasil_nilai, '') AS hasil_nilai, " &
                    "COALESCE(j.nilai_rujukan, '-') AS nilai_rujukan, COALESCE(j.satuan, '-') AS satuan, " &
                    "COALESCE(o.keterangan_hasil, '') AS keterangan_hasil, o.tarif_saat_order " &
                    "FROM tb_order_lab o " &
                    "INNER JOIN tb_kunjungan k ON k.id_kunjungan = o.id_kunjungan " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                    "INNER JOIN tb_jenis_lab j ON j.id_jenis_lab = o.id_jenis_lab " &
                    "WHERE o.tgl_order BETWEEN @dari AND @sampai " &
                    "AND (p.nama_pasien LIKE @cari OR p.no_rm LIKE @cari OR j.nama_pemeriksaan LIKE @cari)"

                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@dari", dtpDari.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@sampai", dtpSampai.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@cari", "%" & txtCari.Text.Trim() & "%"}
                }

                If cmbFilterStatus.SelectedIndex > 0 Then
                    sql &= " AND o.status_lab = @status"
                    parameters.Add("@status", Convert.ToString(cmbFilterStatus.SelectedItem))
                End If

                sql &= " ORDER BY o.tgl_order DESC, o.id_order_lab DESC;"
                Dim labTable As DataTable = Db.GetTable(sql, parameters)
                dgvOrderLab.DataSource = labTable
                Dim isEmpty As Boolean = (labTable.Rows.Count = 0)
                If _pnlEmptyLab IsNot Nothing Then _pnlEmptyLab.Visible = isEmpty
                dgvOrderLab.Visible = Not isEmpty
            Catch ex As Exception
                AppLogger.LogError("FrmLab.RefreshData", ex)
                MessageBox.Show("Daftar order laboratorium tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvOrderLab_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOrderLab.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvOrderLab.Rows(e.RowIndex)
                _selectedOrderId = Convert.ToInt32(row.Cells(colIdOrder.Name).Value)
                _selectedKunjunganId = Convert.ToInt32(row.Cells(colIdKunjungan.Name).Value)
                _selectedStatus = Convert.ToString(row.Cells(colStatus.Name).Value)

                Dim pasien As String = Convert.ToString(row.Cells(colPasien.Name).Value)
                Dim noRm As String = Convert.ToString(row.Cells(colNoRm.Name).Value)
                Dim pemeriksaan As String = Convert.ToString(row.Cells(colPemeriksaan.Name).Value)
                Dim rujukan As String = Convert.ToString(row.Cells(colRujukan.Name).Value)
                Dim satuan As String = Convert.ToString(row.Cells(colSatuan.Name).Value)
                Dim tarif As Decimal = Convert.ToDecimal(row.Cells(colTarif.Name).Value, CultureInfo.InvariantCulture)

                lblInfoOrder.Text = $"Order #{_selectedOrderId.Value}  ·  Status: {_selectedStatus}"
                lblInfoPasien.Text = $"Pasien: {pasien} ({noRm})"
                lblInfoPemeriksaan.Text = $"Pemeriksaan: {pemeriksaan}"
                lblInfoRujukan.Text = $"Nilai Rujukan: {rujukan} ({satuan})"
                lblInfoTarif.Text = $"Tarif: {tarif.ToString("C0", _idCulture)}"

                txtHasilNilai.Text = Convert.ToString(row.Cells(colHasil.Name).Value)
                txtKeteranganHasil.Text = Convert.ToString(row.Cells(colKeterangan.Name).Value)

                Dim canEditInput As Boolean = _selectedStatus = "Diproses"
                txtHasilNilai.ReadOnly = Not canEditInput
                txtKeteranganHasil.ReadOnly = Not canEditInput

                btnProses.Enabled = _selectedStatus = "Menunggu"
                btnSelesaikan.Enabled = _selectedStatus = "Diproses"
                btnBatal.Enabled = _selectedStatus = "Menunggu" OrElse _selectedStatus = "Diproses"
                btnCetakPdf.Enabled = _selectedStatus <> "Batal"
            Catch ex As Exception
                AppLogger.LogError("FrmLab.dgvOrderLab_CellClick", ex)
                MessageBox.Show("Detail order laboratorium tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvOrderLab_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvOrderLab.CellFormatting
            Theme.FormatStatusCell(dgvOrderLab, colStatus.Name, e)
        End Sub

        Private Sub btnProses_Click(sender As Object, e As EventArgs) Handles btnProses.Click
            If Not _selectedOrderId.HasValue OrElse _selectedStatus <> "Menunggu" Then Return
            Try
                Db.ExecuteNonQuery(
                    "UPDATE tb_order_lab SET status_lab = 'Diproses', nama_petugas = @petugas WHERE id_order_lab = @id AND status_lab = 'Menunggu';",
                    New Dictionary(Of String, Object) From {{"@petugas", SessionInfo.NamaPetugas}, {"@id", _selectedOrderId.Value}})
                ClearSelectionState()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmLab.btnProses_Click", ex)
                MessageBox.Show("Status order laboratorium tidak dapat diubah ke Diproses.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnSelesaikan_Click(sender As Object, e As EventArgs) Handles btnSelesaikan.Click
            If Not _selectedOrderId.HasValue OrElse _selectedStatus <> "Diproses" Then Return
            If String.IsNullOrWhiteSpace(txtHasilNilai.Text) Then
                MessageBox.Show("Hasil nilai pemeriksaan wajib diisi sebelum menyelesaikan order laboratorium.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtHasilNilai.Focus()
                Return
            End If

            Try
                Db.ExecuteNonQuery(
                    "UPDATE tb_order_lab SET status_lab = 'Selesai', hasil_nilai = @hasil, keterangan_hasil = @ket, nama_petugas = @petugas " &
                    "WHERE id_order_lab = @id AND status_lab = 'Diproses';",
                    New Dictionary(Of String, Object) From {
                        {"@hasil", txtHasilNilai.Text.Trim()},
                        {"@ket", txtKeteranganHasil.Text.Trim()},
                        {"@petugas", SessionInfo.NamaPetugas},
                        {"@id", _selectedOrderId.Value}
                    })
                ClearSelectionState()
                RefreshData()
                AppEvents.RaiseDataChanged()
                MessageBox.Show("Hasil pemeriksaan laboratorium berhasil disimpan (Selesai).", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmLab.btnSelesaikan_Click", ex)
                MessageBox.Show("Hasil pemeriksaan laboratorium tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
            If Not _selectedOrderId.HasValue Then Return
            If _selectedStatus <> "Menunggu" AndAlso _selectedStatus <> "Diproses" Then Return
            If MessageBox.Show("Batalkan order pemeriksaan laboratorium yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

            Try
                Db.ExecuteNonQuery(
                    "UPDATE tb_order_lab SET status_lab = 'Batal', nama_petugas = @petugas WHERE id_order_lab = @id AND status_lab IN ('Menunggu','Diproses');",
                    New Dictionary(Of String, Object) From {{"@petugas", SessionInfo.NamaPetugas}, {"@id", _selectedOrderId.Value}})
                ClearSelectionState()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmLab.btnBatal_Click", ex)
                MessageBox.Show("Order laboratorium tidak dapat dibatalkan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnCetakPdf_Click(sender As Object, e As EventArgs) Handles btnCetakPdf.Click
            If Not _selectedKunjunganId.HasValue Then Return
            Try
                Dim visitInfo As DataTable = Db.GetTable(
                    "SELECT p.nama_pasien, p.no_rm, p.nik, p.jenis_kelamin, a.poli_tujuan, k.tgl_kunjungan " &
                    "FROM tb_kunjungan k " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                    "WHERE k.id_kunjungan = @id LIMIT 1;",
                    New Dictionary(Of String, Object) From {{"@id", _selectedKunjunganId.Value}})
                If visitInfo.Rows.Count = 0 Then Return

                Dim hasilTable As DataTable = Db.GetTable(
                    "SELECT j.nama_pemeriksaan, o.hasil_nilai, j.nilai_rujukan, j.satuan, o.status_lab, o.keterangan_hasil, o.nama_petugas " &
                    "FROM tb_order_lab o INNER JOIN tb_jenis_lab j ON j.id_jenis_lab = o.id_jenis_lab " &
                    "WHERE o.id_kunjungan = @id AND o.status_lab <> 'Batal' " &
                    "ORDER BY o.id_order_lab ASC;",
                    New Dictionary(Of String, Object) From {{"@id", _selectedKunjunganId.Value}})

                If hasilTable.Rows.Count = 0 Then
                    MessageBox.Show("Tidak ada pemeriksaan laboratorium aktif untuk dicetak pada kunjungan ini.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim v As DataRow = visitInfo.Rows(0)
                dlgSimpanPdf.FileName = $"hasil_lab_{Convert.ToString(v("no_rm")).Replace("-", "_")}_{Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.pdf"
                If dlgSimpanPdf.ShowDialog(Me) <> DialogResult.OK Then Return

                Dim tglKunjungan As DateTime = Date.Today
                Date.TryParseExact(Convert.ToString(v("tgl_kunjungan")), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, tglKunjungan)

                Exporter.BuatPdfHasilLab(
                    dlgSimpanPdf.FileName,
                    Convert.ToString(v("nama_pasien")),
                    Convert.ToString(v("no_rm")),
                    Convert.ToString(v("nik")),
                    Convert.ToString(v("jenis_kelamin")),
                    Convert.ToString(v("poli_tujuan")),
                    tglKunjungan,
                    SessionInfo.NamaPetugas,
                    hasilTable)

                If MessageBox.Show("Laporan hasil laboratorium PDF berhasil disimpan. Buka sekarang?", "Hasil Laboratorium", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo(dlgSimpanPdf.FileName) With {.UseShellExecute = True})
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmLab.btnCetakPdf_Click", ex)
                MessageBox.Show("Laporan hasil laboratorium PDF tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnMasterJenisLab_Click(sender As Object, e As EventArgs) Handles btnMasterJenisLab.Click
            If Not SessionInfo.BolehAkses("MasterJenisLab") Then Return
            Using dlg As New FrmMasterJenisLab()
                dlg.ShowDialog(Me)
            End Using
            RefreshData()
        End Sub

        Private Sub btnTerapkan_Click(sender As Object, e As EventArgs) Handles btnTerapkan.Click
            ClearSelectionState()
            RefreshData()
        End Sub

        Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
            cmbFilterStatus.SelectedIndex = 0
            txtCari.Clear()
            ClearSelectionState()
            RefreshData()
        End Sub

        Private Sub ClearSelectionState()
            _selectedOrderId = Nothing
            _selectedKunjunganId = Nothing
            _selectedStatus = String.Empty
            lblInfoOrder.Text = "Pilih order lab pada tabel."
            lblInfoPasien.Text = "Pasien: -"
            lblInfoPemeriksaan.Text = "Pemeriksaan: -"
            lblInfoRujukan.Text = "Nilai Rujukan: -"
            lblInfoTarif.Text = "Tarif: Rp0"
            txtHasilNilai.Clear()
            txtKeteranganHasil.Clear()
            txtHasilNilai.ReadOnly = True
            txtKeteranganHasil.ReadOnly = True
            btnProses.Enabled = False
            btnSelesaikan.Enabled = False
            btnBatal.Enabled = False
            btnCetakPdf.Enabled = False
        End Sub

        Private Sub lblKeteranganHasil_Click(sender As Object, e As EventArgs) Handles lblKeteranganHasil.Click

        End Sub
    End Class
End Namespace
