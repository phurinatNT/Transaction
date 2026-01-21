namespace Transaction
{
    partial class AddUser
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtEmail = new TextBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            txtPassword = new TextBox();
            txtCfPassword = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            lbMsg = new Label();
            lbEmailErr = new Label();
            lbPwdErr = new Label();
            lbCfPwdErr = new Label();
            cboPosition = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label1.Location = new Point(306, 86);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(54, 25);
            label1.TabIndex = 0;
            label1.Text = "อีเมล์";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label2.Location = new Point(323, 165);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(37, 25);
            label2.TabIndex = 1;
            label2.Text = "ชื่อ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label3.Location = new Point(276, 243);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 2;
            label3.Text = "นามสกุล";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label4.Location = new Point(280, 320);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(80, 25);
            label4.TabIndex = 3;
            label4.Text = "ตำแหน่ง";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label5.Location = new Point(277, 393);
            label5.Margin = new Padding(6, 0, 6, 0);
            label5.Name = "label5";
            label5.Size = new Size(83, 25);
            label5.TabIndex = 4;
            label5.Text = "รหัสผ่าน";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label6.Location = new Point(229, 467);
            label6.Margin = new Padding(6, 0, 6, 0);
            label6.Name = "label6";
            label6.Size = new Size(131, 25);
            label6.TabIndex = 5;
            label6.Text = "ยืนยันรหัสผ่าน";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(372, 77);
            txtEmail.Margin = new Padding(6);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(738, 39);
            txtEmail.TabIndex = 6;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(372, 156);
            txtFirstname.Margin = new Padding(6);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(738, 39);
            txtFirstname.TabIndex = 7;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(372, 234);
            txtLastname.Margin = new Padding(6);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(738, 39);
            txtLastname.TabIndex = 8;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtPassword.Location = new Point(372, 390);
            txtPassword.Margin = new Padding(6);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(738, 33);
            txtPassword.TabIndex = 10;
            // 
            // txtCfPassword
            // 
            txtCfPassword.Location = new Point(372, 461);
            txtCfPassword.Margin = new Padding(6);
            txtCfPassword.Name = "txtCfPassword";
            txtCfPassword.Size = new Size(738, 39);
            txtCfPassword.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Lime;
            btnSave.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnSave.ForeColor = SystemColors.ControlText;
            btnSave.Location = new Point(496, 623);
            btnSave.Margin = new Padding(6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 49);
            btnSave.TabIndex = 12;
            btnSave.Text = "บันทึก";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Red;
            btnClear.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnClear.Location = new Point(766, 623);
            btnClear.Margin = new Padding(6);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 49);
            btnClear.TabIndex = 13;
            btnClear.Text = "เคลียร์";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lbMsg
            // 
            lbMsg.AutoSize = true;
            lbMsg.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lbMsg.Location = new Point(276, 752);
            lbMsg.Margin = new Padding(6, 0, 6, 0);
            lbMsg.Name = "lbMsg";
            lbMsg.Size = new Size(21, 25);
            lbMsg.TabIndex = 14;
            lbMsg.Text = "*";
            // 
            // lbEmailErr
            // 
            lbEmailErr.AutoSize = true;
            lbEmailErr.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lbEmailErr.Location = new Point(1159, 86);
            lbEmailErr.Margin = new Padding(6, 0, 6, 0);
            lbEmailErr.Name = "lbEmailErr";
            lbEmailErr.Size = new Size(21, 25);
            lbEmailErr.TabIndex = 15;
            lbEmailErr.Text = "*";
            // 
            // lbPwdErr
            // 
            lbPwdErr.AutoSize = true;
            lbPwdErr.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lbPwdErr.Location = new Point(1159, 398);
            lbPwdErr.Margin = new Padding(6, 0, 6, 0);
            lbPwdErr.Name = "lbPwdErr";
            lbPwdErr.Size = new Size(21, 25);
            lbPwdErr.TabIndex = 16;
            lbPwdErr.Text = "*";
            // 
            // lbCfPwdErr
            // 
            lbCfPwdErr.AutoSize = true;
            lbCfPwdErr.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lbCfPwdErr.Location = new Point(1159, 475);
            lbCfPwdErr.Margin = new Padding(6, 0, 6, 0);
            lbCfPwdErr.Name = "lbCfPwdErr";
            lbCfPwdErr.Size = new Size(21, 25);
            lbCfPwdErr.TabIndex = 17;
            lbCfPwdErr.Text = "*";
            // 
            // cboPosition
            // 
            cboPosition.FormattingEnabled = true;
            cboPosition.Location = new Point(372, 311);
            cboPosition.Name = "cboPosition";
            cboPosition.Size = new Size(738, 40);
            cboPosition.TabIndex = 18;
            // 
            // AddUser
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1444, 881);
            Controls.Add(cboPosition);
            Controls.Add(lbCfPwdErr);
            Controls.Add(lbPwdErr);
            Controls.Add(lbEmailErr);
            Controls.Add(lbMsg);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(txtCfPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(txtEmail);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Margin = new Padding(6);
            Name = "AddUser";
            Text = "AddUser";
            Load += AddUser_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtEmail;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private TextBox txtPassword;
        private TextBox txtCfPassword;
        private Button btnSave;
        private Button btnClear;
        private Label lbMsg;
        private Label lbEmailErr;
        private Label lbPwdErr;
        private Label lbCfPwdErr;
        private ComboBox cboPosition;
    }
}