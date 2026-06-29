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
using System.Diagnostics;
using System.IO;

namespace practiceKP
{
    public partial class FormMainTeacher: Form
    {
        private int currentUserId;

        public FormMainTeacher(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            //Style.ApplyTheme(this);

            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            this.tabPageMain.Enter += new System.EventHandler(this.tabPageMain_Enter);
            this.tabPageJournal.Enter += tabPageJournal_Enter;

            this.tabPageTask.Enter += new System.EventHandler(this.tabPageTask_Enter);
            panelCheckWork.Visible = false;
            panelCheckWork.BringToFront();


        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
             if (tabControl1.SelectedTab.Text == "➕")
            {
                ContextMenuStrip menu = new ContextMenuStrip();

                ToolStripMenuItem createAssignment = new ToolStripMenuItem("Створити завдання");
                ToolStripMenuItem createTest = new ToolStripMenuItem("Створити тест");

                createAssignment.Click += (s, ev) => AddNewTab("Створити завдання");
                createTest.Click += (s, ev) => AddNewTab("Створити тест");

                menu.Items.Add(createAssignment);
                menu.Items.Add(createTest);

                var tabRect = tabControl1.GetTabRect(tabControl1.SelectedIndex);
                menu.Show(tabControl1, tabRect.Location);

                if (tabControl1.TabPages.Count > 1)
                    tabControl1.SelectedIndex = tabControl1.TabPages.Count - 2;
            }
        }

        private void AddNewTab(string title)
        {
            TabPage newTab = new TabPage(title);
            tabControl1.TabPages.Insert(tabControl1.TabPages.Count - 1, newTab);
            tabControl1.SelectedTab = newTab;

            if (title == "Створити завдання")
            {
                SetupCreateAssignmentTab(newTab);
            }
            else if (title == "Створити тест")
            {
                SetupCreateTestTab(newTab);
                //MessageBox.Show("Функція створення тестів не реалізована");
            }
        }

        private void tabPageSchedule_Enter(object sender, EventArgs e)
        {
            tabPageSchedule.Controls.Clear();

            FormSchedule form = new FormSchedule(currentUserId, true);
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            tabPageSchedule.Controls.Add(form);
            form.Show();
        }

        private void tabPageMain_Enter(object sender, EventArgs e)
        {
            tabPageMain.Controls.Clear();
            tabPageMain.Controls.Add(buttonExit);

            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(237, 230, 202)
            };

            Label lblGreeting = new Label
            {
                Text = "Вітаємо, викладачу!",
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
            tabPageMain.Controls.Add(mainPanel);
        }

        private void tabPageJournal_Enter(object sender, EventArgs e)
        {
            LoadTeacherSubjects(comboBoxSubject);

            comboBoxSubject.SelectedIndexChanged += (s, ev) =>
            {
                if (comboBoxSubject.SelectedValue != null)
                {
                    LoadGroupsForSubject(comboBoxGroups, comboBoxSubject.SelectedValue.ToString());
                    LoadTasksForSubject(comboBoxTask, comboBoxSubject.SelectedValue.ToString());
                }
            };

            comboBoxGroups.SelectedIndexChanged += (s, ev) =>
            {
                if (comboBoxGroups.SelectedValue != null &&
                    comboBoxSubject.SelectedValue != null &&
                    comboBoxTask.SelectedValue != null)
                {
                    LoadStudentsAndGrades(
                        dataGridView1,
                        comboBoxGroups.SelectedValue.ToString(),
                        comboBoxSubject.SelectedValue.ToString(),
                        comboBoxTask.SelectedValue.ToString()
                    );
                }
            };

            comboBoxTask.SelectedIndexChanged += (s, ev) =>
            {
                if (comboBoxGroups.SelectedValue != null &&
                    comboBoxSubject.SelectedValue != null &&
                    comboBoxTask.SelectedValue != null)
                {
                    LoadStudentsAndGrades(
                        dataGridView1,
                        comboBoxGroups.SelectedValue.ToString(),
                        comboBoxSubject.SelectedValue.ToString(),
                        comboBoxTask.SelectedValue.ToString()
                    );
                }
            };

            btnSaveGrades.Click += (s, ev) =>
            {
                if (comboBoxGroups.SelectedValue != null &&
                    comboBoxSubject.SelectedValue != null &&
                    comboBoxTask.SelectedValue != null)
                {
                    SaveGrades(
                        dataGridView1,
                        comboBoxGroups.SelectedValue.ToString(),
                        comboBoxSubject.SelectedValue.ToString(),
                        comboBoxTask.SelectedValue.ToString()
                    );
                }
            };
        }

        private void LoadTeacherSubjects(ComboBox combo)
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT s.id, s.subject_name
                    FROM subjects s
                    JOIN teachers_subjects ts ON ts.subject_id = s.id
                    JOIN teachers t ON t.id = ts.teacher_id
                    WHERE t.user_id = @userId;";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                DataTable dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);

