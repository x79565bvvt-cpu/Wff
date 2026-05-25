using System;
using System.Data;
using System.IO;
using System.Xml;

namespace BookDirectory
{
    public static class DataHelper
    {
        public static void ExportToCsv(DataTable table, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // Заголовки
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    writer.Write(table.Columns[i].ColumnName);
                    if (i < table.Columns.Count - 1)
                        writer.Write(",");
                }
                writer.WriteLine();

                // Данные
                foreach (DataRow row in table.Rows)
                {
                    for (int i = 0; i < table.Columns.Count; i++)
                    {
                        string value = row[i].ToString();
                        if (value.Contains(","))
                            value = $"\"{value}\"";
                        writer.Write(value);
                        if (i < table.Columns.Count - 1)
                            writer.Write(",");
                    }
                    writer.WriteLine();
                }
            }
        }

        public static DataTable ImportFromCsv(string filePath)
        {
            DataTable table = new DataTable();

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line = reader.ReadLine();
                if (line != null)
                {
                    string[] headers = line.Split(',');
                    foreach (string header in headers)
                    {
                        table.Columns.Add(header);
                    }
                }

                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(',');
                    table.Rows.Add(values);
                }
            }

            return table;
        }
    }
}