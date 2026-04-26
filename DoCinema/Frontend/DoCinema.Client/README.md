# 🎬 DoCinema - Web Xem Phim Online

## Mô tả
DoCinema là một ứng dụng web xem phim được xây dựng bằng Blazor Server, cung cấp giao diện hiện đại và thân thiện để xem phim trực tuyến.

## Tính năng chính

✨ **Giao diện trang chủ**
- Hiển thị danh sách các bộ phim dưới dạng grid card
- Mỗi card phim hiển thị:
  - Ảnh poster phim
  - Tên phim (Title)
  - Năm phát hành (Year)
  - Mô tả phim (Description)
  - Đánh giá sao (Rating)
  - Thời lượng phim (Duration)
  - Nút "▶ Xem Phim"

🎯 **Tính năng xem phim**
- Nhấp vào nút "Xem Phim" để mở modal video player
- Màn hình sẽ tối lại (overlay đen 95% opacity) với hiệu ứng blur
- Video player với đầy đủ các điều khiển (play, pause, volume, fullscreen)
- Hiển thị thông tin phim trong modal (Title & Description)
- Nút đóng (✕) để thoát khỏi modal

🎨 **Thiết kế**
- Theme tối (Dark mode) với gradient xanh đẹp mắt
- Responsive design - tối ưu cho desktop, tablet, mobile
- Hiệu ứng hover và animation mượt mà
- Sử dụng gradient: #1a1a2e → #16213e → #0f3460
- Accent color: #00d4ff (xanh cyan)

## Cấu trúc dự án

```
DoCinema.Client/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor          # Layout chính
│   │   └── MainLayout.razor.css      # CSS layout
│   ├── Pages/
│   │   ├── Home.razor                # Trang chủ - danh sách phim
│   │   ├── Home.razor.css            # CSS trang chủ
│   │   ├── Counter.razor
│   │   ├── Error.razor
│   │   └── NotFound.razor
│   ├── App.razor
│   └── Routes.razor
├── wwwroot/
│   └── app.css                       # CSS toàn cầu
├── Program.cs
└── DoCinema.Client.csproj
```

## Cài đặt và chạy

### Yêu cầu
- .NET 10.0 trở lên
- Visual Studio, VS Code hoặc Rider

### Các bước chạy

1. **Mở terminal** tại thư mục dự án
```bash
cd C:\Workspaces\Projects\DST\DoSomething\DoCinema\Frontend\DoCinema.Client
```

2. **Khôi phục dependencies**
```bash
dotnet restore
```

3. **Build dự án**
```bash
dotnet build
```

4. **Chạy ứng dụng**
```bash
dotnet run
```

5. **Truy cập ứng dụng**
Mở trình duyệt và vào: `https://localhost:7001` hoặc `http://localhost:5000`

## Công nghệ sử dụng

- **Framework**: Blazor Server (.NET 10.0)
- **Frontend**: Razor Components, CSS3
- **Styling**: Custom CSS với Gradient & Animations
- **Responsive**: CSS Grid & Media Queries

## Các tính năng sẽ phát triển thêm

- [ ] Trang đăng ký / Đăng nhập
- [ ] Hệ thống tìm kiếm phim
- [ ] Danh sách yêu thích
- [ ] Bình luận & Đánh giá phim
- [ ] Phân loại phim theo thể loại
- [ ] Backend API để quản lý dữ liệu phim
- [ ] Lịch sử xem phim
- [ ] Đề xuất phim cá nhân hóa

## Ghi chú

- Hiện tại sử dụng dữ liệu mẫu (8 bộ phim)
- Video sử dụng link mẫu từ w3schools (mov_bbb.mp4)
- Poster phim sử dụng placeholder từ placeholder.com

Để sử dụng trong production:
1. Kết nối backend API thực tế
2. Sử dụng video storage từ CDN (AWS S3, Azure Blob, etc.)
3. Lưu trữ metadata phim trong database

## Hỗ trợ

Nếu có bất kỳ vấn đề nào, vui lòng liên hệ hoặc tạo issue trong repository.

---

**Phiên bản**: 1.0.0  
**Ngày tạo**: April 22, 2026

