using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace music_shop
{
    public partial class sellerMenu : Form
    {
        public sellerMenu()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            selectProduct sp = new selectProduct();
            this.Hide();
            sp.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clients c = new Clients();
            this.Hide();
            c.ShowDialog();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            newOrder no = new newOrder();
            this.Hide();
            no.ShowDialog();
            this.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            orderCountManager oc = new orderCountManager();
            this.Hide();
            oc.ShowDialog();
            this.Show();
        }

        private void sellerMenu_Load(object sender, EventArgs e)
        {
            label1.Text = "Сотрудник: " + DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
        }
    }
}
