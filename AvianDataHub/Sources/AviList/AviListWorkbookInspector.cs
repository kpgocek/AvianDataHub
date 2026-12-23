using System.Security.Cryptography;
using System.Text.Json;
using ClosedXML.Excel;

namespace AvianDataHub.Sources.AviList;

/// <summary>
/// Read-only workbook discovery. No assumptions about sheet names,
/// header rows, rank codes, concept identifiers or release metadata.
/// </summary>
internal static class AviListWorkbookInspector
{
    private const int PreviewRowsPerWorksheet = 5;

    public static async Task InspectAsync(
        string path,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await using var stream = File.Open(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        var hash = await SHA256.HashDataAsync(
            stream,
            cancellationToken);

        stream.Position = 0;

        cancellationToken.ThrowIfCancellationRequested();

        using var workbook = new XLWorkbook(stream);

        await output.WriteLineAsync(
            $"File: {Path.GetFullPath(path)}");

        await output.WriteLineAsync(
            $"SHA-256: {Convert.ToHexString(hash).ToLowerInvariant()}");

        foreach (var sheet in workbook.Worksheets)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var rowCount = sheet.LastRowUsed()?.RowNumber() ?? 0;
            var columnCount = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;

            await output.WriteLineAsync();
            await output.WriteLineAsync($"Worksheet: {sheet.Name}");
            await output.WriteLineAsync(
                $"Last used row: {rowCount}; " +
                $"last used column: {columnCount}");

            foreach (var row in sheet.RowsUsed()
                         .Take(PreviewRowsPerWorksheet))
            {
                cancellationToken.ThrowIfCancellationRequested();

                var cells = row.CellsUsed()
                    .Select(cell =>
                        $"{cell.Address}=" +
                        JsonSerializer.Serialize(cell.GetString()));

                await output.WriteLineAsync(
                    $"  Row {row.RowNumber()}: " +
                    string.Join(" | ", cells));
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        await output.WriteLineAsync();
        await output.WriteLineAsync(
            "Inspection complete. No data was imported.");
    }
}
