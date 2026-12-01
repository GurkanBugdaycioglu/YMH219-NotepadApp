using System.Collections.Generic;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

public interface INoteStorageService
{
    string StorageFilePath { get; }
    List<NoteItem> LoadNotes(out string? warningMessage);
    void SaveNotes(IReadOnlyCollection<NoteItem> notes);
    void ExportNoteToTextFile(NoteItem note, string destinationPath);
}