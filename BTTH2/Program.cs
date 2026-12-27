//bài 3

using System;
using System.Collections.Generic;

class SanPham
{
    public string MaSP { get; set; }
    public string TenSP { get; set; }
    public double DonGia { get; set; }
    public int SoLuong { get; set; }

    public SanPham()
    {
        MaSP = "";
        TenSP = "";
        DonGia = 0;
        SoLuong = 0;
    }

    
    public SanPham(string ma, string ten, double gia, int sl)
    {
        MaSP = ma;
        TenSP = ten;
        DonGia = gia;
        SoLuong = sl;
    }

  
    public SanPham(SanPham sp)
    {
        MaSP = sp.MaSP;
        TenSP = sp.TenSP;
        DonGia = sp.DonGia;
        SoLuong = sp.SoLuong;
    }

    public double ThanhTien()
    {
        return DonGia * SoLuong;
    }

    public void HienThi()
    {
        Console.WriteLine(
            $"{MaSP,-10}{TenSP,-20}{DonGia,-12}{SoLuong,-8}{ThanhTien()}");
    }
}

class DonHang
{
    public string MaDH { get; set; }
    public DateTime NgayDatHang { get; set; }
    public double TongTien { get; set; }
    public List<SanPham> DanhSachSanPham { get; set; }

   
    public DonHang()
    {
        MaDH = "";
        NgayDatHang = DateTime.Now;
        TongTien = 0;
        DanhSachSanPham = new List<SanPham>();
    }

    
    public DonHang(string ma, DateTime ngay)
    {
        MaDH = ma;
        NgayDatHang = ngay;
        TongTien = 0;
        DanhSachSanPham = new List<SanPham>();
    }

    
    public DonHang(DonHang dh)
    {
        MaDH = dh.MaDH;
        NgayDatHang = dh.NgayDatHang;
        TongTien = dh.TongTien;

        DanhSachSanPham = new List<SanPham>();

        foreach (SanPham sp in dh.DanhSachSanPham)
        {
            DanhSachSanPham.Add(new SanPham(sp));
        }
    }

   
    public void ThemSanPham(SanPham sp)
    {
        DanhSachSanPham.Add(new SanPham(sp));
    }

    
    public void TinhTongTien()
    {
        TongTien = 0;

        foreach (SanPham sp in DanhSachSanPham)
        {
            TongTien += sp.ThanhTien();
        }
    }

   
    public void HienThiThongTin()
    {
        TinhTongTien();

        Console.WriteLine("\n===== THONG TIN DON HANG =====");
        Console.WriteLine("Ma don hang: " + MaDH);
        Console.WriteLine("Ngay dat hang: " +
                          NgayDatHang.ToString("dd/MM/yyyy"));

        Console.WriteLine("\nDANH SACH SAN PHAM");
        Console.WriteLine(
            "Ma SP    Ten SP              Don gia    So luong Thanh tien");

        foreach (SanPham sp in DanhSachSanPham)
        {
            sp.HienThi();
        }

        Console.WriteLine("\nTong tien: " + TongTien);
    }
}

class Program
{
    static void Main()
    {
        DonHang dh = new DonHang(
            "DH01",
            new DateTime(2026, 11, 19)
        );

        SanPham sp1 = new SanPham("SP01", "Laptop", 15000000, 2);
        SanPham sp2 = new SanPham("SP02", "Chuot", 200000, 3);
        SanPham sp3 = new SanPham("SP03", "Ban phim", 500000, 1);

        dh.ThemSanPham(sp1);
        dh.ThemSanPham(sp2);
        dh.ThemSanPham(sp3);

        dh.HienThiThongTin();

        DonHang dh2 = new DonHang(dh);

        Console.WriteLine("\n===== DON HANG SAO CHEP =====");
        dh2.HienThiThongTin();
    }
}
