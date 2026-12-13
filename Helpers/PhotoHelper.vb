Imports System.Drawing
Imports System.IO

Namespace Helpers
    Public Module PhotoHelper
        Public Const ImageFileFilter As String = "File Gambar (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp"

        Private ReadOnly AllowedExtensions As String() = {".jpg", ".jpeg", ".png", ".bmp", ".webp"}

        Private Function GetAppDataRoot() As String
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Medika")
        End Function

        Private Function ResolveFullPath(relativePath As String) As String
            If String.IsNullOrWhiteSpace(relativePath) Then Return String.Empty
            Dim root As String = Path.GetFullPath(GetAppDataRoot())
            Dim combined As String = Path.GetFullPath(Path.Combine(root, relativePath.Trim()))
            If Not combined.StartsWith(root & Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) Then
                Return String.Empty
            End If
            Return combined
        End Function

        Public Function SavePhoto(sourceFilePath As String, category As String) As String
            If String.IsNullOrWhiteSpace(sourceFilePath) OrElse Not File.Exists(sourceFilePath) Then
                Throw New FileNotFoundException("File foto sumber tidak ditemukan.", sourceFilePath)
            End If

            Dim ext As String = Path.GetExtension(sourceFilePath).ToLowerInvariant()
            If Not AllowedExtensions.Contains(ext) Then
                Throw New ArgumentException("Format file gambar tidak didukung. Gunakan JPG, PNG, BMP, atau WEBP.")
            End If

            Dim safeCategory As String = If(String.IsNullOrWhiteSpace(category), "umum", Path.GetFileName(category.Trim()).ToLowerInvariant())
            Dim targetDir As String = Path.Combine(GetAppDataRoot(), "photos", safeCategory)
            Directory.CreateDirectory(targetDir)

            Dim fileName As String = Guid.NewGuid().ToString("N") & ext
            Dim destinationPath As String = Path.Combine(targetDir, fileName)
            File.Copy(sourceFilePath, destinationPath, True)

            Return Path.Combine("photos", safeCategory, fileName)
        End Function

        Public Function LoadPhoto(relativePath As String) As Image
            Dim fullPath As String = ResolveFullPath(relativePath)
            If String.IsNullOrEmpty(fullPath) Then Return Nothing
            Return LoadPhotoFromFile(fullPath)
        End Function

        Public Function LoadPhotoFromFile(fullFilePath As String) As Image
            If String.IsNullOrWhiteSpace(fullFilePath) OrElse Not File.Exists(fullFilePath) Then Return Nothing
            Try
                Dim bytes As Byte() = File.ReadAllBytes(fullFilePath)
                Using ms As New MemoryStream(bytes)
                    Using temp As Image = Image.FromStream(ms)
                        Return New Bitmap(temp)
                    End Using
                End Using
            Catch ex As Exception
                AppLogger.LogError("PhotoHelper.LoadPhotoFromFile", ex)
                Return Nothing
            End Try
        End Function

        Public Sub DeletePhotoIfExists(relativePath As String)
            Try
                Dim fullPath As String = ResolveFullPath(relativePath)
                If Not String.IsNullOrEmpty(fullPath) AndAlso File.Exists(fullPath) Then
                    File.Delete(fullPath)
                End If
            Catch ex As Exception
                AppLogger.LogError("PhotoHelper.DeletePhotoIfExists", ex)
            End Try
        End Sub
    End Module
End Namespace
