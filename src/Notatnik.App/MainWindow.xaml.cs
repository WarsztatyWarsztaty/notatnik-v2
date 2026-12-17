using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Notatnik.Core.Models;
using Notatnik.Core.Services;
using Notatnik.Core.Storage;

namespace Notatnik.App;

/// <summary>
/// Element wyświetlany na liście zapisanych notatek.
/// </summary>
internal sealed class NoteListItem
{
    public NoteListItem(Note note)
    {
        Note = note;
        Title = note.Title;
        FormattedUpdatedAt = $"Zmieniono: {note.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}";
    }

    public Note Note { get; }

    public string Title { get; }

    public string FormattedUpdatedAt { get; }
}

/// <summary>
/// Główne okno aplikacji Notatnik łączące interfejs WPF z warstwą serwisu.
/// </summary>
public partial class MainWindow : Window
{
    private static readonly Brush SuccessTextBrush = new SolidColorBrush(Color.FromRgb(22, 101, 52));
    private static readonly Brush ErrorTextBrush = new SolidColorBrush(Color.FromRgb(153, 27, 27));
    private static readonly Brush NeutralTextBrush = new SolidColorBrush(Color.FromRgb(31, 41, 55));

    private readonly NoteService _service;
    private Guid? _selectedNoteId;
    private string _originalTitle = string.Empty;
    private string _originalContent = string.Empty;
    private bool _suppressSelectionChanged;

    public MainWindow()
    {
        InitializeComponent();

        _service = new NoteService(new NoteRepository());

        NewButton.Click += OnNewNoteClick;
        SaveButton.Click += OnSaveNoteClick;
        DeleteButton.Click += OnDeleteNoteClick;
        NotesListBox.SelectionChanged += OnNotesListSelectionChanged;
        Closing += OnWindowClosing;

        LoadInitialState();
    }

    private void LoadInitialState()
    {
        NoteOperationResult loadResult = _service.Load();
        RefreshNotesList(selectedId: null);
        ApplyCorruptedStorageState(_service.IsStorageCorrupted);

        if (loadResult.Success)
        {
            SetStatus(loadResult.Message, isError: false);
        }
        else
        {
            SetStatus(loadResult.Message, isError: true);
        }
    }

    private void OnNewNoteClick(object sender, RoutedEventArgs e)
    {
        if (!ConfirmDiscardUnsavedChanges())
        {
            return;
        }

        SwitchToNewNoteMode();
        SetStatus("Tryb nowej notatki.", isError: false);
    }

    private void OnSaveNoteClick(object sender, RoutedEventArgs e)
    {
        NoteOperationResult result = _selectedNoteId is Guid id
            ? _service.UpdateNote(id, TitleTextBox.Text, ContentTextBox.Text)
            : _service.AddNote(TitleTextBox.Text, ContentTextBox.Text);

        if (!result.Success)
        {
            SetStatus(result.Message, isError: true);
            return;
        }

        if (result.Note is Note saved)
        {
            _selectedNoteId = saved.Id;
            _originalTitle = saved.Title;
            _originalContent = saved.Content;

            _suppressSelectionChanged = true;
            try
            {
                TitleTextBox.Text = saved.Title;
                ContentTextBox.Text = saved.Content;
            }
            finally
            {
                _suppressSelectionChanged = false;
            }

            ModeTextBlock.Text = "Edycja notatki";
            DeleteButton.IsEnabled = !_service.IsStorageCorrupted;
            RefreshNotesList(saved.Id);
        }

        SetStatus(result.Message, isError: false);
    }

    private void OnDeleteNoteClick(object sender, RoutedEventArgs e)
    {
        if (_selectedNoteId is not Guid id)
        {
            return;
        }

        string titleForPrompt = string.IsNullOrWhiteSpace(_originalTitle) ? "wybraną notatkę" : $"„{_originalTitle}”";
        MessageBoxResult confirmation = MessageBox.Show(
            this,
            $"Czy na pewno usunąć notatkę {titleForPrompt}?",
            "Potwierdzenie usunięcia",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirmation != MessageBoxResult.Yes)
        {
            SetStatus("Anulowano usunięcie notatki.", isError: false);
            return;
        }

        NoteOperationResult result = _service.DeleteNote(id);
        if (!result.Success)
        {
            SetStatus(result.Message, isError: true);
            return;
        }

        RefreshNotesList(selectedId: null);
        SwitchToNewNoteMode();
        SetStatus(result.Message, isError: false);
    }

