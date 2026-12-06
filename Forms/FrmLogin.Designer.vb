Imports Guna.UI2.WinForms
Imports KlinikRawatJalan.Controls

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmLogin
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
            pnlBrand = New Panel()
            picBrandIcon = New PictureBox()
            lblBrandName = New Label()
            lblBrandTagline = New Label()
            pnlForm = New Panel()
            pnlCard = New RoundedPanel()
            lblJudul = New Label()
            lblSubJudul = New Label()
            lblUsername = New Label()
            txtUsername = New Guna2TextBox()
            lblPassword = New Label()
            txtPassword = New Guna2TextBox()
            chkTampilkanPassword = New CheckBox()
            btnLogin = New Guna2Button()
            btnKeluar = New Guna2Button()
            errLogin = New ErrorProvider(components)
            CType(picBrandIcon, ComponentModel.ISupportInitialize).BeginInit()
            CType(errLogin, ComponentModel.ISupportInitialize).BeginInit()
            pnlBrand.SuspendLayout()
            pnlForm.SuspendLayout()
            pnlCard.SuspendLayout()
            SuspendLayout()

            ' pnlBrand
            pnlBrand.Controls.Add(lblBrandTagline)
            pnlBrand.Controls.Add(lblBrandName)
            pnlBrand.Controls.Add(picBrandIcon)
            pnlBrand.Dock = DockStyle.Left
            pnlBrand.Name = "pnlBrand"
            pnlBrand.Size = New Size(280, 420)
            pnlBrand.TabIndex = 0

            ' picBrandIcon
            picBrandIcon.BackColor = Color.Transparent
            picBrandIcon.Location = New Point(96, 118)
            picBrandIcon.Name = "picBrandIcon"
            picBrandIcon.Size = New Size(88, 88)
            picBrandIcon.SizeMode = PictureBoxSizeMode.CenterImage
            picBrandIcon.TabIndex = 0
            picBrandIcon.TabStop = False

            ' lblBrandName
            lblBrandName.AutoSize = False
            lblBrandName.ForeColor = Color.White
            lblBrandName.Location = New Point(16, 214)
            lblBrandName.Name = "lblBrandName"
            lblBrandName.Size = New Size(248, 38)
            lblBrandName.TabIndex = 1
            lblBrandName.Text = "Medika"
            lblBrandName.TextAlign = ContentAlignment.MiddleCenter

            ' lblBrandTagline
            lblBrandTagline.AutoSize = False
            lblBrandTagline.Location = New Point(16, 254)
            lblBrandTagline.Name = "lblBrandTagline"
            lblBrandTagline.Size = New Size(248, 24)
            lblBrandTagline.TabIndex = 2
            lblBrandTagline.Text = "Rumah Sakit & Apotek"
            lblBrandTagline.TextAlign = ContentAlignment.MiddleCenter

            ' pnlForm
            pnlForm.Controls.Add(pnlCard)
            pnlForm.Dock = DockStyle.Fill
            pnlForm.Name = "pnlForm"
            pnlForm.Padding = New Padding(24)
            pnlForm.Size = New Size(420, 420)
            pnlForm.TabIndex = 1

            ' pnlCard
            pnlCard.Controls.Add(btnKeluar)
            pnlCard.Controls.Add(btnLogin)
            pnlCard.Controls.Add(chkTampilkanPassword)
            pnlCard.Controls.Add(txtPassword)
            pnlCard.Controls.Add(lblPassword)
            pnlCard.Controls.Add(txtUsername)
            pnlCard.Controls.Add(lblUsername)
            pnlCard.Controls.Add(lblSubJudul)
            pnlCard.Controls.Add(lblJudul)
            pnlCard.Dock = DockStyle.Fill
            pnlCard.Name = "pnlCard"
            pnlCard.Padding = New Padding(24)
            pnlCard.Size = New Size(372, 372)
            pnlCard.TabIndex = 0

            ' lblJudul
            lblJudul.AutoSize = True
            lblJudul.BackColor = Color.Transparent
            lblJudul.Location = New Point(28, 24)
            lblJudul.Name = "lblJudul"
            lblJudul.Size = New Size(82, 30)
            lblJudul.TabIndex = 0
            lblJudul.Text = "Masuk"

            ' lblSubJudul
            lblSubJudul.AutoSize = True
            lblSubJudul.BackColor = Color.Transparent
            lblSubJudul.Location = New Point(30, 56)
            lblSubJudul.Name = "lblSubJudul"
            lblSubJudul.Size = New Size(88, 17)
            lblSubJudul.TabIndex = 1
            lblSubJudul.Text = "Akun Petugas"

            ' lblUsername
            lblUsername.AutoSize = True
            lblUsername.BackColor = Color.Transparent
            lblUsername.Location = New Point(28, 92)
            lblUsername.Name = "lblUsername"
            lblUsername.Size = New Size(72, 19)
            lblUsername.TabIndex = 2
            lblUsername.Text = "Username"

            ' txtUsername
            txtUsername.IconLeftSize = New Size(16, 16)
            txtUsername.IconLeftOffset = New Point(8, 0)
            txtUsername.Location = New Point(28, 116)
            txtUsername.Name = "txtUsername"
            txtUsername.Size = New Size(314, 38)
            txtUsername.TabIndex = 3

            ' lblPassword
            lblPassword.AutoSize = True
            lblPassword.BackColor = Color.Transparent
            lblPassword.Location = New Point(28, 168)
            lblPassword.Name = "lblPassword"
            lblPassword.Size = New Size(68, 19)
            lblPassword.TabIndex = 4
            lblPassword.Text = "Password"

            ' txtPassword
            txtPassword.IconLeftSize = New Size(16, 16)
            txtPassword.IconLeftOffset = New Point(8, 0)
            txtPassword.Location = New Point(28, 192)
            txtPassword.Name = "txtPassword"
            txtPassword.Size = New Size(314, 38)
            txtPassword.TabIndex = 5
            txtPassword.UseSystemPasswordChar = True

            ' chkTampilkanPassword
            chkTampilkanPassword.AutoSize = True
            chkTampilkanPassword.BackColor = Color.Transparent
            chkTampilkanPassword.Location = New Point(28, 242)
            chkTampilkanPassword.Name = "chkTampilkanPassword"
            chkTampilkanPassword.Size = New Size(140, 21)
            chkTampilkanPassword.TabIndex = 6
            chkTampilkanPassword.Text = "Tampilkan password"
            chkTampilkanPassword.UseVisualStyleBackColor = False

            ' btnLogin
            btnLogin.Location = New Point(28, 286)
            btnLogin.Name = "btnLogin"
            btnLogin.Size = New Size(150, 38)
            btnLogin.TabIndex = 7
            btnLogin.Text = "Masuk"

            ' btnKeluar
            btnKeluar.Location = New Point(192, 286)
            btnKeluar.Name = "btnKeluar"
            btnKeluar.Size = New Size(150, 38)
            btnKeluar.TabIndex = 8
            btnKeluar.Text = "Keluar"

            ' errLogin
            errLogin.ContainerControl = Me

            ' FrmLogin
            AcceptButton = btnLogin
            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            CancelButton = btnKeluar
            ClientSize = New Size(700, 420)
            Controls.Add(pnlForm)
            Controls.Add(pnlBrand)
            Font = New Font("Segoe UI", 10.0F)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "FrmLogin"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Medika — Masuk"

            CType(picBrandIcon, ComponentModel.ISupportInitialize).EndInit()
            CType(errLogin, ComponentModel.ISupportInitialize).EndInit()
            pnlCard.ResumeLayout(False)
            pnlCard.PerformLayout()
            pnlForm.ResumeLayout(False)
            pnlBrand.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlBrand As Panel
        Friend WithEvents picBrandIcon As PictureBox
        Friend WithEvents lblBrandName As Label
        Friend WithEvents lblBrandTagline As Label
        Friend WithEvents pnlForm As Panel
        Friend WithEvents pnlCard As RoundedPanel
        Friend WithEvents lblJudul As Label
        Friend WithEvents lblSubJudul As Label
        Friend WithEvents lblUsername As Label
        Friend WithEvents lblPassword As Label
        Friend WithEvents txtUsername As Guna2TextBox
        Friend WithEvents txtPassword As Guna2TextBox
        Friend WithEvents chkTampilkanPassword As CheckBox
        Friend WithEvents btnLogin As Guna2Button
        Friend WithEvents btnKeluar As Guna2Button
        Friend WithEvents errLogin As ErrorProvider
    End Class
End Namespace
