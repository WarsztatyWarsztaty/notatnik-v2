using Notatnik.Core.Models;
using Notatnik.Core.Storage;

namespace Notatnik.Core.Services;

/// <summary>
/// Wynik operacji na notatkach zawierający komunikat po polsku.
/// </summary>
public sealed record NoteOperationResult(
    bool Success,
    string Message,
    Note? Note = null,
    bool Changed = false);

/// <summary>
/// Zarządza kolekcją notatek, walidacją, sortowaniem oraz bezpiecznym zapisem w repozytorium.
/// </summary>
public sealed class NoteService
{
    private readonly NoteRepository _repository;
    private readonly Func<DateTime> _clock;
    private List<Note> _notes = [];

    public NoteService(NoteRepository repository, Func<DateTime>? clock = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _clock = clock ?? (() => DateTime.Now);
    }

    public IReadOnlyList<Note> Notes => _notes;

    public bool IsStorageCorrupted { get; private set; }

    public string FilePath => _repository.FilePath;

    /// <summary>
    /// Wczytuje notatki z pliku i sortuje je od najnowszej do najstarszej.
    /// </summary>
    public NoteOperationResult Load()
    {
        try
        {
            IReadOnlyList<Note> loaded = _repository.Load();
            _notes = SortNotes(loaded);
            IsStorageCorrupted = false;

            string message = _notes.Count == 0
                ? "Brak zapisanych notatek."
                : $"Wczytano notatek: {_notes.Count}.";

            return new NoteOperationResult(true, message);
        }
        catch (NoteStorageException ex)
        {
            _notes = [];
            IsStorageCorrupted = true;
            return new NoteOperationResult(false, ex.Message);
        }
    }

    /// <summary>
    /// Tworzy i zapisuje nową notatkę po sprawdzeniu tytułu i treści.
    /// </summary>
    public NoteOperationResult AddNote(string title, string content)
    {
        if (IsStorageCorrupted)
        {
            return CorruptedStorageBlockedResult();
        }

        if (!TryValidateInputs(title, content, out string normalizedTitle, out string normalizedContent, out string error))
        {
            return new NoteOperationResult(false, error);
        }

        DateTime now = TruncateToSeconds(_clock());
        Note created = new(Guid.NewGuid(), normalizedTitle, normalizedContent, now, now);

        List<Note> candidate = [.. _notes, created];
        candidate = SortNotes(candidate);

        return PersistCandidate(candidate, created, "Zapisano nową notatkę.");
    }

    /// <summary>
    /// Aktualizuje istniejącą notatkę bez tworzenia duplikatu oraz z zachowaniem GUID i daty utworzenia.
    /// </summary>
    public NoteOperationResult UpdateNote(Guid id, string title, string content)
    {
        if (IsStorageCorrupted)
        {
            return CorruptedStorageBlockedResult();
        }

        if (!TryValidateInputs(title, content, out string normalizedTitle, out string normalizedContent, out string error))
        {
            return new NoteOperationResult(false, error);
        }

        int existingIndex = _notes.FindIndex(n => n.Id == id);
        if (existingIndex < 0)
        {
            return new NoteOperationResult(false, "Nie znaleziono wskazanej notatki do edycji.");
        }

        Note existing = _notes[existingIndex];
        if (string.Equals(existing.Title, normalizedTitle, StringComparison.Ordinal)
            && string.Equals(existing.Content, normalizedContent, StringComparison.Ordinal))
        {
            return new NoteOperationResult(true, "Brak zmian do zapisania.", existing, Changed: false);
        }

        DateTime now = TruncateToSeconds(_clock());
        Note updated = new(existing.Id, normalizedTitle, normalizedContent, existing.CreatedAt, now);

        List<Note> candidate = [.. _notes];
        candidate[existingIndex] = updated;
        candidate = SortNotes(candidate);

        return PersistCandidate(candidate, updated, "Zaktualizowano notatkę.");
    }

    /// <summary>
    /// Usuwa wskazaną notatkę z listy i z pliku notatki.md.
    /// </summary>
    public NoteOperationResult DeleteNote(Guid id)
    {
        if (IsStorageCorrupted)
        {
            return CorruptedStorageBlockedResult();
        }

        int existingIndex = _notes.FindIndex(n => n.Id == id);
        if (existingIndex < 0)
        {
            return new NoteOperationResult(false, "Nie znaleziono wskazanej notatki do usunięcia.");
        }

        List<Note> candidate = [.. _notes];
        candidate.RemoveAt(existingIndex);

        return PersistCandidate(candidate, null, "Usunięto notatkę.");
    }

    private NoteOperationResult PersistCandidate(List<Note> candidate, Note? targetNote, string successMessage)
    {
        try
        {
            _repository.SaveAll(candidate);
            _notes = candidate;
            return new NoteOperationResult(true, successMessage, targetNote, Changed: true);
        }
        catch (NoteStorageException ex)
        {
            return new NoteOperationResult(false, ex.Message);
        }
    }

    private static bool TryValidateInputs(
        string title,
        string content,
        out string normalizedTitle,
        out string normalizedContent,
        out string error)
    {
        normalizedTitle = MarkdownNoteParser.NormalizeTitle(title);
        normalizedContent = MarkdownNoteParser.NormalizeLineEndings(content);

        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            error = "Tytuł notatki nie może być pusty.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(normalizedContent))
        {
            error = "Treść notatki nie może być pusta.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static List<Note> SortNotes(IEnumerable<Note> notes)
    {
        return notes
            .OrderByDescending(n => n.UpdatedAt)
            .ThenByDescending(n => n.CreatedAt)
            .ToList();
    }

    private static DateTime TruncateToSeconds(DateTime value)
    {
        return new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second, value.Kind);
    }

    private static NoteOperationResult CorruptedStorageBlockedResult()
    {
        return new NoteOperationResult(
            false,
            "Zapis jest zablokowany, ponieważ plik notatki.md jest uszkodzony. Napraw plik i uruchom program ponownie.");
    }
}
