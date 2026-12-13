Imports Microsoft.Data.Sqlite
Imports System.Data

Namespace Data
    Public Module DbInit
        Public Sub InitializeDatabase()
            Dim schema As String = "PRAGMA foreign_keys = ON;" &
                "CREATE TABLE IF NOT EXISTS tb_pasien (id_pasien INTEGER PRIMARY KEY AUTOINCREMENT, no_rm TEXT NOT NULL UNIQUE, nik TEXT NOT NULL, nama_pasien TEXT NOT NULL, tgl_lahir TEXT NOT NULL, jenis_kelamin TEXT NOT NULL CHECK (jenis_kelamin IN ('Laki-laki','Perempuan')), alamat TEXT, no_hp TEXT);" &
                "CREATE TABLE IF NOT EXISTS tb_antrean (id_antrean INTEGER PRIMARY KEY AUTOINCREMENT, id_pasien INTEGER NOT NULL REFERENCES tb_pasien(id_pasien) ON DELETE RESTRICT, no_antrean TEXT NOT NULL, tgl_antrean TEXT NOT NULL, poli_tujuan TEXT NOT NULL, status_antrean TEXT NOT NULL DEFAULT 'Menunggu' CHECK (status_antrean IN ('Menunggu','Diperiksa','Selesai','Batal')), UNIQUE (tgl_antrean, poli_tujuan, no_antrean));" &
                "CREATE TABLE IF NOT EXISTS tb_kunjungan (id_kunjungan INTEGER PRIMARY KEY AUTOINCREMENT, id_antrean INTEGER NOT NULL UNIQUE REFERENCES tb_antrean(id_antrean) ON DELETE RESTRICT, id_pasien INTEGER NOT NULL REFERENCES tb_pasien(id_pasien) ON DELETE RESTRICT, tgl_kunjungan TEXT NOT NULL, keluhan TEXT NOT NULL, diagnosa TEXT NOT NULL, tindakan TEXT, biaya REAL NOT NULL DEFAULT 0 CHECK (biaya >= 0));" &
                "CREATE TABLE IF NOT EXISTS tb_petugas (id_petugas INTEGER PRIMARY KEY AUTOINCREMENT, username TEXT NOT NULL UNIQUE, password_hash TEXT NOT NULL, nama_lengkap TEXT NOT NULL, role TEXT NOT NULL DEFAULT 'Admin', aktif INTEGER NOT NULL DEFAULT 1);" &
                "CREATE INDEX IF NOT EXISTS idx_antrean_tgl ON tb_antrean(tgl_antrean, poli_tujuan);" &
                "CREATE INDEX IF NOT EXISTS idx_kunjungan_tgl ON tb_kunjungan(tgl_kunjungan);" &
                "CREATE INDEX IF NOT EXISTS idx_pasien_nama ON tb_pasien(nama_pasien);" &
                "CREATE TABLE IF NOT EXISTS tb_dokter (id_dokter INTEGER PRIMARY KEY AUTOINCREMENT, nama_dokter TEXT NOT NULL, poli TEXT NOT NULL, jadwal_hari TEXT, jam_mulai TEXT, jam_selesai TEXT, aktif INTEGER NOT NULL DEFAULT 1, foto_path TEXT);" &
                "CREATE TABLE IF NOT EXISTS tb_obat (id_obat INTEGER PRIMARY KEY AUTOINCREMENT, kode_obat TEXT NOT NULL UNIQUE, nama_obat TEXT NOT NULL, satuan TEXT NOT NULL, stok INTEGER NOT NULL DEFAULT 0 CHECK (stok >= 0), harga REAL NOT NULL DEFAULT 0 CHECK (harga >= 0), stok_minimum INTEGER NOT NULL DEFAULT 0, tgl_kedaluwarsa TEXT, foto_path TEXT);" &
                "CREATE TABLE IF NOT EXISTS tb_resep (id_resep INTEGER PRIMARY KEY AUTOINCREMENT, id_kunjungan INTEGER NOT NULL UNIQUE REFERENCES tb_kunjungan(id_kunjungan) ON DELETE RESTRICT, tgl_resep TEXT NOT NULL, status_resep TEXT NOT NULL DEFAULT 'Menunggu' CHECK (status_resep IN ('Menunggu','Disiapkan','Selesai','Batal')), total_harga REAL NOT NULL DEFAULT 0 CHECK (total_harga >= 0));" &
                "CREATE TABLE IF NOT EXISTS tb_resep_detail (id_detail INTEGER PRIMARY KEY AUTOINCREMENT, id_resep INTEGER NOT NULL REFERENCES tb_resep(id_resep) ON DELETE CASCADE, id_obat INTEGER NOT NULL REFERENCES tb_obat(id_obat) ON DELETE RESTRICT, jumlah INTEGER NOT NULL CHECK (jumlah > 0), harga_satuan REAL NOT NULL CHECK (harga_satuan >= 0), subtotal REAL NOT NULL CHECK (subtotal >= 0), UNIQUE (id_resep, id_obat));" &
                "CREATE TABLE IF NOT EXISTS tb_stok_log (id_log INTEGER PRIMARY KEY AUTOINCREMENT, id_obat INTEGER NOT NULL REFERENCES tb_obat(id_obat) ON DELETE RESTRICT, perubahan INTEGER NOT NULL, stok_akhir INTEGER NOT NULL, keterangan TEXT, tanggal TEXT NOT NULL);" &
                "CREATE INDEX IF NOT EXISTS idx_resep_status ON tb_resep(status_resep, tgl_resep);" &
                "CREATE INDEX IF NOT EXISTS idx_detail_resep ON tb_resep_detail(id_resep);" &
                "CREATE TABLE IF NOT EXISTS tb_pembayaran (id_pembayaran INTEGER PRIMARY KEY AUTOINCREMENT, id_kunjungan INTEGER NOT NULL UNIQUE REFERENCES tb_kunjungan(id_kunjungan) ON DELETE RESTRICT, id_resep INTEGER REFERENCES tb_resep(id_resep) ON DELETE RESTRICT, biaya_jasa REAL NOT NULL DEFAULT 0 CHECK (biaya_jasa >= 0), biaya_obat REAL NOT NULL DEFAULT 0 CHECK (biaya_obat >= 0), biaya_lab REAL NOT NULL DEFAULT 0 CHECK (biaya_lab >= 0), biaya_inap REAL NOT NULL DEFAULT 0 CHECK (biaya_inap >= 0), total_bayar REAL NOT NULL DEFAULT 0 CHECK (total_bayar >= 0), jumlah_dibayar REAL NOT NULL DEFAULT 0 CHECK (jumlah_dibayar >= 0), kembalian REAL NOT NULL DEFAULT 0 CHECK (kembalian >= 0), metode_bayar TEXT NOT NULL DEFAULT 'Tunai' CHECK (metode_bayar IN ('Tunai','QRIS','Transfer','Debit')), status_bayar TEXT NOT NULL DEFAULT 'Lunas' CHECK (status_bayar IN ('Lunas','Batal')), tgl_bayar TEXT NOT NULL, nama_petugas TEXT);" &
                "CREATE INDEX IF NOT EXISTS idx_pembayaran_tgl ON tb_pembayaran(tgl_bayar, status_bayar);" &
                "CREATE TABLE IF NOT EXISTS tb_jenis_lab (id_jenis_lab INTEGER PRIMARY KEY AUTOINCREMENT, kode_lab TEXT NOT NULL UNIQUE, nama_pemeriksaan TEXT NOT NULL, nilai_rujukan TEXT, satuan TEXT, tarif REAL NOT NULL DEFAULT 0 CHECK (tarif >= 0), aktif INTEGER NOT NULL DEFAULT 1);" &
                "CREATE TABLE IF NOT EXISTS tb_order_lab (id_order_lab INTEGER PRIMARY KEY AUTOINCREMENT, id_kunjungan INTEGER NOT NULL REFERENCES tb_kunjungan(id_kunjungan) ON DELETE RESTRICT, id_jenis_lab INTEGER NOT NULL REFERENCES tb_jenis_lab(id_jenis_lab) ON DELETE RESTRICT, tgl_order TEXT NOT NULL, status_lab TEXT NOT NULL DEFAULT 'Menunggu' CHECK (status_lab IN ('Menunggu','Diproses','Selesai','Batal')), hasil_nilai TEXT, keterangan_hasil TEXT, tarif_saat_order REAL NOT NULL DEFAULT 0 CHECK (tarif_saat_order >= 0), nama_petugas TEXT);" &
                "CREATE INDEX IF NOT EXISTS idx_order_lab_status ON tb_order_lab(status_lab, tgl_order);" &
                "CREATE INDEX IF NOT EXISTS idx_order_lab_kunjungan ON tb_order_lab(id_kunjungan);" &
                "CREATE TABLE IF NOT EXISTS tb_kamar (id_kamar INTEGER PRIMARY KEY AUTOINCREMENT, kode_kamar TEXT NOT NULL UNIQUE, nama_kamar TEXT NOT NULL, kelas TEXT NOT NULL CHECK (kelas IN ('Kelas III','Kelas II','Kelas I','VIP')), kapasitas_bed INTEGER NOT NULL DEFAULT 1 CHECK (kapasitas_bed > 0), tarif_per_hari REAL NOT NULL DEFAULT 0 CHECK (tarif_per_hari >= 0), aktif INTEGER NOT NULL DEFAULT 1);" &
                "CREATE TABLE IF NOT EXISTS tb_rawat_inap (id_rawat_inap INTEGER PRIMARY KEY AUTOINCREMENT, id_kunjungan INTEGER NOT NULL UNIQUE REFERENCES tb_kunjungan(id_kunjungan) ON DELETE RESTRICT, id_pasien INTEGER NOT NULL REFERENCES tb_pasien(id_pasien) ON DELETE RESTRICT, id_kamar INTEGER NOT NULL REFERENCES tb_kamar(id_kamar) ON DELETE RESTRICT, tgl_masuk TEXT NOT NULL, tgl_keluar TEXT, status_inap TEXT NOT NULL DEFAULT 'Dirawat' CHECK (status_inap IN ('Dirawat','Pulang','Batal')), diagnosa_masuk TEXT NOT NULL, tarif_harian REAL NOT NULL DEFAULT 0 CHECK (tarif_harian >= 0), total_biaya_inap REAL NOT NULL DEFAULT 0 CHECK (total_biaya_inap >= 0), catatan TEXT);" &
                "CREATE INDEX IF NOT EXISTS idx_rawat_inap_status ON tb_rawat_inap(status_inap, id_kamar);"

            Using connection As SqliteConnection = Db.GetConnection(), command As SqliteCommand = connection.CreateCommand()
                command.CommandText = schema
                command.ExecuteNonQuery()
                EnsureAntreanDokterColumn(connection)
                EnsurePetugasColumns(connection)
                EnsurePembayaranLabColumn(connection)
                EnsurePembayaranInapColumn(connection)
                EnsureDokterFotoColumn(connection)
                EnsureObatFotoColumn(connection)
                EnsureUniqueIndexSafe(connection, "CREATE UNIQUE INDEX IF NOT EXISTS ux_resep_detail_resep_obat ON tb_resep_detail(id_resep, id_obat);", "DbInit.ux_resep_detail_resep_obat")
                EnsureUniqueIndexSafe(connection, "CREATE UNIQUE INDEX IF NOT EXISTS ux_pasien_nik ON tb_pasien(nik);", "DbInit.ux_pasien_nik")
            End Using

            SeedPetugas()
            SeedPasien()
            SeedDokter()
            SeedObat()
            SeedJenisLab()
            SeedKamar()
        End Sub

        Private Sub EnsureAntreanDokterColumn(connection As SqliteConnection)
            Dim hasColumn As Boolean = False
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "PRAGMA table_info(tb_antrean);"
                Using reader As SqliteDataReader = command.ExecuteReader()
                    Dim nameIndex As Integer = reader.GetOrdinal("name")
                    While reader.Read()
                        If String.Equals(reader.GetString(nameIndex), "id_dokter", StringComparison.OrdinalIgnoreCase) Then
                            hasColumn = True
                            Exit While
                        End If
                    End While
                End Using
            End Using

            If Not hasColumn Then
                Using alterCommand As SqliteCommand = connection.CreateCommand()
                    alterCommand.CommandText = "ALTER TABLE tb_antrean ADD COLUMN id_dokter INTEGER REFERENCES tb_dokter(id_dokter);"
                    alterCommand.ExecuteNonQuery()
                End Using
            End If
        End Sub

        Private Sub EnsurePetugasColumns(connection As SqliteConnection)
            Dim hasRole As Boolean = False
            Dim hasAktif As Boolean = False
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "PRAGMA table_info(tb_petugas);"
                Using reader As SqliteDataReader = command.ExecuteReader()
                    Dim nameIndex As Integer = reader.GetOrdinal("name")
                    While reader.Read()
                        Dim colName As String = reader.GetString(nameIndex)
                        If String.Equals(colName, "role", StringComparison.OrdinalIgnoreCase) Then
                            hasRole = True
                        ElseIf String.Equals(colName, "aktif", StringComparison.OrdinalIgnoreCase) Then
                            hasAktif = True
                        End If
                    End While
                End Using
            End Using

            If Not hasRole Then
                Using alterCommand As SqliteCommand = connection.CreateCommand()
                    alterCommand.CommandText = "ALTER TABLE tb_petugas ADD COLUMN role TEXT NOT NULL DEFAULT 'Admin';"
                    alterCommand.ExecuteNonQuery()
                End Using
            End If

            If Not hasAktif Then
                Using alterCommand As SqliteCommand = connection.CreateCommand()
                    alterCommand.CommandText = "ALTER TABLE tb_petugas ADD COLUMN aktif INTEGER NOT NULL DEFAULT 1;"
                    alterCommand.ExecuteNonQuery()
                End Using
            End If

            Using migrateRoleCommand As SqliteCommand = connection.CreateCommand()
                migrateRoleCommand.CommandText = "UPDATE tb_petugas SET role = 'Perawat' WHERE role = 'Petugas';"
                migrateRoleCommand.ExecuteNonQuery()
            End Using
        End Sub

        Private Sub EnsurePembayaranLabColumn(connection As SqliteConnection)
            Dim hasBiayaLab As Boolean = False
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "PRAGMA table_info(tb_pembayaran);"
                Using reader As SqliteDataReader = command.ExecuteReader()
                    Dim nameIndex As Integer = reader.GetOrdinal("name")
                    While reader.Read()
                        If String.Equals(reader.GetString(nameIndex), "biaya_lab", StringComparison.OrdinalIgnoreCase) Then
                            hasBiayaLab = True
                            Exit While
                        End If
                    End While
                End Using
            End Using

            If Not hasBiayaLab Then
                Using alterCommand As SqliteCommand = connection.CreateCommand()
                    alterCommand.CommandText = "ALTER TABLE tb_pembayaran ADD COLUMN biaya_lab REAL NOT NULL DEFAULT 0;"
                    alterCommand.ExecuteNonQuery()
                End Using
            End If
        End Sub

        Private Sub EnsurePembayaranInapColumn(connection As SqliteConnection)
            Dim hasBiayaInap As Boolean = False
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "PRAGMA table_info(tb_pembayaran);"
                Using reader As SqliteDataReader = command.ExecuteReader()
                    Dim nameIndex As Integer = reader.GetOrdinal("name")
                    While reader.Read()
                        If String.Equals(reader.GetString(nameIndex), "biaya_inap", StringComparison.OrdinalIgnoreCase) Then
                            hasBiayaInap = True
                            Exit While
                        End If
                    End While
                End Using
            End Using

            If Not hasBiayaInap Then
                Using alterCommand As SqliteCommand = connection.CreateCommand()
                    alterCommand.CommandText = "ALTER TABLE tb_pembayaran ADD COLUMN biaya_inap REAL NOT NULL DEFAULT 0;"
                    alterCommand.ExecuteNonQuery()
                End Using
            End If
        End Sub

        Private Sub EnsureDokterFotoColumn(connection As SqliteConnection)
            Dim hasFotoPath As Boolean = False
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "PRAGMA table_info(tb_dokter);"
                Using reader As SqliteDataReader = command.ExecuteReader()
                    Dim nameIndex As Integer = reader.GetOrdinal("name")
                    While reader.Read()
                        If String.Equals(reader.GetString(nameIndex), "foto_path", StringComparison.OrdinalIgnoreCase) Then
                            hasFotoPath = True
                            Exit While
                        End If
                    End While
                End Using
            End Using

            If Not hasFotoPath Then
                Using alterCommand As SqliteCommand = connection.CreateCommand()
                    alterCommand.CommandText = "ALTER TABLE tb_dokter ADD COLUMN foto_path TEXT;"
                    alterCommand.ExecuteNonQuery()
                End Using
            End If
        End Sub

        Private Sub EnsureObatFotoColumn(connection As SqliteConnection)
            Dim hasFotoPath As Boolean = False
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "PRAGMA table_info(tb_obat);"
                Using reader As SqliteDataReader = command.ExecuteReader()
                    Dim nameIndex As Integer = reader.GetOrdinal("name")
                    While reader.Read()
                        If String.Equals(reader.GetString(nameIndex), "foto_path", StringComparison.OrdinalIgnoreCase) Then
                            hasFotoPath = True
                            Exit While
                        End If
                    End While
                End Using
            End Using

            If Not hasFotoPath Then
                Using alterCommand As SqliteCommand = connection.CreateCommand()
                    alterCommand.CommandText = "ALTER TABLE tb_obat ADD COLUMN foto_path TEXT;"
                    alterCommand.ExecuteNonQuery()
                End Using
            End If
        End Sub

        Private Sub EnsureUniqueIndexSafe(connection As SqliteConnection, sql As String, logContext As String)
            Try
                Using indexCommand As SqliteCommand = connection.CreateCommand()
                    indexCommand.CommandText = sql
                    indexCommand.ExecuteNonQuery()
                End Using
            Catch ex As SqliteException
                Helpers.AppLogger.LogError(logContext, ex)
            End Try
        End Sub

        Private Sub SeedPetugas()
            Dim staffCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_petugas;"))
            If staffCount > 0 Then Return

            Dim accounts As Object(,) = {
                {"admin", "admin123", "Administrator Medika", "Admin"},
                {"perawat", "perawat123", "Perawat Medika", "Perawat"},
                {"apoteker", "apoteker123", "Apoteker Medika", "Apoteker"}
            }
            For index As Integer = 0 To accounts.GetLength(0) - 1
                Db.ExecuteNonQuery("INSERT INTO tb_petugas (username, password_hash, nama_lengkap, role, aktif) VALUES (@username, @hash, @nama, @role, 1);",
                    New Dictionary(Of String, Object) From {
                        {"@username", accounts(index, 0)},
                        {"@hash", Helpers.Security.HashPassword(Convert.ToString(accounts(index, 1)))},
                        {"@nama", accounts(index, 2)},
                        {"@role", accounts(index, 3)}
                    })
            Next
        End Sub

        Private Sub SeedPasien()
            Dim patientCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_pasien;"))
            If patientCount > 0 Then Return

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
        End Sub

        Private Sub SeedDokter()
            Dim dokterCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_dokter;"))
            If dokterCount > 0 Then Return

            Dim doctors As Object(,) = {
                {"dr. Sarah Wijaya", Helpers.PoliHelper.Umum, "Senin-Jumat", "08:00", "14:00", 1},
                {"drg. Kevin Hartono", Helpers.PoliHelper.Gigi, "Senin-Kamis", "09:00", "15:00", 1},
                {"dr. Maya Putri, Sp.A", Helpers.PoliHelper.Anak, "Senin-Jumat", "08:00", "12:00", 1},
                {"dr. Rina Anggraini, Sp.OG", Helpers.PoliHelper.Kia, "Selasa-Sabtu", "09:00", "14:00", 1},
                {"dr. Budi Prasetyo, Sp.PD", Helpers.PoliHelper.PenyakitDalam, "Senin-Jumat", "13:00", "17:00", 1},
                {"dr. Dewi Sartika, Sp.M", Helpers.PoliHelper.Mata, "Rabu-Jumat", "10:00", "15:00", 1}
            }
            For index As Integer = 0 To doctors.GetLength(0) - 1
                Db.ExecuteNonQuery("INSERT INTO tb_dokter (nama_dokter, poli, jadwal_hari, jam_mulai, jam_selesai, aktif) VALUES (@nama, @poli, @hari, @mulai, @selesai, @aktif);",
                    New Dictionary(Of String, Object) From {
                        {"@nama", doctors(index, 0)}, {"@poli", doctors(index, 1)}, {"@hari", doctors(index, 2)},
                        {"@mulai", doctors(index, 3)}, {"@selesai", doctors(index, 4)}, {"@aktif", doctors(index, 5)}
                    })
            Next
        End Sub

        Private Sub SeedObat()
            Dim obatCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_obat;"))
            If obatCount > 0 Then Return

            Dim medicines As Object(,) = {
                {"OBT-001", "Paracetamol 500 mg", "Tablet", 200, 500.0R, 50, "2027-06-30"},
                {"OBT-002", "Amoxicillin 500 mg", "Kapsul", 150, 1000.0R, 40, "2027-03-31"},
                {"OBT-003", "Cetirizine 10 mg", "Tablet", 120, 500.0R, 30, "2027-09-30"},
                {"OBT-004", "Omeprazole 20 mg", "Kapsul", 90, 1500.0R, 25, "2027-01-31"},
                {"OBT-005", "Amlodipine 5 mg", "Tablet", 110, 700.0R, 30, "2027-08-31"},
                {"OBT-006", "Metformin 500 mg", "Tablet", 130, 600.0R, 30, "2027-05-31"},
                {"OBT-007", "Ibuprofen 400 mg", "Tablet", 100, 800.0R, 25, "2027-02-28"},
                {"OBT-008", "Vitamin C 500 mg", "Tablet", 160, 1000.0R, 40, "2027-10-31"},
                {"OBT-009", "Antasida", "Tablet", 140, 500.0R, 35, "2027-04-30"},
                {"OBT-010", "Salbutamol Inhaler", "Pcs", 25, 45000.0R, 8, "2027-07-31"},
                {"OBT-011", "Povidone Iodine 60 ml", "Botol", 40, 18000.0R, 10, "2027-11-30"},
                {"OBT-012", "Oralit", "Sachet", 180, 1500.0R, 50, "2027-12-31"}
            }
            For index As Integer = 0 To medicines.GetLength(0) - 1
                Db.ExecuteNonQuery("INSERT INTO tb_obat (kode_obat, nama_obat, satuan, stok, harga, stok_minimum, tgl_kedaluwarsa) VALUES (@kode, @nama, @satuan, @stok, @harga, @min, @exp);",
                    New Dictionary(Of String, Object) From {
                        {"@kode", medicines(index, 0)}, {"@nama", medicines(index, 1)}, {"@satuan", medicines(index, 2)},
                        {"@stok", medicines(index, 3)}, {"@harga", medicines(index, 4)}, {"@min", medicines(index, 5)},
                        {"@exp", medicines(index, 6)}
                    })
            Next
        End Sub

        Private Sub SeedJenisLab()
            Dim labCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_jenis_lab;"))
            If labCount > 0 Then Return

            Dim labs As Object(,) = {
                {"LAB-001", "Darah Rutin", "Hb 12–16", "g/dL", 75000.0R, 1},
                {"LAB-002", "Gula Darah Puasa", "70–100", "mg/dL", 35000.0R, 1},
                {"LAB-003", "Kolesterol Total", "< 200", "mg/dL", 45000.0R, 1},
                {"LAB-004", "Asam Urat", "3.5–7.0", "mg/dL", 40000.0R, 1},
                {"LAB-005", "Urinalisis Lengkap", "Negatif/Normal", "-", 50000.0R, 1},
                {"LAB-006", "Rapid Antigen", "Negatif", "-", 65000.0R, 1}
            }
            For index As Integer = 0 To labs.GetLength(0) - 1
                Db.ExecuteNonQuery("INSERT INTO tb_jenis_lab (kode_lab, nama_pemeriksaan, nilai_rujukan, satuan, tarif, aktif) VALUES (@kode, @nama, @rujukan, @satuan, @tarif, @aktif);",
                    New Dictionary(Of String, Object) From {
                        {"@kode", labs(index, 0)},
                        {"@nama", labs(index, 1)},
                        {"@rujukan", labs(index, 2)},
                        {"@satuan", labs(index, 3)},
                        {"@tarif", labs(index, 4)},
                        {"@aktif", labs(index, 5)}
                    })
            Next
        End Sub

        Private Sub SeedKamar()
            Dim kamarCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_kamar;"))
            If kamarCount > 0 Then Return

            Dim rooms As Object(,) = {
                {"KMR-301", "Melati 1", "Kelas III", 4, 150000.0R, 1},
                {"KMR-302", "Melati 2", "Kelas III", 4, 150000.0R, 1},
                {"KMR-201", "Anggrek 1", "Kelas II", 2, 275000.0R, 1},
                {"KMR-202", "Anggrek 2", "Kelas II", 2, 275000.0R, 1},
                {"KMR-101", "Cempaka 1", "Kelas I", 1, 450000.0R, 1},
                {"KMR-VIP1", "Flamboyan VIP", "VIP", 1, 850000.0R, 1}
            }
            For index As Integer = 0 To rooms.GetLength(0) - 1
                Db.ExecuteNonQuery("INSERT INTO tb_kamar (kode_kamar, nama_kamar, kelas, kapasitas_bed, tarif_per_hari, aktif) VALUES (@kode, @nama, @kelas, @kapasitas, @tarif, @aktif);",
                    New Dictionary(Of String, Object) From {
                        {"@kode", rooms(index, 0)},
                        {"@nama", rooms(index, 1)},
                        {"@kelas", rooms(index, 2)},
                        {"@kapasitas", rooms(index, 3)},
                        {"@tarif", rooms(index, 4)},
                        {"@aktif", rooms(index, 5)}
                    })
            Next
        End Sub
    End Module
End Namespace
