namespace EmployeeManagementSystem
{
    partial class tasks
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.add_task_T_task = new System.Windows.Forms.TextBox();
            this.add_task_T_compliteDown = new System.Windows.Forms.TextBox();
            this.add_task_T_compliteTimeStart = new System.Windows.Forms.TextBox();
            this.add_task_T_ispi = new System.Windows.Forms.TextBox();
            this.add_task_T_isp = new System.Windows.Forms.TextBox();
            this.add_task_T_name = new System.Windows.Forms.TextBox();
            this.task_I_dataDown = new System.Windows.Forms.Label();
            this.task_I_data_lod = new System.Windows.Forms.Label();
            this.task_I_task = new System.Windows.Forms.Label();
            this.task_I_ykz = new System.Windows.Forms.Label();
            this.task_I_ykz_isp = new System.Windows.Forms.Label();
            this.Task_l_name_work = new System.Windows.Forms.Label();
            this.delete_btn = new System.Windows.Forms.Button();
            this.Add_btn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.taks_dataGridView = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.taks_dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // add_task_T_task
            // 
            this.add_task_T_task.Location = new System.Drawing.Point(513, 462);
            this.add_task_T_task.Name = "add_task_T_task";
            this.add_task_T_task.Size = new System.Drawing.Size(100, 20);
            this.add_task_T_task.TabIndex = 40;
            // 
            // add_task_T_compliteDown
            // 
            this.add_task_T_compliteDown.Location = new System.Drawing.Point(549, 537);
            this.add_task_T_compliteDown.Name = "add_task_T_compliteDown";
            this.add_task_T_compliteDown.Size = new System.Drawing.Size(189, 20);
            this.add_task_T_compliteDown.TabIndex = 38;
            // 
            // add_task_T_compliteTimeStart
            // 
            this.add_task_T_compliteTimeStart.Location = new System.Drawing.Point(231, 536);
            this.add_task_T_compliteTimeStart.Name = "add_task_T_compliteTimeStart";
            this.add_task_T_compliteTimeStart.Size = new System.Drawing.Size(189, 20);
            this.add_task_T_compliteTimeStart.TabIndex = 37;
            // 
            // add_task_T_ispi
            // 
            this.add_task_T_ispi.Location = new System.Drawing.Point(231, 504);
            this.add_task_T_ispi.Name = "add_task_T_ispi";
            this.add_task_T_ispi.Size = new System.Drawing.Size(188, 20);
            this.add_task_T_ispi.TabIndex = 36;
            // 
            // add_task_T_isp
            // 
            this.add_task_T_isp.Location = new System.Drawing.Point(236, 477);
            this.add_task_T_isp.Name = "add_task_T_isp";
            this.add_task_T_isp.Size = new System.Drawing.Size(174, 20);
            this.add_task_T_isp.TabIndex = 35;
            this.add_task_T_isp.TextChanged += new System.EventHandler(this.add_task_T_isp_TextChanged);
            // 
            // add_task_T_name
            // 
            this.add_task_T_name.Location = new System.Drawing.Point(237, 451);
            this.add_task_T_name.Name = "add_task_T_name";
            this.add_task_T_name.Size = new System.Drawing.Size(174, 20);
            this.add_task_T_name.TabIndex = 34;
            this.add_task_T_name.TextChanged += new System.EventHandler(this.add_task_T_name_TextChanged);
            // 
            // task_I_dataDown
            // 
            this.task_I_dataDown.AutoSize = true;
            this.task_I_dataDown.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_I_dataDown.ForeColor = System.Drawing.Color.AliceBlue;
            this.task_I_dataDown.Location = new System.Drawing.Point(445, 536);
            this.task_I_dataDown.Name = "task_I_dataDown";
            this.task_I_dataDown.Size = new System.Drawing.Size(98, 18);
            this.task_I_dataDown.TabIndex = 31;
            this.task_I_dataDown.Text = "Выпонить до:";
            // 
            // task_I_data_lod
            // 
            this.task_I_data_lod.AutoSize = true;
            this.task_I_data_lod.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_I_data_lod.ForeColor = System.Drawing.Color.AliceBlue;
            this.task_I_data_lod.Location = new System.Drawing.Point(120, 535);
            this.task_I_data_lod.Name = "task_I_data_lod";
            this.task_I_data_lod.Size = new System.Drawing.Size(105, 18);
            this.task_I_data_lod.TabIndex = 26;
            this.task_I_data_lod.Text = "Выполнить от:";
            // 
            // task_I_task
            // 
            this.task_I_task.AutoSize = true;
            this.task_I_task.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_I_task.ForeColor = System.Drawing.Color.AliceBlue;
            this.task_I_task.Location = new System.Drawing.Point(445, 462);
            this.task_I_task.Name = "task_I_task";
            this.task_I_task.Size = new System.Drawing.Size(62, 18);
            this.task_I_task.TabIndex = 32;
            this.task_I_task.Text = "Задача:";
            // 
            // task_I_ykz
            // 
            this.task_I_ykz.AutoSize = true;
            this.task_I_ykz.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_I_ykz.ForeColor = System.Drawing.Color.AliceBlue;
            this.task_I_ykz.Location = new System.Drawing.Point(68, 476);
            this.task_I_ykz.Name = "task_I_ykz";
            this.task_I_ykz.Size = new System.Drawing.Size(163, 18);
            this.task_I_ykz.TabIndex = 30;
            this.task_I_ykz.Text = "Указал на исполнение:";
            // 
            // task_I_ykz_isp
            // 
            this.task_I_ykz_isp.AutoSize = true;
            this.task_I_ykz_isp.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_I_ykz_isp.ForeColor = System.Drawing.Color.AliceBlue;
            this.task_I_ykz_isp.Location = new System.Drawing.Point(121, 502);
            this.task_I_ykz_isp.Name = "task_I_ykz_isp";
            this.task_I_ykz_isp.Size = new System.Drawing.Size(104, 18);
            this.task_I_ykz_isp.TabIndex = 29;
            this.task_I_ykz_isp.Text = "Исполнитель: ";
            // 
            // Task_l_name_work
            // 
            this.Task_l_name_work.AutoSize = true;
            this.Task_l_name_work.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Task_l_name_work.ForeColor = System.Drawing.Color.AliceBlue;
            this.Task_l_name_work.Location = new System.Drawing.Point(100, 450);
            this.Task_l_name_work.Name = "Task_l_name_work";
            this.Task_l_name_work.Size = new System.Drawing.Size(131, 18);
            this.Task_l_name_work.TabIndex = 28;
            this.Task_l_name_work.Text = "Название Работы:";
            // 
            // delete_btn
            // 
            this.delete_btn.ForeColor = System.Drawing.Color.White;
            this.delete_btn.Location = new System.Drawing.Point(663, 415);
            this.delete_btn.Name = "delete_btn";
            this.delete_btn.Size = new System.Drawing.Size(200, 40);
            this.delete_btn.TabIndex = 25;
            this.delete_btn.Text = "Delete";
            this.delete_btn.UseVisualStyleBackColor = true;
            this.delete_btn.Click += new System.EventHandler(this.delete_btn_Click_1);
            // 
            // Add_btn
            // 
            this.Add_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(11)))), ((int)(((byte)(97)))));
            this.Add_btn.ForeColor = System.Drawing.Color.White;
            this.Add_btn.Location = new System.Drawing.Point(15, 406);
            this.Add_btn.Name = "Add_btn";
            this.Add_btn.Size = new System.Drawing.Size(200, 40);
            this.Add_btn.TabIndex = 24;
            this.Add_btn.Text = "Add";
            this.Add_btn.UseVisualStyleBackColor = false;
            this.Add_btn.Click += new System.EventHandler(this.Add_btn_Click_1);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(55)))), ((int)(((byte)(122)))));
            this.panel1.Controls.Add(this.taks_dataGridView);
            this.panel1.Location = new System.Drawing.Point(15, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(849, 381);
            this.panel1.TabIndex = 33;
            // 
            // taks_dataGridView
            // 
            this.taks_dataGridView.BackgroundColor = System.Drawing.Color.DarkGray;
            this.taks_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.taks_dataGridView.GridColor = System.Drawing.Color.Azure;
            this.taks_dataGridView.Location = new System.Drawing.Point(17, 21);
            this.taks_dataGridView.Name = "taks_dataGridView";
            this.taks_dataGridView.Size = new System.Drawing.Size(813, 341);
            this.taks_dataGridView.TabIndex = 0;
            // 
            // tasks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(11)))), ((int)(((byte)(97)))));
            this.Controls.Add(this.add_task_T_task);
            this.Controls.Add(this.add_task_T_compliteDown);
            this.Controls.Add(this.add_task_T_compliteTimeStart);
            this.Controls.Add(this.add_task_T_ispi);
            this.Controls.Add(this.add_task_T_isp);
            this.Controls.Add(this.add_task_T_name);
            this.Controls.Add(this.task_I_dataDown);
            this.Controls.Add(this.task_I_data_lod);
            this.Controls.Add(this.task_I_task);
            this.Controls.Add(this.task_I_ykz);
            this.Controls.Add(this.task_I_ykz_isp);
            this.Controls.Add(this.Task_l_name_work);
            this.Controls.Add(this.delete_btn);
            this.Controls.Add(this.Add_btn);
            this.Controls.Add(this.panel1);
            this.Name = "tasks";
            this.Size = new System.Drawing.Size(875, 565);
            this.Load += new System.EventHandler(this.tasks_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.taks_dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox add_task_T_task;
        private System.Windows.Forms.TextBox add_task_T_compliteDown;
        private System.Windows.Forms.TextBox add_task_T_compliteTimeStart;
        private System.Windows.Forms.TextBox add_task_T_ispi;
        private System.Windows.Forms.TextBox add_task_T_isp;
        private System.Windows.Forms.TextBox add_task_T_name;
        private System.Windows.Forms.Label task_I_dataDown;
        private System.Windows.Forms.Label task_I_data_lod;
        private System.Windows.Forms.Label task_I_task;
        private System.Windows.Forms.Label task_I_ykz;
        private System.Windows.Forms.Label task_I_ykz_isp;
        private System.Windows.Forms.Label Task_l_name_work;
        private System.Windows.Forms.Button Add_btn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView taks_dataGridView;
        private System.Windows.Forms.Button delete_btn;
    }
}
