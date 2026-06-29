namespace practiceKP
{
    partial class FormMainAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabPageSubjects = new System.Windows.Forms.TabPage();
            this.comboBoxSubjects = new System.Windows.Forms.ComboBox();
            this.comboBoxTeachers = new System.Windows.Forms.ComboBox();
            this.buttonDeleteJoin = new System.Windows.Forms.Button();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.buttonJoin = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.tabPageGroups = new System.Windows.Forms.TabPage();
            this.buttonFilterGroups = new System.Windows.Forms.Button();
            this.comboBoxStudyYear = new System.Windows.Forms.ComboBox();
            this.comboBoxSpec = new System.Windows.Forms.ComboBox();
            this.dataGridViewGroups = new System.Windows.Forms.DataGridView();
            this.buttonrefreshGroups = new System.Windows.Forms.Button();
            this.buttonDeleteGroups = new System.Windows.Forms.Button();
            this.buttonAddGroups = new System.Windows.Forms.Button();
            this.tabPageSchedule = new System.Windows.Forms.TabPage();
            this.buttonFilter = new System.Windows.Forms.Button();
            this.comboBoxSubject = new System.Windows.Forms.ComboBox();
            this.comboBoxDay = new System.Windows.Forms.ComboBox();
            this.buttonRefreshSchedule = new System.Windows.Forms.Button();
            this.buttonDeleteScedule = new System.Windows.Forms.Button();
            this.dataGridViewSchedule = new System.Windows.Forms.DataGridView();
            this.buttonSaveSchedule = new System.Windows.Forms.Button();
            this.tabPageUsers = new System.Windows.Forms.TabPage();
            this.comboBoxRoles = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.tabPageHome = new System.Windows.Forms.TabPage();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.buttonExit = new System.Windows.Forms.Button();
            this.tabPageSubjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.tabPageGroups.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGroups)).BeginInit();
            this.tabPageSchedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSchedule)).BeginInit();
            this.tabPageUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPageHome.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPageSubjects
            // 
            this.tabPageSubjects.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.tabPageSubjects.Controls.Add(this.comboBoxSubjects);
            this.tabPageSubjects.Controls.Add(this.comboBoxTeachers);
            this.tabPageSubjects.Controls.Add(this.buttonDeleteJoin);
            this.tabPageSubjects.Controls.Add(this.dataGridView3);
            this.tabPageSubjects.Controls.Add(this.buttonJoin);
            this.tabPageSubjects.Controls.Add(this.buttonDelete);
            this.tabPageSubjects.Controls.Add(this.buttonRefresh);
            this.tabPageSubjects.Controls.Add(this.buttonSave);
            this.tabPageSubjects.Controls.Add(this.dataGridView2);
            this.tabPageSubjects.Location = new System.Drawing.Point(4, 25);
            this.tabPageSubjects.Name = "tabPageSubjects";
            this.tabPageSubjects.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSubjects.Size = new System.Drawing.Size(792, 421);
            this.tabPageSubjects.TabIndex = 3;
            this.tabPageSubjects.Text = "Предмети";
            this.tabPageSubjects.Enter += new System.EventHandler(this.tabPageSubjects_Enter);
            // 
            // comboBoxSubjects
            // 
            this.comboBoxSubjects.FormattingEnabled = true;
            this.comboBoxSubjects.Location = new System.Drawing.Point(574, 24);
            this.comboBoxSubjects.Name = "comboBoxSubjects";
            this.comboBoxSubjects.Size = new System.Drawing.Size(149, 24);
            this.comboBoxSubjects.TabIndex = 13;
            // 
            // comboBoxTeachers
            // 
            this.comboBoxTeachers.FormattingEnabled = true;
            this.comboBoxTeachers.Location = new System.Drawing.Point(375, 24);
            this.comboBoxTeachers.Name = "comboBoxTeachers";
            this.comboBoxTeachers.Size = new System.Drawing.Size(178, 24);
            this.comboBoxTeachers.TabIndex = 12;
            // 
            // buttonDeleteJoin
            // 
            this.buttonDeleteJoin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(198)))), ((int)(((byte)(212)))));
            this.buttonDeleteJoin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteJoin.Location = new System.Drawing.Point(635, 373);
            this.buttonDeleteJoin.Name = "buttonDeleteJoin";
            this.buttonDeleteJoin.Size = new System.Drawing.Size(154, 38);
            this.buttonDeleteJoin.TabIndex = 10;
            this.buttonDeleteJoin.Text = "Видалити зв\'язок";
            this.buttonDeleteJoin.UseVisualStyleBackColor = false;
            this.buttonDeleteJoin.Click += new System.EventHandler(this.buttonDeleteJoin_Click);
            // 
            // dataGridView3
            // 
            this.dataGridView3.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(375, 62);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(414, 305);
            this.dataGridView3.TabIndex = 9;
            // 
            // buttonJoin
            // 
            this.buttonJoin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(230)))), ((int)(((byte)(181)))));
            this.buttonJoin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonJoin.Location = new System.Drawing.Point(375, 373);
            this.buttonJoin.Name = "buttonJoin";
            this.buttonJoin.Size = new System.Drawing.Size(121, 37);
            this.buttonJoin.TabIndex = 8;
            this.buttonJoin.Text = "Призначити";
            this.buttonJoin.UseVisualStyleBackColor = false;
            this.buttonJoin.Click += new System.EventHandler(this.buttonJoin_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(198)))), ((int)(((byte)(212)))));
            this.buttonDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDelete.Location = new System.Drawing.Point(249, 375);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(120, 38);
            this.buttonDelete.TabIndex = 7;
            this.buttonDelete.Text = "Видалити";
            this.buttonDelete.UseVisualStyleBackColor = false;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRefresh.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.buttonRefresh.Location = new System.Drawing.Point(741, 6);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(45, 50);
            this.buttonRefresh.TabIndex = 6;
            this.buttonRefresh.Text = "🔁";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(230)))), ((int)(((byte)(181)))));
            this.buttonSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSave.Location = new System.Drawing.Point(10, 375);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(119, 38);
            this.buttonSave.TabIndex = 5;
            this.buttonSave.Text = "Зберегти";
            this.buttonSave.UseVisualStyleBackColor = false;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(3, 62);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(366, 305);
            this.dataGridView2.TabIndex = 0;
            // 
            // tabPageGroups
            // 
            this.tabPageGroups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.tabPageGroups.Controls.Add(this.buttonFilterGroups);
            this.tabPageGroups.Controls.Add(this.comboBoxStudyYear);
            this.tabPageGroups.Controls.Add(this.comboBoxSpec);
            this.tabPageGroups.Controls.Add(this.dataGridViewGroups);
            this.tabPageGroups.Controls.Add(this.buttonrefreshGroups);
            this.tabPageGroups.Controls.Add(this.buttonDeleteGroups);
            this.tabPageGroups.Controls.Add(this.buttonAddGroups);
            this.tabPageGroups.Location = new System.Drawing.Point(4, 25);
            this.tabPageGroups.Name = "tabPageGroups";
            this.tabPageGroups.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGroups.Size = new System.Drawing.Size(792, 421);
            this.tabPageGroups.TabIndex = 2;
            this.tabPageGroups.Text = "Групи";
            this.tabPageGroups.Enter += new System.EventHandler(this.tabPageGroups_Enter);
            // 
            // buttonFilterGroups
            // 
            this.buttonFilterGroups.BackColor = System.Drawing.Color.AliceBlue;
            this.buttonFilterGroups.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFilterGroups.Location = new System.Drawing.Point(667, 6);
            this.buttonFilterGroups.Name = "buttonFilterGroups";
            this.buttonFilterGroups.Size = new System.Drawing.Size(117, 41);
            this.buttonFilterGroups.TabIndex = 12;
            this.buttonFilterGroups.Text = "Фільтрувати";
            this.buttonFilterGroups.UseVisualStyleBackColor = false;
            this.buttonFilterGroups.Click += new System.EventHandler(this.buttonFilterGroups_Click);
            // 
            // comboBoxStudyYear
            // 
            this.comboBoxStudyYear.FormattingEnabled = true;
            this.comboBoxStudyYear.Location = new System.Drawing.Point(570, 15);
            this.comboBoxStudyYear.Name = "comboBoxStudyYear";
            this.comboBoxStudyYear.Size = new System.Drawing.Size(73, 24);
            this.comboBoxStudyYear.TabIndex = 11;
            this.comboBoxStudyYear.SelectedIndexChanged += new System.EventHandler(this.comboBoxStudyYear_SelectedIndexChanged);
            // 
            // comboBoxSpec
            // 
            this.comboBoxSpec.FormattingEnabled = true;
            this.comboBoxSpec.Location = new System.Drawing.Point(409, 15);
            this.comboBoxSpec.Name = "comboBoxSpec";
            this.comboBoxSpec.Size = new System.Drawing.Size(132, 24);
            this.comboBoxSpec.TabIndex = 10;
            this.comboBoxSpec.SelectedIndexChanged += new System.EventHandler(this.comboBoxSpec_SelectedIndexChanged);
            // 
            // dataGridViewGroups
            // 
            this.dataGridViewGroups.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.dataGridViewGroups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewGroups.Location = new System.Drawing.Point(8, 53);
            this.dataGridViewGroups.Name = "dataGridViewGroups";
            this.dataGridViewGroups.RowHeadersWidth = 51;
            this.dataGridViewGroups.RowTemplate.Height = 24;
            this.dataGridViewGroups.Size = new System.Drawing.Size(781, 365);
            this.dataGridViewGroups.TabIndex = 9;
            // 
            // buttonrefreshGroups
            // 
            this.buttonrefreshGroups.BackColor = System.Drawing.Color.LightBlue;
            this.buttonrefreshGroups.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonrefreshGroups.Location = new System.Drawing.Point(254, 6);
            this.buttonrefreshGroups.Name = "buttonrefreshGroups";
            this.buttonrefreshGroups.Size = new System.Drawing.Size(117, 41);
            this.buttonrefreshGroups.TabIndex = 8;
            this.buttonrefreshGroups.Text = "Оновити";
            this.buttonrefreshGroups.UseVisualStyleBackColor = false;
            this.buttonrefreshGroups.Click += new System.EventHandler(this.buttonrefreshGroups_Click);
            // 
            // buttonDeleteGroups
            // 
            this.buttonDeleteGroups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(198)))), ((int)(((byte)(212)))));
            this.buttonDeleteGroups.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteGroups.Location = new System.Drawing.Point(131, 6);
            this.buttonDeleteGroups.Name = "buttonDeleteGroups";
            this.buttonDeleteGroups.Size = new System.Drawing.Size(117, 41);
            this.buttonDeleteGroups.TabIndex = 7;
            this.buttonDeleteGroups.Text = "Видалити";
            this.buttonDeleteGroups.UseVisualStyleBackColor = false;
            this.buttonDeleteGroups.Click += new System.EventHandler(this.buttonDeleteGroups_Click);
            // 
            // buttonAddGroups
            // 
            this.buttonAddGroups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(230)))), ((int)(((byte)(181)))));
            this.buttonAddGroups.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddGroups.Location = new System.Drawing.Point(8, 6);
            this.buttonAddGroups.Name = "buttonAddGroups";
            this.buttonAddGroups.Size = new System.Drawing.Size(117, 41);
            this.buttonAddGroups.TabIndex = 6;
            this.buttonAddGroups.Text = "Зберегти";
            this.buttonAddGroups.UseVisualStyleBackColor = false;
            this.buttonAddGroups.Click += new System.EventHandler(this.buttonAddGroups_Click);
            // 
            // tabPageSchedule
            // 
            this.tabPageSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.tabPageSchedule.Controls.Add(this.buttonFilter);
            this.tabPageSchedule.Controls.Add(this.comboBoxSubject);
            this.tabPageSchedule.Controls.Add(this.comboBoxDay);
            this.tabPageSchedule.Controls.Add(this.buttonRefreshSchedule);
            this.tabPageSchedule.Controls.Add(this.buttonDeleteScedule);
            this.tabPageSchedule.Controls.Add(this.dataGridViewSchedule);
            this.tabPageSchedule.Controls.Add(this.buttonSaveSchedule);
            this.tabPageSchedule.Location = new System.Drawing.Point(4, 25);
            this.tabPageSchedule.Name = "tabPageSchedule";
            this.tabPageSchedule.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSchedule.Size = new System.Drawing.Size(792, 421);
            this.tabPageSchedule.TabIndex = 1;
            this.tabPageSchedule.Text = "Розклад";
            this.tabPageSchedule.Enter += new System.EventHandler(this.tabPageSchedule_Enter);
            // 
            // buttonFilter
            // 
            this.buttonFilter.BackColor = System.Drawing.Color.AliceBlue;
            this.buttonFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFilter.Location = new System.Drawing.Point(641, 6);
            this.buttonFilter.Name = "buttonFilter";
            this.buttonFilter.Size = new System.Drawing.Size(131, 41);
            this.buttonFilter.TabIndex = 8;
            this.buttonFilter.Text = "Фільтрувати";
            this.buttonFilter.UseVisualStyleBackColor = false;
            this.buttonFilter.Click += new System.EventHandler(this.buttonFilter_Click);
            // 
            // comboBoxSubject
            // 
            this.comboBoxSubject.FormattingEnabled = true;
            this.comboBoxSubject.Location = new System.Drawing.Point(504, 15);
            this.comboBoxSubject.Name = "comboBoxSubject";
            this.comboBoxSubject.Size = new System.Drawing.Size(121, 24);
            this.comboBoxSubject.TabIndex = 7;
            // 
            // comboBoxDay
            // 
            this.comboBoxDay.FormattingEnabled = true;
            this.comboBoxDay.Location = new System.Drawing.Point(377, 15);
            this.comboBoxDay.Name = "comboBoxDay";
            this.comboBoxDay.Size = new System.Drawing.Size(121, 24);
            this.comboBoxDay.TabIndex = 6;
            // 
            // buttonRefreshSchedule
            // 
            this.buttonRefreshSchedule.BackColor = System.Drawing.Color.LightSteelBlue;
            this.buttonRefreshSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRefreshSchedule.Location = new System.Drawing.Point(254, 6);
            this.buttonRefreshSchedule.Name = "buttonRefreshSchedule";
            this.buttonRefreshSchedule.Size = new System.Drawing.Size(117, 41);
            this.buttonRefreshSchedule.TabIndex = 5;
            this.buttonRefreshSchedule.Text = "Оновити";
            this.buttonRefreshSchedule.UseVisualStyleBackColor = false;
            this.buttonRefreshSchedule.Click += new System.EventHandler(this.buttonRefreshSchedule_Click);
            // 
            // buttonDeleteScedule
            // 
            this.buttonDeleteScedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(198)))), ((int)(((byte)(212)))));
            this.buttonDeleteScedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteScedule.Location = new System.Drawing.Point(131, 6);
            this.buttonDeleteScedule.Name = "buttonDeleteScedule";
            this.buttonDeleteScedule.Size = new System.Drawing.Size(117, 41);
            this.buttonDeleteScedule.TabIndex = 4;
            this.buttonDeleteScedule.Text = "Видалити";
            this.buttonDeleteScedule.UseVisualStyleBackColor = false;
            this.buttonDeleteScedule.Click += new System.EventHandler(this.buttonDeleteScedule_Click);
            // 
            // dataGridViewSchedule
            // 
            this.dataGridViewSchedule.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.dataGridViewSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSchedule.Location = new System.Drawing.Point(3, 53);
            this.dataGridViewSchedule.Name = "dataGridViewSchedule";
            this.dataGridViewSchedule.RowHeadersWidth = 51;
            this.dataGridViewSchedule.RowTemplate.Height = 24;
            this.dataGridViewSchedule.Size = new System.Drawing.Size(789, 365);
            this.dataGridViewSchedule.TabIndex = 3;
            // 
            // buttonSaveSchedule
            // 
            this.buttonSaveSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(230)))), ((int)(((byte)(181)))));
            this.buttonSaveSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSaveSchedule.Location = new System.Drawing.Point(8, 6);
            this.buttonSaveSchedule.Name = "buttonSaveSchedule";
            this.buttonSaveSchedule.Size = new System.Drawing.Size(117, 41);
            this.buttonSaveSchedule.TabIndex = 0;
            this.buttonSaveSchedule.Text = "Зберегти";
            this.buttonSaveSchedule.UseVisualStyleBackColor = false;
            this.buttonSaveSchedule.Click += new System.EventHandler(this.buttonSaveSchedule_Click);
            // 
            // tabPageUsers
            // 
            this.tabPageUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.tabPageUsers.Controls.Add(this.comboBoxRoles);
            this.tabPageUsers.Controls.Add(this.dataGridView1);
            this.tabPageUsers.Controls.Add(this.btnSave);
            this.tabPageUsers.Controls.Add(this.btnRefresh);
            this.tabPageUsers.Controls.Add(this.btnDelete);
            this.tabPageUsers.Location = new System.Drawing.Point(4, 25);
            this.tabPageUsers.Name = "tabPageUsers";
            this.tabPageUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageUsers.Size = new System.Drawing.Size(792, 421);
            this.tabPageUsers.TabIndex = 0;
            this.tabPageUsers.Text = "Користувачі";
            this.tabPageUsers.Enter += new System.EventHandler(this.tabPageUsers_Enter);
            // 
            // comboBoxRoles
            // 
            this.comboBoxRoles.FormattingEnabled = true;
            this.comboBoxRoles.Location = new System.Drawing.Point(649, 21);
            this.comboBoxRoles.Name = "comboBoxRoles";
            this.comboBoxRoles.Size = new System.Drawing.Size(121, 24);
            this.comboBoxRoles.TabIndex = 5;
            this.comboBoxRoles.SelectedIndexChanged += new System.EventHandler(this.comboBoxRoles_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 61);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(789, 360);
            this.dataGridView1.TabIndex = 3;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(230)))), ((int)(((byte)(181)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(330, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(155, 39);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Зберегти";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.LightBlue;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(169, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(155, 39);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(198)))), ((int)(((byte)(212)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(8, 13);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(155, 39);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // tabPageHome
            // 
            this.tabPageHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.tabPageHome.Controls.Add(this.buttonExit);
            this.tabPageHome.Location = new System.Drawing.Point(4, 25);
            this.tabPageHome.Name = "tabPageHome";
            this.tabPageHome.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHome.Size = new System.Drawing.Size(792, 421);
            this.tabPageHome.TabIndex = 4;
            this.tabPageHome.Text = "Головна";
            this.tabPageHome.Enter += new System.EventHandler(this.tabPageHome_Enter);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageHome);
            this.tabControl1.Controls.Add(this.tabPageUsers);
            this.tabControl1.Controls.Add(this.tabPageSchedule);
            this.tabControl1.Controls.Add(this.tabPageGroups);
            this.tabControl1.Controls.Add(this.tabPageSubjects);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.Enter += new System.EventHandler(this.tabControl1_Enter);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExit.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonExit.Location = new System.Drawing.Point(671, 382);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(113, 31);
            this.buttonExit.TabIndex = 1;
            this.buttonExit.Text = "Вийти";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // FormMainAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormMainAdmin";
            this.Text = "FormMainAdmin";
            this.Load += new System.EventHandler(this.FormMainAdmin_Load);
            this.tabPageSubjects.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.tabPageGroups.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGroups)).EndInit();
            this.tabPageSchedule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSchedule)).EndInit();
            this.tabPageUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPageHome.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabPageSubjects;
        private System.Windows.Forms.TabPage tabPageGroups;
        private System.Windows.Forms.TabPage tabPageSchedule;
        private System.Windows.Forms.TabPage tabPageUsers;
        private System.Windows.Forms.TabPage tabPageHome;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button buttonJoin;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.Button buttonDeleteJoin;
        private System.Windows.Forms.DataGridView dataGridViewGroups;
        private System.Windows.Forms.Button buttonrefreshGroups;
        private System.Windows.Forms.Button buttonDeleteGroups;
        private System.Windows.Forms.Button buttonAddGroups;
        private System.Windows.Forms.Button buttonRefreshSchedule;
        private System.Windows.Forms.Button buttonDeleteScedule;
        private System.Windows.Forms.DataGridView dataGridViewSchedule;
        private System.Windows.Forms.Button buttonSaveSchedule;
        private System.Windows.Forms.ComboBox comboBoxSpec;
        private System.Windows.Forms.ComboBox comboBoxSubject;
        private System.Windows.Forms.ComboBox comboBoxDay;
        private System.Windows.Forms.ComboBox comboBoxRoles;
        private System.Windows.Forms.ComboBox comboBoxSubjects;
        private System.Windows.Forms.ComboBox comboBoxTeachers;
        private System.Windows.Forms.ComboBox comboBoxStudyYear;
        private System.Windows.Forms.Button buttonFilter;
        private System.Windows.Forms.Button buttonFilterGroups;
        private System.Windows.Forms.Button buttonExit;
    }
}