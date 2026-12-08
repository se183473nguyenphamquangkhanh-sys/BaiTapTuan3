namespace QuanLyThongTin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txt1.Text.Trim() == "" || txt2.Text.Trim() == "" || txt3.Text.Trim() == "")
            {
                MessageBox.Show("Bạn hãy nhập đủ cả ba ô.");
                return;
            }


            // Tạo một dòng gồm ba cột.
            ListViewItem dong = new ListViewItem(txt1.Text.Trim());
            dong.SubItems.Add(txt2.Text.Trim());
            dong.SubItems.Add(txt3.Text.Trim());


            lvDanhSach.Items.Add(dong);


            lvDanhSach.SelectedItems.Clear();
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            txt1.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Bạn hãy chọn dòng cần sửa.");
                return;
            }


            if (txt1.Text.Trim() == "" || txt2.Text.Trim() == "" || txt3.Text.Trim() == "")
            {
                MessageBox.Show("Bạn hãy nhập đủ cả ba ô.");
                return;
            }


            // Sửa trực tiếp dòng đang chọn, không tạo dòng mới.
            ListViewItem dong = lvDanhSach.SelectedItems[0];
            dong.Text = txt1.Text.Trim();
            dong.SubItems[1].Text = txt2.Text.Trim();
            dong.SubItems[2].Text = txt3.Text.Trim();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Bạn hãy chọn dòng cần xóa.");
                return;
            }


            lvDanhSach.Items.Remove(lvDanhSach.SelectedItems[0]);


            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            txt1.Focus();
        }

        private void lvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi bỏ chọn hoặc xóa dòng, có thể không còn dòng nào được chọn.
            if (lvDanhSach.SelectedItems.Count == 0)
                return;


            // Đưa dữ liệu từ dòng đang chọn lên ba ô nhập.
            ListViewItem dong = lvDanhSach.SelectedItems[0];
            txt1.Text = dong.Text;
            txt2.Text = dong.SubItems[1].Text;
            txt3.Text = dong.SubItems[2].Text;
        }
    }
}
