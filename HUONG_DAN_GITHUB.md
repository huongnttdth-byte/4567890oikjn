# Build game 0.5 bằng GitHub Actions

1. Tạo repository PRIVATE mới trên GitHub.
2. Giải nén ZIP và đưa toàn bộ nội dung vào thư mục gốc repository, gồm cả `.github` và `.gitignore`. Không upload nguyên ZIP. Kiểm tra có Assets, Packages, ProjectSettings và .github/workflows/build.yml ngay tại gốc.
3. Settings → Secrets and variables → Actions → New repository secret. Unity Personal: UNITY_LICENSE (nội dung file .ulf), UNITY_EMAIL, UNITY_PASSWORD. Unity Pro: UNITY_SERIAL, UNITY_EMAIL, UNITY_PASSWORD. Chỉ thiết lập nhóm tương ứng; tham khảo https://game.ci/docs/github/activation/. Không commit thông tin mật.
4. Actions → Build Cuu Thien Tu Tien → Run workflow → Android hoặc StandaloneWindows64 → Run workflow.
5. Khi build thành công, mở lần chạy đó, tải Artifacts. Android: giải nén và cài CuuThien.apk. Windows: giữ nguyên toàn bộ thư mục, chạy CuuThien.exe.

Unity version: 6000.0.23f1 (đọc từ ProjectSettings/ProjectVersion.txt). Workflow gọi CuuThien.CIBuild.Run để sử dụng ProjectSetup tạo scene và thiết lập trước khi build. APK thử nghiệm, không phải bản phát hành Play Store.

Chưa chạy Unity/GitHub Actions thực tế; có thể cần sửa lỗi import, giấy phép hoặc compiler. Private repository có giới hạn phút và dung lượng Actions. Xem https://docs.github.com/en/actions/concepts/billing-and-usage.
