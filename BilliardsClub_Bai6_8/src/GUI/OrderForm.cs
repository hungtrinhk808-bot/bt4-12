using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BilliardsClub.BUS;
namespace BilliardsClub.GUI {
 public class OrderForm:Form {
  HoaDonBUS bus=new HoaDonBUS();int invoice,table;DataGridView grid=new DataGridView();ComboBox cbo=new ComboBox();NumericUpDown qty=new NumericUpDown();NumericUpDown discount=new NumericUpDown();DataTable menu;
  public OrderForm(int maHD,int maBan,string tenBan){invoice=maHD;table=maBan;Text="Gọi dịch vụ - "+tenBan+" (HĐ "+maHD+")";Width=850;Height=550;StartPosition=FormStartPosition.CenterParent;
   var p=new Panel{Dock=DockStyle.Top,Height=85};cbo.Left=15;cbo.Top=15;cbo.Width=300;qty.Left=330;qty.Top=15;qty.Minimum=1;qty.Maximum=100;qty.Value=1;
   var add=new Button{Text="Thêm món",Left=460,Top=12,Width=110};add.Click+=(s,e)=>Add();var pay=new Button{Text="Thanh toán",Left=590,Top=12,Width=120};pay.Click+=(s,e)=>Pay();
   var lab=new Label{Text="Giảm giá (đ):",Left=15,Top=52,AutoSize=true};discount.Left=110;discount.Top=48;discount.Maximum=100000000;
   p.Controls.AddRange(new Control[]{cbo,qty,add,pay,lab,discount});
   grid.Dock=DockStyle.Fill;grid.ReadOnly=true;grid.AllowUserToAddRows=false;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;Controls.Add(grid);Controls.Add(p);
   menu=bus.GetMenu();cbo.DataSource=menu;cbo.DisplayMember="TenDV";cbo.ValueMember="MaDV";LoadDetails();
  }
  void LoadDetails(){grid.DataSource=bus.GetDetails(invoice);}
  void Add(){try{bus.AddService(invoice,Convert.ToInt32(cbo.SelectedValue),(int)qty.Value);LoadDetails();}catch(Exception ex){MessageBox.Show(ex.Message);}}
  void Pay(){try{if(MessageBox.Show("Xác nhận thanh toán hóa đơn?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;bus.Pay(invoice,table,discount.Value);MessageBox.Show("Thanh toán thành công.");Close();}catch(Exception ex){MessageBox.Show(ex.Message);}}
 }
}
