using Notatnik.Core.Models;

namespace Notatnik.Core.Storage;

/// <summary>
/// Odpowiada za bezpieczny odczyt i zapis notatek w pliku Markdown (notatki.md).
/// </summary>
public sealed class NoteRepository
{
    public NoteRepository(string? filePath = null)
    {
        FilePath = string.IsNullOrWhiteSpace(filePath)
            ? Path.Combine(Directory.GetCurrentDirectory(), "notatki.md")
            : Path.GetFullPath(filePath);
    }

    public string FilePath { get; }

    /// <summary>
    /// Wczytuje notatki z pliku. Gdy plik nie istnieje, zwraca pustą listę bez tworzenia pliku.
    /// </summary>
    public IReadOnlyList<Note> Load()
    {
        if (!File.Exists(FilePath))
        {
            return [];
        }

        try
        {
            string raw = File.ReadAllText(FilePath, MarkdownNoteParser.Utf8NoBom);
            return MarkdownNoteParser.Parse(raw);
        }
        catch (FormatException ex)
        {
            throw new NoteStorageException(
                $"Plik „{Path.GetFileName(FilePath)}” jest uszkodzony i nie został wczytany, aby chronić dane: {ex.Message}",
                ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NoteStorageException(
                $"Nie udało się odczytać pliku „{Path.GetFileName(FilePath)}”: {ex.Message}",
                ex);
        }
    }

    /// <summary>
    /// Zapisuje całą listę notatek atomowo przez plik tymczasowy, chroniąc istniejący plik przed utratą danych.
    /// </summary>
    public void SaveAll(IEnumerable<Note> notes)
    {
        ArgumentNullException.ThrowIfNull(notes);

        string serialized = MarkdownNoteParser.Serialize(notes);
        string? directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (File.Exists(FilePath) && (File.GetAttributes(FilePath) & FileAttributes.ReadOnly) != 0)
        {
            throw new NoteStorageException(
                $"Nie można zapisać pliku „{Path.GetFileName(FilePath)}”, ponieważ jest ustawiony tylko do odczytu.");
        }

        string tempPath = Path.Combine(
            directory ?? Directory.GetCurrentDirectory(),
            $".{Path.GetFileName(FilePath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            File.WriteAllText(tempPath, serialized, MarkdownNoteParser.Utf8NoBom);
            File.Move(tempPath, FilePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NoteStorageException(
                $"Nie udało się zapisać pliku „{Path.GetFileName(FilePath)}”: {ex.Message}",
                ex);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                try
                {
                    File.Delete(tempPath);
                }
                catch
                {
                    // Ignorujemy błąd sprzątania pliku tymczasowego, aby nie zamaskować głównego wyjątku.
                }
            }
        }
    }
}
