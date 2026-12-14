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
                Dim legacyPath As String = Path.Combine(AppContext.BaseDirectory, "klinik.db")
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

        Public Sub BackupDatabase(destinationPath As String)
            If String.IsNullOrWhiteSpace(destinationPath) Then
                Throw New ArgumentException("Lokasi file backup tidak valid.", NameOf(destinationPath))
            End If

            EnsureDatabaseLocation()
            Dim fullDest As String = Path.GetFullPath(destinationPath)
            Dim fullSource As String = Path.GetFullPath(_dbPath)
            If String.Equals(fullDest, fullSource, StringComparison.OrdinalIgnoreCase) Then
                Throw New InvalidOperationException("Lokasi backup tidak boleh sama dengan file database aktif.")
            End If

            Dim destDir As String = Path.GetDirectoryName(fullDest)
            If Not String.IsNullOrEmpty(destDir) Then
                Directory.CreateDirectory(destDir)
            End If

            If File.Exists(fullDest) Then File.Delete(fullDest)
            If File.Exists(fullDest & "-wal") Then File.Delete(fullDest & "-wal")
            If File.Exists(fullDest & "-shm") Then File.Delete(fullDest & "-shm")

            Using sourceConn As SqliteConnection = GetConnection()
                Using destConn As New SqliteConnection($"Data Source={fullDest};Pooling=False;")
                    destConn.Open()
                    sourceConn.BackupDatabase(destConn)
                End Using
            End Using
        End Sub

        Public Sub RestoreDatabase(sourcePath As String)
            If String.IsNullOrWhiteSpace(sourcePath) OrElse Not File.Exists(sourcePath) Then
                Throw New FileNotFoundException("File database backup tidak ditemukan.", sourcePath)
            End If

            EnsureDatabaseLocation()
            Dim fullSource As String = Path.GetFullPath(sourcePath)
            Dim fullTarget As String = Path.GetFullPath(_dbPath)
            If String.Equals(fullSource, fullTarget, StringComparison.OrdinalIgnoreCase) Then
                Throw New InvalidOperationException("File sumber tidak boleh sama dengan file database aktif.")
            End If

            ' Validasi file sumber adalah SQLite valid yang memiliki tabel tb_petugas dan tb_pasien
            Using testConn As New SqliteConnection($"Data Source={fullSource};Mode=ReadOnly;Pooling=False;")
                testConn.Open()
                Using cmd As SqliteCommand = testConn.CreateCommand()
                    cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name IN ('tb_petugas', 'tb_pasien');"
                    Dim foundTables As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If foundTables < 2 Then
                        Throw New InvalidOperationException("File yang dipilih bukan backup database MEDIKA yang valid (tabel tb_petugas atau tb_pasien tidak ditemukan).")
                    End If
                End Using
            End Using

            SqliteConnection.ClearAllPools()

            Dim tempBackupPath As String = _dbPath & ".bak_temp"
            Dim hasTempBackup As Boolean = False
            If File.Exists(_dbPath) Then
                File.Copy(_dbPath, tempBackupPath, True)
                hasTempBackup = True
            End If

            Dim walPath As String = _dbPath & "-wal"
            Dim shmPath As String = _dbPath & "-shm"

            Try
                If File.Exists(walPath) Then File.Delete(walPath)
                If File.Exists(shmPath) Then File.Delete(shmPath)

                File.Copy(fullSource, _dbPath, True)
                DbInit.InitializeDatabase()

                If hasTempBackup AndAlso File.Exists(tempBackupPath) Then
                    File.Delete(tempBackupPath)
                End If
            Catch ex As Exception
                Helpers.AppLogger.LogError("Db.RestoreDatabase", ex)
                SqliteConnection.ClearAllPools()
                If File.Exists(walPath) Then File.Delete(walPath)
                If File.Exists(shmPath) Then File.Delete(shmPath)
                If hasTempBackup AndAlso File.Exists(tempBackupPath) Then
                    File.Copy(tempBackupPath, _dbPath, True)
                    File.Delete(tempBackupPath)
                End If
                Throw
            End Try
        End Sub
    End Module
End Namespace
