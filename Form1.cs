using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Transaction
{
    public partial class Form1 : Form
    {
        private string dept_id = "";
        private string action = "";

        public Form1()
        {
            InitializeComponent();
        }

        // 8. เรียกใช้ฟังก์ชัน ShowAllDepartment() ในเหตุการณ์ Form_Load()
        private void Form1_Load(object sender, EventArgs e)
        {
            ShowAllDepartment();
        }

        private void ShowAllDepartment()
        {
            try
            {
                using (SqlConnection conn = DBConnect.Company_DB_Connect())
                {
                    string sql = "SELECT * From department Order By dept_id";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvDepartment.DataSource = dt;
                    }
                }

                if (dgvDepartment.Columns.Count >= 5)
                {
                    //----format dgvDepartment----
                    //แสดง-ซ่อนคอลัมน์
                    dgvDepartment.Columns[0].Visible = true;
                    dgvDepartment.Columns[1].Visible = true;
                    dgvDepartment.Columns[2].Visible = false;
                    dgvDepartment.Columns[3].Visible = false;
                    dgvDepartment.Columns[4].Visible = false;

                    //กำหนดข้อความบนส่วนหัวตาราง
                    dgvDepartment.Columns[0].HeaderText = "รหัสแผนก";
                    dgvDepartment.Columns[1].HeaderText = "ชื่อแผนก";

                    //กำหนดความกว้างคอลัมน์
                    dgvDepartment.Columns[0].Width = 100;
                    dgvDepartment.Columns[1].Width = 220;
                }

                //กำหนดสีพื้นหลังแบบสลับ
                dgvDepartment.RowsDefaultCellStyle.BackColor = Color.Beige;
                dgvDepartment.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;

                //กำหนดฟอนต์
                dgvDepartment.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 11, FontStyle.Bold);
                dgvDepartment.DefaultCellStyle.Font = new Font("Tahoma", 11);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการเชื่อมต่อฐานข้อมูล:\n{ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 9. เขียนคำสั่งควบคุมเหตุการณ์เมื่อคลิกที่ปุ่ม + (btnNew)
        private void btnNew_Click(object sender, EventArgs e)
        {
            action = "add";
            dept_id = "";

            // เคลียร์ข้อมูลใน TextBox
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";

            // ให้ textBox1 (รหัสแผนก) สามารถแก้ไขได้
            textBox1.Enabled = true;
            textBox1.Focus();
        }

        // 10. เขียนคำสั่งควบคุมเหตุการณ์ CellMouseUp() ของ dgvDepartment
        private void dgvDepartment_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                action = "edit";

                // ดึงข้อมูลจากแถวที่เลือก
                DataGridViewRow row = dgvDepartment.Rows[e.RowIndex];

                dept_id = row.Cells[0].Value?.ToString() ?? "";
                textBox1.Text = row.Cells[0].Value?.ToString() ?? "";
                textBox2.Text = row.Cells[1].Value?.ToString() ?? "";
                textBox3.Text = row.Cells[2].Value?.ToString() ?? "";
                textBox4.Text = row.Cells[3].Value?.ToString() ?? "";
                textBox5.Text = row.Cells[4].Value?.ToString() ?? "";

                // ไม่ให้แก้ไขรหัสแผนก
                textBox1.Enabled = false;
            }
        }

        // 11. สร้างฟังก์ชันสำหรับลบข้อมูลแผนก ชื่อ DeleteRecord()
        private void DeleteRecord()
        {
            try
            {
                using (SqlConnection conn = DBConnect.Company_DB_Connect())
                {
                    string sql = "DELETE FROM department WHERE dept_id = @dept_id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dept_id", dept_id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("ลบข้อมูลเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // รีเฟรชข้อมูล
                ShowAllDepartment();

                // เคลียร์ TextBox
                ClearTextBoxes();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการลบข้อมูล:\n{ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 12. เขียนคำสั่งควบคุมเหตุการณ์เมื่อคลิกปุ่ม x (btnDelete)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(dept_id))
            {
                MessageBox.Show("กรุณาเลือกข้อมูลที่ต้องการลบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("คุณต้องการลบข้อมูลนี้หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DeleteRecord();
            }
        }

        // 14. สร้างฟังก์ชันสำหรับเพิ่มข้อมูล ชื่อ InsertRecord()
        private void InsertRecord()
        {
            try
            {
                using (SqlConnection conn = DBConnect.Company_DB_Connect())
                {
                    string sql = "INSERT INTO department (dept_id, dept_name, dept_desc, dept_phone, dept_Email) VALUES (@dept_id, @dept_name, @dept_desc, @dept_phone, @dept_Email)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dept_id", textBox1.Text);
                        cmd.Parameters.AddWithValue("@dept_name", textBox2.Text);
                        cmd.Parameters.AddWithValue("@dept_desc", textBox3.Text);
                        cmd.Parameters.AddWithValue("@dept_phone", textBox4.Text);
                        cmd.Parameters.AddWithValue("@dept_Email", textBox5.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("เพิ่มข้อมูลเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // รีเฟรชข้อมูล
                ShowAllDepartment();

                // เคลียร์ TextBox
                ClearTextBoxes();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการเพิ่มข้อมูล:\n{ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 15 & 17. เขียนคำสั่งควบคุมเหตุการณ์ คลิกที่ปุ่ม Save (btnSave)
        private void btnSave_Click(object sender, EventArgs e)
        {
            // ตรวจสอบว่าได้เลือก action หรือยัง
            if (string.IsNullOrEmpty(action))
            {
                MessageBox.Show("กรุณากดปุ่ม + เพื่อเพิ่มข้อมูลใหม่ หรือเลือกข้อมูลจากตารางเพื่อแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ตรวจสอบข้อมูล
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("กรุณากรอกรหัสแผนกและชื่อแผนก", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ตรวจสอบความยาวรหัสแผนก (char(3) ในฐานข้อมูล)
            if (textBox1.Text.Length > 3)
            {
                MessageBox.Show("รหัสแผนกต้องไม่เกิน 3 ตัวอักษร", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (action == "add")
            {
                InsertRecord();
            }
            else if (action == "edit")
            {
                UpdateRecord();
            }
        }

        // 17. สร้างฟังก์ชัน UpdateRecord() เพื่อแก้ไขข้อมูล
        private void UpdateRecord()
        {
            try
            {
                using (SqlConnection conn = DBConnect.Company_DB_Connect())
                {
                    string sql = "UPDATE department SET dept_name = @dept_name, dept_desc = @dept_desc, dept_phone = @dept_phone, dept_Email = @dept_Email WHERE dept_id = @dept_id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dept_id", dept_id);
                        cmd.Parameters.AddWithValue("@dept_name", textBox2.Text);
                        cmd.Parameters.AddWithValue("@dept_desc", textBox3.Text);
                        cmd.Parameters.AddWithValue("@dept_phone", textBox4.Text);
                        cmd.Parameters.AddWithValue("@dept_Email", textBox5.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("แก้ไขข้อมูลเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // รีเฟรชข้อมูล
                ShowAllDepartment();

                // เคลียร์ TextBox
                ClearTextBoxes();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการแก้ไขข้อมูล:\n{ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ฟังก์ชันช่วยเคลียร์ TextBox
        private void ClearTextBoxes()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox1.Enabled = true;
            dept_id = "";
            action = "";
        }
    }
}
