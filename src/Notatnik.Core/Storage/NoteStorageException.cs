namespace Notatnik.Core.Storage;

/// <summary>
/// Sygnalizuje błąd odczytu lub zapisu pliku notatek z komunikatem po polsku.
/// </summary>
public sealed class NoteStorageException : Exception
{
    public NoteStorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
