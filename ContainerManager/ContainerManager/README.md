# Sổ theo dõi Container & Tờ khai (C# WinForms + Supabase Cloud)

Ứng dụng desktop quản lý danh sách 7 cột:
STT, Số Container, Số Seal, Số Tờ khai Hải quan, Số Tờ khai Vận chuyển độc lập, Ngày tạo, Ghi chú.

Dữ liệu lưu trên **Supabase** (cloud database miễn phí) — nhiều người, nhiều máy cùng mở ứng dụng
sẽ thấy và sửa chung một danh sách, cập nhật gần như ngay lập tức.

---

## BƯỚC 1 — Tạo tài khoản và project Supabase (làm 1 lần, ai đứng ra quản lý team làm bước này)

1. Vào https://supabase.com → **Start your project** → đăng nhập bằng GitHub hoặc email (miễn phí).
2. Bấm **New Project**:
   - Đặt tên project, ví dụ `container-manager`.
   - Đặt mật khẩu database bất kỳ (nhớ lưu lại, ít dùng tới sau này).
   - Chọn Region gần Việt Nam nhất (ví dụ Singapore).
   - Bấm **Create new project**, đợi khoảng 1-2 phút để khởi tạo.

3. Tạo bảng dữ liệu: vào menu bên trái chọn **SQL Editor** → **New query** → dán đoạn SQL sau rồi bấm **Run**:

```sql
create table container_records (
  id bigint generated always as identity primary key,
  so_container text not null,
  so_to_khai text default '',
  so_tk_vcdl text default '',
  trang_thai text default '',
  thanh_ly_hai_quan text default '',
  ma_sa_lan text default '',
  nam_sa_lan text default '',
  chuyen_sa_lan text default '',
  ma_tau text default '',
  nam text default '',
  chuyen text default '',
  kich_thuoc_noi_bo text default '',
  kich_thuoc_iso text default '',
  fe text default '',
  phuong_an_vao text default '',
  phuong_an_ra text default '',
  so_seal text default '',
  so_seal_1 text default '',
  so_seal_2 text default '',
  ma_hang_tau text default '',
  cntr_class text default '',
  cang_xep text default '',
  cang_do text default '',
  cang_dich text default '',
  ngay_vao_bai date,
  ngay_ra_bai date,
  trong_luong_vo numeric,
  trong_luong_hang numeric,
  loai_hang text default '',
  chu_hang text default '',
  so_booking text default '',
  so_van_don text default '',
  hang_hoa text default '',
  lenh_giao_nhan text default '',
  hang_noi_ngoai text default '',
  phuong_thuc_vao text default '',
  phuong_thuc_ra text default '',
  ghi_chu text default '',
  ngay_tao date default current_date,
  nguoi_cap_nhat text default '',
  ngay_cap_nhat timestamptz default now()
);

-- Cho phép ứng dụng đọc/ghi dữ liệu (bảng nội bộ team dùng chung, không public ra ngoài internet)
alter table container_records enable row level security;

create policy "cho phep doc" on container_records
  for select using (true);

create policy "cho phep them" on container_records
  for insert with check (true);

create policy "cho phep sua" on container_records
  for update using (true);

create policy "cho phep xoa" on container_records
  for delete using (true);
```

4. Lấy thông tin kết nối: menu bên trái chọn **Project Settings** (biểu tượng bánh răng) → **API**:
   - Copy **Project URL** (dạng `https://xxxxxxxxxxxx.supabase.co`)
   - Copy **anon public** key (chuỗi dài bắt đầu bằng `eyJ...`)

> ⚠️ **Lưu ý bảo mật:** khóa `anon public` sẽ nằm trong file cấu hình của ứng dụng, ai có file
> ứng dụng đều gọi được API này. Với dữ liệu container/tờ khai nội bộ team thì mức này thường
> chấp nhận được, nhưng đừng chia sẻ file cài đặt ra ngoài công khai. Nếu cần bảo mật chặt hơn
> (đăng nhập từng người, phân quyền xem/sửa), cứ nói mình sẽ bổ sung xác thực (Supabase Auth).

---

## BƯỚC 1.5 — Mở rộng thêm các trường dữ liệu mới (chỉ cần làm nếu bạn đã tạo bảng TRƯỚC bản cập nhật này)

> Nếu bạn **mới tạo bảng lần đầu** theo script ở Bước 1 phía trên (đã có sẵn đầy đủ field) thì
> **bỏ qua bước này**, sang thẳng Bước 2. Bước 1.5 chỉ dành cho ai đã tạo bảng từ phiên bản cũ
> (chỉ có 4-5 cột) và cần bổ sung thêm các trường mới mà không mất dữ liệu đã nhập.

Vào lại **SQL Editor** trên Supabase, dán và chạy đoạn SQL sau (đổi tên 2 cột cũ + thêm toàn bộ
các trường nghiệp vụ container/sà lan/tàu theo yêu cầu thực tế):

