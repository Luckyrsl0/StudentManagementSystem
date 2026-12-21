using System;
using System.Data;
using System.Text;

namespace StudentManagementSystem.Control
{
    /// <summary>
    /// Ginagmay nga helper methods nga gigamit sa tanang searchable controls
    /// para dili na mag-repeat ang parehas nga filter logic each control.
    /// </summary>
    internal static class SearchFilterHelper
    {
        /// <summary>
        /// Mu-filter sa tanang text columns sa DataTable gamit ang DataView
        /// RowFilter (case-insensitive). Kung way text, mu-balik sa full list.
        /// Safe sa null, blank, ug special characters (% * [ ]).
        /// </summary>
        public static void ApplyRowFilter(DataTable? table, string? searchText)
        {
            if (table == null) return;

            string trimmed = (searchText ?? string.Empty).Trim();

            if (trimmed.Length == 0)
            {
                table.DefaultView.RowFilter = string.Empty;
                return;
            }

            string escaped = EscapeLikeValue(trimmed);

            StringBuilder filter = new StringBuilder();
            bool first = true;

            foreach (DataColumn col in table.Columns)
            {
                if (col.DataType != typeof(string) && col.DataType != typeof(object))
                    continue;

                if (!first) filter.Append(" OR ");
                first = false;

                filter
                    .Append("ISNULL(")
                    .Append('[').Append(col.ColumnName).Append(']')
                    .Append(", '') LIKE '%").Append(escaped).Append("%'");
            }

            // Wala kay searchable text columns - ipakita ang tanan aron dili
            // ingon nga nawala ang data
            if (first)
            {
                table.DefaultView.RowFilter = string.Empty;
                return;
            }

            try
            {
                table.DefaultView.RowFilter = filter.ToString();
            }
            catch (SyntaxErrorException)
            {
                // Kung naay weird nga input nga dili ma-handle sa filter syntax
                table.DefaultView.RowFilter = string.Empty;
            }
        }

        /// <summary>
        /// Single-pass escape sa LIKE special characters (% * [ ]) aron dili
        /// ma-interpret nga wildcard o character set ang literal nga text.
        /// </summary>
        private static string EscapeLikeValue(string value)
        {
            StringBuilder sb = new StringBuilder(value.Length + 8);

            foreach (char c in value)
            {
                switch (c)
                {
                    case '[':
                        sb.Append("[[]");
                        break;
                    case ']':
                        sb.Append("[]]");
                        break;
                    case '%':
                        sb.Append("[%]");
                        break;
                    case '*':
                        sb.Append("[*]");
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }

            return sb.ToString();
        }
    }
}
