using System;
using System.Collections.Generic;
using System.Text;
using DTO;
using Microsoft.EntityFrameworkCore;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class AppDbContext : DbContext
{
    public DbSet<NhanVien> NhanViens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(@"Server=.\SQLEXPRESS;Database=QLNhanVien_Tuan4_EF;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NhanVien>().HasKey(x => x.MSNV);
    }
}