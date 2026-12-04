using System.Collections.Generic;
using System.Data.SqlClient;
using BilliardsClub.DTO;
namespace BilliardsClub.DAL {
 public class BanBidaDAL {
  public List<BanBidaDTO> GetAll() {
   var list=new List<BanBidaDTO>();
   using(var c=DBConnection.GetConnection()) { c.Open();
    string sql="SELECT b.*, h.GioBatDau FROM BanBida b OUTER APPLY (SELECT TOP 1 GioBatDau FROM HoaDon WHERE MaBan=b.MaBan AND TrangThai=0 ORDER BY MaHD DESC) h ORDER BY MaBan";
    using(var cmd=new SqlCommand(sql,c)) using(var r=cmd.ExecuteReader()) while(r.Read())
     list.Add(new BanBidaDTO{MaBan=(int)r["MaBan"],TenBan=r["TenBan"].ToString(),LoaiBan=r["LoaiBan"].ToString(),GiaTheoGio=(decimal)r["GiaTheoGio"],TrangThai=r["TrangThai"].ToString(),GioBatDau=r["GioBatDau"]==System.DBNull.Value?(System.DateTime?)null:(System.DateTime)r["GioBatDau"]});
   } return list;
  }
  public void SetMaintenance(int id,bool maintenance) { using(var c=DBConnection.GetConnection()){c.Open(); using(var cmd=new SqlCommand("UPDATE BanBida SET TrangThai=@s WHERE MaBan=@id AND TrangThai=N'Trống'",c)){cmd.Parameters.AddWithValue("@s",maintenance?"Bảo trì":"Trống");cmd.Parameters.AddWithValue("@id",id);cmd.ExecuteNonQuery();}}}
 }
}
