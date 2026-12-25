using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ParkingGarage.Models;

public class SaveDataManager
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public void SaveData<T>(T data, string fileName)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name is required.", nameof(fileName));
        string fullPath = Path.GetFullPath(fileName);
        string? directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        string json = JsonSerializer.Serialize(data, Options);
        File.WriteAllText(fullPath, json);
        Console.WriteLine($"Data saved: {fullPath}");
    }
}

            //JsonSerializerOptions options = new JsonSerializerOptions
            //{
            //    WriteIndented = true
            //};

  