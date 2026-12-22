using System;
using System.Collections.Generic;
using System.Text;

using DAL;
using DTO;

namespace BUS;

public class NhanVienBUS
{
    private NhanVienDAL dal = new();

    public List<NhanVien> LayDanhSach() => dal.LayDanhSach();

    public string Them(NhanVien nv)
    {
        if (dal.Tim(nv.MSNV) != null) return "Mã nhân viên đã tồn tại!";
        if (nv.LuongCB < 0) return "Lương không được âm!";
        dal.Them(nv);
        return "";
    }

    public string Sua(NhanVien nv)
    {
        if (nv.LuongCB < 0) return "Lương không được âm!";
        dal.Sua(nv);
        return "";
    }

    public void Xoa(string ma) => dal.Xoa(ma);
}