Imports CsvHelper
Imports QuestPDF.Fluent
Imports System.Data
Imports System.Globalization
Imports PdfDocument = iText.Kernel.Pdf.PdfDocument
Imports PdfWriter = iText.Kernel.Pdf.PdfWriter
Imports PdfPageSize = iText.Kernel.Geom.PageSize
Imports LayoutDocument = iText.Layout.Document
Imports Paragraph = iText.Layout.Element.Paragraph
Imports TextAlignment = iText.Layout.Properties.TextAlignment

Namespace Helpers
    Public Module Exporter
        Private ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Public Sub ExportCsv(data As DataTable, path As String)
            Dim options As New CsvWriterOptions With {
                .FormatProvider = IdCulture,
                .WriteByteOrderMark = True
            }
            Using csv As CsvWriter = CsvWriter.ToFile(path, options)
                For Each column As DataColumn In data.Columns
                    csv.WriteField(column.ColumnName)
                Next
                csv.EndRecord()
                For Each row As DataRow In data.Rows
                    For Each column As DataColumn In data.Columns
                        csv.WriteField(If(row.IsNull(column), String.Empty, Convert.ToString(row(column), IdCulture)))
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
                        header.Item().Text("KLINIK RAWAT JALAN").FontSize(16).Bold()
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
            Using writer As New PdfWriter(path), pdf As New PdfDocument(writer)
                pdf.SetDefaultPageSize(PdfPageSize.A7)
                Using document As New LayoutDocument(pdf)
                    document.Add(New Paragraph("KLINIK RAWAT JALAN").SetTextAlignment(TextAlignment.CENTER).SimulateBold())
                    document.Add(New Paragraph("NOMOR ANTREAN").SetTextAlignment(TextAlignment.CENTER))
                    document.Add(New Paragraph(noAntrean).SetFontSize(24).SimulateBold().SetTextAlignment(TextAlignment.CENTER))
                    document.Add(New Paragraph($"Pasien: {namaPasien}"))
                    document.Add(New Paragraph($"Poli: {poli}"))
                    document.Add(New Paragraph($"Tanggal: {tanggal.ToString("dd MMM yyyy HH:mm", IdCulture)}"))
                End Using
            End Using
        End Sub

        Public Sub BuatPdfStrukObat(path As String, idResep As Integer, namaPasien As String, tanggal As DateTime, detail As DataTable, total As Decimal)
            Using writer As New PdfWriter(path), pdf As New PdfDocument(writer)
                pdf.SetDefaultPageSize(PdfPageSize.A7)
                Using document As New LayoutDocument(pdf)
                    document.Add(New Paragraph("MEDIKA — APOTEK").SetTextAlignment(TextAlignment.CENTER).SimulateBold())
                    document.Add(New Paragraph("STRUK RESEP OBAT").SetTextAlignment(TextAlignment.CENTER))
                    document.Add(New Paragraph($"No. Resep: #{idResep}").SetFontSize(9))
                    document.Add(New Paragraph($"Pasien: {namaPasien}").SetFontSize(9))
                    document.Add(New Paragraph($"Tanggal: {tanggal.ToString("dd MMM yyyy HH:mm", IdCulture)}").SetFontSize(9))
                    document.Add(New Paragraph("--------------------------------").SetFontSize(8))
                    If detail IsNot Nothing Then
                        For Each row As DataRow In detail.Rows
                            Dim namaObat As String = Convert.ToString(row("nama_obat"))
                            Dim jumlah As Integer = Convert.ToInt32(row("jumlah"))
                            Dim subtotal As Decimal = Convert.ToDecimal(row("subtotal"), CultureInfo.InvariantCulture)
                            document.Add(New Paragraph($"{namaObat} x{jumlah} = {subtotal.ToString("C0", IdCulture)}").SetFontSize(8))
                        Next
                    End If
                    document.Add(New Paragraph("--------------------------------").SetFontSize(8))
                    document.Add(New Paragraph($"Total: {total.ToString("C0", IdCulture)}").SetFontSize(10).SimulateBold())
                End Using
            End Using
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
    End Module
End Namespace
