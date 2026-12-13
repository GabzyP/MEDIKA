# Perbaikan MEDIKA

Kamu adalah Senior .NET / VB.NET WinForms Engineer. Tugasmu adalah memperbaiki seluruh temuan audit pada repositori **GabzyP/MEDIKA** (VB.NET WinForms, `.NET 10`, SQLite, Guna.UI2) secara bersih, aman, dan terverifikasi.

## Aturan Pengerjaan

- Pertahankan `OptionStrict On`, `OptionExplicit On`, `OptionInfer On`, serta gaya penamaan, tema (`Helpers/Theme.vb`), dan teks UI berbahasa Indonesia yang sudah ada.
- Gunakan *parameterized queries* untuk seluruh operasi SQLite.
- Jangan mengubah desain visual atau tata letak form yang tidak terkait dengan daftar perbaikan di bawah ini.
- Kerjakan secara berurutan dari Prioritas 1 ke Prioritas 3. Setelah selesai, jalankan `dotnet build` dan pastikan tidak ada error maupun warning baru.

## Prioritas 1 — Perbaikan Build & Bug Fungsional Kritis

### 1. Perbaiki Path Solution & Git Hygiene
- **`Medika.slnx`**: Ubah `<Project Path="Medika/Medika.vbproj" />` menjadi `<Project Path="Medika.vbproj" />`.
- **`.gitignore`**: Tambahkan `*.user` dan hapus `Medika.vbproj.user` dari tracking Git (`git rm --cached Medika.vbproj.user`).

### 2. Perbaiki Bug `Dispose()` di Dalam `For Each` (Memory & GDI+ Leak)
Pada tiga form berikut, pemanggilan `ctrl.Dispose()` di dalam `For Each ctrl In flp.Controls` memodifikasi koleksi `Controls` saat iterasi berlangsung sehingga separuh kartu tidak ter-dispose:
- **`Forms/FrmDokter.vb`** (`RenderDoctorCards` pada `flpDokter`)
- **`Forms/FrmObat.vb`** (`RenderObatCards` pada `flpObat`)
- **`Forms/FrmApotek.vb`** (`RenderActiveCards` pada `flpAntreanResep`)

Ganti pola loop di ketiganya menjadi:

```vb
While flpTarget.Controls.Count > 0
    flpTarget.Controls(0).Dispose()
End While
```

Hapus baris `.Controls.Clear()` setelahnya karena `Dispose()` sudah otomatis mengeluarkan kontrol dari koleksi.

### 3. Perbaiki Generator No. RM agar Tidak Tabrakan
- **`Forms/FrmPasien.vb`** (`btnGenerateRm_Click`): Jangan gunakan `COUNT(*) + 1`. Gunakan query `SELECT MAX(CAST(substr(no_rm, 9) AS INTEGER)) FROM tb_pasien WHERE no_rm LIKE @prefix;` lalu tambahkan `1` (jika hasilnya `Nothing` atau `DBNull.Value`, mulai dari `1`).

### 4. Perbaiki Konsistensi Nomor Antrean Saat Ubah Poli
- **`Forms/FrmAntrean.vb`** (`btnUbah_Click`): Jika `poli_tujuan` berubah dari poli sebelumnya, bungkus proses dalam `SqliteTransaction` dan terbitkan ulang `no_antrean` baru berdasarkan `PoliHelper.GetKode(poliBaru)` + `MAX` nomor urut pada tanggal dan poli baru tersebut (mengikuti logika di `btnAmbilAntrean_Click`), lalu perbarui `no_antrean`, `poli_tujuan`, `id_dokter`, dan `status_antrean`.

### 5. Perbaiki Alur Input Resep & Validasi Stok di `FrmKunjungan`
- **`Forms/FrmKunjungan.vb`**:
  - Aktifkan `pnlResep.Enabled = True` pada `SetNewMode()` sehingga petugas dapat langsung menginput resep saat membuat kunjungan baru.
  - Pada `btnSimpan_Click`, bungkus `INSERT INTO tb_kunjungan` dan `SavePrescriptionInTransaction(newKunjunganId, tanggal, transaction)` dalam satu `SqliteTransaction` (ambil `newKunjunganId` dengan `SELECT last_insert_rowid();`).
  - Pada `btnTambahResep_Click`, hapus guard `If Not _selectedId.HasValue Then Return` agar bisa dipakai pada mode tambah baru, lalu tambahkan validasi agar total jumlah obat yang dimasukkan (termasuk jika obat yang sama sudah ada di `_resepTable`) tidak melebihi `stok` obat yang tersedia di `_obatTable`. Tampilkan pesan peringatan jika jumlah melebihi stok.

### 6. Perkuat Konkurensi SQLite & Pengurangan Stok Atomik
- **`Data/Db.vb`** (`GetConnection`): Aktifkan `PRAGMA foreign_keys = ON; PRAGMA journal_mode = WAL; PRAGMA busy_timeout = 5000;`.
- **`Data/DbInit.vb`**: Tambahkan constraint `UNIQUE (id_resep, id_obat)` pada definisi `tb_resep_detail` (untuk database baru) dan tambahkan `CREATE UNIQUE INDEX IF NOT EXISTS ux_resep_detail_resep_obat ON tb_resep_detail(id_resep, id_obat);`.
- **`Forms/FrmApotek.vb`** (`CompletePrescription`): Ubah pembaruan stok menjadi update atomik `UPDATE tb_obat SET stok = stok - @jumlah WHERE id_obat = @id AND stok >= @jumlah;`. Periksa jumlah baris terdampak (`rowsAffected = 0` -> rollback dan tampilkan pesan stok tidak cukup), lalu baca nilai `stok` aktual dari database untuk dicatat sebagai `stok_akhir` pada `tb_stok_log`.

