using System.Data;
using BilliardsClub.DAL;
namespace BilliardsClub.BUS {
 public class HoaDonBUS {
  HoaDonDAL dal=new HoaDonDAL();
  public int OpenTable(int id){return dal.OpenTable(id);}
  public int GetOpenInvoice(int id){return dal.GetOpenInvoice(id);}
  public DataTable GetDetails(int id){return dal.GetDetails(id);}
  public DataTable GetMenu(){return dal.GetMenu();}
  public void AddService(int h,int d,int q){dal.AddService(h,d,q);}
  public void Pay(int h,int b,decimal discount){dal.Pay(h,b,discount);}
 }
}
