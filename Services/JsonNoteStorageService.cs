using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

public class JsonNoteStorageService : INoteStorageService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string StorageFilePath { get; }

    public JsonNoteStorageService(string? customFilePath = null)
    {
        if (!string.IsNullOrWhiteSpace(customFilePath))
        {
            StorageFilePath = customFilePath;
        }
        else
        {
            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataDir);
            StorageFilePath = Path.Combine(dataDir, "notes.json");
        }
    }

    public List<NoteItem> LoadNotes(out string? warningMessage)
    {
        warningMessage = null;

        if (!File.Exists(StorageFilePath))
        {
            return new List<NoteItem>();
        }

        try
        {
            using var reader = new StreamReader(StorageFilePath, Encoding.UTF8);
            string json = reader.ReadToEnd();

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<NoteItem>();
            }

            var notes = JsonSerializer.Deserialize<List<NoteItem>>(json, SerializerOptions);
            return notes ?? new List<NoteItem>();
        }
        catch (JsonException ex)
        {
            string backupPath = $"{StorageFilePath}.corrupt_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            try
            {
                File.Copy(StorageFilePath, backupPath, overwrite: true);
                warningMessage = $"Kayıt dosyası bozuk olduğu için yedeklendi ({Path.GetFileName(backupPath)}) ve yeni liste başlatıldı.\nDetay: {ex.Message}";
            }
            catch
            {
                warningMessage = $"Kayıt dosyası okunamadı ve yeni liste başlatıldı.\nDetay: {ex.Message}";
            }

            return new List<NoteItem>();
        }
        catch (IOException ex)
        {
            throw new IOException($"Not dosyası okunurken erişim hatası oluştu: {ex.Message}", ex);
        }
    }

    public void SaveNotes(IReadOnlyCollection<NoteItem> notes)
    {
        string? directory = Path.GetDirectoryName(StorageFilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(notes, SerializerOptions);

        string tempPath = $"{StorageFilePath}.tmp";
        using (var writer = new StreamWriter(tempPath, append: false, Encoding.UTF8))
        {
            writer.Write(json);
        }

        File.Move(tempPath, StorageFilePath, overwrite: true);
    }

    public void ExportNoteToTextFile(NoteItem note, string destinationPath)
    {
        if (note == null)
            throw new ArgumentNullException(nameof(note));

        if (string.IsNullOrWhiteSpace(destinationPath))
            throw new ArgumentException("Hedef dosya yolu boş olamaz.", nameof(destinationPath));

        using var writer = new StreamWriter(destinationPath, append: false, Encoding.UTF8);
        writer.WriteLine($"Başlık        : {note.Title}");
        writer.WriteLine($"Kategori      : {note.Category}");
        writer.WriteLine($"Oluşturulma   : {note.CreatedAt:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Son Güncelleme: {note.UpdatedAt:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine(new string('-', 50));
        writer.WriteLine(note.Content);
    }
}