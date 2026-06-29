namespace practiceKP
{
    partial class FormMainStudent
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainStudent));
            this.panelLeft = new System.Windows.Forms.Panel();
            this.buttonTasks = new System.Windows.Forms.Button();
            this.buttonMyCourses = new System.Windows.Forms.Button();
            this.buttonJournal = new System.Windows.Forms.Button();
            this.buttonSchedule = new System.Windows.Forms.Button();
            this.buttonHome = new System.Windows.Forms.Button();
            this.labelGreeting = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.buttonExit = new System.Windows.Forms.Button();
            this.panelLeft.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.panelLeft.Controls.Add(this.buttonTasks);
            this.panelLeft.Controls.Add(this.buttonMyCourses);
            this.panelLeft.Controls.Add(this.buttonJournal);
            this.panelLeft.Controls.Add(this.buttonSchedule);
            this.panelLeft.Controls.Add(this.buttonHome);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(200, 458);
            this.panelLeft.TabIndex = 0;
            // 
            // buttonTasks
            // 
            this.buttonTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.buttonTasks.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonTasks.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.buttonTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTasks.Location = new System.Drawing.Point(0, 240);
            this.buttonTasks.Name = "buttonTasks";
            this.buttonTasks.Size = new System.Drawing.Size(200, 60);
            this.buttonTasks.TabIndex = 5;
            this.buttonTasks.Text = "Завдання";
            this.buttonTasks.UseVisualStyleBackColor = false;
            this.buttonTasks.Click += new System.EventHandler(this.buttonTasks_Click);
            // 
            // buttonMyCourses
            // 
            this.buttonMyCourses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.buttonMyCourses.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonMyCourses.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.buttonMyCourses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMyCourses.Location = new System.Drawing.Point(0, 180);
            this.buttonMyCourses.Name = "buttonMyCourses";
            this.buttonMyCourses.Size = new System.Drawing.Size(200, 60);
            this.buttonMyCourses.TabIndex = 4;
            this.buttonMyCourses.Text = "Мої курси";
            this.buttonMyCourses.UseVisualStyleBackColor = false;
            this.buttonMyCourses.Click += new System.EventHandler(this.buttonMyCourses_Click);
            // 
            // buttonJournal
            // 
            this.buttonJournal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.buttonJournal.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonJournal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.buttonJournal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonJournal.Location = new System.Drawing.Point(0, 120);
            this.buttonJournal.Name = "buttonJournal";
            this.buttonJournal.Size = new System.Drawing.Size(200, 60);
            this.buttonJournal.TabIndex = 1;
            this.buttonJournal.Text = "Журнал";
            this.buttonJournal.UseVisualStyleBackColor = false;
            this.buttonJournal.Click += new System.EventHandler(this.buttonJournal_Click);
            // 
            // buttonSchedule
            // 
            this.buttonSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.buttonSchedule.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonSchedule.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.buttonSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSchedule.Location = new System.Drawing.Point(0, 60);
            this.buttonSchedule.Name = "buttonSchedule";
            this.buttonSchedule.Size = new System.Drawing.Size(200, 60);
            this.buttonSchedule.TabIndex = 0;
            this.buttonSchedule.Text = "Розклад";
            this.buttonSchedule.UseVisualStyleBackColor = false;
            this.buttonSchedule.Click += new System.EventHandler(this.buttonInfo_Click);
            // 
            // buttonHome
            // 
            this.buttonHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.buttonHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonHome.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(215)))), ((int)(((byte)(139)))));
            this.buttonHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHome.Location = new System.Drawing.Point(0, 0);
            this.buttonHome.Name = "buttonHome";
            this.buttonHome.Size = new System.Drawing.Size(200, 60);
            this.buttonHome.TabIndex = 6;
            this.buttonHome.Text = "Головна";
            this.buttonHome.UseVisualStyleBackColor = false;
            this.buttonHome.Click += new System.EventHandler(this.buttonHome_Click);
            // 
            // labelGreeting
            // 
            this.labelGreeting.AutoSize = true;
            this.labelGreeting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.labelGreeting.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelGreeting.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelGreeting.Location = new System.Drawing.Point(222, 22);
            this.labelGreeting.Name = "labelGreeting";
            this.labelGreeting.Size = new System.Drawing.Size(0, 28);
            this.labelGreeting.TabIndex = 3;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(230)))), ((int)(((byte)(202)))));
            this.panelContent.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelContent.BackgroundImage")));
            this.panelContent.Controls.Add(this.buttonExit);
            this.panelContent.Location = new System.Drawing.Point(199, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(659, 458);
            this.panelContent.TabIndex = 6;
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExit.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonExit.Location = new System.Drawing.Point(534, 415);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(113, 31);
            this.buttonExit.TabIndex = 0;
            this.buttonExit.Text = "Вийти";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // FormMainStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(858, 458);
            this.Controls.Add(this.labelGreeting);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelContent);
            this.Name = "FormMainStudent";
            this.Text = "FormMainStudent";
            this.panelLeft.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Button buttonSchedule;
        private System.Windows.Forms.Button buttonJournal;
        private System.Windows.Forms.Label labelGreeting;
        private System.Windows.Forms.Button buttonTasks;
        private System.Windows.Forms.Button buttonMyCourses;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button buttonHome;
        private System.Windows.Forms.Button buttonExit;
    }
}