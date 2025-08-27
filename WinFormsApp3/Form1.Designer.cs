namespace WinFormsApp3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            cbCovers = new CheckBox();
            btnDelete = new Button();
            btnShortLink = new Button();
            btnAddAnnotations = new Button();
            btnStatistics = new Button();
            notifyIcon1 = new NotifyIcon(components);
            btnRelease = new Button();
            btnRent = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 3);
            button1.Name = "button1";
            button1.Size = new Size(150, 23);
            button1.TabIndex = 0;
            button1.Text = "Добавить книгу";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(dataGridView1);
            panel1.Location = new Point(12, 32);
            panel1.Name = "panel1";
            panel1.Size = new Size(938, 415);
            panel1.TabIndex = 11;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(938, 415);
            dataGridView1.TabIndex = 0;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // cbCovers
            // 
            cbCovers.AutoSize = true;
            cbCovers.Checked = true;
            cbCovers.CheckState = CheckState.Checked;
            cbCovers.Location = new Point(180, 7);
            cbCovers.Name = "cbCovers";
            cbCovers.Size = new Size(146, 19);
            cbCovers.TabIndex = 12;
            cbCovers.Text = "Отображать обложки";
            cbCovers.UseVisualStyleBackColor = true;
            cbCovers.CheckedChanged += cbCovers_CheckedChanged;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(873, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnShortLink
            // 
            btnShortLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnShortLink.Location = new Point(12, 453);
            btnShortLink.Name = "btnShortLink";
            btnShortLink.Size = new Size(121, 23);
            btnShortLink.TabIndex = 14;
            btnShortLink.Text = "Короткая ссылка";
            btnShortLink.UseVisualStyleBackColor = true;
            btnShortLink.Click += btnShortLink_Click;
            // 
            // btnAddAnnotations
            // 
            btnAddAnnotations.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddAnnotations.Location = new Point(139, 453);
            btnAddAnnotations.Name = "btnAddAnnotations";
            btnAddAnnotations.Size = new Size(121, 23);
            btnAddAnnotations.TabIndex = 14;
            btnAddAnnotations.Text = "Аннотации";
            btnAddAnnotations.UseVisualStyleBackColor = true;
            btnAddAnnotations.Click += btnAddAnnotations_Click;
            // 
            // btnStatistics
            // 
            btnStatistics.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnStatistics.Location = new Point(12, 482);
            btnStatistics.Name = "btnStatistics";
            btnStatistics.Size = new Size(121, 23);
            btnStatistics.TabIndex = 14;
            btnStatistics.Text = "Статистика";
            btnStatistics.UseVisualStyleBackColor = true;
            btnStatistics.Click += btnStatistics_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.MouseDoubleClick += notifyIcon1_MouseDoubleClick;
            // 
            // btnRelease
            // 
            btnRelease.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRelease.Location = new Point(266, 453);
            btnRelease.Name = "btnRelease";
            btnRelease.Size = new Size(121, 23);
            btnRelease.TabIndex = 14;
            btnRelease.Text = "Завершить";
            btnRelease.UseVisualStyleBackColor = true;
            btnRelease.Click += btnRelease_Click;
            // 
            // btnRent
            // 
            btnRent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRent.Location = new Point(393, 453);
            btnRent.Name = "btnRent";
            btnRent.Size = new Size(121, 23);
            btnRent.TabIndex = 14;
            btnRent.Text = "В прокат";
            btnRent.UseVisualStyleBackColor = true;
            btnRent.Click += btnRent_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 509);
            Controls.Add(btnStatistics);
            Controls.Add(btnRent);
            Controls.Add(btnRelease);
            Controls.Add(btnAddAnnotations);
            Controls.Add(btnShortLink);
            Controls.Add(btnDelete);
            Controls.Add(cbCovers);
            Controls.Add(panel1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            SizeChanged += Form1_Resize;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private CheckBox cbCovers;
        private Button btnDelete;
        private Button btnShortLink;
        private Button btnAddAnnotations;
        private Button btnStatistics;
        public NotifyIcon notifyIcon1;
        private Button btnRelease;
        private Button btnRent;
    }
}
