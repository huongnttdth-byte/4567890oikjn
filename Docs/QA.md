# Nghiệm thu và kiểm thử — Prototype 0.3

Trạng thái: **kiểm tra tĩnh cấu trúc tệp; chưa biên dịch/chạy Unity**. Mỗi tiêu chí cần chạy test thực tế trước khi xác nhận. Dưới đây là hướng dẫn kiểm thử, không phải báo cáo test đã pass.

| # | Test | Kết quả mong đợi | Hiện trạng |
|---|---|---|---|
|1|Import, tạo scene, Play|Màn hình chính, vào gameplay|Có mã, chưa chạy|
|2|WASD, chạy, nhảy, đánh|Di chuyển, va chạm, sát thương|Có mã, chưa chạy|
|3|Mở F ở tutorial 5|Bay lên/xuống/rẽ/tăng tốc/phanh/thu kiếm|Có mã, chưa chạy|
|4|Mở G, quan sát cánh|Cánh chuyển động, thu hồi, bay|Hoạt ảnh procedural; chưa rig/skinning production|
|5|T sau mở khóa|Cổng hai đầu, vị trí hợp lệ, trừ linh lực|Có mã, chưa chạy|
|6|Đánh E và né Q|VFX đồng thời sát thương/né|Có mã, chưa chạy; chưa VFX điện ảnh|
|7|Đấu boss, giảm HP dưới 66%/32%|Chuyển pha, đòn cảnh báo, thưởng đúng một lần|Có mã, chưa chạy|
|8|Chơi 10 bước, thử bỏ qua và tải lại|Hoàn thành, lưu bước|Có mã, chưa chạy; tiến trình thao tác từng bước có thể cần làm lại|
|9|Bay qua cổng, tới rương|Môi trường khám phá được, phần thưởng|Một vùng procedural, chưa đủ 12 vùng|
|10|Thu tinh thể, đánh quái, đột phá, cường hóa|EXP, linh thạch, tăng chỉ số|Có mã, chưa chạy|
|11|Lưu, thoát, mở lại; thử file JSON lỗi|Tải tiến trình hoặc dự phòng|Có mã, chưa chạy|
|12|Kiểm thử Android/PC|Điều khiển và HUD tương ứng|Có mã, chưa chạy thiết bị|
|13|Đổi Low/Medium/High/Ultra|Thay bóng, khoảng bóng, AA, FPS mục tiêu|Có mã; chưa đo hiệu năng|
|14|Thử rơi, bay sát núi, tử vong, spam nút|Không khóa tiến trình, hồi sinh|Chưa kiểm chứng; cần QA va chạm và AI|
|15|Xuất EXE/APK|Build thành công|Có lệnh Editor, chưa build|

## Phạm vi còn thiếu theo yêu cầu 20 phần
- 11 vùng còn lại và boss tương ứng, Thanh Vân Kiếm Tôn, 12 trường phái/cây kỹ năng, cốt truyện dài, NPC có lịch sinh hoạt, sự kiện, bí cảnh/câu đố, vật phẩm và chế tạo/luyện đan đầy đủ, linh thú, phi thuyền, 8 bộ cánh, thiên kiếp.
- Mesh/texture chất lượng cao, rig/skinning, animation blend trees, mocap, vật liệu PBR, nước/thác và mây thật, thời tiết/ngày đêm, âm nhạc động, VFX nhiều lớp và hậu kỳ. Mô hình hiện nay gồm mesh sinh bằng mã và hình học tổ hợp; không đạt yêu cầu nghệ thuật cuối cùng.
- LOD, terrain streaming, world partition tương đương, batching/pooling, adaptive performance, đo nhiệt độ/pin, device tiers và profiling. Mức đồ họa hiện tại chỉ điều chỉnh vài biến Unity; cảnh vẫn được tạo toàn bộ cùng lúc. Chưa có số liệu FPS thực tế.
- Điều khiển tay cầm, đổi phím, safe area, font đa ngôn ngữ, chỉnh độ phân giải, tạo nhân vật, màn hình trang bị đầy đủ, lưu an toàn nâng cao, đồng bộ liên nền tảng.
- AI hiện di chuyển theo hướng trực tiếp, chưa navmesh/pathfinding hoặc va chạm kẻ địch hoàn chỉnh. Sát thương theo vùng/hướng và khoảng cách tại thời điểm đánh; chưa dùng animation events/hit-stop. Boss có ba pha theo ngưỡng HP và mẫu vùng đánh, chưa có phá hủy đấu trường. Bay chưa có mount animation đầy đủ. Tutorial có 10 bước nhưng chưa xác minh mọi nhánh.

## Sau khi mở Unity
1. Chạy test theo bảng, ghi Unity version/OS/thiết bị, log, PASS/FAIL và video tái hiện lỗi. Không đánh dấu PASS nếu chỉ đọc mã.
2. Ưu tiên sửa lỗi chặn gameplay, va chạm, tutorial, font tiếng Việt và build Android trước khi đầu tư asset.
3. Tạo asset production theo art bible riêng, rig humanoid/quái thú, shader PBR, thay môi trường procedural thử nghiệm bằng terrain/mesh có LOD; thiết lập profiling bằng Unity Profiler, Frame Debugger, Android GPU Inspector khi phù hợp.
4. Chỉ mở rộng vùng khi bản Thanh Vân chạy ổn định từ đầu đến cuối. Mục tiêu thử nghiệm đề xuất: PC 1080p/60 FPS, Android tầm trung 30 FPS ổn định, cần chọn thiết bị cụ thể và đo, không bảo đảm trước.

## Kiểm thử bổ sung Long Phượng 0.3 (chưa chạy)
1. Mở save cũ đã có cánh; G hoặc nút Cánh phải mở cánh Long Phượng mặc định. Save mới phải mở ở bước 6 tutorial.
2. Quan sát từ trước/sau; lông hai bên và đầu linh thú phân biệt màu; cánh gập khi tắt, nghiêng theo nhân vật, không che hết camera.
3. Bay lên, xuống, rẽ, tăng tốc, phanh; kiểm tra va chạm, camera, sát thương trên không và chuyển qua phi kiếm.
4. Đổi Linh Vũ trong Túi đồ, lưu/tải lại; đổi lại Long Phượng. Thử chết/dịch chuyển lúc bay, không để lại trail kéo xuyên map.
5. Chuyển Low/High; Low giảm lớp dải sáng và lượng hạt. Đo frame time trên Android và PC, kiểm tra shader không hồng.
