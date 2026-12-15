using System.ComponentModel;

namespace Tuan4;

public partial class Form2 : Form
{
    public Form2()
    {
        InitializeComponent();
    }

    private void Form2_Load(object sender, EventArgs e)
    {
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string MSNV
    {
        get { return txtMSNV.Text; }
        set { txtMSNV.Text = value; }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string TenNV
    {
        get { return txtTen.Text; }
        set { txtTen.Text = value; }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Luong
    {
        get { return txtLuong.Text; }
        set { txtLuong.Text = value; }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool KhoaMa
    {
        set { txtMSNV.ReadOnly = value; }
    }

    private void btnDongY_Click(object sender, EventArgs e)
    {
        if (txtMSNV.Text.Trim() == "" || txtTen.Text.Trim() == "")
        {
            MessageBox.Show("Vui lòng nhập đủ MSNV và tên nhân viên!");
            return;
        }
        if (!double.TryParse(txtLuong.Text, out _))
        {
            MessageBox.Show("Lương phải là số!");
            return;
        }
        this.DialogResult = DialogResult.OK;
    }
}