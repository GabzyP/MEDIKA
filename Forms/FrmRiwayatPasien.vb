Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmRiwayatPasien
        Private ReadOnly _idPasien As Integer
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Public Sub New(idPasien As Integer)
            InitializeComponent()
            _idPasien = idPasien
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon

            BackColor = Theme.WarnaLatar
            tlpRoot.BackColor = Theme.WarnaLatar
            tlpFooter.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlIdentitas)
            pnlIdentitas.AccentColor = Theme.WarnaAksenBiru
            Theme.StyleCard(pnlTabs)
            Theme.StyleGrid(dgvKunjungan)
            Theme.StyleGrid(dgvResep)
            Theme.StyleGrid(dgvLab)
            Theme.StyleGrid(dgvRawatInap)

            tpKunjungan.BackColor = Theme.WarnaPermukaan
            tpResep.BackColor = Theme.WarnaPermukaan
            tpLab.BackColor = Theme.WarnaPermukaan
            tpRawatInap.BackColor = Theme.WarnaPermukaan

            lblNamaPasien.Font = Theme.FontJudul
            lblNamaPasien.ForeColor = Theme.WarnaUtama
            For Each lbl As Label In New Label() {lblNoRm, lblNik, lblUsia, lblJenisKelamin, lblNoHp}
                lbl.Font = Theme.FontBiasa
                lbl.ForeColor = Theme.WarnaTeks
            Next

            lblRingkasan.Font = Theme.FontBiasaBold
            lblRingkasan.ForeColor = Theme.WarnaUtama
            Theme.StyleSecondaryButton(btnTutup)
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmRiwayatPasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            dgvKunjungan.Columns(colKunjBiaya.Name).DefaultCellStyle.Format = "C0"
            dgvKunjungan.Columns(colKunjBiaya.Name).DefaultCellStyle.FormatProvider = _idCulture
            dgvResep.Columns(colResTotal.Name).DefaultCellStyle.Format = "C0"
            dgvResep.Columns(colResTotal.Name).DefaultCellStyle.FormatProvider = _idCulture
            dgvLab.Columns(colLabTarif.Name).DefaultCellStyle.Format = "C0"
            dgvLab.Columns(colLabTarif.Name).DefaultCellStyle.FormatProvider = _idCulture
            dgvRawatInap.Columns(colInapTotal.Name).DefaultCellStyle.Format = "C0"
            dgvRawatInap.Columns(colInapTotal.Name).DefaultCellStyle.FormatProvider = _idCulture

            LoadPatientHeader()
            LoadMedicalHistory()
        End Sub

        Private Sub LoadPatientHeader()
            Try
                Dim table As DataTable = Db.GetTable(
                    "SELECT no_rm, nik, nama_pasien, tgl_lahir, jenis_kelamin, COALESCE(no_hp, '-') AS no_hp FROM tb_pasien WHERE id_pasien = @id LIMIT 1;",
                    New Dictionary(Of String, Object) From {{"@id", _idPasien}})
                If table.Rows.Count = 0 Then Return

                Dim row As DataRow = table.Rows(0)
                Dim nama As String = Convert.ToString(row("nama_pasien"))
                Dim noRm As String = Convert.ToString(row("no_rm"))
                Dim nik As String = Convert.ToString(row("nik"))
                Dim jk As String = Convert.ToString(row("jenis_kelamin"))
                Dim noHp As String = Convert.ToString(row("no_hp"))
                If String.IsNullOrWhiteSpace(noHp) Then noHp = "-"

                Dim usiaText As String = "-"
                Dim tglLahir As Date
                If Date.TryParseExact(Convert.ToString(row("tgl_lahir")), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, tglLahir) Then
                    Dim usia As Integer = Date.Today.Year - tglLahir.Year
                    If tglLahir.Date > Date.Today.AddYears(-usia) Then usia -= 1
                    usiaText = $"{Math.Max(0, usia)} tahun ({tglLahir.ToString("dd MMM yyyy", _idCulture)})"
                End If

                Text = $"Medika — Riwayat Rekam Medis: {nama}"
                lblNamaPasien.Text = nama
                lblNoRm.Text = $"No. RM: {noRm}"
                lblNik.Text = $"NIK: {nik}"
                lblUsia.Text = $"Usia: {usiaText}"
                lblJenisKelamin.Text = $"Jenis Kelamin: {jk}"
                lblNoHp.Text = $"No. HP: {noHp}"
            Catch ex As Exception
                AppLogger.LogError("FrmRiwayatPasien.LoadPatientHeader", ex)
                MessageBox.Show("Identitas pasien tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadMedicalHistory()
            Try
                Dim kunjunganTable As DataTable = Db.GetTable(
                    "SELECT strftime('%d/%m/%Y', k.tgl_kunjungan) AS tgl_tampil, " &
                    "a.poli_tujuan, COALESCE(d.nama_dokter, '-') AS nama_dokter, " &
                    "k.keluhan, k.diagnosa, COALESCE(k.tindakan, '-') AS tindakan, k.biaya " &
                    "FROM tb_kunjungan k " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "LEFT JOIN tb_dokter d ON d.id_dokter = a.id_dokter " &
                    "WHERE k.id_pasien = @id " &
                    "ORDER BY k.tgl_kunjungan DESC, k.id_kunjungan DESC;",
                    New Dictionary(Of String, Object) From {{"@id", _idPasien}})
                dgvKunjungan.DataSource = kunjunganTable

                Dim resepTable As DataTable = Db.GetTable(
                    "SELECT strftime('%d/%m/%Y', r.tgl_resep) AS tgl_tampil, " &
                    "'#' || r.id_resep AS no_resep, r.status_resep, " &
                    "COALESCE(GROUP_CONCAT(o.nama_obat || ' x' || rd.jumlah, ', '), '-') AS daftar_obat, " &
                    "r.total_harga " &
                    "FROM tb_resep r " &
                    "INNER JOIN tb_kunjungan k ON k.id_kunjungan = r.id_kunjungan " &
                    "LEFT JOIN tb_resep_detail rd ON rd.id_resep = r.id_resep " &
                    "LEFT JOIN tb_obat o ON o.id_obat = rd.id_obat " &
                    "WHERE k.id_pasien = @id " &
                    "GROUP BY r.id_resep, r.tgl_resep, r.status_resep, r.total_harga " &
                    "ORDER BY r.tgl_resep DESC, r.id_resep DESC;",
                    New Dictionary(Of String, Object) From {{"@id", _idPasien}})
                dgvResep.DataSource = resepTable

                Dim labTable As DataTable = Db.GetTable(
                    "SELECT strftime('%d/%m/%Y', o.tgl_order) AS tgl_tampil, j.kode_lab, j.nama_pemeriksaan, " &
                    "o.status_lab, COALESCE(o.hasil_nilai, '-') AS hasil_nilai, " &
                    "COALESCE(j.nilai_rujukan, '-') AS nilai_rujukan, COALESCE(j.satuan, '-') AS satuan, " &
                    "COALESCE(o.keterangan_hasil, '-') AS keterangan_hasil, o.tarif_saat_order " &
                    "FROM tb_order_lab o " &
                    "INNER JOIN tb_kunjungan k ON k.id_kunjungan = o.id_kunjungan " &
                    "INNER JOIN tb_jenis_lab j ON j.id_jenis_lab = o.id_jenis_lab " &
                    "WHERE k.id_pasien = @id " &
                    "ORDER BY o.tgl_order DESC, o.id_order_lab DESC;",
                    New Dictionary(Of String, Object) From {{"@id", _idPasien}})
                dgvLab.DataSource = labTable

                Dim inapTable As DataTable = Db.GetTable(
                    "SELECT strftime('%d/%m/%Y', ri.tgl_masuk) AS tgl_masuk_tampil, " &
                    "COALESCE(strftime('%d/%m/%Y', ri.tgl_keluar), '-') AS tgl_keluar_tampil, " &
                    "km.kode_kamar || ' - ' || km.nama_kamar AS nama_kamar, km.kelas, " &
                    "CASE WHEN ri.tgl_keluar IS NOT NULL THEN MAX(1, CAST(julianday(ri.tgl_keluar) - julianday(ri.tgl_masuk) AS INTEGER)) " &
                    "     WHEN ri.status_inap = 'Dirawat' THEN MAX(1, CAST(julianday('now','localtime') - julianday(ri.tgl_masuk) AS INTEGER)) " &
                    "     ELSE 0 END AS lama_inap, " &
                    "ri.diagnosa_masuk, ri.status_inap, ri.total_biaya_inap " &
                    "FROM tb_rawat_inap ri " &
                    "INNER JOIN tb_kamar km ON km.id_kamar = ri.id_kamar " &
                    "WHERE ri.id_pasien = @id " &
                    "ORDER BY ri.tgl_masuk DESC, ri.id_rawat_inap DESC;",
                    New Dictionary(Of String, Object) From {{"@id", _idPasien}})
                dgvRawatInap.DataSource = inapTable

                lblRingkasan.Text = $"Kunjungan: {kunjunganTable.Rows.Count}  ·  Resep Obat: {resepTable.Rows.Count}  ·  Lab: {labTable.Rows.Count}  ·  Rawat Inap: {inapTable.Rows.Count}"
            Catch ex As Exception
                AppLogger.LogError("FrmRiwayatPasien.LoadMedicalHistory", ex)
                MessageBox.Show("Riwayat rekam medis pasien tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvResep_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvResep.CellFormatting
            Theme.FormatStatusCell(dgvResep, colResStatus.Name, e)
        End Sub

        Private Sub dgvLab_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvLab.CellFormatting
            Theme.FormatStatusCell(dgvLab, colLabStatus.Name, e)
        End Sub

        Private Sub dgvRawatInap_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRawatInap.CellFormatting
            Theme.FormatStatusCell(dgvRawatInap, colInapStatus.Name, e)
        End Sub

        Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
            Close()
        End Sub
    End Class
End Namespace
