using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICSVConvertible
{
    string GetCSVHeader();
    string ToCSV();
}

public static class CSVConverter
{
    public static string Convert<T>(IEnumerable<T> collection, bool includeHeader = true) where T : ICSVConvertible
    {
        // T csv = new T();
        string csv = null;
        foreach (T item in collection)
        {
            if (includeHeader)
            {
                csv ??= item.GetCSVHeader() + "\r\n";
            }
            else
            {
                csv = string.Empty;
            }
            csv += item.ToCSV() + "\r\n";
        }
        return csv;
    }
}
