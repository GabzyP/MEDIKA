# Medika — Sistem Informasi Rumah Sakit & Apotek

Aplikasi desktop **VB.NET WinForms (.NET 10)** dengan penyimpanan **SQLite** lokal untuk mengelola operasional rawat jalan rumah sakit dan layanan **Apotek** terintegrasi.

## Fitur Utama

1. **Autentikasi Petugas (`FrmLogin`)**
   - Login berbasis `PBKDF2-SHA256` (120.000 iterasi) terhadap `tb_petugas`.
   - Akun bawaan: `admin` / `admin123`.
2. **Dashboard Operasional (`FrmMain`)**
   - Banner sambutan, 6 kartu KPI real-time (Total Pasien, Antrean Aktif Hari Ini, Antrean Selesai Hari Ini, Resep Menunggu Hari Ini, Obat Stok Menipis, Pendapatan Hari Ini gabungan jasa + obat).
   - Daftar antrean aktif hari ini dengan lencana status dan grafik batang kunjungan 7 hari terakhir (`GrafikBatang`).
3. **Data Pasien (`FrmPasien`)**
   - Tata letak *master-detail*: daftar pasien + pencarian/filter jenis kelamin di kiri, panel ringkasan kunjungan & diagnosa terakhir serta editor CRUD di kanan.
4. **Pendaftaran & Antrean (`FrmAntrean`)**
   - Papan **Sedang Dilayani Hari Ini** untuk 6 poli (`Umum`, `Gigi`, `Anak`, `KIA`, `Penyakit Dalam`, `Mata`).
   - Pilihan dokter aktif per poli, transisi status (`Menunggu` → `Diperiksa` → `Selesai` / `Batal`), dan cetak struk antrean ukuran A7 (PDF).
5. **Data Kunjungan & Resep (`FrmKunjungan`)**
   - Pencatatan keluhan, diagnosa, tindakan, biaya jasa, serta panel **Resep Obat** (memblokir obat kedaluwarsa, membekukan harga saat resep dibuat, simpan dalam satu transaksi).
   - Ekspor laporan kunjungan ke CSV dan PDF (A4).
6. **Data Dokter (`FrmDokter`)**
   - Tampilan kartu dokter (avatar inisial, chip poli berwarna, jadwal praktik, status praktik hari ini) beserta filter poli dan editor CRUD.
7. **Data Obat (`FrmObat` & `FrmObatMasuk`)**
   - Kartu stok dengan angka stok besar, ringkasan SKU/menipis/kedaluwarsa, dan badge status (`Aman`, `Menipis`, `Habis`, `Kedaluwarsa`).
   - Field stok bersifat baca-saja (`ReadOnly`); penambahan stok hanya melalui transaksi **Obat Masuk** yang tercatat di `tb_stok_log`.
8. **Apotek (`FrmApotek`)**
   - Kartu antrean resep aktif (`Menunggu`/`Disiapkan`) di atas tabel riwayat (`Selesai`/`Batal`).
   - Penyelesaian resep bersifat transaksional (tolak seluruhnya bila stok kurang dengan menyebut nama obat, kurangi stok, catat `tb_stok_log`, ubah status menjadi `Selesai`).
   - Cetak struk resep obat ukuran A7 (PDF) dan ekspor laporan penjualan Apotek (CSV & PDF).

## Batasan Sistem

- Ruang lingkup berfokus pada **rawat jalan + data dokter + Apotek penuh**.
- **Tidak** mencakup modul rawat inap, IGD, laboratorium, radiologi, kasir terpisah, login multi-peran, maupun jaringan multi-PC (menggunakan database SQLite lokal `klinik.db`).

## Struktur Database (9 Tabel)

- `tb_pasien`, `tb_antrean` (dengan kolom `id_dokter`), `tb_kunjungan`, `tb_petugas`
- `tb_dokter`, `tb_obat`, `tb_resep`, `tb_resep_detail`, `tb_stok_log`

## Teknologi & Paket

- **.NET 10** (`net10.0-windows`, `OptionStrict On`)
- **UI:** `Guna.UI2.WinForms` `2.0.5.1`, `FontAwesome.Sharp` `6.6.0`
- **Database:** `Microsoft.Data.Sqlite` `11.0.0`
- **Ekspor & PDF:** `CsvHelper` `34.1.0`, `QuestPDF` `2026.9.2`, `itext7` `9.8.0`

## Cara Menjalankan

```powershell
dotnet build Medika.vbproj
dotnet run --project Medika.vbproj
```

Atau buka `Medika.vbproj` di **Visual Studio 2026** (workload *.NET desktop development*) dan tekan **F5**.