```sql
-- Đổi tên 2 cột cũ cho gọn và đúng nghiệp vụ hơn
alter table container_records rename column so_to_khai_hai_quan to so_to_khai;
alter table container_records rename column so_to_khai_van_chuyen_doc_lap to so_tk_vcdl;

-- Thêm toàn bộ các trường nghiệp vụ mới
alter table container_records
  add column if not exists trang_thai text default '',
  add column if not exists thanh_ly_hai_quan text default '',
  add column if not exists ma_sa_lan text default '',
  add column if not exists nam_sa_lan text default '',
  add column if not exists chuyen_sa_lan text default '',
  add column if not exists ma_tau text default '',
  add column if not exists nam text default '',
  add column if not exists chuyen text default '',
  add column if not exists kich_thuoc_noi_bo text default '',
  add column if not exists kich_thuoc_iso text default '',
  add column if not exists fe text default '',
  add column if not exists phuong_an_vao text default '',
  add column if not exists phuong_an_ra text default '',
  add column if not exists so_seal_1 text default '',
  add column if not exists so_seal_2 text default '',
  add column if not exists ma_hang_tau text default '',
  add column if not exists cntr_class text default '',
  add column if not exists cang_xep text default '',
  add column if not exists cang_do text default '',
  add column if not exists cang_dich text default '',
  add column if not exists ngay_vao_bai date,
  add column if not exists ngay_ra_bai date,
  add column if not exists trong_luong_vo numeric,
  add column if not exists trong_luong_hang numeric,
  add column if not exists loai_hang text default '',
  add column if not exists chu_hang text default '',
  add column if not exists so_booking text default '',
  add column if not exists so_van_don text default '',
  add column if not exists hang_hoa text default '',
  add column if not exists lenh_giao_nhan text default '',
  add column if not exists hang_noi_ngoai text default '',
  add column if not exists phuong_thuc_vao text default '',
  add column if not exists phuong_thuc_ra text default '';
```

> Script này an toàn để chạy lại nhiều lần (dùng `if not exists`), sẽ không xóa mất dữ liệu cũ bạn đã nhập.
> Nếu dòng `rename column` báo lỗi vì đã đổi tên trước đó rồi — bỏ qua 2 dòng đó, chạy tiếp phần
> `alter table ... add column` bên dưới là được.

---

## BƯỚC 1.6 — Mở rộng thêm ~38 trường theo mẫu phần mềm tham khảo (Container/Tàu/OOG/...)

Chạy tiếp đoạn SQL sau trong **SQL Editor**:

```sql
alter table container_records
  -- Nhiệt độ (container lạnh)
  add column if not exists nhiet_do_cai_dat text default '',
  add column if not exists nhiet_do_cam text default '',
  -- Vị trí bãi
  add column if not exists vi_tri_bai text default '',
  add column if not exists vi_tri_ke_hoach_bai text default '',
  -- Tờ khai nhập/xuất
  add column if not exists tk_hang_nhap text default '',
  add column if not exists tk_hang_xuat text default '',
  -- Hàng nguy hiểm / thông gió
  add column if not exists unno text default '',
  add column if not exists hazmat_class text default '',
  add column if not exists ventilation text default '',
  add column if not exists ventilation_unit text default '',
  add column if not exists lot_order text default '',
  add column if not exists manufacturing text default '',
  add column if not exists phan_loai_may_lanh text default '',
  add column if not exists tinh_trang text default '',
  add column if not exists container_status text default '',
  -- Tàu
  add column if not exists ten_tau text default '',
  add column if not exists chuyen_nx text default '',
  add column if not exists vi_tri_tren_tau text default '',
  add column if not exists etb timestamptz,
  add column if not exists etd timestamptz,
  add column if not exists atw timestamptz,
  add column if not exists atc timestamptz,
  -- Phương tiện vận chuyển
  add column if not exists phuong_tien_nhan text default '',
  add column if not exists phuong_tien_giao text default '',
  add column if not exists so_pt_van_chuyen text default '',
  add column if not exists so_romooc text default '',
  add column if not exists pt_giao_nhan text default '',
  -- Ghi chú giám định
  add column if not exists ghi_chu_giam_dinh text default '',
  -- Lệnh giao (bổ sung, "lệnh nhận" dùng chung cột lenh_giao_nhan cũ)
  add column if not exists lenh_giao text default '',
  add column if not exists pot text default '',
  add column if not exists dich_vu text default '',
  -- Trọng lượng / đo đạc
  add column if not exists gw numeric,
  add column if not exists max_gross numeric,
  add column if not exists do_am numeric,
  -- OOG (Out of Gauge)
  add column if not exists oog_top numeric default 0,
  add column if not exists oog_left numeric default 0,
  add column if not exists oog_right numeric default 0,
  add column if not exists oog_back numeric default 0,
  add column if not exists oog_front numeric default 0,
  -- Trạng thái / cờ đánh dấu
  add column if not exists vgm_verified boolean default false,
  add column if not exists doi_chieu boolean default false,
  add column if not exists huy boolean default false,
  add column if not exists da_chi_dinh_cap boolean default false,
  -- Ngày lệnh / hết hạn
  add column if not exists ngay_lenh timestamptz,
  add column if not exists ngay_het_han date;
```

