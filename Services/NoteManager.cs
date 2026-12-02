using System;
using System.Collections.Generic;
using System.Linq;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

public class NoteManager
{
    private readonly INoteStorageService _storageService;
    private readonly List<NoteItem> _notes = new();

    public bool AutoSaveEnabled { get; set; } = true;
    public int TotalCount => _notes.Count;
    public string StorageFilePath => _storageService.StorageFilePath;

    public NoteManager(INoteStorageService storageService)
    {
        _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
    }

    public string? InitializeFromStorage()
    {
        var loaded = _storageService.LoadNotes(out string? warningMessage);
        _notes.Clear();
        _notes.AddRange(loaded.OrderByDescending(n => n.UpdatedAt));
        return warningMessage;
    }

    public IReadOnlyList<NoteItem> GetAllNotes()
    {
        return _notes
            .OrderByDescending(n => n.UpdatedAt)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<NoteItem> SearchAndFilter(string? searchQuery, string? categoryFilter)
    {
        IEnumerable<NoteItem> query = _notes;

        if (!string.IsNullOrWhiteSpace(categoryFilter) &&
            !categoryFilter.Equals("Tümü", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(n => n.Category.Equals(categoryFilter.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            string term = searchQuery.Trim();
            query = query.Where(n =>
                n.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                n.Content.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderByDescending(n => n.UpdatedAt)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<string> GetCategories()
    {
        var defaults = new[] { "Genel", "Ders Notları", "Yapılacaklar", "Kişisel" };
        return defaults
            .Concat(_notes.Select(n => n.Category))
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
            .ToList()
            .AsReadOnly();
    }

    public NoteItem AddNote(string title, string content, string category)
    {
        var note = new NoteItem(title, content, category);
        _notes.Insert(0, note);

        if (AutoSaveEnabled)
        {
            SaveAll();
        }

        return note;
    }

    public bool UpdateNote(Guid id, string title, string content, string category)
    {
        var existing = _notes.FirstOrDefault(n => n.Id == id);
        if (existing == null) return false;

        existing.Update(title, content, category);

        if (AutoSaveEnabled)
        {
            SaveAll();
        }

        return true;
    }

    public bool DeleteNote(Guid id)
    {
        var existing = _notes.FirstOrDefault(n => n.Id == id);
        if (existing == null) return false;

        _notes.Remove(existing);

        if (AutoSaveEnabled)
        {
            SaveAll();
        }

        return true;
    }

    public void SaveAll()
    {
        _storageService.SaveNotes(_notes);
    }

    public void ExportNoteToText(Guid id, string destinationPath)
    {
        var existing = _notes.FirstOrDefault(n => n.Id == id)
            ?? throw new KeyNotFoundException("Dışa aktarılacak not bulunamadı.");

        _storageService.ExportNoteToTextFile(existing, destinationPath);
    }
}