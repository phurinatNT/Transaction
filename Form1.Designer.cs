namespace Transaction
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
            label1 = new Label();
            txtID = new Label();
            txtName = new Label();
            txtDesc = new Label();
            txtPhone = new Label();
            txtEmail = new Label();
            btnNew = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            dgvDepartment = new DataGridView();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDepartment).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 48);
            label1.Name = "label1";
            label1.Size = new Size(68, 15);
            label1.TabIndex = 0;
            label1.Text = "ข้อมูลแผนก";
            // 
            // txtID
            // 
            txtID.AutoSize = true;
            txtID.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtID.Location = new Point(501, 86);
            txtID.Name = "txtID";
            txtID.Size = new Size(58, 15);
            txtID.TabIndex = 1;
            txtID.Text = "รหัสแผนก";
            // 
            // txtName
            // 
            txtName.AutoSize = true;
            txtName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtName.Location = new Point(506, 117);
            txtName.Name = "txtName";
            txtName.Size = new Size(53, 15);
            txtName.TabIndex = 2;
            txtName.Text = "ชื่อแผนก";
            // 
            // txtDesc
            // 
            txtDesc.AutoSize = true;
            txtDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDesc.Location = new Point(503, 152);
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(56, 15);
            txtDesc.TabIndex = 3;
            txtDesc.Text = "หมายเหตุ";
            // 
            // txtPhone
            // 
            txtPhone.AutoSize = true;
            txtPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPhone.Location = new Point(508, 324);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(51, 15);
            txtPhone.TabIndex = 4;
            txtPhone.Text = "โทรศัพท์";
            // 
            // txtEmail
            // 
            txtEmail.AutoSize = true;
            txtEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(526, 364);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(33, 15);
            txtEmail.TabIndex = 5;
            txtEmail.Text = "อีเมล";
            // 
            // btnNew
            // 
            btnNew.FlatStyle = FlatStyle.System;
            btnNew.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNew.ForeColor = SystemColors.ActiveBorder;
            btnNew.Location = new Point(565, 412);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(96, 53);
            btnNew.TabIndex = 6;
            btnNew.Text = "➕";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.DarkCyan;
            btnSave.Location = new Point(667, 412);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 53);
            btnSave.TabIndex = 7;
            btnSave.Text = "💾";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.Red;
            btnDelete.Location = new Point(769, 412);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 53);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "❌";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvDepartment
            // 
            dgvDepartment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepartment.Location = new Point(39, 66);
            dgvDepartment.Name = "dgvDepartment";
            dgvDepartment.Size = new Size(421, 399);
            dgvDepartment.TabIndex = 9;
            dgvDepartment.CellMouseUp += dgvDepartment_CellMouseUp;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(565, 83);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(96, 23);
            textBox1.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(565, 117);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(300, 23);
            textBox2.TabIndex = 11;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(565, 152);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(300, 128);
            textBox3.TabIndex = 12;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(565, 321);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(300, 23);
            textBox4.TabIndex = 13;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(565, 361);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(300, 23);
            textBox5.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 600);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(dgvDepartment);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtDesc);
            Controls.Add(txtName);
            Controls.Add(txtID);
            Controls.Add(label1);
            Name = "Form1";
            Text = "จัดการข้อมูลแผนก";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDepartment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label txtID;
        private Label txtName;
        private Label txtDesc;
        private Label txtPhone;
        private Label txtEmail;
        private Button btnNew;
        private Button btnSave;
        private Button btnDelete;
        private DataGridView dgvDepartment;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
    }
}
