Imports KlinikRawatJalan.Data
Imports KlinikRawatJalan.Forms

Public Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.SetDefaultFont(Helpers.Theme.FontBiasa)
        DbInit.InitializeDatabase()
        Using login As New FrmLogin()
            If login.ShowDialog() = DialogResult.OK Then
                Application.Run(New FrmMain())
            End If
        End Using
    End Sub
End Module
