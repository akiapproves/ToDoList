namespace ToDoList
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.listBoxTasks = new System.Windows.Forms.ListBox();
            this.textBoxTitle = new System.Windows.Forms.TextBox();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonToggleComplete = new System.Windows.Forms.Button();
            this.buttonClearCompleted = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelStats = new System.Windows.Forms.Label();
            this.labelTaskTitle = new System.Windows.Forms.Label();
            this.labelDescription = new System.Windows.Forms.Label();
            this.panelTaskDetails = new System.Windows.Forms.Panel();
            this.labelSelectedTaskDescription = new System.Windows.Forms.Label();
            this.labelCreatedAt = new System.Windows.Forms.Label();
            this.labelSelectedTaskTitle = new System.Windows.Forms.Label();
            this.labelDetailsTitle = new System.Windows.Forms.Label();
            this.comboBoxFilter = new System.Windows.Forms.ComboBox();
            this.labelFilter = new System.Windows.Forms.Label();
            this.panelTaskDetails.SuspendLayout();
            this.SuspendLayout();

            this.listBoxTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.listBoxTasks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBoxTasks.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxTasks.ForeColor = System.Drawing.Color.White;
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.ItemHeight = 15;
            this.listBoxTasks.Location = new System.Drawing.Point(20, 340);
            this.listBoxTasks.Name = "listBoxTasks";
            this.listBoxTasks.Size = new System.Drawing.Size(300, 227);
            this.listBoxTasks.TabIndex = 0;
            this.listBoxTasks.SelectedIndexChanged += new System.EventHandler(this.ListBoxTasks_SelectedIndexChanged);
            this.listBoxTasks.DoubleClick += new System.EventHandler(this.ListBoxTasks_DoubleClick);

            this.textBoxTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.textBoxTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxTitle.ForeColor = System.Drawing.Color.White;
            this.textBoxTitle.Location = new System.Drawing.Point(20, 115);
            this.textBoxTitle.Name = "textBoxTitle";
            this.textBoxTitle.Size = new System.Drawing.Size(300, 20);
            this.textBoxTitle.TabIndex = 1;

            this.textBoxDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.textBoxDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxDescription.ForeColor = System.Drawing.Color.White;
            this.textBoxDescription.Location = new System.Drawing.Point(20, 175);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.Size = new System.Drawing.Size(300, 60);
            this.textBoxDescription.TabIndex = 2;

            this.buttonAdd.BackColor = System.Drawing.Color.Red;
            this.buttonAdd.FlatAppearance.BorderSize = 0;
            this.buttonAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAdd.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAdd.ForeColor = System.Drawing.Color.White;
            this.buttonAdd.Location = new System.Drawing.Point(20, 250);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(140, 35);
            this.buttonAdd.TabIndex = 3;
            this.buttonAdd.Text = "Add task";
            this.buttonAdd.UseVisualStyleBackColor = false;
            this.buttonAdd.Click += new System.EventHandler(this.ButtonAdd_Click);
 
            this.buttonDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.buttonDelete.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.buttonDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDelete.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDelete.ForeColor = System.Drawing.Color.Red;
            this.buttonDelete.Location = new System.Drawing.Point(170, 250);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(150, 35);
            this.buttonDelete.TabIndex = 4;
            this.buttonDelete.Text = "Remove selected";
            this.buttonDelete.UseVisualStyleBackColor = false;
            this.buttonDelete.Click += new System.EventHandler(this.ButtonDelete_Click);

            this.buttonToggleComplete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.buttonToggleComplete.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.buttonToggleComplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonToggleComplete.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonToggleComplete.ForeColor = System.Drawing.Color.Red;
            this.buttonToggleComplete.Location = new System.Drawing.Point(20, 295);
            this.buttonToggleComplete.Name = "buttonToggleComplete";
            this.buttonToggleComplete.Size = new System.Drawing.Size(140, 35);
            this.buttonToggleComplete.TabIndex = 5;
            this.buttonToggleComplete.Text = "Complete/Cancel";
            this.buttonToggleComplete.UseVisualStyleBackColor = false;
            this.buttonToggleComplete.Click += new System.EventHandler(this.ButtonToggleComplete_Click);

            this.buttonClearCompleted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.buttonClearCompleted.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.buttonClearCompleted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonClearCompleted.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonClearCompleted.ForeColor = System.Drawing.Color.Red;
            this.buttonClearCompleted.Location = new System.Drawing.Point(170, 295);
            this.buttonClearCompleted.Name = "buttonClearCompleted";
            this.buttonClearCompleted.Size = new System.Drawing.Size(150, 35);
            this.buttonClearCompleted.TabIndex = 6;
            this.buttonClearCompleted.Text = "Clear";
            this.buttonClearCompleted.UseVisualStyleBackColor = false;
            this.buttonClearCompleted.Click += new System.EventHandler(this.ButtonClearCompleted_Click);

            this.labelTitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.ForeColor = System.Drawing.Color.Red;
            this.labelTitle.Location = new System.Drawing.Point(200, 10);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(300, 40);
            this.labelTitle.TabIndex = 7;
            this.labelTitle.Text = "To-Do List";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.labelTaskTitle.AutoSize = true;
            this.labelTaskTitle.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTaskTitle.ForeColor = System.Drawing.Color.Red;
            this.labelTaskTitle.Location = new System.Drawing.Point(20, 90);
            this.labelTaskTitle.Name = "labelTaskTitle";
            this.labelTaskTitle.Size = new System.Drawing.Size(122, 16);
            this.labelTaskTitle.TabIndex = 9;
            this.labelTaskTitle.Text = "Name the task:";

            this.labelDescription.AutoSize = true;
            this.labelDescription.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDescription.ForeColor = System.Drawing.Color.Red;
            this.labelDescription.Location = new System.Drawing.Point(20, 150);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(69, 16);
            this.labelDescription.TabIndex = 10;
            this.labelDescription.Text = "Description:";

            this.panelTaskDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelTaskDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTaskDetails.Controls.Add(this.labelSelectedTaskDescription);
            this.panelTaskDetails.Controls.Add(this.labelCreatedAt);
            this.panelTaskDetails.Controls.Add(this.labelSelectedTaskTitle);
            this.panelTaskDetails.Controls.Add(this.labelDetailsTitle);
            this.panelTaskDetails.Location = new System.Drawing.Point(340, 90);
            this.panelTaskDetails.Name = "panelTaskDetails";
            this.panelTaskDetails.Size = new System.Drawing.Size(330, 450);
            this.panelTaskDetails.TabIndex = 11;

            this.labelSelectedTaskDescription.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSelectedTaskDescription.ForeColor = System.Drawing.Color.White;
            this.labelSelectedTaskDescription.Location = new System.Drawing.Point(10, 110);
            this.labelSelectedTaskDescription.Name = "labelSelectedTaskDescription";
            this.labelSelectedTaskDescription.Size = new System.Drawing.Size(300, 300);
            this.labelSelectedTaskDescription.TabIndex = 3;
            this.labelSelectedTaskDescription.Text = "Описание:";

            this.labelCreatedAt.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCreatedAt.ForeColor = System.Drawing.Color.LightGray;
            this.labelCreatedAt.Location = new System.Drawing.Point(10, 80);
            this.labelCreatedAt.Name = "labelCreatedAt";
            this.labelCreatedAt.Size = new System.Drawing.Size(300, 20);
            this.labelCreatedAt.TabIndex = 2;
            this.labelCreatedAt.Text = "Создана:";

            this.labelSelectedTaskTitle.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSelectedTaskTitle.ForeColor = System.Drawing.Color.White;
            this.labelSelectedTaskTitle.Location = new System.Drawing.Point(10, 50);
            this.labelSelectedTaskTitle.Name = "labelSelectedTaskTitle";
            this.labelSelectedTaskTitle.Size = new System.Drawing.Size(300, 20);
            this.labelSelectedTaskTitle.TabIndex = 1;
            this.labelSelectedTaskTitle.Text = "Task:";

            this.labelDetailsTitle.AutoSize = true;
            this.labelDetailsTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDetailsTitle.ForeColor = System.Drawing.Color.Red;
            this.labelDetailsTitle.Location = new System.Drawing.Point(10, 10);
            this.labelDetailsTitle.Name = "labelDetailsTitle";
            this.labelDetailsTitle.Size = new System.Drawing.Size(128, 19);
            this.labelDetailsTitle.TabIndex = 0;
            this.labelDetailsTitle.Text = "Task Details:";

            this.comboBoxFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.comboBoxFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxFilter.ForeColor = System.Drawing.Color.White;
            this.comboBoxFilter.FormattingEnabled = true;
            this.comboBoxFilter.Items.AddRange(new object[] {
            "All Tasks",
            "Active",
            "Completed"});
            this.comboBoxFilter.Location = new System.Drawing.Point(400, 50);
            this.comboBoxFilter.Name = "comboBoxFilter";
            this.comboBoxFilter.Size = new System.Drawing.Size(150, 21);
            this.comboBoxFilter.TabIndex = 13;
            this.comboBoxFilter.SelectedIndexChanged += new System.EventHandler(this.ComboBoxFilter_SelectedIndexChanged);

            this.labelFilter.AutoSize = true;
            this.labelFilter.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelFilter.ForeColor = System.Drawing.Color.Red;
            this.labelFilter.Location = new System.Drawing.Point(340, 50);
            this.labelFilter.Name = "labelFilter";
            this.labelFilter.Size = new System.Drawing.Size(54, 16);
            this.labelFilter.TabIndex = 12;
            this.labelFilter.Text = "Filter";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor = System.Drawing.Color.Black;

            this.ClientSize = new System.Drawing.Size(700, 650);

            this.Controls.Add(this.comboBoxFilter);
            this.Controls.Add(this.labelFilter);
            this.Controls.Add(this.panelTaskDetails);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.labelTaskTitle);
            this.Controls.Add(this.labelStats);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonClearCompleted);
            this.Controls.Add(this.buttonToggleComplete);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.textBoxDescription);
            this.Controls.Add(this.textBoxTitle);
            this.Controls.Add(this.listBoxTasks);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "To-Do List";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.panelTaskDetails.ResumeLayout(false);
            this.panelTaskDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.TextBox textBoxTitle;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonToggleComplete;
        private System.Windows.Forms.Button buttonClearCompleted;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelStats;
        private System.Windows.Forms.Label labelTaskTitle;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Panel panelTaskDetails;
        private System.Windows.Forms.Label labelSelectedTaskDescription;
        private System.Windows.Forms.Label labelCreatedAt;
        private System.Windows.Forms.Label labelSelectedTaskTitle;
        private System.Windows.Forms.Label labelDetailsTitle;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.Label labelFilter;
    }
}