Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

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
            SeedTransaksiAwal()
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
                {"hanni", "hanni123", "Hanni Pham", "Admin"},
                {"glennpetrr", "gabzy2412", "Glenn", "Perawat"},
                {"nevasya", "nevasya286", "Nevasya", "Apoteker"}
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
            Dim patients As Object(,) = {
                {"RM-2026-0001", "3201010101010001", "Melati Simanungkalit", "1985-04-12", "Perempuan", "Jl. Melati No. 1", "081234567801"},
                {"RM-2026-0002", "3201010101010002", "Adriel Gerald Lumbantobing", "1979-08-25", "Laki-laki", "Jl. Mawar No. 2", "081234567802"},
                {"RM-2026-0003", "3201010101010003", "Ferlita Kristiani Hulu", "1992-11-03", "Perempuan", "Jl. Kenangan No. 3", "081234567803"},
                {"RM-2026-0004", "3201010101010004", "Peter Rangga Situmorang", "2000-02-17", "Laki-laki", "Jl. Anggrek No. 4", "081234567804"},
                {"RM-2026-0005", "3201010101010005", "Parida Lubis", "1998-06-30", "Perempuan", "Jl. Dahlia No. 5", "081234567805"},
                {"RM-2026-0006", "1271041405040006", "Michael Deryl Aaron Matthew", "2004-05-14", "Laki-laki", "Jl. Setiabudi No. 42, Medan", "081362114406"},
                {"RM-2026-0007", "1271042109040007", "Tegar Madya Shafwan", "2004-09-21", "Laki-laki", "Jl. Dr. Mansyur No. 18, Medan", "081362114407"},
                {"RM-2026-0008", "1271055203050008", "Ruth Angelia Sihombing", "2005-03-12", "Perempuan", "Jl. Sisingamangaraja No. 88, Medan", "082165228808"},
                {"RM-2026-0009", "1271060811030009", "Fathi Fadli", "2003-11-08", "Laki-laki", "Jl. Iskandar Muda No. 27, Medan", "081264339909"},
                {"RM-2026-0010", "1271072412040010", "Gabriel Glenn Peter", "2004-12-24", "Laki-laki", "Jl. Pattimura No. 15, Medan", "081370441010"},
                {"RM-2026-0011", "1271080307040011", "William Tanu Wijaya", "2004-07-03", "Laki-laki", "Jl. Asia No. 104, Medan", "081981551111"},
                {"RM-2026-0012", "1271091901050012", "Rivaldo Nainggolan", "2005-01-19", "Laki-laki", "Jl. Jamin Ginting No. 63, Medan", "082277661212"},
                {"RM-2026-0013", "1271104608050013", "Nadya Putri Anggina", "2005-08-06", "Perempuan", "Jl. Ringroad Gagak Hitam No. 29, Medan", "081395771313"},
                {"RM-2026-0014", "1271115504060014", "Rahma Zulaikha Lubis", "2006-04-15", "Perempuan", "Jl. Karya Wisata No. 51, Medan", "085261881414"},
                {"RM-2026-0015", "3174012406870015", "Lionel Messi", "1987-06-24", "Laki-laki", "Jl. Sudirman Kav. 10, Jakarta", "081190001015"},
                {"RM-2026-0016", "3174020701850016", "Lewis Hamilton", "1985-01-07", "Laki-laki", "Jl. Gatot Subroto No. 44, Jakarta", "081190004416"},
                {"RM-2026-0017", "3174033011900017", "Magnus Carlsen", "1990-11-30", "Laki-laki", "Jl. Rasuna Said No. 64, Jakarta", "081190006417"},
                {"RM-2026-0018", "3174043009970018", "Max Verstappen", "1997-09-30", "Laki-laki", "Jl. Thamrin No. 33, Jakarta", "081190003318"},
                {"RM-2026-0019", "3174051610970019", "Charles Leclerc", "1997-10-16", "Laki-laki", "Jl. Senopati No. 16, Jakarta", "081190001619"},
                {"RM-2026-0020", "3174060502850020", "Cristiano Ronaldo", "1985-02-05", "Laki-laki", "Jl. Mega Kuningan No. 7, Jakarta", "081190000720"},
                {"RM-2026-0021", "3174071403880021", "Stephen Curry", "1988-03-14", "Laki-laki", "Jl. Dharmawangsa No. 30, Jakarta", "081190003021"},
                {"RM-2026-0022", "3174080507940022", "Shohei Ohtani", "1994-07-05", "Laki-laki", "Jl. Gunawarman No. 17, Jakarta", "081190001722"},
                {"RM-2026-0023", "3174094502020023", "An Se-young", "2002-02-05", "Perempuan", "Jl. Wijaya II No. 22, Jakarta", "081190002223"},
                {"RM-2026-0024", "3174107105010024", "Iga Swiatek", "2001-05-31", "Perempuan", "Jl. Panglima Polim No. 31, Jakarta", "081190003124"},
                {"RM-2026-0025", "3273015910920025", "Kim Ji-won", "1992-10-19", "Perempuan", "Jl. Braga No. 19, Bandung", "081220001925"},
                {"RM-2026-0026", "3273021602880026", "Kim Soo-hyun", "1988-02-16", "Laki-laki", "Jl. Dago No. 88, Bandung", "081220008826"},
                {"RM-2026-0027", "3273031606930027", "Park Bo-gum", "1993-06-16", "Laki-laki", "Jl. Riau No. 16, Bandung", "081220001627"},
                {"RM-2026-0028", "3273045605930028", "Lee Ji-eun", "1993-05-16", "Perempuan", "Jl. Ciumbuleuit No. 51, Bandung", "081220005128"},
                {"RM-2026-0029", "3273052509820029", "Hyun Bin", "1982-09-25", "Laki-laki", "Jl. Cipaganti No. 25, Bandung", "081220002529"},
                {"RM-2026-0030", "3273065101820030", "Son Ye-jin", "1982-01-11", "Perempuan", "Jl. Setiabudhi No. 11, Bandung", "081220001130"},
                {"RM-2026-0031", "3273073110910031", "Byeon Woo-seok", "1991-10-31", "Laki-laki", "Jl. Diponegoro No. 31, Bandung", "081220003131"},
                {"RM-2026-0032", "3273085011960032", "Kim Hye-yoon", "1996-11-10", "Perempuan", "Jl. Merdeka No. 10, Bandung", "081220001032"},
                {"RM-2026-0033", "3273091612880033", "Park Seo-joon", "1988-12-16", "Laki-laki", "Jl. Asia Afrika No. 16, Bandung", "081220001633"},
                {"RM-2026-0034", "3273105010940034", "Bae Suzy", "1994-10-10", "Perempuan", "Jl. Sukajadi No. 10, Bandung", "081220001034"}
            }
            For index As Integer = 0 To patients.GetLength(0) - 1
                Dim noRm As String = Convert.ToString(patients(index, 0))
                Dim nik As String = Convert.ToString(patients(index, 1))
                Dim exists As Integer = Convert.ToInt32(Db.ExecuteScalar(
                    "SELECT COUNT(*) FROM tb_pasien WHERE no_rm = @rm OR nik = @nik;",
                    New Dictionary(Of String, Object) From {{"@rm", noRm}, {"@nik", nik}}))
                If exists > 0 Then Continue For

                Db.ExecuteNonQuery("INSERT INTO tb_pasien (no_rm, nik, nama_pasien, tgl_lahir, jenis_kelamin, alamat, no_hp) VALUES (@rm, @nik, @nama, @lahir, @jk, @alamat, @hp);",
                    New Dictionary(Of String, Object) From {
                        {"@rm", noRm}, {"@nik", nik}, {"@nama", patients(index, 2)},
                        {"@lahir", patients(index, 3)}, {"@jk", patients(index, 4)}, {"@alamat", patients(index, 5)}, {"@hp", patients(index, 6)}
                    })
            Next
        End Sub

        Private Sub SeedDokter()
            Dim dokterCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_dokter;"))
            If dokterCount > 0 Then Return

            Dim doctors As Object(,) = {
                {"dr. Sarah Wijaya", Helpers.PoliHelper.Umum, "Setiap Hari", "08:00", "14:00", 1},
                {"drg. Kevin Hartono", Helpers.PoliHelper.Gigi, "Setiap Hari", "09:00", "15:00", 1},
                {"dr. Budi Prasetyo, Sp.PD", Helpers.PoliHelper.PenyakitDalam, "Setiap Hari", "13:00", "17:00", 1},
                {"dr. Maya Putri, Sp.A", Helpers.PoliHelper.Anak, "Senin-Jumat", "08:00", "12:00", 1},
                {"dr. Rina Anggraini, Sp.OG", Helpers.PoliHelper.Kia, "Selasa-Sabtu", "09:00", "14:00", 1},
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
                {"OBT-010", "Salbutamol Inhaler", "Pcs", 6, 45000.0R, 8, "2027-07-31"},
                {"OBT-011", "Povidone Iodine 60 ml", "Botol", 7, 18000.0R, 10, "2027-11-30"},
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

        Private Sub SeedTransaksiAwal()
            Try
                Dim antreanCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_antrean;"))
                Dim kunjunganCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_kunjungan;"))
                If antreanCount > 0 OrElse kunjunganCount > 0 Then Return

                Dim todayIso As String = Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim yesterdayIso As String = Date.Today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim twoDaysAgoIso As String = Date.Today.AddDays(-2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Dim threeDaysAgoIso As String = Date.Today.AddDays(-3).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)

                Using connection As SqliteConnection = Db.GetConnection(), transaction As SqliteTransaction = connection.BeginTransaction()
                    Dim docUmum As Integer? = FindDokterIdByPoli(Helpers.PoliHelper.Umum, transaction)
                    Dim docGigi As Integer? = FindDokterIdByPoli(Helpers.PoliHelper.Gigi, transaction)
                    Dim docPd As Integer? = FindDokterIdByPoli(Helpers.PoliHelper.PenyakitDalam, transaction)
                    If Not docUmum.HasValue OrElse Not docGigi.HasValue OrElse Not docPd.HasValue Then
                        transaction.Rollback()
                        Return
                    End If

                    ' Pastikan 3 dokter bertugas selalu tampil "Praktik Hari Ini"
                    For Each docId As Integer In New Integer() {docUmum.Value, docGigi.Value, docPd.Value}
                        Db.ExecuteNonQuery("UPDATE tb_dokter SET jadwal_hari = 'Setiap Hari' WHERE id_dokter = @id;",
                            New Dictionary(Of String, Object) From {{"@id", docId}}, transaction)
                    Next

                    ' Pastikan KPI Obat Stok Menipis menyala alami pada DB lama yang belum memiliki obat menipis
                    Dim lowStockCount As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM tb_obat WHERE stok <= stok_minimum;", Nothing, transaction))
                    If lowStockCount = 0 Then
                        Db.ExecuteNonQuery("UPDATE tb_obat SET stok = 6 WHERE kode_obat = 'OBT-010' AND stok > 8;", Nothing, transaction)
                        Db.ExecuteNonQuery("UPDATE tb_obat SET stok = 7 WHERE kode_obat = 'OBT-011' AND stok > 10;", Nothing, transaction)
                    End If

                    Dim pMelati As Integer? = FindPasienIdByRm("RM-2026-0001", transaction)
                    Dim pAdriel As Integer? = FindPasienIdByRm("RM-2026-0002", transaction)
                    Dim pFerlita As Integer? = FindPasienIdByRm("RM-2026-0003", transaction)
                    Dim pPeter As Integer? = FindPasienIdByRm("RM-2026-0004", transaction)
                    Dim pMichael As Integer? = FindPasienIdByRm("RM-2026-0006", transaction)
                    Dim pTegar As Integer? = FindPasienIdByRm("RM-2026-0007", transaction)
                    Dim pRuth As Integer? = FindPasienIdByRm("RM-2026-0008", transaction)
                    Dim pFathi As Integer? = FindPasienIdByRm("RM-2026-0009", transaction)
                    Dim pGabriel As Integer? = FindPasienIdByRm("RM-2026-0010", transaction)
                    Dim pMessi As Integer? = FindPasienIdByRm("RM-2026-0015", transaction)
                    Dim pLewis As Integer? = FindPasienIdByRm("RM-2026-0016", transaction)
                    Dim pMax As Integer? = FindPasienIdByRm("RM-2026-0018", transaction)
                    Dim pCharles As Integer? = FindPasienIdByRm("RM-2026-0019", transaction)
                    Dim pRonaldo As Integer? = FindPasienIdByRm("RM-2026-0020", transaction)
                    Dim pCurry As Integer? = FindPasienIdByRm("RM-2026-0021", transaction)
                    Dim pOhtani As Integer? = FindPasienIdByRm("RM-2026-0022", transaction)
                    Dim pAnSeYoung As Integer? = FindPasienIdByRm("RM-2026-0023", transaction)
                    Dim pKimJiWon As Integer? = FindPasienIdByRm("RM-2026-0025", transaction)
                    Dim pKimSooHyun As Integer? = FindPasienIdByRm("RM-2026-0026", transaction)
                    Dim pParkBoGum As Integer? = FindPasienIdByRm("RM-2026-0027", transaction)
                    Dim pLeeJiEun As Integer? = FindPasienIdByRm("RM-2026-0028", transaction)
                    Dim pHyunBin As Integer? = FindPasienIdByRm("RM-2026-0029", transaction)
                    Dim pSonYeJin As Integer? = FindPasienIdByRm("RM-2026-0030", transaction)
                    Dim pByeonWooSeok As Integer? = FindPasienIdByRm("RM-2026-0031", transaction)
                    Dim pKimHyeYoon As Integer? = FindPasienIdByRm("RM-2026-0032", transaction)

                    If Not pMelati.HasValue OrElse Not pAdriel.HasValue OrElse Not pFerlita.HasValue OrElse Not pPeter.HasValue OrElse
                       Not pMichael.HasValue OrElse Not pTegar.HasValue OrElse Not pRuth.HasValue OrElse Not pFathi.HasValue OrElse
                       Not pGabriel.HasValue OrElse Not pMessi.HasValue OrElse Not pLewis.HasValue OrElse Not pMax.HasValue OrElse
                       Not pCharles.HasValue OrElse Not pRonaldo.HasValue OrElse Not pCurry.HasValue OrElse Not pOhtani.HasValue OrElse
                       Not pAnSeYoung.HasValue OrElse Not pKimJiWon.HasValue OrElse Not pKimSooHyun.HasValue OrElse Not pParkBoGum.HasValue OrElse
                       Not pLeeJiEun.HasValue OrElse Not pHyunBin.HasValue OrElse Not pSonYeJin.HasValue OrElse Not pByeonWooSeok.HasValue OrElse
                       Not pKimHyeYoon.HasValue Then
                        transaction.Rollback()
                        Return
                    End If

                    ' ====================================================================
                    ' A. PORSI HARI INI (4 Kunjungan: 2 Lunas, 2 Belum Bayar + 4 Antrean)
                    ' ====================================================================

                    ' #1 Hari Ini — Lunas + Resep Selesai + Lab Selesai (Melati Simanungkalit)
                    Dim ant1 As Integer = InsertAntreanTx(pMelati.Value, docUmum.Value, "UM-001", todayIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj1 As Integer = InsertKunjunganTx(ant1, pMelati.Value, todayIso,
                        "Demam dan batuk berdahak sejak 3 hari lalu",
                        "Infeksi Saluran Pernapasan Akut (ISPA)",
                        "Pemeriksaan fisik, edukasi istirahat cukup, terapi simptomatik",
                        75000D, transaction)
                    Dim resep1 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj1, todayIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-001", 10), ("OBT-002", 10), ("OBT-008", 10)},
                        True, transaction)
                    Dim lab1Tarif As Decimal = InsertOrderLabTx(kunj1, "LAB-001", todayIso, "Selesai",
                        "Hb 13.4", "Leukosit 8.400/uL, dalam batas normal", "Glenn", transaction)
                    InsertPembayaranTx(kunj1, resep1.IdResep, 75000D, resep1.Total, lab1Tarif, 0D,
                        75000D + resep1.Total + lab1Tarif, "QRIS", todayIso, "Hanni Pham", transaction)

                    ' #2 Hari Ini — Lunas + Resep Selesai (Adriel Gerald Lumbantobing)
                    Dim ant2 As Integer = InsertAntreanTx(pAdriel.Value, docGigi.Value, "GG-001", todayIso, Helpers.PoliHelper.Gigi, "Selesai", transaction)
                    Dim kunj2 As Integer = InsertKunjunganTx(ant2, pAdriel.Value, todayIso,
                        "Nyeri gigi geraham kanan bawah saat mengunyah",
                        "Pulpitis Akut / Karies Dentis Profunda",
                        "Pembersihan kavitas dan penambalan sementara",
                        120000D, transaction)
                    Dim resep2 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj2, todayIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-007", 10), ("OBT-002", 10)},
                        True, transaction)
                    InsertPembayaranTx(kunj2, resep2.IdResep, 120000D, resep2.Total, 0D, 0D,
                        150000D, "Tunai", todayIso, "Hanni Pham", transaction)

                    ' #3 Hari Ini — Belum Bayar + Resep Menunggu + Order Lab Menunggu & Diproses (Michael Deryl Aaron Matthew)
                    Dim ant3 As Integer = InsertAntreanTx(pMichael.Value, docPd.Value, "PD-001", todayIso, Helpers.PoliHelper.PenyakitDalam, "Selesai", transaction)
                    Dim kunj3 As Integer = InsertKunjunganTx(ant3, pMichael.Value, todayIso,
                        "Nyeri ulu hati dan mual sejak malam sebelumnya",
                        "Dispepsia Fungsional",
                        "Pemeriksaan abdomen dan edukasi pola makan teratur",
                        100000D, transaction)
                    InsertResepTx(kunj3, todayIso, "Menunggu",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-004", 10), ("OBT-009", 10)},
                        False, transaction)
                    InsertOrderLabTx(kunj3, "LAB-002", todayIso, "Menunggu", Nothing, Nothing, "Glenn", transaction)
                    InsertOrderLabTx(kunj3, "LAB-003", todayIso, "Diproses", Nothing, Nothing, "Glenn", transaction)

                    ' #4 Hari Ini — Belum Bayar + Resep Menunggu (Tegar Madya Shafwan)
                    Dim ant4 As Integer = InsertAntreanTx(pTegar.Value, docUmum.Value, "UM-002", todayIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj4 As Integer = InsertKunjunganTx(ant4, pTegar.Value, todayIso,
                        "Hidung tersumbat dan bersin pada pagi hari",
                        "Rinitis Alergi",
                        "Pemeriksaan THT dan edukasi penghindaran alergen",
                        75000D, transaction)
                    InsertResepTx(kunj4, todayIso, "Menunggu",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-003", 10), ("OBT-008", 5)},
                        False, transaction)

                    ' Antrean Hari Ini — Diperiksa (tampil di Layar Display), Menunggu (2), Batal (1)
                    InsertAntreanTx(pMessi.Value, docUmum.Value, "UM-003", todayIso, Helpers.PoliHelper.Umum, "Diperiksa", transaction)
                    InsertAntreanTx(pRuth.Value, docGigi.Value, "GG-002", todayIso, Helpers.PoliHelper.Gigi, "Menunggu", transaction)
                    InsertAntreanTx(pFathi.Value, docPd.Value, "PD-002", todayIso, Helpers.PoliHelper.PenyakitDalam, "Menunggu", transaction)
                    InsertAntreanTx(pGabriel.Value, docUmum.Value, "UM-004", todayIso, Helpers.PoliHelper.Umum, "Batal", transaction)

                    ' ====================================================================
                    ' B. PORSI HISTORIS — KEMARIN (5 Kunjungan: 3 Lunas, 2 Belum Bayar + 1 Batal)
                    ' ====================================================================

                    ' #5 Kemarin — Belum Bayar + Rawat Inap Dirawat Aktif (Lewis Hamilton, Flamboyan VIP)
                    Dim ant5 As Integer = InsertAntreanTx(pLewis.Value, docUmum.Value, "UM-001", yesterdayIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj5 As Integer = InsertKunjunganTx(ant5, pLewis.Value, yesterdayIso,
                        "Mual, muntah, dan lemas disertai dehidrasi ringan-sedang",
                        "Gastroenteritis Akut",
                        "Rehidrasi cairan intravena dan observasi tanda vital",
                        100000D, transaction)
                    InsertRawatInapTx(kunj5, pLewis.Value, "KMR-VIP1",
                        yesterdayIso, Nothing, "Dirawat",
                        "Gastroenteritis Akut", 0, "Rehidrasi oral dan intravena terjadwal", transaction)

                    ' #6 Kemarin — Belum Bayar + Resep Menunggu + Lab Diproses (Kim Ji-won)
                    Dim ant6 As Integer = InsertAntreanTx(pKimJiWon.Value, docPd.Value, "PD-001", yesterdayIso, Helpers.PoliHelper.PenyakitDalam, "Selesai", transaction)
                    Dim kunj6 As Integer = InsertKunjunganTx(ant6, pKimJiWon.Value, yesterdayIso,
                        "Nyeri kepala sebelah dan nyeri lambung sejak 2 hari lalu",
                        "Migrain dan Gastritis Ringan",
                        "Pemeriksaan neurologis dasar, edukasi istirahat dan diet lambung",
                        100000D, transaction)
                    InsertResepTx(kunj6, yesterdayIso, "Menunggu",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-004", 10), ("OBT-009", 10)},
                        False, transaction)
                    InsertOrderLabTx(kunj6, "LAB-004", yesterdayIso, "Diproses", Nothing, Nothing, "Glenn", transaction)

                    ' #7 Kemarin — Lunas + Resep Selesai (Kim Soo-hyun)
                    Dim ant7 As Integer = InsertAntreanTx(pKimSooHyun.Value, docUmum.Value, "UM-002", yesterdayIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj7 As Integer = InsertKunjunganTx(ant7, pKimSooHyun.Value, yesterdayIso,
                        "Pilek, bersin, dan demam ringan sejak kemarin",
                        "ISPA dan Rinitis Alergi",
                        "Pemeriksaan saluran napas atas dan terapi oral",
                        75000D, transaction)
                    Dim resep7 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj7, yesterdayIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-001", 10), ("OBT-003", 10)},
                        True, transaction)
                    InsertPembayaranTx(kunj7, resep7.IdResep, 75000D, resep7.Total, 0D, 0D,
                        75000D + resep7.Total, "QRIS", yesterdayIso, "Hanni Pham", transaction)

                    ' #8 Kemarin — Lunas + Resep Selesai + Lab Selesai (Charles Leclerc)
                    Dim ant8 As Integer = InsertAntreanTx(pCharles.Value, docPd.Value, "PD-002", yesterdayIso, Helpers.PoliHelper.PenyakitDalam, "Selesai", transaction)
                    Dim kunj8 As Integer = InsertKunjunganTx(ant8, pCharles.Value, yesterdayIso,
                        "Kontrol tekanan darah dan pemeriksaan profil lipid rutin",
                        "Hipertensi Ringan dan Dislipidemia",
                        "Pengukuran tekanan darah, evaluasi terapi antihipertensi",
                        110000D, transaction)
                    Dim resep8 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj8, yesterdayIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-005", 15)},
                        True, transaction)
                    Dim lab8Tarif As Decimal = InsertOrderLabTx(kunj8, "LAB-003", yesterdayIso, "Selesai",
                        "212", "Sedikit meningkat, dianjurkan diet rendah lemak jenuh", "Glenn", transaction)
                    InsertPembayaranTx(kunj8, resep8.IdResep, 110000D, resep8.Total, lab8Tarif, 0D,
                        110000D + resep8.Total + lab8Tarif, "Debit", yesterdayIso, "Hanni Pham", transaction)

                    ' #9 Kemarin — Lunas + Resep Selesai (Park Bo-gum)
                    Dim ant9 As Integer = InsertAntreanTx(pParkBoGum.Value, docUmum.Value, "UM-003", yesterdayIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj9 As Integer = InsertKunjunganTx(ant9, pParkBoGum.Value, yesterdayIso,
                        "Nyeri dan pegal pada otot bahu kanan pasca olahraga",
                        "Myalgia Akut",
                        "Pemeriksaan muskuloskeletal dan edukasi kompres hangat",
                        80000D, transaction)
                    Dim resep9 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj9, yesterdayIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-007", 10), ("OBT-008", 10)},
                        True, transaction)
                    InsertPembayaranTx(kunj9, resep9.IdResep, 80000D, resep9.Total, 0D, 0D,
                        100000D, "Tunai", yesterdayIso, "Hanni Pham", transaction)

                    ' Antrean Batal Kemarin (Max Verstappen)
                    InsertAntreanTx(pMax.Value, docGigi.Value, "GG-001", yesterdayIso, Helpers.PoliHelper.Gigi, "Batal", transaction)

                    ' ====================================================================
                    ' C. PORSI HISTORIS — 2 HARI LALU (5 Kunjungan: 4 Lunas, 1 Dirawat Aktif)
                    ' ====================================================================

                    ' #10 2 Hari Lalu — Belum Bayar + Rawat Inap Dirawat Aktif (Peter Rangga Situmorang, Melati 1)
                    Dim ant10 As Integer = InsertAntreanTx(pPeter.Value, docPd.Value, "PD-001", twoDaysAgoIso, Helpers.PoliHelper.PenyakitDalam, "Selesai", transaction)
                    Dim kunj10 As Integer = InsertKunjunganTx(ant10, pPeter.Value, twoDaysAgoIso,
                        "Demam mendadak disertai nyeri otot dan pusing",
                        "Observasi Febris Hari ke-3",
                        "Pemasangan infus RL dan pemantauan hematologi berkala",
                        100000D, transaction)
                    InsertRawatInapTx(kunj10, pPeter.Value, "KMR-301",
                        twoDaysAgoIso, Nothing, "Dirawat",
                        "Observasi Febris Hari ke-3", 0, "Pemantauan suhu dan trombosit tiap 12 jam", transaction)

                    ' #11 2 Hari Lalu — Lunas + Resep Selesai + Lab Selesai (Cristiano Ronaldo)
                    Dim ant11 As Integer = InsertAntreanTx(pRonaldo.Value, docUmum.Value, "UM-001", twoDaysAgoIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj11 As Integer = InsertKunjunganTx(ant11, pRonaldo.Value, twoDaysAgoIso,
                        "Nyeri otot betis kiri dan sendi pergelangan pasca latihan intensif",
                        "Cedera Otot Ringan / Myalgia",
                        "Evaluasi rentang gerak, kompres dingin, terapi antiinflamasi",
                        90000D, transaction)
                    Dim resep11 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj11, twoDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-007", 10), ("OBT-008", 10)},
                        True, transaction)
                    Dim lab11Tarif As Decimal = InsertOrderLabTx(kunj11, "LAB-004", twoDaysAgoIso, "Selesai",
                        "5.8", "Kadar asam urat dalam batas normal", "Glenn", transaction)
                    InsertPembayaranTx(kunj11, resep11.IdResep, 90000D, resep11.Total, lab11Tarif, 0D,
                        90000D + resep11.Total + lab11Tarif, "Transfer", twoDaysAgoIso, "Hanni Pham", transaction)

                    ' #12 2 Hari Lalu — Lunas + Resep Selesai + Lab Selesai (Lee Ji-eun)
                    Dim ant12 As Integer = InsertAntreanTx(pLeeJiEun.Value, docUmum.Value, "UM-002", twoDaysAgoIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj12 As Integer = InsertKunjunganTx(ant12, pLeeJiEun.Value, twoDaysAgoIso,
                        "Nyeri tenggorokan, suara serak, dan demam ringan",
                        "Faringitis Akut",
                        "Pemeriksaan orofaring dan edukasi hidrasi hangat",
                        75000D, transaction)
                    Dim resep12 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj12, twoDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-001", 10), ("OBT-008", 10)},
                        True, transaction)
                    Dim lab12Tarif As Decimal = InsertOrderLabTx(kunj12, "LAB-006", twoDaysAgoIso, "Selesai",
                        "Negatif", "Tidak ditemukan antigen SARS-CoV-2", "Glenn", transaction)
                    InsertPembayaranTx(kunj12, resep12.IdResep, 75000D, resep12.Total, lab12Tarif, 0D,
                        75000D + resep12.Total + lab12Tarif, "QRIS", twoDaysAgoIso, "Hanni Pham", transaction)

                    ' #13 2 Hari Lalu — Lunas + Resep Selesai (Stephen Curry)
                    Dim ant13 As Integer = InsertAntreanTx(pCurry.Value, docGigi.Value, "GG-001", twoDaysAgoIso, Helpers.PoliHelper.Gigi, "Selesai", transaction)
                    Dim kunj13 As Integer = InsertKunjunganTx(ant13, pCurry.Value, twoDaysAgoIso,
                        "Gusi mudah berdarah saat menyikat gigi",
                        "Gingivitis Ringan",
                        "Scaling supragingiva dan edukasi kebersihan rongga mulut",
                        150000D, transaction)
                    Dim resep13 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj13, twoDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-007", 10), ("OBT-002", 10)},
                        True, transaction)
                    InsertPembayaranTx(kunj13, resep13.IdResep, 150000D, resep13.Total, 0D, 0D,
                        150000D + resep13.Total, "Debit", twoDaysAgoIso, "Hanni Pham", transaction)

                    ' #14 2 Hari Lalu — Lunas + Resep Selesai + Lab Selesai (Hyun Bin)
                    Dim ant14 As Integer = InsertAntreanTx(pHyunBin.Value, docPd.Value, "PD-002", twoDaysAgoIso, Helpers.PoliHelper.PenyakitDalam, "Selesai", transaction)
                    Dim kunj14 As Integer = InsertKunjunganTx(ant14, pHyunBin.Value, twoDaysAgoIso,
                        "Kontrol rutin gula darah puasa bulanan",
                        "Diabetes Melitus Tipe 2 Terkontrol",
                        "Evaluasi kepatuhan terapi oral dan konseling gizi",
                        110000D, transaction)
                    Dim resep14 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj14, twoDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-006", 20)},
                        True, transaction)
                    Dim lab14Tarif As Decimal = InsertOrderLabTx(kunj14, "LAB-002", twoDaysAgoIso, "Selesai",
                        "118", "Glukosa puasa sedikit tinggi, lanjutkan kontrol berkala", "Glenn", transaction)
                    InsertPembayaranTx(kunj14, resep14.IdResep, 110000D, resep14.Total, lab14Tarif, 0D,
                        110000D + resep14.Total + lab14Tarif, "Transfer", twoDaysAgoIso, "Hanni Pham", transaction)

                    ' ====================================================================
                    ' D. PORSI HISTORIS — 3 HARI LALU (6 Kunjungan: semua Lunas, 3 Rawat Inap Pulang)
                    ' ====================================================================

                    ' #15 3 Hari Lalu — Rawat Inap Pulang + Lunas (Ferlita Kristiani Hulu, Anggrek 1)
                    Dim ant15 As Integer = InsertAntreanTx(pFerlita.Value, docPd.Value, "PD-001", threeDaysAgoIso, Helpers.PoliHelper.PenyakitDalam, "Selesai", transaction)
                    Dim kunj15 As Integer = InsertKunjunganTx(ant15, pFerlita.Value, threeDaysAgoIso,
                        "Demam tinggi 4 hari disertai lemas dan nafsu makan menurun",
                        "Demam Tifoid",
                        "Observasi rawat inap, terapi cairan intravena dan antibiotik",
                        120000D, transaction)
                    Dim biayaInap15 As Decimal = InsertRawatInapTx(kunj15, pFerlita.Value, "KMR-201",
                        threeDaysAgoIso, yesterdayIso, "Pulang",
                        "Demam Tifoid", 2, "Kondisi stabil, diperbolehkan rawat jalan", transaction)
                    InsertPembayaranTx(kunj15, Nothing, 120000D, 0D, 0D, biayaInap15,
                        120000D + biayaInap15, "Transfer", yesterdayIso, "Hanni Pham", transaction)

                    ' #16 3 Hari Lalu — Rawat Inap Pulang + Lab Selesai + Lunas (Shohei Ohtani, Cempaka 1)
                    Dim ant16 As Integer = InsertAntreanTx(pOhtani.Value, docPd.Value, "PD-002", threeDaysAgoIso, Helpers.PoliHelper.PenyakitDalam, "Selesai", transaction)
                    Dim kunj16 As Integer = InsertKunjunganTx(ant16, pOhtani.Value, threeDaysAgoIso,
                        "Pusing berputar disertai mual hebat sejak pagi",
                        "Vertigo Perifer (BPPV)",
                        "Observasi rawat inap, terapi antivertigo dan rehidrasi",
                        125000D, transaction)
                    Dim lab16Tarif As Decimal = InsertOrderLabTx(kunj16, "LAB-001", threeDaysAgoIso, "Selesai",
                        "Hb 14.8", "Trombosit 195.000/uL, profil darah stabil", "Glenn", transaction)
                    Dim biayaInap16 As Decimal = InsertRawatInapTx(kunj16, pOhtani.Value, "KMR-101",
                        threeDaysAgoIso, yesterdayIso, "Pulang",
                        "Vertigo Perifer (BPPV)", 2, "Keluhan pusing teratasi, mobilisasi mandiri baik", transaction)
                    InsertPembayaranTx(kunj16, Nothing, 125000D, 0D, lab16Tarif, biayaInap16,
                        125000D + lab16Tarif + biayaInap16, "Transfer", yesterdayIso, "Hanni Pham", transaction)

                    ' #17 3 Hari Lalu — Rawat Inap Pulang + Resep Selesai + Lunas (Son Ye-jin, Anggrek 2)
                    Dim ant17 As Integer = InsertAntreanTx(pSonYeJin.Value, docUmum.Value, "UM-001", threeDaysAgoIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj17 As Integer = InsertKunjunganTx(ant17, pSonYeJin.Value, threeDaysAgoIso,
                        "Diare cair 6 kali dalam sehari disertai kram perut",
                        "Gastroenteritis Akut dengan Dehidrasi Ringan",
                        "Observasi rawat inap singkat dan terapi rehidrasi",
                        100000D, transaction)
                    Dim resep17 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj17, threeDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-012", 10)},
                        True, transaction)
                    Dim biayaInap17 As Decimal = InsertRawatInapTx(kunj17, pSonYeJin.Value, "KMR-202",
                        threeDaysAgoIso, twoDaysAgoIso, "Pulang",
                        "Gastroenteritis Akut dengan Dehidrasi Ringan", 1, "Frekuensi BAB membaik, asupan oral adekuat", transaction)
                    InsertPembayaranTx(kunj17, resep17.IdResep, 100000D, resep17.Total, 0D, biayaInap17,
                        100000D + resep17.Total + biayaInap17, "Debit", twoDaysAgoIso, "Hanni Pham", transaction)

                    ' #18 3 Hari Lalu — Lunas + Resep Selesai (An Se-young)
                    Dim ant18 As Integer = InsertAntreanTx(pAnSeYoung.Value, docUmum.Value, "UM-002", threeDaysAgoIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj18 As Integer = InsertKunjunganTx(ant18, pAnSeYoung.Value, threeDaysAgoIso,
                        "Ruam merah dan gatal pada lengan bawah setelah terpapar detergen",
                        "Dermatitis Kontak Alergi",
                        "Pemeriksaan lesi kulit dan terapi antihistamin oral",
                        75000D, transaction)
                    Dim resep18 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj18, threeDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-003", 10), ("OBT-008", 10)},
                        True, transaction)
                    InsertPembayaranTx(kunj18, resep18.IdResep, 75000D, resep18.Total, 0D, 0D,
                        75000D + resep18.Total, "QRIS", threeDaysAgoIso, "Hanni Pham", transaction)

                    ' #19 3 Hari Lalu — Lunas + Resep Selesai (Byeon Woo-seok)
                    Dim ant19 As Integer = InsertAntreanTx(pByeonWooSeok.Value, docGigi.Value, "GG-001", threeDaysAgoIso, Helpers.PoliHelper.Gigi, "Selesai", transaction)
                    Dim kunj19 As Integer = InsertKunjunganTx(ant19, pByeonWooSeok.Value, threeDaysAgoIso,
                        "Gusi bengkak dan nyeri berdenyut pada gigi geraham atas",
                        "Abses Periapikal Ringan",
                        "Drainase ringan, irigasi antiseptik, dan analgetik oral",
                        130000D, transaction)
                    Dim resep19 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj19, threeDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-007", 10)},
                        True, transaction)
                    InsertPembayaranTx(kunj19, resep19.IdResep, 130000D, resep19.Total, 0D, 0D,
                        150000D, "Tunai", threeDaysAgoIso, "Hanni Pham", transaction)

                    ' #20 3 Hari Lalu — Lunas + Resep Selesai + Lab Selesai (Kim Hye-yoon)
                    Dim ant20 As Integer = InsertAntreanTx(pKimHyeYoon.Value, docUmum.Value, "UM-003", threeDaysAgoIso, Helpers.PoliHelper.Umum, "Selesai", transaction)
                    Dim kunj20 As Integer = InsertKunjunganTx(ant20, pKimHyeYoon.Value, threeDaysAgoIso,
                        "Nyeri pinggang bawah dan sering buang air kecil",
                        "Infeksi Saluran Kemih Ringan",
                        "Pemeriksaan fisik dan anjuran perbanyak minum air putih",
                        85000D, transaction)
                    Dim resep20 As (IdResep As Integer, Total As Decimal) = InsertResepTx(kunj20, threeDaysAgoIso, "Selesai",
                        New (KodeObat As String, Jumlah As Integer)() {("OBT-001", 10), ("OBT-009", 10)},
                        True, transaction)
                    Dim lab20Tarif As Decimal = InsertOrderLabTx(kunj20, "LAB-005", threeDaysAgoIso, "Selesai",
                        "Normal", "Leukosit urin 2-4/LPB, nitrit negatif", "Glenn", transaction)
                    InsertPembayaranTx(kunj20, resep20.IdResep, 85000D, resep20.Total, lab20Tarif, 0D,
                        85000D + resep20.Total + lab20Tarif, "QRIS", threeDaysAgoIso, "Hanni Pham", transaction)

                    transaction.Commit()
                End Using
            Catch ex As Exception
                Helpers.AppLogger.LogError("DbInit.SeedTransaksiAwal", ex)
            End Try
        End Sub

        Private Function FindDokterIdByPoli(poli As String, transaction As SqliteTransaction) As Integer?
            Dim val As Object = Db.ExecuteScalar(
                "SELECT id_dokter FROM tb_dokter WHERE poli = @poli AND aktif = 1 ORDER BY id_dokter LIMIT 1;",
                New Dictionary(Of String, Object) From {{"@poli", poli}}, transaction)
            If val Is Nothing OrElse Convert.IsDBNull(val) Then Return Nothing
            Return Convert.ToInt32(val)
        End Function

        Private Function FindPasienIdByRm(noRm As String, transaction As SqliteTransaction) As Integer?
            Dim val As Object = Db.ExecuteScalar(
                "SELECT id_pasien FROM tb_pasien WHERE no_rm = @rm LIMIT 1;",
                New Dictionary(Of String, Object) From {{"@rm", noRm}}, transaction)
            If val Is Nothing OrElse Convert.IsDBNull(val) Then Return Nothing
            Return Convert.ToInt32(val)
        End Function

        Private Function InsertAntreanTx(idPasien As Integer, idDokter As Integer, noAntrean As String, tglIso As String, poli As String, status As String, transaction As SqliteTransaction) As Integer
            Db.ExecuteNonQuery(
                "INSERT INTO tb_antrean (id_pasien, id_dokter, no_antrean, tgl_antrean, poli_tujuan, status_antrean) VALUES (@pasien, @dokter, @nomor, @tgl, @poli, @status);",
                New Dictionary(Of String, Object) From {
                    {"@pasien", idPasien}, {"@dokter", idDokter}, {"@nomor", noAntrean},
                    {"@tgl", tglIso}, {"@poli", poli}, {"@status", status}
                }, transaction)
            Return Convert.ToInt32(Db.ExecuteScalar("SELECT last_insert_rowid();", Nothing, transaction))
        End Function

        Private Function InsertKunjunganTx(idAntrean As Integer, idPasien As Integer, tglIso As String, keluhan As String, diagnosa As String, tindakan As String, biaya As Decimal, transaction As SqliteTransaction) As Integer
            Db.ExecuteNonQuery(
                "INSERT INTO tb_kunjungan (id_antrean, id_pasien, tgl_kunjungan, keluhan, diagnosa, tindakan, biaya) VALUES (@antrean, @pasien, @tgl, @keluhan, @diagnosa, @tindakan, @biaya);",
                New Dictionary(Of String, Object) From {
                    {"@antrean", idAntrean}, {"@pasien", idPasien}, {"@tgl", tglIso},
                    {"@keluhan", keluhan}, {"@diagnosa", diagnosa}, {"@tindakan", tindakan}, {"@biaya", biaya}
                }, transaction)
            Return Convert.ToInt32(Db.ExecuteScalar("SELECT last_insert_rowid();", Nothing, transaction))
        End Function

        Private Function InsertResepTx(idKunjungan As Integer, tglIso As String, statusResep As String, items As (KodeObat As String, Jumlah As Integer)(), potongStok As Boolean, transaction As SqliteTransaction) As (IdResep As Integer, Total As Decimal)
            Db.ExecuteNonQuery(
                "INSERT INTO tb_resep (id_kunjungan, tgl_resep, status_resep, total_harga) VALUES (@kunjungan, @tgl, @status, 0);",
                New Dictionary(Of String, Object) From {
                    {"@kunjungan", idKunjungan}, {"@tgl", tglIso}, {"@status", statusResep}
                }, transaction)
            Dim idResep As Integer = Convert.ToInt32(Db.ExecuteScalar("SELECT last_insert_rowid();", Nothing, transaction))

            Dim totalHarga As Decimal = 0D
            For Each item In items
                Dim obatInfo As (Id As Integer, Tarif As Decimal)? = FindIdAndNumericTx(
                    "SELECT id_obat, harga FROM tb_obat WHERE kode_obat = @kode LIMIT 1;",
                    "@kode", item.KodeObat, transaction)
                If Not obatInfo.HasValue Then Continue For

                Dim idObat As Integer = obatInfo.Value.Id
                Dim hargaSatuan As Decimal = obatInfo.Value.Tarif
                Dim subtotal As Decimal = hargaSatuan * item.Jumlah
                totalHarga += subtotal

                Db.ExecuteNonQuery(
                    "INSERT INTO tb_resep_detail (id_resep, id_obat, jumlah, harga_satuan, subtotal) VALUES (@resep, @obat, @jumlah, @harga, @subtotal);",
                    New Dictionary(Of String, Object) From {
                        {"@resep", idResep}, {"@obat", idObat}, {"@jumlah", item.Jumlah},
                        {"@harga", hargaSatuan}, {"@subtotal", subtotal}
                    }, transaction)

                If potongStok Then
                    Db.ExecuteNonQuery(
                        "UPDATE tb_obat SET stok = stok - @jumlah WHERE id_obat = @id AND stok >= @jumlah;",
                        New Dictionary(Of String, Object) From {{"@jumlah", item.Jumlah}, {"@id", idObat}}, transaction)
                    Dim stokAkhir As Integer = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT stok FROM tb_obat WHERE id_obat = @id;",
                        New Dictionary(Of String, Object) From {{"@id", idObat}}, transaction))
                    Db.ExecuteNonQuery(
                        "INSERT INTO tb_stok_log (id_obat, perubahan, stok_akhir, keterangan, tanggal) VALUES (@id, @perubahan, @akhir, @ket, @tgl);",
                        New Dictionary(Of String, Object) From {
                            {"@id", idObat}, {"@perubahan", -item.Jumlah}, {"@akhir", stokAkhir},
                            {"@ket", $"Resep #{idResep}"}, {"@tgl", tglIso}
                        }, transaction)
                End If
            Next

            Db.ExecuteNonQuery(
                "UPDATE tb_resep SET total_harga = @total WHERE id_resep = @id;",
                New Dictionary(Of String, Object) From {{"@total", totalHarga}, {"@id", idResep}}, transaction)

            Return (idResep, totalHarga)
        End Function

        Private Function InsertOrderLabTx(idKunjungan As Integer, kodeLab As String, tglIso As String, statusLab As String, hasilNilai As String, keteranganHasil As String, namaPetugas As String, transaction As SqliteTransaction) As Decimal
            Dim labInfo As (Id As Integer, Tarif As Decimal)? = FindIdAndNumericTx(
                "SELECT id_jenis_lab, tarif FROM tb_jenis_lab WHERE kode_lab = @kode LIMIT 1;",
                "@kode", kodeLab, transaction)
            If Not labInfo.HasValue Then Return 0D

            Dim idJenisLab As Integer = labInfo.Value.Id
            Dim tarif As Decimal = labInfo.Value.Tarif

            Db.ExecuteNonQuery(
                "INSERT INTO tb_order_lab (id_kunjungan, id_jenis_lab, tgl_order, status_lab, hasil_nilai, keterangan_hasil, tarif_saat_order, nama_petugas) VALUES (@kunjungan, @jenis, @tgl, @status, @hasil, @ket, @tarif, @petugas);",
                New Dictionary(Of String, Object) From {
                    {"@kunjungan", idKunjungan}, {"@jenis", idJenisLab}, {"@tgl", tglIso}, {"@status", statusLab},
                    {"@hasil", If(String.IsNullOrWhiteSpace(hasilNilai), CObj(DBNull.Value), hasilNilai)},
                    {"@ket", If(String.IsNullOrWhiteSpace(keteranganHasil), CObj(DBNull.Value), keteranganHasil)},
                    {"@tarif", tarif}, {"@petugas", namaPetugas}
                }, transaction)
            Return tarif
        End Function

        Private Function InsertRawatInapTx(idKunjungan As Integer, idPasien As Integer, kodeKamar As String, tglMasukIso As String, tglKeluarIso As String, statusInap As String, diagnosaMasuk As String, lamaHariPulang As Integer, catatan As String, transaction As SqliteTransaction) As Decimal
            Dim roomInfo As (Id As Integer, Tarif As Decimal)? = FindIdAndNumericTx(
                "SELECT id_kamar, tarif_per_hari FROM tb_kamar WHERE kode_kamar = @kode LIMIT 1;",
                "@kode", kodeKamar, transaction)
            If Not roomInfo.HasValue Then Return 0D

            Dim idKamar As Integer = roomInfo.Value.Id
            Dim tarifHarian As Decimal = roomInfo.Value.Tarif
            Dim totalBiayaInap As Decimal = If(String.Equals(statusInap, "Pulang", StringComparison.OrdinalIgnoreCase), tarifHarian * Math.Max(1, lamaHariPulang), 0D)

            Db.ExecuteNonQuery(
                "INSERT INTO tb_rawat_inap (id_kunjungan, id_pasien, id_kamar, tgl_masuk, tgl_keluar, status_inap, diagnosa_masuk, tarif_harian, total_biaya_inap, catatan) VALUES (@kunjungan, @pasien, @kamar, @masuk, @keluar, @status, @diagnosa, @tarif, @total, @catatan);",
                New Dictionary(Of String, Object) From {
                    {"@kunjungan", idKunjungan}, {"@pasien", idPasien}, {"@kamar", idKamar},
                    {"@masuk", tglMasukIso},
                    {"@keluar", If(String.IsNullOrWhiteSpace(tglKeluarIso), CObj(DBNull.Value), tglKeluarIso)},
                    {"@status", statusInap}, {"@diagnosa", diagnosaMasuk},
                    {"@tarif", tarifHarian}, {"@total", totalBiayaInap}, {"@catatan", catatan}
                }, transaction)
            Return totalBiayaInap
        End Function

        Private Function FindIdAndNumericTx(sql As String, paramName As String, paramValue As Object, transaction As SqliteTransaction) As (Id As Integer, Tarif As Decimal)?
            Using cmd As SqliteCommand = transaction.Connection.CreateCommand()
                cmd.Transaction = transaction
                cmd.CommandText = sql
                cmd.Parameters.AddWithValue(paramName, paramValue)
                Using reader As SqliteDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return (reader.GetInt32(0), Convert.ToDecimal(reader.GetValue(1), CultureInfo.InvariantCulture))
                    End If
                End Using
            End Using
            Return Nothing
        End Function

        Private Sub InsertPembayaranTx(idKunjungan As Integer, idResep As Integer?, biayaJasa As Decimal, biayaObat As Decimal, biayaLab As Decimal, biayaInap As Decimal, jumlahDibayar As Decimal, metodeBayar As String, tglBayarIso As String, namaPetugas As String, transaction As SqliteTransaction)
            Dim totalBayar As Decimal = biayaJasa + biayaObat + biayaLab + biayaInap
            Dim kembalian As Decimal = Math.Max(0D, jumlahDibayar - totalBayar)
            Db.ExecuteNonQuery(
                "INSERT INTO tb_pembayaran (id_kunjungan, id_resep, biaya_jasa, biaya_obat, biaya_lab, biaya_inap, total_bayar, jumlah_dibayar, kembalian, metode_bayar, status_bayar, tgl_bayar, nama_petugas) VALUES (@kunjungan, @resep, @jasa, @obat, @lab, @inap, @total, @dibayar, @kembalian, @metode, 'Lunas', @tgl, @petugas);",
                New Dictionary(Of String, Object) From {
                    {"@kunjungan", idKunjungan},
                    {"@resep", If(idResep.HasValue, CObj(idResep.Value), DBNull.Value)},
                    {"@jasa", biayaJasa}, {"@obat", biayaObat}, {"@lab", biayaLab}, {"@inap", biayaInap},
                    {"@total", totalBayar}, {"@dibayar", jumlahDibayar}, {"@kembalian", kembalian},
                    {"@metode", metodeBayar}, {"@tgl", tglBayarIso}, {"@petugas", namaPetugas}
                }, transaction)
        End Sub
    End Module
End Namespace
