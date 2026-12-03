namespace BookCollection.UI;

public static class TablePrinter
{
    public static void Print(string[] headers, IReadOnlyList<string[]> rows)
    {
        if (rows.Count == 0)
        {
            Console.WriteLine("— Результат пуст —");
            return;
        }

        var widths = new int[headers.Length];
        for (int c = 0; c < headers.Length; c++)
        {
            widths[c] = headers[c].Length;
            foreach (var row in rows)
                widths[c] = Math.Max(widths[c], DisplayWidth(row[c]));
        }

        var sep = BuildSeparator(widths);
        Console.WriteLine(sep);
        WriteRow(headers, widths);
        Console.WriteLine(sep);
        foreach (var row in rows) WriteRow(row, widths);
        Console.WriteLine(sep);
        Console.WriteLine($"Всего строк: {rows.Count}");
    }

    public static void ExportCsv(string path, string[] headers, IReadOnlyList<string[]> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(';', headers.Select(Escape)));
        foreach (var row in rows)
            sb.AppendLine(string.Join(';', row.Select(Escape)));
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        Console.WriteLine($"Сохранено в {path}");
    }

    private static string Escape(string s) =>
        s.Contains(';') || s.Contains('"') || s.Contains('\n')
            ? "\"" + s.Replace("\"", "\"\"") + "\""
            : s;

    private static void WriteRow(string[] cells, int[] widths)
    {
        for (int i = 0; i < cells.Length; i++)
            Console.Write(" " + Pad(cells[i], widths[i]) + " |");
        Console.WriteLine();
    }

    private static string BuildSeparator(int[] widths) =>
        "+" + string.Join("+", widths.Select(w => new string('-', w + 2))) + "+";

    private static string Pad(string s, int width) =>
        s + new string(' ', Math.Max(0, width - DisplayWidth(s)));

    private static int DisplayWidth(string s)
    {
        int w = 0;
        foreach (var ch in s)
            w += ch > 0x2E80 && ch < 0xA4D0 ? 2 : 1;
        return w;
    }
}