                combo.DataSource = dt;
                combo.DisplayMember = "subject_name";
                combo.ValueMember = "id";
            }
        }

        private void LoadGroupsForSubject(ComboBox combo, string subjectId)
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT DISTINCT g.id, g.group_code
                    FROM `groups` g
                    JOIN group_subjects gs ON gs.group_id = g.id
                    JOIN teachers t ON t.id = gs.teacher_id
                    JOIN teachers_subjects ts ON ts.teacher_id = t.id AND ts.subject_id = gs.subject_id
                    WHERE gs.subject_id = @subjectId AND t.user_id = @userId;";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@subjectId", subjectId);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                DataTable dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);

                combo.DataSource = dt;
                combo.DisplayMember = "group_code";
                combo.ValueMember = "id";
            }
        }

        // 🔹 Студенти та оцінки
        private void LoadStudentsAndGrades(DataGridView dgv, string groupId, string subjectId, string taskId)
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT s.id AS student_id,
                           CONCAT(u.last_name, ' ', u.first_name) AS student,
                           st.grade,
                           st.status
                    FROM students s
                    JOIN users u ON u.id = s.user_id
                    LEFT JOIN student_tasks st ON st.student_id = s.id AND st.task_id = @taskId
                    WHERE s.group_id = @groupId;";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@groupId", groupId);
                cmd.Parameters.AddWithValue("@taskId", taskId);

                DataTable dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);

                dgv.Rows.Clear();
                dgv.Columns.Clear();
                dgv.Columns.Add("student", "Студент");
                dgv.Columns.Add("grade", "Оцінка");
                dgv.Columns.Add("status", "Статус");

                foreach (DataRow row in dt.Rows)
                    dgv.Rows.Add(row["student"], row["grade"], row["status"]);
            }
        }

        // 🔹 Збереження оцінок
        private void SaveGrades(DataGridView dgv, string groupId, string subjectId, string taskId)
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();

                string getTSQuery = @"
                    SELECT ts.id 
                    FROM teachers_subjects ts
                    JOIN teachers t ON t.id = ts.teacher_id
                    WHERE t.user_id = @userId AND ts.subject_id = @subjectId;";

                MySqlCommand getTSCmd = new MySqlCommand(getTSQuery, conn);
                getTSCmd.Parameters.AddWithValue("@userId", currentUserId);
                getTSCmd.Parameters.AddWithValue("@subjectId", subjectId);

                object tsObj = getTSCmd.ExecuteScalar();
                if (tsObj == null)
                {
                    MessageBox.Show("⚠️ Не знайдено teacher_subject_id для цього предмета!");
                    return;
                }

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    string studentName = row.Cells["student"].Value?.ToString();
                    string grade = row.Cells["grade"].Value?.ToString();

                    string getIdQuery = @"
                        SELECT s.id FROM students s
                        JOIN users u ON u.id = s.user_id
                        WHERE CONCAT(u.last_name, ' ', u.first_name) = @name
                        LIMIT 1;";

                    MySqlCommand getIdCmd = new MySqlCommand(getIdQuery, conn);
                    getIdCmd.Parameters.AddWithValue("@name", studentName);
                    object result = getIdCmd.ExecuteScalar();

                    if (result != null)
                    {
                        int studentId = Convert.ToInt32(result);

                        string insert = @"
                            INSERT INTO student_tasks (student_id, task_id, grade, submission_date, status)
                            VALUES(@student, @task, @grade, NOW(), 'виконано')
                            ON DUPLICATE KEY UPDATE 
                                grade=@grade, submission_date=NOW(), status='виконано';";

                        MySqlCommand cmd = new MySqlCommand(insert, conn);
                        cmd.Parameters.AddWithValue("@student", studentId);
                        cmd.Parameters.AddWithValue("@task", taskId);
                        cmd.Parameters.AddWithValue("@grade", string.IsNullOrWhiteSpace(grade) ? (object)DBNull.Value : grade.Replace(',', '.'));
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("✅ Оцінки збережено успішно!");
        }

        private void LoadTasksForSubject(ComboBox combo, string subjectId)
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, title FROM tasks WHERE subject_id = @subjectId;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@subjectId", subjectId);

                DataTable dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);

                combo.DataSource = dt;
                combo.DisplayMember = "title";
                combo.ValueMember = "id";
            }
        }




        private void btnDeleteGrade_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null &&
                comboBoxTask.SelectedValue != null)
            {
                string studentName = dataGridView1.CurrentRow.Cells["student"].Value.ToString();

                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        DELETE FROM student_tasks
                        WHERE student_id = (
                            SELECT s.id FROM students s
                            JOIN users u ON u.id = s.user_id
                            WHERE CONCAT(u.last_name, ' ', u.first_name) = @name
                            LIMIT 1
                        )
                        AND task_id = @taskId
                        LIMIT 1;";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", studentName);
                    cmd.Parameters.AddWithValue("@taskId", comboBoxTask.SelectedValue);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("🗑 Оцінку видалено.");

                LoadStudentsAndGrades(
                    dataGridView1,
                    comboBoxGroups.SelectedValue.ToString(),
                    comboBoxSubject.SelectedValue.ToString(),
                    comboBoxTask.SelectedValue.ToString()
                );
            }
        }

        private void tabPageTask_Enter(object sender, EventArgs e)
        {
            panelSubjects.Visible = true;
            panelTasks.Visible = false;
            panelSubmissions.Visible = false;

            panelSubjects.BringToFront();

            LoadTeacherSubjectsList();
        }

        private void LoadTeacherSubjectsList()
        {
            panelSubjects.Controls.Clear();
            panelSubjects.AutoScroll = true;

            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
            SELECT s.id, s.subject_name
            FROM subjects s
            JOIN teachers_subjects ts ON ts.subject_id = s.id
            JOIN teachers t ON t.id = ts.teacher_id
            WHERE t.user_id = @userId;";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                using (var reader = cmd.ExecuteReader())
                {
                    // кнопка "Назад" якщо треба — тут не потрібна для subjects
                    while (reader.Read())
                    {
                        Button btn = new Button();
                        btn.Text = reader["subject_name"].ToString();
                        btn.Tag = Convert.ToInt32(reader["id"]);
                        btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                        btn.Height = 50;
                        btn.Dock = DockStyle.Top;              // <-- ключ: DockTop, автоматична стекова укладка
                        btn.Margin = new Padding(6);           // відступи між кнопками
                        btn.BackColor = Color.LightSteelBlue;
                        btn.FlatStyle = FlatStyle.Flat;

                        btn.Click += (s, ev) =>
                        {
                            int subjectId = (int)((s as Button).Tag);
                            ShowTasksPanel(subjectId);
                        };

                        // додаємо так, щоб остання створена кнопка була вгорі: Add вставляє в кінець,
                        // але Dock = Top робить інверсію — якщо хочеш звичайний порядок, можна Insert(0, btn)
                        panelSubjects.Controls.Add(btn);
                        panelSubjects.Controls.SetChildIndex(btn, 0); // щоб нова кнопка опинялась зверху
                    }
                }
            }
        }

        private void ShowTasksPanel(int subjectId)
        {
            panelSubjects.Visible = false;
            panelTasks.Visible = true;
            panelTasks.BringToFront();

            LoadTasksForSubjectPanel(subjectId);
        }

        private void LoadTasksForSubjectPanel(int subjectId)
        {
            panelTasks.Controls.Clear();
            panelTasks.AutoScroll = true;

            // Додамо "Назад" зверху
            Button btnBack = new Button();
            btnBack.Text = "← Назад до предметів";
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBack.Height = 36;
            btnBack.Dock = DockStyle.Top;
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Click += (s, ev) =>
            {
                panelTasks.Visible = false;
                panelSubjects.Visible = true;
                panelSubjects.BringToFront();
            };
            panelTasks.Controls.Add(btnBack);
            panelTasks.Controls.SetChildIndex(btnBack, 0);

            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
            SELECT id, title, DATE_FORMAT(deadline, '%d.%m.%Y') as due
            FROM tasks
            WHERE subject_id = @subjectId
            ORDER BY id DESC;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@subjectId", subjectId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int taskId = Convert.ToInt32(reader["id"]);
                        string title = reader["title"].ToString();
                        string due = reader["due"] == DBNull.Value ? "" : reader["due"].ToString();

                        // Кнопка завдання
                        Panel taskPanel = new Panel();
                        taskPanel.Height = 70;
                        taskPanel.Dock = DockStyle.Top;
                        taskPanel.Padding = new Padding(8);
                        taskPanel.BackColor = Color.FromArgb(237, 230, 202);

                        Label lblTitle = new Label();
                        lblTitle.Text = title;
                        lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                        lblTitle.AutoSize = false;
                        lblTitle.Dock = DockStyle.Left;
                        lblTitle.Width = 400;

                        Label lblDue = new Label();
                        lblDue.Text = due;
                        lblDue.Font = new Font("Segoe UI", 9);
                        lblDue.AutoSize = true;
                        lblDue.Dock = DockStyle.Right;

                        Button btnOpen = new Button();
                        btnOpen.Text = "Показати подання";
                        btnOpen.Tag = taskId;
                        btnOpen.Dock = DockStyle.Right;
                        btnOpen.Width = 150;
                        btnOpen.Click += (s, ev) =>
                        {
                            int tId = (int)((s as Button).Tag);
                            ShowSubmissionsPanel(tId);
                        };

                        taskPanel.Controls.Add(btnOpen);
                        taskPanel.Controls.Add(lblDue);
                        taskPanel.Controls.Add(lblTitle);

                        // додаємо на панель завдань
                        panelTasks.Controls.Add(taskPanel);
                        panelTasks.Controls.SetChildIndex(taskPanel, 0); // щоб порядок був зверху->вниз від нових до старих
                    }
                }

                string queryTests = @"
            SELECT id, title, DATE_FORMAT(deadline, '%d.%m.%Y') as due
            FROM tests
            WHERE subject_id = @subjectId
            ORDER BY id DESC;";
                MySqlCommand cmd2 = new MySqlCommand(queryTests, conn);
                cmd2.Parameters.AddWithValue("@subjectId", subjectId);

                using (var reader2 = cmd2.ExecuteReader())
                {
                    while (reader2.Read())
                    {
                        int testId = Convert.ToInt32(reader2["id"]);
                        string title = "🧠 " + reader2["title"].ToString();
                        string due = reader2["due"]?.ToString() ?? "";

                        AddTaskPanel(testId, title, due, true);
                    }
                }
            }
           
            
        
        panelTasks.Visible = true;
            panelTasks.BringToFront();
        }
        private void AddTaskPanel(int id, string title, string due, bool isTest)
        {
            Panel taskPanel = new Panel
            {
                Height = 70,
                Dock = DockStyle.Top,
                Padding = new Padding(8),
                BackColor = Color.FromArgb(237, 230, 202)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Left,
                Width = 400
            };

            Label lblDue = new Label
            {
                Text = due,
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Dock = DockStyle.Right
            };

            Button btnOpen = new Button
            {
                Text = isTest ? "Переглянути результати" : "Показати подання",
                Tag = id,
                Dock = DockStyle.Right,
                Width = 170
            };

            if (isTest)
            {
                btnOpen.Click += (s, ev) =>
                {
                    int tId = (int)((s as Button).Tag);
                    ShowTestResults(tId);
                };
            }
            else
            {
                btnOpen.Click += (s, ev) =>
                {
                    int tId = (int)((s as Button).Tag);
                    ShowSubmissionsPanel(tId);
                };
            }

            taskPanel.Controls.Add(btnOpen);
            taskPanel.Controls.Add(lblDue);
            taskPanel.Controls.Add(lblTitle);
            panelTasks.Controls.Add(taskPanel);
            panelTasks.Controls.SetChildIndex(taskPanel, 0);
        }
        private void ShowTestResults(int testId)
        {
            panelTasks.Visible = false;
            panelSubmissions.Visible = true;
            panelSubmissions.BringToFront();
            panelSubmissions.Controls.Clear();

            // Заголовок
            Label header = new Label()
            {
                Text = "Результати тесту",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            panelSubmissions.Controls.Add(header);

            // Назад
            Button btnBack = new Button()
            {
                Text = "← Назад",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(20, 60),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.Click += (s, ev) =>
            {
                panelSubmissions.Visible = false;
                panelTasks.Visible = true;
                panelTasks.BringToFront();
            };
            panelSubmissions.Controls.Add(btnBack);

            int y = 110;

            using (var conn = DB.GetConnection())
            {
                conn.Open();

                // 1️⃣ Отримуємо предмет тесту
                string sqlSubject = @"SELECT subject_id FROM tests WHERE id=@tid";
                MySqlCommand cmdSubject = new MySqlCommand(sqlSubject, conn);
                cmdSubject.Parameters.AddWithValue("@tid", testId);
                int subjectId = Convert.ToInt32(cmdSubject.ExecuteScalar());

                // 2️⃣ Отримуємо ВСІ групи, які мають цей предмет
                string sqlGroups = @"SELECT group_id FROM group_subjects WHERE subject_id=@sid";
                MySqlCommand cmdGroups = new MySqlCommand(sqlGroups, conn);
                cmdGroups.Parameters.AddWithValue("@sid", subjectId);

                List<int> groups = new List<int>();
                using (var r = cmdGroups.ExecuteReader())
                {
                    while (r.Read()) groups.Add(Convert.ToInt32(r["group_id"]));
                }

                if (groups.Count == 0)
                {
                    MessageBox.Show("❌ Немає груп, які вивчають цей предмет.");
                    return;
                }

                // 3️⃣ Отримуємо студентів з цих груп + їх статус тесту
                string sql =
                @"SELECT s.id AS student_id,
                 u.last_name,
                 u.first_name,
                 st.grade,
                 st.submitted_at,
                 t.deadline
          FROM students s
          JOIN users u ON s.user_id = u.id
          LEFT JOIN student_tests st 
               ON st.student_id = s.id AND st.test_id = @tid
          JOIN tests t ON t.id = @tid
          WHERE s.group_id IN (" + string.Join(",", groups) + ")";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tid", testId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int studentId = reader.GetInt32("student_id");
                        string name = $"{reader["last_name"]} {reader["first_name"]}";
                        string gradeStr = reader["grade"] == DBNull.Value ? null : reader["grade"].ToString();

                        DateTime? submitted = reader["submitted_at"] == DBNull.Value
                            ? null
                            : (DateTime?)Convert.ToDateTime(reader["submitted_at"]);

                        DateTime deadline = Convert.ToDateTime(reader["deadline"]);

                        // --- Статус логіка ---
                        string status;
                        Color color;

                        if (gradeStr != null)
                        {
                            status = $"Виконано — {gradeStr} бал(ів)";
                            color = Color.Green;
                        }
                        else if (DateTime.Now > deadline)
                        {
                            status = "Протерміновано";
                            color = Color.Red;
                        }
                        else
                        {
                            status = "Невиконано";
                            color = Color.Gray;
                        }

                        // === Відображення у формі ===
                        Label lbl = new Label()
                        {
                            Text = name,
                            Font = new Font("Segoe UI", 11, FontStyle.Bold),
                            Location = new Point(20, y),
                            AutoSize = true
                        };
                        panelSubmissions.Controls.Add(lbl);

                        Label lblStatus = new Label()
                        {
                            Text = status,
                            Font = new Font("Segoe UI", 10),
                            ForeColor = color,
                            Location = new Point(250, y),
                            AutoSize = true
                        };
                        panelSubmissions.Controls.Add(lblStatus);

                        y += 35;
                    }
                }
            }
        }

        private void ShowSubmissionsPanel(int taskId)
        {
            panelTasks.Visible = false;
            panelSubmissions.Visible = true;
            panelSubmissions.BringToFront();
            panelSubmissions.Controls.Clear();

            // ✅ Кнопка "Назад"
            Button btnBack = new Button();
            btnBack.Text = "← Назад до завдань";
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBack.Size = new Size(200, 40);
            btnBack.Location = new Point(20, 10);
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Click += (s, ev) =>
            {
                panelSubmissions.Visible = false;
                panelTasks.Visible = true;
                panelTasks.BringToFront();
            };
            panelSubmissions.Controls.Add(btnBack);

            // Заголовок
            Label header = new Label();
            header.Text = "Подані роботи:";
            header.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            header.Location = new Point(30, 60);
            header.AutoSize = true;
            panelSubmissions.Controls.Add(header);

            int y = 100;

            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
            SELECT DISTINCT st.id AS student_id, 
                            u.first_name AS name, 
                            u.last_name AS surname, 
                            COALESCE(stt.status, 'невиконано') AS status,
                            stt.submission_date
            FROM students st
            JOIN users u ON st.user_id = u.id
            JOIN group_subjects gs ON gs.group_id = st.group_id
            JOIN tasks t ON gs.subject_id = t.subject_id
            LEFT JOIN student_tasks stt ON st.id = stt.student_id AND t.id = stt.task_id
            WHERE t.id = @taskId;";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@taskId", taskId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string studentName = $"{reader["surname"]} {reader["name"]}";
                        string status = reader["status"].ToString();
                        string date = reader["submission_date"] == DBNull.Value ? "—" :
                                      Convert.ToDateTime(reader["submission_date"]).ToString("dd.MM.yyyy HH:mm");

                        // Ім'я студента
                        Label lblStudent = new Label();
                        lblStudent.Text = studentName;
                        lblStudent.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                        lblStudent.Location = new Point(30, y);
                        lblStudent.AutoSize = true;
                        panelSubmissions.Controls.Add(lblStudent);

                        // Статус
                        Label lblStatus = new Label();
                        lblStatus.Text = $"Статус: {status}";
                        lblStatus.Font = new Font("Segoe UI", 10);
                        lblStatus.ForeColor = status == "виконано" ? Color.Green :
                                              status == "протерміновано" ? Color.Red : Color.Gray;
                        lblStatus.Location = new Point(200, y);
                        lblStatus.AutoSize = true;
                        panelSubmissions.Controls.Add(lblStatus);

                        // Дата
                        Label lblDate = new Label();
                        lblDate.Text = $"Дата: {date}";
                        lblDate.Font = new Font("Segoe UI", 10);
                        lblDate.Location = new Point(340, y);
                        lblDate.AutoSize = true;
                        panelSubmissions.Controls.Add(lblDate);

                        // Кнопка "Перевірити", якщо виконано
                        if (status == "виконано")
                        {
                            Button btnCheck = new Button();
                            btnCheck.Text = "Перевірити";
                            btnCheck.Font = new Font("Segoe UI", 9);
                            btnCheck.Size = new Size(100, 30);
                            btnCheck.Location = new Point(480, y - 3);
                            btnCheck.Tag = reader["student_id"];
                            btnCheck.Click += (s, ev) =>
                            {
                                int studentId = Convert.ToInt32((s as Button).Tag);
                                ShowCheckWorkPanel(studentId, taskId);
                            };
                            panelSubmissions.Controls.Add(btnCheck);
                        }
                        y += 40;
                    }
                }
            }
        }
        private void SetupCheckWorkPanel(int studentId, int taskId)
        {
            panelSubmissions.Visible = false;
            panelCheckWork.Controls.Clear();
            panelCheckWork.Visible = true;
            panelCheckWork.BringToFront();
            panelCheckWork.AutoScroll = true;

            // 🔹 Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Перевірка роботи студента";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            lblTitle.BringToFront();
            panelCheckWork.Controls.Add(lblTitle);

            // 🔹 Ім’я студента
            Label lblStudentName = new Label();
            lblStudentName.Font = new Font("Segoe UI", 12);
            lblStudentName.Location = new Point(20, 70);
            lblStudentName.AutoSize = true;
            panelCheckWork.Controls.Add(lblStudentName);

            // 🔹 Шлях до файлу
            Label lblFilePath = new Label();
            lblFilePath.Font = new Font("Segoe UI", 10);
            lblFilePath.Location = new Point(20, 110);
            lblFilePath.Size = new Size(600, 25);
            panelCheckWork.Controls.Add(lblFilePath);

            // 🔹 Поле для оцінки
            Label lblGrade = new Label();
            lblGrade.Text = "Оцінка:";
            lblGrade.Font = new Font("Segoe UI", 10);
            lblGrade.Location = new Point(20, 160);
            panelCheckWork.Controls.Add(lblGrade);

            TextBox txtGrade = new TextBox();
            txtGrade.Location = new Point(90, 158);
            txtGrade.Width = 100;
            panelCheckWork.Controls.Add(txtGrade);
            txtGrade.BringToFront();

            // 🔹 Кнопка "Відкрити файл"
            Button btnOpen = new Button();
            btnOpen.Text = "Відкрити файл";
            btnOpen.Size = new Size(120, 30);
            btnOpen.Location = new Point(20, 200);
            panelCheckWork.Controls.Add(btnOpen);

            btnOpen.Click += (s, ev) =>
            {
                using (var connection = DB.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT file_path FROM student_tasks WHERE student_id = @sid AND task_id = @tid";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@sid", studentId);
                    command.Parameters.AddWithValue("@tid", taskId);

                    object result = command.ExecuteScalar();
                    if (result != null && File.Exists(result.ToString()))
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                        {
                            FileName = result.ToString(),
                            UseShellExecute = true
                        });
                    }
                    else
                    {
                        MessageBox.Show("Файл не знайдено або не завантажено.");
                    }
                }
            };

            // 🔹 Кнопка "Зберегти оцінку"
            Button btnSaveGrade = new Button();
            btnSaveGrade.Text = "Зберегти оцінку";
            btnSaveGrade.Size = new Size(120, 30);
            btnSaveGrade.Location = new Point(150, 200);
            panelCheckWork.Controls.Add(btnSaveGrade);

            btnSaveGrade.Click += (s, e) =>
            {
                using (var connection = DB.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE student_tasks 
                             SET grade = @grade, status = 'перевірено'
                             WHERE student_id = @student AND task_id = @task;";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@grade", txtGrade.Text);
                    command.Parameters.AddWithValue("@student", studentId);
                    command.Parameters.AddWithValue("@task", taskId);
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Оцінку збережено!");
                panelCheckWork.Visible = false;
                panelSubmissions.Visible = true;
                ShowSubmissionsPanel(taskId);
            };
            //panelCheckWork.Controls.Add(btnSaveGrade);

            // 🔹 Кнопка "Назад"
            Button btnBack = new Button();
            btnBack.Text = "← Назад";
            btnBack.Location = new Point(20, 250);
            btnBack.Click += (s, e) =>
            {
                panelCheckWork.Visible = false;
                panelSubmissions.Visible = true;
                panelSubmissions.BringToFront();
            };
            panelCheckWork.Controls.Add(btnBack);

            // 🔹 Завантаження даних про студента та його роботу
            using (var connection = DB.GetConnection())
            {
                connection.Open();
                string query = @"
            SELECT CONCAT(u.last_name, ' ', u.first_name) AS full_name,
                   st.file_path,
                   st.grade
            FROM students s
            JOIN users u ON u.id = s.user_id
            LEFT JOIN student_tasks st ON st.student_id = s.id AND st.task_id = @task
            WHERE s.id = @student;";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@student", studentId);
                command.Parameters.AddWithValue("@task", taskId);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblStudentName.Text = "Студент: " + reader["full_name"].ToString();
                        lblFilePath.Text = "Файл: " + (reader["file_path"] == DBNull.Value ? "— немає файлу —" : reader["file_path"].ToString());
                        txtGrade.Text = reader["grade"] == DBNull.Value ? "" : reader["grade"].ToString();
                    }
                }
            }
        }
        private void ShowCheckWorkPanel(int studentId, int taskId)
        {
            panelSubmissions.Visible = false;
            panelCheckWork.Visible = true;
            panelCheckWork.BringToFront();

            SetupCheckWorkPanel(studentId, taskId);
        }

        private void SetupCreateAssignmentTab(TabPage tab)
        {
            tab.Controls.Clear();
            tab.AutoScroll = true; // дозволяє прокручувати, якщо вікно маленьке

            int leftLabel = 30;
            int leftControl = 160;
            int top = 30;
            int spacing = 40;

            // 🔹 Предмет
            Label lblSubject = new Label();
            lblSubject.Text = "Предмет:";
            lblSubject.Location = new Point(leftLabel, top);
            tab.Controls.Add(lblSubject);

            ComboBox comboSubjects = new ComboBox();
            comboSubjects.Location = new Point(leftControl, top - 5);
            comboSubjects.Width = 300;
            tab.Controls.Add(comboSubjects);

            // Завантаження предметів викладача
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
            SELECT s.id, s.subject_name
            FROM subjects s
            JOIN teachers_subjects ts ON ts.subject_id = s.id
            JOIN teachers t ON t.id = ts.teacher_id
            WHERE t.user_id = @userId;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                DataTable dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);

                comboSubjects.DataSource = dt;
                comboSubjects.DisplayMember = "subject_name";
                comboSubjects.ValueMember = "id";
            }

            // 🔹 Назва завдання
            top += spacing;
            Label lblTitle = new Label();
            lblTitle.Text = "Назва завдання:";
            lblTitle.Location = new Point(leftLabel, top);
            tab.Controls.Add(lblTitle);

            TextBox txtTitle = new TextBox();
            txtTitle.Location = new Point(leftControl, top - 5);
            txtTitle.Width = 300;
            tab.Controls.Add(txtTitle);

            // 🔹 Опис
            top += spacing;
            Label lblDesc = new Label();
            lblDesc.Text = "Опис:";
            lblDesc.Location = new Point(leftLabel, top);
            tab.Controls.Add(lblDesc);

            TextBox txtDesc = new TextBox();
            txtDesc.Location = new Point(leftControl, top - 5);
            txtDesc.Multiline = true;
            txtDesc.Size = new Size(300, 80);
            tab.Controls.Add(txtDesc);

            // 🔹 Дедлайн
            top += 100; // бо textarea займає більше місця
            Label lblDeadline = new Label();
            lblDeadline.Text = "Дедлайн:";
            lblDeadline.Location = new Point(leftLabel, top);
            tab.Controls.Add(lblDeadline);

            DateTimePicker deadlinePicker = new DateTimePicker();
            deadlinePicker.Location = new Point(leftControl, top - 5);
            deadlinePicker.Format = DateTimePickerFormat.Custom;
            deadlinePicker.CustomFormat = "yyyy-MM-dd HH:mm";
            tab.Controls.Add(deadlinePicker);

            // 🔹 Файл
            top += spacing;
            Label lblFile = new Label();
            lblFile.Text = "Файл:";
            lblFile.Location = new Point(leftLabel, top);
            tab.Controls.Add(lblFile);

            TextBox txtFilePath = new TextBox();
            txtFilePath.Location = new Point(leftControl, top - 5);
            txtFilePath.Width = 220;
            tab.Controls.Add(txtFilePath);

            Button btnBrowse = new Button();
            btnBrowse.Text = "Обрати...";
            btnBrowse.Size = new Size(80, 25);
            btnBrowse.Location = new Point(leftControl + 230, top - 7);
            btnBrowse.Click += (s, e) =>
            {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                }
            };
            tab.Controls.Add(btnBrowse);

            // 🔹 Кнопка створення
            top += spacing + 10;
            Button btnCreate = new Button();
            btnCreate.Text = "Створити";
            btnCreate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCreate.Size = new Size(140, 35);
            btnCreate.Location = new Point(leftControl, top);
            btnCreate.BackColor = Color.LightSteelBlue;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Cursor = Cursors.Hand;

            btnCreate.Click += (s, e) =>
            {
                if (comboSubjects.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть предмет!");
                    return;
                }

                string title = txtTitle.Text.Trim();
                string desc = txtDesc.Text.Trim();
                string filePath = txtFilePath.Text.Trim();
                string deadline = deadlinePicker.Value.ToString("yyyy-MM-dd HH:mm:ss");
                int subjectId = Convert.ToInt32(comboSubjects.SelectedValue);

                if (string.IsNullOrEmpty(title))
                {
                    MessageBox.Show("Введіть назву завдання!");
                    return;
                }

                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO tasks (subject_id, title, description, file_path, deadline)
                             VALUES (@subject_id, @title, @desc, @file, @deadline);";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@subject_id", subjectId);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrEmpty(desc) ? (object)DBNull.Value : desc);
                    cmd.Parameters.AddWithValue("@file", string.IsNullOrEmpty(filePath) ? (object)DBNull.Value : filePath);
                    cmd.Parameters.AddWithValue("@deadline", deadline);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Завдання успішно створено!");
                txtTitle.Clear();
                txtDesc.Clear();
                txtFilePath.Clear();
            };

            tab.Controls.Add(btnCreate);

            // 🔹 Кнопка "Назад"
            Button btnBack = new Button();
            btnBack.Text = "← Назад";
            btnBack.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btnBack.Size = new Size(140, 35);
            btnBack.Location = new Point(320, top); // поруч із кнопкою "Створити"
            btnBack.BackColor = Color.Gainsboro;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) =>
            {
                // Просто видаляє вкладку
                tabControl1.TabPages.Remove(tab);
            };
            tab.Controls.Add(btnBack);

        }

        private void SetupCreateTestTab(TabPage tab)
        {
            tab.Controls.Clear();
            tab.AutoScroll = true;

            int leftLabel = 30;
            int leftControl = 160;
            int top = 30;
            int spacing = 40;

            // 🔹 Предмет
            Label lblSubject = new Label { Text = "Предмет:", Location = new Point(leftLabel, top) };
            tab.Controls.Add(lblSubject);

            ComboBox comboSubjects = new ComboBox { Location = new Point(leftControl, top - 5), Width = 300 };
            tab.Controls.Add(comboSubjects);

            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"
            SELECT s.id, s.subject_name
            FROM subjects s
            JOIN teachers_subjects ts ON ts.subject_id = s.id
            JOIN teachers t ON t.id = ts.teacher_id
            WHERE t.user_id = @userId;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", currentUserId);
                DataTable dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);
                comboSubjects.DataSource = dt;
                comboSubjects.DisplayMember = "subject_name";
                comboSubjects.ValueMember = "id";
            }

            // 🔹 Назва тесту
            top += spacing;
            Label lblTitle = new Label { Text = "Назва тесту:", Location = new Point(leftLabel, top) };
            tab.Controls.Add(lblTitle);

            TextBox txtTitle = new TextBox { Location = new Point(leftControl, top - 5), Width = 300 };
            tab.Controls.Add(txtTitle);

            // 🔹 Дедлайн
            top += spacing;
            Label lblDeadline = new Label { Text = "Дедлайн:", Location = new Point(leftLabel, top) };
            tab.Controls.Add(lblDeadline);

            DateTimePicker dpDeadline = new DateTimePicker
            {
                Location = new Point(leftControl, top - 5),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm"
            };
            tab.Controls.Add(dpDeadline);

            // 🔹 Кнопка додати питання
            top += spacing + 10;
            Button btnAddQuestion = new Button
            {
                Text = "➕ Додати питання",
                Location = new Point(leftControl, top),
                Size = new Size(160, 35),
                BackColor = Color.LightSteelBlue,
                FlatStyle = FlatStyle.Flat
            };
            tab.Controls.Add(btnAddQuestion);

            // Панель для питань
            Panel panelQuestions = new Panel
            {
                Location = new Point(leftLabel, top + 50),
                Width = 800,
                Height = 400,
                AutoScroll = true,
                BackColor = Color.FromArgb(237, 230, 202)
            };
            tab.Controls.Add(panelQuestions);

            // 🔹 Кнопка збереження тесту
            Button btnSave = new Button
            {
                Text = "💾 Зберегти тест",
                Location = new Point(leftControl, top + 480),
                Size = new Size(160, 35),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat
            };
            tab.Controls.Add(btnSave);

            btnAddQuestion.Click += (s, e) =>
            {
                Panel qPanel = new Panel
                {
                    Width = 750,
                    Height = 210,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(237, 230, 202),
                    Padding = new Padding(0, 5, 0, 0) 
                };

                // --- ПИТАННЯ ---
                Label lblQ = new Label
                {
                    Text = "Питання:",
                    Location = new Point(10, 12),
                    AutoSize = true
                };
                TextBox txtQ = new TextBox
                {
                    Location = new Point(90, 8),
                    Width = 530,
                    BorderStyle = BorderStyle.FixedSingle
                };

                // --- КНОПКА ВИДАЛЕННЯ ---
                Button btnRemove = new Button
                {
                    Text = "🗑",
                    Font = new Font("Segoe UI", 10, FontStyle.Regular),
                    BackColor = Color.LightCoral,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(35, 30),
                    Location = new Point(700, 8)
                };
                btnRemove.Click += (s2, e2) =>
                {
                    panelQuestions.Controls.Remove(qPanel);
                    qPanel.Dispose();
                };

                qPanel.Controls.Add(lblQ);
                qPanel.Controls.Add(txtQ);
                qPanel.Controls.Add(btnRemove);

                // --- ВАРІАНТИ ВІДПОВІДЕЙ ---
                int y = 50;
                for (int i = 0; i < 4; i++)
                {
                    RadioButton rb = new RadioButton
                    {
                        Location = new Point(10, y + 6),
                        Tag = i,
                        AutoSize = false,
                        Width = 20, 
                        Height = 20
                    };
                    TextBox txtA = new TextBox
                    {
                        Location = new Point(rb.Right + 5, y + 2), 
                        Width = 680, 
                        Height = 27,
                        //BackColor = Color.Yellow,
                        Font = new Font("Segoe UI", 10),
                        Tag = $"A{i}"
                    };
                    qPanel.Controls.Add(rb);
                    qPanel.Controls.Add(txtA);
                    y += 38;
                }

                qPanel.Margin = new Padding(8);
                qPanel.Top = panelQuestions.Controls.Count * (qPanel.Height + 10);
                panelQuestions.Controls.Add(qPanel);
            };

            btnSave.Click += (s, e) =>
            {
                if (comboSubjects.SelectedValue == null || string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Оберіть предмет і введіть назву тесту!");
                    return;
                }

                int subjectId = Convert.ToInt32(comboSubjects.SelectedValue);
                string title = txtTitle.Text.Trim();
                DateTime deadline = dpDeadline.Value;

                using (var conn = DB.GetConnection())
                {
                    conn.Open();
                    MySqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        // --- створюємо тест ---
                        string insertTest = "INSERT INTO tests (subject_id, title, deadline) VALUES (@s, @t, @d)";
                        MySqlCommand cmdTest = new MySqlCommand(insertTest, conn, tran);
                        cmdTest.Parameters.AddWithValue("@s", subjectId);
                        cmdTest.Parameters.AddWithValue("@t", title);
                        cmdTest.Parameters.AddWithValue("@d", deadline);
                        cmdTest.ExecuteNonQuery();
                        int testId = (int)cmdTest.LastInsertedId;

                        // --- зберігаємо питання ---
                        foreach (Panel qPanel in panelQuestions.Controls)
                        {
                            TextBox txtQ = qPanel.Controls.OfType<TextBox>().First();
                            string qText = txtQ.Text.Trim();
                            if (string.IsNullOrEmpty(qText)) continue;

                            MySqlCommand cmdQ = new MySqlCommand("INSERT INTO test_questions (test_id, question_text) VALUES (@t, @q)", conn, tran);
                            cmdQ.Parameters.AddWithValue("@t", testId);
                            cmdQ.Parameters.AddWithValue("@q", qText);
                            cmdQ.ExecuteNonQuery();
                            int qId = (int)cmdQ.LastInsertedId;

                            // --- зберігаємо відповіді ---
                            var answers = qPanel.Controls.OfType<TextBox>().Where(tb => tb != txtQ).OrderBy(tb => tb.Tag).ToList();
                            var radios = qPanel.Controls.OfType<RadioButton>().OrderBy(r => (int)r.Tag).ToList();

                            for (int i = 0; i < answers.Count; i++)
                            {
                                string aText = answers[i].Text.Trim();
                                if (string.IsNullOrEmpty(aText)) continue;

                                bool isCorrect = radios[i].Checked;

                                MySqlCommand cmdA = new MySqlCommand(
                                    "INSERT INTO test_answers (question_id, answer_text, is_correct) VALUES (@q, @a, @c)",
                                    conn, tran);
                                cmdA.Parameters.AddWithValue("@q", qId);
                                cmdA.Parameters.AddWithValue("@a", aText);
                                cmdA.Parameters.AddWithValue("@c", isCorrect ? 1 : 0);
                                cmdA.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show("✅ Тест успішно створено!");
                        tab.Controls.Clear();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Помилка: " + ex.Message);
                    }
                }
            };

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}


