Namespace Helpers
    Public Module PoliHelper
        Public Const Umum As String = "Umum"
        Public Const Gigi As String = "Gigi"
        Public Const Anak As String = "Anak"
        Public Const Kia As String = "KIA"
        Public Const PenyakitDalam As String = "Penyakit Dalam"
        Public Const Mata As String = "Mata"

        Public Function GetAllPoli() As String()
            Return New String() {Umum, Gigi, Anak, Kia, PenyakitDalam, Mata}
        End Function

        Public Function GetKode(poli As String) As String
            Select Case poli
                Case Umum : Return "UM"
                Case Gigi : Return "GG"
                Case Anak : Return "AN"
                Case Kia : Return "KI"
                Case PenyakitDalam : Return "PD"
                Case Mata : Return "MT"
                Case Else : Throw New ArgumentException("Poli tidak dikenal.", NameOf(poli))
            End Select
        End Function
    End Module
End Namespace
