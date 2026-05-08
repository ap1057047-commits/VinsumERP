using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Helpers
{
    public static class ToDictionaryListHelper
    {
        public static async Task<List<Dictionary<string, object>>> ToDictionaryList(DbCommand cmd, CancellationToken ct)
        {
            var list = new List<Dictionary<string, object>>();

            using var reader = await cmd.ExecuteReaderAsync(ct);

            while (await reader.ReadAsync(ct))
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] =
                        reader.IsDBNull(i) ? null : reader.GetValue(i);

                list.Add(row);
            }

            return list;
        }
    }
}