> An toàn chạy lại nhiều lần, không ảnh hưởng dữ liệu cũ. Riêng 2 nút **"Reefer Information"** và
> **"Reefer Payment"** trong hình mẫu (mở form phụ quản lý container lạnh/thanh toán) mình **chưa**
> triển khai ở bản này — cần thêm 1-2 bảng dữ liệu con riêng, khá tốn công; nếu bạn cần, báo mình làm
> tiếp ở bước sau.

---

## BƯỚC 2 — Cấu hình ứng dụng (mỗi máy cài app đều làm bước này)

1. Mở file `AppConfig.cs`.
2. Thay 2 dòng:
   ```csharp
   public const string SupabaseUrl = "DÁN_SUPABASE_PROJECT_URL_VÀO_ĐÂY";
   public const string SupabaseAnonKey = "DÁN_SUPABASE_ANON_KEY_VÀO_ĐÂY";
   ```
   bằng Project URL và anon key đã lấy ở Bước 1.4. Ví dụ:
   ```csharp
   public const string SupabaseUrl = "https://abcxyzcompany.supabase.co";
   public const string SupabaseAnonKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...";
   ```
3. Lưu file. Toàn bộ máy cài ứng dụng này dùng **chung** một cặp URL + key thì sẽ thấy chung một dữ liệu.

---

## BƯỚC 3 — Chạy ứng dụng

### Yêu cầu
- Windows + **.NET 8 SDK**: https://dotnet.microsoft.com/download/dotnet/8.0
- Máy có kết nối Internet (vì dữ liệu nằm trên cloud).

### Chạy nhanh bằng dòng lệnh
```
dotnet run
```

### Hoặc mở bằng Visual Studio
Mở file `ContainerManager.csproj` → bấm **F5**.

### Đóng gói .exe để cài lên nhiều máy trong công ty
```
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
File chạy độc lập nằm ở:
`bin\Release\net8.0-windows\win-x64\publish\ContainerManager.exe`

Copy file `.exe` này (đã có sẵn `AppConfig.cs` được build kèm bên trong) sang máy khác trong team,
chạy trực tiếp không cần cài .NET hay cấu hình lại gì thêm.

---

## Tính năng
- Thêm / sửa / xóa dòng dữ liệu — thay đổi từ bất kỳ máy nào cũng lưu thẳng lên cloud.
- Tìm kiếm theo mọi cột, sắp xếp bằng cách bấm tiêu đề cột.
- Nút **⟳ Làm mới** để lấy dữ liệu mới nhất do người khác vừa thêm/sửa.
- Cột **Người cập nhật cuối** hiển thị tên máy/Windows của người sửa gần nhất — dễ biết ai vừa đổi gì.
- Thanh trạng thái phía dưới hiển thị đang kết nối tới project Supabase nào và thời điểm tải dữ liệu gần nhất.

## Lưu ý về việc dùng chung dữ liệu
- Ứng dụng **không** tự động cập nhật real-time khi người khác sửa — bạn cần bấm **Làm mới**
  (hoặc mở lại form Thêm/Sửa) để thấy thay đổi mới nhất. Nếu cần cập nhật tự động theo thời gian
  thực (real-time), Supabase hỗ trợ việc này — cứ yêu cầu mình bổ sung.
- Nếu hai người cùng sửa một dòng gần như cùng lúc, người lưu sau sẽ ghi đè người lưu trước
  (last write wins). Với nhu cầu quản lý container thông thường thì rủi ro này thấp.

## Cấu trúc dự án
```
ContainerManager/
├── ContainerManager.csproj
├── Program.cs
├── AppConfig.cs                  # Dán URL + key Supabase vào đây
├── Models/
│   └── ContainerRecord.cs
├── Services/
│   └── SupabaseService.cs        # Gọi REST API Supabase (CRUD qua Internet)
└── Forms/
    ├── MainForm.cs
    └── RecordEditForm.cs
```

## Muốn mở rộng thêm?
- Đăng nhập từng người dùng (Supabase Auth) + phân quyền xem/sửa theo vai trò
- Cập nhật dữ liệu real-time (tự làm mới khi người khác vừa sửa)
- Xuất Excel/CSV, lọc theo khoảng ngày, in báo cáo
- Lưu lịch sử thay đổi (audit log) từng dòng

Cứ nói yêu cầu, mình bổ sung tiếp.
