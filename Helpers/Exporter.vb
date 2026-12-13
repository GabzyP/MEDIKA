Imports CsvHelper
Imports QuestPDF.Fluent
Imports System.Data
Imports System.Globalization

Namespace Helpers
    Public Module Exporter
        Private ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private Function SanitizeCsvCell(value As String) As String
            If String.IsNullOrEmpty(value) Then Return String.Empty
            Dim firstChar As Char = value(0)
            If firstChar = "="c OrElse firstChar = "+"c OrElse firstChar = "-"c OrElse firstChar = "@"c OrElse firstChar = ControlChars.Tab OrElse firstChar = ControlChars.Cr Then
                Return "'" & value
            End If
            Return value
        End Function

        Public Sub ExportCsv(data As DataTable, path As String)
            Dim options As New CsvWriterOptions With {
                .FormatProvider = IdCulture,
                .WriteByteOrderMark = True
            }
            Using csv As CsvWriter = CsvWriter.ToFile(path, options)
                For Each column As DataColumn In data.Columns
                    csv.WriteField(SanitizeCsvCell(column.ColumnName))
                Next
                csv.EndRecord()
                For Each row As DataRow In data.Rows
                    For Each column As DataColumn In data.Columns
                        Dim rawValue As String = If(row.IsNull(column), String.Empty, Convert.ToString(row(column), IdCulture))
                        csv.WriteField(SanitizeCsvCell(rawValue))
                    Next
                    csv.EndRecord()
                Next
            End Using
        End Sub

        Public Sub BuatPdfLaporanKunjungan(data As DataTable, path As String, periode As String, poli As String)
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community
            QuestPDF.Fluent.Document.Create(Sub(document)
                document.Page(Sub(page)
                    page.Size(QuestPDF.Helpers.PageSizes.A4)
                    page.Margin(24)
                    page.DefaultTextStyle(Function(style) style.FontSize(8))
                    page.Header().Column(Sub(header)
                        header.Item().Text("MEDIKA — KLINIK RAWAT JALAN").FontSize(16).Bold()
                        header.Item().Text("Laporan Kunjungan Medis")
                        header.Item().Text($"Periode: {periode} | Poli: {poli}")
                    End Sub)
                    page.Content().Column(Sub(content)
                        content.Item().PaddingVertical(8).Table(Sub(table)
                            table.ColumnsDefinition(Sub(columns)
                                For Each column As DataColumn In data.Columns
                                    columns.RelativeColumn()
                                Next
                            End Sub)
                            table.Header(Sub(header)
                                For Each column As DataColumn In data.Columns
                                    header.Cell().BorderBottom(1).Padding(3).Text(column.ColumnName).Bold()
                                Next
                            End Sub)
                            For Each row As DataRow In data.Rows
                                For Each column As DataColumn In data.Columns
                                    table.Cell().BorderBottom(0.5F).Padding(3).Text(If(row.IsNull(column), String.Empty, Convert.ToString(row(column), IdCulture)))
                                Next
                            Next
                        End Sub)
                        Dim total As Decimal = 0D
                        If data.Columns.Contains("biaya") Then
                            For Each row As DataRow In data.Rows
                                If Not row.IsNull("biaya") Then total += Convert.ToDecimal(row("biaya"), CultureInfo.InvariantCulture)
                            Next
                        End If
                        content.Item().AlignRight().Text($"Total biaya: {total.ToString("C0", IdCulture)}").Bold()
                    End Sub)
                    page.Footer().AlignCenter().Text(
                        Sub(text)
                            text.Span($"Dicetak {DateTime.Now.ToString("dd/MM/yyyy HH:mm", IdCulture)} | Halaman ")
                            text.CurrentPageNumber()
                        End Sub)
                End Sub)
            End Sub).GeneratePdf(path)
        End Sub

        Public Sub BuatPdfStrukAntrean(path As String, noAntrean As String, namaPasien As String, poli As String, tanggal As DateTime)
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community
            QuestPDF.Fluent.Document.Create(Sub(document)
                document.Page(Sub(page)
                    page.Size(QuestPDF.Helpers.PageSizes.A7)
                    page.Margin(12)
                    page.DefaultTextStyle(Function(style) style.FontSize(8))
                    page.Content().Column(Sub(col)
                        col.Spacing(4)
                        col.Item().AlignCenter().Text("MEDIKA — KLINIK RAWAT JALAN").FontSize(9).Bold()
                        col.Item().AlignCenter().Text("NOMOR ANTREAN").FontSize(8)
                        col.Item().PaddingVertical(4).AlignCenter().Text(noAntrean).FontSize(22).Bold()
                        col.Item().LineHorizontal(0.5F)
                        col.Item().Text($"Pasien: {namaPasien}")
                        col.Item().Text($"Poli: {poli}")
                        col.Item().Text($"Tanggal: {tanggal.ToString("dd MMM yyyy HH:mm", IdCulture)}")
                    End Sub)
                End Sub)
            End Sub).GeneratePdf(path)
        End Sub

        Public Sub BuatPdfStrukObat(path As String, idResep As Integer, namaPasien As String, tanggal As DateTime, detail As DataTable, total As Decimal)
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community
            QuestPDF.Fluent.Document.Create(Sub(document)
                document.Page(Sub(page)
                    page.Size(QuestPDF.Helpers.PageSizes.A7)
                    page.Margin(12)
                    page.DefaultTextStyle(Function(style) style.FontSize(8))
                    page.Content().Column(Sub(col)
                        col.Spacing(3)
                        col.Item().AlignCenter().Text("MEDIKA — APOTEK").FontSize(9).Bold()
                        col.Item().AlignCenter().Text("STRUK RESEP OBAT").FontSize(8)
                        col.Item().LineHorizontal(0.5F)
                        col.Item().Text($"No. Resep: #{idResep}")
                        col.Item().Text($"Pasien: {namaPasien}")
                        col.Item().Text($"Tanggal: {tanggal.ToString("dd MMM yyyy HH:mm", IdCulture)}")
                        col.Item().LineHorizontal(0.5F)
                        If detail IsNot Nothing Then
                            For Each row As DataRow In detail.Rows
                                Dim namaObat As String = Convert.ToString(row("nama_obat"))
                                Dim jumlah As Integer = Convert.ToInt32(row("jumlah"))
                                Dim subtotal As Decimal = Convert.ToDecimal(row("subtotal"), CultureInfo.InvariantCulture)
                                col.Item().Text($"{namaObat} x{jumlah} = {subtotal.ToString("C0", IdCulture)}").FontSize(7.5F)
                            Next
                        End If
                        col.Item().LineHorizontal(0.5F)
                        col.Item().AlignRight().Text($"Total: {total.ToString("C0", IdCulture)}").FontSize(9).Bold()
                    End Sub)
                End Sub)
            End Sub).GeneratePdf(path)
        End Sub

        Public Sub BuatPdfLaporanApotek(data As DataTable, path As String, periode As String)
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community
            QuestPDF.Fluent.Document.Create(Sub(document)
                document.Page(Sub(page)
                    page.Size(QuestPDF.Helpers.PageSizes.A4)
                    page.Margin(24)
                    page.DefaultTextStyle(Function(style) style.FontSize(8))
                    page.Header().Column(Sub(header)
                        header.Item().Text("MEDIKA — APOTEK").FontSize(16).Bold()
                        header.Item().Text("Laporan Penjualan Resep Selesai")
                        header.Item().Text($"Periode: {periode}")
                    End Sub)
                    page.Content().Column(Sub(content)
                        content.Item().PaddingVertical(8).Table(Sub(table)
                            table.ColumnsDefinition(Sub(columns)
                                For Each column As DataColumn In data.Columns
                                    columns.RelativeColumn()
                                Next
                            End Sub)
                            table.Header(Sub(header)
                                For Each column As DataColumn In data.Columns
                                    header.Cell().BorderBottom(1).Padding(3).Text(column.ColumnName).Bold()
                                Next
                            End Sub)
                            For Each row As DataRow In data.Rows
                                For Each column As DataColumn In data.Columns
                                    table.Cell().BorderBottom(0.5F).Padding(3).Text(If(row.IsNull(column), String.Empty, Convert.ToString(row(column), IdCulture)))
                                Next
                            Next
                        End Sub)
                        Dim total As Decimal = 0D
                        If data.Columns.Contains("total_harga") Then
                            For Each row As DataRow In data.Rows
                                If Not row.IsNull("total_harga") Then total += Convert.ToDecimal(row("total_harga"), CultureInfo.InvariantCulture)
                            Next
                        End If
                        content.Item().AlignRight().Text($"Total penjualan obat: {total.ToString("C0", IdCulture)}").Bold()
                    End Sub)
                    page.Footer().AlignCenter().Text(
                        Sub(text)
                            text.Span($"Dicetak {DateTime.Now.ToString("dd/MM/yyyy HH:mm", IdCulture)} | Halaman ")
                            text.CurrentPageNumber()
                        End Sub)
                End Sub)
            End Sub).GeneratePdf(path)
        End Sub

        Public Sub BuatPdfKwitansi(
            path As String,
            idPembayaran As Integer,
            tglBayar As DateTime,
            namaPasien As String,
            noRm As String,
            poli As String,
            biayaJasa As Decimal,
            biayaObat As Decimal,
            totalBayar As Decimal,
            metodeBayar As String,
            jumlahDibayar As Decimal,
            kembalian As Decimal,
            namaPetugas As String,
            detailObat As DataTable,
            Optional biayaLab As Decimal = 0D,
            Optional detailLab As DataTable = Nothing,
            Optional biayaInap As Decimal = 0D,
            Optional infoInap As String = "")

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community
            QuestPDF.Fluent.Document.Create(Sub(document)
                document.Page(Sub(page)
                    page.Size(QuestPDF.Helpers.PageSizes.A5)
                    page.Margin(22)
                    page.DefaultTextStyle(Function(style) style.FontSize(9))
                    page.Header().Column(Sub(header)
                        header.Spacing(2)
                        header.Item().AlignCenter().Text("MEDIKA — KASIR").FontSize(14).Bold()
                        header.Item().AlignCenter().Text("KWITANSI PEMBAYARAN").FontSize(10).Bold()
                        header.Item().PaddingTop(4).LineHorizontal(1)
                    End Sub)
                    page.Content().PaddingVertical(8).Column(Sub(col)
                        col.Spacing(4)
                        col.Item().Row(Sub(row)
                            row.RelativeItem().Text($"No. Kwitansi: #{idPembayaran}").Bold()
                            row.RelativeItem().AlignRight().Text($"Tanggal: {tglBayar.ToString("dd MMM yyyy", IdCulture)}")
                        End Sub)
                        col.Item().Text($"Pasien: {namaPasien} ({noRm})")
                        col.Item().Text($"Poli: {poli}")
                        col.Item().PaddingVertical(4).LineHorizontal(0.5F)

                        col.Item().Row(Sub(row)
                            row.RelativeItem().Text("Biaya Konsultasi / Jasa")
                            row.ConstantItem(110).AlignRight().Text(biayaJasa.ToString("C0", IdCulture))
                        End Sub)

                        If detailObat IsNot Nothing AndAlso detailObat.Rows.Count > 0 Then
                            col.Item().PaddingTop(4).Text("Rincian Obat:").Bold()
                            col.Item().Table(Sub(table)
                                table.ColumnsDefinition(Sub(columns)
                                    columns.RelativeColumn(4)
                                    columns.RelativeColumn(1)
                                    columns.RelativeColumn(2)
                                    columns.RelativeColumn(2)
                                End Sub)
                                table.Header(Sub(th)
                                    th.Cell().BorderBottom(0.5F).Padding(2).Text("Obat").Bold()
                                    th.Cell().BorderBottom(0.5F).Padding(2).AlignRight().Text("Jml").Bold()
                                    th.Cell().BorderBottom(0.5F).Padding(2).AlignRight().Text("Harga").Bold()
                                    th.Cell().BorderBottom(0.5F).Padding(2).AlignRight().Text("Subtotal").Bold()
                                End Sub)
                                For Each r As DataRow In detailObat.Rows
                                    Dim namaObat As String = Convert.ToString(r("nama_obat"))
                                    Dim jumlah As Integer = Convert.ToInt32(r("jumlah"))
                                    Dim harga As Decimal = Convert.ToDecimal(r("harga_satuan"), CultureInfo.InvariantCulture)
                                    Dim subtotal As Decimal = Convert.ToDecimal(r("subtotal"), CultureInfo.InvariantCulture)
                                    table.Cell().BorderBottom(0.25F).Padding(2).Text(namaObat).FontSize(8)
                                    table.Cell().BorderBottom(0.25F).Padding(2).AlignRight().Text(jumlah.ToString(CultureInfo.InvariantCulture)).FontSize(8)
                                    table.Cell().BorderBottom(0.25F).Padding(2).AlignRight().Text(harga.ToString("C0", IdCulture)).FontSize(8)
                                    table.Cell().BorderBottom(0.25F).Padding(2).AlignRight().Text(subtotal.ToString("C0", IdCulture)).FontSize(8)
                                Next
                            End Sub)
                        End If

                        col.Item().Row(Sub(row)
                            row.RelativeItem().Text("Biaya Obat")
                            row.ConstantItem(110).AlignRight().Text(biayaObat.ToString("C0", IdCulture))
                        End Sub)

                        If detailLab IsNot Nothing AndAlso detailLab.Rows.Count > 0 Then
                            col.Item().PaddingTop(4).Text("Rincian Pemeriksaan Laboratorium:").Bold()
                            col.Item().Table(Sub(table)
                                table.ColumnsDefinition(Sub(columns)
                                    columns.RelativeColumn(5)
                                    columns.RelativeColumn(2)
                                    columns.RelativeColumn(2)
                                End Sub)
                                table.Header(Sub(th)
                                    th.Cell().BorderBottom(0.5F).Padding(2).Text("Pemeriksaan").Bold()
                                    th.Cell().BorderBottom(0.5F).Padding(2).Text("Status").Bold()
                                    th.Cell().BorderBottom(0.5F).Padding(2).AlignRight().Text("Tarif").Bold()
                                End Sub)
                                For Each r As DataRow In detailLab.Rows
                                    Dim namaLab As String = Convert.ToString(r("nama_pemeriksaan"))
                                    Dim statusLab As String = Convert.ToString(r("status_lab"))
                                    Dim tarifLab As Decimal = Convert.ToDecimal(r("tarif_saat_order"), CultureInfo.InvariantCulture)
                                    table.Cell().BorderBottom(0.25F).Padding(2).Text(namaLab).FontSize(8)
                                    table.Cell().BorderBottom(0.25F).Padding(2).Text(statusLab).FontSize(8)
                                    table.Cell().BorderBottom(0.25F).Padding(2).AlignRight().Text(tarifLab.ToString("C0", IdCulture)).FontSize(8)
                                Next
                            End Sub)
                        End If

                        col.Item().Row(Sub(row)
                            row.RelativeItem().Text("Biaya Laboratorium")
                            row.ConstantItem(110).AlignRight().Text(biayaLab.ToString("C0", IdCulture))
                        End Sub)

                        col.Item().Row(Sub(row)
                            Dim labelInap As String = If(String.IsNullOrWhiteSpace(infoInap), "Biaya Rawat Inap", $"Biaya Rawat Inap ({infoInap})")
                            row.RelativeItem().Text(labelInap)
                            row.ConstantItem(110).AlignRight().Text(biayaInap.ToString("C0", IdCulture))
                        End Sub)

                        col.Item().PaddingVertical(4).LineHorizontal(0.8F)
                        col.Item().Row(Sub(row)
                            row.RelativeItem().Text("Total Tagihan").FontSize(11).Bold()
                            row.ConstantItem(120).AlignRight().Text(totalBayar.ToString("C0", IdCulture)).FontSize(11).Bold()
                        End Sub)
                        col.Item().Row(Sub(row)
                            row.RelativeItem().Text($"Metode Bayar: {metodeBayar}")
                            row.ConstantItem(140).AlignRight().Text($"Dibayar: {jumlahDibayar.ToString("C0", IdCulture)}")
                        End Sub)
                        col.Item().Row(Sub(row)
                            row.RelativeItem().Text("Status: LUNAS").Bold()
                            row.ConstantItem(140).AlignRight().Text($"Kembalian: {kembalian.ToString("C0", IdCulture)}")
                        End Sub)

                        col.Item().PaddingTop(14).AlignRight().Text($"Kasir: {If(String.IsNullOrWhiteSpace(namaPetugas), "-", namaPetugas)}").FontSize(8)
                    End Sub)
                    page.Footer().AlignCenter().Text($"Dicetak {DateTime.Now.ToString("dd/MM/yyyy HH:mm", IdCulture)} — Terima kasih atas kunjungan Anda").FontSize(8)
                End Sub)
            End Sub).GeneratePdf(path)
        End Sub

        Public Sub BuatPdfHasilLab(
            path As String,
            namaPasien As String,
            noRm As String,
            nik As String,
            jenisKelamin As String,
            poli As String,
            tglKunjungan As DateTime,
            namaPetugas As String,
            hasilTable As DataTable)

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community
            QuestPDF.Fluent.Document.Create(Sub(document)
                document.Page(Sub(page)
                    page.Size(QuestPDF.Helpers.PageSizes.A4)
                    page.Margin(28)
                    page.DefaultTextStyle(Function(style) style.FontSize(9))
                    page.Header().Column(Sub(header)
                        header.Spacing(2)
                        header.Item().Text("MEDIKA — LABORATORIUM").FontSize(16).Bold()
                        header.Item().Text("Laporan Hasil Pemeriksaan Laboratorium").FontSize(11)
                        header.Item().PaddingTop(6).LineHorizontal(1)
                    End Sub)
                    page.Content().PaddingVertical(12).Column(Sub(col)
                        col.Spacing(6)
                        col.Item().Row(Sub(row)
                            row.RelativeItem().Column(Sub(left)
                                left.Spacing(2)
                                left.Item().Text($"Nama Pasien: {namaPasien}").Bold()
                                left.Item().Text($"No. RM: {noRm}")
                                left.Item().Text($"NIK: {nik}")
                            End Sub)
                            row.RelativeItem().Column(Sub(right)
                                right.Spacing(2)
                                right.Item().Text($"Jenis Kelamin: {jenisKelamin}")
                                right.Item().Text($"Poli Asal: {poli}")
                                right.Item().Text($"Tanggal Kunjungan: {tglKunjungan.ToString("dd MMMM yyyy", IdCulture)}")
                            End Sub)
                        End Sub)

                        col.Item().PaddingVertical(4).LineHorizontal(0.5F)

                        col.Item().Table(Sub(table)
                            table.ColumnsDefinition(Sub(columns)
                                columns.RelativeColumn(3)
                                columns.RelativeColumn(2)
                                columns.RelativeColumn(2)
                                columns.RelativeColumn(1.2F)
                                columns.RelativeColumn(1.5F)
                                columns.RelativeColumn(3)
                            End Sub)
                            table.Header(Sub(th)
                                th.Cell().BorderBottom(1).Padding(4).Text("Pemeriksaan").Bold()
                                th.Cell().BorderBottom(1).Padding(4).Text("Hasil").Bold()
                                th.Cell().BorderBottom(1).Padding(4).Text("Nilai Rujukan").Bold()
                                th.Cell().BorderBottom(1).Padding(4).Text("Satuan").Bold()
                                th.Cell().BorderBottom(1).Padding(4).Text("Status").Bold()
                                th.Cell().BorderBottom(1).Padding(4).Text("Keterangan").Bold()
                            End Sub)
                            If hasilTable IsNot Nothing Then
                                For Each r As DataRow In hasilTable.Rows
                                    Dim pemeriksaan As String = Convert.ToString(r("nama_pemeriksaan"))
                                    Dim hasil As String = If(r.IsNull("hasil_nilai") OrElse String.IsNullOrWhiteSpace(Convert.ToString(r("hasil_nilai"))), "-", Convert.ToString(r("hasil_nilai")))
                                    Dim rujukan As String = If(r.IsNull("nilai_rujukan") OrElse String.IsNullOrWhiteSpace(Convert.ToString(r("nilai_rujukan"))), "-", Convert.ToString(r("nilai_rujukan")))
                                    Dim satuan As String = If(r.IsNull("satuan") OrElse String.IsNullOrWhiteSpace(Convert.ToString(r("satuan"))), "-", Convert.ToString(r("satuan")))
                                    Dim statusLab As String = Convert.ToString(r("status_lab"))
                                    Dim ket As String = If(r.IsNull("keterangan_hasil") OrElse String.IsNullOrWhiteSpace(Convert.ToString(r("keterangan_hasil"))), "-", Convert.ToString(r("keterangan_hasil")))

                                    table.Cell().BorderBottom(0.5F).Padding(4).Text(pemeriksaan)
                                    table.Cell().BorderBottom(0.5F).Padding(4).Text(hasil).Bold()
                                    table.Cell().BorderBottom(0.5F).Padding(4).Text(rujukan)
                                    table.Cell().BorderBottom(0.5F).Padding(4).Text(satuan)
                                    table.Cell().BorderBottom(0.5F).Padding(4).Text(statusLab)
                                    table.Cell().BorderBottom(0.5F).Padding(4).Text(ket)
                                Next
                            End If
                        End Sub)

                        col.Item().PaddingTop(24).AlignRight().Column(Sub(sign)
                            sign.Item().AlignRight().Text($"Tanggal Cetak: {DateTime.Now.ToString("dd MMMM yyyy HH:mm", IdCulture)}").FontSize(8)
                            sign.Item().PaddingTop(24).AlignRight().Text($"Petugas Laboratorium: {If(String.IsNullOrWhiteSpace(namaPetugas), "-", namaPetugas)}").Bold()
                        End Sub)
                    End Sub)
                    page.Footer().AlignCenter().Text(
                        Sub(text)
                            text.Span($"MEDIKA — Laboratorium | Dicetak {DateTime.Now.ToString("dd/MM/yyyy HH:mm", IdCulture)} | Halaman ")
                            text.CurrentPageNumber()
                        End Sub)
                End Sub)
            End Sub).GeneratePdf(path)
        End Sub
    End Module
End Namespace
