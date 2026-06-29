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
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace practiceKP
{
    public partial class FormTest: Form
    {
        private int correctAnswer;
        private int userId;
        public bool Passed { get; private set; } = false;

        public FormTest(int userId)
        {
            InitializeComponent();
            this.userId = userId; 
            GenerateQuestion();
        }

        private void GenerateQuestion()
        {
            Random rnd = new Random();

            int a = rnd.Next(2, 10);
            int b = rnd.Next(2, 10);
            correctAnswer = a * b;

            label1.Text = $"Скільки буде {a} * {b}?";

            int wrong1, wrong2;
            do { wrong1 = rnd.Next(correctAnswer - 10, correctAnswer + 10); } while (wrong1 == correctAnswer || wrong1 < 0);
            do { wrong2 = rnd.Next(correctAnswer - 10, correctAnswer + 10); } while (wrong2 == correctAnswer || wrong2 == wrong1 || wrong2 < 0);

            int[] answers = new int[] { correctAnswer, wrong1, wrong2 }.OrderBy(x => rnd.Next()).ToArray();

            radioButton1.Text = answers[0].ToString();
            radioButton2.Text = answers[1].ToString();
            radioButton3.Text = answers[2].ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RadioButton selected = Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
            if (selected == null)
            {
                MessageBox.Show("Оберіть варіант відповіді!");
                return;
            }

            if (selected.Text == correctAnswer.ToString())
            {
                Passed = true;
                MessageBox.Show("✅ Правильно! Ви пройшли перевірку.");
            }
            else
            {
                Passed = false;
                MessageBox.Show("❌ Неправильна відповідь.");
            }
            SaveResultToDb(userId, Passed);

            this.Close();
        }

        private void SaveResultToDb(int userId, bool passed)
        {
            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO user_tests (user_id, passed) VALUES (@userId, @passed)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@passed", passed);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void FormTest_Load(object sender, EventArgs e)
        {

        }

    }
}
