# CỬU THIÊN TU TIÊN: VẠN GIỚI CHINH ĐỒ — 0.8

Bản prototype mở rộng, ưu tiên Android. Mã nguồn Unity 6000.0.23f1. Chưa chạy Unity Editor, chưa có APK 0.8 đã kiểm thử.

## Nâng cấp
- Biên giới mặt đất ±3.000 m, trần bay 4.000 m. 36 km² là diện tích hình chiếu ngang thiết kế, không phải 36 km² nội dung thủ công. Giữ 7 khu cũ, thêm Long Phượng Đảo, Lôi Vân Thiên Vực, Cửu Thiên Tiên Cung, Vạn Giới Thiên Đài; có Địa cung và Đài Độ Kiếp 3.002 m. 12 bãi farm, 6 vị trí/bãi (72 vị trí); 2 bãi Tiên Giới mở sau thăng thiên. Giữ hai boss cũ.
- Tạo thế giới theo các bước coroutine, có camera boot riêng, trạng thái từng bước, log lỗi CuuThienBoot; khi khởi tạo xong mới hiển thị gameplay. Không gọi Awake để tạo cả thế giới cùng một frame. Lỗi native/GPU hoặc hệ điều hành vẫn có thể gây đen màn hình.
- Ảnh người dùng là portrait trong menu/HUD/túi đồ và icon Android legacy. Không phải mô hình 3D nhân vật mới. UI nền xanh đậm viền vàng, nút cảm ứng tròn, thanh máu/linh lực, danh sách farm cuộn.
- Shader địa hình tăng độ tương phản, culling mây và chi tiết xa, vệt phi kiếm shader additive, hiệu ứng hạ quái, tốc độ bay tăng; 4 mức đồ họa. Không có bloom/hậu kỳ AAA, chưa có LOD/streaming toàn diện hoặc bộ nhân vật rig chuyên nghiệp.

## Cập nhật repo
1. Giải nén ZIP vào thư mục làm việc repository (cùng cấp Assets, Packages, ProjectSettings, Tools, .github). Thay các file trùng, giữ thư mục .git và Secrets. Nên dùng GitHub Desktop hoặc git push để bảo đảm thư mục ẩn .github được cập nhật. Không ghép workflow V3–V6 cũ. Kiểm tra Packages/manifest.json không có 2 package inputlegacy/textrendering sai.
2. Commit/push lên main. Actions → Cuu Thien 0.8 Android APK → Run workflow. Không Re-run bản cũ. Dùng Secrets đã build thành công 0.6/0.7.
3. Khi thành công tải CuuThien-0.8-Android-APK trong Artifacts, giải nén CuuThien.apk. APK ARM64, API 23+, SDK mục tiêu 35, GLES3, landscape. Debug keystore của runner có thể khác bản cũ; nếu không cài đè được, sao lưu tiến trình trước khi gỡ bản cũ (gỡ có thể mất dữ liệu). Không cung cấp mật khẩu/giấy phép cho người khác.

## Kiểm thử bắt buộc trên điện thoại
- Mở APK, thấy portrait và các bước tải, sau đó menu 0.8; nhấn Bắt đầu nhập đạo, kiểm tra camera/joystick/phi kiếm; thử bay đến khu cao, farm, lưu, mở lại; thử Low trước khi tăng High/Ultra.
- Nếu màn hình đen, cần nhật ký runtime từ Android, không chỉ log GitHub. Kết nối USB với máy tính, bật USB debugging, dùng Android platform-tools: `adb logcat -c`, mở app, sau đó `adb logcat -d -v threadtime > cuuthien-runtime.txt`. Gửi log đã kiểm tra không chứa dữ liệu riêng tư. Tìm CuuThienBoot, BOOT READY, AndroidRuntime, FATAL EXCEPTION, Unity, EGL, OutOfMemory. Nếu boot báo lỗi thì chụp thông báo.
- Nếu build lỗi, tải Download log archive từ GitHub Actions; artifact CuuThien-build-diagnostics chứa result.txt nếu CIBuild.Run đã chạy.

## Kiểm tra ở môi trường tạo gói
Tools/check_project.py, YAML workflow, JSON, cấu trúc ZIP và các điều kiện kiểm tra tĩnh. Không xác nhận biên dịch C#, shader, APK, FPS hay tương thích thiết bị khi chưa chạy Unity/Android.
