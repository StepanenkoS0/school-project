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
    public partial class FormJournal: Form
    {
        private int currentUserId;
        private int studentId;
        private int groupId;
        public FormJournal(int userId)
        {
            InitializeComponent();
            Style.ApplyTheme(this);
            currentUserId = userId;

            // отримати studentId і groupId при створенні форми
            GetStudentInfo();

            // заповнити список предметів для групи
            LoadSubjects();

            // підписка на подію вибору предмету
            comboBox1.SelectedIndexChanged += (s, e) =>
            {
                int subjId = comboBox1.SelectedValue == null ? -1 : Convert.ToInt32(comboBox1.SelectedValue);
                LoadJournal(subjId);
            };

            // кнопка оновити
            button1.Click += (s, e) =>
            {
                int subjId = comboBox1.SelectedValue == null ? -1 : Convert.ToInt32(comboBox1.SelectedValue);
                LoadJournal(subjId);
            };

            // початкове завантаження — всі предмети
            LoadJournal(-1);
        }
        private void GetStudentInfo()
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT id, group_id FROM students WHERE user_id = @uid", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", currentUserId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            studentId = Convert.ToInt32(reader["id"]);
                            groupId = reader["group_id"] == DBNull.Value ? -1 : Convert.ToInt32(reader["group_id"]);
                        }
                        else
                        {
                            MessageBox.Show("Не знайдено запис в students для цього користувача.");
                            studentId = -1;
                            groupId = -1;
                        }
                    }
                }
            }
        }
        private void LoadSubjects()
        {
            comboBox1.Items.Clear();

            // Додаємо перший елемент "Усі предмети"
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("subject_name", typeof(string));
            dt.Rows.Add(-1, "Усі предмети");

            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT DISTINCT s.id, s.subject_name
                               FROM subjects s
                               JOIN group_subjects gs ON s.id = gs.subject_id
                               WHERE gs.group_id = @gid
                               ORDER BY s.subject_name";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@gid", groupId);
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable tmp = new DataTable();
                        adapter.Fill(tmp);
                        foreach (DataRow r in tmp.Rows)
                            dt.Rows.Add(Convert.ToInt32(r["id"]), r["subject_name"].ToString());
                    }
                }
            }

            comboBox1.DisplayMember = "subject_name";
            comboBox1.ValueMember = "id";
            comboBox1.DataSource = dt;
            comboBox1.SelectedValue = -1;
        }
        private void LoadJournal(int subjectId)
        {
            if (studentId <= 0)
            {
                MessageBox.Show("Немає інформації про студента.");
                return;
            }

            using (var conn = DB.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        sub.subject_name AS 'Предмет',
                        CONCAT(u.first_name, ' ', u.last_name) AS 'Викладач',
                        g.grade AS 'Оцінка',
                        g.date AS 'Дата',
                        g.comment AS 'Коментар'
                    FROM grades g
                    JOIN teachers_subjects ts ON g.teacher_subject_id = ts.id
                    JOIN subjects sub ON ts.subject_id = sub.id
                    JOIN teachers t ON ts.teacher_id = t.id
                    JOIN users u ON t.user_id = u.id
                    WHERE g.student_id = @sid
                ";

                if (subjectId > 0)
                    sql += " AND sub.id = @subjId ";

                sql += " ORDER BY g.date DESC;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    if (subjectId > 0) cmd.Parameters.AddWithValue("@subjId", subjectId);

                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dataGridView1.DataSource = table;
                    }
                }

                // Обчислити середній бал (по всіх записах або по фільтру)
                string avgSql = @"
                    SELECT AVG(g.grade) 
                    FROM grades g
                    JOIN teachers_subjects ts ON g.teacher_subject_id = ts.id
                    JOIN subjects sub ON ts.subject_id = sub.id
                    WHERE g.student_id = @sid
                ";
                if (subjectId > 0) avgSql += " AND sub.id = @subjId";

                using (var avgCmd = new MySqlCommand(avgSql, conn))
                {
                    avgCmd.Parameters.AddWithValue("@sid", studentId);
                    if (subjectId > 0) avgCmd.Parameters.AddWithValue("@subjId", subjectId);
                    var avgObj = avgCmd.ExecuteScalar();
                    if (avgObj != DBNull.Value && avgObj != null)
                    {
                        decimal avg = Convert.ToDecimal(avgObj);
                        label1.Text = $"Середній бал: {Math.Round(avg, 2)}";
                    }
                    else
                    {
                        label1.Text = "Середній бал: —";
                    }
                }
            }
        }
        private void FormJournal_Load(object sender, EventArgs e)
        {

        }
    }
}
