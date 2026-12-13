Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmGantiPassword
        Inherits System.Windows.Forms.Form

        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then components.Dispose()
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            components = New System.ComponentModel.Container()
            pnlCard = New RoundedPanel()
            lblJudul = New Label()
            lblAkun = New Label()
            lblPasswordLama = New Label()
            txtPasswordLama = New TextBox()
            lblPasswordBaru = New Label()
            txtPasswordBaru = New TextBox()
            lblKonfirmasi = New Label()
            txtKonfirmasi = New TextBox()
            chkTampilkan = New CheckBox()
            btnSimpan = New Guna2Button()
            btnBatal = New Guna2Button()
            errPassword = New ErrorProvider(components)
            CType(errPassword, ComponentModel.ISupportInitialize).BeginInit()
            pnlCard.SuspendLayout()
            SuspendLayout()

            pnlCard.Controls.Add(btnBatal)
            pnlCard.Controls.Add(btnSimpan)
            pnlCard.Controls.Add(chkTampilkan)
            pnlCard.Controls.Add(txtKonfirmasi)
            pnlCard.Controls.Add(lblKonfirmasi)
            pnlCard.Controls.Add(txtPasswordBaru)
            pnlCard.Controls.Add(lblPasswordBaru)
            pnlCard.Controls.Add(txtPasswordLama)
            pnlCard.Controls.Add(lblPasswordLama)
            pnlCard.Controls.Add(lblAkun)
            pnlCard.Controls.Add(lblJudul)
            pnlCard.Dock = DockStyle.Fill
            pnlCard.Name = "pnlCard"
            pnlCard.Size = New Size(408, 368)

            lblJudul.AutoSize = True
            lblJudul.BackColor = Color.Transparent
            lblJudul.Location = New Point(22, 18)
            lblJudul.Name = "lblJudul"
            lblJudul.Size = New Size(134, 25)
            lblJudul.TabIndex = 0
            lblJudul.Text = "Ganti Password"

            lblAkun.AutoSize = True
            lblAkun.BackColor = Color.Transparent
            lblAkun.Location = New Point(22, 48)
            lblAkun.Name = "lblAkun"
            lblAkun.Size = New Size(120, 19)
            lblAkun.TabIndex = 1
            lblAkun.Text = "Akun: -"

            lblPasswordLama.AutoSize = True
            lblPasswordLama.BackColor = Color.Transparent
            lblPasswordLama.Location = New Point(22, 82)
            lblPasswordLama.Name = "lblPasswordLama"
            lblPasswordLama.Size = New Size(106, 19)
            lblPasswordLama.TabIndex = 2
            lblPasswordLama.Text = "Password Lama"

            txtPasswordLama.Location = New Point(22, 104)
            txtPasswordLama.Name = "txtPasswordLama"
            txtPasswordLama.Size = New Size(356, 25)
            txtPasswordLama.TabIndex = 3
            txtPasswordLama.UseSystemPasswordChar = True

            lblPasswordBaru.AutoSize = True
            lblPasswordBaru.BackColor = Color.Transparent
            lblPasswordBaru.Location = New Point(22, 140)
            lblPasswordBaru.Name = "lblPasswordBaru"
            lblPasswordBaru.Size = New Size(106, 19)
            lblPasswordBaru.TabIndex = 4
            lblPasswordBaru.Text = "Password Baru"

            txtPasswordBaru.Location = New Point(22, 162)
            txtPasswordBaru.Name = "txtPasswordBaru"
            txtPasswordBaru.Size = New Size(356, 25)
            txtPasswordBaru.TabIndex = 5
            txtPasswordBaru.UseSystemPasswordChar = True

            lblKonfirmasi.AutoSize = True
            lblKonfirmasi.BackColor = Color.Transparent
            lblKonfirmasi.Location = New Point(22, 198)
            lblKonfirmasi.Name = "lblKonfirmasi"
            lblKonfirmasi.Size = New Size(166, 19)
            lblKonfirmasi.TabIndex = 6
            lblKonfirmasi.Text = "Konfirmasi Password Baru"

            txtKonfirmasi.Location = New Point(22, 220)
            txtKonfirmasi.Name = "txtKonfirmasi"
            txtKonfirmasi.Size = New Size(356, 25)
            txtKonfirmasi.TabIndex = 7
            txtKonfirmasi.UseSystemPasswordChar = True

            chkTampilkan.AutoSize = True
            chkTampilkan.BackColor = Color.Transparent
            chkTampilkan.Location = New Point(22, 256)
            chkTampilkan.Name = "chkTampilkan"
            chkTampilkan.Size = New Size(146, 23)
            chkTampilkan.TabIndex = 8
            chkTampilkan.Text = "Tampilkan password"
            chkTampilkan.UseVisualStyleBackColor = False

            btnSimpan.Location = New Point(22, 298)
            btnSimpan.Name = "btnSimpan"
            btnSimpan.Size = New Size(172, 36)
            btnSimpan.TabIndex = 9
            btnSimpan.Text = "Simpan"

            btnBatal.Location = New Point(206, 298)
            btnBatal.Name = "btnBatal"
            btnBatal.Size = New Size(172, 36)
            btnBatal.TabIndex = 10
            btnBatal.Text = "Batal"

            errPassword.ContainerControl = Me

            AcceptButton = btnSimpan
            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            CancelButton = btnBatal
            ClientSize = New Size(440, 400)
            Controls.Add(pnlCard)
            Font = New Font("Segoe UI", 10.0F)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "FrmGantiPassword"
            Padding = New Padding(16)
            StartPosition = FormStartPosition.CenterParent
            Text = "Medika — Ganti Password"

            CType(errPassword, ComponentModel.ISupportInitialize).EndInit()
            pnlCard.ResumeLayout(False)
            pnlCard.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlCard As RoundedPanel
        Friend WithEvents lblJudul As Label
        Friend WithEvents lblAkun As Label
        Friend WithEvents lblPasswordLama As Label
        Friend WithEvents txtPasswordLama As TextBox
        Friend WithEvents lblPasswordBaru As Label
        Friend WithEvents txtPasswordBaru As TextBox
        Friend WithEvents lblKonfirmasi As Label
        Friend WithEvents txtKonfirmasi As TextBox
        Friend WithEvents chkTampilkan As CheckBox
        Friend WithEvents btnSimpan As Guna2Button
        Friend WithEvents btnBatal As Guna2Button
        Friend WithEvents errPassword As ErrorProvider
    End Class
End Namespace
