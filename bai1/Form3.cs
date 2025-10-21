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

namespace bai1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "input3.txt";

                if (!File.Exists(path))
                {
                    MessageBox.Show("Không tìm thấy file input3.txt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string noiDung = File.ReadAllText(path);
                rtbNoiDung.Text = noiDung;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            try
            {
                string[] lines = rtbNoiDung.Lines;
                string ketQua = "";

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    double result = TinhToan(line);
                    ketQua += $"{line} = {result}\n";
                }

                rtbNoiDung.Text = ketQua;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính toán: " + ex.Message);
            }
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "output3.txt";
                File.WriteAllText(path, rtbNoiDung.Text);
                MessageBox.Show("Đã ghi nội dung xuống file output3.txt thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }
        private double TinhToan(string expr)
        {
            string[] parts = expr.Split(new char[] {' '}, StringSplitOptions.RemoveEmptyEntries);
            double result = double.Parse(parts[0]);

            for (int i = 1; i < parts.Length; i += 2)
            {
                string op = parts[i];
                double value = double.Parse(parts[i + 1]);

                switch (op)
                {
                    case "+": result += value; break;
                    case "-": result -= value; break;
                    case "*": result *= value; break;
                    case "/": result /= value; break;
                }
            }

            return result;
        }
    }
}
