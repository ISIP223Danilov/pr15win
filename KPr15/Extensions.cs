using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPr15
{
    static class Extensions
    {
        public static DataTable ToDataTable(this IEnumerable<IDictionary<string, object>> list)
        {
            DataTable dt = new DataTable();
            foreach (var item in list)
            {
                foreach (var key in item.Keys)
                    if (!dt.Columns.Contains(key))
                        dt.Columns.Add(key);
            }

            foreach (var item in list)
            {
                object[] row = new object[dt.Columns.Count];
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    object maybe_cell;
                    item.TryGetValue(dt.Columns[i].ToString(), out maybe_cell);
                    row[i] = maybe_cell;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
