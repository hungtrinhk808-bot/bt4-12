using System;
using System.Drawing;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;
namespace BilliardsClub.GUI {
 public class MainForm:Form {
  FlowLayoutPanel panel=new FlowLayoutPanel(); Label clock=new Label(); Timer timer=new Timer(); BanBidaBUS bus=new BanBidaBUS(); HoaDonBUS hd=new HoaDonBUS();
  public MainForm(){Text="Billiards Club - Quản lý bàn Bida";Width=1000;Height=700;StartPosition=FormStartPosition.CenterScreen;
   var top=new Panel{Dock=DockStyle.Top,Height=55};var title=new Label{Text="QUẢN LÝ CÂU LẠC BỘ BIDA",Font=new Font("Arial",16,FontStyle.Bold),AutoSize=true,Left=15,Top=12};clock.AutoSize=true;clock.Left=700;clock.Top=18;top.Controls.Add(title);top.Controls.Add(clock);
   panel.Dock=DockStyle.Fill;panel.Padding=new Padding(15);panel.AutoScroll=true;Controls.Add(panel);Controls.Add(top);
   var menu=new MenuStrip();var stats=new ToolStripMenuItem("Thống kê");stats.Click+=(s,e)=>new StatisticsForm().ShowDialog();menu.Items.Add(stats);MainMenuStrip=menu;Controls.Add(menu);menu.Dock=DockStyle.Top;top.Dock=DockStyle.Top;
   timer.Interval=1000;timer.Tick+=(s,e)=>{clock.Text=DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");RefreshTables();};timer.Start();RefreshTables();
  }
  void RefreshTables(){try{panel.Controls.Clear();foreach(BanBidaDTO b in bus.GetAll()){var btn=new Button{Width=205,Height=125,Margin=new Padding(12),Tag=b,Font=new Font("Arial",10,FontStyle.Bold)};
    string elapsed=b.GioBatDau.HasValue?"\n"+(DateTime.Now-b.GioBatDau.Value).ToString(@"hh\:mm\:ss"):"";
    btn.Text=b.TenBan+"\n"+b.LoaiBan+"\n"+b.GiaTheoGio.ToString("N0")+" đ"+elapsed+"\n"+b.TrangThai;
    btn.BackColor=b.TrangThai=="Trống"?Color.SeaGreen:b.TrangThai=="Đang chơi"?Color.IndianRed:Color.Gray;btn.ForeColor=Color.White;btn.Enabled=b.TrangThai!="Bảo trì";btn.Click+=(s,e)=>SelectTable((BanBidaDTO)((Button)s).Tag);panel.Controls.Add(btn);
   }}catch(Exception ex){timer.Stop();MessageBox.Show("Không tải được dữ liệu. Kiểm tra SQL Server và chuỗi kết nối.\n"+ex.Message);}}
  void SelectTable(BanBidaDTO b){try{int id;if(b.TrangThai=="Trống"){id=hd.OpenTable(b.MaBan);MessageBox.Show("Đã mở bàn. Mã hóa đơn: "+id);}else{id=hd.GetOpenInvoice(b.MaBan);new OrderForm(id,b.MaBan,b.TenBan).ShowDialog();}RefreshTables();}catch(Exception ex){MessageBox.Show(ex.Message);}}
 }
}
