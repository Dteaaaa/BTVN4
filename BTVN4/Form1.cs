using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN4
{
    public partial class Form1 : Form
    {
        // ================================
        //   DANH SÁCH SINH VIÊN
        // ================================
        List<SinhVien> danhSachSV = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();

            // TẮT AUTO TẠO CỘT (QUAN TRỌNG)
            dataGridView1.AutoGenerateColumns = false;
        }

        // ================================
        //   CLASS SINH VIÊN
        // ================================
        public class SinhVien
        {
            public string MSSV { get; set; }
            public string HoTen { get; set; }
            public string GioiTinh { get; set; }
            public double DiemTB { get; set; }
            public string Khoa { get; set; }
        }

        // ================================
        //   HÀM LOAD DỮ LIỆU VÀO BẢNG
        // ================================
        private void LoadData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = danhSachSV;
        }

        // ================================
        //   HÀM ĐẾM SỐ NAM – NỮ
        // ================================
        private void DemSoLuong()
        {
            int soNam = danhSachSV.Count(sv => sv.GioiTinh == "Nam");
            int soNu = danhSachSV.Count(sv => sv.GioiTinh == "Nữ");

            txtNam.Text = soNam.ToString();     // ô đếm NAM
            textBox4.Text = soNu.ToString();    // ô đếm NỮ
        }

        // ================================
        //   XÓA TRẮNG Ô NHẬP
        // ================================
        private void ClearInput()
        {
            txtMSV.Clear();
            txtHoTen.Clear();
            txtDiem.Clear();
            rbtNam.Checked = false;
            rbtNu.Checked = false;
            comboBox1.SelectedIndex = -1;
        }

        // ================================
        //   NÚT THÊM (button1)
        // ================================
        private void button1_Click(object sender, EventArgs e)
        {
            if (txtMSV.Text == "" || txtHoTen.Text == "" || txtDiem.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            SinhVien sv = new SinhVien()
            {
                MSSV = txtMSV.Text,
                HoTen = txtHoTen.Text,
                GioiTinh = rbtNam.Checked ? "Nam" : "Nữ",
                DiemTB = double.Parse(txtDiem.Text),
                Khoa = comboBox1.Text
            };

            danhSachSV.Add(sv);
            LoadData();
            DemSoLuong();    // <--- Cập nhật số lượng Nam/Nữ
            ClearInput();
        }

        // ================================
        //   NÚT XÓA (button2)
        // ================================
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn sinh viên cần xóa!", "Thông báo");
                return;
            }

            string mssv = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            var sv = danhSachSV.FirstOrDefault(s => s.MSSV == mssv);

            if (sv != null)
            {
                danhSachSV.Remove(sv);
                LoadData();
                DemSoLuong();   // <--- Cập nhật số lượng Nam/Nữ
                ClearInput();
            }
        }

        // ================================
        //   CLICK VÀO BẢNG → ĐIỀN LÊN Ô NHẬP
        // ================================
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMSV.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtHoTen.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

                string gt = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                if (gt == "Nam") rbtNam.Checked = true;
                else rbtNu.Checked = true;

                txtDiem.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }

        // ================================
        //   CÁC EVENT KHÁC (để trống)
        // ================================
        private void rbtNu_CheckedChanged(object sender, EventArgs e) { }
        private void rbtNam_CheckedChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void txtNam_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtMSV_TextChanged(object sender, EventArgs e) { }
        private void txtHoTen_TextChanged(object sender, EventArgs e) { }
        private void txtDiem_TextChanged(object sender, EventArgs e) { }
    }
}
