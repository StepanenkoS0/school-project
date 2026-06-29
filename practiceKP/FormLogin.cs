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
    public partial class FormLogin: Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, first_name, last_name, role_id FROM users WHERE login=@login AND password=@password";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int userId = reader.GetInt32("id");
                        string firstName = reader.GetString("first_name");
                        string lastName = reader.GetString("last_name");
                        int roleId = reader.GetInt32("role_id");

                        MessageBox.Show("✅ Авторизація успішна!");

                        FormTest test = new FormTest(userId);
                        test.ShowDialog();

                        if (!test.Passed)
                        {
                            MessageBox.Show("❌ Тест не пройдено. Доступ заборонено.");
                            return;
                        }


                        // 🔹 Вибір форми за роллю
                        switch (roleId)
                        {
                            case 1: // Адмін
                                FormMainAdmin adminForm = new FormMainAdmin();
                                adminForm.Show();
                                break;

                            case 2: // Викладач
                                FormMainTeacher teacherForm = new FormMainTeacher(userId);
                                teacherForm.Show();
                                break;

                            case 3: // Студент
                                FormMainStudent studentForm = new FormMainStudent(userId, firstName, lastName);
                                studentForm.Show();
                                break;

                            default:
                                MessageBox.Show("⚠️ Невідома роль користувача!");
                                break;
                        }

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("❌ Користувача не знайдено! Перенаправлення на реєстрацію...");
                        FormRegistr registrForm = new FormRegistr();
                        registrForm.Show();
                        this.Hide();
                    }
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonRegistr_Click(object sender, EventArgs e)
        {
            FormRegistr registrForm = new FormRegistr();
            registrForm.Show();
            this.Hide();
        }
    }
}
