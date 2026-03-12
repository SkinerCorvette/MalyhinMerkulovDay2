using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MalyhinMerkulovDay2
{
    public partial class RegForm : Form
    {
        public RegForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string loginUser = loginField.Text;
            string passUser = passField.Text;
            string fam = surnameField.Text;
            string name = nameField.Text;
            string otch = lastnameField.Text;

            if (string.IsNullOrWhiteSpace(loginField.Text))
            {
                MessageBox.Show("Введите логин.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(passField.Text))
            {
                MessageBox.Show("Введите пароль.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(surnameField.Text))
            {
                MessageBox.Show("Введите фамилию.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(nameField.Text))
            {
                MessageBox.Show("Введите имя.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(lastnameField.Text))
            {
                MessageBox.Show("Введите отчество.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DB db = new DB();

            try
            {
               
                using (MySqlConnection connection = db.getConnection())
                {

                    connection.Open();
                    string query = "INSERT INTO Users (Surname, Name, Lastname, Login, Password)" + "VALUES (@sur,@name,@last,@log,@pass);";
                    using (MySqlCommand commandReg = new MySqlCommand(query,connection))
                    {
                        commandReg.Parameters.AddWithValue("@log", loginUser);
                        commandReg.Parameters.AddWithValue("@pass", passUser);
                        commandReg.Parameters.AddWithValue("@sur", fam);
                        commandReg.Parameters.AddWithValue("@name", name);
                        commandReg.Parameters.AddWithValue("@last", otch);



                        int rowsAffected = commandReg.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Аккаунт зарегистрирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoginForm loginForm = new LoginForm();
                            this.Hide();
                            loginForm.Show();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при создании аккаунта.");
                        }



                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка при подключении к базе данных или выполнении запроса удаления: " + ex.Message + ex.Number);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }
    }
}
