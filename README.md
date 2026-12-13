# Medika — Sistem Informasi Rumah Sakit & Apotek

Aplikasi desktop **VB.NET WinForms (.NET 10)** dengan penyimpanan **SQLite** lokal (`%LocalAppData%\Medika\klinik.db`) untuk mengelola operasional rawat jalan, **Laboratorium**, **Rawat Inap**, **Apotek**, **Kasir**, **Display Antrean**, dan **Manajemen Petugas** secara terpadu.

## Fitur Utama

1. **Autentikasi Petugas, RBAC & Ganti Password (`FrmLogin`, `FrmGantiPassword`)**
   - Login berbasis `PBKDF2-SHA256` (120.000 iterasi) terhadap `tb_petugas` dengan pemeriksaan status akun (`Aktif`/`Nonaktif`) dan kontrol akses berbasis peran (**RBAC**):
     - **`Admin`**: Akses penuh ke seluruh modul termasuk **Data Dokter**, **Manajemen Petugas**, **Backup & Restore DB**, **Master Jenis Lab**, dan **Master Kamar**.
     - **`Perawat`**: `Dashboard`, `Antrean`, `Kunjungan`, `Laboratorium`, `Rawat Inap`, `Data Pasien`, `Layar Antrean`, dan `Ganti Password`.
     - **`Apoteker`**: `Dashboard`, `Apotek`, `Kasir`, `Data Obat`, dan `Ganti Password`.
   - Akun bawaan demo (instalasi baru):
     - `hanni` / `hanni123` — Hanni Pham (`Admin`)
     - `glennpetrr` / `gabzy2412` — Glenn (`Perawat`)
     - `nevasya` / `nevasya286` — Nevasya (`Apoteker`)
   - Setiap petugas yang login dapat mengganti password sendiri melalui dialog **Ganti Password**.
2. **Dashboard Operasional & Backup/Restore DB (`FrmMain`)**
   - Banner sambutan, 6 kartu KPI real-time (Total Pasien, Antrean Aktif Hari Ini, Antrean Selesai Hari Ini, Resep Menunggu Hari Ini, Obat Stok Menipis, Pendapatan Hari Ini dari pembayaran kasir lunas).
   - Daftar antrean aktif hari ini dengan lencana status dan panel **Ringkasan Operasional Hari Ini** (keterisian bed rawat inap serta ringkasan order lab aktif, pasien dirawat, dan tagihan belum lunas).
   - **Backup DB** (aman terhadap mode SQLite **WAL** via `BackupDatabase`) dan **Restore DB** (validasi struktur tabel & reset pool koneksi) khusus peran `Admin`.
3. **Data Pasien & Riwayat Rekam Medis (`FrmPasien`, `FrmRiwayatPasien`)**
   - Tata letak *master-detail* dengan generator No. RM berbasis nomor urut maksimum (`MAX`) dan validasi duplikasi No. RM serta NIK.
   - Dialog **Lihat Riwayat** lengkap per pasien (identitas + 4 tab: **Kunjungan**, **Resep Obat**, **Laboratorium**, dan **Rawat Inap**).
4. **Pendaftaran & Antrean (`FrmAntrean`)**
   - Papan **Sedang Dilayani Hari Ini** untuk 6 poli (`Umum`, `Gigi`, `Anak`, `KIA`, `Penyakit Dalam`, `Mata`).
   - Pilihan dokter aktif per poli, transisi status (`Menunggu` → `Diperiksa` → `Selesai` / `Batal`), penerbitan ulang nomor antrean saat ubah poli, dan cetak struk antrean ukuran A7 (PDF).
5. **Display Antrean (`FrmDisplayAntrean`)**
   - Jendela layar antrean terpisah (single-instance) yang mendukung mode layar penuh (**F11** / **Esc**) untuk monitor kedua / TV ruang tunggu.
   - Banner panggilan utama ukuran besar, 6 kartu status poli (nomor aktif, nama pasien, jumlah menunggu), jam live, dan sinkronisasi real-time via `AppEvents.DataChanged` + refresh otomatis tiap 10 detik.
6. **Data Kunjungan, Resep & Order Lab (`FrmKunjungan`, `FrmOrderLab`)**
   - Pencatatan keluhan, diagnosa, tindakan, biaya jasa, panel **Resep Obat** (validasi stok & pembekuan harga obat dalam satu transaksi), serta tombol **Order Lab** untuk memesan satu atau lebih pemeriksaan laboratorium.
   - Ekspor laporan kunjungan ke CSV (dilengkapi sanitasi formula injection) dan PDF (A4).
7. **Data Dokter (`FrmDokter`)**
   - Tampilan kartu dokter (avatar inisial, chip poli berwarna, jadwal praktik, status praktik hari ini) beserta filter poli dan editor CRUD.
