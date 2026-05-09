using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace Minutes_Of_Meetings.Helpers
{
    public static class SqlDataReaderExtensions
    {
        public static bool HasColumn(this SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }

        public static DateTime? GetSafeDateTime(this SqlDataReader reader, string columnName)
        {
            if (reader.HasColumn(columnName) && !reader.IsDBNull(reader.GetOrdinal(columnName)))
            {
                return Convert.ToDateTime(reader[columnName]);
            }
            return null;
        }
        
        public static DateTime GetSafeDateTime(this SqlDataReader reader, string columnName, DateTime defaultValue)
        {
            if (reader.HasColumn(columnName) && !reader.IsDBNull(reader.GetOrdinal(columnName)))
            {
                return Convert.ToDateTime(reader[columnName]);
            }
            return defaultValue;
        }
    }
}
