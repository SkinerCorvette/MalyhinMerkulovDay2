using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MalyhinMerkulovDay2
{
    public partial class BookForm : Form
    {
        private MySqlDataAdapter dataAdapter;
        private DataTable prodTable;
        private BindingSource bindingSource = new BindingSource();
        
        public BookForm()
        {
            InitializeComponent();
            LoadOrderData();
            LoadStatus();
            LoadProduct();
            LoadUser();
            LoadPoint();
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        }
        private void LoadOrderData() // загрузка данных в дгв
        {
            try
            {
                DB db = new DB();
                using (MySqlConnection connection = db.getConnection())
                {
                    connection.Open();
                    string query = "SELECT idOrders, OrderDate, DeliveryDate, PickPointID, UserID, Code, OrderStatusID, ProductID FROM Orders LEFT JOIN Products ON Orders.ProductID = Products.idProducts";

                    dataAdapter = new MySqlDataAdapter(query, connection);
                    prodTable = new DataTable();
                    dataAdapter.Fill(prodTable);
                    dataGridViewBook.RowTemplate.Height = 60;
                    bindingSource.DataSource = prodTable;
                    dataGridViewBook.DataSource = bindingSource;
                    dataGridViewBook.AllowUserToAddRows = false;
                    dataGridViewBook.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridViewBook.ReadOnly = true; // настройки дгв

                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка при подключении к базе данных или выполнении запроса: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла общая ошибка: " + ex.Message);
            }

        }
        private void LoadStatus()
        {
            DB db = new DB();
            DataTable status = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            MySqlCommand commandstatus = new MySqlCommand("SELECT idOrderStatus, OrderStatusName FROM OrderStatus", db.getConnection());

            try
            {
                db.openConnection();
                adapter.SelectCommand = commandstatus;
                adapter.Fill(status);

                comboBoxStatus.DataSource = status;
                comboBoxStatus.DisplayMember = "OrderStatusName";
                comboBoxStatus.ValueMember = "idOrderStatus";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ПВЗ " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void LoadProduct()
        {
            DB db = new DB();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable products = new DataTable();
            MySqlCommand commandproduct = new MySqlCommand("SELECT idProducts, ProductName FROM Products", db.getConnection());

            try
            {
                db.openConnection();
                adapter.SelectCommand = commandproduct;
                adapter.Fill(products);

                comboBoxProduct.DataSource = products;
                comboBoxProduct.DisplayMember = "ProductName";
                comboBoxProduct.ValueMember = "idProducts";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки продуктов " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }
        private void LoadUser()
        {
            DB db = new DB();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable products = new DataTable();
            MySqlCommand commandproduct = new MySqlCommand("SELECT idUsers, Surname FROM Users", db.getConnection());

            try
            {
                db.openConnection();
                adapter.SelectCommand = commandproduct;
                adapter.Fill(products);

                comboBoxUser.DataSource = products;
                comboBoxUser.DisplayMember = "Surname";
                comboBoxUser.ValueMember = "idUsers";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка пользователей" + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }
        private void LoadPoint()
        {
            DB db = new DB();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable products = new DataTable();
            MySqlCommand commandproduct = new MySqlCommand("SELECT idPickPoints, PickPointIndex FROM PickPoints", db.getConnection());

            try
            {
                db.openConnection();
                adapter.SelectCommand = commandproduct;
                adapter.Fill(products);

                comboBoxPoint.DataSource = products;
                comboBoxPoint.DisplayMember = "PickPointInDE";
                comboBoxPoint.ValueMember = "idPickPoints";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки продуктов " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }



        private void RdctBtn_Click(object sender, EventArgs e)
        {
            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            db.openConnection();
            MySqlCommand commandEdit = new MySqlCommand("UPDATE Orders SET OrderDate = @od, DeliveryDate = @dd, PickPointID = @pp, UserID = @us, Code = @cd, OrderStatusID = @os, ProductID = @pr  WHERE idOrders = @id", db.getConnection());
            commandEdit.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridViewBook.CurrentRow.Cells[0].Value));
            commandEdit.Parameters.AddWithValue("@od", orderDate.Text);
            commandEdit.Parameters.AddWithValue("@dd", deliveryDate.Text);
            commandEdit.Parameters.AddWithValue("@us", comboBoxUser.SelectedValue.ToString());
            commandEdit.Parameters.AddWithValue("@pp", comboBoxPoint.SelectedValue.ToString());
            commandEdit.Parameters.AddWithValue("@cd", Code.Text);
            commandEdit.Parameters.AddWithValue("@os", comboBoxStatus.SelectedValue.ToString());
            commandEdit.Parameters.AddWithValue("@pr", comboBoxProduct.SelectedValue.ToString());


            if (string.IsNullOrWhiteSpace(orderDate.Text) ||  string.IsNullOrWhiteSpace(deliveryDate.Text) || string.IsNullOrWhiteSpace(Code.Text))
    {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rowAffected = commandEdit.ExecuteNonQuery();
            if (rowAffected > 0)
            {
                MessageBox.Show("Заказ отредактирован");
                LoadOrderData();
            }
            else
            {
                MessageBox.Show("Ошибка при редактировании");
                db.closeConnection();
            }
        }

        private void dataGridViewBook_Click(object sender, EventArgs e)
        {
            comboBoxPoint.Text = dataGridViewBook.CurrentRow.Cells[3].Value.ToString();
            comboBoxProduct.Text = dataGridViewBook.CurrentRow.Cells[7].Value.ToString();
            Code.Text = dataGridViewBook.CurrentRow.Cells[5].Value.ToString();
            comboBoxUser.Text = dataGridViewBook.CurrentRow.Cells[4].Value.ToString();
            comboBoxStatus.Text = dataGridViewBook.CurrentRow.Cells[6].Value.ToString();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