8. **Laboratorium (`FrmLab`, `FrmMasterJenisLab`)**
   - Daftar order lab terfilter (rentang tanggal, status, pencarian), pemrosesan (`Menunggu` → `Diproses` → `Selesai` wajib isi hasil nilai / `Batal`), dan cetak **Laporan Hasil Laboratorium (PDF A4)** via `QuestPDF`.
   - Dialog **Master Jenis Lab** khusus `Admin` untuk CRUD jenis pemeriksaan, nilai rujukan, satuan, dan tarif.
9. **Rawat Inap Sederhana (`FrmRawatInap`, `FrmMasterKamar`)**
   - **Papan Status Kamar & Bed** (kartu berkode warna hijau/kuning/merah sesuai tingkat keterisian bed).
   - **Admisi / Check-In** dari kunjungan asal yang belum lunas dengan validasi anti-*overbooking* di dalam transaksi dan pembekuan tarif harian.
   - **Pemulangan / Check-Out (`Pulang`)** dengan kalkulasi otomatis lama inap (minimal 1 hari) × tarif harian, pembatalan admisi (`Batal`), serta dialog **Master Kamar** khusus `Admin`.
10. **Data Obat & Riwayat Mutasi Stok (`FrmObat`, `FrmObatMasuk`, `FrmRiwayatStok`)**
    - Kartu stok dengan ringkasan SKU/menipis/kedaluwarsa, penambahan stok terkontrol via transaksi **Obat Masuk**, dan dialog **Riwayat Stok** (`tb_stok_log`) lengkap dengan filter rentang tanggal, filter obat, pewarnaan `+`/`-`, dan ekspor CSV.
11. **Apotek (`FrmApotek`)**
    - Kartu antrean resep aktif (`Menunggu`/`Disiapkan`) di atas tabel riwayat (`Selesai`/`Batal`), pengurangan stok atomik (`tb_stok_log`), cetak struk resep obat A7 (PDF), dan ekspor laporan penjualan (CSV & PDF).
12. **Kasir Terpadu (`FrmKasir`)**
    - Tagihan gabungan 4 komponen: **Biaya Jasa + Biaya Obat + Biaya Laboratorium + Biaya Rawat Inap** (dengan peringatan bila resep/lab masih diproses dan blokir pelunasan bila pasien masih berstatus `Dirawat`).
    - Pelunasan transaksional (`Tunai`, `QRIS`, `Transfer`, `Debit`), perhitungan kembalian real-time, cetak **Kwitansi Pembayaran (PDF A5)** via `QuestPDF`, riwayat pembayaran terfilter, dan ekspor CSV.
13. **Manajemen Petugas (`FrmPetugas`)**
    - Khusus peran `Admin`: CRUD akun petugas (`Admin`/`Perawat`/`Apoteker`, status `Aktif`/`Nonaktif`, reset password) dengan proteksi anti-hapus/nonaktif akun sendiri dan satu-satunya Admin aktif.

## Struktur Database (14 Tabel)

- **Inti & Pasien:** `tb_pasien`, `tb_antrean` (dengan `id_dokter`), `tb_kunjungan`, `tb_dokter`, `tb_petugas` (dengan `role`, `aktif`)
- **Farmasi & Apotek:** `tb_obat`, `tb_resep`, `tb_resep_detail`, `tb_stok_log`
- **Laboratorium:** `tb_jenis_lab`, `tb_order_lab`
- **Rawat Inap:** `tb_kamar`, `tb_rawat_inap`
- **Kasir:** `tb_pembayaran` (`biaya_jasa`, `biaya_obat`, `biaya_lab`, `biaya_inap`)

## Teknologi & Paket

- **.NET 10** (`net10.0-windows`, `OptionStrict On`)
- **UI:** `Guna.UI2.WinForms` `2.0.5.1`, `FontAwesome.Sharp` `6.6.0`
- **Database:** `Microsoft.Data.Sqlite` `11.0.0` (WAL mode + `busy_timeout`)
- **Ekspor & PDF:** `CsvHelper` `34.1.0`, `QuestPDF` `2026.9.2`

## Cara Menjalankan & Membuat Rilis `.exe`

Menjalankan dari source:

```powershell
dotnet build Medika.slnx
dotnet run --project Medika.vbproj
```

Atau buka `Medika.slnx` di **Visual Studio 2026** (workload *.NET desktop development*) dan tekan **F5**.

Membuat file `.exe` standalone (`Release` single-file, sudah dikonfigurasi di `Medika.vbproj`):

```powershell
dotnet publish Medika.vbproj -c Release -r win-x64 --self-contained true -o .\publish\win-x64
```
