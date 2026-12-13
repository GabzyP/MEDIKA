Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Helpers
Imports KlinikRawatJalan.Models
Imports System.Data

Namespace Forms
    Partial Public Class FrmLogin
        Private _failedAttempts As Integer
        Private _passwordVisible As Boolean

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            Dim appIcon As Icon = IconHelper.GetAppIcon()
            If appIcon IsNot Nothing Then Icon = appIcon
            BackColor = Theme.WarnaLatar
            pnlBrand.BackColor = Theme.WarnaUtama
            Dim loginImg As Image = IconHelper.LoadAssetImage("login_illustration.png")
            picBrandIcon.Image = If(loginImg, IconHelper.GetIconBitmap(IconHelper.AppIcon.Hospital, Theme.WarnaAksenHijau, 64))
            lblBrandName.Font = Theme.FontBrand
            lblBrandName.ForeColor = Color.White
            lblBrandTagline.Font = Theme.FontBiasa
            lblBrandTagline.ForeColor = Theme.WarnaAksenHijau

            pnlForm.BackColor = Theme.WarnaLatar
            Theme.StyleCard(pnlCard)

            lblJudul.Font = Theme.FontJudul
            lblJudul.ForeColor = Theme.WarnaUtama
            lblSubJudul.Font = Theme.FontKecil
            lblSubJudul.ForeColor = Theme.WarnaTeksRedup

            lblUsername.Font = Theme.FontBiasaBold
            lblUsername.ForeColor = Theme.WarnaTeks
            lblPassword.Font = Theme.FontBiasaBold
            lblPassword.ForeColor = Theme.WarnaTeks

            Theme.StyleTextBox(txtUsername)
            txtUsername.IconLeft = IconHelper.GetIconBitmap(IconHelper.AppIcon.User, Theme.WarnaTeksRedup, 16)
            Theme.StyleTextBox(txtPassword)
            txtPassword.IconLeft = IconHelper.GetIconBitmap(IconHelper.AppIcon.Lock, Theme.WarnaTeksRedup, 16)
            txtPassword.IconRight = IconHelper.GetIconBitmap(IconHelper.AppIcon.Eye, Theme.WarnaTeksRedup, 16)
            txtPassword.IconRightCursor = Cursors.Hand

            Theme.StylePrimaryButton(btnLogin)
            btnLogin.Height = 42
        End Sub

        Private Sub txtPassword_IconRightClick(sender As Object, e As EventArgs) Handles txtPassword.IconRightClick
            _passwordVisible = Not _passwordVisible
            txtPassword.UseSystemPasswordChar = Not _passwordVisible
            Dim oldIcon As Image = txtPassword.IconRight
            txtPassword.IconRight = IconHelper.GetIconBitmap(
                If(_passwordVisible, IconHelper.AppIcon.EyeSlash, IconHelper.AppIcon.Eye),
                Theme.WarnaTeksRedup, 16)
            If oldIcon IsNot Nothing Then oldIcon.Dispose()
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
                Dim staff As DataTable = Db.GetTable(
                    "SELECT id_petugas, username, password_hash, nama_lengkap, role, aktif FROM tb_petugas WHERE username = @username LIMIT 1;",
                    New Dictionary(Of String, Object) From {{"@username", txtUsername.Text.Trim()}})
                If staff.Rows.Count = 1 AndAlso Security.VerifyPassword(txtPassword.Text, Convert.ToString(staff.Rows(0)("password_hash"))) Then
                    Dim row As DataRow = staff.Rows(0)
                    If Convert.ToInt32(row("aktif")) = 0 Then
                        MessageBox.Show("Akun petugas ini sedang nonaktif. Hubungi administrator.", "Akun Nonaktif", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    SessionInfo.IdPetugas = Convert.ToInt32(row("id_petugas"))
                    SessionInfo.Username = Convert.ToString(row("username"))
                    SessionInfo.NamaPetugas = Convert.ToString(row("nama_lengkap"))
                    SessionInfo.Role = Convert.ToString(row("role"))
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
                AppLogger.LogError("FrmLogin.btnLogin_Click", ex)
                MessageBox.Show("Tidak dapat memproses login. Silakan coba kembali.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
