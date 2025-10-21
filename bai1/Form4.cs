using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai1
{

    public partial class Form4 : Form
    {
        List<SinhVien> dsSV = new List<SinhVien>();
        int index = 0;
        public Form4()
        {
            InitializeComponent();
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            if (dsSV.Count == 0)
            {
                MessageBox.Show("Chưa có sinh viên nào để ghi!", "Thông báo");
                return;
            }

            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                using (FileStream fs = new FileStream("input4.txt", FileMode.Create))
                {
                    bf.Serialize(fs, dsSV);
                }

                MessageBox.Show("Đã ghi file input4.txt thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName1.Text.Trim();
                string phone = txtPhone1.Text.Trim();
                string idStr = txtID1.Text.Trim();
                float d1 = float.Parse(txtC1W.Text);
                float d2 = float.Parse(txtC2W.Text);
                float d3 = float.Parse(txtC3W.Text);

                // Kiểm tra hợp lệ
                if (idStr.Length != 8 || !int.TryParse(idStr, out int id))
                {
                    MessageBox.Show("MSSV phải là 8 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (phone.Length != 10 || !phone.StartsWith("0"))
                {
                    MessageBox.Show("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (d1 < 0 || d1 > 10 || d2 < 0 || d2 > 10 || d3 < 0 || d3 > 10)
                {
                    MessageBox.Show("Điểm phải từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SinhVien sv = new SinhVien()
                {
                    HoTen = name,
                    MSSV = id,
                    SDT = phone,
                    Diem1 = d1,
                    Diem2 = d2,
                    Diem3 = d3
                };

                dsSV.Add(sv);
                CapNhatNoiDung();

                // Xóa input sau khi thêm
                txtName1.Clear();
                txtID1.Clear();
                txtPhone1.Clear();
                txtC1W.Clear();
                txtC2W.Clear();
                txtC3W.Clear();
            }
            catch
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                using (FileStream fs = new FileStream("input4.txt", FileMode.Open))
                {
                    dsSV = (List<SinhVien>)bf.Deserialize(fs);
                }

                // Tính điểm TB và ghi ra file output4.txt
                using (StreamWriter sw = new StreamWriter("output4.txt"))
                {
                    foreach (SinhVien sv in dsSV)
                    {
                        sv.TinhDiemTB();
                        sw.WriteLine($"{sv.HoTen} - {sv.MSSV} - {sv.SDT} - TB: {sv.DiemTB:F2}");
                    }
                }

                index = 0;
                HienThi(index);
                CapNhatNoiDung();

                MessageBox.Show("Đọc và ghi file output4.txt thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (index > 0)
            {
                index--;
                HienThi(index);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (index < dsSV.Count - 1)
            {
                index++;
                HienThi(index);
            }
        }

        void HienThi(int i)
        {
            if (i < 0 || i >= dsSV.Count) return;

            SinhVien sv = dsSV[i];
            txtName2.Text = sv.HoTen;
            txtID2.Text = sv.MSSV.ToString();
            txtPhone2.Text = sv.SDT;
            txtC1R.Text = sv.Diem1.ToString();
            txtC2R.Text = sv.Diem2.ToString();
            txtC3R.Text = sv.Diem3.ToString();
            txtAR.Text = sv.DiemTB.ToString("0.00");
        }

        void CapNhatNoiDung()
        {
            rtbNoiDung.Clear();
            foreach (var sv in dsSV)
            {
                rtbNoiDung.AppendText($"{sv.HoTen}\n{sv.MSSV}\n{sv.SDT}\n{sv.Diem1}\n{sv.Diem2}\n{sv.Diem3}\n\n");
            }
        }
    }
    [Serializable]
    public class SinhVien
    {
        public string HoTen { get; set; }
        public int MSSV { get; set; }
        public string SDT { get; set; }
        public float Diem1 { get; set; }
        public float Diem2 { get; set; }
        public float Diem3 { get; set; }
        public float DiemTB { get; set; }

        public void TinhDiemTB()
        {
            DiemTB = (Diem1 + Diem2 + Diem3) / 3;
        }
    }
}
