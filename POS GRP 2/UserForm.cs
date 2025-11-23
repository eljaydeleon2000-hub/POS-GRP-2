using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;

namespace POS_GRP_2
{
    public partial class UserForm : Form
    {
        string connectionString = @"Data Source=LAPTOPJ\SQLEXPRESS;Initial Catalog=CafePOSDB;Integrated Security=True";

        public UserForm()
        {
            InitializeComponent();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            Prod1 prod1 = new Prod1();
            prod1.QuantityChanged += Prod_QuantityChanged;
            panel1.Controls.Add(prod1);
            UpdateOverallTotal();
        }

      
        private void button2_Click(object sender, EventArgs e)
        {
            Prod2 prod2 = new Prod2();
            prod2.QuantityChanged += Prod_QuantityChanged;
            panel1.Controls.Add(prod2);
            prod2.Dock = DockStyle.Top;
            UpdateOverallTotal();
        }
        private void Prod_QuantityChanged(object sender, EventArgs e)
        {
            UpdateOverallTotal();
        }

        private void UpdateOverallTotal()
        {
            decimal total = 0;
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is Prod1 prod1)
                    total += prod1.GetTotalPrice();
                else if (ctrl is Prod2 prod2)
                    total += prod2.TotalPrice;
            }
            lblTotalPrice.Text = $"₱ {total}";
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (Control ctrl in panel1.Controls)
                {
                    string productName = "";
                    int quantity = 0;
                    decimal price = 0;
                    decimal total = 0;

                    if (ctrl is Prod1 prod1)
                    {
                        productName = prod1.ProductName;
                        quantity = prod1.Quantity;
                        price = prod1.Price;
                        total = prod1.GetTotalPrice();
                    }
                    else if (ctrl is Prod2 prod2)
                    {
                        productName = prod2.ProductName;
                        quantity = prod2.Quantity;
                        price = prod2.Price;
                        total = prod2.TotalPrice;
                    }

                    string query = @"INSERT INTO Products 
                             (ID, Name, Price, Stock) 
                             VALUES (@ID, @Name, @Price, @Stock";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", productName);
                        cmd.Parameters.AddWithValue("@Name", quantity);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Total", total);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order saved to database successfully!");
            }
        }

    }
    }
}



