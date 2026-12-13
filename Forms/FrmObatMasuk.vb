Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports Microsoft.Data.Sqlite
Imports System.Globalization

Namespace Forms
    Partial Public Class FrmObatMasuk
        Private ReadOnly _idObat As Integer
        Private ReadOnly _stokSekarang As Integer

        Public Sub New(idObat As Integer, namaObat As String, satuan As String, stokSekarang As Integer)
            InitializeComponent()
            _idObat = idObat
            _stokSekarang = stokSekarang
            lblNamaObat.Text = $"{namaObat} ({satuan})"
            lblStokSekarang.Text = $"Stok saat ini: {stokSekarang}"
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon
            BackColor = Theme.WarnaLatar
            Theme.StyleCard(pnlCard)
            lblJudul.Font = Theme.FontSubJudul
            lblJudul.ForeColor = Theme.WarnaUtama
            lblNamaObat.Font = Theme.FontBiasaBold
            lblNamaObat.ForeColor = Theme.WarnaTeks
            lblStokSekarang.Font = Theme.FontKecil
            lblStokSekarang.ForeColor = Theme.WarnaTeksRedup
            lblJumlah.Font = Theme.FontBiasaBold
            lblJumlah.ForeColor = Theme.WarnaTeks
            lblKeterangan.Font = Theme.FontBiasaBold
            lblKeterangan.ForeColor = Theme.WarnaTeks
            Theme.StylePrimaryButton(btnSimpan)
            Theme.StyleSecondaryButton(btnBatal)
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            errMasuk.Clear()
            Dim jumlah As Integer = Convert.ToInt32(nudJumlah.Value)
            If jumlah <= 0 Then
                errMasuk.SetError(nudJumlah, "Jumlah harus lebih dari 0.")
                nudJumlah.Focus()
                Return
            End If
            If Not Validator.IsRequired(txtKeterangan.Text) Then
                errMasuk.SetError(txtKeterangan, "Keterangan wajib diisi.")
                txtKeterangan.Focus()
                Return
            End If

            Try
                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim currentStock As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT stok FROM tb_obat WHERE id_obat = @id;",
                        New Dictionary(Of String, Object) From {{"@id", _idObat}}, transaction))
                    Dim newStock As Integer = currentStock + jumlah

                    Db.ExecuteNonQuery("UPDATE tb_obat SET stok = @stok WHERE id_obat = @id;",
                        New Dictionary(Of String, Object) From {{"@stok", newStock}, {"@id", _idObat}}, transaction)

                    Db.ExecuteNonQuery("INSERT INTO tb_stok_log (id_obat, perubahan, stok_akhir, keterangan, tanggal) VALUES (@id, @perubahan, @akhir, @ket, @tgl);",
                        New Dictionary(Of String, Object) From {
                            {"@id", _idObat},
                            {"@perubahan", jumlah},
                            {"@akhir", newStock},
                            {"@ket", txtKeterangan.Text.Trim()},
                            {"@tgl", Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}
                        }, transaction)

                    transaction.Commit()
                End Using

                AppEvents.RaiseDataChanged()
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                AppLogger.LogError("FrmObatMasuk.btnSimpan_Click", ex)
                MessageBox.Show("Penambahan stok obat gagal disimpan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub
    End Class
End Namespace
