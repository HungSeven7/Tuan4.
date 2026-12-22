using BUS;
using DTO;
using Tuan4;

namespace Tuan4_
{
    public partial class Form1 : Form
    {
        private NhanVienBUS bus = new();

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

        private void HienThi()
        {
            dgvNhanVien.Rows.Clear();
            foreach (NhanVien nv in bus.LayDanhSach())
                dgvNhanVien.Rows.Add(nv.MSNV, nv.TenNV, nv.LuongCB);
        }

        private NhanVien LayTuForm(Form2 f) => new NhanVien
        {
            MSNV = f.MSNV.Trim(),
            TenNV = f.TenNV.Trim(),
            LuongCB = double.Parse(f.Luong)
        };

        private void btnThem_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            if (f.ShowDialog() != DialogResult.OK) return;

            string loi = bus.Them(LayTuForm(f));
            if (loi != "") MessageBox.Show(loi);
            else HienThi();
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
            f.MSNV = Convert.ToString(row.Cells["MSNV"].Value)!;
            f.TenNV = Convert.ToString(row.Cells["TenNV"].Value)!;
            f.Luong = Convert.ToString(row.Cells["LuongCB"].Value)!;
            f.KhoaMa = true;
            if (f.ShowDialog() != DialogResult.OK) return;

            string loi = bus.Sua(LayTuForm(f));
            if (loi != "") MessageBox.Show(loi);
            else HienThi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;
            if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            bus.Xoa(Convert.ToString(dgvNhanVien.CurrentRow.Cells["MSNV"].Value)!);
            HienThi();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}