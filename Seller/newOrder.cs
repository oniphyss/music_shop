using music_shop.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace music_shop
{
    public partial class newOrder : Form
    {
        private readonly Dictionary<string, int> cart = new Dictionary<string, int>();
        public newOrder()
        {
            InitializeComponent();
        }

        private void newOrder_Load(object sender, EventArgs e)
        {
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
            Data.Cart = cart;
            FillClients();
            FillCategoryCombo();
            FillSortCombo();

            FillDT();
            FillCart();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Clients clientsForm = new Clients(true))
            {
                DialogResult result = clientsForm.ShowDialog();

                if (result == DialogResult.OK &&
                    clientsForm.SelectedClientId != null)
                {
                    FillClients();

                    cmbClient.SelectedValue =
                        clientsForm.SelectedClientId.Value;
                }
            }
        }

        private void FillClients()
        {
            DBClient.ClientView();

            cmbClient.DataSource = null;
            cmbClient.DataSource = DBClient.dtClient;
            cmbClient.DisplayMember = "ФИО";
            cmbClient.ValueMember = "ID";

            if (cmbClient.Items.Count > 0)
                cmbClient.SelectedIndex = 0;
        }

        private void FillDT()
        {
            string filter = cmbCategory.Text;
            string search = txtSearch.Text;

            int sort = 0;

            if (cmbSort.SelectedIndex == 1)
                sort = 1;
            else if (cmbSort.SelectedIndex == 2)
                sort = 2;

            DBProduct.ProductViewGrid(
                dgvProduct,
                filter,
                search,
                sort);
        }

        private void FillCategoryCombo()
        {
            DBProduct.CategoryView();

            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Все категории");

            foreach (DataRow row in DBProduct.dtCategory.Rows)
            {
                cmbCategory.Items.Add(row["CategoryName"].ToString());
            }

            cmbCategory.SelectedIndex = 0;
        }

        private void FillSortCombo()
        {
            cmbSort.Items.Clear();

            cmbSort.Items.Add("Без сортировки");
            cmbSort.Items.Add("По возрастанию цены");
            cmbSort.Items.Add("По убыванию цены");

            cmbSort.SelectedIndex = 0;
        }

        private void FillCart()
        {
            DataTable source = DBOrderProduct.CartView(cart);

            DataTable dtCart = new DataTable();

            dtCart.Columns.Add("Артикул", typeof(string));
            dtCart.Columns.Add("Наименование", typeof(string));
            dtCart.Columns.Add("Категория", typeof(string));
            dtCart.Columns.Add("Цена", typeof(decimal));
            dtCart.Columns.Add("Скидка", typeof(decimal));
            dtCart.Columns.Add("Количество", typeof(int));
            dtCart.Columns.Add("Сумма", typeof(decimal));

            decimal total = 0;
            decimal discountTotal = 0;

            foreach (DataRow row in source.Rows)
            {
                string article =
                    row["ProductArticleNumber"].ToString();

                if (!cart.ContainsKey(article))
                    continue;

                decimal price =
                    Convert.ToDecimal(row["ProductCost"]);

                decimal discount =
                    Convert.ToDecimal(row["ProductDiscount"]);

                if (discount < 0)
                    discount = 0;

                if (discount > 100)
                    discount = 100;

                int quantity = cart[article];

                decimal lineWithoutDiscount = price * quantity;

                decimal lineDiscount =
                    lineWithoutDiscount * discount / 100m;

                decimal lineTotal =
                    lineWithoutDiscount - lineDiscount;

                total += lineWithoutDiscount;
                discountTotal += lineDiscount;

                dtCart.Rows.Add(
                    article,
                    row["ProductName"].ToString(),
                    row["CategoryName"].ToString(),
                    price,
                    discount,
                    quantity,
                    lineTotal);
            }

            dgvCart.DataSource = dtCart;

            foreach (DataGridViewColumn col in dgvCart.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            if (dgvCart.Columns.Contains("Артикул"))
                dgvCart.Columns["Артикул"].Width = 75;
            if (dgvCart.Columns.Contains("Скидка"))
                dgvCart.Columns["Скидка"].Width = 75;

            decimal finalTotal = total - discountTotal;

            decimal discountPercent = total > 0
                ? discountTotal / total * 100m
                : 0m;

            label14.Text = total.ToString("N2") + " руб.";

            label15.Text =
                discountTotal.ToString("N2") + " руб. (" +
                discountPercent.ToString("N0") + "%)";

            label16.Text = finalTotal.ToString("N2") + " руб.";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillDT();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDT();
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDT();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар из списка.");
                return;
            }

            string article = Convert.ToString(
                dgvProduct.CurrentRow.Cells["Артикул"].Value);

            int stock = Convert.ToInt32(
                dgvProduct.CurrentRow.Cells["На складе"].Value);

            int quantity = (int)numericUpDown1.Value;

            if (string.IsNullOrWhiteSpace(article))
                return;

            int currentQuantity =
                cart.ContainsKey(article) ? cart[article] : 0;

            if (currentQuantity + quantity > stock)
            {
                MessageBox.Show(
                    "Недостаточно товара на складе.\n" +
                    "На складе: " + stock + " шт.\n" +
                    "Уже в корзине: " + currentQuantity + " шт.",
                    "Проверка количества",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            cart[article] = currentQuantity + quantity;

            FillCart();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар в корзине.");
                return;
            }

            string article = Convert.ToString(
                dgvCart.CurrentRow.Cells["Артикул"].Value);

            if (!string.IsNullOrEmpty(article))
                cart.Remove(article);

            FillCart();
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            numericUpDown1.Value = 1;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            if (cmbSort.Items.Count > 0)
                cmbSort.SelectedIndex = 0;

            FillDT();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (cmbClient == null || cmbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента.");
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }

            if (!int.TryParse(
                Convert.ToString(Data.id),
                out int userId))
            {
                MessageBox.Show(
                    "Не удалось определить ID сотрудника. " +
                    "Перезайдите в систему.");

                return;
            }

            string clientId =
                cmbClient.SelectedValue.ToString();

            int orderId = DBOrder.CreateOrder(
                clientId,
                userId.ToString(),
                cart,
                dateTimePicker1.Value,
                out decimal total);

            if (orderId <= 0)
                return;

            Docs.OrderReceiptWord(orderId, DBAuthorization.fio);

            MessageBox.Show(
                "Заказ №" + orderId +
                " успешно оформлен.\nСумма: " +
                total.ToString("N2") + " руб.",
                "Заказ оформлен",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            cart.Clear();
            Data.Cart = cart;

            FillCart();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void newOrder_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            dgvProduct.ClearSelection();
            dgvCart.ClearSelection();
        }
    }
}
