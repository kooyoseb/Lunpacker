using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Forms;
using Lunpacker;

namespace LunparkMaker;

public sealed class MainForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly TextBox _jsonPreview = new();
    private readonly TextBox _status = new();

    public MainForm()
    {
        Text = "Lunpark Maker";
        Width = 1060;
        Height = 720;
        MinimumSize = new System.Drawing.Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;

        var toolBar = CreateToolBar();
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 640,
        };

        ConfigureGrid();
        split.Panel1.Controls.Add(_grid);

        _jsonPreview.Dock = DockStyle.Fill;
        _jsonPreview.Multiline = true;
        _jsonPreview.ScrollBars = ScrollBars.Both;
        _jsonPreview.ReadOnly = true;
        _jsonPreview.Font = new System.Drawing.Font("Consolas", 10);
        _jsonPreview.WordWrap = false;
        split.Panel2.Controls.Add(_jsonPreview);

        _status.Dock = DockStyle.Bottom;
        _status.ReadOnly = true;
        _status.BorderStyle = BorderStyle.None;
        _status.Text = "Ready";

        Controls.Add(split);
        Controls.Add(_status);
        Controls.Add(toolBar);

        AddStarterRows();
        RefreshPreview();
    }

    private FlowLayoutPanel CreateToolBar()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 44,
            Padding = new Padding(8),
            WrapContents = false,
        };

        panel.Controls.Add(CreateButton("New", (_, _) => NewFile()));
        panel.Controls.Add(CreateButton("Open JSON", (_, _) => OpenJson()));
        panel.Controls.Add(CreateButton("Save JSON", (_, _) => SaveJson()));
        panel.Controls.Add(CreateButton("Export .Lunpark", (_, _) => ExportLunpark()));
        panel.Controls.Add(CreateButton("Refresh Preview", (_, _) => RefreshPreview()));
        return panel;
    }

    private static Button CreateButton(string text, EventHandler click)
    {
        var button = new Button
        {
            Text = text,
            Width = 120,
            Height = 28,
            Margin = new Padding(0, 0, 8, 0),
        };
        button.Click += click;
        return button;
    }

    private void ConfigureGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.AllowUserToAddRows = true;
        _grid.AllowUserToDeleteRows = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.RowHeadersWidth = 28;

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Locale",
            Name = "Locale",
            FillWeight = 18,
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Text ID",
            Name = "TextId",
            FillWeight = 18,
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Text",
            Name = "TextValue",
            FillWeight = 64,
        });

        _grid.CellValueChanged += (_, _) => RefreshPreview();
        _grid.RowsRemoved += (_, _) => RefreshPreview();
        _grid.UserAddedRow += (_, _) => RefreshPreview();
    }

    private void AddStarterRows()
    {
        _grid.Rows.Add("ko_kr", "3234", "Hello from Lunpacker");
        _grid.Rows.Add("en_us", "3234", "Hello from Lunpacker");
    }

    private void NewFile()
    {
        _grid.Rows.Clear();
        AddStarterRows();
        RefreshPreview();
        SetStatus("Started a new language pack.");
    }

    private void OpenJson()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Open Lunpark JSON",
            Filter = "Lunpark JSON (*.json)|*.json|All files (*.*)|*.*",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            LoadRowsFromJson(File.ReadAllText(dialog.FileName));
            RefreshPreview();
            SetStatus("Opened JSON: " + dialog.FileName);
        }
        catch (Exception ex)
        {
            ShowError("Could not open JSON.", ex);
        }
    }

    private void SaveJson()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Save Lunpark JSON",
            Filter = "Lunpark JSON (*.json)|*.json|All files (*.*)|*.*",
            FileName = "language.lunpark.json",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, BuildJson());
            SetStatus("Saved JSON: " + dialog.FileName);
        }
        catch (Exception ex)
        {
            ShowError("Could not save JSON.", ex);
        }
    }

    private void ExportLunpark()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Export Lunpark File",
            Filter = "Lunpark files (*.Lunpark)|*.Lunpark|All files (*.*)|*.*",
            FileName = "language.Lunpark",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var bytes = Lunpark.PackJson(BuildJson());
            File.WriteAllBytes(dialog.FileName, bytes);
            SetStatus("Exported encrypted Lunpark file: " + dialog.FileName);
            MessageBox.Show(this, "The .Lunpark file was exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Could not export the .Lunpark file.", ex);
        }
    }

    private void RefreshPreview()
    {
        try
        {
            _jsonPreview.Text = BuildJson();
        }
        catch (Exception ex)
        {
            _jsonPreview.Text = ex.Message;
        }
    }

    private string BuildJson()
    {
        var locales = new SortedDictionary<string, SortedDictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            var locale = ReadCell(row, "Locale");
            var textId = ReadCell(row, "TextId");
            var text = ReadCell(row, "TextValue");

            if (string.IsNullOrWhiteSpace(locale) && string.IsNullOrWhiteSpace(textId) && string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(locale) || string.IsNullOrWhiteSpace(textId))
            {
                throw new InvalidOperationException("Each row must have both a Locale and a Text ID.");
            }

            if (!locales.TryGetValue(locale, out var texts))
            {
                texts = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                locales[locale] = texts;
            }

            texts[textId] = text;
        }

        var root = new JsonObject
        {
            ["format"] = "Lunpark",
            ["version"] = 1,
        };

        var localeObject = new JsonObject();
        foreach (var locale in locales)
        {
            var texts = new JsonObject();
            foreach (var entry in locale.Value)
            {
                texts[entry.Key] = entry.Value;
            }

            localeObject[locale.Key] = texts;
        }

        root["locales"] = localeObject;
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    private void LoadRowsFromJson(string json)
    {
        var root = JsonNode.Parse(json)?.AsObject() ?? throw new InvalidOperationException("The JSON root must be an object.");
        var locales = root["locales"]?.AsObject() ?? root["translations"]?.AsObject() ?? root;

        _grid.Rows.Clear();
        foreach (var locale in locales)
        {
            var textObject = locale.Value?.AsObject();
            if (textObject == null)
            {
                continue;
            }

            foreach (var text in textObject)
            {
                var value = ReadJsonTextValue(text.Value);
                _grid.Rows.Add(locale.Key, text.Key, value);
            }
        }
    }

    private static string ReadJsonTextValue(JsonNode? node)
    {
        if (node == null)
        {
            return string.Empty;
        }

        if (node is JsonObject obj && obj["text"] != null)
        {
            return obj["text"]?.GetValue<string>() ?? string.Empty;
        }

        return node.GetValue<string>();
    }

    private static string ReadCell(DataGridViewRow row, string column)
    {
        return Convert.ToString(row.Cells[column].Value)?.Trim() ?? string.Empty;
    }

    private void SetStatus(string message)
    {
        _status.Text = message;
    }

    private void ShowError(string title, Exception ex)
    {
        SetStatus(title + " " + ex.Message);
        MessageBox.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
