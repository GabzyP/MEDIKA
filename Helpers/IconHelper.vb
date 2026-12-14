Imports System.Drawing
Imports System.IO
Imports System.Reflection
Imports System.Windows.Forms
Imports FontAwesome.Sharp

Namespace Helpers
    Public Module IconHelper
        Public Enum AppIcon
            Dashboard
            Pasien
            Antrean
            Kunjungan
            Dokter
            Apotek
            Obat
            Logout
            Tambah
            Edit
            Hapus
            Cari
            Cetak
            Ekspor
            Hospital
            User
            Lock
            Petugas
            Kasir
            LayarAntrean
            GantiPassword
            Fullscreen
            Riwayat
            RekamMedis
            Backup
            Restore
            Laboratorium
            RawatInap
            Eye
            EyeSlash
        End Enum

        Public Function GetIconChar(icon As AppIcon) As IconChar
            Select Case icon
                Case AppIcon.Dashboard
                    Return IconChar.GaugeHigh
                Case AppIcon.Pasien
                    Return IconChar.Users
                Case AppIcon.Antrean
                    Return IconChar.ListOl
                Case AppIcon.Kunjungan
                    Return IconChar.Stethoscope
                Case AppIcon.Dokter
                    Return IconChar.UserDoctor
                Case AppIcon.Apotek
                    Return IconChar.PrescriptionBottleMedical
                Case AppIcon.Obat
                    Return IconChar.Pills
                Case AppIcon.Logout
                    Return IconChar.RightFromBracket
                Case AppIcon.Tambah
                    Return IconChar.Plus
                Case AppIcon.Edit
                    Return IconChar.PenToSquare
                Case AppIcon.Hapus
                    Return IconChar.TrashCan
                Case AppIcon.Cari
                    Return IconChar.MagnifyingGlass
                Case AppIcon.Cetak
                    Return IconChar.Print
                Case AppIcon.Ekspor
                    Return IconChar.FileExport
                Case AppIcon.Hospital
                    Return IconChar.Hospital
                Case AppIcon.User
                    Return IconChar.User
                Case AppIcon.Lock
                    Return IconChar.Lock
                Case AppIcon.Petugas
                    Return IconChar.UsersGear
                Case AppIcon.Kasir
                    Return IconChar.CashRegister
                Case AppIcon.LayarAntrean
                    Return IconChar.Tv
                Case AppIcon.GantiPassword
                    Return IconChar.Key
                Case AppIcon.Fullscreen
                    Return IconChar.Expand
                Case AppIcon.Riwayat
                    Return IconChar.ClockRotateLeft
                Case AppIcon.RekamMedis
                    Return IconChar.FileMedical
                Case AppIcon.Backup
                    Return IconChar.Database
                Case AppIcon.Restore
                    Return IconChar.RotateLeft
                Case AppIcon.Laboratorium
                    Return IconChar.Flask
                Case AppIcon.RawatInap
                    Return IconChar.Bed
                Case AppIcon.Eye
                    Return IconChar.Eye
                Case AppIcon.EyeSlash
                    Return IconChar.EyeSlash
                Case Else
                    Return IconChar.CircleInfo
            End Select
        End Function

        Public Function GetIconBitmap(icon As AppIcon, color As Color, Optional size As Integer = 20) As Bitmap
            Return GetIconChar(icon).ToBitmap(IconFont.Auto, size, color)
        End Function

        Public Function GetSatuanIconBitmap(satuan As String, color As Color, Optional size As Integer = 20) As Bitmap
            Dim iconChar As IconChar
            Select Case If(satuan, String.Empty).Trim().ToLowerInvariant()
                Case "tablet"
                    iconChar = IconChar.Tablets
                Case "kapsul"
                    iconChar = IconChar.Capsules
                Case "sirup", "botol"
                    iconChar = IconChar.PrescriptionBottleMedical
                Case "sachet"
                    iconChar = IconChar.PrescriptionBottle
                Case "pcs"
                    iconChar = IconChar.BriefcaseMedical
                Case Else
                    iconChar = IconChar.Pills
            End Select
            Return iconChar.ToBitmap(IconFont.Auto, size, color)
        End Function

        Public Function GetSatuanAssetImage(satuan As String) As Image
            Dim fileName As String
            Select Case If(satuan, String.Empty).Trim().ToLowerInvariant()
                Case "tablet"
                    fileName = "obat_tablet.png"
                Case "kapsul"
                    fileName = "obat_kapsul.png"
                Case "sirup", "botol"
                    fileName = "obat_sirup.png"
                Case "sachet"
                    fileName = "obat_sachet.png"
                Case "pcs"
                    fileName = "obat_pcs.png"
                Case Else
                    fileName = "obat_kapsul.png"
            End Select

            Dim img As Image = LoadAssetImage(fileName)
            If img IsNot Nothing Then Return img
            Return GetSatuanIconBitmap(satuan, Theme.WarnaUtama, 44)
        End Function

        Private Function OpenEmbeddedResource(fileName As String) As Stream
            If String.IsNullOrWhiteSpace(fileName) Then Return Nothing
            Dim asm As Assembly = Assembly.GetExecutingAssembly()
            Dim suffix As String = "." & fileName
            For Each resName As String In asm.GetManifestResourceNames()
                If resName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(resName, fileName, StringComparison.OrdinalIgnoreCase) Then
                    Return asm.GetManifestResourceStream(resName)
                End If
            Next
            Return Nothing
        End Function

        Public Function GetAppIcon() As System.Drawing.Icon
            Try
                Dim icoPath As String = Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico")
                If File.Exists(icoPath) Then
                    Return New System.Drawing.Icon(icoPath)
                End If

                Using resStream As Stream = OpenEmbeddedResource("app.ico")
                    If resStream Is Nothing Then Return Nothing
                    Using ms As New MemoryStream()
                        resStream.CopyTo(ms)
                        ms.Position = 0
                        Return New System.Drawing.Icon(ms)
                    End Using
                End Using
            Catch ex As Exception
                AppLogger.LogError("IconHelper.GetAppIcon", ex)
                Return Nothing
            End Try
        End Function

        Public Function LoadAssetImage(fileName As String) As Image
            Try
                Dim bytes As Byte() = Nothing
                Dim assetPath As String = Path.Combine(AppContext.BaseDirectory, "Assets", fileName)
                If File.Exists(assetPath) Then
                    bytes = File.ReadAllBytes(assetPath)
                Else
                    Using resStream As Stream = OpenEmbeddedResource(fileName)
                        If resStream IsNot Nothing Then
                            Using msCopy As New MemoryStream()
                                resStream.CopyTo(msCopy)
                                bytes = msCopy.ToArray()
                            End Using
                        End If
                    End Using
                End If

                If bytes Is Nothing OrElse bytes.Length = 0 Then Return Nothing

                Using ms As New MemoryStream(bytes)
                    Using temp As Image = Image.FromStream(ms)
                        Return New Bitmap(temp)
                    End Using
                End Using
            Catch ex As Exception
                AppLogger.LogError("IconHelper.LoadAssetImage", ex)
                Return Nothing
            End Try
        End Function
    End Module
End Namespace
