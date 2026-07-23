# Hướng dẫn sử dụng LaTeX cho thư mục SRS

Thư mục này chứa tài liệu yêu cầu phần mềm (SRS) được viết bằng LaTeX và được build thành file PDF.

## 1. Mục đích

- Quản lý nội dung tài liệu theo cấu trúc source rõ ràng.
- Biên dịch sang PDF để xem trước và nộp báo cáo.
- Tách nội dung từng chương thành các file `.tex` riêng, dễ bảo trì.

## 2. Cấu trúc source

Các file chính trong thư mục:

- `main.tex` : file khởi đầu của tài liệu, định nghĩa class, package và cấu trúc tổng thể.
- `Introduction.tex` : file chứa nội dung chương giới thiệu được nhúng vào `main.tex` bằng lệnh `\input{Introduction.tex}`.
- `main.pdf` : file PDF kết quả sau khi biên dịch.
- `main.aux`, `main.toc`, `main.lof`, `main.lot`, `main.out` : file phụ sinh ra trong quá trình biên dịch.

## 3. Luồng chính (main flow)

Luồng làm việc chuẩn của dự án này là:

1. Chỉnh sửa nội dung trong `main.tex` hoặc các file `*.tex` thành phần.
2. Nếu thêm chương mới, dùng `\input{...}` trong `main.tex` để nhúng file đó.
3. Biên dịch file `main.tex` bằng LaTeX engine.
4. Build lại 1-2 lần để cập nhật mục lục, danh sách hình, danh sách bảng và tham chiếu nội bộ.

## 4. Cách biên dịch

Trong môi trường có LaTeX đã cài đặt, chạy lệnh sau trong thư mục `Doc/SRS`:

```bash
pdflatex -interaction=nonstopmode -synctex=1 main.tex
```

Nếu cần cập nhật mục lục và danh sách hình/bảng, chạy lại:

```bash
pdflatex -interaction=nonstopmode -synctex=1 main.tex
pdflatex -interaction=nonstopmode -synctex=1 main.tex
```

## 5. Quy ước khi thêm nội dung

- Chỉ chỉnh sửa đúng file `.tex` tương ứng với phần đang làm.
- Không nên sửa trực tiếp file PDF để chỉnh nội dung.
- Nếu muốn thêm một chương mới, hãy tạo file `.tex` mới rồi `\input` vào `main.tex`.
- Nên giữ tên file ngắn, rõ nghĩa và thống nhất với cấu trúc tài liệu.

## 6. Gợi ý công cụ

Có thể dùng:

- VS Code + LaTeX Workshop
- TeX Live / MiKTeX
- Overleaf nếu cần làm việc cộng tác trực tuyến

## 7. Kết quả mong đợi

Sau khi biên dịch thành công, bạn sẽ nhận được file PDF cuối cùng ở:

- `main.pdf`

Đây là tài liệu chính để rà soát và nộp cho dự án.
