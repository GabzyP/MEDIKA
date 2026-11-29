Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports System.Data

Namespace Forms
    Partial Public Class FrmLogin
        Private _failedAttempts As Integer

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub chkTampilkanPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampilkanPassword.CheckedChanged
            txtPassword.UseSystemPasswordChar = Not chkTampilkanPassword.Checked
        End Sub

        Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            errLogin.Clear()
            If Not Validator.IsRequired(txtUsername.Text) Then
                errLogin.SetError(txtUsername, "Username wajib diisi.")
                txtUsername.Focus()
                Return
            End If
            If Not Validator.IsRequired(txtPassword.Text) Then
                errLogin.SetError(txtPassword, "Password wajib diisi.")
                txtPassword.Focus()
                Return
            End If

            Try
                Dim staff As DataTable = Db.GetTable("SELECT password_hash, nama_lengkap FROM tb_petugas WHERE username = @username LIMIT 1;",
                    New Dictionary(Of String, Object) From {{"@username", txtUsername.Text.Trim()}})
                If staff.Rows.Count = 1 AndAlso Security.VerifyPassword(txtPassword.Text, Convert.ToString(staff.Rows(0)("password_hash"))) Then
                    SessionInfo.NamaPetugas = Convert.ToString(staff.Rows(0)("nama_lengkap"))
                    DialogResult = DialogResult.OK
                    Close()
                    Return
                End If

                _failedAttempts += 1
                MessageBox.Show("Username atau password tidak sesuai.", "Login gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                If _failedAttempts >= 3 Then
                    MessageBox.Show("Batas percobaan masuk tercapai. Aplikasi akan ditutup.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    DialogResult = DialogResult.Cancel
                    Close()
                End If
            Catch ex As Exception
                MessageBox.Show("Tidak dapat memproses login. Silakan coba kembali.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub
    End Class
End Namespace
