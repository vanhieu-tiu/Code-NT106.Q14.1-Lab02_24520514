using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai1
{
    public partial class Form5 : Form
    {
        class Phim
        {
            public string TenPhim { get; set; }
            public double GiaVeChuan { get; set; }
            public int SoVeBan { get; set; }
            public int TongVe { get; set; }
            public double DoanhThu => SoVeBan * GiaVeChuan;
            public double TiLeBan => (double)SoVeBan / TongVe;
            public int XepHang { get; set; }
        }

        List<Phim> danhSachPhim = new List<Phim>();
        public Form5()
        {
            InitializeComponent();
        }

        private void btnDocFile_Click(object sender, EventArgs e)
        {
            string[] lines = File.ReadAllLines("input5.txt");
            for (int i = 0; i < lines.Length; i += 2)
            {
                string ten = lines[i];
                double gia = double.Parse(lines[i + 1]);
                danhSachPhim.Add(new Phim { TenPhim = ten, GiaVeChuan = gia });
                cboTenPhim.Items.Add(ten);
            }
            rtbInput.Text = string.Join("\n", lines);
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            dgvKetQua.ColumnCount = 6;
            dgvKetQua.Columns[0].Name = "Tên phim";
            dgvKetQua.Columns[1].Name = "Giá vé chuẩn";
            dgvKetQua.Columns[2].Name = "Số vé bán ra";
            dgvKetQua.Columns[3].Name = "Tổng vé";
            dgvKetQua.Columns[4].Name = "Tỉ lệ bán";
            dgvKetQua.Columns[5].Name = "Doanh thu";
        }

        private void cboTenPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            var phim = danhSachPhim[cboTenPhim.SelectedIndex];
            txtGiaVe.Text = phim.GiaVeChuan.ToString("N0");
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            var phim = danhSachPhim[cboTenPhim.SelectedIndex];
            phim.SoVeBan = int.Parse(txtVeBan.Text);
            phim.TongVe = int.Parse(txtTongVe.Text);

            txtDoanhThu.Text = phim.DoanhThu.ToString("N0");
            dgvKetQua.Rows.Add(phim.TenPhim,
                phim.GiaVeChuan, phim.SoVeBan,
                phim.TongVe, phim.TiLeBan.ToString("P1"),
                phim.DoanhThu.ToString("N0"));
            CapNhatXepHang();
            HienThiKetQua();
        }

        private void CapNhatXepHang()
        {
            // Sắp xếp danh sách theo doanh thu giảm dần
            var sorted = danhSachPhim.OrderByDescending(p => p.DoanhThu).ToList();

            // Gán thứ hạng
            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].XepHang = i + 1;
            }

            // Cập nhật lại danh sách gốc (theo thứ tự mới)
            danhSachPhim = sorted;
        }

        private void HienThiKetQua()
        {
            dgvKetQua.Rows.Clear();
            foreach (var p in danhSachPhim)
            {
                dgvKetQua.Rows.Add(
                    p.XepHang,
                    p.TenPhim,
                    p.GiaVeChuan,
                    p.SoVeBan,
                    p.TongVe,
                    p.TiLeBan.ToString("P1"),
                    p.DoanhThu.ToString("N0")
                );
            }
        }

        private async void btnXuatFile_Click(object sender, EventArgs e)
        {
            CapNhatXepHang();
            using (StreamWriter sw = new StreamWriter("output5.txt"))
            {
                pbTienTrinh.Value = 0;
                int count = danhSachPhim.Count;
                for (int i = 0; i < count; i++)
                {
                    var p = danhSachPhim[i];
                    string line = $"{p.TenPhim}\t{p.GiaVeChuan}\t{p.SoVeBan}\t{p.TongVe}\t{p.TiLeBan:P1}\t{p.DoanhThu:N0}";
                    await sw.WriteLineAsync(line);

                    pbTienTrinh.Value = (int)((i + 1) * 100.0 / count);
                    await Task.Delay(200);
                }
            }
            MessageBox.Show("Xuất file thành công!");
        }
    }
}
