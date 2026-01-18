using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace WindowsFormsApp1
{
    public partial class coffee : Form
    {
        public object[] Coffee { get; private set; }

        public coffee()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void coffee_Load(object sender, EventArgs e)
        
        {
            dataGridView1.ColumnCount = 4;

            dataGridView1.Columns[0].Name = "Name";
            dataGridView1.Columns[1].Name = "Qty";
            dataGridView1.Columns[2].Name = "Price";
            dataGridView1.Columns[3].Name = "Total";

            dataGridView1.Columns["Name"].ReadOnly = true;
            dataGridView1.Columns["Price"].ReadOnly = true;
            dataGridView1.Columns["Total"].ReadOnly = true;

            dataGridView1.AllowUserToAddRows = false;
        }

        

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }




        private void lblL_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
          /*  PictureBox pb = sender as PictureBox;

            string coffeeName = pb.Tag.ToString(); // Coffee name
            int price = Convert.ToInt32(pb.AccessibleDescription); // Price

            int qty = 1;
            int total = price * qty;

            int rowIndex = dataGridView1.Rows.Add(coffeeName, qty, total);

       
            dataGridView1(rowIndex);
          */
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex >= 0) // Qty column
            {
                int qty = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[1].Value);
                int price = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[2].Value);

                int total = qty * price;

                dataGridView1.Rows[e.RowIndex].Cells[3].Value = total;

                CalculateGrandTotal();
            }

        }

        private void btn_latte_Click(object sender, EventArgs e)
        {
            AddCoffee("Latte", 150);
        }

        private void btn_espresso_Click(object sender, EventArgs e)
        {
            AddCoffee("Espresso", 400);
        }

        private void btn_black_coffee_Click(object sender, EventArgs e)
        {
            AddCoffee("Black Coffee", 650);
        }

        private void btn_cafe_mocha_Click(object sender, EventArgs e)
        {
            AddCoffee("Cafe Mocha", 750);
        }

        private void btn_cappuccino_Click(object sender, EventArgs e)
        {
            AddCoffee("Cappuccino", 1200);
        }

        private void btn_iced_latte_Click(object sender, EventArgs e)
        {
            AddCoffee("Iced Latte", 730);
        }

        private void btn_mocha_Click(object sender, EventArgs e)
        {
            AddCoffee("Mocha", 850);
        }

        private void btn_chocolate_coffe_Click(object sender, EventArgs e)
        {
            AddCoffee("Chocolate Coffee", 550);
        }

        private void lblGrandTotal_Click(object sender, EventArgs e) 
        {
           
        }
        void CalculateGrandTotal()
        {
            int grandTotal = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                grandTotal += Convert.ToInt32(row.Cells[3].Value);
            }

            lblGrandTotal.Text = "Grand Total : " + grandTotal;
        }

        void AddCoffee(string name, int price)
        {
            int qty = 1;
            int total = qty * price;

            dataGridView1.Rows.Add(name, qty, price, total);

            CalculateGrandTotal();
        }
        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridView1_CurrentCellDirtyStateChanged_1(object sender, EventArgs e)
        {

            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Clear all items?", "Confirm",
        MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dataGridView1.Rows.Clear();
                lblGrandTotal.Text = "Total : Rs 0";
            }




        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
         
            int y = 20;

            // Shop Title
            e.Graphics.DrawString(
                "COFFEE SHOP POS SYSTEM",
                new Font("Arial", 16, FontStyle.Bold),
                Brushes.Black, new Point(150, y));

            y += 40;

            // Date
            e.Graphics.DrawString(
                "Date : " + DateTime.Now.ToString(),
                new Font("Arial", 10),
                Brushes.Black, new Point(20, y));

            y += 30;

            // Header line
            e.Graphics.DrawString(
                "Item        Price    Qty    Total",
                new Font("Arial", 10, FontStyle.Bold),
                Brushes.Black, new Point(20, y));

            y += 20;
            e.Graphics.DrawLine(Pens.Black, 20, y, 500, y);
            y += 10;

            // Bill Items from DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    string item = row.Cells[0].Value.ToString();
                    string price = row.Cells[1].Value.ToString();
                    string qty = row.Cells[2].Value.ToString();
                    string total = row.Cells[3].Value.ToString();

                    e.Graphics.DrawString(
                        item + "    " + price + "    " + qty + "    " + total,
                        new Font("Arial", 10),
                        Brushes.Black, new Point(20, y));

                    y += 20;
                }
            }

            y += 10;
            e.Graphics.DrawLine(Pens.Black, 20, y, 500, y);
            y += 20;

            // Grand Total
            e.Graphics.DrawString(
                lblGrandTotal.Text,
                new Font("Arial", 12, FontStyle.Bold),
                Brushes.Black, new Point(300, y));

            y += 40;

            // Footer
            e.Graphics.DrawString(
                "Thank You! Visit Again ☕",
                new Font("Arial", 10, FontStyle.Italic),
                Brushes.Black, new Point(180, y));
        

    }
}
}

