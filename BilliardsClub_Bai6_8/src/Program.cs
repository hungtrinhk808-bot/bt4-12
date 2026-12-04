using System;
using System.Windows.Forms;
using BilliardsClub.GUI;
namespace BilliardsClub {
 static class Program {
  [STAThread] static void Main() {
   Application.EnableVisualStyles();
   Application.SetCompatibleTextRenderingDefault(false);
   Application.Run(new MainForm());
  }
 }
}
