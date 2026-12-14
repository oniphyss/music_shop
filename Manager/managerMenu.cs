using music_shop.Manager;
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
    public partial class managerMenu : Form
    {
        public managerMenu()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            insertProduct i = new insertProduct();
            this.Hide();
            i.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            orderCountManager oc = new orderCountManager();
            this.Hide();
            oc.ShowDialog();
            this.Show();
        }

        private void managerMenu_Load(object sender, EventArgs e)
        {
            label1.Text = "Сотрудник: " + DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Suppliers s = new Suppliers();
            this.Hide();
            s.ShowDialog();
            this.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            WriteOff wo = new WriteOff();
            this.Hide();
            wo.ShowDialog();
            this.Show(); 
        }
    }
}
