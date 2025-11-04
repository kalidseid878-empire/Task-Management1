using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace TaskManagement
{
    public partial class Form1 : Form
    {
        List<MyTask> tasks = new List<MyTask>(); // stores all tasks
        int index = 0; // for navigation (Next, Prev)

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtID.Text);
                string title = txtTitle.Text;
                string description = txtDescription.Text;
                DateTime date = dateTimePicker1.Value;
                bool completed = chkCompleted.Checked;
                string filePath = txtFilePath.Text;

                MyTask task = new MyTask(id, title, description, date, completed, filePath);
                tasks.Add(task);
                ClearFields();

                MessageBox.Show("Task Added Successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Please enter valid values!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    

    private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtID.Clear();
            txtTitle.Clear();
            txtDescription.Clear();
            dateTimePicker1.Value = DateTime.Now;
            chkCompleted.Checked = false;
            txtSearchID.Clear();
            txtFilePath.Clear();

        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            if (tasks.Count == 0)
            {
                MessageBox.Show("No records found!");
                return;
            }
            index = 0;
            DisplayTask(tasks[index]);
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            if (tasks.Count == 0)
            {
                MessageBox.Show("No records found!");
                return;
            }
            index = tasks.Count - 1;
            DisplayTask(tasks[index]);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (tasks.Count == 0)
            {
                MessageBox.Show("No records found!");
                return;
            }
            if (index < tasks.Count - 1)
            {
                index++;
                DisplayTask(tasks[index]);
            }
            else
            {
                MessageBox.Show("You are at the last task.");
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (tasks.Count == 0)
            {
                MessageBox.Show("No records found!");
                return;
            }
            if (index > 0)
            {
                index--;
                DisplayTask(tasks[index]);
            }
            else
            {
                MessageBox.Show("You are at the first task.");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (tasks.Count == 0)
            {
                MessageBox.Show("No records found!");
                return;
            }

            int searchId;
            if (!int.TryParse(txtSearchID.Text, out searchId))
            {
                MessageBox.Show("Enter a valid numeric ID to search!");
                return;
            }

            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].ID == searchId)
                {
                    index = i; // update index to the found task
                    DisplayTask(tasks[i]);
                    return;
                }
            }

            MessageBox.Show("Task not found!");
        }
        private void DisplayTask(MyTask task)
        {
            txtID.Text = task.ID.ToString();
            txtTitle.Text = task.Title;
            txtDescription.Text = task.Description;
            dateTimePicker1.Value = task.Date;
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "All Files|*.*";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = openFile.FileName;
            }
        }

        private void btnSaveAll_Click(object sender, EventArgs e)
        {
            if (tasks.Count == 0)
            {
                MessageBox.Show("No tasks to save!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Text Files|*.txt";
            saveFile.Title = "Save All Tasks";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFile.FileName))
                {
                    foreach (MyTask task in tasks)
                    {
                        writer.WriteLine($"ID: {task.ID}");
                        writer.WriteLine($"Title: {task.Title}");
                        writer.WriteLine($"Description: {task.Description}");
                        writer.WriteLine($"Date: {task.Date}");
                        writer.WriteLine($"Completed: {task.Completed}");
                        writer.WriteLine($"File Path: {task.FilePath}");
                        writer.WriteLine("-----------------------------------");
                    }
                }

                MessageBox.Show("All tasks saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}

    