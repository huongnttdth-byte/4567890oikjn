# CỬU THIÊN TU TIÊN: VẠN GIỚI CHINH ĐỒ

**Một niệm khai thiên địa — Một kiếm phá vạn giới.**

Prototype 0.4 — Thanh Vân Sơn Mạch. Dự án Unity 3D native (C#), không phải website. Mã nguồn được thiết kế để tạo môi trường và gameplay khi chạy. **Chưa import, biên dịch hoặc chạy trong Unity Editor; chưa có EXE/APK.** Không đạt chất lượng AAA/vertical slice hoàn thiện. Mô hình và âm thanh procedural là tài nguyên thử nghiệm, không phải asset production.

## 1. Cách mở và chạy

1. Giải nén toàn bộ ZIP vào thư mục riêng. Trong Unity Hub, cài Unity 6.0 LTS (phiên bản dự án ghi 6000.0.23f1; có thể dùng bản vá 6.0 LTS phù hợp). Cài Windows Build Support (IL2CPP nếu dùng IL2CPP) và Android Build Support kèm SDK, NDK, OpenJDK nếu cần xuất Android.
2. Unity Hub > Add > Add project from disk > chọn thư mục `CuuThienTuTien_03` (chứa Assets, Packages và ProjectSettings). Mở bằng Unity 6. Đợi Unity import và tạo các tệp cấu hình còn thiếu. Dự án dùng Built-in Render Pipeline, không dùng URP/HDRP. Nếu có cảnh mặc định, không bấm Play ngay.
3. Trên thanh menu Unity, chọn `Cuu Thien > 1. Create or open playable scene`. Lệnh tạo scene trống `Assets/Scenes/ThanhVan.unity` và đăng ký scene vào build settings. Scene trống ở chế độ chỉnh sửa là chủ ý: Game.Boot tạo toàn bộ mô hình, collider, camera, NPC và hệ thống khi Play.
4. Trong Project Settings > Player > Other Settings, bảo đảm Active Input Handling là Input Manager (Old) hoặc Both. Nếu Unity yêu cầu khởi động lại, thực hiện. Kiểm tra Console không có lỗi đỏ. Nhấn Play, chọn Bắt đầu nhập đạo.
5. PC: menu `Cuu Thien > 2. Build Windows x64`; Android: chuyển nền tảng Android trong Build Profiles, chọn `Cuu Thien > 3. Build Android APK`. Các lệnh build sử dụng Unity BuildPipeline, báo lỗi nếu build không thành công. APK debug cần được cài trên thiết bị tương thích và cho phép cài từ nguồn phù hợp. Mặc định Android ARM64/IL2CPP, màn hình ngang. Không bao gồm ký phát hành hoặc cấu hình Play Store.

Nếu gặp lỗi shader hoặc package, kiểm tra đang dùng Built-in Render Pipeline và các module đã được cài. Không có asset trả phí hoặc plugin bên thứ ba bắt buộc. Không có font đính kèm; cần kiểm tra tiếng Việt trong Editor và trên Android, thay bằng font có giấy phép phù hợp nếu bị thiếu ký tự. Unity tạo meta cho asset ở lần import đầu tiên.

## 2. Điều khiển

| PC | Thao tác |
|---|---|
| WASD | Di chuyển theo camera |
| Giữ chuột phải và rê | Xoay camera |
| Shift | Chạy / tăng tốc bay khi đang di chuyển |
| Space | Nhảy / bay lên |
| Ctrl trái | Hạ độ cao |
| F | Triệu hồi hoặc thu hồi phi kiếm (có ngay từ đầu) |
| G | Mở hoặc thu cánh (sau mở khóa) |
| X | Phanh bay |
| Chuột trái | Đánh thường, combo theo thời gian |
| E | Kỹ năng kiếm khí, tốn 22 linh lực, hồi 4 giây |
| Q | Né, tốn 10 linh lực, có miễn sát thương ngắn |
| T | Dịch chuyển giữa điểm xuất phát và trận pháp |
| R | Tương tác Trưởng lão |
| C / M / I | Tu luyện / bản đồ / túi đồ |
| Esc | Tạm dừng hoặc trở lại |

Android: joystick trái; vuốt vùng trống phía phải để xoay camera; nút cảm ứng đa điểm phía phải. Các nút sử dụng cùng cơ chế gameplay như PC. Bố cục 1280×720 được scale theo màn hình, chưa kiểm thử safe area và chưa cho phép kéo thả/tùy chỉnh vị trí nút.

## 3. Luồng chơi dự kiến

1. Gặp Trưởng lão ở đường đá phía trước điểm xuất phát; dùng R khi đến gần.
2. Di chuyển, chạy, nhảy, xoay camera. 3. Thu 3 tinh thể linh khí trên sân, mỗi tinh thể 15 EXP. Mở Tu luyện, đột phá với 30 EXP.
4. Hình nhân ở gần (10, 0), đánh thường ít nhất 2 lần, dùng E, Q và đánh bại hình nhân. 5. Dùng phi kiếm có sẵn, đi qua 3 cổng bay tọa độ (-30,30,22), (-110,100,90), (-230,210,170); có tăng tốc, lên cao, rẽ; thu kiếm và đáp xuống đất.
6. Mở cánh, bay rồi thu cánh và tiếp đất. 7. Dùng T dịch chuyển. 8. Boss Hộ Sơn Linh Thú ở (45,44) trên mặt phẳng X/Z; quan sát vòng báo đỏ và né trước khi đòn xảy ra. 9. Mở bản đồ, tìm rương (-48,-36). 10. Quay về gặp Trưởng lão. Menu > Trợ giúp cho phép bỏ qua từng bước. Bản đồ chỉ có vùng mẫu; không có 11 vùng còn lại.

## 4. Các tệp

| Tệp | Vai trò |
|---|---|
| Assets/Scripts/Game.cs | Boot, vòng lặp game, UI, phần thưởng, teleport, cấu hình |
| Assets/Scripts/World.cs | Địa hình mesh + collider, núi, đảo, công trình, cây, tinh thể, vòng bay |
| Assets/Scripts/Art.cs | Tạo mesh, vật liệu, kiến trúc |
| Assets/Scripts/Avatar.cs | Rig phân đoạn procedural, tay/chân, cánh, phi kiếm, trail |
| Assets/Scripts/PlayerController.cs | CharacterController, trọng lực, bay, nhảy, né, đòn đánh |
| Assets/Scripts/InputCamera.cs | Bàn phím/chuột, cảm ứng, camera bám đuổi |
| Assets/Scripts/Combat.cs | AI, boss, vòng cảnh báo, VFX, âm thanh tổng hợp |
| Assets/Scripts/Progress.cs | SaveData, lưu/tải JSON, tutorial |
| Assets/Resources/*.shader | Shader vật liệu và bầu trời Built-in |
| Assets/Editor/ProjectSetup.cs | Tạo scene, thiết lập build, xuất Windows/Android |
| Docs/QA.md | Tiêu chí nghiệm thu, kiểm thử, giới hạn |
| Docs/Yeucau-goc.txt | Yêu cầu gốc của người dùng |

## 5. Dữ liệu

Lưu cục bộ `Application.persistentDataPath/cuuthien-v1.json`, có file dự phòng `.bak`. Tự lưu định kỳ, khi qua bước hướng dẫn, nhận phần thưởng, đóng hoặc đưa app xuống nền. Khi đang bay hoặc vị trí không an toàn, điểm lưu chuyển về spawn. Boss đã hạ, rương, tinh thể, vòng bay, cảnh giới, linh thạch, mở khóa, cường hóa và đồ họa được lưu; trạng thái chiến đấu tức thời và một số thao tác tutorial trong bước đang làm không được lưu. Không có tài khoản, mạng hoặc đồng bộ PC/Android. Chơi mới xóa file lưu sau hai lần xác nhận.

## 7. Bản nâng cấp 0.2 – Ngự kiếm giữa thiên địa

- Phạm vi X/Z ±2.000 m; giới hạn bay Y=2.200 m. 7 mốc từ Thanh Vân Cốc tới Thiên Môn Đỉnh (cao 1.773 m), một địa cung mở xuống Y=-84. Đảo bay có mesh collider, 6 bí bảo trên cao và 1 bí bảo địa cung, lưu bằng bitmask.
- Phi kiếm có ngay khi bắt đầu; tốc độ thiết kế 54 m/s thường, 135 m/s tăng tốc; quán tính, nghiêng thân, nghiêng kiếm và camera rộng hơn. Vẫn có tutorial mặt đất.
- Boss Thanh Vân Kiếm Tôn tại (650,1773,900), mở cùng boss tân thủ; mô hình humanoid procedural, sáu kiếm, 850 HP, 3 pha kế thừa AI với biến thể di chuyển trên cao và kiếm khí tím. Hộ Sơn Linh Thú vẫn có ở sân tân thủ.
- Kiếm khí hình lưỡi liềm ba lớp, tia va chạm, hạt theo nền tảng; màu vàng, xanh, tím; chưa có animation rig chuyên nghiệp hoặc hậu kỳ bloom.
- Chưa có streaming chunk/LOD đầy đủ, thời tiết, hang động khép kín, 11 vùng còn lại, nhiều công pháp, asset AAA hoặc đo hiệu năng. Địa cung là hố mở procedural, không phải hệ thống hang động hoàn thiện. Cần kiểm tra va chạm, địa hình giáp ranh, boss, save/load và điều khiển Android trước khi phát hành.
- Dữ liệu lưu v1 dùng chung với 0.1, nên sao lưu trước khi thử. Có thể chọn chơi mới để kiểm tra tutorial từ đầu.

## 8. Bản nâng cấp 0.3 — Long Phượng Thiên Dực

- Giữ toàn bộ map và phi kiếm 0.2. Thêm lựa chọn cánh Long Phượng Thiên Dực: Kim Phượng vàng trắng bên trái, Thanh Long xanh lam bên phải, mỗi bên 40 lông mesh cong nhiều lớp, phù điêu đầu linh thú cách điệu, dải năng lượng động, vệt bay và hạt. Không dùng ảnh phẳng làm cánh.
- Mở khóa cùng cánh Linh Vũ ở bước 6 (chỉ số tutorial 5); người đã mở cánh ở save cũ có thể dùng ngay. Mặc định chọn Long Phượng. Túi đồ có nút chọn Long Phượng/Linh Vũ, lưu vào JSON `basicWingSelected`.
- G trên PC hoặc nút Cánh trên Android để bật/tắt. Tốc độ Long Phượng 50 m/s, tăng tốc tối đa thiết kế 125 m/s; cánh Linh Vũ giữ 38 m/s. Điều khiển bay như trước. Camera lùi 19 m khi dùng Long Phượng. Cánh mở/gập dần, vỗ cánh chậm hơn khi tăng tốc; dải sáng và hạt theo mức chất lượng, xóa vệt khi dịch chuyển.
- Mã mới: `Assets/Scripts/LongPhuongWings.cs`, `Assets/Resources/CelestialFeather.shader`, `Assets/Resources/CelestialEnergy.shader`. Ảnh tham khảo nằm ngoài Assets trong `Docs/ArtReference/`, không được render trong game.
- Đây là mô hình procedural cách điệu và hoạt ảnh bằng mã; không phải bản sao 3D chất lượng điện ảnh của ảnh tham khảo, chưa có rig xương chi tiết hay bloom hậu kỳ. Chưa biên dịch hoặc đo FPS.

## 9. Prototype 0.4 — Joystick phi hành Android
- Joystick tròn cố định bên trái, núm kéo 360 độ, vùng chết 13%, tỉ lệ tốc độ theo độ kéo.
- Bật phi kiếm (hoặc cánh), kéo joystick để bay theo hướng camera; vuốt vùng trống giữa/phải để ngẩng/cúi camera và đổi độ cao. Nút Lên/Xuống vẫn dùng được, tăng tốc/phanh riêng.
- Thả joystick sẽ giảm tốc về 0 (lơ lửng khi còn chế độ bay). Cảm ứng được giữ theo finger ID từ lúc chạm tới lúc nhả, không kích hoạt nút khác khi kéo qua.
- PC giữ điều khiển cũ; lưu game và tài nguyên bản 0.3 giữ nguyên.
- Kiểm thử cần làm trên Android: kéo đủ 8 hướng, kéo nhẹ/mạnh, đồng thời giữ joystick + tăng tốc/kỹ năng, kéo ra ngoài vòng và thả, đổi camera lên/xuống, mở menu khi giữ joystick, thử màn hình 16:9 và 20:9, thử phi kiếm/cánh, thử tutorial và va chạm.
- Chưa có Unity Editor trong môi trường này, chưa compile, chưa build APK hoặc chạy trên thiết bị.

## 0.5 — Bãi farm & Cửu Trọng Thiên Kiếp

Mở rộng trực tiếp từ 0.4; giữ joystick phi hành, phi kiếm, cánh Long Phượng, địa hình 4 × 4 km và hai boss. Không thay đổi engine. Mã mới: `Assets/Scripts/FarmTrials.cs`; kết nối `Game.cs`, `Combat.cs`, `PlayerController.cs`, `Progress.cs`.

- 8 bãi farm x 6 vị trí quái (48 vị trí, chỉ khởi tạo khi người chơi đến gần trong 150 m, tắt quái ở xa). Quái tuần tra, truy đuổi, báo trước đòn đánh, trở về bãi; hồi sinh sau 12–26 giây; bãi cao có quái bay. Mô hình thủ tục tái sử dụng thân hình cơ bản với các phụ kiện linh khí, không phải 8 bộ model AAA.
- Mở Bản đồ > Danh sách bãi farm / Đài Độ Kiếp > chọn bãi để hiển thị tên, khoảng cách 3D, chênh lệch độ cao và tọa độ đích. Tự phi hành đến, không dịch chuyển tự động. Vòng màu đánh dấu bãi. EXP/linh thạch nhận trực tiếp khi hạ quái, lưu ngay.
- Đài Độ Kiếp tại X=1250, Y=2052, Z=1450. Bay tới, hạ cánh và nhấn R hoặc Tương tác. Điều kiện: hoàn thành tân thủ, Hóa Giới, 500 EXP, 200 linh thạch. 9 lượt lôi kiếp có vòng báo trước, bán kính tăng qua 3 giai đoạn; sét xanh, tím, vàng, sát thương thật. Di chuyển/né vòng đỏ; rời trận hoặc chết là thất bại, được thử lại, không mất chi phí. Chi phí chỉ trừ khi vượt 9 lượt; nhận cảnh giới Thiên Tiên, tăng HP/MP và sát thương theo công thức hiện có, hồi đầy, lưu tiến trình. Không có map thiên giới mới sau khi thăng thiên; đây là đột phá cảnh giới trên đài cao, không phải vùng thế giới thứ 13.
- Tương thích dữ liệu lưu version 1: mở rộng miền cảnh giới 0–6. Đang độ kiếp nếu thoát ứng dụng thì lượt thử không được lưu; có thể thử lại. Quái farm hồi sinh khi tải phiên mới; phần thưởng và cảnh giới được lưu.

### Kiểm thử cần chạy trong Unity
1. Mở scene theo hướng dẫn ở trên, kiểm tra Console không có lỗi biên dịch.
2. Đến từng bãi; thấy 6 quái, hạ một quái, kiểm tra EXP/linh thạch và hồi sinh đúng thời gian. Bay xa >150 m rồi quay lại; không tạo quái trùng, boss không hồi sinh theo bãi.
3. Thử bãi Kiếm Đài và Phù Không Đảo khi đang bay; xác nhận quái bay, chiến đấu và giới hạn truy đuổi.
4. Chọn đài độ kiếp từ bản đồ; bay đến đúng tọa độ và thử khi chưa đủ điều kiện. Đủ điều kiện mới bắt đầu; né đòn, kiểm tra đủ 9 lượt; thử bị hạ gục và rời đài, không trừ chi phí; hoàn thành thì chỉ nhận thăng cấp một lần. Thử cả PC và Android.
5. Lưu, thoát và tải lại; kiểm tra cảnh giới Thiên Tiên, tài nguyên, cánh; kiểm tra build Windows và APK trên thiết bị thật.

Chỉ kiểm tra tĩnh và đóng gói ở môi trường hiện tại. Không có Unity Editor hoặc C# compiler tương thích để xác nhận biên dịch/chạy, không có APK/EXE. Các mức chỉ số/tốc độ/hồi sinh cần cân bằng sau playtest.
