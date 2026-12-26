using System.Diagnostics;
using Logbook.Models;

namespace Logbook.Forms;

/// <summary>Dərsin materiallarını göstərir: əlavə etmək, açmaq və silmək olur.</summary>
public class MaterialsForm : Form
{
    private readonly LessonMaterials _materials;
    private readonly ListView _list = new();
    private readonly Button _btnOpen;
    private readonly Button _btnRemove;


    public MaterialsForm(LessonMaterials materials, string lessonSubject)
    {
        _materials = materials;

        Text = $"Materiallar: {lessonSubject}";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(620, 360);
        MinimumSize = new Size(520, 260);
        BackColor = Color.White;

        _list.Dock = DockStyle.Fill;
        _list.View = View.Details;
        _list.FullRowSelect = true;
        _list.HideSelection = false;
        _list.Columns.Add("Fayl", 220);
        _list.Columns.Add("Qovluq", 370);
        _list.SelectedIndexChanged += (_, _) => UpdateButtons();
        _list.DoubleClick += (_, _) => OpenSelected();

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            Padding = new Padding(8)
        };
        panel.Controls.Add(CreateButton("Fayl əlavə et", AddFiles));
        panel.Controls.Add(_btnOpen = CreateButton("Aç", OpenSelected));
        panel.Controls.Add(_btnRemove = CreateButton("Sil", RemoveSelected));
        panel.Controls.Add(CreateButton("Bağla", Close));

        Controls.Add(_list);
        Controls.Add(panel);

        RefreshList();
    }


    private static Button CreateButton(string text, Action click)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(130, 39),
            BackColor = Color.FromArgb(2, 168, 243),
            ForeColor = SystemColors.Control,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.Click += (_, _) => click();
        return button;
    }


    /// <summary>Fayl seçim pəncərəsini açır və seçilənləri əlavə edir.</summary>
    public static bool PickFiles(IWin32Window owner, LessonMaterials materials)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Dərs materialını seçin",
            Multiselect = true,
            Filter = "Bütün fayllar (*.*)|*.*|Sənədlər|*.pdf;*.doc;*.docx;*.ppt;*.pptx;*.xls;*.xlsx;*.txt|Şəkillər|*.png;*.jpg;*.jpeg;*.gif;*.bmp|Arxivlər|*.zip;*.rar;*.7z"
        };

        if (dialog.ShowDialog(owner) != DialogResult.OK)
            return false;

        materials.Add(dialog.FileNames);
        return true;
    }


    private void AddFiles()
    {
        if (PickFiles(this, _materials))
            RefreshList();
    }

    private void OpenSelected()
    {
        if (_list.SelectedItems.Count == 0)
            return;

        var path = (string)_list.SelectedItems[0].Tag;

        if (!File.Exists(path))
        {
            MessageBox.Show(this, $"Fayl tapılmadı:\n{path}", "Material", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            MessageBox.Show(this, $"Fayl açılmadı: {ex.Message}", "Material", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Yalnız siyahıdan silir, faylın özünə toxunmur
    private void RemoveSelected()
    {
        foreach (ListViewItem item in _list.SelectedItems)
            _materials.Remove((string)item.Tag);

        RefreshList();
    }


    private void RefreshList()
    {
        _list.Items.Clear();

        foreach (var path in _materials.Files)
        {
            var item = new ListViewItem(Path.GetFileName(path)) { Tag = path };
            item.SubItems.Add(Path.GetDirectoryName(path));
            _list.Items.Add(item);
        }

        UpdateButtons();
    }

    private void UpdateButtons()
        => _btnOpen.Enabled = _btnRemove.Enabled = _list.SelectedItems.Count > 0;
}
