using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Transaction
{
    public partial class AddUser : Form
    {
        public AddUser()
        {
            InitializeComponent();
        }

        private void AddUser_Load(object sender, EventArgs e)
        {
            // ตั้งค่า Label
            label1.Text = "อีเมล์";
            label2.Text = "ชื่อ";
            label3.Text = "นามสกุล";
            label4.Text = "ตำแหน่ง";
            label5.Text = "รหัสผ่าน";
            label6.Text = "ยืนยันรหัสผ่าน";

            // ตั้งค่าปุ่ม
            btnSave.Text = "บันทึก";
            btnClear.Text = "ล้างข้อมูล";

            // ซ่อน error labels
            lbMsg.Text = "";
            lbEmailErr.Text = "";
            lbPwdErr.Text = "";
            lbCfPwdErr.Text = "";

            // ตั้งค่าสี error labels
            lbMsg.ForeColor = Color.Green;
            lbEmailErr.ForeColor = Color.Red;
            lbPwdErr.ForeColor = Color.Red;
            lbCfPwdErr.ForeColor = Color.Red;

            // ตั้งค่า password fields
            txtPassword.PasswordChar = '*';
            txtCfPassword.PasswordChar = '*';

            // กำหนดตัวเลือกใน cboPosition
            setPosition();
        }

        //--------กำหนดตัวเลือกใน cboPosition--------
        public void setPosition()
        {
            cboPosition.Items.Add("Manager");
            cboPosition.Items.Add("IT Developer");
            cboPosition.Items.Add("Project Manager");
            cboPosition.Items.Add("UX/UI Designer");
            cboPosition.Items.Add("Database Admin");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // ล้าง error messages
            ClearErrors();

            // ตรวจสอบข้อมูล
            if (!ValidateInput())
            {
                return;
            }

            // บันทึกข้อมูล
            SaveUser();
        }

        private bool ValidateInput()
        {
            bool isValid = true;

            // ตรวจสอบอีเมล์
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lbEmailErr.Text = "กรุณากรอกอีเมล์";
                isValid = false;
            }
            else if (!IsValidEmail(txtEmail.Text))
            {
                lbEmailErr.Text = "รูปแบบอีเมล์ไม่ถูกต้อง";
                isValid = false;
            }

            // ตรวจสอบชื่อ
            if (string.IsNullOrWhiteSpace(txtFirstname.Text))
            {
                lbMsg.ForeColor = Color.Red;
                lbMsg.Text = "กรุณากรอกชื่อ";
                isValid = false;
            }

            // ตรวจสอบนามสกุล
            if (string.IsNullOrWhiteSpace(txtLastname.Text))
            {
                lbMsg.ForeColor = Color.Red;
                lbMsg.Text = "กรุณากรอกนามสกุล";
                isValid = false;
            }

            // ตรวจสอบรหัสผ่าน
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lbPwdErr.Text = "กรุณากรอกรหัสผ่าน";
                isValid = false;
            }
            else if (txtPassword.Text.Length < 6)
            {
                lbPwdErr.Text = "รหัสผ่านต้องมีอย่างน้อย 6 ตัวอักษร";
                isValid = false;
            }

            // ตรวจสอบยืนยันรหัสผ่าน
            if (string.IsNullOrWhiteSpace(txtCfPassword.Text))
            {
                lbCfPwdErr.Text = "กรุณายืนยันรหัสผ่าน";
                isValid = false;
            }
            else if (txtPassword.Text != txtCfPassword.Text)
            {
                lbCfPwdErr.Text = "รหัสผ่านไม่ตรงกัน";
                isValid = false;
            }

            return isValid;
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void SaveUser()
        {
            try
            {
                using (SqlConnection conn = DBConnect.Company_DB_Connect())
                {
                    // ตรวจสอบว่า userID ซ้ำหรือไม่
                    string checkSql = "SELECT COUNT(*) FROM users WHERE userID = @userID";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@userID", txtEmail.Text.Trim());
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            lbEmailErr.Text = "อีเมล์นี้มีอยู่ในระบบแล้ว";
                            return;
                        }
                    }

                    // บันทึกข้อมูลผู้ใช้ใหม่
                    string sql = "INSERT INTO users (userID, firstname, lastname, position, password) VALUES (@userID, @firstname, @lastname, @position, @password)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@userID", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@firstname", txtFirstname.Text.Trim());
                        cmd.Parameters.AddWithValue("@lastname", txtLastname.Text.Trim());
                        cmd.Parameters.AddWithValue("@position", cboPosition.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                lbMsg.ForeColor = Color.Green;
                lbMsg.Text = "บันทึกข้อมูลสำเร็จ";
                MessageBox.Show("เพิ่มผู้ใช้เรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ล้างข้อมูลหลังบันทึกสำเร็จ
                ClearForm();
            }
            catch (SqlException ex)
            {
                lbMsg.ForeColor = Color.Red;
                lbMsg.Text = "เกิดข้อผิดพลาด";
                MessageBox.Show($"เกิดข้อผิดพลาดในการบันทึกข้อมูล:\n{ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ClearErrors();
        }

        private void ClearForm()
        {
            txtEmail.Text = "";
            txtFirstname.Text = "";
            txtLastname.Text = "";
            cboPosition.SelectedIndex = -1;
            cboPosition.Text = "";
            txtPassword.Text = "";
            txtCfPassword.Text = "";
            txtEmail.Focus();
        }

        private void ClearErrors()
        {
            lbMsg.Text = "";
            lbEmailErr.Text = "";
            lbPwdErr.Text = "";
            lbCfPwdErr.Text = "";
        }
    }
}
