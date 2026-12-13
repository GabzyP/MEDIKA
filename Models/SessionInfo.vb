Namespace Models
    Public Module SessionInfo
        Public Property IdPetugas As Integer
        Public Property Username As String = String.Empty
        Public Property NamaPetugas As String = String.Empty
        Public Property Role As String = String.Empty

        Public Function BolehAkses(menu As String) As Boolean
            If String.IsNullOrWhiteSpace(Role) OrElse String.IsNullOrWhiteSpace(menu) Then Return False

            Dim roleNorm As String = Role.Trim()
            Dim menuNorm As String = menu.Trim()

            If String.Equals(roleNorm, "Admin", StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If

            If String.Equals(roleNorm, "Perawat", StringComparison.OrdinalIgnoreCase) Then
                Select Case menuNorm.ToLowerInvariant()
                    Case "dashboard", "pasien", "antrean", "kunjungan", "dokter", "laboratorium", "rawatinap", "displayantrean", "gantipassword"
                        Return True
                    Case Else
                        Return False
                End Select
            End If

            If String.Equals(roleNorm, "Apoteker", StringComparison.OrdinalIgnoreCase) Then
                Select Case menuNorm.ToLowerInvariant()
                    Case "dashboard", "obat", "apotek", "kasir", "gantipassword"
                        Return True
                    Case Else
                        Return False
                End Select
            End If

            Return False
        End Function
    End Module
End Namespace
