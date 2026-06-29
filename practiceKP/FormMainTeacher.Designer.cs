namespace practiceKP
{
    partial class FormMainTeacher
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainTeacher));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageMain = new System.Windows.Forms.TabPage();
            this.tabPageJournal = new System.Windows.Forms.TabPage();
            this.comboBoxTask = new System.Windows.Forms.ComboBox();
            this.btnDeleteGrade = new System.Windows.Forms.Button();
            this.btnSaveGrades = new System.Windows.Forms.Button();
            this.comboBoxGroups = new System.Windows.Forms.ComboBox();
            this.comboBoxSubject = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabPageTask = new System.Windows.Forms.TabPage();
            this.panelCheckWork = new System.Windows.Forms.Panel();
            this.panelSubmissions = new System.Windows.Forms.Panel();
            this.panelTasks = new System.Windows.Forms.Panel();
            this.panelSubjects = new System.Windows.Forms.Panel();
            this.tabPageCreate = new System.Windows.Forms.TabPage();
            this.tabPageSchedule = new System.Windows.Forms.TabPage();
            this.buttonExit = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageMain.SuspendLayout();
            this.tabPageJournal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPageTask.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageMain);
            this.tabControl1.Controls.Add(this.tabPageJournal);
            this.tabControl1.Controls.Add(this.tabPageTask);
            this.tabControl1.Controls.Add(this.tabPageCreate);
            this.tabControl1.Controls.Add(this.tabPageSchedule);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(810, 450);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPageMain
            // 
            this.tabPageMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.tabPageMain.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tabPageMain.BackgroundImage")));
            this.tabPageMain.Controls.Add(this.buttonExit);
            this.tabPageMain.Location = new System.Drawing.Point(4, 25);
            this.tabPageMain.Name = "tabPageMain";
            this.tabPageMain.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMain.Size = new System.Drawing.Size(802, 421);
            this.tabPageMain.TabIndex = 0;
            this.tabPageMain.Text = "Головна";
            this.tabPageMain.Enter += new System.EventHandler(this.tabPageMain_Enter);
            // 
            // tabPageJournal
            // 
            this.tabPageJournal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.tabPageJournal.Controls.Add(this.comboBoxTask);
            this.tabPageJournal.Controls.Add(this.btnDeleteGrade);
            this.tabPageJournal.Controls.Add(this.btnSaveGrades);
            this.tabPageJournal.Controls.Add(this.comboBoxGroups);
            this.tabPageJournal.Controls.Add(this.comboBoxSubject);
            this.tabPageJournal.Controls.Add(this.dataGridView1);
            this.tabPageJournal.Location = new System.Drawing.Point(4, 25);
            this.tabPageJournal.Name = "tabPageJournal";
            this.tabPageJournal.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageJournal.Size = new System.Drawing.Size(802, 421);
            this.tabPageJournal.TabIndex = 1;
            this.tabPageJournal.Text = "Журнал";
            this.tabPageJournal.Enter += new System.EventHandler(this.tabPageJournal_Enter);
            // 
            // comboBoxTask
            // 
            this.comboBoxTask.FormattingEnabled = true;
            this.comboBoxTask.Location = new System.Drawing.Point(328, 15);
            this.comboBoxTask.Name = "comboBoxTask";
            this.comboBoxTask.Size = new System.Drawing.Size(122, 24);
            this.comboBoxTask.TabIndex = 5;
            // 
            // btnDeleteGrade
            // 
            this.btnDeleteGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(198)))), ((int)(((byte)(212)))));
            this.btnDeleteGrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteGrade.Location = new System.Drawing.Point(658, 11);
            this.btnDeleteGrade.Name = "btnDeleteGrade";
            this.btnDeleteGrade.Size = new System.Drawing.Size(134, 31);
            this.btnDeleteGrade.TabIndex = 4;
            this.btnDeleteGrade.Text = "Видалити";
            this.btnDeleteGrade.UseVisualStyleBackColor = false;
            this.btnDeleteGrade.Click += new System.EventHandler(this.btnDeleteGrade_Click);
            // 
            // btnSaveGrades
            // 
            this.btnSaveGrades.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(230)))), ((int)(((byte)(181)))));
            this.btnSaveGrades.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveGrades.Location = new System.Drawing.Point(506, 11);
            this.btnSaveGrades.Name = "btnSaveGrades";
            this.btnSaveGrades.Size = new System.Drawing.Size(134, 31);
            this.btnSaveGrades.TabIndex = 3;
            this.btnSaveGrades.Text = "Зберегти";
            this.btnSaveGrades.UseVisualStyleBackColor = false;
            // 
            // comboBoxGroups
            // 
            this.comboBoxGroups.FormattingEnabled = true;
            this.comboBoxGroups.Location = new System.Drawing.Point(166, 15);
            this.comboBoxGroups.Name = "comboBoxGroups";
            this.comboBoxGroups.Size = new System.Drawing.Size(122, 24);
            this.comboBoxGroups.TabIndex = 2;
            // 
            // comboBoxSubject
            // 
            this.comboBoxSubject.FormattingEnabled = true;
            this.comboBoxSubject.Location = new System.Drawing.Point(20, 15);
            this.comboBoxSubject.Name = "comboBoxSubject";
            this.comboBoxSubject.Size = new System.Drawing.Size(121, 24);
            this.comboBoxSubject.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 54);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(796, 364);
            this.dataGridView1.TabIndex = 0;
            // 
            // tabPageTask
            // 
            this.tabPageTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.tabPageTask.Controls.Add(this.panelCheckWork);
            this.tabPageTask.Controls.Add(this.panelSubmissions);
            this.tabPageTask.Controls.Add(this.panelTasks);
            this.tabPageTask.Controls.Add(this.panelSubjects);
            this.tabPageTask.Location = new System.Drawing.Point(4, 25);
            this.tabPageTask.Name = "tabPageTask";
            this.tabPageTask.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTask.Size = new System.Drawing.Size(802, 421);
            this.tabPageTask.TabIndex = 2;
            this.tabPageTask.Text = "Завдання";
            this.tabPageTask.Enter += new System.EventHandler(this.tabPageTask_Enter);
            // 
            // panelCheckWork
            // 
            this.panelCheckWork.AutoScroll = true;
            this.panelCheckWork.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCheckWork.Location = new System.Drawing.Point(3, 3);
            this.panelCheckWork.Name = "panelCheckWork";
            this.panelCheckWork.Size = new System.Drawing.Size(796, 415);
            this.panelCheckWork.TabIndex = 0;
            this.panelCheckWork.Visible = false;
            // 
            // panelSubmissions
            // 
            this.panelSubmissions.AutoScroll = true;
            this.panelSubmissions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSubmissions.Location = new System.Drawing.Point(3, 3);
            this.panelSubmissions.Name = "panelSubmissions";
            this.panelSubmissions.Size = new System.Drawing.Size(796, 415);
            this.panelSubmissions.TabIndex = 2;
            this.panelSubmissions.Visible = false;
            // 
            // panelTasks
            // 
            this.panelTasks.AutoScroll = true;
            this.panelTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTasks.Location = new System.Drawing.Point(3, 3);
            this.panelTasks.Name = "panelTasks";
            this.panelTasks.Size = new System.Drawing.Size(796, 415);
            this.panelTasks.TabIndex = 1;
            this.panelTasks.Visible = false;
            // 
            // panelSubjects
            // 
            this.panelSubjects.AutoScroll = true;
            this.panelSubjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSubjects.Location = new System.Drawing.Point(3, 3);
            this.panelSubjects.Name = "panelSubjects";
            this.panelSubjects.Size = new System.Drawing.Size(796, 415);
            this.panelSubjects.TabIndex = 0;
            // 
            // tabPageCreate
            // 
            this.tabPageCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.tabPageCreate.Location = new System.Drawing.Point(4, 25);
            this.tabPageCreate.Name = "tabPageCreate";
            this.tabPageCreate.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCreate.Size = new System.Drawing.Size(802, 421);
            this.tabPageCreate.TabIndex = 3;
            this.tabPageCreate.Text = "➕";
            // 
            // tabPageSchedule
            // 
            this.tabPageSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.tabPageSchedule.Location = new System.Drawing.Point(4, 25);
            this.tabPageSchedule.Name = "tabPageSchedule";
            this.tabPageSchedule.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSchedule.Size = new System.Drawing.Size(802, 421);
            this.tabPageSchedule.TabIndex = 4;
            this.tabPageSchedule.Text = "Розклад";
            this.tabPageSchedule.Enter += new System.EventHandler(this.tabPageSchedule_Enter);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExit.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonExit.Location = new System.Drawing.Point(679, 384);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(113, 31);
            this.buttonExit.TabIndex = 1;
            this.buttonExit.Text = "Вийти";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // FormMainTeacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormMainTeacher";
            this.Text = "FormMainTeacher";
            this.tabControl1.ResumeLayout(false);
            this.tabPageMain.ResumeLayout(false);
            this.tabPageJournal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPageTask.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageMain;
        private System.Windows.Forms.TabPage tabPageJournal;
        private System.Windows.Forms.TabPage tabPageTask;
        private System.Windows.Forms.TabPage tabPageCreate;
        private System.Windows.Forms.TabPage tabPageSchedule;
        private System.Windows.Forms.ComboBox comboBoxGroups;
        private System.Windows.Forms.ComboBox comboBoxSubject;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnSaveGrades;
        private System.Windows.Forms.Button btnDeleteGrade;
        private System.Windows.Forms.ComboBox comboBoxTask;
        private System.Windows.Forms.Panel panelSubjects;
        private System.Windows.Forms.Panel panelSubmissions;
        private System.Windows.Forms.Panel panelTasks;
        private System.Windows.Forms.Panel panelCheckWork;
        private System.Windows.Forms.Button buttonExit;
    }
}