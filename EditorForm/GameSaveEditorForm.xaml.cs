using System.Text;
using System.Xml;
using System.Xml.Linq;
using Labyr_GameSaveEditor.Classes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Labyr_GameSaveEditor.EditorForm;

public sealed partial class GameSaveEditorForm : UserControl
{
    private GameSaveXml? _xml;
    private string _text = "";
    private string _rawTextSnapshot = "";
    private bool _changingMode;
    private IReadOnlyList<string> _prisoners = Array.Empty<string>();

    public GameSaveEditorForm()
    {
        InitializeComponent();
    }

    public event EventHandler? DocumentChanged;

    public string Text
    {
        get
        {
            if (AdvancedToggle.IsOn)
            {
                SyncRawText();
            }
            return _text;
        }
    }

    public void Load(string text)
    {
        _xml = GameSaveXml.Parse(text);
        _prisoners = DataUpdate.LoadPrisoners();
        _text = text;
        BuildForm();
    }

    public void UpdatePrisoners(IReadOnlyList<string> prisoners)
    {
        _prisoners = prisoners;
        if (_xml is not null && !AdvancedToggle.IsOn)
        {
            BuildForm();
        }
    }

    public string GetSaveText(Encoding encoding)
    {
        GameSaveXml xml;
        if (AdvancedToggle.IsOn)
        {
            SyncRawText();
            try
            {
                xml = GameSaveXml.Parse(_text);
                ClearXmlError();
            }
            catch (Exception ex) when (ex is XmlException or InvalidDataException)
            {
                ShowXmlError(ex.Message);
                throw;
            }
        }
        else
        {
            xml = _xml!;
        }

        var aligned = xml.AlignDeclarationEncoding(_text, encoding);
        if (aligned != _text)
        {
            _text = aligned;
            if (AdvancedToggle.IsOn)
            {
                SetRawEditorText(_text);
            }
            DocumentChanged?.Invoke(this, EventArgs.Empty);
        }
        return _text;
    }

