using System;
using System.Data;
using System.Data.SqlClient;
namespace BilliardsClub.DAL {
 public class HoaDonDAL {
  public int OpenTable(int maBan) {
   using(var c=DBConnection.GetConnection()){c.Open(); using(var tx=c.BeginTransaction()){
    try{
     using(var check=new SqlCommand("SELECT TrangThai FROM BanBida WHERE MaBan=@id",c,tx)){check.Parameters.AddWithValue("@id",maBan); if((string)check.ExecuteScalar()!="Trống") throw new Exception("Bàn không ở trạng thái trống.");}
     int id; using(var cmd=new SqlCommand("INSERT HoaDon(MaBan,GioBatDau,TrangThai) VALUES(@id,GETDATE(),0); SELECT SCOPE_IDENTITY();",c,tx)){cmd.Parameters.AddWithValue("@id",maBan);id=Convert.ToInt32(cmd.ExecuteScalar());}
     using(var cmd=new SqlCommand("UPDATE BanBida SET TrangThai=N'Đang chơi' WHERE MaBan=@id",c,tx)){cmd.Parameters.AddWithValue("@id",maBan);cmd.ExecuteNonQuery();}
     tx.Commit();return id;
    }catch{tx.Rollback();throw;}
   }}
  }
  public int GetOpenInvoice(int maBan){using(var c=DBConnection.GetConnection()){c.Open();using(var cmd=new SqlCommand("SELECT TOP 1 MaHD FROM HoaDon WHERE MaBan=@id AND TrangThai=0 ORDER BY MaHD DESC",c)){cmd.Parameters.AddWithValue("@id",maBan);object x=cmd.ExecuteScalar();return x==null?0:Convert.ToInt32(x);}}}
  public DataTable GetDetails(int maHD){var dt=new DataTable();using(var c=DBConnection.GetConnection()){using(var da=new SqlDataAdapter("SELECT d.MaDV,m.TenDV,m.LoaiDV,d.SoLuong,d.DonGia,d.SoLuong*d.DonGia AS ThanhTien FROM ChiTietHoaDon d JOIN MenuDichVu m ON d.MaDV=m.MaDV WHERE d.MaHD="+maHD,c)){da.Fill(dt);}}return dt;}
  public DataTable GetMenu(){var dt=new DataTable();using(var c=DBConnection.GetConnection()){using(var da=new SqlDataAdapter("SELECT MaDV,TenDV,LoaiDV,DonGia,TonKho FROM MenuDichVu ORDER BY TenDV",c)){da.Fill(dt);}}return dt;}
  public void AddService(int maHD,int maDV,int qty){
   if(qty<=0)throw new Exception("Số lượng phải lớn hơn 0.");
   using(var c=DBConnection.GetConnection()){c.Open();using(var tx=c.BeginTransaction()){try{
    string type;int stock;decimal price;
    using(var cmd=new SqlCommand("SELECT LoaiDV,TonKho,DonGia FROM MenuDichVu WHERE MaDV=@id",c,tx)){cmd.Parameters.AddWithValue("@id",maDV);using(var r=cmd.ExecuteReader()){if(!r.Read())throw new Exception("Không tìm thấy dịch vụ.");type=r.GetString(0);stock=r.GetInt32(1);price=r.GetDecimal(2);}}
    int old=0;using(var cmd=new SqlCommand("SELECT SoLuong FROM ChiTietHoaDon WHERE MaHD=@h AND MaDV=@d",c,tx)){cmd.Parameters.AddWithValue("@h",maHD);cmd.Parameters.AddWithValue("@d",maDV);object v=cmd.ExecuteScalar();if(v!=null)old=Convert.ToInt32(v);}
    if(type!="Phụ kiện" && old+qty>stock)throw new Exception("Không đủ tồn kho.");
    using(var cmd=new SqlCommand("IF EXISTS(SELECT 1 FROM ChiTietHoaDon WHERE MaHD=@h AND MaDV=@d) UPDATE ChiTietHoaDon SET SoLuong=SoLuong+@q WHERE MaHD=@h AND MaDV=@d ELSE INSERT ChiTietHoaDon(MaHD,MaDV,SoLuong,DonGia) VALUES(@h,@d,@q,@p)",c,tx)){cmd.Parameters.AddWithValue("@h",maHD);cmd.Parameters.AddWithValue("@d",maDV);cmd.Parameters.AddWithValue("@q",qty);cmd.Parameters.AddWithValue("@p",price);cmd.ExecuteNonQuery();}
    tx.Commit();
   }catch{tx.Rollback();throw;}}}
  }
  public void Pay(int maHD,int maBan,decimal discount){
   using(var c=DBConnection.GetConnection()){c.Open();using(var tx=c.BeginTransaction()){try{
    DateTime start;decimal rate;using(var cmd=new SqlCommand("SELECT h.GioBatDau,b.GiaTheoGio FROM HoaDon h JOIN BanBida b ON h.MaBan=b.MaBan WHERE h.MaHD=@h AND h.TrangThai=0",c,tx)){cmd.Parameters.AddWithValue("@h",maHD);using(var r=cmd.ExecuteReader()){if(!r.Read())throw new Exception("Hóa đơn không còn mở.");start=r.GetDateTime(0);rate=r.GetDecimal(1);}}
    double mins=Math.Max(15,(DateTime.Now-start).TotalMinutes);double blocks=Math.Ceiling(mins/15.0);decimal hours=(decimal)(blocks*15.0/60.0);decimal game=hours*rate;
    decimal services;using(var cmd=new SqlCommand("SELECT ISNULL(SUM(SoLuong*DonGia),0) FROM ChiTietHoaDon WHERE MaHD=@h",c,tx)){cmd.Parameters.AddWithValue("@h",maHD);services=Convert.ToDecimal(cmd.ExecuteScalar());}
    if(discount<0 || discount>game+services)throw new Exception("Giảm giá không hợp lệ.");
    using(var cmd=new SqlCommand("UPDATE HoaDon SET GioKetThuc=GETDATE(),TienGioChoi=@g,TienDichVu=@s,GiamGia=@d,TrangThai=1 WHERE MaHD=@h; UPDATE BanBida SET TrangThai=N'Trống' WHERE MaBan=@b; UPDATE m SET TonKho=TonKho-x.TotalQty FROM MenuDichVu m JOIN (SELECT d.MaDV,SUM(d.SoLuong) TotalQty FROM ChiTietHoaDon d JOIN MenuDichVu z ON z.MaDV=d.MaDV WHERE d.MaHD=@h AND z.LoaiDV<>N'Phụ kiện' GROUP BY d.MaDV) x ON x.MaDV=m.MaDV;",c,tx)){
     cmd.Parameters.AddWithValue("@g",game);cmd.Parameters.AddWithValue("@s",services);cmd.Parameters.AddWithValue("@d",discount);cmd.Parameters.AddWithValue("@h",maHD);cmd.Parameters.AddWithValue("@b",maBan);cmd.ExecuteNonQuery();}
    tx.Commit();return;
   }catch{tx.Rollback();throw;}}}
  }
 }
}
