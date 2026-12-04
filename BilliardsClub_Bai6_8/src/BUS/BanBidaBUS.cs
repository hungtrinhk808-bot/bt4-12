using System.Collections.Generic;
using BilliardsClub.DAL;
using BilliardsClub.DTO;
namespace BilliardsClub.BUS {
 public class BanBidaBUS { BanBidaDAL dal=new BanBidaDAL(); public List<BanBidaDTO> GetAll(){return dal.GetAll();} public void SetMaintenance(int id,bool value){dal.SetMaintenance(id,value);} }
}