    private void AdvancedToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_changingMode || _xml is null)
        {
            return;
        }

        if (AdvancedToggle.IsOn)
        {
            SetRawEditorText(_text);
            FormScrollViewer.Visibility = Visibility.Collapsed;
            XmlEditorPanel.Visibility = Visibility.Visible;
        }
        else
        {
            SyncRawText();
            try
            {
                _xml = GameSaveXml.Parse(_text);
            }
            catch (Exception ex) when (ex is XmlException or InvalidDataException)
            {
                ShowXmlError(ex.Message);
                _changingMode = true;
                AdvancedToggle.IsOn = true;
                _changingMode = false;
                return;
            }

            ClearXmlError();
            BuildForm();
            XmlEditorPanel.Visibility = Visibility.Collapsed;
            FormScrollViewer.Visibility = Visibility.Visible;
        }
    }

    private void XmlEditor_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_changingMode && AdvancedToggle.IsOn)
        {
            SyncRawText();
        }
    }

    private void SetRawEditorText(string text)
    {
        _changingMode = true;
        XmlEditor.Text = text;
        _rawTextSnapshot = XmlEditor.Text;
        _changingMode = false;
    }

    private void SyncRawText()
    {
        if (_rawTextSnapshot != XmlEditor.Text)
        {
            _rawTextSnapshot = XmlEditor.Text;
            _text = _rawTextSnapshot;
            ClearXmlError();
            DocumentChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BuildForm()
    {
        FormPanel.Children.Clear();
        foreach (var element in _xml!.Document.Root!.Elements())
        {
            FormPanel.Children.Add(CreateElementEditor(element));
        }
    }

    private FrameworkElement CreateElementEditor(XElement element)
    {
        if (element.Name == "EscapedPrisoners" && element.Parent?.Name == "GameSaveData")
        {
            return CreatePrisonersEditor(element);
        }
        if (IsList(element))
        {
            return CreateListEditor(element);
        }
        if (!element.HasElements)
        {
            var textBox = new TextBox
            {
                Header = element.Name.LocalName,
                Text = element.Value,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            textBox.TextChanged += (_, _) =>
            {
                if (element.Document == _xml?.Document && element.Value != textBox.Text)
                {
                    GameSaveXml.SetElementValue(element, textBox.Text);
                    UpdateText();
                }
            };
            return textBox;
        }

        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock
        {
            Text = element.Name.LocalName,
            FontSize = 20
        });
        foreach (var child in element.Elements())
        {
            panel.Children.Add(CreateElementEditor(child));
        }
        return new Border { Padding = new Thickness(12), Child = panel };
    }

    private FrameworkElement CreatePrisonersEditor(XElement list)
    {
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock
        {
            Text = list.Name.LocalName,
            FontSize = 20
        });

        var savedNames = list.Elements("string").Select(item => item.Value).Distinct(StringComparer.Ordinal);
        var knownNames = new HashSet<string>(_prisoners, StringComparer.Ordinal);
        var names = _prisoners.Concat(savedNames.Where(name => !knownNames.Contains(name))).ToArray();
        if (names.Length == 0)
        {
            panel.Children.Add(new TextBlock { Text = "No prisoners found in Prisoners.txt." });
        }

        foreach (var name in names)
        {
            var checkBox = new CheckBox
            {
                Content = knownNames.Contains(name) ? name : $"{name} (not in Prisoners.txt)",
                IsChecked = list.Elements("string").Any(item => item.Value == name)
            };
            checkBox.Checked += (_, _) =>
            {
                if (list.Document == _xml?.Document && !list.Elements("string").Any(item => item.Value == name))
                {
                    GameSaveXml.AddListItem(list, new XElement("string", name));
                    UpdateText();
                }
            };
            checkBox.Unchecked += (_, _) =>
            {
                if (list.Document != _xml?.Document)
                {
                    return;
                }

                foreach (var item in list.Elements("string").Where(item => item.Value == name).ToArray())
                {
                    GameSaveXml.RemoveListItem(item);
                }
                UpdateText();
            };
            panel.Children.Add(checkBox);
        }
        return new Border { Padding = new Thickness(12), Child = panel };
    }

    private FrameworkElement CreateListEditor(XElement list)
    {
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock
        {
            Text = list.Name.LocalName,
            FontSize = 20
        });

        var itemName = list.Name.LocalName == "Inventory" ? "InventoryItem" : "string";
        foreach (var item in list.Elements())
        {
            var itemPanel = new StackPanel { Spacing = 8 };
            itemPanel.Children.Add(CreateElementEditor(item));
            if (item.Name == itemName)
            {
                var remove = new Button { Content = $"Remove {itemName}" };
                remove.Click += (_, _) =>
                {
                    GameSaveXml.RemoveListItem(item);
                    UpdateText();
                    BuildForm();
                };
                itemPanel.Children.Add(remove);
            }
            panel.Children.Add(new Border { Padding = new Thickness(8), Child = itemPanel });
        }

        var add = new Button { Content = $"Add {itemName}" };
        add.Click += (_, _) =>
        {
            var item = itemName == "InventoryItem"
                ? new XElement("InventoryItem", new XElement("ItemKey"),
                    new XElement("Quantity", "0"), new XElement("CurrentLevel", "1"))
                : new XElement("string");
            GameSaveXml.AddListItem(list, item);
            UpdateText();
            BuildForm();
        };
        panel.Children.Add(add);
        return new Border { Padding = new Thickness(12), Child = panel };
    }

    private static bool IsList(XElement element) =>
        element.Name == "Inventory" && element.Parent?.Name == "GameSaveData" ||
        element.Name == "FinishedLevelNames" && element.Parent?.Name == "GameSaveData" ||
        element.Name == "ArtifactKeys" && element.Parent?.Name == "OngoingLevelData";

    private void UpdateText()
    {
        _text = _xml!.GetText();
        DocumentChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ShowXmlError(string message)
    {
        XmlError.Text = $"Invalid XML: {message}";
        XmlError.Visibility = Visibility.Visible;
    }

    private void ClearXmlError()
    {
        XmlError.Text = "";
        XmlError.Visibility = Visibility.Collapsed;
    }
}
