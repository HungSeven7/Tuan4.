using System;
using System.Collections.Generic;
using System.Text;

using DTO;

namespace DAL;

public class NhanVienDAL
{
    public List<NhanVien> LayDanhSach()
    {
        using var db = new AppDbContext();
        return db.NhanViens.ToList();
    }

    public NhanVien? Tim(string ma)
    {
        using var db = new AppDbContext();
        return db.NhanViens.Find(ma);
    }

    public void Them(NhanVien nv)
    {
        using var db = new AppDbContext();
        db.NhanViens.Add(nv);
        db.SaveChanges();
    }

    public void Sua(NhanVien nv)
    {
        using var db = new AppDbContext();
        db.NhanViens.Update(nv);
        db.SaveChanges();
    }

    public void Xoa(string ma)
    {
        using var db = new AppDbContext();
        NhanVien? nv = db.NhanViens.Find(ma);
        if (nv == null) return;
        db.NhanViens.Remove(nv);
        db.SaveChanges();
    }
}