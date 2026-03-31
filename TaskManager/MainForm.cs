using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager
{
    public partial class MainForm : Form
    {
        private BindingSource tasksBindingSource = new BindingSource();
        private int currentEditId = -1;

        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Database.EnsureCreated();
            }

            LoadTasks();
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dgvTasks.AutoGenerateColumns = false;
            dgvTasks.Columns.Clear();

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Title",
                HeaderText = "Название",
                DataPropertyName = "Title",
                Width = 250
            });

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Категория",
                DataPropertyName = "Category",
                Width = 120
            });

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Priority",
                HeaderText = "Приоритет",
                DataPropertyName = "Priority",
                Width = 100
            });

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Статус",
                DataPropertyName = "Status",
                Width = 100
            });
        }

        private void LoadTasks()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var tasks = context.Tasks.OrderBy(t => t.Id).ToList(); 
                    tasksBindingSource.DataSource = tasks;
                    dgvTasks.DataSource = tasksBindingSource;

                    lblCount.Text = $"Всего задач: {tasks.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задач: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            return true;
        }

        private string GetSelectedPriority()
        {
            if (rbHigh.Checked) return "Высокий";
            if (rbMedium.Checked) return "Средний";
            if (rbLow.Checked) return "Низкий";
            return "Средний";
        }

        private string GetSelectedStatus()
        {
            if (rbCompleted.Checked) return "Выполнена";
            return "Не выполнена";
        }

        private void ClearInputFields()
        {
            txtTitle.Clear();
            cmbCategory.SelectedIndex = 4;
            rbMedium.Checked = true;
            rbNotCompleted.Checked = true;
            currentEditId = -1;
            btnSaveChanges.Enabled = false;
            btnAdd.Enabled = true;
            dgvTasks.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsInputValid()) return;

            try
            {
                var newTask = new TaskItem 
                {
                    Title = txtTitle.Text.Trim(),
                    Category = cmbCategory.SelectedItem?.ToString() ?? "Общая",
                    Priority = GetSelectedPriority(),
                    Status = GetSelectedStatus()
                };

                using (var context = new ApplicationDbContext())
                {
                    context.Tasks.Add(newTask);
                    context.SaveChanges();
                }

                LoadTasks();
                ClearInputFields();

                MessageBox.Show("Задача успешно добавлена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления задачи: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selectedTask = tasksBindingSource.Current as TaskItem; 

            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для редактирования!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtTitle.Text = selectedTask.Title;
            cmbCategory.SelectedItem = selectedTask.Category;

            switch (selectedTask.Priority)
            {
                case "Высокий":
                    rbHigh.Checked = true;
                    break;
                case "Средний":
                    rbMedium.Checked = true;
                    break;
                case "Низкий":
                    rbLow.Checked = true;
                    break;
                default:
                    rbMedium.Checked = true;
                    break;
            }

            if (selectedTask.Status == "Выполнена")
                rbCompleted.Checked = true;
            else
                rbNotCompleted.Checked = true;

            currentEditId = selectedTask.Id;
            btnSaveChanges.Enabled = true;
            btnAdd.Enabled = false;
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (currentEditId == -1)
            {
                MessageBox.Show("Сначала нажмите «Редактировать» для выбора задачи.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsInputValid()) return;

            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var taskToUpdate = context.Tasks.Find(currentEditId);

                    if (taskToUpdate != null)
                    {
                        taskToUpdate.Title = txtTitle.Text.Trim();
                        taskToUpdate.Category = cmbCategory.SelectedItem?.ToString() ?? "Общая";
                        taskToUpdate.Priority = GetSelectedPriority();
                        taskToUpdate.Status = GetSelectedStatus();

                        context.SaveChanges();

                        MessageBox.Show("Задача успешно обновлена!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadTasks();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления задачи: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selectedTask = tasksBindingSource.Current as TaskItem; 

            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для удаления!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Удалить задачу \"{selectedTask.Title}\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var context = new ApplicationDbContext())
                    {
                        context.Tasks.Remove(selectedTask);
                        context.SaveChanges();
                    }

                    LoadTasks();
                    ClearInputFields();

                    MessageBox.Show("Задача успешно удалена!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления задачи: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTasks();
            ClearInputFields();
        }

        private void dgvTasks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                lblSelected.Text = $"Выбрано: {dgvTasks.SelectedRows.Count}";
            }
            else
            {
                lblSelected.Text = "Выбрано: 0";
            }
        }

        private void rbNotCompleted_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}