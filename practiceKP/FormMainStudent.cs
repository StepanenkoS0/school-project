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
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace practiceKP
{
    public partial class FormMainStudent: Form
    {
        private int currentUserId;
        private int studentId;


        public FormMainStudent(int userId, string firstName, string lastName)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            //StyleStudent.ApplyTheme(this);
            currentUserId = userId;
            labelGreeting.Text = $"Ласкаво просимо, {firstName} {lastName}!";

            using (var conn = DB.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT id FROM students WHERE user_id=@uid", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", currentUserId);
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                        studentId = Convert.ToInt32(result);
                    else
                    {
                        MessageBox.Show("❌ Студента для цього користувача не знайдено!");
                        studentId = -1;
                    }
                }
            }

        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            FormSchedule form = new FormSchedule(currentUserId, false);
            form.Show();
        }

        private void FormMainStudent_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonJournal_Click(object sender, EventArgs e)
        {
            FormJournal form = new FormJournal(currentUserId);
            form.Show();
        }

        private void buttonMyCourses_Click(object sender, EventArgs e)
        {
            ShowCourses();
        }

        private void buttonTasks_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();

            // === Вкладки ===
            Button btnTodo = new Button()
            {
                Text = "🟡 Невиконані",
                Font = new Font("Segoe UI", 10),
                Size = new Size(130, 35),
                Location = new Point(10, 10)
            };
            Button btnDone = new Button()
            {
                Text = "🟢 Виконані",
                Font = new Font("Segoe UI", 10),
                Size = new Size(130, 35),
                Location = new Point(150, 10)
            };
            Button btnLate = new Button()
            {
                Text = "🔴 Протерміновані",
                Font = new Font("Segoe UI", 10),
                Size = new Size(150, 35),
                Location = new Point(290, 10)
            };

            panelContent.Controls.Add(btnTodo);
            panelContent.Controls.Add(btnDone);
            panelContent.Controls.Add(btnLate);
            btnTodo.BringToFront();
            btnDone.BringToFront();
            btnLate.BringToFront();

            // === Список завдань ===
            ListView lvTasks = new ListView()
            {
                View = View.Details,
                FullRowSelect = true,
                Location = new Point(10, 60),
                Size = new Size(panelContent.Width - 20, panelContent.Height - 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            lvTasks.Columns.Add("Назва", 250);
            lvTasks.Columns.Add("Дедлайн", 150);
            lvTasks.Columns.Add("Статус", 150);
            panelContent.Controls.Add(lvTasks);

            void LoadTasks(string filter)
            {
                lvTasks.Items.Clear();

                using (MySqlConnection conn = DB.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT t.id, t.title, t.deadline, 
                       COALESCE(st.status, 
                           CASE 
                               WHEN t.deadline < NOW() THEN 'протерміновано' 
                               ELSE 'невиконано' 
                           END) AS status
                       FROM tasks t
                       LEFT JOIN student_tasks st 
                           ON st.task_id = t.id AND st.student_id = @sid";

                    if (filter != "усі")
                        sql += " WHERE COALESCE(st.status, CASE WHEN t.deadline < NOW() THEN 'протерміновано' ELSE 'невиконано' END) = @status";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    if (filter != "усі") cmd.Parameters.AddWithValue("@status", filter);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = reader["title"].ToString();
                            string deadline = Convert.ToDateTime(reader["deadline"]).ToString("yyyy-MM-dd HH:mm");
                            string status = reader["status"].ToString();

                            var item = new ListViewItem(title);
                            item.SubItems.Add(deadline);
                            item.SubItems.Add(status);
                            item.Tag = reader.GetInt32("id");
                            lvTasks.Items.Add(item);
                        }
                    }
                }

                using (MySqlConnection conn2 = DB.GetConnection())
                {
                    conn2.Open();
                    string sqlTests = @"
                    SELECT DISTINCT t.id, t.title, t.deadline,
                        CASE 
                            WHEN st.grade IS NULL THEN 
                                CASE 
                                    WHEN t.deadline < NOW() THEN 'протерміновано'
                                    ELSE 'невиконано'
                                END
                            ELSE 'виконано'
                        END AS status
                    FROM tests t
                    JOIN group_subjects gs ON gs.subject_id = t.subject_id
                    JOIN students s ON s.group_id = gs.group_id
                    LEFT JOIN student_tests st ON st.test_id = t.id AND st.student_id = @sid
                    WHERE s.id = @sid";

                    if (filter != "усі")
                        sqlTests += " AND ( (st.grade IS NULL AND (CASE WHEN t.deadline < NOW() THEN 'протерміновано' ELSE 'невиконано' END) = @status) OR (st.grade IS NOT NULL AND 'виконано' = @status) )";

                    MySqlCommand cmdTests = new MySqlCommand(sqlTests, conn2);
                    cmdTests.Parameters.AddWithValue("@sid", studentId);
                    if (filter != "усі") cmdTests.Parameters.AddWithValue("@status", filter);


                    using (var reader = cmdTests.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = "🧠 " + reader["title"].ToString();
                            string deadline = reader["deadline"] == DBNull.Value ? "" : Convert.ToDateTime(reader["deadline"]).ToString("yyyy-MM-dd HH:mm");
                            string status = reader["status"].ToString();

                            var item = new ListViewItem(title);
                            item.SubItems.Add(deadline);
                            item.SubItems.Add(status);
                            item.Tag = new Tuple<int, bool>(reader.GetInt32("id"), true);
                            lvTasks.Items.Add(item);
                        }
                    }
                }
            }

            lvTasks.DoubleClick += (s, ev) =>
            {
                if (lvTasks.SelectedItems.Count == 0) return;
                var item = lvTasks.SelectedItems[0];

                if (item.Tag is Tuple<int, bool> tag && tag.Item2)
                {
                    // Це тест
                    OpenTestDetails(tag.Item1);
                }
                else if (item.Tag is int taskId)
                {
                    // Це звичайне завдання
                    OpenTaskDetails(taskId);
                }
            };

            btnTodo.Click += (s, ev) => LoadTasks("невиконано");
            btnDone.Click += (s, ev) => LoadTasks("виконано");
            btnLate.Click += (s, ev) => LoadTasks("протерміновано");

            LoadTasks("невиконано");
        }

        private void ShowCourses()
        {
            labelGreeting.Visible = false;
            //labelGreeting.Text = "Ваші предмети:";
            labelGreeting.Visible = false;
            panelContent.Controls.Clear();

            // ListBox для предметів
            ListBox listCourses = new ListBox();
            listCourses.Font = new Font("Segoe UI", 11);
            listCourses.Size = new Size(panelContent.Width - 20, panelContent.Height - 20);
            listCourses.Location = new Point(10, 10);
            listCourses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContent.Controls.Add(listCourses);

            // Підключаємося та дістаємо групу користувача
            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                // 1) дістаємо group_id користувача
                int? groupId = null;
                using (MySqlCommand cmd = new MySqlCommand("SELECT group_id FROM users WHERE id = @uid", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", currentUserId);
                    var res = cmd.ExecuteScalar();
                    if (res != DBNull.Value && res != null)
                        groupId = Convert.ToInt32(res);
                }

                if (groupId == null)
                {
                    MessageBox.Show("У вас не призначена група — зверніться до адміністратора.");
                    return;
                }

                // 2) дістаємо предмети для групи через group_subjects
                string sql = @"SELECT DISTINCT s.id, s.subject_name
                       FROM subjects s
                       JOIN group_subjects gs ON s.id = gs.subject_id
                       WHERE gs.group_id = @gid";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@gid", groupId.Value);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            listCourses.Items.Add("Предмети не знайдено");
                        }
                        else
                        {
                            // Прив'язка DataTable до ListBox, щоб мати id як Value
                            listCourses.DisplayMember = "subject_name";
                            listCourses.ValueMember = "id";
                            listCourses.DataSource = dt;
                        }
                    }
                }
            }

            // Подія при виборі предмета
            listCourses.SelectedIndexChanged += (s, e) =>
            {
                if (listCourses.SelectedItem == null) return;
                // Дістати id вибраного предмету
                DataRowView drv = listCourses.SelectedItem as DataRowView;
                if (drv != null)
                {
                    int subjectId = Convert.ToInt32(drv["id"]);
                    string subjectName = drv["subject_name"].ToString();
                    ShowTasksForCourse(subjectId, subjectName);
                }
            };
        }
        private void ShowTasksForCourse(int subjectId, string subjectName)
        {
            panelContent.Controls.Clear();

            Label lbl = new Label();
            lbl.Text = $"Завдання з курсу: {subjectName}";
            lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lbl.AutoSize = true;
            lbl.Location = new Point(10, 10);
            panelContent.Controls.Add(lbl);

            ListView lv = new ListView();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Location = new Point(10, 50);
            lv.Size = new Size(panelContent.Width - 20, panelContent.Height - 60);
            lv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lv.Columns.Add("Назва", 300);
            lv.Columns.Add("Дедлайн", 150);
            lv.Columns.Add("Опис", 400);
            panelContent.Controls.Add(lv);

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT id, title, description, deadline FROM tasks WHERE subject_id = @sid";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", subjectId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = reader["title"] == DBNull.Value ? "" : reader.GetString("title");
                            string desc = reader["description"] == DBNull.Value ? "" : reader.GetString("description");
                            string deadline = reader["deadline"] == DBNull.Value ? "" : Convert.ToDateTime(reader["deadline"]).ToString("yyyy-MM-dd HH:mm");

                            ListViewItem item = new ListViewItem(title);
                            item.SubItems.Add(deadline);
                            item.SubItems.Add(desc);
                            // збережемо id завдання в Tag для подальших дій (відправка/перегляд)
                            item.Tag = reader.GetInt32("id");
                            lv.Items.Add(item);
                        }
                    }
                }

                lv.Items.Add(new ListViewItem(new string[] { "", "", "" }));
                using (MySqlCommand cmd = new MySqlCommand(
                "SELECT id, title, deadline, description FROM tests WHERE subject_id=@sid", conn))
                {
                    cmd.Parameters.AddWithValue("@sid", subjectId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = reader["title"].ToString();
                            string desc = reader["description"] == DBNull.Value ? "" : reader["description"].ToString();
                            string deadline = reader["deadline"] == DBNull.Value ? "" : Convert.ToDateTime(reader["deadline"]).ToString("yyyy-MM-dd HH:mm");

                            ListViewItem item = new ListViewItem("🧠 " + title);
                            item.SubItems.Add(deadline);
                            item.SubItems.Add(desc);
                            item.Tag = new Tuple<int, bool>(reader.GetInt32("id"), true); // true = тест
                            lv.Items.Add(item);
                        }
                    }
                }

                lv.DoubleClick += (s, e) =>
                {
                    if (lv.SelectedItems.Count == 0) return;
                    var item = lv.SelectedItems[0];

                    if (item.Tag is Tuple<int, bool> tag && tag.Item2)
                    {
                        // Це тест
                        OpenTestDetails(tag.Item1);
                    }
                    else if (item.Tag is int taskId)
                    {
                        // Це звичайне завдання
                        OpenTaskDetails(taskId);
                    }
                };

            }
        }
        private void OpenTestDetails(int testId)
        {
            panelContent.Controls.Clear();
            panelContent.AutoScroll = true;
            panelContent.VerticalScroll.Value = 0;

            using (var conn = DB.GetConnection())
            {
                conn.Open();

                // 1️⃣ Перевіряємо, чи студент вже проходив тест
                string check = "SELECT grade FROM student_tests WHERE student_id=@sid AND test_id=@tid";
                MySqlCommand cmdCheck = new MySqlCommand(check, conn);
                cmdCheck.Parameters.AddWithValue("@sid", studentId);
                cmdCheck.Parameters.AddWithValue("@tid", testId);
                var result = cmdCheck.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    Label lblInfo = new Label()
                    {
                        Text = $"✅ Ви вже пройшли цей тест.\nВаша оцінка: {result} балів",
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = Color.Green,
                        Location = new Point(20, 40),
                        AutoSize = true
                    };
                    panelContent.Controls.Add(lblInfo);
                    return;
                }

                // 2️⃣ Вантажимо питання і відповіді
                string qSql = @"SELECT tq.id AS qid, tq.question_text, ta.id AS aid, ta.answer_text, ta.is_correct
                        FROM test_questions tq
                        JOIN test_answers ta ON ta.question_id = tq.id
                        WHERE tq.test_id=@tid
                        ORDER BY tq.id";
                MySqlCommand cmd = new MySqlCommand(qSql, conn);
                cmd.Parameters.AddWithValue("@tid", testId);

                var questions = new Dictionary<int, (string question, List<(int id, string text, bool correct)> answers)>();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int qid = reader.GetInt32("qid");
                        if (!questions.ContainsKey(qid))
                            questions[qid] = (reader["question_text"].ToString(), new List<(int, string, bool)>());

                        bool correct = Convert.ToBoolean(reader["is_correct"]); // ✅ ось тут заміна
                        questions[qid].answers.Add((reader.GetInt32("aid"), reader["answer_text"].ToString(), correct));
                    }
                }


                // 3️⃣ Показуємо питання
                int top = 20;
                var questionGroups = new List<(int qid, List<RadioButton> radios)>();

                foreach (var q in questions)
                {
                    Panel qPanel = new Panel()
                    {
                        AutoSize = true,
                        Width = panelContent.Width - 40,
                        Location = new Point(10, top)
                    };

                    Label lblQ = new Label()
                    {
                        Text = q.Value.question,
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        AutoSize = true,
                        Location = new Point(5, 5)
                    };
                    qPanel.Controls.Add(lblQ);

                    int y = 30;
                    var radios = new List<RadioButton>();

                    foreach (var a in q.Value.answers)
                    {
                        RadioButton rb = new RadioButton()
                        {
                            Text = a.text,
                            Tag = new Tuple<int, bool>(a.id, a.correct),
                            Location = new Point(20, y),
                            AutoSize = true,
                            Font = new Font("Segoe UI", 10)
                        };
                        qPanel.Controls.Add(rb);
                        radios.Add(rb);
                        y += 25;
                    }

                    panelContent.Controls.Add(qPanel);
                    questionGroups.Add((q.Key, radios));
                    top += y + 10;
                }

                // 4️⃣ Кнопка "Завершити тест"
                Button btnSubmit = new Button()
                {
                    Text = "📤 Завершити тест",
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    BackColor = Color.LightSteelBlue,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(200, 40),
                    Location = new Point(20, top + 10)
                };
                panelContent.Controls.Add(btnSubmit);

                // 🎯 Оцінювання тесту
                btnSubmit.Click += (s, e) =>
                {
                    int total = questionGroups.Count;
                    int correct = 0;

                    foreach (var g in questionGroups)
                    {
                        var chosen = g.radios.FirstOrDefault(r => r.Checked);
                        if (chosen != null)
                        {
                            var tag = (Tuple<int, bool>)chosen.Tag;
                            if (tag.Item2) correct++;
                        }
                    }

                    int grade = correct; // кожне питання = 1 бал
                    int maxPoints = total;

                    MessageBox.Show($"✅ Ви набрали {grade} бал(ів) із {maxPoints}!", "Результат тесту");

                    using (var c2 = DB.GetConnection())
                    {
                        c2.Open();
                        string insert = @"INSERT INTO student_tests (student_id, test_id, grade, submitted_at)
                                  VALUES (@sid, @tid, @g, NOW())
                                  ON DUPLICATE KEY UPDATE grade=@g, submitted_at=NOW()";
                        MySqlCommand save = new MySqlCommand(insert, c2);
                        save.Parameters.AddWithValue("@sid", studentId);
                        save.Parameters.AddWithValue("@tid", testId);
                        save.Parameters.AddWithValue("@g", grade);
                        save.ExecuteNonQuery();
                    }

                    panelContent.Controls.Clear();
                    Label lblResult = new Label()
                    {
                        Text = $"🎉 Ви завершили тест!\nРезультат: {grade} із {maxPoints} балів.",
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = Color.DarkGreen,
                        Location = new Point(20, 40),
                        AutoSize = true
                    };
                    panelContent.Controls.Add(lblResult);
                };
            }
        }


        private void OpenTaskDetails(int taskId)
        {
            panelContent.Controls.Clear();

            Label lblStatus = new Label();
            Label lblFile = new Label();

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT t.title, t.description, t.deadline, st.file_path, st.submission_date 
                       FROM tasks t
                       LEFT JOIN student_tasks st ON st.task_id = t.id AND st.student_id = @sid
                       WHERE t.id = @tid";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tid", taskId);
                cmd.Parameters.AddWithValue("@sid", studentId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string title = reader["title"].ToString();
                        string desc = reader["description"].ToString();
                        DateTime deadline = Convert.ToDateTime(reader["deadline"]);

                        // Назва
                        Label lblTitle = new Label()
                        {
                            Text = title,
                            Font = new Font("Segoe UI", 14, FontStyle.Bold),
                            AutoSize = true,
                            Location = new Point(10, 10)
                        };
                        panelContent.Controls.Add(lblTitle);

                        // Опис
                        Label lblDesc = new Label()
                        {
                            Text = desc,
                            Font = new Font("Segoe UI", 11),
                            AutoSize = true,
                            MaximumSize = new Size(panelContent.Width - 40, 0),
                            Location = new Point(10, 50)
                        };
                        panelContent.Controls.Add(lblDesc);

                        // Дедлайн
                        Label lblDeadline = new Label()
                        {
                            Text = $"Дедлайн: {deadline:yyyy-MM-dd HH:mm}",
                            Font = new Font("Segoe UI", 10, FontStyle.Italic),
                            Location = new Point(10, 130),
                            AutoSize = true
                        };
                        panelContent.Controls.Add(lblDeadline);

                        // Файл (якщо є)
                        string filePath = reader["file_path"] == DBNull.Value ? "" : reader["file_path"].ToString();
                        lblFile.Text = string.IsNullOrEmpty(filePath)
                            ? "Файл: не завантажено"
                            : $"Файл: {System.IO.Path.GetFileName(filePath)}";
                        lblFile.Font = new Font("Segoe UI", 10);
                        lblFile.Location = new Point(10, 160);
                        lblFile.AutoSize = true;
                        panelContent.Controls.Add(lblFile);

                        // Статус
                        string status;
                        if (filePath == "")
                            status = "невиконано";
                        else if (DateTime.Now > deadline)
                            status = "протерміновано";
                        else
                            status = "виконано";

                        lblStatus.Text = $"Статус: {status}";
                        lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                        lblStatus.Location = new Point(10, 190);
                        lblStatus.AutoSize = true;
                        panelContent.Controls.Add(lblStatus);
                    }
                }
            }

            // Кнопка "Завантажити файл"
            Button btnUpload = new Button()
            {
                Text = "📂 Завантажити файл",
                Font = new Font("Segoe UI", 11),
                Size = new Size(250, 40),
                Location = new Point(10, 230)
            };
            btnUpload.Click += (s, e) => UploadTaskFile(taskId, lblFile, lblStatus);
            panelContent.Controls.Add(btnUpload);

            // Кнопка “Позначити як виконано”
            Button btnDone = new Button()
            {
                Text = "✅ Позначити як виконано",
                Font = new Font("Segoe UI", 11),
                Size = new Size(250, 40),
                Location = new Point(10, 280)
            };
            btnDone.Click += (s, e) => MarkTaskAsDone(taskId, lblStatus);
            panelContent.Controls.Add(btnDone);

            // Кнопка “Видалити файл”
            Button btnDelete = new Button()
            {
                Text = "🗑 Видалити файл",
                Font = new Font("Segoe UI", 11),
                Size = new Size(250, 40),
                Location = new Point(10, 330)
            };
            btnDelete.Click += (s, e) => DeleteTaskFile(taskId, lblFile, lblStatus);
            panelContent.Controls.Add(btnDelete);
        }


        private void UploadTaskFile(int taskId, Label lblFile, Label lblStatus)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Всі файли (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                using (MySqlConnection conn = DB.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO student_tasks (student_id, task_id, file_path, submission_date, status) 
                    VALUES (@sid, @tid, @file, NOW(), 'виконано')
                    ON DUPLICATE KEY UPDATE file_path=@file, submission_date=NOW(), status='виконано'";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@file", filePath);
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    cmd.Parameters.AddWithValue("@tid", taskId);
                    cmd.ExecuteNonQuery();
                }

                lblFile.Text = $"Файл: {System.IO.Path.GetFileName(filePath)}";
                lblStatus.Text = "Статус: виконано";
                MessageBox.Show("✅ Файл завантажено!");
                buttonTasks_Click(null, null);

            }
        }


        private void MarkTaskAsDone(int taskId, Label lblStatus)
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                var sql = "UPDATE student_tasks SET status = 'виконано' WHERE student_id = @sid AND task_id = @tid";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sid", studentId);
                cmd.Parameters.AddWithValue("@tid", taskId);
                cmd.ExecuteNonQuery();
            }


            lblStatus.Text = "Статус: виконано";
            MessageBox.Show("✅ Завдання позначено як виконане!");
            buttonTasks_Click(null, null);

        }
        private void DeleteTaskFile(int taskId, Label lblFile, Label lblStatus)
        {
            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE student_tasks SET file_path=NULL WHERE student_id=@sid AND task_id=@tid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@sid",studentId);
                cmd.Parameters.AddWithValue("@tid", taskId);
                cmd.ExecuteNonQuery();
            }

            lblFile.Text = "Файл: не завантажено";
            lblStatus.Text = "Статус: невиконано";
            MessageBox.Show("🗑 Файл видалено!");
        }

        private void buttonHome_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            labelGreeting.Visible = false;
            panelContent.Controls.Add(buttonExit);

            Label lblWelcome = new Label()
            {
                Text = labelGreeting.Text + "\n\n📚 Оберіть вкладку, щоб переглянути ваші курси або завдання.",
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                MaximumSize = new Size(panelContent.Width - 20, 0),
                Location = new Point(20, 20)
            };

            panelContent.Controls.Add(lblWelcome);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
