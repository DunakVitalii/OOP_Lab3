using ElectronicsStore.Models;
using ElectronicsStore.Services;
using System.Xml.Linq;

namespace ElectronicsStore.Forms;

public class MainForm : Form
{
    private List<Product> _products = new();
    private string? _currentPath;

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AutoGenerateColumns = false,
        RowHeadersVisible = false
    };
    private readonly TextBox _searchText = new() { Width = 140 };
    private readonly ComboBox _searchCategory = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _priceFrom = new() { Width = 80, Minimum = 0, Maximum = 10000000, Value = 0 };
    private readonly NumericUpDown _priceTo = new() { Width = 80, Minimum = 0, Maximum = 10000000, Value = 0 };
    private readonly StatusStrip _status = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    public MainForm()
    {
        Text = "Диспетчер JSON — Магазин електроніки";
        Size = new Size(1000, 560);
        StartPosition = FormStartPosition.CenterScreen;

        BuildGrid();
        _status.Items.Add(_statusLabel);

        Controls.Add(_grid);
        Controls.Add(_status);
        Controls.Add(BuildToolPanel());
        Controls.Add(BuildMenu());

        RefreshGrid();
    }

    private MenuStrip BuildMenu()
    {
        var menu = new MenuStrip();
        var file = new ToolStripMenuItem("Файл");
        file.DropDownItems.Add("Відкрити...", null, (_, _) => OpenFile());
        file.DropDownItems.Add("Зберегти", null, (_, _) => SaveFile(false));
        file.DropDownItems.Add("Зберегти як...", null, (_, _) => SaveFile(true));
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add("Вихід", null, (_, _) => Close());

        var edit = new ToolStripMenuItem("Дані");
        edit.DropDownItems.Add("Додати", null, (_, _) => AddProduct());
        edit.DropDownItems.Add("Редагувати", null, (_, _) => EditProduct());
        edit.DropDownItems.Add("Видалити", null, (_, _) => DeleteProduct());

        var help = new ToolStripMenuItem("Довідка");
        help.DropDownItems.Add("Про програму", null, (_, _) => new AboutForm().ShowDialog(this));

        menu.Items.AddRange(new ToolStripItem[] { file, edit, help });
        MainMenuStrip = menu;
        return menu;
    }

    private FlowLayoutPanel BuildToolPanel()
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(5) };

        var add = new Button { Text = "Додати", Width = 80 };
        var edit = new Button { Text = "Редагувати", Width = 90 };
        var del = new Button { Text = "Видалити", Width = 80 };
        add.Click += (_, _) => AddProduct();
        edit.Click += (_, _) => EditProduct();
        del.Click += (_, _) => DeleteProduct();

        _searchCategory.Items.Add("(усі категорії)");
        _searchCategory.Items.AddRange(EditForm.Categories);
        _searchCategory.SelectedIndex = 0;

        var find = new Button { Text = "Пошук", Width = 70 };
        var reset = new Button { Text = "Скинути", Width = 70 };
        find.Click += (_, _) => RefreshGrid();
        reset.Click += (_, _) =>
        {
            _searchText.Clear(); _searchCategory.SelectedIndex = 0;
            _priceFrom.Value = 0; _priceTo.Value = 0;
            RefreshGrid();
        };

        Label L(string t) => new() { Text = t, AutoSize = true, Margin = new Padding(8, 7, 0, 0) };
        panel.Controls.AddRange(new Control[]
        {
            add, edit, del,
            L("Назва/бренд:"), _searchText,
            L("Категорія:"), _searchCategory,
            L("Ціна від:"), _priceFrom, L("до:"), _priceTo,
            find, reset
        });
        return panel;
    }

    private void BuildGrid()
    {
        void Col(string prop, string header, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                DataPropertyName = prop,
                HeaderText = header
            };
            if (format != null)
                col.DefaultCellStyle.Format = format;
            _grid.Columns.Add(col);
        }

        Col(nameof(Product.Name), "Назва");
        Col(nameof(Product.Brand), "Бренд");
        Col(nameof(Product.Category), "Категорія");
        Col(nameof(Product.Price), "Ціна, грн", "N2");
        Col(nameof(Product.Quantity), "Кількість, шт.");
        Col(nameof(Product.WarrantyMonths), "Гарантія, міс.");
    }

    private List<Product> ApplyFilter()
    {
        IEnumerable<Product> q = _products;

        string text = _searchText.Text.Trim();
        if (!string.IsNullOrEmpty(text))
            q = q.Where(p => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                             p.Brand.Contains(text, StringComparison.OrdinalIgnoreCase));

        if (_searchCategory.SelectedIndex > 0 && _searchCategory.SelectedItem is string cat)
            q = q.Where(p => string.Equals(p.Category, cat, StringComparison.OrdinalIgnoreCase));

        decimal from = _priceFrom.Value, to = _priceTo.Value;
        if (from > 0) q = q.Where(p => p.Price >= from);
        if (to > 0) q = q.Where(p => p.Price <= to);

        return q.OrderBy(p => p.Name).ToList();
    }

    private void RefreshGrid()
    {
        var shown = ApplyFilter();
        _grid.DataSource = null;
        _grid.DataSource = shown;
        decimal total = shown.Sum(p => p.Price * p.Quantity);
        _statusLabel.Text = $"Файл: {_currentPath ?? "(не відкрито)"}   |   Показано: {shown.Count} з {_products.Count}   |   Вартість залишків: {total:N2} грн";
    }

    private Product? Selected => _grid.CurrentRow?.DataBoundItem as Product;

    private void AddProduct()
    {
        using var f = new EditForm();
        if (f.ShowDialog(this) == DialogResult.OK)
        {
            _products.Add(f.Result);
            RefreshGrid();
        }
    }

    private void EditProduct()
    {
        var item = Selected;
        if (item == null) { MessageBox.Show("Оберіть рядок."); return; }
        using var f = new EditForm(item);
        if (f.ShowDialog(this) == DialogResult.OK)
        {
            int i = _products.IndexOf(item);
            _products[i] = f.Result;
            RefreshGrid();
        }
    }

    private void DeleteProduct()
    {
        var item = Selected;
        if (item == null) { MessageBox.Show("Оберіть рядок."); return; }
        if (MessageBox.Show($"Видалити «{item.Name}»?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _products.Remove(item);
            RefreshGrid();
        }
    }

    private const string Filter = "JSON файли (*.json)|*.json|Усі файли (*.*)|*.*";

    private void OpenFile()
    {
        using var dlg = new OpenFileDialog { Filter = Filter };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _products = JsonStorage.Load(dlg.FileName);
            _currentPath = dlg.FileName;
            RefreshGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося прочитати файл:\n" + ex.Message, "Помилка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveFile(bool saveAs)
    {
        string? path = _currentPath;
        if (saveAs || path == null)
        {
            using var dlg = new SaveFileDialog { Filter = Filter, DefaultExt = "json" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            path = dlg.FileName;
        }
        try
        {
            JsonStorage.Save(path, _products);
            _currentPath = path;
            RefreshGrid();
            MessageBox.Show("Збережено.", "Готово");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося зберегти файл:\n" + ex.Message, "Помилка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}