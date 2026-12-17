using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.Windows.Storage.Pickers;

namespace Labyr_GameSaveEditor;

public sealed partial class MainWindow : Window
{
    private bool _operationInProgress;
    private bool _allowClose;

    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/AppIcon.ico");
        AppWindow.Closing += AppWindow_Closing;
    }

    private async void OpenMenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (_operationInProgress)
        {
            return;
        }

        _operationInProgress = true;
        OpenMenuItem.IsEnabled = false;
        try
        {
            var picker = new FileOpenPicker(AppWindow.Id);
            picker.FileTypeFilter.Add(".save");
            var file = await picker.PickSingleFileAsync();
            if (file is null)
            {
                return;
            }

            var existing = FileTabs.TabItems.OfType<TabViewItem>()
                .FirstOrDefault(tab => tab.Tag is SaveDocument document &&
                    string.Equals(document.Path, file.Path, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                FileTabs.SelectedItem = existing;
                return;
            }

            using var reader = new StreamReader(file.Path, new UTF8Encoding(false, true), true);
            var content = await reader.ReadToEndAsync();
            var document = new SaveDocument(file.Path, content, reader.CurrentEncoding);
            var editor = new TextBox
            {
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Text = content,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            };
            ScrollViewer.SetVerticalScrollBarVisibility(editor, ScrollBarVisibility.Auto);

            var tab = new TabViewItem { Content = editor, Tag = document };
            document.SavedText = editor.Text;
            UpdateTabHeader(tab, document, editor);
            editor.TextChanged += (_, _) => UpdateTabHeader(tab, document, editor);
            FileTabs.TabItems.Add(tab);
            FileTabs.SelectedItem = tab;
            editor.Focus(FocusState.Programmatic);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or COMException or DecoderFallbackException)
        {
            await ShowErrorAsync("Unable to open file", ex);
        }
        finally
        {
            OpenMenuItem.IsEnabled = true;
            _operationInProgress = false;
        }
    }

    private async void SaveAccelerator_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        if (_operationInProgress || FileTabs.SelectedItem is not TabViewItem tab)
        {
            return;
        }

        _operationInProgress = true;
        try
        {
            await SaveAsync(tab);
        }
        finally
        {
            _operationInProgress = false;
        }
    }

    private async void FileTabs_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
    {
        if (_operationInProgress || args.Tab is not TabViewItem tab)
        {
            return;
        }

        _operationInProgress = true;
        try
        {
            if (await ConfirmCloseAsync(tab))
            {
                FileTabs.TabItems.Remove(tab);
            }
        }
        finally
        {
            _operationInProgress = false;
        }
    }

    private async void AppWindow_Closing(AppWindow sender, AppWindowClosingEventArgs args)
    {
        if (_allowClose)
        {
            return;
        }

        args.Cancel = true;
        if (_operationInProgress)
        {
            return;
        }

        _operationInProgress = true;
        try
        {
            foreach (var tab in FileTabs.TabItems.OfType<TabViewItem>().ToArray())
            {
                if (!await ConfirmCloseAsync(tab))
                {
                    return;
                }
            }

            _allowClose = true;
            Close();
        }
        finally
        {
            _operationInProgress = false;
        }
    }

    private async Task<bool> ConfirmCloseAsync(TabViewItem tab)
    {
        var document = (SaveDocument)tab.Tag;
        var editor = (TextBox)tab.Content;
        if (editor.Text == document.SavedText)
        {
            return true;
        }

        FileTabs.SelectedItem = tab;
        var dialog = new ContentDialog
        {
            Title = "Unsaved changes",
            Content = $"Save changes to {Path.GetFileName(document.Path)}?",
            PrimaryButtonText = "Save",
            SecondaryButtonText = "Discard",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = WindowRoot.XamlRoot
        };
        var result = await dialog.ShowAsync();
        return result switch
        {
            ContentDialogResult.Primary => await SaveAsync(tab) && editor.Text == document.SavedText,
            ContentDialogResult.Secondary => true,
            _ => false
        };
    }

    private async Task<bool> SaveAsync(TabViewItem tab)
    {
        var document = (SaveDocument)tab.Tag;
        var editor = (TextBox)tab.Content;
        var text = editor.Text;
        if (text == document.SavedText)
        {
            return true;
        }

        try
        {
            var normalized = text.Replace("\r\n", "\n").Replace('\r', '\n')
                .Replace("\n", document.NewLine);
            await File.WriteAllTextAsync(document.Path, normalized, document.Encoding);
            document.SavedText = text;
            UpdateTabHeader(tab, document, editor);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or EncoderFallbackException)
        {
            await ShowErrorAsync("Unable to save file", ex);
            return false;
        }
    }

    private static void UpdateTabHeader(TabViewItem tab, SaveDocument document, TextBox editor)
    {
        tab.Header = Path.GetFileName(document.Path) + (editor.Text == document.SavedText ? "" : " *");
    }

    private async Task ShowErrorAsync(string title, Exception exception)
    {
        var dialog = new ContentDialog
        {
            Title = title,
            Content = exception.Message,
            CloseButtonText = "OK",
            XamlRoot = WindowRoot.XamlRoot
        };
        await dialog.ShowAsync();
    }

    private sealed class SaveDocument(string path, string content, Encoding encoding)
    {
        public string Path { get; } = path;
        public Encoding Encoding { get; } = encoding;
        public string SavedText { get; set; } = content;
        public string NewLine { get; } = DetectNewLine(content);

        private static string DetectNewLine(string text)
        {
            var index = text.IndexOfAny(['\r', '\n']);
            if (index < 0)
            {
                return Environment.NewLine;
            }

            return text[index] == '\r' && index + 1 < text.Length && text[index + 1] == '\n'
                ? "\r\n" : text[index].ToString();
        }
    }
}
