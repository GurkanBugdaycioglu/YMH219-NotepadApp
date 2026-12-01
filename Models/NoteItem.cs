using System;

namespace YMH219_NotepadApp.Models;

public class NoteItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = "Genel";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public NoteItem()
    {
    }

    public NoteItem(string title, string content, string category = "Genel")
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(title));

        Title = title.Trim();
        Content = content ?? string.Empty;
        Category = string.IsNullOrWhiteSpace(category) ? "Genel" : category.Trim();
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
    }

    public void Update(string title, string content, string category)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(title));

        Title = title.Trim();
        Content = content ?? string.Empty;
        Category = string.IsNullOrWhiteSpace(category) ? "Genel" : category.Trim();
        UpdatedAt = DateTime.Now;
    }

    public override string ToString()
    {
        return $"[{Category}] {Title}  —  ({UpdatedAt:dd.MM.yyyy HH:mm})";
    }
}