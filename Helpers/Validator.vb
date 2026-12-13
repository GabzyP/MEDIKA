Imports KlinikRawatJalan.Data
Imports System.Text.RegularExpressions

Namespace Helpers
    Public Module Validator
        Public Function IsRequired(value As String) As Boolean
            Return Not String.IsNullOrWhiteSpace(value)
        End Function

        Public Function IsDigitsOnly(value As String) As Boolean
            Return Not String.IsNullOrEmpty(value) AndAlso Regex.IsMatch(value, "^\d+$")
        End Function

        Public Function IsValidNik(value As String) As Boolean
            Return Regex.IsMatch(If(value, String.Empty), "^\d{16}$")
        End Function

        Public Function IsValidNoHp(value As String) As Boolean
            Return Regex.IsMatch(If(value, String.Empty), "^\+?\d{8,15}$")
        End Function

        Public Function IsDuplicateNoRm(noRm As String, Optional excludeId As Integer? = Nothing) As Boolean
            Dim sql As String = "SELECT COUNT(*) FROM tb_pasien WHERE no_rm = @rm"
            Dim parameters As New Dictionary(Of String, Object) From {{"@rm", noRm}}
            If excludeId.HasValue Then
                sql &= " AND id_pasien <> @id"
                parameters.Add("@id", excludeId.Value)
            End If
            Return Convert.ToInt32(Db.ExecuteScalar(sql, parameters)) > 0
        End Function

        Public Function IsDuplicateNik(nik As String, Optional excludeId As Integer? = Nothing) As Boolean
            Dim sql As String = "SELECT COUNT(*) FROM tb_pasien WHERE nik = @nik"
            Dim parameters As New Dictionary(Of String, Object) From {{"@nik", nik}}
            If excludeId.HasValue Then
                sql &= " AND id_pasien <> @id"
                parameters.Add("@id", excludeId.Value)
            End If
            Return Convert.ToInt32(Db.ExecuteScalar(sql, parameters)) > 0
        End Function
    End Module
End Namespace
