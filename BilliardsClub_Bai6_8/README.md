# Billiards Club Management System
Ứng dụng quản lý câu lạc bộ Bida bằng C# WinForms và SQL Server, kiến trúc 3-Tier.

## Công nghệ
- C# Windows Forms (.NET Framework 4.8)
- SQL Server
- ADO.NET: SqlConnection, SqlCommand, SqlDataAdapter, DataTable, SqlTransaction

## Cách chạy
1. Mở SQL Server Management Studio, chạy toàn bộ `Database/ScriptDB.sql`.
2. Mở `src/BilliardsClub.sln` bằng Visual Studio.
3. Mở `DAL/DBConnection.cs`, sửa chuỗi kết nối nếu máy dùng SQL Server instance khác.
4. Build Solution và nhấn F5.

## Chức năng
- Sơ đồ bàn theo trạng thái Trống/Đang chơi/Bảo trì.
- Mở bàn và đếm thời gian.
- Gọi dịch vụ, cộng dồn số lượng, kiểm tra tồn kho.
- Thanh toán, tính tiền theo block 15 phút và cập nhật dữ liệu trong transaction.
- Báo cáo doanh thu và cảnh báo tồn kho.

## Cấu trúc
DTO / DAL / BUS / GUI; script SQL tại `Database/ScriptDB.sql`.
