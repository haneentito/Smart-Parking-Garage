using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ParkingGarage.Models;

public class LoadDataManager
{
    public T? LoadData<T>(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name is required.", nameof(fileName));
        string fullPath = Path.GetFullPath(fileName);
        if (!File.Exists(fullPath)) return default;
        string json = File.ReadAllText(fullPath);
        return JsonSerializer.Deserialize<T>(json);
    }
}

//if (!File.Exists(fileName))
//            {
//                Console.WriteLine("file not found ");
//                return default;
//            }
//            string json = File.ReadAllText(fileName);
//T? data = JsonSerializer.Deserialize<T>(json);
//Console.WriteLine("DATA LOADED SUCCESSFULLY ");
//return data;
