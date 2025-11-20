using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class Form1 : Form
    {
        private List<TodoItem> todoItems;

        public Form1()
        {
            InitializeComponent();
            todoItems = DataManager.LoadTasks();
            RefreshTaskList();
            ApplyDarkTheme();
            UpdateStats();
            UpdateTaskDetails(null);
        }

        private void ApplyDarkTheme()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button button)
                {
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 70, 70);
                    button.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 90, 90);
                }
            }
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text))
            {
                MessageBox.Show("Enter task name!", "Dolboeb",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newTask = new TodoItem(
                textBoxTitle.Text.Trim(),
                textBoxDescription.Text.Trim()
            );

            todoItems.Add(newTask);
            RefreshTaskList();
            UpdateStats();

            textBoxTitle.Clear();
            textBoxDescription.Clear();
            textBoxTitle.Focus();
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedIndex >= 0)
            {
                todoItems.RemoveAt(listBoxTasks.SelectedIndex);
                RefreshTaskList();
                UpdateStats();
                UpdateTaskDetails(null);
            }
        }

        private void ButtonToggleComplete_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedIndex >= 0)
            {
                var task = todoItems[listBoxTasks.SelectedIndex];
                task.IsCompleted = !task.IsCompleted;
                RefreshTaskList();
                UpdateStats();
                UpdateTaskDetails(task);
            }
        }

        private void ButtonClearCompleted_Click(object sender, EventArgs e)
        {
            var completedTasks = todoItems.Where(t => t.IsCompleted).ToList();
            if (completedTasks.Count > 0)
            {
                var result = MessageBox.Show($"Clear {completedTasks.Count} completed task(s)?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    todoItems.RemoveAll(t => t.IsCompleted);
                    RefreshTaskList();
                    UpdateStats();
                    UpdateTaskDetails(null);
                }
            }
        }

        private void ListBoxTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedIndex >= 0)
            {
                var task = todoItems[listBoxTasks.SelectedIndex];
                UpdateTaskDetails(task);
            }
        }

        private void ListBoxTasks_DoubleClick(object sender, EventArgs e)
        {
            ButtonToggleComplete_Click(sender, e);
        }

        private void ComboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshTaskList();
        }

        private void RefreshTaskList()
        {
            listBoxTasks.Items.Clear();

            IEnumerable<TodoItem> filteredTasks = todoItems;

            switch (comboBoxFilter.SelectedIndex)
            {
                case 1:
                    filteredTasks = todoItems.Where(t => !t.IsCompleted);
                    break;
                case 2:
                    filteredTasks = todoItems.Where(t => t.IsCompleted);
                    break;
            }

            foreach (var task in filteredTasks)
            {
                listBoxTasks.Items.Add(task.DisplayTextWithStatus);
            }
        }

        private void UpdateStats()
        {
            int total = todoItems.Count;
            int completed = todoItems.Count(t => t.IsCompleted);
            labelStats.Text = $"Total: {total} | Completed: {completed}";
        }

        private void UpdateTaskDetails(TodoItem task)
        {
            if (task == null)
            {
                labelSelectedTaskTitle.Text = "Name:";
                labelSelectedTaskDescription.Text = "Description:";
                labelCreatedAt.Text = "Date Added:";
                return;
            }

            labelSelectedTaskTitle.Text = $"Name: {task.Title}";
            labelSelectedTaskDescription.Text = $"Description: {(string.IsNullOrEmpty(task.Description) ? "No description" : task.Description)}";
            labelCreatedAt.Text = $"TimeCreated: {task.CreatedAt:HH:mm dd.MM.yyyy}";
            labelSelectedTaskTitle.ForeColor = task.IsCompleted ? Color.Green : Color.White;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataManager.SaveTasks(todoItems);
        }
    }
}