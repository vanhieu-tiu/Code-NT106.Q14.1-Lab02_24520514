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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            picHinh.Visible = false;
            rtbNoiDung.Visible = false;
        }
        private void Form7_Load(object sender, EventArgs e)
        {
            LoadDrivesToTree();
        }

        private void LoadDrivesToTree()
        {
            tvThuMuc.Nodes.Clear();

            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
            {
                TreeNode root = new TreeNode(drive.Name) { Tag = drive.RootDirectory.FullName };
                // thêm node con placeholder để cho phép nút có dấu + (lazy)
                root.Nodes.Add(new TreeNode("..."));
                tvThuMuc.Nodes.Add(root);
            }
        }
       

        private void ShowFileContent(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLowerInvariant();

            // danh sách extension ảnh
            string[] imageExts = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
            // danh sách extension text
            string[] textExts = { ".txt", ".log", ".csv", ".cs", ".json", ".xml", ".html", ".htm", ".md" };

            try
            {
                if (imageExts.Contains(ext))
                {
                    // show image
                    rtbNoiDung.Visible = false;
                    picHinh.Visible = true;
                    // Dispose previous image để tránh lock file lâu dài
                    if (picHinh.Image != null)
                    {
                        var old = picHinh.Image;
                        picHinh.Image = null;
                        old.Dispose();
                    }
                    picHinh.ImageLocation = filePath;
                }
                else if (textExts.Contains(ext))
                {
                    picHinh.Visible = false;
                    rtbNoiDung.Visible = true;
                    // đọc file text an toàn
                    rtbNoiDung.Text = File.ReadAllText(filePath);
                }
                else
                {
                    // cố gắng đọc như text — nếu fail thì thông báo
                    try
                    {
                        picHinh.Visible = false;
                        rtbNoiDung.Visible = true;
                        rtbNoiDung.Text = File.ReadAllText(filePath);
                    }
                    catch
                    {
                        picHinh.Visible = false;
                        rtbNoiDung.Visible = true;
                        rtbNoiDung.Text = $"Không thể hiển thị nội dung của file này: {Path.GetFileName(filePath)}";
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Không có quyền truy cập file/thư mục này.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException ioEx)
            {
                MessageBox.Show("Lỗi IO: " + ioEx.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tvThuMuc_NodeMouseDoubleClick_1(object sender, TreeNodeMouseClickEventArgs e)
        {
            var path = e.Node.Tag as string;
            if (string.IsNullOrEmpty(path)) return;

            if (Directory.Exists(path))
            {
                // nếu là thư mục, expand/collapse
                if (e.Node.IsExpanded) e.Node.Collapse();
                else e.Node.Expand();
            }
            else if (File.Exists(path))
            {
                ShowFileContent(path);
            }
        }

        private void Form7_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (picHinh.Image != null)
            {
                picHinh.Image.Dispose();
                picHinh.Image = null;
            }
        }

        private void tvThuMuc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string path = e.Node.Tag as string;
        }

        private void picHinh_Click(object sender, EventArgs e)
        {

        }

        private void tvThuMuc_BeforeExpand_1(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            // Nếu node chứa placeholder "..." thì load thực sự
            if (node.Nodes.Count == 1 && node.Nodes[0].Text == "...")
            {
                node.Nodes.Clear();
                string path = node.Tag as string;
                try
                {
                    // Thư mục con
                    string[] dirs = Directory.GetDirectories(path);
                    foreach (string dir in dirs)
                    {
                        try
                        {
                            var di = new DirectoryInfo(dir);
                            TreeNode nd = new TreeNode(di.Name) { Tag = di.FullName };
                            // đặt placeholder nếu có con
                            if (di.GetDirectories().Length > 0 || di.GetFiles().Length > 0)
                                nd.Nodes.Add(new TreeNode("..."));
                            node.Nodes.Add(nd);
                        }
                        catch { /* bỏ qua folder không truy cập */ }
                    }

                    // Files (hiển thị file như node leaf)
                    string[] files = Directory.GetFiles(path);
                    foreach (string file in files)
                    {
                        try
                        {
                            var fi = new FileInfo(file);
                            TreeNode fnode = new TreeNode(fi.Name) { Tag = fi.FullName };
                            node.Nodes.Add(fnode);
                        }
                        catch { /* bỏ qua file lỗi */ }
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    node.Nodes.Add(new TreeNode("[Access denied]"));
                }
                catch (Exception)
                {
                    node.Nodes.Add(new TreeNode("[Error reading folder]"));
                }
            }
        }

        private void Form7_Load_1(object sender, EventArgs e)
        {
            LoadDrivesToTree();
        }
    }
}
