using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BilliardsClub.DAL;
namespace BilliardsClub.GUI {
 public class StatisticsForm:Form {
  public StatisticsForm(){Text="Báo cáo & thống kê";Width=950;Height=650;StartPosition=FormStartPosition.CenterParent;
   var tabs=new TabControl{Dock=DockStyle.Fill};var t1=new TabPage("Doanh thu");var t2=new TabPage("Top dịch vụ");var t3=new TabPage("Cảnh báo tồn kho");
   var g1=Grid();var g2=Grid();var g3=Grid();t1.Controls.Add(g1);t2.Controls.Add(g2);t3.Controls.Add(g3);tabs.TabPages.AddRange(new[]{t1,t2,t3});Controls.Add(tabs);
   var dal=new ThongKeDAL();g1.DataSource=dal.Revenue();g2.DataSource=dal.TopServices();g3.DataSource=dal.LowStock();
   g3.CellFormatting+=(s,e)=>{if(g3.Columns[e.ColumnIndex].Name=="TonKho" && e.Value!=null && Convert.ToInt32(e.Value)<=10)g3.Rows[e.RowIndex].DefaultCellStyle.BackColor=Color.LightCoral;};
   var export=new Button{Text="Xuất cảnh báo tồn kho CSV",Dock=DockStyle.Bottom,Height=38};export.Click+=(s,e)=>Export(dal.LowStock());t3.Controls.Add(export);t3.Controls.SetChildIndex(export,0);
  }
  DataGridView Grid(){return new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};}
  void Export(System.Data.DataTable dt){using(var s=new SaveFileDialog{Filter="CSV (*.csv)|*.csv",FileName="CanhBaoTonKho.csv"})if(s.ShowDialog()==DialogResult.OK){using(var w=new StreamWriter(s.FileName,false,System.Text.Encoding.UTF8)){for(int i=0;i<dt.Columns.Count;i++)w.Write((i==0?"":",")+dt.Columns[i].ColumnName);w.WriteLine();foreach(System.Data.DataRow r in dt.Rows){for(int i=0;i<dt.Columns.Count;i++)w.Write((i==0?"":",")+"""+r[i].ToString().Replace(""","""")+""");w.WriteLine();}}MessageBox.Show("Đã xuất CSV.");}}
 }
}