    private void OnNotesListSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressSelectionChanged)
        {
            return;
        }

        if (NotesListBox.SelectedItem is not NoteListItem selectedItem)
        {
            return;
        }

        if (_selectedNoteId == selectedItem.Note.Id)
        {
            return;
        }

        if (!ConfirmDiscardUnsavedChanges())
        {
            RestoreListSelection(_selectedNoteId);
            return;
        }

        LoadNoteIntoEditor(selectedItem.Note);
        SetStatus($"Wybrano notatkę „{selectedItem.Note.Title}”.", isError: false);
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        if (!ConfirmDiscardUnsavedChanges())
        {
            e.Cancel = true;
        }
    }

    private void RefreshNotesList(Guid? selectedId)
    {
        _suppressSelectionChanged = true;
        try
        {
            List<NoteListItem> items = _service.Notes.Select(n => new NoteListItem(n)).ToList();
            NotesListBox.ItemsSource = items;

            if (selectedId is Guid id)
            {
                NotesListBox.SelectedItem = items.FirstOrDefault(i => i.Note.Id == id);
            }
            else
            {
                NotesListBox.SelectedItem = null;
            }
        }
        finally
        {
            _suppressSelectionChanged = false;
        }
    }

    private void RestoreListSelection(Guid? previousId)
    {
        _suppressSelectionChanged = true;
        try
        {
            if (NotesListBox.ItemsSource is IEnumerable<NoteListItem> items)
            {
                NotesListBox.SelectedItem = previousId is Guid id
                    ? items.FirstOrDefault(i => i.Note.Id == id)
                    : null;
            }
        }
        finally
        {
            _suppressSelectionChanged = false;
        }
    }

    private void LoadNoteIntoEditor(Note note)
    {
        _selectedNoteId = note.Id;
        _originalTitle = note.Title;
        _originalContent = note.Content;

        TitleTextBox.Text = note.Title;
        ContentTextBox.Text = note.Content;
        ModeTextBlock.Text = "Edycja notatki";
        DeleteButton.IsEnabled = !_service.IsStorageCorrupted;
    }

    private void SwitchToNewNoteMode()
    {
        _selectedNoteId = null;
        _originalTitle = string.Empty;
        _originalContent = string.Empty;

        _suppressSelectionChanged = true;
        try
        {
            NotesListBox.SelectedItem = null;
        }
        finally
        {
            _suppressSelectionChanged = false;
        }

        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        ModeTextBlock.Text = "Nowa notatka";
        DeleteButton.IsEnabled = false;
        TitleTextBox.Focus();
    }

    private bool HasUnsavedChanges()
    {
        string currentTitle = MarkdownNoteParser.NormalizeTitle(TitleTextBox.Text);
        string currentContent = MarkdownNoteParser.NormalizeLineEndings(ContentTextBox.Text);

        return !string.Equals(currentTitle, _originalTitle, StringComparison.Ordinal)
            || !string.Equals(currentContent, _originalContent, StringComparison.Ordinal);
    }

    private bool ConfirmDiscardUnsavedChanges()
    {
        if (!HasUnsavedChanges())
        {
            return true;
        }

        MessageBoxResult result = MessageBox.Show(
            this,
            "Masz niezapisane zmiany w edytorze. Czy na pewno chcesz je porzucić?",
            "Niezapisane zmiany",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        return result == MessageBoxResult.Yes;
    }

    private void ApplyCorruptedStorageState(bool isCorrupted)
    {
        SaveButton.IsEnabled = !isCorrupted;
        NewButton.IsEnabled = !isCorrupted;
        DeleteButton.IsEnabled = !isCorrupted && _selectedNoteId is not null;
    }

    private void SetStatus(string message, bool isError)
    {
        StatusTextBlock.Text = message;
        StatusTextBlock.Foreground = isError
            ? ErrorTextBrush
            : (string.IsNullOrWhiteSpace(message) ? NeutralTextBrush : SuccessTextBrush);
    }
}
