using System;
using System.Collections.Generic;
using Spectre.Console;

namespace BakeryManagementSystem
{
    public static class TableDisplay
    {
        public static void Print(string[] headers, List<string[]> rows)
        {
            Print(headers, rows, null);
        }

        public static void Print(string[] headers, List<string[]> rows, bool[] rightAlign)
        {
            Table table = new Table();
            table.Border(TableBorder.Rounded);

            for (int c = 0; c < headers.Length; c++)
            {
                TableColumn column = new TableColumn(Markup.Escape(headers[c]));
                if (rightAlign != null && rightAlign[c])
                {
                    column.RightAligned();
                }
                table.AddColumn(column);
            }

            foreach (string[] row in rows)
            {
                string[] safe = new string[row.Length];
                for (int c = 0; c < row.Length; c++)
                {
                    safe[c] = Markup.Escape(row[c]);
                }
                table.AddRow(safe);
            }

            AnsiConsole.Write(table);
        }
    }
}
