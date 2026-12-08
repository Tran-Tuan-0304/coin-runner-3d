# Coin Runner 3D

Game chạy vô tận ba làn trong ga metro, phát triển bằng Unity và C#. Dự án thuộc môn Đồ án tương tác đối tượng trong MTA, lớp TH29.13.

## Bản chơi trên trình duyệt

[Bản Web Coin Runner 3D](https://tran-tuan-0304.github.io/coin-runner-3d/) chạy trên GitHub Pages. Trên điện thoại, mở bằng Chrome trên Android hoặc Safari trên iPhone và xoay ngang để dễ quan sát đường chạy.

## Bản cài tiếng Việt

- Android 8.0 trở lên, ARM 64-bit. Tải và mở file cài trên điện thoại. [Tải APK](https://tran-tuan-0304.github.io/coin-runner-3d/downloads/Coin-Runner-3D-VI.apk)
- Windows 64-bit. Giải nén toàn bộ file ZIP rồi mở `Coin Runner 3D.exe`. [Tải bản Windows](https://tran-tuan-0304.github.io/coin-runner-3d/downloads/Coin-Runner-3D-VI-Windows.zip)

## Chạy dự án

1. Clone repo hoặc tải mã nguồn rồi giải nén.
2. Trong Unity Hub, thêm thư mục chứa `Assets`, `Packages` và `ProjectSettings`.
3. Mở bằng **Unity 6000.6.5f1**, chờ Unity nhập tài nguyên và các gói.
4. Mở cảnh `Assets/Scenes/Main.unity`, bấm **Play**, rồi chọn **Bắt đầu** hoặc **Ga tập**.

## Điều khiển

| Thao tác | Bàn phím | Cảm ứng |
| --- | --- | --- |
| Đổi làn | A / D hoặc ← / → | Vuốt trái / phải |
| Nhảy qua rào vàng | Space, W hoặc ↑ | Vuốt lên |
| Trượt dưới thanh xanh | S hoặc ↓ | Vuốt xuống |
| Tạm dừng hoặc tiếp tục | P hoặc Esc | Nút Dừng / Tiếp tục |
| Chơi lại khi kết thúc | R hoặc nút Run Again | Nút Chơi lại |

Ga tập tự hiển thị hướng dẫn theo bàn phím hoặc thao tác cảm ứng đang dùng.

Mũi tên trên mặt thanh chắn chỉ thao tác cần làm. Mũi tên hướng lên báo nhảy qua rào thấp, mũi tên hướng xuống báo trượt dưới thanh ngang. Trên rào chắn cả đường, mỗi làn đều có biển riêng.

Ở màn kết thúc, **ĐIỂM** là điểm lượt vừa chơi và **KỶ LỤC** là kỷ lục cá nhân đã lưu trên máy hoặc trình duyệt đang dùng. Game báo khi lập hoặc hòa kỷ lục. Nếu điểm thấp hơn, game cho biết cần thêm bao nhiêu điểm để vượt kỷ lục một điểm.

Game tự tạm dừng khi mất tiêu điểm hoặc khi điện thoại đưa ứng dụng xuống nền. Chọn **Tiếp tục** để chạy tiếp. Mặt xu dùng vật liệu vàng bóng riêng, với vành hổ phách để dễ nhận ra khi xoay.

Điểm bằng phần nguyên của quãng đường cộng 10 điểm cho mỗi xu. **Cài đặt** ở menu chính và màn hình tạm dừng cho phép chỉnh riêng nhạc và hiệu ứng.

## Đường chạy và vật phẩm

Có năm mẫu đường chạy thường. Các mẫu có xe đẩy bảo trì, rào công trường và tủ tín hiệu cần đổi làn để né. Game tránh lặp ngay mẫu vừa xuất hiện. Ga tập hướng dẫn cách đổi làn, nhảy và trượt.

- **Khiên** đỡ một cú va chạm trong vòng 12 giây.
- **Xu ×2** nhân đôi lượng xu nhặt được trong 10 giây.

HUD hiển thị số giây còn lại của từng hiệu ứng. Giữa hai đoạn có Khiên hoặc Xu ×2 luôn có ít nhất hai đoạn đường không có vật phẩm hỗ trợ.

## Cấu trúc

- `Assets/Scenes/Main.unity` — Cảnh chính và giao diện.
- `Assets/Scripts` — Điều khiển nhân vật, tương tác, sinh đường, tính điểm và âm thanh.
- `Assets/Metro` — Prefab nhân vật, đoạn đường, ga hướng dẫn, mesh, vật liệu và âm thanh.
- `Packages` và `ProjectSettings` — Cấu hình và phụ thuộc của dự án Unity.

Trong Hierarchy, mở **Gameplay → TrackSpawner → Editor Preview** để xem ba mẫu đường trước khi Play. Hai nhóm còn lại là **Environment** và **Interface**. Trong Project, mở **Assets → Metro → Prefabs** để xem các thư mục **Characters**, **Practice**, **Track**, **Obstacles** và **PowerUps**.