## Prioritas 2 — Keamanan & Integritas Data

### 7. Pindahkan Lokasi Database ke `%LocalAppData%`
- **`Data/Db.vb`**: Pindahkan path `klinik.db` dari `Application.StartupPath` ke `Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Medika", "klinik.db")`.
- Pastikan folder `Medika` otomatis dibuat (`Directory.CreateDirectory`) sebelum koneksi dibuka.
- Jika file `klinik.db` lama ada di `Application.StartupPath` dan file di lokasi baru belum ada, salin sekali secara otomatis untuk migrasi.

### 8. Validasi Duplikasi NIK Pasien
- **`Data/DbInit.vb`**: Tambahkan `CREATE UNIQUE INDEX IF NOT EXISTS ux_pasien_nik ON tb_pasien(nik);` dengan penanganan aman agar tidak gagal pada database lama yang terlanjur memiliki duplikat.
- **`Helpers/Validator.vb`**: Tambahkan fungsi `IsDuplicateNik(nik As String, Optional excludeId As Integer? = Nothing) As Boolean`.
- **`Forms/FrmPasien.vb`** (`ValidateInput`): Panggil `Validator.IsDuplicateNik` dan tampilkan pesan validasi pada `errPasien` jika NIK sudah terdaftar.

### 9. Cegah CSV Formula Injection
- **`Helpers/Exporter.vb`** (`ExportCsv`): Tambahkan helper sanitasi sel CSV. Jika teks diawali salah satu karakter `=`, `+`, `-`, `@`, `vbTab`, atau `vbCr`, tambahkan awalan tanda petik tunggal (`'`) sebelum ditulis menggunakan `csv.WriteField(...)`.

### 10. Pisahkan Seeding Data Dummy untuk Mode Debug
- **`Data/DbInit.vb`**: Bungkus pemanggilan `SeedPasien()`, `SeedDokter()`, dan `SeedObat()` dengan `#If DEBUG` agar data contoh tidak terisi otomatis pada build `Release`. Pertahankan `SeedPetugas()` agar login awal tetap berfungsi dan tambahkan catatan `TODO` untuk modul ubah password / manajemen petugas.

## Prioritas 3 — Dependensi, GDI+, Logging & Kebersihan Kode

### 11. Hapus `itext7` (AGPLv3) & Konsolidasikan ke `QuestPDF`
- **`Helpers/Exporter.vb`**:
  - Tulis ulang `BuatPdfStrukAntrean` dan `BuatPdfStrukObat` menggunakan `QuestPDF` dengan ukuran kertas `QuestPDF.Helpers.PageSizes.A7`.
  - Hapus seluruh `Imports iText.*`.
  - Seragamkan branding header semua PDF menjadi **`MEDIKA`** (ubah `"KLINIK RAWAT JALAN"` pada `BuatPdfLaporanKunjungan` dan `BuatPdfStrukAntrean` menjadi `"MEDIKA — KLINIK RAWAT JALAN"`).
- **`Medika.vbproj`**: Hapus `<PackageReference Include="itext7" ... />`.

### 12. Perbaiki GDI+ Leak Kecil & Dead Code
- **`Controls/RoundedPanel.vb`** (`OnPaint`): Ganti pola `Dim prevClip = e.Graphics.Clip` / `e.Graphics.Clip = prevClip` dengan `Dim state = e.Graphics.Save()` dan `e.Graphics.Restore(state)` agar tidak membocorkan objek `Region` unmanaged.
- **`Helpers/Theme.vb`**, **`Forms/FrmMain.vb`**, **`Forms/FrmLogin.vb`**: Pindahkan pembuatan `New Font(...)` di `FrmMain.vb` (`lblPendapatanHariIni`) dan `FrmLogin.vb` (`lblBrandName`) menjadi properti `ReadOnly` statis di `Theme.vb`.
- **`Forms/FrmAntrean.vb`**: Hapus event handler kosong `lblNomor_Click`.

### 13. Tambahkan Logging Error Sederhana
- Buat **`Helpers/AppLogger.vb`** yang mencatat timestamp, konteks (`NamaForm.NamaMethod`), dan detail exception (`ex.ToString()`) ke `%LocalAppData%\Medika\logs\app.log` secara *fail-safe* (tidak melempar exception jika penulisan log gagal).
- Panggil `AppLogger.LogError("NamaForm.NamaMethod", ex)` pada seluruh blok `Catch ex As Exception` di folder `Forms/` sebelum menampilkan `MessageBox.Show`.

## Kriteria Verifikasi Akhir

Setelah semua perubahan selesai:
1. Jalankan `dotnet restore` dan `dotnet build Medika.slnx` hingga sukses tanpa error.
2. Pastikan tidak ada lagi referensi `itext7` di seluruh proyek.
3. Berikan ringkasan perubahan per file beserta hasil build-nya.
