using System.Data;
using System.Data.SqlClient;
namespace BilliardsClub.DAL {
 public class ThongKeDAL {
  public DataTable Revenue(){var dt=new DataTable();using(var c=DBConnection.GetConnection()){using(var da=new SqlDataAdapter("SELECT CAST(GioKetThuc AS date) Ngay, SUM(TienGioChoi) TienGio, SUM(TienDichVu) TienDichVu, SUM(TienGioChoi+TienDichVu-GiamGia) TongDoanhThu, COUNT(*) SoHoaDon FROM HoaDon WHERE TrangThai=1 GROUP BY CAST(GioKetThuc AS date) ORDER BY Ngay DESC",c))da.Fill(dt);}return dt;}
  public DataTable LowStock(){var dt=new DataTable();using(var c=DBConnection.GetConnection()){using(var da=new SqlDataAdapter("SELECT MaDV,TenDV,LoaiDV,DonGia,TonKho FROM MenuDichVu WHERE LoaiDV IN(N'Đồ ăn',N'Đồ uống') AND TonKho<=10 ORDER BY TonKho",c))da.Fill(dt);}return dt;}
  public DataTable TopServices(){var dt=new DataTable();using(var c=DBConnection.GetConnection()){using(var da=new SqlDataAdapter("SELECT TOP 5 m.TenDV,SUM(d.SoLuong) SoLuong,SUM(d.SoLuong*d.DonGia) DoanhThu FROM ChiTietHoaDon d JOIN MenuDichVu m ON d.MaDV=m.MaDV JOIN HoaDon h ON h.MaHD=d.MaHD WHERE h.TrangThai=1 GROUP BY m.TenDV ORDER BY SUM(d.SoLuong) DESC,SUM(d.SoLuong*d.DonGia) DESC",c))da.Fill(dt);}return dt;}
 }
}
