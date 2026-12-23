using AvianDataHub.Sources.AviList;

namespace AvianDataHub;

internal static class CommandLine
{
    private const string Usage = """
                                 AvianDataHub — bird catalogue integration CLI

                                 Usage:
                                   avian --help
                                   avian inspect avilist --file <path-to-workbook.xlsx>

                                 Only workbook inspection is implemented in this scaffold.
                                 Inspection is read-only and does not import any data.
                                 """;

    public static async Task<int> RunAsync(
        string[] args,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        if (args.Length == 0 || args is ["--help"] or ["-h"])
        {
            await output.WriteLineAsync(Usage);
            return 0;
        }

        if (args is not ["inspect", "avilist", "--file", var path] ||
            string.IsNullOrWhiteSpace(path))
        {
            await error.WriteLineAsync(
                "Invalid command or missing workbook path.");

            await error.WriteLineAsync(Usage);

            return 2;
        }

        if (!string.Equals(
                Path.GetExtension(path),
                ".xlsx",
                StringComparison.OrdinalIgnoreCase))
        {
            await error.WriteLineAsync("Expected an .xlsx workbook.");
            return 2;
        }

        try
        {
            await AviListWorkbookInspector.InspectAsync(
                path,
                output,
                cancellationToken);

            return 0;
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            await error.WriteLineAsync("Inspection cancelled.");
            return 130;
        }
        catch (Exception ex)
        {
            await error.WriteLineAsync(
                $"Inspection failed ({ex.GetType().Name}): {ex.Message}");

            return 1;
        }
    }
}
