Imports System.Globalization
Imports System.IO

Namespace Helpers
    Public Module AppLogger
        Private ReadOnly _logLock As New Object()

        Public Sub LogError(context As String, ex As Exception)
            If ex Is Nothing Then Return
            Try
                Dim logDir As String = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Medika",
                    "logs")
                Directory.CreateDirectory(logDir)
                Dim logPath As String = Path.Combine(logDir, "app.log")
                Dim timestamp As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                Dim entry As String = $"[{timestamp}] [{context}]{Environment.NewLine}{ex}{Environment.NewLine}{New String("-"c, 60)}{Environment.NewLine}"
                SyncLock _logLock
                    File.AppendAllText(logPath, entry)
                End SyncLock
            Catch
                ' Fail-safe: jangan lempar exception jika penulisan log gagal
            End Try
        End Sub
    End Module
End Namespace
