using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practiceKP
{
    public partial class FormRegistr: Form
    {
        public FormRegistr()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonRegistr_Click(object sender, EventArgs e)
        {
            string firstName = textBoxFirstName.Text.Trim();
            string lastName = textBoxLastName.Text.Trim();
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text.Trim();
            string email = textBoxEmail.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("⚠️ Логін і пароль обов’язкові!");
                return;
            }

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                // 🔹 Перевірка — чи вже існує користувач із таким логіном
                string checkQuery = "SELECT COUNT(*) FROM users WHERE login=@login";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@login", login);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (count > 0)
                {
                    MessageBox.Show("❌ Користувач з таким логіном уже існує!");
                    return;
                }

                // 🔹 Реєстрація користувача (роль = 3 за замовчуванням)
                string insertQuery = "INSERT INTO users (first_name, last_name, login, password, role_id, email) " +
                                     "VALUES (@first, @last, @login, @password, 3, @mail)";

                MySqlCommand cmd = new MySqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@first", firstName);
                cmd.Parameters.AddWithValue("@last", lastName);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@mail", email);

                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Реєстрація успішна! Тепер увійдіть у систему.");

                // 🔹 Переходимо на форму авторизації
                FormLogin loginForm = new FormLogin();
                loginForm.Show();
                this.Hide();
            }
        }

        private void FormRegistr_Load(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Hide();
        }
    }
}