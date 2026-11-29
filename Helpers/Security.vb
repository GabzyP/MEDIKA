Imports System.Security.Cryptography

Namespace Helpers
    Public Module Security
        Private Const Iterations As Integer = 120000
        Private Const SaltSize As Integer = 16
        Private Const HashSize As Integer = 32

        Public Function HashPassword(password As String) As String
            Dim salt(SaltSize - 1) As Byte
            RandomNumberGenerator.Fill(salt)
            Dim hash As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize)
            Return Convert.ToBase64String(salt) & ":" & Convert.ToBase64String(hash)
        End Function

        Public Function VerifyPassword(password As String, storedValue As String) As Boolean
            If String.IsNullOrWhiteSpace(storedValue) Then Return False
            Dim parts As String() = storedValue.Split(":"c)
            If parts.Length <> 2 Then Return False
            Try
                Dim salt As Byte() = Convert.FromBase64String(parts(0))
                Dim expected As Byte() = Convert.FromBase64String(parts(1))
                Dim actual As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expected.Length)
                Return CryptographicOperations.FixedTimeEquals(actual, expected)
            Catch ex As FormatException
                Return False
            End Try
        End Function
    End Module
End Namespace
