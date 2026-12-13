Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.IO

Namespace Data
    Public Module Db
        Private ReadOnly _initLock As New Object()
        Private _pathInitialized As Boolean = False

        Private ReadOnly _dbDirectory As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Medika")

        Private ReadOnly _dbPath As String = Path.Combine(_dbDirectory, "klinik.db")
        Private ReadOnly _connectionString As String = $"Data Source={_dbPath};"

        Private Sub EnsureDatabaseLocation()
            If _pathInitialized Then Return
            SyncLock _initLock
                If _pathInitialized Then Return
                Directory.CreateDirectory(_dbDirectory)
                Dim legacyPath As String = Path.Combine(Application.StartupPath, "klinik.db")
                If File.Exists(legacyPath) AndAlso Not File.Exists(_dbPath) Then
                    File.Copy(legacyPath, _dbPath)
                End If
                _pathInitialized = True
            End SyncLock
        End Sub

        Public Function GetConnection() As SqliteConnection
            EnsureDatabaseLocation()
            Dim connection As New SqliteConnection(_connectionString)
            connection.Open()
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "PRAGMA foreign_keys = ON; PRAGMA journal_mode = WAL; PRAGMA busy_timeout = 5000;"
                command.ExecuteNonQuery()
            End Using
            Return connection
        End Function

        Public Function GetTable(sql As String, Optional parameters As IDictionary(Of String, Object) = Nothing) As DataTable
            Using connection As SqliteConnection = GetConnection(), command As SqliteCommand = connection.CreateCommand()
                command.CommandText = sql
                AddParameters(command, parameters)
                Using reader As SqliteDataReader = command.ExecuteReader()
                    Dim table As New DataTable()
                    For index As Integer = 0 To reader.FieldCount - 1
                        table.Columns.Add(reader.GetName(index), reader.GetFieldType(index))
                    Next
                    While reader.Read()
                        Dim values(reader.FieldCount - 1) As Object
                        reader.GetValues(values)
                        table.Rows.Add(values)
                    End While
                    Return table
                End Using
            End Using
        End Function

        Public Function ExecuteNonQuery(sql As String, Optional parameters As IDictionary(Of String, Object) = Nothing, Optional transaction As SqliteTransaction = Nothing) As Integer
            If transaction IsNot Nothing Then
                Using command As SqliteCommand = transaction.Connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText = sql
                    AddParameters(command, parameters)
                    Return command.ExecuteNonQuery()
                End Using
            End If

            Using connection As SqliteConnection = GetConnection(), command As SqliteCommand = connection.CreateCommand()
                command.CommandText = sql
                AddParameters(command, parameters)
                Return command.ExecuteNonQuery()
            End Using
        End Function

        Public Function ExecuteScalar(sql As String, Optional parameters As IDictionary(Of String, Object) = Nothing, Optional transaction As SqliteTransaction = Nothing) As Object
            If transaction IsNot Nothing Then
                Using command As SqliteCommand = transaction.Connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText = sql
                    AddParameters(command, parameters)
                    Return command.ExecuteScalar()
                End Using
            End If

            Using connection As SqliteConnection = GetConnection(), command As SqliteCommand = connection.CreateCommand()
                command.CommandText = sql
                AddParameters(command, parameters)
                Return command.ExecuteScalar()
            End Using
        End Function

        Private Sub AddParameters(command As SqliteCommand, parameters As IDictionary(Of String, Object))
            If parameters Is Nothing Then Return
            For Each item As KeyValuePair(Of String, Object) In parameters
                command.Parameters.AddWithValue(item.Key, If(item.Value, DBNull.Value))
            Next
        End Sub
    End Module
End Namespace
