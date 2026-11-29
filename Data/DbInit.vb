Imports Microsoft.Data.Sqlite

Namespace Data
    Public Module DbInit
        Public Sub InitializeDatabase()
            Dim schema As String = "PRAGMA foreign_keys = ON;" &
                "CREATE TABLE IF NOT EXISTS tb_pasien (id_pasien INTEGER PRIMARY KEY AUTOINCREMENT, no_rm TEXT NOT NULL UNIQUE, nik TEXT NOT NULL, nama_pasien TEXT NOT NULL, tgl_lahir TEXT NOT NULL, jenis_kelamin TEXT NOT NULL CHECK (jenis_kelamin IN ('Laki-laki','Perempuan')), alamat TEXT, no_hp TEXT);" &
                "CREATE TABLE IF NOT EXISTS tb_antrean (id_antrean INTEGER PRIMARY KEY AUTOINCREMENT, id_pasien INTEGER NOT NULL REFERENCES tb_pasien(id_pasien) ON DELETE RESTRICT, no_antrean TEXT NOT NULL, tgl_antrean TEXT NOT NULL, poli_tujuan TEXT NOT NULL, status_antrean TEXT NOT NULL DEFAULT 'Menunggu' CHECK (status_antrean IN ('Menunggu','Diperiksa','Selesai','Batal')), UNIQUE (tgl_antrean, poli_tujuan, no_antrean));" &
                "CREATE TABLE IF NOT EXISTS tb_kunjungan (id_kunjungan INTEGER PRIMARY KEY AUTOINCREMENT, id_antrean INTEGER NOT NULL UNIQUE REFERENCES tb_antrean(id_antrean) ON DELETE RESTRICT, id_pasien INTEGER NOT NULL REFERENCES tb_pasien(id_pasien) ON DELETE RESTRICT, tgl_kunjungan TEXT NOT NULL, keluhan TEXT NOT NULL, diagnosa TEXT NOT NULL, tindakan TEXT, biaya REAL NOT NULL DEFAULT 0 CHECK (biaya >= 0));" &
                "CREATE TABLE IF NOT EXISTS tb_petugas (id_petugas INTEGER PRIMARY KEY AUTOINCREMENT, username TEXT NOT NULL UNIQUE, password_hash TEXT NOT NULL, nama_lengkap TEXT NOT NULL);" &
                "CREATE INDEX IF NOT EXISTS idx_antrean_tgl ON tb_antrean(tgl_antrean, poli_tujuan);" &
                "CREATE INDEX IF NOT EXISTS idx_kunjungan_tgl ON tb_kunjungan(tgl_kunjungan);" &
                "CREATE INDEX IF NOT EXISTS idx_pasien_nama ON tb_pasien(nama_pasien);"

            Using connection As SqliteConnection = Db.GetConnection(), command As SqliteCommand = connection.CreateCommand()
                command.CommandText = schema
                command.ExecuteNonQuery()
            End Using

            Dim staffCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_petugas;"))
            If staffCount = 0 Then
                Db.ExecuteNonQuery("INSERT INTO tb_petugas (username, password_hash, nama_lengkap) VALUES (@username, @hash, @nama);",
                    New Dictionary(Of String, Object) From {
                        {"@username", "admin"},
                        {"@hash", Helpers.Security.HashPassword("admin123")},
                        {"@nama", "Administrator Klinik"}
                    })
            End If

            Dim patientCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_pasien;"))
            If patientCount = 0 Then
                Dim samples As Object(,) = {
                    {"RM-2026-0001", "3201010101010001", "Siti Aminah", "1985-04-12", "Perempuan", "Jl. Melati No. 1", "081234567801"},
                    {"RM-2026-0002", "3201010101010002", "Budi Santoso", "1979-08-25", "Laki-laki", "Jl. Mawar No. 2", "081234567802"},
                    {"RM-2026-0003", "3201010101010003", "Dewi Lestari", "1992-11-03", "Perempuan", "Jl. Kenanga No. 3", "081234567803"},
                    {"RM-2026-0004", "3201010101010004", "Agus Setiawan", "2000-02-17", "Laki-laki", "Jl. Anggrek No. 4", "081234567804"},
                    {"RM-2026-0005", "3201010101010005", "Rina Puspita", "1998-06-30", "Perempuan", "Jl. Dahlia No. 5", "081234567805"}
                }
                For index As Integer = 0 To samples.GetLength(0) - 1
                    Db.ExecuteNonQuery("INSERT INTO tb_pasien (no_rm, nik, nama_pasien, tgl_lahir, jenis_kelamin, alamat, no_hp) VALUES (@rm, @nik, @nama, @lahir, @jk, @alamat, @hp);",
                        New Dictionary(Of String, Object) From {
                            {"@rm", samples(index, 0)}, {"@nik", samples(index, 1)}, {"@nama", samples(index, 2)},
                            {"@lahir", samples(index, 3)}, {"@jk", samples(index, 4)}, {"@alamat", samples(index, 5)}, {"@hp", samples(index, 6)}
                        })
                Next
            End If
        End Sub
    End Module
End Namespace
