Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmRawatInap
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private _kunjunganTable As DataTable
        Private _selectedInapId As Integer?
        Private _selectedStatus As String = String.Empty
        Private _selectedTglMasuk As Date
        Private _selectedTarifHarian As Decimal
        Private _pnlEmptyKamar As EmptyStatePanel
        Private _pnlEmptyRawatInap As EmptyStatePanel

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKiri.BackColor = Theme.WarnaLatar
            tlpKamar.BackColor = Theme.WarnaPermukaan
            tlpKamarHeader.BackColor = Theme.WarnaPermukaan
            flpKamar.BackColor = Theme.WarnaPermukaan
            Theme.EnableDoubleBuffering(flpKamar)
            tlpFilter.BackColor = Theme.WarnaPermukaan

            Theme.StyleCard(pnlKamar)
            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlGrid)
            Theme.StyleCard(pnlEditor)
            Theme.StyleGrid(dgvRawatInap)

            pnlCheckout.FillColor = Theme.WarnaPanelLembut
            pnlCheckout.BorderColor = Theme.WarnaGaris
            pnlCheckout.BorderThickness = 1
            pnlCheckout.CornerRadius = Theme.RadiusSedang

            lblJudulKamar.Font = Theme.FontSubJudul
            lblJudulKamar.ForeColor = Theme.WarnaUtama
            lblJudulAdmisi.Font = Theme.FontSubJudul
            lblJudulAdmisi.ForeColor = Theme.WarnaUtama
            lblJudulCheckout.Font = Theme.FontSubJudul
            lblJudulCheckout.ForeColor = Theme.WarnaUtama
            lblCheckoutInfo.Font = Theme.FontKecil
            lblCheckoutInfo.ForeColor = Theme.WarnaTeks
            lblEstimasiBiaya.Font = Theme.FontBiasaBold
            lblEstimasiBiaya.ForeColor = Theme.WarnaHijauAksi

            For Each lbl As Label In New Label() {lblFilterStatus, lblCari, lblKunjungan, lblPasienInfo, lblKamarPilih, lblTglMasuk, lblDiagnosa, lblCatatan, lblTglKeluar}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next

            Theme.StyleSecondaryButton(btnMasterKamar)
            btnMasterKamar.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.RawatInap, Theme.WarnaUtama, 15)
            btnMasterKamar.ImageOffset = New Point(-4, 0)

            Theme.StylePrimaryButton(btnCheckIn)
            btnCheckIn.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.RawatInap, Color.White, 16)
            btnCheckIn.ImageOffset = New Point(-4, 0)

            Theme.StyleSuccessButton(btnPulang)
            Theme.StyleDangerButton(btnBatalInap)
            Theme.StyleSecondaryButton(btnBersihkan)

            _pnlEmptyKamar = New EmptyStatePanel("empty_kamar.png", IconHelper.AppIcon.RawatInap, "Belum ada kamar rawat inap yang aktif.", 110, 82)
            Dim kamarPos As TableLayoutPanelCellPosition = tlpKamar.GetPositionFromControl(flpKamar)
            tlpKamar.Controls.Remove(flpKamar)
            Dim kamarHost As New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Theme.WarnaPermukaan,
                .Margin = New Padding(0)
            }
            flpKamar.Dock = DockStyle.Fill
            kamarHost.Controls.Add(flpKamar)
            kamarHost.Controls.Add(_pnlEmptyKamar)
            _pnlEmptyKamar.BringToFront()
            tlpKamar.Controls.Add(kamarHost, kamarPos.Column, kamarPos.Row)

            _pnlEmptyRawatInap = New EmptyStatePanel("empty_kamar.png", IconHelper.AppIcon.RawatInap, "Belum ada data rawat inap untuk filter yang dipilih.")
            pnlGrid.Controls.Add(_pnlEmptyRawatInap)
            _pnlEmptyRawatInap.BringToFront()

            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmRawatInap_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            If _pnlEmptyKamar IsNot Nothing Then _pnlEmptyKamar.ReleaseImage()
            If _pnlEmptyRawatInap IsNot Nothing Then _pnlEmptyRawatInap.ReleaseImage()
        End Sub

        Private Sub FrmRawatInap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterStatus.SelectedIndex = 0
            dgvRawatInap.Columns(colTotalBiaya.Name).DefaultCellStyle.Format = "C0"
            dgvRawatInap.Columns(colTotalBiaya.Name).DefaultCellStyle.FormatProvider = _idCulture

            ApplyRoleAccess()
            SetNewMode()
            RefreshData()
        End Sub

        Private Sub ApplyRoleAccess()
            Dim isAdmin As Boolean = SessionInfo.BolehAkses("MasterKamar")
            btnMasterKamar.Visible = isAdmin
            btnMasterKamar.Enabled = isAdmin
        End Sub

        Public Sub RefreshData()
            ApplyRoleAccess()
            RefreshRoomBoard()
            RefreshAvailableVisits()
            RefreshAvailableRooms()
            RefreshInpatientGrid()
        End Sub

        Private Function ComputeKamarCardWidth() As Integer
            Dim availableWidth As Integer = flpKamar.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8
            Return Math.Max(200, (availableWidth - (3 * 10)) \ 3)
        End Function

        Private Function ComputeKamarCardHeight() As Integer
            Dim dpiScale As Single = Math.Max(1.0F, CSng(flpKamar.DeviceDpi) / 96.0F)
            Return Math.Max(122, CInt(Math.Round(122.0F * dpiScale)))
        End Function

        Private Sub RefreshRoomBoard()
            Try
                Dim rooms As DataTable = Db.GetTable(
                    "SELECT k.id_kamar, k.kode_kamar, k.nama_kamar, k.kelas, k.kapasitas_bed, k.tarif_per_hari, " &
                    "(SELECT COUNT(*) FROM tb_rawat_inap ri WHERE ri.id_kamar = k.id_kamar AND ri.status_inap = 'Dirawat') AS terisi " &
                    "FROM tb_kamar k WHERE k.aktif = 1 ORDER BY k.kode_kamar;")

                Dim cardWidth As Integer = ComputeKamarCardWidth()
                Dim cardHeight As Integer = ComputeKamarCardHeight()

                flpKamar.SuspendLayout()
                Try
                    While flpKamar.Controls.Count > 0
                        flpKamar.Controls(0).Dispose()
                    End While

                    For Each row As DataRow In rooms.Rows
                        Dim card As New KamarCard(
                            Convert.ToInt32(row("id_kamar")),
                            Convert.ToString(row("kode_kamar")),
                            Convert.ToString(row("nama_kamar")),
                            Convert.ToString(row("kelas")),
                            Convert.ToInt32(row("terisi")),
                            Convert.ToInt32(row("kapasitas_bed")),
                            Convert.ToDecimal(row("tarif_per_hari"), CultureInfo.InvariantCulture),
                            cardWidth,
                            cardHeight)
                        AddHandler card.CardClicked, AddressOf KamarCard_Clicked
                        flpKamar.Controls.Add(card)
                    Next
                Finally
                    flpKamar.ResumeLayout()
                End Try

                Dim hasRooms As Boolean = (rooms.Rows.Count > 0)
                If _pnlEmptyKamar IsNot Nothing Then _pnlEmptyKamar.Visible = Not hasRooms
                flpKamar.Visible = hasRooms
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.RefreshRoomBoard", ex)
                MessageBox.Show("Papan status kamar tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub flpKamar_SizeChanged(sender As Object, e As EventArgs) Handles flpKamar.SizeChanged
            If Not IsHandleCreated OrElse flpKamar.Controls.Count = 0 Then Return
            Dim cardWidth As Integer = ComputeKamarCardWidth()
            Dim cardHeight As Integer = ComputeKamarCardHeight()
            flpKamar.SuspendLayout()
            Try
                For Each ctrl As Control In flpKamar.Controls
                    Dim card As KamarCard = TryCast(ctrl, KamarCard)
                    If card IsNot Nothing AndAlso (card.Width <> cardWidth OrElse card.Height <> cardHeight) Then
                        card.Size = New Size(cardWidth, cardHeight)
                    End If
                Next
            Finally
                flpKamar.ResumeLayout()
            End Try
        End Sub

        Private Sub KamarCard_Clicked(sender As Object, e As EventArgs)
            Dim card As KamarCard = TryCast(sender, KamarCard)
            If card Is Nothing Then Return
            If cmbKamar.DataSource IsNot Nothing Then
                cmbKamar.SelectedValue = card.IdKamar
            End If
        End Sub

        Private Sub RefreshAvailableVisits()
            Try
                _kunjunganTable = Db.GetTable(
                    "SELECT k.id_kunjungan, k.id_pasien, p.no_rm || ' - ' || p.nama_pasien AS info_pasien, k.diagnosa, k.tgl_kunjungan, " &
                    "strftime('%d/%m/%Y', k.tgl_kunjungan) || ' · ' || a.no_antrean || ' · ' || p.nama_pasien AS tampilan " &
                    "FROM tb_kunjungan k " &
                    "INNER JOIN tb_antrean a ON a.id_antrean = k.id_antrean " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = k.id_pasien " &
                    "WHERE NOT EXISTS (SELECT 1 FROM tb_rawat_inap ri WHERE ri.id_kunjungan = k.id_kunjungan AND ri.status_inap <> 'Batal') " &
                    "AND NOT EXISTS (SELECT 1 FROM tb_pembayaran b WHERE b.id_kunjungan = k.id_kunjungan AND b.status_bayar = 'Lunas') " &
                    "ORDER BY k.tgl_kunjungan DESC, k.id_kunjungan DESC;")

                cmbKunjungan.DataSource = _kunjunganTable
                cmbKunjungan.DisplayMember = "tampilan"
                cmbKunjungan.ValueMember = "id_kunjungan"
                If _kunjunganTable.Rows.Count > 0 Then
                    cmbKunjungan.SelectedIndex = 0
                    SyncSelectedVisitFields()
                Else
                    txtPasienInfo.Clear()
                    txtDiagnosaMasuk.Clear()
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.RefreshAvailableVisits", ex)
            End Try
        End Sub

        Private Sub RefreshAvailableRooms()
            Try
                Dim rooms As DataTable = Db.GetTable(
                    "SELECT k.id_kamar, " &
                    "k.kode_kamar || ' - ' || k.nama_kamar || ' (' || k.kelas || ' · sisa ' || (k.kapasitas_bed - (SELECT COUNT(*) FROM tb_rawat_inap ri WHERE ri.id_kamar = k.id_kamar AND ri.status_inap = 'Dirawat')) || ' bed)' AS tampilan " &
                    "FROM tb_kamar k " &
                    "WHERE k.aktif = 1 " &
                    "AND (SELECT COUNT(*) FROM tb_rawat_inap ri WHERE ri.id_kamar = k.id_kamar AND ri.status_inap = 'Dirawat') < k.kapasitas_bed " &
                    "ORDER BY k.kode_kamar;")

                cmbKamar.DataSource = rooms
                cmbKamar.DisplayMember = "tampilan"
                cmbKamar.ValueMember = "id_kamar"
                If rooms.Rows.Count > 0 Then cmbKamar.SelectedIndex = 0
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.RefreshAvailableRooms", ex)
            End Try
        End Sub

        Private Sub RefreshInpatientGrid()
            Try
                Dim sql As String =
                    "SELECT ri.id_rawat_inap, p.no_rm, p.nama_pasien, km.kode_kamar || ' - ' || km.nama_kamar AS nama_kamar, km.kelas, " &
                    "strftime('%d/%m/%Y', ri.tgl_masuk) AS tgl_masuk_tampil, ri.tgl_masuk, " &
                    "COALESCE(strftime('%d/%m/%Y', ri.tgl_keluar), '-') AS tgl_keluar_tampil, " &
                    "CASE WHEN ri.tgl_keluar IS NOT NULL THEN MAX(1, CAST(julianday(ri.tgl_keluar) - julianday(ri.tgl_masuk) AS INTEGER)) " &
                    "     WHEN ri.status_inap = 'Dirawat' THEN MAX(1, CAST(julianday('now','localtime') - julianday(ri.tgl_masuk) AS INTEGER)) " &
                    "     ELSE 0 END AS lama_inap, " &
                    "ri.tarif_harian, ri.total_biaya_inap, ri.status_inap, ri.diagnosa_masuk " &
                    "FROM tb_rawat_inap ri " &
                    "INNER JOIN tb_pasien p ON p.id_pasien = ri.id_pasien " &
                    "INNER JOIN tb_kamar km ON km.id_kamar = ri.id_kamar " &
                    "WHERE (p.nama_pasien LIKE @cari OR p.no_rm LIKE @cari OR km.nama_kamar LIKE @cari OR km.kode_kamar LIKE @cari)"

                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCari.Text.Trim() & "%"}}
                If cmbFilterStatus.SelectedIndex > 0 Then
                    sql &= " AND ri.status_inap = @status"
                    parameters.Add("@status", Convert.ToString(cmbFilterStatus.SelectedItem))
                End If
                sql &= " ORDER BY CASE WHEN ri.status_inap = 'Dirawat' THEN 0 ELSE 1 END, ri.tgl_masuk DESC, ri.id_rawat_inap DESC;"
                Dim inapTable As DataTable = Db.GetTable(sql, parameters)
                dgvRawatInap.DataSource = inapTable
                Dim isEmpty As Boolean = (inapTable.Rows.Count = 0)
                If _pnlEmptyRawatInap IsNot Nothing Then _pnlEmptyRawatInap.Visible = isEmpty
                dgvRawatInap.Visible = Not isEmpty
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.RefreshInpatientGrid", ex)
                MessageBox.Show("Daftar pasien rawat inap tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SyncSelectedVisitFields()
            If _kunjunganTable Is Nothing OrElse cmbKunjungan.SelectedValue Is Nothing OrElse TypeOf cmbKunjungan.SelectedValue Is DataRowView Then Return
            Dim idKunjungan As Integer = Convert.ToInt32(cmbKunjungan.SelectedValue)
            Dim rows As DataRow() = _kunjunganTable.Select($"id_kunjungan = {idKunjungan}")
            If rows.Length = 0 Then Return

            txtPasienInfo.Text = Convert.ToString(rows(0)("info_pasien"))
            txtDiagnosaMasuk.Text = Convert.ToString(rows(0)("diagnosa"))
            Dim tgl As Date
            If Date.TryParseExact(Convert.ToString(rows(0)("tgl_kunjungan")), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, tgl) Then
                dtpTglMasuk.Value = tgl
            End If
        End Sub

        Private Sub cmbKunjungan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKunjungan.SelectedIndexChanged
            SyncSelectedVisitFields()
        End Sub

        Private Sub btnCheckIn_Click(sender As Object, e As EventArgs) Handles btnCheckIn.Click
            If cmbKunjungan.SelectedValue Is Nothing OrElse TypeOf cmbKunjungan.SelectedValue Is DataRowView Then
                MessageBox.Show("Pilih kunjungan asal terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If cmbKamar.SelectedValue Is Nothing OrElse TypeOf cmbKamar.SelectedValue Is DataRowView Then
                MessageBox.Show("Tidak ada kamar tersedia untuk admisi rawat inap.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If String.IsNullOrWhiteSpace(txtDiagnosaMasuk.Text) Then
                MessageBox.Show("Diagnosa masuk wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDiagnosaMasuk.Focus()
                Return
            End If

            Dim idKunjungan As Integer = Convert.ToInt32(cmbKunjungan.SelectedValue)
            Dim idKamar As Integer = Convert.ToInt32(cmbKamar.SelectedValue)
            Dim tglMasukIso As String = dtpTglMasuk.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)

            Try
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim alreadyAdmitted As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM tb_rawat_inap WHERE id_kunjungan = @kunjungan AND status_inap <> 'Batal';",
                        New Dictionary(Of String, Object) From {{"@kunjungan", idKunjungan}}, transaction))
                    If alreadyAdmitted > 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Kunjungan ini sudah tercatat pada data rawat inap.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        RefreshData()
                        Return
                    End If

                    Dim alreadyPaid As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM tb_pembayaran WHERE id_kunjungan = @kunjungan AND status_bayar = 'Lunas';",
                        New Dictionary(Of String, Object) From {{"@kunjungan", idKunjungan}}, transaction))
                    If alreadyPaid > 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Kunjungan yang sudah dibayar lunas tidak dapat diadmisi ke rawat inap.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        RefreshData()
                        Return
                    End If

                    Dim kapasitas As Integer = 0
                    Dim tarifHarian As Decimal = 0D
                    Dim aktifKamar As Integer = 0
                    Using cmd As SqliteCommand = connection.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = "SELECT kapasitas_bed, tarif_per_hari, aktif FROM tb_kamar WHERE id_kamar = @kamar;"
                        cmd.Parameters.AddWithValue("@kamar", idKamar)
                        Using reader As SqliteDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                kapasitas = reader.GetInt32(0)
                                tarifHarian = Convert.ToDecimal(reader.GetValue(1), CultureInfo.InvariantCulture)
                                aktifKamar = reader.GetInt32(2)
                            End If
                        End Using
                    End Using

                    If aktifKamar = 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Kamar yang dipilih sedang nonaktif.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        RefreshData()
                        Return
                    End If

                    Dim terisi As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM tb_rawat_inap WHERE id_kamar = @kamar AND status_inap = 'Dirawat';",
                        New Dictionary(Of String, Object) From {{"@kamar", idKamar}}, transaction))
                    If terisi >= kapasitas Then
                        transaction.Rollback()
                        MessageBox.Show("Kamar yang dipilih sudah penuh. Silakan pilih kamar lain.", "Kamar Penuh", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        RefreshData()
                        Return
                    End If

                    Dim idPasien As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT id_pasien FROM tb_kunjungan WHERE id_kunjungan = @kunjungan;",
                        New Dictionary(Of String, Object) From {{"@kunjungan", idKunjungan}}, transaction))

                    ' Bersihkan entri admisi berstatus Batal sebelumnya (jika ada) agar tidak melanggar UNIQUE(id_kunjungan)
                    Db.ExecuteNonQuery(
                        "DELETE FROM tb_rawat_inap WHERE id_kunjungan = @kunjungan AND status_inap = 'Batal';",
                        New Dictionary(Of String, Object) From {{"@kunjungan", idKunjungan}}, transaction)

                    Db.ExecuteNonQuery(
                        "INSERT INTO tb_rawat_inap (id_kunjungan, id_pasien, id_kamar, tgl_masuk, status_inap, diagnosa_masuk, tarif_harian, total_biaya_inap, catatan) " &
                        "VALUES (@kunjungan, @pasien, @kamar, @masuk, 'Dirawat', @diagnosa, @tarif, 0, @catatan);",
                        New Dictionary(Of String, Object) From {
                            {"@kunjungan", idKunjungan},
                            {"@pasien", idPasien},
                            {"@kamar", idKamar},
                            {"@masuk", tglMasukIso},
                            {"@diagnosa", txtDiagnosaMasuk.Text.Trim()},
                            {"@tarif", tarifHarian},
                            {"@catatan", txtCatatan.Text.Trim()}
                        }, transaction)

                    transaction.Commit()
                End Using

                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
                MessageBox.Show("Pasien berhasil di-check-in ke rawat inap.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.btnCheckIn_Click", ex)
                MessageBox.Show("Proses check-in rawat inap tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvRawatInap_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRawatInap.CellClick
            If e.RowIndex < 0 Then Return
            Try
                Dim row As DataGridViewRow = dgvRawatInap.Rows(e.RowIndex)
                _selectedInapId = Convert.ToInt32(row.Cells(colIdInap.Name).Value)
                _selectedStatus = Convert.ToString(row.Cells(colStatus.Name).Value)
                _selectedTarifHarian = Convert.ToDecimal(row.Cells(colTarifHarian.Name).Value, CultureInfo.InvariantCulture)
                Date.TryParseExact(Convert.ToString(row.Cells(colTglMasukIso.Name).Value), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, _selectedTglMasuk)

                Dim pasien As String = Convert.ToString(row.Cells(colPasien.Name).Value)
                Dim kamar As String = Convert.ToString(row.Cells(colKamar.Name).Value)

                lblCheckoutInfo.Text = $"{pasien} · {kamar} ({_selectedStatus})"
                If _selectedStatus = "Dirawat" Then
                    pnlCheckout.Enabled = True
                    dtpTglKeluar.Value = If(Date.Today >= _selectedTglMasuk, Date.Today, _selectedTglMasuk)
                    UpdateCheckoutEstimate()
                Else
                    pnlCheckout.Enabled = False
                    Dim totalBiaya As Decimal = Convert.ToDecimal(row.Cells(colTotalBiaya.Name).Value, CultureInfo.InvariantCulture)
                    lblEstimasiBiaya.Text = $"Status {_selectedStatus} · Total: {totalBiaya.ToString("C0", _idCulture)}"
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.dgvRawatInap_CellClick", ex)
            End Try
        End Sub

        Private Sub dgvRawatInap_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRawatInap.CellFormatting
            Theme.FormatStatusCell(dgvRawatInap, colStatus.Name, e)
        End Sub

        Private Sub dtpTglKeluar_ValueChanged(sender As Object, e As EventArgs) Handles dtpTglKeluar.ValueChanged
            If _selectedInapId.HasValue AndAlso _selectedStatus = "Dirawat" Then
                UpdateCheckoutEstimate()
            End If
        End Sub

        Private Sub UpdateCheckoutEstimate()
            If dtpTglKeluar.Value.Date < _selectedTglMasuk.Date Then
                lblEstimasiBiaya.Text = "Tanggal keluar tidak boleh sebelum tanggal masuk."
                lblEstimasiBiaya.ForeColor = Theme.WarnaBahaya
                Return
            End If

            Dim lamaInap As Integer = Math.Max(1, (dtpTglKeluar.Value.Date - _selectedTglMasuk.Date).Days)
            Dim totalBiaya As Decimal = lamaInap * _selectedTarifHarian
            lblEstimasiBiaya.Text = $"Lama inap: {lamaInap} hari · Total: {totalBiaya.ToString("C0", _idCulture)}"
            lblEstimasiBiaya.ForeColor = Theme.WarnaHijauAksi
        End Sub

        Private Sub btnPulang_Click(sender As Object, e As EventArgs) Handles btnPulang.Click
            If Not _selectedInapId.HasValue OrElse _selectedStatus <> "Dirawat" Then Return
            If dtpTglKeluar.Value.Date < _selectedTglMasuk.Date Then
                MessageBox.Show("Tanggal keluar tidak boleh lebih awal dari tanggal masuk.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                dtpTglKeluar.Focus()
                Return
            End If

            Dim lamaInap As Integer = Math.Max(1, (dtpTglKeluar.Value.Date - _selectedTglMasuk.Date).Days)
            Dim totalBiaya As Decimal = lamaInap * _selectedTarifHarian
            Dim confirmMsg As String = $"Pulangkan pasien ini?{Environment.NewLine}Lama inap: {lamaInap} hari{Environment.NewLine}Total biaya rawat inap: {totalBiaya.ToString("C0", _idCulture)}"
            If MessageBox.Show(confirmMsg, "Konfirmasi Check-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

            Try
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Db.ExecuteNonQuery(
                        "UPDATE tb_rawat_inap SET tgl_keluar = @keluar, status_inap = 'Pulang', total_biaya_inap = @total " &
                        "WHERE id_rawat_inap = @id AND status_inap = 'Dirawat';",
                        New Dictionary(Of String, Object) From {
                            {"@keluar", dtpTglKeluar.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                            {"@total", totalBiaya},
                            {"@id", _selectedInapId.Value}
                        }, transaction)
                    transaction.Commit()
                End Using

                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
                MessageBox.Show("Pasien telah dipulangkan. Bed kembali tersedia dan biaya inap siap dilunasi di Kasir.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.btnPulang_Click", ex)
                MessageBox.Show("Proses pemulangan pasien gagal disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnBatalInap_Click(sender As Object, e As EventArgs) Handles btnBatalInap.Click
            If Not _selectedInapId.HasValue OrElse _selectedStatus <> "Dirawat" Then Return
            If MessageBox.Show("Batalkan admisi rawat inap yang dipilih? Biaya rawat inap akan diset Rp0.", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

            Try
                Db.ExecuteNonQuery(
                    "UPDATE tb_rawat_inap SET status_inap = 'Batal', tgl_keluar = NULL, total_biaya_inap = 0 WHERE id_rawat_inap = @id AND status_inap = 'Dirawat';",
                    New Dictionary(Of String, Object) From {{"@id", _selectedInapId.Value}})
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmRawatInap.btnBatalInap_Click", ex)
                MessageBox.Show("Admisi rawat inap tidak dapat dibatalkan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnMasterKamar_Click(sender As Object, e As EventArgs) Handles btnMasterKamar.Click
            If Not SessionInfo.BolehAkses("MasterKamar") Then Return
            Using dlg As New FrmMasterKamar()
                dlg.ShowDialog(Me)
            End Using
            RefreshData()
        End Sub

        Private Sub cmbFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterStatus.SelectedIndexChanged
            If IsHandleCreated Then RefreshInpatientGrid()
        End Sub

        Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
            RefreshInpatientGrid()
        End Sub

        Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
            SetNewMode()
        End Sub

        Private Sub SetNewMode()
            _selectedInapId = Nothing
            _selectedStatus = String.Empty
            _selectedTglMasuk = Date.Today
            _selectedTarifHarian = 0D
            dtpTglMasuk.Value = Date.Today
            txtCatatan.Clear()
            pnlCheckout.Enabled = False
            lblCheckoutInfo.Text = "Pilih pasien berstatus Dirawat pada tabel."
            lblEstimasiBiaya.Text = "Lama inap: 0 hari · Total: Rp0"
            lblEstimasiBiaya.ForeColor = Theme.WarnaHijauAksi
        End Sub
    End Class
End Namespace
