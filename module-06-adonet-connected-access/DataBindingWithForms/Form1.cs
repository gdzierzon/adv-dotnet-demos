using System.Data;
using Microsoft.Data.SqlClient;

namespace DataBindingWithForms;

public partial class Form1 : Form
{
    private const string ConnectionString =
        "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

    public Form1()
    {
        InitializeComponent();
    }

    private void loadButton_Click(object sender, EventArgs e)
    {

        using (SqlConnection cn = new SqlConnection(ConnectionString))
        {
            cn.Open();

            string empSql = "SELECT FirstName, LastName, City FROM Employees WHERE Country = @country ORDER BY LastName";
            using (SqlCommand empCmd = new SqlCommand(empSql, cn))
            {
                empCmd.Parameters.AddWithValue("@country", "USA");


                DataTable table = new DataTable();
                using (SqlDataReader dr = empCmd.ExecuteReader())
                {
                    table.Load(dr);
                }

                dataGridView.DataSource = table;
            }
        }
    }
}

