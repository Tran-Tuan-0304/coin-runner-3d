# Coin Runner 3D

Game chạy vô tận ba làn trong ga metro, phát triển bằng Unity và C#. Dự án thuộc môn Đồ án tương tác đối tượng trong MTA, lớp TH29.13.

## Chạy dự án

1. Clone repo hoặc tải mã nguồn rồi giải nén.
2. Trong Unity Hub, thêm thư mục chứa `Assets`, `Packages` và `ProjectSettings`.
3. Mở bằng **Unity 6000.6.5f1**, chờ Unity nhập tài nguyên và các gói.
4. Mở cảnh `Assets/Scenes/Main.unity`, bấm **Play**, rồi chọn **Start Run** hoặc **Practice**.

## Điều khiển

| Thao tác | Phím |
| --- | --- |
| Đổi làn | A / D hoặc ← / → |
| Nhảy qua rào vàng | Space, W hoặc ↑ |
| Trượt dưới thanh xanh | S hoặc ↓ |
| Tạm dừng hoặc tiếp tục | P hoặc Esc |
| Chơi lại khi kết thúc | R hoặc nút Run Again |

Điểm bằng phần nguyên của quãng đường cộng 10 điểm cho mỗi xu. **Settings** ở menu chính và màn hình Pause cho phép chỉnh riêng nhạc và hiệu ứng.

## Cấu trúc

- `Assets/Scenes/Main.unity` — Cảnh chính và giao diện.
- `Assets/Scripts` — Điều khiển nhân vật, tương tác, sinh đường, tính điểm và âm thanh.
- `Assets/Metro` — Prefab nhân vật, đoạn đường, ga hướng dẫn, mesh, vật liệu và âm thanh.
- `Packages` và `ProjectSettings` — Cấu hình và phụ thuộc của dự án Unity.

Trong Hierarchy, mở **TrackSpawner → Editor Preview** để xem hai đoạn ga mẫu trước khi Play.
