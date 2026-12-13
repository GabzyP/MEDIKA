# Medika — Sistem Informasi Rumah Sakit & Apotek

Aplikasi desktop **VB.NET WinForms (.NET 10)** dengan penyimpanan **SQLite** lokal (`%LocalAppData%\Medika\klinik.db`) untuk mengelola operasional rawat jalan rumah sakit, layanan **Apotek**, **Kasir**, **Display Antrean**, dan **Manajemen Petugas** terintegrasi.

## Fitur Utama

1. **Autentikasi Petugas & Ganti Password (`FrmLogin`, `FrmGantiPassword`)**
   - Login berbasis `PBKDF2-SHA256` (120.000 iterasi) terhadap `tb_petugas` dengan pemeriksaan status akun (`Aktif`/`Nonaktif`) dan kontrol akses berbasis peran (RBAC):
     - **`Admin`**: Akses penuh ke seluruh modul (termasuk Manajemen Petugas).
     - **`Perawat`**: `Dashboard`, `Data Pasien`, `Antrean`, `Kunjungan`, `Data Dokter`, `Layar Antrean`, dan `Ganti Password`.
     - **`Apoteker`**: `Dashboard`, `Data Obat`, `Apotek`, `Kasir`, dan `Ganti Password`.
   - Akun bawaan: `admin` / `admin123` (peran `Admin`).
   - Setiap petugas yang login dapat mengganti password sendiri melalui dialog **Ganti Password**.
2. **Dashboard Operasional (`FrmMain`)**
   - Banner sambutan, 6 kartu KPI real-time (Total Pasien, Antrean Aktif Hari Ini, Antrean Selesai Hari Ini, Resep Menunggu Hari Ini, Obat Stok Menipis, Pendapatan Hari Ini dari pembayaran kasir lunas).
   - Daftar antrean aktif hari ini dengan lencana status dan grafik batang kunjungan 7 hari terakhir (`GrafikBatang`).
   - Tombol akses cepat **Layar Antrean** di header.
3. **Data Pasien (`FrmPasien`)**
   - Tata letak *master-detail*: daftar pasien + pencarian/filter jenis kelamin di kiri, panel ringkasan kunjungan & diagnosa terakhir serta editor CRUD di kanan.
   - Generator No. RM berbasis nomor urut maksimum (`MAX`) dan validasi duplikasi No. RM serta NIK.
4. **Pendaftaran & Antrean (`FrmAntrean`)**
   - Papan **Sedang Dilayani Hari Ini** untuk 6 poli (`Umum`, `Gigi`, `Anak`, `KIA`, `Penyakit Dalam`, `Mata`).
   - Pilihan dokter aktif per poli, transisi status (`Menunggu` → `Diperiksa` → `Selesai` / `Batal`), penerbitan ulang nomor antrean saat ubah poli, dan cetak struk antrean ukuran A7 (PDF).
5. **Display Antrean (`FrmDisplayAntrean`)**
   - Jendela layar antrean terpisah (single-instance) yang mendukung mode layar penuh (**F11** / **Esc**) untuk monitor kedua atau TV ruang tunggu.
   - Menampilkan banner panggilan utama ukuran besar, 6 kartu status poli (nomor aktif, nama pasien, jumlah antrean menunggu), jam live, dan sinkronisasi real-time via `AppEvents.DataChanged` + refresh otomatis tiap 10 detik.
6. **Data Kunjungan & Resep (`FrmKunjungan`)**
   - Pencatatan keluhan, diagnosa, tindakan, biaya jasa, serta panel **Resep Obat** langsung saat membuat maupun mengubah kunjungan (dengan validasi stok tersedia dan pembekuan harga obat dalam satu transaksi).
   - Ekspor laporan kunjungan ke CSV (dengan sanitasi formula injection) dan PDF (A4).
7. **Data Dokter (`FrmDokter`)**
   - Tampilan kartu dokter (avatar inisial, chip poli berwarna, jadwal praktik, status praktik hari ini) beserta filter poli dan editor CRUD.
8. **Data Obat (`FrmObat` & `FrmObatMasuk`)**
   - Kartu stok dengan angka stok besar, ringkasan SKU/menipis/kedaluwarsa, dan badge status (`Aman`, `Menipis`, `Habis`, `Kedaluwarsa`).
   - Field stok bersifat baca-saja (`ReadOnly`); penambahan stok hanya melalui transaksi **Obat Masuk** yang tercatat di `tb_stok_log`.
9. **Apotek (`FrmApotek`)**
   - Kartu antrean resep aktif (`Menunggu`/`Disiapkan`) di atas tabel riwayat (`Selesai`/`Batal`).
   - Penyelesaian resep bersifat transaksional dengan pengurangan stok atomik (`tb_stok_log`), cetak struk resep obat ukuran A7 (PDF), dan ekspor laporan penjualan Apotek (CSV & PDF).
10. **Kasir Sederhana (`FrmKasir`)**
    - Daftar tagihan belum lunas yang menggabungkan biaya jasa kunjungan dan biaya obat resep aktif (dengan peringatan jika resep masih `Menunggu`/`Disiapkan`).
    - Proses pelunasan (`Tunai`, `QRIS`, `Transfer`, `Debit`) dengan perhitungan kembalian real-time, pencatatan transaksional ke `tb_pembayaran`, cetak kwitansi PDF (A5) via `QuestPDF`, riwayat pembayaran terfilter, dan ekspor CSV.
11. **Manajemen Petugas (`FrmPetugas`)**
    - Khusus peran `Admin`: CRUD akun petugas (`username`, `nama_lengkap`, peran `Admin`/`Perawat`/`Apoteker`, status `Aktif`/`Nonaktif`, dan reset password).
    - Dilengkapi proteksi keamanan: mencegah penonaktifan/penghapusan akun sendiri maupun satu-satunya Admin aktif.

## Batasan Sistem

- Ruang lingkup berfokus pada **rawat jalan + data dokter + Apotek + Kasir sederhana + Display Antrean + Manajemen Petugas**.
- **Tidak** mencakup modul rawat inap, IGD, laboratorium, radiologi, maupun jaringan multi-PC (menggunakan database SQLite lokal `klinik.db` di `%LocalAppData%\Medika\`).

## Struktur Database (10 Tabel)

- `tb_pasien`, `tb_antrean` (dengan kolom `id_dokter`), `tb_kunjungan`, `tb_petugas` (dengan kolom `role` dan `aktif`)
- `tb_dokter`, `tb_obat`, `tb_resep`, `tb_resep_detail`, `tb_stok_log`, `tb_pembayaran`

## Teknologi & Paket

- **.NET 10** (`net10.0-windows`, `OptionStrict On`)
- **UI:** `Guna.UI2.WinForms` `2.0.5.1`, `FontAwesome.Sharp` `6.6.0`
- **Database:** `Microsoft.Data.Sqlite` `11.0.0` (WAL mode + `busy_timeout`)
- **Ekspor & PDF:** `CsvHelper` `34.1.0`, `QuestPDF` `2026.9.2`

## Cara Menjalankan

```powershell
dotnet build Medika.slnx
dotnet run --project Medika.vbproj
```

Atau buka `Medika.slnx` di **Visual Studio 2026** (workload *.NET desktop development*) dan tekan **F5**.
