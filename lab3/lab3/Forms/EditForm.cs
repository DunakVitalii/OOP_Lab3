using ElectronicsStore.Models;
using ElectronicsStore;

namespace ElectronicsStore.Forms;

public class EditForm : Form
{
    public static readonly string[] Categories =
        { "Смартфони", "Ноутбуки", "Планшети", "Навушники", "Телевізори", "Аксесуари", "Інше" };

    private readonly TextBox _name = new(), _brand = new();
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDown };
    private readonly NumericUpDown _price = new() { Minimum = 0, Maximum = 10000000, DecimalPlaces = 2, ThousandsSeparator = true };
    private readonly NumericUpDown _quantity = new() { Minimum = 0, Maximum = 100000 };
    private readonly NumericUpDown _warranty = new() { Minimum = 0, Maximum = 120 };

    public Product Result { get; private set; }

    public EditForm(Product? product = null)
    {
        Result = product != null
            ? new Product
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Price = product.Price,
                Quantity = product.Quantity,
                WarrantyMonths = product.WarrantyMonths
            }
            : new Product();

        Text = product == null ? "Додати товар" : "Редагувати товар";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(400, 290);

        _category.Items.AddRange(Categories);

        var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 230, ColumnCount = 2, Padding = new Padding(10) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        void Row(string label, Control c)
        {
            table.Controls.Add(new Label { Text = label, Anchor = AnchorStyles.Left, AutoSize = true });
            c.Dock = DockStyle.Fill;
            table.Controls.Add(c);
        }
        Row("Назва:", _name);
        Row("Бренд:", _brand);
        Row("Категорія:", _category);
        Row("Ціна, грн:", _price);
        Row("Кількість, шт.:", _quantity);
        Row("Гарантія, міс.:", _warranty);

        var ok = new Button { Text = "Зберегти", Left = 210, Top = 245, Width = 85 };
        var cancel = new Button { Text = "Скасувати", Left = 305, Top = 245, Width = 85, DialogResult = DialogResult.Cancel };
        ok.Click += OnOk;
        Controls.AddRange(new Control[] { table, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;

        _name.Text = Result.Name;
        _brand.Text = Result.Brand;
        _category.Text = Result.Category;
        _price.Value = Math.Clamp(Result.Price, _price.Minimum, _price.Maximum);
        _quantity.Value = Math.Clamp(Result.Quantity, 0, 100000);
        _warranty.Value = Math.Clamp(Result.WarrantyMonths, 0, 120);
    }

    private void OnOk(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_name.Text) || string.IsNullOrWhiteSpace(_brand.Text))
        {
            MessageBox.Show("Заповніть назву та бренд.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Result.Name = _name.Text.Trim();
        Result.Brand = _brand.Text.Trim();
        Result.Category = _category.Text.Trim();
        Result.Price = _price.Value;
        Result.Quantity = (int)_quantity.Value;
        Result.WarrantyMonths = (int)_warranty.Value;
        DialogResult = DialogResult.OK;
    }
}
