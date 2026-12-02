using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp;

public partial class MainForm : Form
{
    private readonly NoteManager _noteManager;
    private Guid? _selectedNoteId;
    private bool _isLoadingSelection;
    private TextBox _txtSearch = null!;
    private ComboBox _cmbFilterCategory = null!;
    private ListBox _lstNotes = null!;
    private Button _btnNewNote = null!;
    private Button _btnDeleteNote = null!;
    private TextBox _txtTitle = null!;
    private ComboBox _cmbNoteCategory = null!;
    private Label _lblTimestamps = null!;
    private Button _btnBold = null!;
    private Button _btnItalic = null!;
    private Button _btnUnderline = null!;
    private RichTextBox _rtbContent = null!;
    private CheckBox _chkAutoSave = null!;
    private Button _btnSaveNote = null!;
    private Button _btnManualSaveAll = null!;
    private Button _btnExportTxt = null!;
    private Label _lblStatus = null!;

    public MainForm()
    {
        InitializeComponent();
        _noteManager = new NoteManager(new JsonNoteStorageService());

        SetupForm();
        InitializeControls();
        LoadInitialNotes();
    }

    private void SetupForm()
    {
        this.Text = "Not Defteri";
        this.ClientSize = new Size(980, 620);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
    }

    private void InitializeControls()
    {
        var grpLeft = new GroupBox
        {
            Text = "Kayıtlı Notlar",
            Location = new Point(16, 14),
            Size = new Size(340, 550),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        var lblSearch = new Label
        {
            Text = "Ara (Başlık / İçerik):",
            Location = new Point(12, 26),
            Size = new Size(140, 20),
            Font = new Font("Segoe UI", 8.5f)
        };

        _txtSearch = new TextBox
        {
            Location = new Point(12, 48),
            Size = new Size(185, 25),
            Font = new Font("Segoe UI", 9f),
            PlaceholderText = "Anahtar kelime..."
        };
        _txtSearch.TextChanged += (s, e) => RefreshNoteList();

        var lblFilter = new Label
        {
            Text = "Kategori:",
            Location = new Point(205, 26),
            Size = new Size(120, 20),
            Font = new Font("Segoe UI", 8.5f)
        };

        _cmbFilterCategory = new ComboBox
        {
            Location = new Point(205, 48),
            Size = new Size(122, 25),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9f)
        };
        _cmbFilterCategory.SelectedIndexChanged += (s, e) => RefreshNoteList();

        _lstNotes = new ListBox
        {
            Location = new Point(12, 82),
            Size = new Size(315, 405),
            Font = new Font("Segoe UI", 9f),
            HorizontalScrollbar = true
        };
        _lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;

        _btnNewNote = new Button
        {
            Text = "+ Yeni Not",
            Location = new Point(12, 498),
            Size = new Size(152, 36),
            BackColor = Color.FromArgb(25, 118, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _btnNewNote.Click += (s, e) => ClearEditorForNewNote();

        _btnDeleteNote = new Button
        {
            Text = "Seçili Notu Sil",
            Location = new Point(175, 498),
            Size = new Size(152, 36),
            BackColor = Color.FromArgb(198, 40, 40),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _btnDeleteNote.Click += BtnDeleteNote_Click;

        grpLeft.Controls.AddRange(new Control[]
        {
            lblSearch, _txtSearch, lblFilter, _cmbFilterCategory,
            _lstNotes, _btnNewNote, _btnDeleteNote
        });

        var grpRight = new GroupBox
        {
            Text = "Not Düzenleyici",
            Location = new Point(370, 14),
            Size = new Size(594, 550),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        var lblTitle = new Label
        {
            Text = "Not Başlığı:",
            Location = new Point(14, 28),
            Size = new Size(80, 22),
            Font = new Font("Segoe UI", 9f)
        };

        _txtTitle = new TextBox
        {
            Location = new Point(98, 25),
            Size = new Size(300, 25),
            Font = new Font("Segoe UI", 9.5f),
            PlaceholderText = "Not başlığını girin..."
        };

        var lblCat = new Label
        {
            Text = "Kategori:",
            Location = new Point(408, 28),
            Size = new Size(60, 22),
            Font = new Font("Segoe UI", 9f)
        };

        _cmbNoteCategory = new ComboBox
        {
            Location = new Point(470, 25),
            Size = new Size(110, 25),
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = new Font("Segoe UI", 9f)
        };

        _lblTimestamps = new Label
        {
            Text = "Durum: Yeni not oluşturuluyor",
            Location = new Point(14, 58),
            Size = new Size(566, 20),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
            ForeColor = Color.DimGray
        };

        _btnBold = new Button
        {
            Text = "K",
            Location = new Point(14, 84),
            Size = new Size(32, 28),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _btnBold.Click += (s, e) => ToggleSelectionFontStyle(FontStyle.Bold);

        _btnItalic = new Button
        {
            Text = "İ",
            Location = new Point(52, 84),
            Size = new Size(32, 28),
            Font = new Font("Segoe UI", 9f, FontStyle.Italic)
        };
        _btnItalic.Click += (s, e) => ToggleSelectionFontStyle(FontStyle.Italic);

        _btnUnderline = new Button
        {
            Text = "A",
            Location = new Point(90, 84),
            Size = new Size(32, 28),
            Font = new Font("Segoe UI", 9f, FontStyle.Underline)
        };
        _btnUnderline.Click += (s, e) => ToggleSelectionFontStyle(FontStyle.Underline);

        _chkAutoSave = new CheckBox
        {
            Text = "Otomatik JSON Kaydet",
            Location = new Point(415, 88),
            Size = new Size(165, 22),
            Checked = true,
            Font = new Font("Segoe UI", 8.5f)
        };
        _chkAutoSave.CheckedChanged += (s, e) =>
        {
            _noteManager.AutoSaveEnabled = _chkAutoSave.Checked;
            UpdateStatus($"Otomatik kaydetme {(_chkAutoSave.Checked ? "açıldı" : "kapatıldı")}.");
        };

        _rtbContent = new RichTextBox
        {
            Location = new Point(14, 120),
            Size = new Size(566, 367),
            Font = new Font("Segoe UI", 10f),
            BorderStyle = BorderStyle.FixedSingle
        };

        _btnSaveNote = new Button
        {
            Text = "Notu Kaydet / Güncelle",
            Location = new Point(14, 498),
            Size = new Size(185, 36),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _btnSaveNote.Click += BtnSaveNote_Click;

        _btnManualSaveAll = new Button
        {
            Text = "JSON Dosyasına Yaz",
            Location = new Point(208, 498),
            Size = new Size(175, 36),
            BackColor = Color.FromArgb(55, 71, 79),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _btnManualSaveAll.Click += BtnManualSaveAll_Click;

        _btnExportTxt = new Button
        {
            Text = "Dışa Aktar (.txt)",
            Location = new Point(392, 498),
            Size = new Size(188, 36),
            BackColor = Color.FromArgb(0, 121, 107),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _btnExportTxt.Click += BtnExportTxt_Click;

        grpRight.Controls.AddRange(new Control[]
        {
            lblTitle, _txtTitle, lblCat, _cmbNoteCategory, _lblTimestamps,
            _btnBold, _btnItalic, _btnUnderline, _chkAutoSave,
            _rtbContent, _btnSaveNote, _btnManualSaveAll, _btnExportTxt
        });

        _lblStatus = new Label
        {
            Location = new Point(16, 574),
            Size = new Size(948, 30),
            Font = new Font("Segoe UI", 9f),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.FromArgb(240, 242, 245),
            Padding = new Padding(8, 0, 0, 0)
        };

        this.Controls.AddRange(new Control[] { grpLeft, grpRight, _lblStatus });
    }

    private void LoadInitialNotes()
    {
        try
        {
            string? warning = _noteManager.InitializeFromStorage();
            RefreshCategories();
            RefreshNoteList();

            if (!string.IsNullOrWhiteSpace(warning))
            {
                MessageBox.Show(warning, "Dosya Kurtarma Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (_lstNotes.Items.Count > 0)
            {
                _lstNotes.SelectedIndex = 0;
            }
            else
            {
                ClearEditorForNewNote();
            }

            UpdateStatus($"Hazır | Toplam {_noteManager.TotalCount} not yüklendi ({Path.GetFileName(_noteManager.StorageFilePath)}).");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Notlar yüklenirken hata oluştu:\n{ex.Message}", "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            UpdateStatus("Hata: Kayıt dosyası okunamadı.");
        }
    }

    private void RefreshCategories()
    {
        string currentFilter = _cmbFilterCategory.SelectedItem?.ToString() ?? "Tümü";
        string currentEditorCat = _cmbNoteCategory.Text;

        var categories = _noteManager.GetCategories();

        _cmbFilterCategory.Items.Clear();
        _cmbFilterCategory.Items.Add("Tümü");
        foreach (var cat in categories)
        {
            _cmbFilterCategory.Items.Add(cat);
        }

        int filterIdx = _cmbFilterCategory.Items.IndexOf(currentFilter);
        _cmbFilterCategory.SelectedIndex = filterIdx >= 0 ? filterIdx : 0;

        _cmbNoteCategory.Items.Clear();
        foreach (var cat in categories)
        {
            _cmbNoteCategory.Items.Add(cat);
        }

        if (!string.IsNullOrWhiteSpace(currentEditorCat))
            _cmbNoteCategory.Text = currentEditorCat;
        else if (_cmbNoteCategory.Items.Count > 0)
            _cmbNoteCategory.SelectedIndex = 0;
    }

    private void RefreshNoteList()
    {
        _isLoadingSelection = true;
        try
        {
            string query = _txtSearch.Text;
            string category = _cmbFilterCategory.SelectedItem?.ToString() ?? "Tümü";
            var filtered = _noteManager.SearchAndFilter(query, category);

            _lstNotes.Items.Clear();
            foreach (var note in filtered)
            {
                _lstNotes.Items.Add(note);
            }

            if (_selectedNoteId.HasValue)
            {
                for (int i = 0; i < _lstNotes.Items.Count; i++)
                {
                    if (_lstNotes.Items[i] is NoteItem item && item.Id == _selectedNoteId.Value)
                    {
                        _lstNotes.SelectedIndex = i;
                        break;
                    }
                }
            }
        }
        finally
        {
            _isLoadingSelection = false;
        }
    }

    private void LstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isLoadingSelection) return;
        if (_lstNotes.SelectedItem is not NoteItem selected) return;

        _selectedNoteId = selected.Id;
        _txtTitle.Text = selected.Title;
        _cmbNoteCategory.Text = selected.Category;
        _rtbContent.Text = selected.Content;
        _lblTimestamps.Text = $"Oluşturulma: {selected.CreatedAt:dd.MM.yyyy HH:mm:ss}   |   Son Güncelleme: {selected.UpdatedAt:dd.MM.yyyy HH:mm:ss}";
        UpdateStatus($"Seçili not: '{selected.Title}'");
    }

    private void ClearEditorForNewNote()
    {
        _selectedNoteId = null;
        _lstNotes.ClearSelected();
        _txtTitle.Clear();
        _rtbContent.Clear();
        if (_cmbNoteCategory.Items.Count > 0)
            _cmbNoteCategory.SelectedIndex = 0;

        _lblTimestamps.Text = "Durum: Yeni not oluşturuluyor";
        _txtTitle.Focus();
        UpdateStatus("Yeni not girişi için hazır.");
    }

    private void BtnSaveNote_Click(object? sender, EventArgs e)
    {
        string title = _txtTitle.Text.Trim();
        string content = _rtbContent.Text;
        string category = string.IsNullOrWhiteSpace(_cmbNoteCategory.Text) ? "Genel" : _cmbNoteCategory.Text.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Lütfen not için bir başlık girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtTitle.Focus();
            return;
        }

        try
        {
            if (_selectedNoteId.HasValue)
            {
                bool updated = _noteManager.UpdateNote(_selectedNoteId.Value, title, content, category);
                if (updated)
                {
                    RefreshCategories();
                    RefreshNoteList();
                    var current = _noteManager.GetAllNotes().FirstOrDefault(n => n.Id == _selectedNoteId.Value);
                    if (current != null)
                    {
                        _lblTimestamps.Text = $"Oluşturulma: {current.CreatedAt:dd.MM.yyyy HH:mm:ss}   |   Son Güncelleme: {current.UpdatedAt:dd.MM.yyyy HH:mm:ss}";
                    }
                    UpdateStatus($"Not güncellendi: '{title}' (Toplam: {_noteManager.TotalCount})");
                }
            }
            else
            {
                var created = _noteManager.AddNote(title, content, category);
                _selectedNoteId = created.Id;
                RefreshCategories();
                RefreshNoteList();
                _lblTimestamps.Text = $"Oluşturulma: {created.CreatedAt:dd.MM.yyyy HH:mm:ss}   |   Son Güncelleme: {created.UpdatedAt:dd.MM.yyyy HH:mm:ss}";
                UpdateStatus($"Yeni not eklendi: '{title}' (Toplam: {_noteManager.TotalCount})");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Not kaydedilirken hata oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDeleteNote_Click(object? sender, EventArgs e)
    {
        if (!_selectedNoteId.HasValue)
        {
            MessageBox.Show("Lütfen silmek için listeden bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"'{_txtTitle.Text}' başlıklı notu kalıcı olarak silmek istiyor musunuz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            string deletedTitle = _txtTitle.Text;
            if (_noteManager.DeleteNote(_selectedNoteId.Value))
            {
                ClearEditorForNewNote();
                RefreshCategories();
                RefreshNoteList();
                UpdateStatus($"Not silindi: '{deletedTitle}' (Kalan: {_noteManager.TotalCount})");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Not silinirken hata oluştu:\n{ex.Message}", "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnManualSaveAll_Click(object? sender, EventArgs e)
    {
        try
        {
            _noteManager.SaveAll();
            UpdateStatus($"Tüm notlar JSON dosyasına kaydedildi ({DateTime.Now:HH:mm:ss}).");
            MessageBox.Show($"Notlar başarıyla JSON dosyasına kaydedildi:\n{_noteManager.StorageFilePath}", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"JSON dosyasına yazılırken hata oluştu:\n{ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExportTxt_Click(object? sender, EventArgs e)
    {
        if (!_selectedNoteId.HasValue)
        {
            MessageBox.Show("Dışa aktarmak için önce listeden kayıtlı bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"{SanitizeFileName(_txtTitle.Text)}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            _noteManager.ExportNoteToText(_selectedNoteId.Value, dialog.FileName);
            UpdateStatus($"Not .txt olarak dışa aktarıldı: {Path.GetFileName(dialog.FileName)}");
            MessageBox.Show("Not başarıyla .txt dosyası olarak dışa aktarıldı.", "Dışa Aktarım Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dışa aktarma sırasında hata oluştu:\n{ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ToggleSelectionFontStyle(FontStyle style)
    {
        Font currentFont = _rtbContent.SelectionFont ?? _rtbContent.Font;
        FontStyle newStyle = currentFont.Style.HasFlag(style)
            ? currentFont.Style & ~style
            : currentFont.Style | style;

        _rtbContent.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
        _rtbContent.Focus();
    }

    private void UpdateStatus(string message)
    {
        _lblStatus.Text = $"● {message}";
    }

    private static string SanitizeFileName(string name)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string cleaned = new string(name.Trim().Where(c => !invalid.Contains(c)).ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "not" : cleaned;
    }
}