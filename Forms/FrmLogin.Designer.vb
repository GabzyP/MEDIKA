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
            lblJudul = New Label()
            lblSubJudul = New Label()
            lblUsername = New Label()
            lblPassword = New Label()
            txtUsername = New TextBox()
            txtPassword = New TextBox()
            chkTampilkanPassword = New CheckBox()
            btnLogin = New Button()
            btnKeluar = New Button()
            errLogin = New ErrorProvider(components)
            CType(errLogin, ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()
            lblJudul.AutoSize = True
            lblJudul.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
            lblJudul.Location = New Point(34, 24)
            lblJudul.Name = "lblJudul"
            lblJudul.Size = New Size(245, 32)
            lblJudul.TabIndex = 0
            lblJudul.Text = "Klinik Rawat Jalan"
            lblSubJudul.AutoSize = True
            lblSubJudul.Location = New Point(36, 61)
            lblSubJudul.Name = "lblSubJudul"
            lblSubJudul.Size = New Size(177, 19)
            lblSubJudul.TabIndex = 1
            lblSubJudul.Text = "Silakan masuk ke akun Anda"
            lblUsername.AutoSize = True
            lblUsername.Location = New Point(36, 103)
            lblUsername.Name = "lblUsername"
            lblUsername.Size = New Size(67, 19)
            lblUsername.TabIndex = 2
            lblUsername.Text = "Username"
            txtUsername.Location = New Point(40, 126)
            txtUsername.Name = "txtUsername"
            txtUsername.Size = New Size(290, 25)
            txtUsername.TabIndex = 3
            lblPassword.AutoSize = True
            lblPassword.Location = New Point(36, 164)
            lblPassword.Name = "lblPassword"
            lblPassword.Size = New Size(63, 19)
            lblPassword.TabIndex = 4
            lblPassword.Text = "Password"
            txtPassword.Location = New Point(40, 187)
            txtPassword.Name = "txtPassword"
            txtPassword.Size = New Size(290, 25)
            txtPassword.TabIndex = 5
            txtPassword.UseSystemPasswordChar = True
            chkTampilkanPassword.AutoSize = True
            chkTampilkanPassword.Location = New Point(40, 220)
            chkTampilkanPassword.Name = "chkTampilkanPassword"
            chkTampilkanPassword.Size = New Size(136, 23)
            chkTampilkanPassword.TabIndex = 6
            chkTampilkanPassword.Text = "Tampilkan password"
            chkTampilkanPassword.UseVisualStyleBackColor = True
            btnLogin.Location = New Point(40, 258)
            btnLogin.Name = "btnLogin"
            btnLogin.Size = New Size(138, 38)
            btnLogin.TabIndex = 7
            btnLogin.Text = "Masuk"
            btnLogin.UseVisualStyleBackColor = True
            btnKeluar.Location = New Point(192, 258)
            btnKeluar.Name = "btnKeluar"
            btnKeluar.Size = New Size(138, 38)
            btnKeluar.TabIndex = 8
            btnKeluar.Text = "Keluar"
            btnKeluar.UseVisualStyleBackColor = True
            errLogin.ContainerControl = Me
            AcceptButton = btnLogin
            AutoScaleDimensions = New SizeF(7.0F, 17.0F)
            AutoScaleMode = AutoScaleMode.Font
            CancelButton = btnKeluar
            ClientSize = New Size(370, 327)
            Controls.Add(btnKeluar)
            Controls.Add(btnLogin)
            Controls.Add(chkTampilkanPassword)
            Controls.Add(txtPassword)
            Controls.Add(lblPassword)
            Controls.Add(txtUsername)
            Controls.Add(lblUsername)
            Controls.Add(lblSubJudul)
            Controls.Add(lblJudul)
            Font = New Font("Segoe UI", 10.0F)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "FrmLogin"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Masuk - Klinik Rawat Jalan"
            CType(errLogin, ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
            PerformLayout()
        End Sub

        Friend WithEvents lblJudul As Label
        Friend WithEvents lblSubJudul As Label
        Friend WithEvents lblUsername As Label
        Friend WithEvents lblPassword As Label
        Friend WithEvents txtUsername As TextBox
        Friend WithEvents txtPassword As TextBox
        Friend WithEvents chkTampilkanPassword As CheckBox
        Friend WithEvents btnLogin As Button
        Friend WithEvents btnKeluar As Button
        Friend WithEvents errLogin As ErrorProvider
    End Class
End Namespace
