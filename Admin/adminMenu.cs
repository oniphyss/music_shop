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
    public partial class adminMenu : Form
    {
        public adminMenu()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Users u = new Users();
            this.Hide();
            u.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Category c = new Category();
            this.Hide();
            c.ShowDialog();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Special s = new Special();
            this.Hide();
            s.ShowDialog();
            this.Show();
        }

        private void adminMenu_Load(object sender, EventArgs e)
        {
            label1.Text = "Сотрудник: " + DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
        }
    }
}
