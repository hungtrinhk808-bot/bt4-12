using System.Data.SqlClient;
namespace BilliardsClub.DAL {
 public static class DBConnection {
  // Sửa Data Source theo SQL Server trên máy: .\\SQLEXPRESS hoặc (localdb)\\MSSQLLocalDB
  public static string ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True";
  public static SqlConnection GetConnection() { return new SqlConnection(ConnectionString); }
 }
}
