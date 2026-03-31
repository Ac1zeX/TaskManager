namespace TaskManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvTasks;
        private TextBox txtTitle;
        private ComboBox cmbCategory;
        private RadioButton rbHigh;
        private RadioButton rbMedium;
        private RadioButton rbLow;
        private RadioButton rbCompleted;
        private RadioButton rbNotCompleted;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnSaveChanges;
        private Button btnDelete;
        private Button btnClear;
        private Button btnRefresh;
        private Label lblTitle;
        private Label lblCategory;
        private Label lblPriority;
        private Label lblStatus;
        private Label lblCount;
        private Label lblSelected;
        private GroupBox groupBoxTasks;
        private GroupBox groupBoxInput;
        private GroupBox groupBoxPriority;
        private GroupBox groupBoxStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvTasks = new DataGridView();
            txtTitle = new TextBox();
            cmbCategory = new ComboBox();
            rbHigh = new RadioButton();
            rbMedium = new RadioButton();
            rbLow = new RadioButton();
            rbCompleted = new RadioButton();
            rbNotCompleted = new RadioButton();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSaveChanges = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnRefresh = new Button();
            lblTitle = new Label();
            lblCategory = new Label();
            lblPriority = new Label();
            lblStatus = new Label();
            lblCount = new Label();
            lblSelected = new Label();
            groupBoxTasks = new GroupBox();
            groupBoxInput = new GroupBox();
            groupBoxPriority = new GroupBox();
            groupBoxStatus = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            groupBoxTasks.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxPriority.SuspendLayout();
            groupBoxStatus.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AllowUserToDeleteRows = false;
            dgvTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTasks.Location = new Point(5, 19);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersWidth = 51;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(682, 265);
            dgvTasks.TabIndex = 0;
            dgvTasks.SelectionChanged += dgvTasks_SelectionChanged;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(88, 24);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(219, 23);
            txtTitle.TabIndex = 1;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Работа", "Учеба", "Дом", "Личное", "Общая" });
            cmbCategory.Location = new Point(88, 55);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(132, 23);
            cmbCategory.TabIndex = 2;
            // 
            // rbHigh
            // 
            rbHigh.AutoSize = true;
            rbHigh.Location = new Point(5, 13);
            rbHigh.Name = "rbHigh";
            rbHigh.Size = new Size(74, 19);
            rbHigh.TabIndex = 0;
            rbHigh.Text = "Высокий";
            rbHigh.UseVisualStyleBackColor = true;
            // 
            // rbMedium
            // 
            rbMedium.AutoSize = true;
            rbMedium.Checked = true;
            rbMedium.Location = new Point(85, 13);
            rbMedium.Name = "rbMedium";
            rbMedium.Size = new Size(73, 19);
            rbMedium.TabIndex = 1;
            rbMedium.TabStop = true;
            rbMedium.Text = "Средний";
            rbMedium.UseVisualStyleBackColor = true;
            rbMedium.CheckedChanged += rbMedium_CheckedChanged;
            // 
            // rbLow
            // 
            rbLow.AutoSize = true;
            rbLow.Location = new Point(166, 13);
            rbLow.Name = "rbLow";
            rbLow.Size = new Size(66, 19);
            rbLow.TabIndex = 2;
            rbLow.Text = "Низкий";
            rbLow.UseVisualStyleBackColor = true;
            // 
            // rbCompleted
            // 
            rbCompleted.AutoSize = true;
            rbCompleted.Location = new Point(5, 16);
            rbCompleted.Name = "rbCompleted";
            rbCompleted.Size = new Size(88, 19);
            rbCompleted.TabIndex = 0;
            rbCompleted.Text = "Выполнена";
            rbCompleted.UseVisualStyleBackColor = true;
            // 
            // rbNotCompleted
            // 
            rbNotCompleted.AutoSize = true;
            rbNotCompleted.Checked = true;
            rbNotCompleted.Location = new Point(127, 16);
            rbNotCompleted.Name = "rbNotCompleted";
            rbNotCompleted.Size = new Size(105, 19);
            rbNotCompleted.TabIndex = 1;
            rbNotCompleted.TabStop = true;
            rbNotCompleted.Text = "Не выполнена";
            rbNotCompleted.UseVisualStyleBackColor = true;
            rbNotCompleted.CheckedChanged += rbNotCompleted_CheckedChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(332, 22);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(116, 31);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(332, 62);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(116, 31);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Enabled = false;
            btnSaveChanges.Location = new Point(332, 101);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(116, 31);
            btnSaveChanges.TabIndex = 7;
            btnSaveChanges.Text = "Сохранить";
            btnSaveChanges.UseVisualStyleBackColor = true;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(471, 22);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(122, 31);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(471, 62);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 31);
            btnClear.TabIndex = 9;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(471, 101);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(122, 31);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(13, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(62, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Название:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(13, 57);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(66, 15);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Категория:";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(13, 88);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(70, 15);
            lblPriority.TabIndex = 3;
            lblPriority.Text = "Приоритет:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(13, 132);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(46, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Статус:";
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCount.AutoSize = true;
            lblCount.Location = new Point(10, 490);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(0, 15);
            lblCount.TabIndex = 1;
            // 
            // lblSelected
            // 
            lblSelected.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblSelected.AutoSize = true;
            lblSelected.Location = new Point(630, 490);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(0, 15);
            lblSelected.TabIndex = 0;
            // 
            // groupBoxTasks
            // 
            groupBoxTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTasks.Controls.Add(dgvTasks);
            groupBoxTasks.Location = new Point(10, 11);
            groupBoxTasks.Name = "groupBoxTasks";
            groupBoxTasks.Size = new Size(693, 289);
            groupBoxTasks.TabIndex = 1;
            groupBoxTasks.TabStop = false;
            groupBoxTasks.Text = "Список задач";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxInput.Controls.Add(lblTitle);
            groupBoxInput.Controls.Add(txtTitle);
            groupBoxInput.Controls.Add(lblCategory);
            groupBoxInput.Controls.Add(cmbCategory);
            groupBoxInput.Controls.Add(lblPriority);
            groupBoxInput.Controls.Add(groupBoxPriority);
            groupBoxInput.Controls.Add(lblStatus);
            groupBoxInput.Controls.Add(groupBoxStatus);
            groupBoxInput.Controls.Add(btnAdd);
            groupBoxInput.Controls.Add(btnEdit);
            groupBoxInput.Controls.Add(btnSaveChanges);
            groupBoxInput.Controls.Add(btnDelete);
            groupBoxInput.Controls.Add(btnClear);
            groupBoxInput.Controls.Add(btnRefresh);
            groupBoxInput.Location = new Point(10, 304);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(693, 176);
            groupBoxInput.TabIndex = 2;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Управление задачами";
            // 
            // groupBoxPriority
            // 
            groupBoxPriority.Controls.Add(rbHigh);
            groupBoxPriority.Controls.Add(rbMedium);
            groupBoxPriority.Controls.Add(rbLow);
            groupBoxPriority.Location = new Point(88, 81);
            groupBoxPriority.Name = "groupBoxPriority";
            groupBoxPriority.Size = new Size(238, 35);
            groupBoxPriority.TabIndex = 3;
            groupBoxPriority.TabStop = false;
            // 
            // groupBoxStatus
            // 
            groupBoxStatus.Controls.Add(rbCompleted);
            groupBoxStatus.Controls.Add(rbNotCompleted);
            groupBoxStatus.Location = new Point(88, 125);
            groupBoxStatus.Name = "groupBoxStatus";
            groupBoxStatus.Size = new Size(238, 35);
            groupBoxStatus.TabIndex = 4;
            groupBoxStatus.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 516);
            Controls.Add(lblSelected);
            Controls.Add(lblCount);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxTasks);
            MinimumSize = new Size(702, 534);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Менеджер задач";
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            groupBoxTasks.ResumeLayout(false);
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxPriority.ResumeLayout(false);
            groupBoxPriority.PerformLayout();
            groupBoxStatus.ResumeLayout(false);
            groupBoxStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}