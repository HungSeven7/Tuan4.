using Tuan4;

namespace Tuan4_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvNhanVien.Columns.Add("MSNV", "MSNV");
            dgvNhanVien.Columns.Add("TenNV", "Tên NV");
            dgvNhanVien.Columns.Add("LuongCB", "Lương CB");
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            if (f.ShowDialog() == DialogResult.OK)
            {
                foreach (DataGridViewRow r in dgvNhanVien.Rows)
                {
                    if (Convert.ToString(r.Cells["MSNV"].Value) == f.MSNV)
                    {
                        MessageBox.Show("Mã nhân viên đã tồn tại!");
                        return;
                    }
                }
                dgvNhanVien.Rows.Add(f.MSNV, f.TenNV, f.Luong);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn dòng cần sửa!");
                return;
            }
            DataGridViewRow row = dgvNhanVien.CurrentRow;
            Form2 f = new Form2();
            f.MSNV = Convert.ToString(row.Cells["MSNV"].Value);
            f.TenNV = Convert.ToString(row.Cells["TenNV"].Value);
            f.Luong = Convert.ToString(row.Cells["LuongCB"].Value);
            f.KhoaMa = true;
            if (f.ShowDialog() == DialogResult.OK)
            {
                row.Cells["TenNV"].Value = f.TenNV;
                row.Cells["LuongCB"].Value = f.Luong;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;
            if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dgvNhanVien.Rows.Remove(dgvNhanVien.CurrentRow);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
