# Nghiệm thu bản 0.6 (cần chạy Unity và Android)

| Bài test | Kết quả cần đạt | Trạng thái |
|---|---|---|
| Preflight | File/SDK/JSON hợp lệ | Đạt tĩnh |
| Workflow | YAML hợp lệ, đủ run/uses, lệnh bash parse được | Đạt tĩnh |
| APK checker | Phát hiện thiếu APK và thiếu ARM64, ZIP mẫu đủ entry vượt qua | Đạt tĩnh |
| C# / shader | Không có error khi import/compile | Chưa chạy |
| CI | Unity kích hoạt và build Gradle thành công | Chưa chạy |
| Android | Cài APK, mở vào màn hình đầu, Start hoạt động | Chưa chạy |
| Terrain | Bay từ cốc đến rìa 200m, không lọt qua khe nối | Chưa chạy |
| Visual | Thác chảy, mây mềm, đá/rêu/tuyết, tà áo, cánh mở/gập | Chưa chạy |
| Mobile | Giữ joystick, vuốt camera, tăng tốc, phanh, đánh đồng thời | Chưa chạy |
| Combat | Kiếm khí bay có hit; quái chết nhận thưởng một lần; quái tắt không nhận damage | Chưa chạy |
| Progress | Hình nhân chết, thoát vào lại, vẫn hoàn thành tutorial | Chưa chạy |
| Farm | 8 vùng, 6 slot mỗi vùng, hồi sinh đúng, quái bay | Chưa chạy |
| Boss | Hai boss, né đòn, chuyển phase, nhận thưởng | Chưa chạy |
| Độ kiếp | 9 lượt; thắng/thua đúng, lưu Thiên Tiên | Chưa chạy |
| Performance | So sánh Low/Medium/High/Ultra trên máy thật; log FPS và nhiệt | Chưa chạy |

Không có file APK đã build trong gói source. Kết quả test tĩnh không thay cho nghiệm thu runtime.
