# CỬU THIÊN TU TIÊN: VẠN GIỚI CHINH ĐỒ — 0.6

**Bản nâng cấp prototype, chưa biên dịch Unity.** Unity 6000.0.23f1, Built-in Render Pipeline, Android ARM64 IL2CPP, OpenGLES3, API 23–35. Giữ package ID com.cuuthien.vangioi. APK debug signing; không phải bản phát hành Play Store. Không có APK thật trong ZIP này.

## Nâng cấp từ 0.5
- Map Thanh Vân Sơn Mạch: phạm vi thiết kế 4 × 4 km, giới hạn bay 2.200 m; 7 tầng trên mặt đất và địa cung, 8 bãi farm, Đài Độ Kiếp. Sửa khoảng hở tại biên mesh địa hình trung tâm.
- Shader vân đá, rêu, tuyết theo độ dốc/độ cao; mây bán trong suốt; thác có dòng chuyển động; đèn linh khí và vòng sáng trên các đảo. Mô hình và shader tự tạo, chưa phải tài nguyên AAA.
- Áo nhiều lớp, viền vàng và chuyển động tà áo; giữ cánh Long Phượng, phi kiếm và joystick 360°.
- Kiếm khí bay thực sự có kiểm tra đoạn quét và va chạm; tự hướng vào quái gần; giữ nút đánh; thanh HP quái và số sát thương; bổ sung tạo hình cho quái theo nhóm.
- Culling chi tiết trang trí theo preset, không xóa collider; cải thiện giới hạn bay; hướng tới bãi farm theo camera; giữ tiến trình luyện kiếm hình nhân khi thoát game.
- Giữ tutorial, boss hai khu vực, 9 lượt thiên lôi, tu luyện, lưu cục bộ và 4 preset.

## Build APK bằng GitHub Actions
1. Giải nén ZIP. `Assets`, `Packages`, `ProjectSettings`, `.github`, `Tools` phải nằm cùng một cấp. Không upload nguyên ZIP làm dự án.
2. Cập nhật repository đang dùng bằng cách clone với Git/GitHub Desktop, sao chép toàn bộ nội dung gói này vào thư mục gốc repository, chấp nhận thay thế file trùng. Không xóa thư mục `.git` hay Secrets. Đảm bảo `.github/workflows/build.yml` được commit đúng tên, không còn workflow build trùng khác nếu không cần. Push lên main.
3. Giữ Unity Secrets đang dùng: Personal: UNITY_LICENSE (nội dung giấy phép ULF), UNITY_EMAIL, UNITY_PASSWORD theo GameCI; Pro: UNITY_SERIAL, UNITY_EMAIL, UNITY_PASSWORD. Không lưu thông tin xác thực trong mã nguồn. Giấy phép cần được GameCI chấp nhận trong container.
4. GitHub Actions > Cuu Thien 0.6 Android APK > Run workflow > main. Không Re-run lần chạy cũ.
5. Khi thành công, Artifacts > CuuThien-0.6-Android-APK > giải nén > CuuThien.apk. Cài trên máy Android ARM64 có OpenGLES3/API 23 trở lên. Nếu đã cài bản cũ với chữ ký khác, Android có thể không cho cập nhật; cần sao lưu tiến trình nếu có trước khi gỡ cài đặt. Không có bảo đảm cùng chữ ký giữa các runner.
6. Nếu thất bại, xem bước đỏ đầu tiên và tải log đầy đủ; artifact CuuThien-build-diagnostics có result.txt nếu Unity đã gọi được CIBuild.Run. Lỗi activation, import, C# compile xảy ra trước đó có thể chỉ xuất hiện trong job log.

Workflow dùng GameCI v4.3.0, image đã được tải thành công trong ảnh log trước đó: unityci/editor:ubuntu-6000.0.23f1-android-3. Không dùng CLI auto/latest. `Tools/check_project.py` kiểm tra file, API, JSON trước build. `ProjectSetup` tạo scene có Game component, lưu cấu hình và build. `Tools/check_apk.py` kiểm tra ZIP integrity và thư viện ARM64/IL2CPP; không chứng minh chữ ký, cài đặt hay khả năng chơi. Unity debug signing tự tạo; không upload thông tin bản quyền hoặc keystore vào repo.

## Kiểm tra local
Cài Unity đúng phiên bản + Android Build Support/SDK/NDK/OpenJDK. Mở project, chọn menu Cuu Thien > 1. Create or open playable scene. Nhấn Play. Android APK: Cuu Thien > 3. Build Android APK. File Builds/Android/CuuThien.apk.

## Phạm vi kiểm thử
Đã kiểm tra tĩnh YAML, mỗi step có run hoặc uses, bash -n, JSON, kiểm tra file, delimiter C# và test checker APK bằng ZIP mẫu (không phải APK). Không có Unity Editor ở môi trường tạo gói nên chưa compile C#, shader, Gradle; chưa test trên Android/PC. Không khẳng định đạt AAA, FPS hay 12 vùng hoàn chỉnh. ProjectSettings.asset là cấu hình tối thiểu; Unity sẽ nhập và chuẩn hóa khi mở dự án.

Xem Docs/QA-0.6.md để kiểm thử trên thiết bị thật. Docs/ArtReference là hình tham khảo, không phải mô hình game.
