Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmRiwayatStok
        Private ReadOnly _initialObatId As Integer?
        Private _logTable As DataTable

        Public Sub New(Optional initialObatId As Integer? = Nothing)
            InitializeComponent()
            _initialObatId = initialObatId
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon

            BackColor = Theme.WarnaLatar
            tlpRoot.BackColor = Theme.WarnaLatar
            tlpFilter.BackColor = Theme.WarnaPermukaan
            tlpFilterInputs.BackColor = Theme.WarnaPermukaan
            flpAksi.BackColor = Theme.WarnaPermukaan
            tlpFooter.BackColor = Theme.WarnaLatar

            Theme.StyleCard(pnlFilter)
            Theme.StyleCard(pnlGrid)
            Theme.StyleGrid(dgvRiwayatStok)

            For Each lbl As Label In New Label() {lblDari, lblSampai, lblObat}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            lblRingkasan.Font = Theme.FontBiasaBold
            lblRingkasan.ForeColor = Theme.WarnaUtama

            Theme.StyleAccentButton(btnTerapkan)
            Theme.StyleSecondaryButton(btnReset)
            Theme.StyleSecondaryButton(btnEksporCsv)
            btnEksporCsv.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Ekspor, Theme.WarnaUtama, 15)
            btnEksporCsv.ImageOffset = New Point(-4, 0)
            Theme.StyleSecondaryButton(btnTutup)
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmRiwayatStok_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
            LoadObatFilter()
            RefreshData()
        End Sub

        Private Sub LoadObatFilter()
            Try
                Dim obatList As New DataTable()
                obatList.Columns.Add("id_obat", GetType(Integer))
                obatList.Columns.Add("tampilan", GetType(String))
                obatList.Rows.Add(0, "Semua Obat")

                Dim rows As DataTable = Db.GetTable("SELECT id_obat, kode_obat || ' - ' || nama_obat AS tampilan FROM tb_obat ORDER BY nama_obat;")
                For Each row As DataRow In rows.Rows
                    obatList.Rows.Add(Convert.ToInt32(row("id_obat")), Convert.ToString(row("tampilan")))
                Next

                cmbObat.DataSource = obatList
                cmbObat.DisplayMember = "tampilan"
                cmbObat.ValueMember = "id_obat"

                If _initialObatId.HasValue Then
                    cmbObat.SelectedValue = _initialObatId.Value
                    If cmbObat.SelectedValue Is Nothing Then cmbObat.SelectedIndex = 0
                Else
                    cmbObat.SelectedIndex = 0
                End If
            Catch ex As Exception
                AppLogger.LogError("FrmRiwayatStok.LoadObatFilter", ex)
                MessageBox.Show("Daftar filter obat tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RefreshData()
            Try
                If dtpDari.Value.Date > dtpSampai.Value.Date Then
                    _logTable = New DataTable()
                    dgvRiwayatStok.DataSource = _logTable
                    lblRingkasan.Text = "Total mutasi: 0"
                    Return
                End If

                Dim sql As String =
                    "SELECT strftime('%d/%m/%Y', l.tanggal) AS tanggal_tampil, " &
                    "o.kode_obat, o.nama_obat, l.perubahan, l.stok_akhir, " &
                    "COALESCE(l.keterangan, '-') AS keterangan " &
                    "FROM tb_stok_log l " &
                    "INNER JOIN tb_obat o ON o.id_obat = l.id_obat " &
                    "WHERE l.tanggal BETWEEN @dari AND @sampai"

                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@dari", dtpDari.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                    {"@sampai", dtpSampai.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}
                }

                If cmbObat.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbObat.SelectedValue Is DataRowView Then
                    Dim idObat As Integer = Convert.ToInt32(cmbObat.SelectedValue)
                    If idObat > 0 Then
                        sql &= " AND l.id_obat = @idObat"
                        parameters.Add("@idObat", idObat)
                    End If
                End If

                sql &= " ORDER BY l.tanggal DESC, l.id_log DESC;"
                _logTable = Db.GetTable(sql, parameters)
                dgvRiwayatStok.DataSource = _logTable
                lblRingkasan.Text = $"Total mutasi: {_logTable.Rows.Count}"
            Catch ex As Exception
                AppLogger.LogError("FrmRiwayatStok.RefreshData", ex)
                MessageBox.Show("Riwayat mutasi stok tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub dgvRiwayatStok_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRiwayatStok.CellFormatting
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If dgvRiwayatStok.Columns(e.ColumnIndex).Name <> colPerubahan.Name Then Return
            If e.Value Is Nothing OrElse Convert.IsDBNull(e.Value) Then Return

            Dim delta As Integer
            If Integer.TryParse(Convert.ToString(e.Value), delta) Then
                If delta > 0 Then
                    e.Value = $"+{delta}"
                    e.CellStyle.ForeColor = Theme.WarnaHijauAksi
                    e.CellStyle.SelectionForeColor = Theme.WarnaHijauAksi
                    e.CellStyle.Font = Theme.FontBiasaBold
                    e.FormattingApplied = True
                ElseIf delta < 0 Then
                    e.Value = delta.ToString(CultureInfo.InvariantCulture)
                    e.CellStyle.ForeColor = Theme.WarnaBahaya
                    e.CellStyle.SelectionForeColor = Theme.WarnaBahaya
                    e.CellStyle.Font = Theme.FontBiasaBold
                    e.FormattingApplied = True
                End If
            End If
        End Sub

        Private Sub btnTerapkan_Click(sender As Object, e As EventArgs) Handles btnTerapkan.Click
            RefreshData()
        End Sub

        Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
            If cmbObat.Items.Count > 0 Then cmbObat.SelectedIndex = 0
            RefreshData()
        End Sub

        Private Sub btnEksporCsv_Click(sender As Object, e As EventArgs) Handles btnEksporCsv.Click
            If _logTable Is Nothing OrElse _logTable.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada data mutasi stok untuk diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            dlgSimpanCsv.FileName = "riwayat_stok_" & Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & ".csv"
            If dlgSimpanCsv.ShowDialog() <> DialogResult.OK Then Return

            Try
                Exporter.ExportCsv(_logTable, dlgSimpanCsv.FileName)
                MessageBox.Show("Riwayat mutasi stok CSV berhasil diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppLogger.LogError("FrmRiwayatStok.btnEksporCsv_Click", ex)
                MessageBox.Show("File CSV tidak dapat dibuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
            Close()
        End Sub
    End Class
End Namespace
