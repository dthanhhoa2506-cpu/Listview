using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTT3vn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Cấu hình ListView
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            listView1.Columns.Add("Last Name", 120);
            listView1.Columns.Add("First Name", 120);
            listView1.Columns.Add("Phone", 100);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (txtLast.Text == "" || txtFirst.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            ListViewItem item = new ListViewItem(txtLast.Text);
            item.SubItems.Add(txtFirst.Text);
            item.SubItems.Add(txtPhone.Text);

            listView1.Items.Add(item);

            // Clear textbox
            txtLast.Clear();
            txtFirst.Clear();
            txtPhone.Clear();
        }


        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selected = listView1.SelectedItems[0];

                txtLast.Text = selected.SubItems[0].Text;
                txtFirst.Text = selected.SubItems[1].Text;
                txtPhone.Text = selected.SubItems[2].Text;
            }
        }
    }
}

