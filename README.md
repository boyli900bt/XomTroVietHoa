# Xóm Trọ Việt Hóa

Launcher tải và cài bản Việt hóa game của **Xóm Trọ Việt Hóa**. Miễn phí, phi lợi nhuận.

## Tải launcher
Vào mục [Releases](https://github.com/boyli900bt/XomTroVietHoa/releases/tag/launcher), tải `XomTroVietHoa.exe` rồi chạy (không cần cài).

Launcher sẽ:
- tự tìm game trên máy (Steam và các thư mục game khác);
- tải và cài bản Việt hóa bằng một nút, **sao lưu file gốc** trước khi cài;
- gỡ Việt hóa, trả game về bản gốc bất cứ lúc nào;
- báo khi có bản Việt hóa mới (cập nhật từng game hoặc tất cả một lượt), hoặc khi game vừa lên bản khác;
- mở game bằng nút Chơi;
- dọn file Việt hóa còn sót khi game đã bị xóa khỏi máy.

Phần mềm diệt virus có thể báo nhầm vì launcher sửa file game. Hãy cho phép chạy nếu bạn tải từ đúng trang này.

## Mã nguồn mở
Toàn bộ mã nguồn launcher nằm trong thư mục [`launcher`](launcher), ai cũng đọc và kiểm tra được.

Launcher chỉ làm những việc sau trên máy bạn:
- đọc chỗ cài Steam trong registry (chỉ đọc, không ghi) để tìm game;
- tải danh sách game và gói Việt hóa từ GitHub này, ảnh game từ Steam (GitHub không vào được thì lấy danh sách từ xomtroviethoa.com);
- chép file Việt hóa vào thư mục game, sao lưu file gốc vào `%LOCALAPPDATA%\XomTroVietHoa`; cài hỏng giữa chừng thì tự trả lại file gốc;
- mở game khi bạn bấm Chơi (game Steam thì mở qua Steam);
- tải và thay bản launcher mới, chỉ khi bạn bấm "Cập nhật ngay"; file tải về phải khớp mã SHA256 mới được dùng;
- chép nội dung báo lỗi vào bộ nhớ tạm, chỉ khi bạn bấm "Chép báo lỗi"; launcher không tự gửi đi đâu;
- với vài game có trình cài riêng trong gói (ví dụ Kynseed), chạy trình cài đó;
- nếu thư mục game cần quyền quản trị, hỏi bạn trước rồi mới chạy lại launcher bằng quyền quản trị;
- mở trình duyệt khi bạn bấm link (Discord, trang game).

Launcher không chạy ngầm, không tự khởi động cùng Windows, không thu thập thông tin của bạn.

### Tự build exe từ mã nguồn
Chỉ cần Windows và Python 3 (trình biên dịch C# có sẵn trong Windows, .NET Framework 4):

```
cd launcher
python build.py --phathanh
```

File exe nằm ở `launcher\out\XomTroVietHoa.exe`.

## Code signing policy
Exe hiện chưa có chữ ký số, Xóm Trọ đang xin ký miễn phí qua [SignPath Foundation](https://signpath.org/). Cách build, người duyệt và quyền riêng tư: xem [Code signing policy](CODE_SIGNING_POLICY.md).

## Báo lỗi, góp ý
Discord: https://discord.gg/R8jsG7nxeh

## Ghi chú
Các game thuộc về nhà phát triển và nhà phát hành của chúng. Đây là bản dịch của người hâm mộ, không bán, không thu phí.

Mã nguồn launcher dùng giấy phép [MIT](LICENSE). Logo và hình ảnh của Xóm Trọ (thư mục `launcher\anh`) không nằm trong giấy phép này.
