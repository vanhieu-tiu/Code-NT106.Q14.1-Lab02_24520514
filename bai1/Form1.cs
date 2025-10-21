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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "input1.txt";

                if (!File.Exists(path))
                {
                    MessageBox.Show("Không tìm thấy file input1.txt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string noiDung = File.ReadAllText(path);
                txtNoiDung.Text = noiDung;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "output1.txt";
                string noiDungInHoa = txtNoiDung.Text.ToUpper();

                File.WriteAllText(path, noiDungInHoa);

                MessageBox.Show("Đã ghi nội dung in hoa xuống file output1.txt thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }
    }
}
