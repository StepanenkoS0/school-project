using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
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
    public partial class FormMainAdmin: Form
    {
        private MySqlDataAdapter adapter;
        private DataTable table;
        public FormMainAdmin()
        {
            InitializeComponent();
        }

        

        private void FormMainAdmin_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void tabControl1_Enter(object sender, EventArgs e)
        { 

        }

        private void tabPageUsers_Enter(object sender, EventArgs e)
        {
            LoadUsers();
            LoadRoles();
        }


        private void tabPageHome_Enter(object sender, EventArgs e)
        {
            tabPageHome.Controls.Clear();
            tabPageHome.Controls.Add(buttonExit);

            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(237, 230, 202)
            };

            Label lblGreeting = new Label
            {
                Text = "Вітаємо, адміністраторе!",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                AutoSize = true,
                Location = new Point(50, 40)
            };

            Label lblTime = new Label
            {
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(50, 90)
            };

            Timer timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, ev) =>
            {
                lblTime.Text = "Сьогодні: " + DateTime.Now.ToString("dd MMMM yyyy, HH:mm:ss");
            };
            timer.Start();

            mainPanel.Controls.Add(lblGreeting);
            mainPanel.Controls.Add(lblTime);
            tabPageHome.Controls.Add(mainPanel);
        }
        private void LoadRoles()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, role_name FROM roles";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // додаємо пункт "Усі"
                    DataRow allRow = dt.NewRow();
                    allRow["id"] = 0;
                    allRow["role_name"] = "Усі";
                    dt.Rows.InsertAt(allRow, 0);

                    comboBoxRoles.DataSource = dt;
                    comboBoxRoles.DisplayMember = "role_name";
                    comboBoxRoles.ValueMember = "id";
                    comboBoxRoles.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні ролей: " + ex.Message);
            }
        }
        private void LoadUsers()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            u.id,
                            u.first_name AS 'Імʼя',
                            u.last_name AS 'Прізвище',
                            u.login AS 'Логін',
                            u.email AS 'Email',
                            u.password AS 'Пароль',
                            u.role_id AS 'Роль',
                            u.group_id AS 'Група'
                        FROM users u
                        ORDER BY u.id;";

                    adapter = new MySqlDataAdapter(query, conn);
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                    table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.ReadOnly = false;
                    dataGridView1.AllowUserToAddRows = true;
                    dataGridView1.AllowUserToDeleteRows = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні користувачів: " + ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть користувача для видалення!");
                return;
            }

            int userId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Ви впевнені, що хочете видалити цього користувача?",
                                "Підтвердження",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM users WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при видаленні користувача: " + ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    adapter.SelectCommand.Connection = conn;
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
                    adapter.UpdateCommand = builder.GetUpdateCommand();
                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.DeleteCommand = builder.GetDeleteCommand();

                    adapter.Update(table);
                    MessageBox.Show("Зміни успішно збережено!");
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні: " + ex.Message);
            }
        }

        private void tabPageSubjects_Enter(object sender, EventArgs e)
        {
            LoadSubjects();
            LoadTeacherSubjects();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();

                // викладачі
                MySqlDataAdapter daTeachers = new MySqlDataAdapter(
                    "SELECT t.id, CONCAT(u.last_name, ' ', u.first_name) AS full_name " +
                    "FROM teachers t JOIN users u ON t.user_id = u.id", conn);
                DataTable dtTeachers = new DataTable();
                daTeachers.Fill(dtTeachers);
                comboBoxTeachers.DataSource = dtTeachers;
                comboBoxTeachers.DisplayMember = "full_name";
                comboBoxTeachers.ValueMember = "id";

                // предмети
                MySqlDataAdapter daSubjects = new MySqlDataAdapter(
                    "SELECT id, subject_name FROM subjects", conn);
                DataTable dtSubjects = new DataTable();
                daSubjects.Fill(dtSubjects);
                comboBoxSubjects.DataSource = dtSubjects;
                comboBoxSubjects.DisplayMember = "subject_name";
                comboBoxSubjects.ValueMember = "id";
            }
        }

        private void LoadSubjects()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            s.id,
                            s.subject_name AS 'Предмет',
                            s.description AS 'Опис'
                        FROM subjects s
                        ORDER BY s.id;";

                    adapter = new MySqlDataAdapter(query, conn);
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                    table = new DataTable();
                    adapter.Fill(table);

                    dataGridView2.DataSource = table;
                    dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView2.ReadOnly = false;
                    dataGridView2.AllowUserToAddRows = true;
                    dataGridView2.AllowUserToDeleteRows = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні предметів: " + ex.Message);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    adapter.SelectCommand.Connection = conn;
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
                    adapter.UpdateCommand = builder.GetUpdateCommand();
                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.DeleteCommand = builder.GetDeleteCommand();

                    adapter.Update(table);
                    MessageBox.Show("Зміни успішно збережено!");
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні: " + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть предмет для видалення!");
                return;
            }

            int subjectsId = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Ви впевнені, що хочете видалити цей предмет?",
                                "Підтвердження",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM subjects WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", subjectsId);
                        cmd.ExecuteNonQuery();
                    }
                    LoadSubjects();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при видаленні предмету: " + ex.Message);
                }
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadSubjects();
        }
        private void LoadTeacherSubjects()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    ts.id AS 'ID',
                    t.id AS 'teacher_id',
                    s.id AS 'subject_id',
                    CONCAT(u.last_name, ' ', u.first_name) AS 'Викладач',
                    s.subject_name AS 'Предмет'
                FROM teachers_subjects ts
                JOIN teachers t ON ts.teacher_id = t.id
                JOIN users u ON t.user_id = u.id
                JOIN subjects s ON ts.subject_id = s.id
                ORDER BY u.last_name, s.subject_name;";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView3.DataSource = dt;
                    dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // 🔹 Ховаємо ID-колонки
                    dataGridView3.Columns["teacher_id"].Visible = false;
                    dataGridView3.Columns["subject_id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні призначень: " + ex.Message);
            }
        }


        private void buttonJoin_Click(object sender, EventArgs e)
        {
            if (comboBoxSubjects.SelectedValue == null || comboBoxTeachers.SelectedValue == null)
            {
                MessageBox.Show("Оберіть предмет і викладача!");
                return;
            }

            int subjectId = Convert.ToInt32(comboBoxSubjects.SelectedValue);
            int teacherId = Convert.ToInt32(comboBoxTeachers.SelectedValue);

            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();

                    // перевіряємо, чи такий зв’язок уже існує
                    string checkQuery = @"SELECT COUNT(*) FROM teachers_subjects 
                                  WHERE teacher_id = @teacherId AND subject_id = @subjectId";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@teacherId", teacherId);
                    checkCmd.Parameters.AddWithValue("@subjectId", subjectId);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Цей викладач уже прив’язаний до цього предмета!");
                        return;
                    }

                    // додаємо зв’язок
                    string insertQuery = @"INSERT INTO teachers_subjects (teacher_id, subject_id)
                                   VALUES (@teacherId, @subjectId)";
                    MySqlCommand cmd = new MySqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@teacherId", teacherId);
                    cmd.Parameters.AddWithValue("@subjectId", subjectId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Зв’язок успішно додано!");
                LoadTeacherSubjects(); // оновлюємо таблицю
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonDeleteJoin_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть предмет для видалення!");
                return;
            }

            int teacher_subjectsId = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Ви впевнені, що хочете видалити цей предмет?",
                                "Підтвердження",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM teachers_subjects WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", teacher_subjectsId);
                        cmd.ExecuteNonQuery();
                    }
                    LoadTeacherSubjects();
                }
                catch (Exception ex)
                {
                {
                    MessageBox.Show("Помилка при видаленні предмету: " + ex.Message);
                }
            }
        }
    }

        private void comboBoxRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (table == null || comboBoxRoles.SelectedValue == null)
                return;

            // 🧩 перевіряємо, чи SelectedValue ще не DataRowView
            if (comboBoxRoles.SelectedValue is DataRowView)
                return;

            int selectedRoleId = Convert.ToInt32(comboBoxRoles.SelectedValue);

            DataView dv = new DataView(table);

            if (selectedRoleId != 0) // якщо не "Усі"
                dv.RowFilter = $"Роль = {selectedRoleId}";
            else
                dv.RowFilter = ""; // без фільтра

            dataGridView1.DataSource = dv;
        }

        private void tabPageSchedule_Enter(object sender, EventArgs e)
        {
            LoadSchedule();
            LoadScheduleFilters();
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
                    s.id,
                    g.group_code AS 'Група',
                    sub.subject_name AS 'Предмет',
                    CONCAT(u.last_name, ' ', u.first_name) AS 'Викладач',
                    s.day_of_week AS 'День тижня',
                    s.start_time AS 'Початок',
                    s.end_time AS 'Кінець',
                    s.classroom AS 'Аудиторія'
                FROM schedule s
                JOIN `groups` g ON s.group_id = g.id
                JOIN teachers_subjects ts ON s.teacher_subject_id = ts.id
                JOIN teachers t ON ts.teacher_id = t.id
                JOIN users u ON t.user_id = u.id
                JOIN subjects sub ON ts.subject_id = sub.id
                ORDER BY s.day_of_week, s.start_time;";

                    adapter = new MySqlDataAdapter(query, conn);
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                    table = new DataTable();
                    adapter.Fill(table);

                    dataGridViewSchedule.DataSource = table;
                    dataGridViewSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewSchedule.ReadOnly = false;
                    dataGridViewSchedule.AllowUserToAddRows = true;
                    dataGridViewSchedule.AllowUserToDeleteRows = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні розкладу: " + ex.Message);
            }
        }

        private void LoadScheduleFilters()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();

                    // Комбобокс предметів
                    MySqlDataAdapter daSubjects = new MySqlDataAdapter("SELECT id, subject_name FROM subjects", conn);
                    DataTable dtSubjects = new DataTable();
                    daSubjects.Fill(dtSubjects);
                    comboBoxSubject.DataSource = dtSubjects;
                    comboBoxSubject.DisplayMember = "subject_name";
                    comboBoxSubject.ValueMember = "id";
                    comboBoxSubject.SelectedIndex = -1;

                    // Комбобокс днів тижня
                    comboBoxDay.Items.Clear();
                    comboBoxDay.Items.AddRange(new string[] {
                "Понеділок", "Вівторок", "Середа", "Четвер", "Пʼятниця", "Субота"
            });
                    comboBoxDay.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні фільтрів: " + ex.Message);
            }
        }

        private void buttonSaveSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    adapter.SelectCommand.Connection = conn;
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
                    adapter.UpdateCommand = builder.GetUpdateCommand();
                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.DeleteCommand = builder.GetDeleteCommand();

                    adapter.Update(table);
                    MessageBox.Show("Розклад успішно збережено!");
                }

                LoadSchedule();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні розкладу: " + ex.Message);
            }
        }

        private void buttonRefreshSchedule_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            string subjectFilter = comboBoxSubject.SelectedIndex != -1 ? comboBoxSubject.Text : "";
            string dayFilter = comboBoxDay.SelectedIndex != -1 ? comboBoxDay.Text : "";

            DataView dv = new DataView(table);
            string filter = "";

            if (!string.IsNullOrEmpty(subjectFilter))
                filter += $"Предмет = '{subjectFilter}'";
            if (!string.IsNullOrEmpty(dayFilter))
                filter += (filter.Length > 0 ? " AND " : "") + $"`День тижня` = '{dayFilter}'";

            dv.RowFilter = filter;
            dataGridViewSchedule.DataSource = dv;
        }

        private void buttonDeleteScedule_Click(object sender, EventArgs e)
        {
            if (dataGridViewSchedule.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть запис для видалення!");
                return;
            }

            int scheduleId = Convert.ToInt32(dataGridViewSchedule.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Ви впевнені, що хочете видалити цей запис?",
                                "Підтвердження",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM schedule WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", scheduleId);
                        cmd.ExecuteNonQuery();
                    }

                    LoadSchedule();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при видаленні запису: " + ex.Message);
                }
            }
        }

        private void tabPageGroups_Enter(object sender, EventArgs e)
        {
            LoadGroups();
            LoadFilters();
        }

        private void LoadFilters()
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();

                    // Спеціальності
                    MySqlDataAdapter daSpecs = new MySqlDataAdapter("SELECT DISTINCT specialization FROM `groups` ORDER BY specialization;", conn);
                    DataTable dtSpecs = new DataTable();
                    daSpecs.Fill(dtSpecs);

                    comboBoxSpec.Items.Clear();
                    comboBoxSpec.Items.Add("Усі");
                    foreach (DataRow row in dtSpecs.Rows)
                        comboBoxSpec.Items.Add(row["specialization"].ToString());
                    comboBoxSpec.SelectedIndex = 0;

                    // Роки навчання
                    MySqlDataAdapter daYears = new MySqlDataAdapter("SELECT DISTINCT study_year FROM `groups` ORDER BY study_year;", conn);
                    DataTable dtYears = new DataTable();
                    daYears.Fill(dtYears);

                    comboBoxStudyYear.Items.Clear();
                    comboBoxStudyYear.Items.Add("Усі");
                    foreach (DataRow row in dtYears.Rows)
                        comboBoxStudyYear.Items.Add(row["study_year"].ToString());
                    comboBoxStudyYear.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні фільтрів: " + ex.Message);
            }
        }

        // Завантаження груп у таблицю
        private void LoadGroups(string specializationFilter = "", string yearFilter = "")
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    g.id,
                    g.group_code AS 'Назва групи',
                    g.specialization AS 'Спеціальність',
                    g.study_year AS 'Рік навчання'
                FROM `groups` g";

                    // Додаємо фільтри
                    List<string> filters = new List<string>();
                    if (!string.IsNullOrEmpty(specializationFilter))
                        filters.Add("g.specialization = @spec");
                    if (!string.IsNullOrEmpty(yearFilter))
                        filters.Add("g.study_year = @year");

                    if (filters.Count > 0)
                        query += " WHERE " + string.Join(" AND ", filters);

                    query += " ORDER BY g.study_year, g.group_code;";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(specializationFilter))
                        cmd.Parameters.AddWithValue("@spec", specializationFilter);
                    if (!string.IsNullOrEmpty(yearFilter))
                        cmd.Parameters.AddWithValue("@year", yearFilter);

                    adapter = new MySqlDataAdapter(cmd);
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);

                    table = new DataTable();
                    adapter.Fill(table);

                    dataGridViewGroups.DataSource = table;
                    dataGridViewGroups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewGroups.ReadOnly = false;
                    dataGridViewGroups.AllowUserToAddRows = true;
                    dataGridViewGroups.AllowUserToDeleteRows = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні груп: " + ex.Message);
            }

        }

        private void buttonAddGroups_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    adapter.SelectCommand.Connection = conn;
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
                    adapter.UpdateCommand = builder.GetUpdateCommand();
                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.DeleteCommand = builder.GetDeleteCommand();

                    adapter.Update(table);
                }

                MessageBox.Show("Зміни успішно збережено!");
                LoadGroups();
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні груп: " + ex.Message);
            }
        }

        private void buttonDeleteGroups_Click(object sender, EventArgs e)
        {
            if (dataGridViewGroups.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть групу для видалення!");
                return;
            }

            int groupId = Convert.ToInt32(dataGridViewGroups.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Ви впевнені, що хочете видалити цю групу?",
                                "Підтвердження",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM `groups` WHERE id = @id";
                        using (var cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", groupId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Групу видалено!");
                    LoadGroups();
                    LoadFilters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при видаленні групи: " + ex.Message);
                }
            }
        }
        private void buttonrefreshGroups_Click(object sender, EventArgs e)
        {
            LoadGroups();
            LoadFilters();
        }

        private void comboBoxSpec_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBoxStudyYear_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonFilterGroups_Click(object sender, EventArgs e)
        {
            string specFilter = comboBoxSpec.SelectedItem != null && comboBoxSpec.SelectedItem.ToString() != "Усі"
        ? comboBoxSpec.SelectedItem.ToString()
        : "";
            string yearFilter = comboBoxStudyYear.SelectedItem != null && comboBoxStudyYear.SelectedItem.ToString() != "Усі"
                ? comboBoxStudyYear.SelectedItem.ToString()
                : "";

            LoadGroups(specFilter, yearFilter);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

