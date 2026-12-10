
using _00_Demo_EfCore.Models;
using Microsoft.EntityFrameworkCore;

namespace _00_Demo_EfCore;

public partial class DataAccess : Form
{
    private DemoDataContext _db = new DemoDataContext();

    private BindingSource _categoriesSource = new BindingSource();
    private BindingSource _productsSource = new BindingSource();


    public DataAccess()
    {
        InitializeComponent();
    }

    private void DataAccess_Load(object sender, EventArgs e)
    {
        LoadData();
    }

    private void LoadData()
    {
        _db.Categories
           .Include(c => c.Products)
           .Load();
        
        _categoriesSource.DataSource = _db.Categories.Local.ToBindingList();

        _productsSource.DataSource = _categoriesSource;
        _productsSource.DataMember = "Products";

        categoriesComboBox.DataSource = _categoriesSource;
        categoriesComboBox.ValueMember = "CategoryId";
        categoriesComboBox.DisplayMember = "CategoryName";

        productsGridView.DataSource = _productsSource;

    }

    private async void saveButton_Click(object sender, EventArgs e)
    {
        await _db.SaveChangesAsync();
        _productsSource.ResetBindings(false);
    }

    private void deleteButton_Click(object sender, EventArgs e)
    {
        foreach (DataGridViewRow row in productsGridView.SelectedRows)
        {
            productsGridView.Rows.Remove(row);
        }
    }
}
