Imports KlinikRawatJalan.Controls
Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports System.Data
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmObat
        Private _selectedId As Integer?
        Private _selectedStok As Integer
        Private _currentFotoPath As String = String.Empty
        Private _pendingFotoSourcePath As String = String.Empty
        Private _fotoRemoved As Boolean
        Private _iconSimpanBaru As Bitmap
        Private _iconSimpanUbah As Bitmap
        Private ReadOnly _idCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            BackColor = Theme.WarnaLatar
            tlpMain.BackColor = Theme.WarnaLatar
            tlpKiri.BackColor = Theme.WarnaLatar
            tlpRingkasan.BackColor = Theme.WarnaLatar
            tlpFilter.BackColor = Theme.WarnaPermukaan
            flpObat.BackColor = Theme.WarnaPermukaan
            Theme.EnableDoubleBuffering(flpObat)

            Theme.StyleCard(pnlEditor)
            Theme.StyleCard(pnlGridAtas)
            Theme.StyleCard(pnlDaftarObat)

            Theme.StyleCard(pnlRingkasanSku)
            pnlRingkasanSku.AccentColor = Theme.WarnaAksenBiru
            lblJudulSku.Font = Theme.FontKecil
            lblJudulSku.ForeColor = Theme.WarnaTeksRedup
            lblTotalSku.Font = Theme.FontAngkaKpi
            lblTotalSku.ForeColor = Theme.WarnaTeks

            Theme.StyleCard(pnlRingkasanMenipis)
            pnlRingkasanMenipis.AccentColor = Theme.WarnaPeringatan
            lblJudulMenipis.Font = Theme.FontKecil
            lblJudulMenipis.ForeColor = Theme.WarnaTeksRedup
            lblTotalMenipis.Font = Theme.FontAngkaKpi
            lblTotalMenipis.ForeColor = Theme.WarnaPeringatan

            Theme.StyleCard(pnlRingkasanExp)
            pnlRingkasanExp.AccentColor = Theme.WarnaBahaya
            lblJudulExp.Font = Theme.FontKecil
            lblJudulExp.ForeColor = Theme.WarnaTeksRedup
            lblTotalKedaluwarsa.Font = Theme.FontAngkaKpi
            lblTotalKedaluwarsa.ForeColor = Theme.WarnaBahaya

            lblJudulEditor.Font = Theme.FontSubJudul
            lblJudulEditor.ForeColor = Theme.WarnaUtama
            lblKosong.Font = Theme.FontBiasa
            lblKosong.ForeColor = Theme.WarnaTeksRedup

            picFotoObat.BackColor = Theme.WarnaPanelLembut

            For Each lbl As Label In New Label() {lblFotoObat, lblKodeObat, lblNamaObat, lblSatuan, lblStok, lblStokMin, lblHarga, lblKedaluwarsa, lblCari, lblFilterStatus}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next

            Theme.StyleSecondaryButton(btnPilihFoto)
            btnPilihFoto.Font = Theme.FontKecilBold

            Theme.StyleDangerButton(btnHapusFoto)
            btnHapusFoto.Font = Theme.FontKecilBold

            _iconSimpanBaru = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            _iconSimpanUbah = IconHelper.GetIconBitmap(IconHelper.AppIcon.Edit, Color.White, 16)

            Theme.StylePrimaryButton(btnSimpan)
            btnSimpan.ImageOffset = New Point(-4, 0)

            Theme.StyleDangerButton(btnHapus)
            btnHapus.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Hapus, Color.White, 16)
            btnHapus.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnBersihkan)

            Theme.StyleSuccessButton(btnObatMasuk)
            btnObatMasuk.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Tambah, Color.White, 16)
            btnObatMasuk.ImageOffset = New Point(-4, 0)

            Theme.StyleSecondaryButton(btnRiwayatStok)
            btnRiwayatStok.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Riwayat, Theme.WarnaUtama, 15)
            btnRiwayatStok.ImageOffset = New Point(-4, 0)
            UpdateEditorButtonState()
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub FrmObat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            cmbFilterStatus.SelectedIndex = 0
            SetNewMode()
            RefreshData()
        End Sub

        Private Sub FrmObat_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            ClearPreviewImage()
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
                btnSimpan.Enabled = True
                btnHapus.Enabled = True
                btnObatMasuk.Enabled = True
            Else
                btnSimpan.Text = "Tambah Obat"
                btnSimpan.Image = _iconSimpanBaru
                btnSimpan.Enabled = True
                btnHapus.Enabled = False
                btnObatMasuk.Enabled = False
            End If
        End Sub

        Private Sub ClearPreviewImage()
            Dim oldImage As Image = picFotoObat.Image
            picFotoObat.Image = Nothing
            If oldImage IsNot Nothing Then oldImage.Dispose()
        End Sub

        Private Sub SetPreviewPhoto(img As Image)
            ClearPreviewImage()
            If img IsNot Nothing Then
                picFotoObat.SizeMode = PictureBoxSizeMode.Zoom
                picFotoObat.Image = img
            Else
                picFotoObat.SizeMode = PictureBoxSizeMode.CenterImage
                picFotoObat.Image = IconHelper.GetIconBitmap(IconHelper.AppIcon.Obat, Theme.WarnaTeksRedup, 34)
            End If
            UpdatePhotoButtons()
        End Sub

        Private Sub UpdatePhotoButtons()
            Dim hasPhoto As Boolean = Not String.IsNullOrEmpty(_pendingFotoSourcePath) OrElse (Not String.IsNullOrEmpty(_currentFotoPath) AndAlso Not _fotoRemoved)
            btnHapusFoto.Enabled = hasPhoto
        End Sub

        Private Function ComputeObatCardWidth() As Integer
            Dim availableWidth As Integer = flpObat.ClientSize.Width - flpObat.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 6
            Return Math.Max(150, (availableWidth - (4 * 10)) \ 4)
        End Function

        Private Function ComputeObatCardHeight() As Integer
            Dim dpiScale As Single = Math.Max(1.0F, CSng(flpObat.DeviceDpi) / 96.0F)
            Return Math.Max(180, CInt(Math.Round(184.0F * dpiScale)))
        End Function

        Private Sub RefreshSummary()
            Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            lblTotalSku.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_obat;"))
            lblTotalMenipis.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_obat WHERE stok <= stok_minimum;"))
            lblTotalKedaluwarsa.Text = Convert.ToString(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_obat WHERE tgl_kedaluwarsa IS NOT NULL AND tgl_kedaluwarsa <> '' AND tgl_kedaluwarsa < @today;",
                New Dictionary(Of String, Object) From {{"@today", todayIso}}))
        End Sub

        Public Sub RefreshData()
            Try
                RefreshSummary()

                Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim limitIso As String = Date.Today.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim sql As String = "SELECT id_obat, kode_obat, nama_obat, satuan, stok, stok_minimum, harga, COALESCE(tgl_kedaluwarsa, '') AS tgl_kedaluwarsa, COALESCE(foto_path, '') AS foto_path FROM tb_obat WHERE (nama_obat LIKE @cari OR kode_obat LIKE @cari)"
                Dim parameters As New Dictionary(Of String, Object) From {{"@cari", "%" & txtCari.Text.Trim() & "%"}}

                Select Case cmbFilterStatus.SelectedIndex
                    Case 1 ' Stok Menipis
                        sql &= " AND stok <= stok_minimum AND stok > 0"
                    Case 2 ' Habis
                        sql &= " AND stok <= 0"
                    Case 3 ' Mendekati Kedaluwarsa
                        sql &= " AND tgl_kedaluwarsa >= @today AND tgl_kedaluwarsa <= @limit"
                        parameters.Add("@today", todayIso)
                        parameters.Add("@limit", limitIso)
                    Case 4 ' Kedaluwarsa
                        sql &= " AND tgl_kedaluwarsa <> '' AND tgl_kedaluwarsa < @today"
                        parameters.Add("@today", todayIso)
                End Select

                sql &= " ORDER BY nama_obat;"
                Dim table As DataTable = Db.GetTable(sql, parameters)
                RenderObatCards(table)
            Catch ex As Exception
                AppLogger.LogError("FrmObat.RefreshData", ex)
                MessageBox.Show("Data obat tidak dapat dimuat.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub RenderObatCards(table As DataTable)
            Dim cardWidth As Integer = ComputeObatCardWidth()
            Dim cardHeight As Integer = ComputeObatCardHeight()

            flpObat.SuspendLayout()
            Try
                While flpObat.Controls.Count > 0
                    flpObat.Controls(0).Dispose()
                End While

                For Each row As DataRow In table.Rows
                    Dim id As Integer = Convert.ToInt32(row("id_obat"))
                    Dim kode As String = Convert.ToString(row("kode_obat"))
                    Dim nama As String = Convert.ToString(row("nama_obat"))
                    Dim satuan As String = Convert.ToString(row("satuan"))
                    Dim stok As Integer = Convert.ToInt32(row("stok"))
                    Dim stokMin As Integer = Convert.ToInt32(row("stok_minimum"))
                    Dim harga As Decimal = Convert.ToDecimal(row("harga"), CultureInfo.InvariantCulture)
                    Dim expIso As String = Convert.ToString(row("tgl_kedaluwarsa"))
                    Dim fotoPath As String = Convert.ToString(row("foto_path"))

                    Dim card As New ObatCard(id, kode, nama, satuan, stok, stokMin, harga, expIso, fotoPath, cardWidth, cardHeight)
                    card.IsSelected = _selectedId.HasValue AndAlso _selectedId.Value = id
                    AddHandler card.CardClicked, AddressOf ObatCard_Clicked
                    flpObat.Controls.Add(card)
                Next

                lblKosong.Visible = table.Rows.Count = 0
                flpObat.Visible = table.Rows.Count > 0
            Finally
                flpObat.ResumeLayout()
            End Try
        End Sub

        Private Sub flpObat_SizeChanged(sender As Object, e As EventArgs) Handles flpObat.SizeChanged
            If Not IsHandleCreated OrElse flpObat.Controls.Count = 0 Then Return
            Dim cardWidth As Integer = ComputeObatCardWidth()
            Dim cardHeight As Integer = ComputeObatCardHeight()
            flpObat.SuspendLayout()
            Try
                For Each ctrl As Control In flpObat.Controls
                    Dim card As ObatCard = TryCast(ctrl, ObatCard)
                    If card IsNot Nothing AndAlso (card.Width <> cardWidth OrElse card.Height <> cardHeight) Then
                        card.Size = New Size(cardWidth, cardHeight)
                    End If
                Next
            Finally
                flpObat.ResumeLayout()
            End Try
        End Sub

        Private Sub ObatCard_Clicked(sender As Object, e As EventArgs)
            Dim clicked As ObatCard = TryCast(sender, ObatCard)
            If clicked Is Nothing Then Return
            LoadObatIntoEditor(clicked.ObatId)
        End Sub

        Private Sub LoadObatIntoEditor(id As Integer)
            Try
                Dim result As DataTable = Db.GetTable("SELECT id_obat, kode_obat, nama_obat, satuan, stok, stok_minimum, harga, COALESCE(tgl_kedaluwarsa, '') AS tgl_kedaluwarsa, COALESCE(foto_path, '') AS foto_path FROM tb_obat WHERE id_obat=@id;",
                    New Dictionary(Of String, Object) From {{"@id", id}})
                If result.Rows.Count = 0 Then Return
                Dim row As DataRow = result.Rows(0)
                _selectedId = id
                _selectedStok = Convert.ToInt32(row("stok"))
                _currentFotoPath = Convert.ToString(row("foto_path"))
                _pendingFotoSourcePath = String.Empty
                _fotoRemoved = False

                txtKodeObat.Text = Convert.ToString(row("kode_obat"))
                txtNamaObat.Text = Convert.ToString(row("nama_obat"))
                cmbSatuan.SelectedItem = Convert.ToString(row("satuan"))
                txtStok.Text = _selectedStok.ToString(CultureInfo.InvariantCulture)
                txtStokMin.Text = Convert.ToString(row("stok_minimum"))
                txtHarga.Text = Convert.ToDecimal(row("harga"), CultureInfo.InvariantCulture).ToString("N0", _idCulture)
                Dim expStr As String = Convert.ToString(row("tgl_kedaluwarsa"))
                Dim expDate As Date
                If Date.TryParseExact(expStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, expDate) Then
                    dtpKedaluwarsa.Value = expDate
                End If

                SetPreviewPhoto(PhotoHelper.LoadPhoto(_currentFotoPath))

                UpdateEditorButtonState()
                UpdateSelectedCardVisual()
            Catch ex As Exception
                AppLogger.LogError("FrmObat.LoadObatIntoEditor", ex)
                MessageBox.Show("Data obat yang dipilih tidak dapat dibuka.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub UpdateSelectedCardVisual()
            For Each ctrl As Control In flpObat.Controls
                Dim card As ObatCard = TryCast(ctrl, ObatCard)
                If card IsNot Nothing Then
                    card.IsSelected = _selectedId.HasValue AndAlso card.ObatId = _selectedId.Value
                End If
            Next
        End Sub

        Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
            dlgPilihFoto.Filter = PhotoHelper.ImageFileFilter
            If dlgPilihFoto.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim previewImg As Image = PhotoHelper.LoadPhotoFromFile(dlgPilihFoto.FileName)
            If previewImg Is Nothing Then
                MessageBox.Show("File gambar tidak dapat dibaca. Pilih file JPG, PNG, atau BMP yang valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            _pendingFotoSourcePath = dlgPilihFoto.FileName
            _fotoRemoved = False
            SetPreviewPhoto(previewImg)
        End Sub

        Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
            _pendingFotoSourcePath = String.Empty
            _fotoRemoved = True
            SetPreviewPhoto(Nothing)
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

        Private Function ObatParameters(fotoPath As String) As Dictionary(Of String, Object)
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
                {"@exp", dtpKedaluwarsa.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                {"@foto", If(String.IsNullOrWhiteSpace(fotoPath), CObj(DBNull.Value), fotoPath)}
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
            Dim savedFotoPath As String = String.Empty
            Try
                If Not String.IsNullOrEmpty(_pendingFotoSourcePath) Then
                    savedFotoPath = PhotoHelper.SavePhoto(_pendingFotoSourcePath, "obat")
                End If
                Db.ExecuteNonQuery("INSERT INTO tb_obat (kode_obat, nama_obat, satuan, stok, stok_minimum, harga, tgl_kedaluwarsa, foto_path) VALUES (@kode, @nama, @satuan, 0, @min, @harga, @exp, @foto);", ObatParameters(savedFotoPath))
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                If Not String.IsNullOrEmpty(savedFotoPath) Then PhotoHelper.DeletePhotoIfExists(savedFotoPath)
                AppLogger.LogError("FrmObat.SimpanBaru", ex)
                MessageBox.Show("Data obat tidak dapat disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SimpanPerubahan()
            If Not _selectedId.HasValue OrElse Not ValidateInput() Then Return
            Dim oldFotoPath As String = _currentFotoPath
            Dim newFotoPath As String = _currentFotoPath
            Dim newlySavedPath As String = String.Empty
            Try
                If Not String.IsNullOrEmpty(_pendingFotoSourcePath) Then
                    newlySavedPath = PhotoHelper.SavePhoto(_pendingFotoSourcePath, "obat")
                    newFotoPath = newlySavedPath
                ElseIf _fotoRemoved Then
                    newFotoPath = String.Empty
                End If

                Dim parameters As Dictionary(Of String, Object) = ObatParameters(newFotoPath)
                parameters.Add("@id", _selectedId.Value)
                Db.ExecuteNonQuery("UPDATE tb_obat SET kode_obat=@kode, nama_obat=@nama, satuan=@satuan, stok_minimum=@min, harga=@harga, tgl_kedaluwarsa=@exp, foto_path=@foto WHERE id_obat=@id;", parameters)

                If Not String.IsNullOrEmpty(oldFotoPath) AndAlso Not String.Equals(oldFotoPath, newFotoPath, StringComparison.OrdinalIgnoreCase) Then
                    PhotoHelper.DeletePhotoIfExists(oldFotoPath)
                End If

                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                If Not String.IsNullOrEmpty(newlySavedPath) Then PhotoHelper.DeletePhotoIfExists(newlySavedPath)
                AppLogger.LogError("FrmObat.SimpanPerubahan", ex)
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
            Dim oldFotoPath As String = _currentFotoPath
            Try
                Db.ExecuteNonQuery("DELETE FROM tb_obat WHERE id_obat=@id;", New Dictionary(Of String, Object) From {{"@id", _selectedId.Value}})
                If Not String.IsNullOrEmpty(oldFotoPath) Then PhotoHelper.DeletePhotoIfExists(oldFotoPath)
                SetNewMode()
                RefreshData()
                AppEvents.RaiseDataChanged()
            Catch ex As Exception
                AppLogger.LogError("FrmObat.btnHapus_Click", ex)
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

        Private Sub btnRiwayatStok_Click(sender As Object, e As EventArgs) Handles btnRiwayatStok.Click
            Using dlg As New FrmRiwayatStok(_selectedId)
                dlg.ShowDialog(Me)
            End Using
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
            _currentFotoPath = String.Empty
            _pendingFotoSourcePath = String.Empty
            _fotoRemoved = False
            txtKodeObat.Clear()
            txtNamaObat.Clear()
            If cmbSatuan.Items.Count > 0 Then cmbSatuan.SelectedIndex = 0
            txtStok.Text = "0"
            txtStokMin.Text = "10"
            txtHarga.Text = "0"
            dtpKedaluwarsa.Value = Date.Today.AddYears(1)
            errObat.Clear()
            SetPreviewPhoto(Nothing)
            UpdateEditorButtonState()
            UpdateSelectedCardVisual()
        End Sub
    End Class
End Namespace
