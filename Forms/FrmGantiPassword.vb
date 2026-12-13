Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models

Namespace Forms
    Partial Public Class FrmGantiPassword
        Public Sub New()
            InitializeComponent()
            ApplyTheme()
            lblAkun.Text = $"Akun: {SessionInfo.NamaPetugas} ({SessionInfo.Username})"
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon

            BackColor = Theme.WarnaLatar
            Theme.StyleCard(pnlCard)

            lblJudul.Font = Theme.FontSubJudul
            lblJudul.ForeColor = Theme.WarnaUtama
            lblAkun.Font = Theme.FontKecil
            lblAkun.ForeColor = Theme.WarnaTeksRedup

            For Each lbl As Label In New Label() {lblPasswordLama, lblPasswordBaru, lblKonfirmasi}
                lbl.Font = Theme.FontBiasaBold
                lbl.ForeColor = Theme.WarnaTeks
            Next
            chkTampilkan.Font = Theme.FontKecil
            chkTampilkan.ForeColor = Theme.WarnaTeksRedup

            Theme.StylePrimaryButton(btnSimpan)
            Theme.StyleSecondaryButton(btnBatal)
            Theme.NormalizeNativeInputs(Me)
        End Sub

        Private Sub chkTampilkan_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampilkan.CheckedChanged
            Dim hide As Boolean = Not chkTampilkan.Checked
            txtPasswordLama.UseSystemPasswordChar = hide
            txtPasswordBaru.UseSystemPasswordChar = hide
            txtKonfirmasi.UseSystemPasswordChar = hide
        End Sub

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            errPassword.Clear()

            If String.IsNullOrEmpty(txtPasswordLama.Text) Then
                errPassword.SetError(txtPasswordLama, "Password lama wajib diisi.")
                txtPasswordLama.Focus()
                Return
            End If
            If txtPasswordBaru.Text.Length < 6 Then
                errPassword.SetError(txtPasswordBaru, "Password baru minimal 6 karakter.")
                txtPasswordBaru.Focus()
                Return
            End If
            If txtPasswordBaru.Text <> txtKonfirmasi.Text Then
                errPassword.SetError(txtKonfirmasi, "Konfirmasi password baru tidak sesuai.")
                txtKonfirmasi.Focus()
                Return
            End If

            Try
                Dim currentHashObj As Object = Db.ExecuteScalar(
                    "SELECT password_hash FROM tb_petugas WHERE id_petugas = @id;",
                    New Dictionary(Of String, Object) From {{"@id", SessionInfo.IdPetugas}})
                Dim currentHash As String = If(currentHashObj Is Nothing OrElse Convert.IsDBNull(currentHashObj), String.Empty, Convert.ToString(currentHashObj))

                If String.IsNullOrEmpty(currentHash) OrElse Not Security.VerifyPassword(txtPasswordLama.Text, currentHash) Then
                    errPassword.SetError(txtPasswordLama, "Password lama tidak sesuai.")
                    txtPasswordLama.Focus()
                    Return
                End If

                Db.ExecuteNonQuery(
                    "UPDATE tb_petugas SET password_hash = @hash WHERE id_petugas = @id;",
                    New Dictionary(Of String, Object) From {
                        {"@hash", Security.HashPassword(txtPasswordBaru.Text)},
                        {"@id", SessionInfo.IdPetugas}
                    })

                MessageBox.Show("Password berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                AppLogger.LogError("FrmGantiPassword.btnSimpan_Click", ex)
                MessageBox.Show("Password tidak dapat diperbarui.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub
    End Class
End Namespace
