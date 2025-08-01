using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class tasks : UserControl
    {
        public tasks()
        {
            InitializeComponent();
        }
        public void RefreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }


        }
        private void tasks_Load(object sender, EventArgs e)
        {
            LoadTasks();
        }

        

        private void taks_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
        private void LoadTasks()
        {
            using (SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Hellyx\Desktop\ManagementSystem\EmployeeManagementSystem\EmployeeManagementSystem\employee.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                string query = "SELECT * FROM Tasks";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connect);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                taks_dataGridView.DataSource = dt;
            }
        }

        private void Add_btn_Click_1(object sender, EventArgs e)
        {
            DateTime startDate, endDate;

            if (!DateTime.TryParse(add_task_T_compliteTimeStart.Text, out startDate))
            {
                MessageBox.Show("Введите корректную дату начала задачи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!DateTime.TryParse(add_task_T_compliteDown.Text, out endDate))
            {
                MessageBox.Show("Введите корректную дату окончания задачи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Hellyx\Desktop\ManagementSystem\EmployeeManagementSystem\EmployeeManagementSystem\employee.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                string query = "INSERT INTO Tasks (TaskName, AssignedBy, AssignedTo, StartDate, EndDate, Description) " +
                               "VALUES (@TaskName, @AssignedBy, @AssignedTo, @StartDate, @EndDate, @Description)";
                using (SqlCommand cmd = new SqlCommand(query, connect))
                {
                    cmd.Parameters.AddWithValue("@TaskName", add_task_T_name.Text);
                    cmd.Parameters.AddWithValue("@AssignedBy", add_task_T_isp.Text);
                    cmd.Parameters.AddWithValue("@AssignedTo", add_task_T_ispi.Text);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    cmd.Parameters.AddWithValue("@Description", add_task_T_task.Text);

                    connect.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LoadTasks();
        }


        private void delete_btn_Click_1(object sender, EventArgs e)
        {
            if (taks_dataGridView.SelectedRows.Count > 0)
            {
                int selectedTaskID = Convert.ToInt32(taks_dataGridView.SelectedRows[0].Cells["TaskID"].Value);
                using (SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Hellyx\Desktop\ManagementSystem\EmployeeManagementSystem\EmployeeManagementSystem\employee.mdf;Integrated Security=True;Connect Timeout=30"))
                {
                    string query = "DELETE FROM Tasks WHERE TaskID = @TaskID";
                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    {
                        cmd.Parameters.AddWithValue("@TaskID", selectedTaskID);
                        connect.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadTasks();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите задачу для удаления.");
            }

        }

        private void add_task_T_id_TextChanged(object sender, EventArgs e)
        {

        }

        private void add_task_T_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void add_task_T_isp_TextChanged(object sender, EventArgs e)
        {

        }

        private void taks_dataGridView_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
