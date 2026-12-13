Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmOrderLab
        Private ReadOnly _idKunjungan As Integer
        Private ReadOnly _tglKunjungan As DateTime
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Public Sub New(idKunjungan As Integer, infoPasien As String, tglKunjungan As DateTime)
            InitializeComponent()
            _idKunjungan = idKunjungan
            _tglKunjungan = tglKunjungan
            lblInfoKunjungan.Text = $"Pasien: {infoPasien}  ·  Tanggal: {tglKunjungan.ToString("dd MMM yyyy", _idCulture)}"
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon

            BackColor = Theme.WarnaLatar
            tlpRoot.BackColor = Theme.WarnaLatar
            tlpPilih.BackColor = Theme.WarnaPermukaan
            tlpExisting.BackColor = Theme.WarnaPermukaan
            tlpFooter.BackColor = Theme.WarnaLatar
            flpButtons.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlHeader)
            pnlHeader.AccentColor = Theme.WarnaAksenBiru
            Theme.StyleCard(pnlPilih)
            Theme.StyleCard(pnlExisting)
            Theme.StyleGrid(dgvJenisLab)
            Theme.StyleGrid(dgvOrderExisting)

            lblJudul.Font = Theme.FontSubJudul
            lblJudul.ForeColor = Theme.WarnaUtama
            lblInfoKunjungan.Font = Theme.FontKecil
            lblInfoKunjungan.ForeColor = Theme.WarnaTeksRedup
            lblJudulPilih.Font = Theme.FontBiasaBold
            lblJudulPilih.ForeColor = Theme.WarnaTeks
            lblJudulExisting.Font = Theme.FontBiasaBold
            lblJudulExisting.ForeColor = Theme.WarnaTeks
            lblTotalPilihan.Font = Theme.FontBiasaBold
            lblTotalPilihan.ForeColor = Theme.WarnaHijauAksi

            Theme.StylePrimaryButton(btnSimpanOrder)
            btnSimpanOrder.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Laboratorium, Color.White, 15)
            btnSimpanOrder.ImageOffset = New Point(-4, 0)
            Theme.StyleSecondaryButton(btnTutup)
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmOrderLab_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            dgvJenisLab.Columns(colTarif.Name).DefaultCellStyle.Format = "C0"
            dgvJenisLab.Columns(colTarif.Name).DefaultCellStyle.FormatProvider = _idCulture
            dgvOrderExisting.Columns(colExTarif.Name).DefaultCellStyle.Format = "C0"
            dgvOrderExisting.Columns(colExTarif.Name).DefaultCellStyle.FormatProvider = _idCulture

            LoadAvailableTests()
            LoadExistingOrders()
            UpdateSelectionSummary()
        End Sub

        Private Sub LoadAvailableTests()
            Try
                Dim table As DataTable = Db.GetTable(
                    "SELECT id_jenis_lab, kode_lab, nama_pemeriksaan, COALESCE(nilai_rujukan, '-') AS nilai_rujukan, COALESCE(satuan, '-') AS satuan, tarif " &
                    "FROM tb_jenis_lab WHERE aktif = 1 ORDER BY kode_lab;")
                dgvJenisLab.DataSource = table
                For Each row As DataGridViewRow In dgvJenisLab.Rows
                    row.Cells(colPilih.Name).Value = False
                Next
            Catch ex As Exception
                AppLogger.LogError("FrmOrderLab.LoadAvailableTests", ex)
                MessageBox.Show("Daftar jenis pemeriksaan laboratorium tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadExistingOrders()
            Try
                Dim table As DataTable = Db.GetTable(
                    "SELECT strftime('%d/%m/%Y', o.tgl_order) AS tgl_tampil, j.nama_pemeriksaan, o.status_lab, o.tarif_saat_order " &
                    "FROM tb_order_lab o INNER JOIN tb_jenis_lab j ON j.id_jenis_lab = o.id_jenis_lab " &
                    "WHERE o.id_kunjungan = @kunjungan ORDER BY o.id_order_lab DESC;",
                    New Dictionary(Of String, Object) From {{"@kunjungan", _idKunjungan}})
                dgvOrderExisting.DataSource = table
            Catch ex As Exception
                AppLogger.LogError("FrmOrderLab.LoadExistingOrders", ex)
                MessageBox.Show("Daftar order laboratorium kunjungan tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvJenisLab_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvJenisLab.CurrentCellDirtyStateChanged
            If dgvJenisLab.IsCurrentCellDirty Then
                dgvJenisLab.CommitEdit(DataGridViewDataErrorContexts.Commit)
            End If
        End Sub

        Private Sub dgvJenisLab_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvJenisLab.CellValueChanged
            If e.RowIndex >= 0 AndAlso e.ColumnIndex = dgvJenisLab.Columns(colPilih.Name).Index Then
                UpdateSelectionSummary()
            End If
        End Sub

        Private Sub UpdateSelectionSummary()
            Dim count As Integer = 0
            Dim total As Decimal = 0D
            For Each row As DataGridViewRow In dgvJenisLab.Rows
                Dim isChecked As Boolean = row.Cells(colPilih.Name).Value IsNot Nothing AndAlso Convert.ToBoolean(row.Cells(colPilih.Name).Value)
                If isChecked Then
                    count += 1
                    total += Convert.ToDecimal(row.Cells(colTarif.Name).Value, CultureInfo.InvariantCulture)
                End If
            Next
            lblTotalPilihan.Text = $"Dipilih: {count} pemeriksaan ({total.ToString("C0", _idCulture)})"
        End Sub

        Private Sub dgvOrderExisting_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvOrderExisting.CellFormatting
            Theme.FormatStatusCell(dgvOrderExisting, colExStatus.Name, e)
        End Sub

        Private Sub btnSimpanOrder_Click(sender As Object, e As EventArgs) Handles btnSimpanOrder.Click
            dgvJenisLab.EndEdit()
            Dim selectedTests As New List(Of (IdJenisLab As Integer, Tarif As Decimal))()
            For Each row As DataGridViewRow In dgvJenisLab.Rows
                Dim isChecked As Boolean = row.Cells(colPilih.Name).Value IsNot Nothing AndAlso Convert.ToBoolean(row.Cells(colPilih.Name).Value)
                If isChecked Then
                    selectedTests.Add((
                        Convert.ToInt32(row.Cells(colIdJenisLab.Name).Value),
                        Convert.ToDecimal(row.Cells(colTarif.Name).Value, CultureInfo.InvariantCulture)))
                End If
            Next

            If selectedTests.Count = 0 Then
                MessageBox.Show("Centang minimal satu jenis pemeriksaan laboratorium terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim tglOrderIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim sudahLunas As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM tb_pembayaran WHERE id_kunjungan = @kunjungan AND status_bayar = 'Lunas';",
                        New Dictionary(Of String, Object) From {{"@kunjungan", _idKunjungan}},
                        transaction))
                    If sudahLunas > 0 Then
                        transaction.Rollback()
                        MessageBox.Show("Kunjungan ini sudah dibayar lunas sehingga order laboratorium tidak dapat ditambahkan.", "Kunjungan Sudah Lunas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    For Each item In selectedTests
                        Db.ExecuteNonQuery(
                            "INSERT INTO tb_order_lab (id_kunjungan, id_jenis_lab, tgl_order, status_lab, tarif_saat_order, nama_petugas) " &
                            "VALUES (@kunjungan, @jenis, @tgl, 'Menunggu', @tarif, @petugas);",
                            New Dictionary(Of String, Object) From {
                                {"@kunjungan", _idKunjungan},
                                {"@jenis", item.IdJenisLab},
                                {"@tgl", tglOrderIso},
                                {"@tarif", item.Tarif},
                                {"@petugas", SessionInfo.NamaPetugas}
                            }, transaction)
                    Next
                    transaction.Commit()
                End Using

                AppEvents.RaiseDataChanged()
                For Each row As DataGridViewRow In dgvJenisLab.Rows
                    row.Cells(colPilih.Name).Value = False
                Next
                LoadExistingOrders()
                UpdateSelectionSummary()
                MessageBox.Show($"{selectedTests.Count} order pemeriksaan laboratorium berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmOrderLab.btnSimpanOrder_Click", ex)
                MessageBox.Show("Order laboratorium tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
            DialogResult = DialogResult.OK
            Close()
        End Sub
    End Class
End Namespace
