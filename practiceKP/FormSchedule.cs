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
    public partial class FormSchedule: Form
    {
        private int currentUserId;
        private int currentGroupId;

        private bool isTeacher;

        public FormSchedule(int userId, bool isTeacher) 
        {
            InitializeComponent();
            Style.ApplyTheme(this);
            dataGridViewSchedule.ReadOnly = true;
            dataGridViewSchedule.AllowUserToAddRows = false;
            dataGridViewSchedule.AllowUserToDeleteRows = false;
            dataGridViewSchedule.AllowUserToResizeColumns = false;
            dataGridViewSchedule.AllowUserToResizeRows = false;
            currentUserId = userId;
            this.isTeacher = isTeacher;


            if (isTeacher)
                LoadTeacherSchedule(); // новий метод
            else
                LoadSchedule();
        }
        private void ComboBoxFilter_Changed(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void FormSchedule_Load(object sender, EventArgs e)
        {
            if (isTeacher)
            {
                LoadDays();
                LoadTeacherSubjects(); // 👇 додамо метод нижче
                comboBoxSubjects.SelectedIndexChanged += (s, args) => LoadTeacherSchedule();
                comboBoxDays.SelectedIndexChanged += (s, args) => LoadTeacherSchedule();
                LoadTeacherSchedule();
                return;
            }

            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    using (var cmdGroup = new MySqlCommand("SELECT group_id FROM students WHERE user_id=@uid", conn))
                    {
                        cmdGroup.Parameters.AddWithValue("@uid", currentUserId);
                        var result = cmdGroup.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show("Не знайдено групу для цього користувача.");
                            return;
                        }
                        currentGroupId = Convert.ToInt32(result);
                    }
                }

                LoadSubjects(currentGroupId);
                LoadDays();
                LoadSchedule();

                comboBoxSubjects.SelectedIndexChanged += ComboBoxFilter_Changed;
                comboBoxDays.SelectedIndexChanged += ComboBoxFilter_Changed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні: " + ex.Message);
            }
        }
        private void LoadSchedule()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();

                    string query = @"
                    SELECT 
                        s.day_of_week AS 'День',
                        sub.subject_name AS 'Предмет',
                        CONCAT(u.first_name, ' ', u.last_name) AS 'Викладач',
                        s.start_time AS 'Початок',
                        s.end_time AS 'Кінець',
                        s.classroom AS 'Аудиторія'
                    FROM schedule s
                    JOIN teachers_subjects ts ON s.teacher_subject_id = ts.id
                    JOIN teachers t ON ts.teacher_id = t.id
                    JOIN users u ON t.user_id = u.id
                    JOIN subjects sub ON ts.subject_id = sub.id
                    WHERE s.group_id = @gid";

                    int subjId = comboBoxSubjects.SelectedValue == null ? -1 : Convert.ToInt32(comboBoxSubjects.SelectedValue);
                    string selectedDay = comboBoxDays.SelectedValue?.ToString();

                    if (subjId > 0)
                        query += " AND sub.id = @subjId";
                    if (!string.IsNullOrEmpty(selectedDay) && selectedDay != "Усі дні")
                        query += " AND s.day_of_week = @day";

                    query += " ORDER BY FIELD(s.day_of_week, 'Понеділок','Вівторок','Середа','Четвер','П’ятниця','Субота'), s.start_time;";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@gid", currentGroupId);
                    if (subjId > 0) cmd.Parameters.AddWithValue("@subjId", subjId);
                    if (!string.IsNullOrEmpty(selectedDay) && selectedDay != "Усі дні")
                        cmd.Parameters.AddWithValue("@day", selectedDay);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridViewSchedule.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні розкладу: " + ex.Message);
            }
        }
        private void LoadSubjects(int groupId)
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string sql = @"
                SELECT DISTINCT sub.id, sub.subject_name
                FROM subjects sub
                JOIN teachers_subjects ts ON sub.id = ts.subject_id
                JOIN schedule s ON s.teacher_subject_id = ts.id
                WHERE s.group_id = @gid
                ORDER BY sub.subject_name";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@gid", groupId);
                    DataTable dt = new DataTable();
                    dt.Columns.Add("id", typeof(int));
                    dt.Columns.Add("subject_name", typeof(string));
                    dt.Rows.Add(-1, "Усі предмети");
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable tmp = new DataTable();
                        adapter.Fill(tmp);
                        foreach (DataRow r in tmp.Rows)
                            dt.Rows.Add(Convert.ToInt32(r["id"]), r["subject_name"].ToString());
                    }
                    comboBoxSubjects.DisplayMember = "subject_name";
                    comboBoxSubjects.ValueMember = "id";
                    comboBoxSubjects.DataSource = dt;
                }
            }
        }

        private void LoadDays()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("day", typeof(string));
            dt.Rows.Add("Усі дні");
            dt.Rows.Add("Понеділок");
            dt.Rows.Add("Вівторок");
            dt.Rows.Add("Середа");
            dt.Rows.Add("Четвер");
            dt.Rows.Add("П’ятниця");
            dt.Rows.Add("Субота");

            comboBoxDays.DisplayMember = "day";
            comboBoxDays.ValueMember = "day";
            comboBoxDays.DataSource = dt;
        }

        private void comboBoxSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }
        private void comboBoxDays_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();

        }

        private void LoadTeacherSchedule()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    s.day_of_week AS 'День',
                    sub.subject_name AS 'Предмет',
                    g.group_code AS 'Група',
                    s.start_time AS 'Початок',
                    s.end_time AS 'Кінець',
                    s.classroom AS 'Аудиторія'
                FROM schedule s
                JOIN teachers_subjects ts ON s.teacher_subject_id = ts.id
                JOIN subjects sub ON ts.subject_id = sub.id
                JOIN teachers t ON ts.teacher_id = t.id
                JOIN users u ON t.user_id = u.id
                JOIN `groups` g ON s.group_id = g.id
                WHERE t.user_id = @uid";

                    int subjId = comboBoxSubjects.SelectedValue == null ? -1 : Convert.ToInt32(comboBoxSubjects.SelectedValue);
                    string selectedDay = comboBoxDays.SelectedValue?.ToString();

                    // Фільтри 👇
                    if (subjId > 0)
                        query += " AND sub.id = @subjId";
                    if (!string.IsNullOrEmpty(selectedDay) && selectedDay != "Усі дні")
                        query += " AND s.day_of_week = @day";

                    query += " ORDER BY FIELD(s.day_of_week, 'Понеділок','Вівторок','Середа','Четвер','П’ятниця','Субота'), s.start_time;";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@uid", currentUserId);
                    if (subjId > 0) cmd.Parameters.AddWithValue("@subjId", subjId);
                    if (!string.IsNullOrEmpty(selectedDay) && selectedDay != "Усі дні")
                        cmd.Parameters.AddWithValue("@day", selectedDay);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridViewSchedule.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні розкладу викладача: " + ex.Message);
            }
        }


        private void LoadTeacherSubjects()
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string sql = @"
        SELECT DISTINCT sub.id, sub.subject_name
        FROM subjects sub
        JOIN teachers_subjects ts ON sub.id = ts.subject_id
        JOIN teachers t ON ts.teacher_id = t.id
        WHERE t.user_id = @uid
        ORDER BY sub.subject_name";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", currentUserId);

                    DataTable dt = new DataTable();
                    dt.Columns.Add("id", typeof(int));
                    dt.Columns.Add("subject_name", typeof(string));
                    dt.Rows.Add(-1, "Усі предмети");

                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable tmp = new DataTable();
                        adapter.Fill(tmp);
                        foreach (DataRow r in tmp.Rows)
                            dt.Rows.Add(Convert.ToInt32(r["id"]), r["subject_name"].ToString());
                    }

                    comboBoxSubjects.DisplayMember = "subject_name";
                    comboBoxSubjects.ValueMember = "id";
                    comboBoxSubjects.DataSource = dt;
                }
            }
        }


    }
}
