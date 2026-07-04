using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ContainerManager.Controls;
using ContainerManager.Models;

namespace ContainerManager.Forms
{
    /// <summary>
    /// Form Thêm/Sửa dữ liệu container - bố cục 1 màn hình duy nhất, chia nhiều nhóm (GroupBox)
    /// theo đúng phong cách phần mềm quản lý container tham khảo (nền xanh nhạt, ô nhập vàng nhạt).
    /// Dùng "field binding" (danh sách ánh xạ Control <-> thuộc tính model) để rút gọn code
    /// thay vì khai báo tay hàng chục biến control riêng lẻ.
    /// </summary>
    public class RecordEditForm : Form
    {
        // ---- Bảng màu theo phong cách phần mềm tham khảo ----
        private static readonly Color ColorPageBg = Color.FromArgb(241, 245, 249);
        private static readonly Color ColorGroupBg = Color.FromArgb(202, 219, 235);   // xanh nhạt
        private static readonly Color ColorFieldBg = Color.FromArgb(255, 255, 204);   // vàng nhạt
        private static readonly Color ColorFieldBgReadOnly = Color.FromArgb(222, 226, 230);
        private static readonly Color ColorAccent = Color.FromArgb(79, 70, 229);
        private static readonly Color ColorAccentHover = Color.FromArgb(67, 56, 202);
        private static readonly Color ColorTextDark = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorBorder = Color.FromArgb(226, 232, 240);

        private static readonly Font SmallFont = new("Segoe UI", 8f);
        private static readonly Font SmallBoldFont = new("Segoe UI", 8f, FontStyle.Bold);
        private const int RowH = 24;

        // ---- Field binding: ánh xạ Control <-> thuộc tính ContainerRecord ----
        private class TextBinding
        {
            public Control Control = null!;
            public string Label = "";
            public bool Required;
            public Func<ContainerRecord, string> Getter = null!;
            public Action<ContainerRecord, string> Setter = null!;
        }

        private class DecimalBinding
        {
            public TextBox Control = null!;
            public string Label = "";
            public bool Required;
            public Func<ContainerRecord, decimal?> Getter = null!;
            public Action<ContainerRecord, decimal?> Setter = null!;
        }

        private class DateBinding
        {
            public DateTimePicker Control = null!;
            public string Label = "";
            public bool Required;
            public Func<ContainerRecord, DateTime?> Getter = null!;
            public Action<ContainerRecord, DateTime?> Setter = null!;
        }

        private class BoolBinding
        {
            public CheckBox Control = null!;
            public Func<ContainerRecord, bool> Getter = null!;
            public Action<ContainerRecord, bool> Setter = null!;
        }

        private readonly List<TextBinding> _textFields = new();
        private readonly List<DecimalBinding> _decimalFields = new();
        private readonly List<DateBinding> _dateFields = new();
        private readonly List<BoolBinding> _boolFields = new();

        private Panel _contentPanel = null!;
        private TextBox _txtSoContainer = null!;
        private readonly RoundedButton _btnSave = new();
        private readonly RoundedButton _btnCancel = new();
        private readonly Label _lblError = new();

        public ContainerRecord Result { get; private set; }

        public RecordEditForm(ContainerRecord? existing)
        {
            Result = existing ?? new ContainerRecord();
            BuildUi(existing != null);
            LoadValues();
        }

        // ================= KHUNG FORM TỔNG =================

        private void BuildUi(bool isEdit)
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = true;
            MinimizeBox = false;
            ShowIcon = false;
            Text = isEdit ? "Sửa dòng dữ liệu" : "Thêm dòng mới";
            ClientSize = new Size(1400, 840);
            MinimumSize = new Size(1000, 600);
            Font = new Font("Segoe UI", 9.5f);
            BackColor = Color.White;

            var accentStrip = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = ColorAccent };

            // ---- Header: tiêu đề + ô Số Container (trường khóa chính, luôn nổi bật) ----
            var headerPanel = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White, Padding = new Padding(20, 10, 20, 0) };
            var lblHeader = new Label
            {
                Text = isEdit ? "✎  Sửa dòng dữ liệu" : "+  Thêm dòng mới",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = ColorTextDark,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(20, 8),
                Size = new Size(300, 32)
            };
            var lblSoContainer = new Label
            {
                Text = "Số Container *",
                UseMnemonic = false,
                Font = SmallBoldFont,
                ForeColor = ColorDanger,
                Location = new Point(340, 8),
                Size = new Size(90, 18),
                TextAlign = ContentAlignment.MiddleLeft
            };
            _txtSoContainer = new TextBox
            {
                Location = new Point(340, 26),
                Size = new Size(160, 22),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = ColorFieldBg
            };
            headerPanel.Controls.Add(lblHeader);
            headerPanel.Controls.Add(lblSoContainer);
            headerPanel.Controls.Add(_txtSoContainer);

            // ---- Footer: nút Lưu/Hủy ----
            var footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = ColorPageBg, Padding = new Padding(20, 13, 20, 13) };
            var footerTopBorder = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = ColorBorder };
            footerPanel.Controls.Add(footerTopBorder);

            _btnCancel.Text = "Hủy";
            _btnCancel.UseMnemonic = false;
            _btnCancel.Size = new Size(100, 38);
            _btnCancel.Location = new Point(ClientSize.Width - 100 - 140 - 32, 12);
            _btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnCancel.NormalBackColor = Color.White;
            _btnCancel.HoverBackColor = Color.FromArgb(226, 232, 240);
            _btnCancel.BackColor = Color.White;
            _btnCancel.NormalTextColor = ColorTextDark;
            _btnCancel.ForeColor = ColorTextDark;
            _btnCancel.FlatAppearance.BorderSize = 1;
            _btnCancel.FlatAppearance.BorderColor = ColorBorder;
            _btnCancel.DialogResult = DialogResult.Cancel;

            _btnSave.Text = "Lưu dữ liệu";
            _btnSave.UseMnemonic = false;
            _btnSave.Size = new Size(140, 38);
            _btnSave.Location = new Point(ClientSize.Width - 140 - 20, 12);
            _btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnSave.NormalBackColor = ColorAccent;
            _btnSave.HoverBackColor = ColorAccentHover;
            _btnSave.BackColor = ColorAccent;
            _btnSave.Click += BtnSave_Click;

            footerPanel.Controls.Add(_btnCancel);
            footerPanel.Controls.Add(_btnSave);

            var errorPanel = new Panel { Dock = DockStyle.Bottom, Height = 24, BackColor = Color.White, Padding = new Padding(20, 2, 20, 0) };
            _lblError.AutoSize = true;
            _lblError.UseMnemonic = false;
            _lblError.Font = SmallBoldFont;
            _lblError.ForeColor = ColorDanger;
            errorPanel.Controls.Add(_lblError);

            // ---- Vùng nội dung cuộn được (chứa các GroupBox) ----
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = ColorPageBg,
                Padding = new Padding(16)
            };

            BuildContainerGroup(_contentPanel);
            BuildTauGroup(_contentPanel);
            BuildGhiChuGroup(_contentPanel);
            BuildGhiChuGiamDinhGroup(_contentPanel);
            BuildKhacGroup(_contentPanel);
            BuildOogGroup(_contentPanel);

            Controls.Add(_contentPanel);
            Controls.Add(errorPanel);
            Controls.Add(footerPanel);
            Controls.Add(headerPanel);
            Controls.Add(accentStrip);

            AcceptButton = null;
            CancelButton = _btnCancel;
        }

        private GroupBox NewGroup(Panel parent, string title, Point location, Size size)
        {
            var gb = new GroupBox
            {
                Text = title,
                Location = location,
                Size = size,
                BackColor = ColorGroupBg,
                Font = SmallBoldFont,
                ForeColor = ColorTextDark
            };
            parent.Controls.Add(gb);
            return gb;
        }

        // ================= NHÓM: THÔNG TIN CONTAINER =================

        private void BuildContainerGroup(Panel parent)
        {
            var gb = NewGroup(parent, "Thông tin Container", new Point(10, 10), new Size(700, 470));

            int xA = 12, xB = 360;
            int yA = 24, yB = 24;

            // ---- Cột A ----
            AddText(gb, xA, yA, "Mã nội bộ", 95, 130, r => r.KichThuocNoiBo, (r, v) => r.KichThuocNoiBo = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Kích cỡ", 95, 130, r => r.KichThuocIso, (r, v) => r.KichThuocIso = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Nhiệt độ cài đặt", 95, 130, r => r.NhietDoCaiDat, (r, v) => r.NhietDoCaiDat = v); yA += RowH;
            AddText(gb, xA, yA, "Nhiệt độ cắm", 95, 130, r => r.NhietDoCam, (r, v) => r.NhietDoCam = v); yA += RowH;

            AddDecimal(gb, xA, yA, "GW", 95, 90, r => r.Gw, (r, v) => r.Gw = v);
            AddCheckInline(gb, xA + 95 + 92, yA + 3, "VGM", r => r.VgmVerified, (r, v) => r.VgmVerified = v);
            yA += RowH;

            AddText(gb, xA, yA, "Niêm chì", 95, 130, r => r.SoSeal, (r, v) => r.SoSeal = v); yA += RowH;
            AddText(gb, xA, yA, "Niêm chì 1", 95, 130, r => r.SoSeal1, (r, v) => r.SoSeal1 = v); yA += RowH;
            AddText(gb, xA, yA, "Niêm chì 2", 95, 130, r => r.SoSeal2, (r, v) => r.SoSeal2 = v); yA += RowH;
            AddText(gb, xA, yA, "Cntr Class", 95, 130, r => r.CntrClass, (r, v) => r.CntrClass = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Trạng thái Cnt", 95, 130, r => r.TrangThai, (r, v) => r.TrangThai = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Vị trí bãi", 95, 130, r => r.ViTriBai, (r, v) => r.ViTriBai = v); yA += RowH;
            AddText(gb, xA, yA, "Loại hàng", 95, 130, r => r.LoaiHang, (r, v) => r.LoaiHang = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Hàng hoá", 95, 130, r => r.HangHoa, (r, v) => r.HangHoa = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Phương án vào", 95, 130, r => r.PhuongAnVao, (r, v) => r.PhuongAnVao = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Phương án ra", 95, 130, r => r.PhuongAnRa, (r, v) => r.PhuongAnRa = v); yA += RowH;

            var lblDichVu = new Label { Text = "Dịch vụ", Font = SmallFont, Location = new Point(xA, yA + 3), Size = new Size(95, 18) };
            var txtDichVu = new TextBox
            {
                Location = new Point(xA + 97, yA), Size = new Size(228, 74),
                Multiline = true, Font = SmallFont, BorderStyle = BorderStyle.FixedSingle, BackColor = ColorFieldBg
            };
            gb.Controls.Add(lblDichVu);
            gb.Controls.Add(txtDichVu);
            _textFields.Add(new TextBinding { Control = txtDichVu, Label = "Dịch vụ", Getter = r => r.DichVu, Setter = (r, v) => r.DichVu = v });

            // ---- Cột B ----
            AddText(gb, xB, yB, "Hàng Nội\\Ngoại", 105, 130, r => r.HangNoiNgoai, (r, v) => r.HangNoiNgoai = v, required: true); yB += RowH;
            AddText(gb, xB, yB, "Số tờ khai VCĐL", 105, 130, r => r.SoTkVcdl, (r, v) => r.SoTkVcdl = v); yB += RowH;
            AddText(gb, xB, yB, "TK hàng nhập", 105, 130, r => r.TkHangNhap, (r, v) => r.TkHangNhap = v); yB += RowH;
            AddText(gb, xB, yB, "TK hàng xuất", 105, 130, r => r.TkHangXuat, (r, v) => r.TkHangXuat = v); yB += RowH;
            AddText(gb, xB, yB, "Hãng khai thác", 105, 130, r => r.MaHangTau, (r, v) => r.MaHangTau = v, required: true); yB += RowH;
            AddText(gb, xB, yB, "Ful/Empty", 105, 130, r => r.Fe, (r, v) => r.Fe = v, required: true); yB += RowH;
            AddText(gb, xB, yB, "UNNO", 105, 130, r => r.Unno, (r, v) => r.Unno = v); yB += RowH;
            AddText(gb, xB, yB, "Class", 105, 130, r => r.HazmatClass, (r, v) => r.HazmatClass = v); yB += RowH;
            AddText(gb, xB, yB, "Ventilation", 105, 130, r => r.Ventilation, (r, v) => r.Ventilation = v); yB += RowH;
            AddText(gb, xB, yB, "Ventilation Unit", 105, 130, r => r.VentilationUnit, (r, v) => r.VentilationUnit = v); yB += RowH;
            AddText(gb, xB, yB, "Lot Order", 105, 130, r => r.LotOrder, (r, v) => r.LotOrder = v); yB += RowH;
            AddText(gb, xB, yB, "Manufacturing", 105, 130, r => r.Manufacturing, (r, v) => r.Manufacturing = v); yB += RowH;
            AddText(gb, xB, yB, "Phân loại máy lạnh", 105, 130, r => r.PhanLoaiMayLanh, (r, v) => r.PhanLoaiMayLanh = v); yB += RowH;
            AddDecimal(gb, xB, yB, "Tare weight", 105, 130, r => r.TrongLuongVo, (r, v) => r.TrongLuongVo = v, required: true); yB += RowH;
            AddDecimal(gb, xB, yB, "Trọng lượng hàng", 105, 130, r => r.TrongLuongHang, (r, v) => r.TrongLuongHang = v, required: true); yB += RowH;
            AddDecimal(gb, xB, yB, "Max gross", 105, 130, r => r.MaxGross, (r, v) => r.MaxGross = v); yB += RowH;
            AddDecimal(gb, xB, yB, "Độ ẩm", 105, 130, r => r.DoAm, (r, v) => r.DoAm = v); yB += RowH;
            AddText(gb, xB, yB, "Tình trạng", 105, 130, r => r.TinhTrang, (r, v) => r.TinhTrang = v); yB += RowH;
            AddText(gb, xB, yB, "Container status", 105, 130, r => r.ContainerStatus, (r, v) => r.ContainerStatus = v); yB += RowH;
        }

        // ================= NHÓM: THÔNG TIN TÀU =================

        private void BuildTauGroup(Panel parent)
        {
            var gb = NewGroup(parent, "Thông tin tàu", new Point(720, 10), new Size(430, 330));
            int x = 12, y = 24;

            AddText(gb, x, y, "Tên tàu", 95, 300, r => r.TenTau, (r, v) => r.TenTau = v); y += RowH;

            // Tàu / Năm / Chuyến - 3 ô trên 1 hàng
            var lbl1 = new Label { Text = "Tàu/Năm/Chuyến", Font = SmallFont, Location = new Point(x, y + 3), Size = new Size(95, 18) };
            gb.Controls.Add(lbl1);
            var tbTau = MakeTextBox(new Point(x + 97, y), new Size(90, 20));
            var tbNam = MakeTextBox(new Point(x + 191, y), new Size(60, 20));
            var tbChuyen = MakeTextBox(new Point(x + 255, y), new Size(60, 20));
            gb.Controls.Add(tbTau); gb.Controls.Add(tbNam); gb.Controls.Add(tbChuyen);
            _textFields.Add(new TextBinding { Control = tbTau, Label = "Mã Tàu", Required = true, Getter = r => r.MaTau, Setter = (r, v) => r.MaTau = v });
            _textFields.Add(new TextBinding { Control = tbNam, Label = "Năm", Required = true, Getter = r => r.Nam, Setter = (r, v) => r.Nam = v });
            _textFields.Add(new TextBinding { Control = tbChuyen, Label = "Chuyến", Required = true, Getter = r => r.Chuyen, Setter = (r, v) => r.Chuyen = v });
            y += RowH;

            AddText(gb, x, y, "Chuyến N/X", 95, 130, r => r.ChuyenNx, (r, v) => r.ChuyenNx = v);
            AddText(gb, x + 232, y, "Vị trí trên tàu", 95, 90, r => r.ViTriTrenTau, (r, v) => r.ViTriTrenTau = v);
            y += RowH;

            AddDate(gb, x, y, "ETB", 95, 130, r => r.Etb, (r, v) => r.Etb = v, withTime: true);
            AddDate(gb, x + 232, y, "ETD", 40, 130, r => r.Etd, (r, v) => r.Etd = v, withTime: true);
            y += RowH;

            AddDate(gb, x, y, "ATW", 95, 130, r => r.Atw, (r, v) => r.Atw = v, withTime: true);
            AddDate(gb, x + 232, y, "ATC", 40, 130, r => r.Atc, (r, v) => r.Atc = v, withTime: true);
            y += RowH + 4;

            AddDate(gb, x, y, "Ngày vào bãi", 95, 130, r => r.NgayVaoBai, (r, v) => r.NgayVaoBai = v, required: true, withTime: true);
            y += RowH;
            AddDate(gb, x, y, "Ngày ra bãi", 95, 130, r => r.NgayRaBai, (r, v) => r.NgayRaBai = v, withTime: true);
            y += RowH;

            AddText(gb, x, y, "Phương tiện nhận", 95, 130, r => r.PhuongTienNhan, (r, v) => r.PhuongTienNhan = v); y += RowH;
            AddText(gb, x, y, "Phương tiện giao", 95, 130, r => r.PhuongTienGiao, (r, v) => r.PhuongTienGiao = v); y += RowH;

            AddText(gb, x, y, "Số PT vận chuyển", 95, 130, r => r.SoPtVanChuyen, (r, v) => r.SoPtVanChuyen = v);
            AddText(gb, x + 232, y, "Số Romooc", 95, 90, r => r.SoRomooc, (r, v) => r.SoRomooc = v);
            y += RowH;

            AddText(gb, x, y, "PT giao nhận", 95, 130, r => r.PtGiaoNhan, (r, v) => r.PtGiaoNhan = v); y += RowH;
            AddText(gb, x, y, "Vị trí kế hoạch bãi", 95, 130, r => r.ViTriKeHoachBai, (r, v) => r.ViTriKeHoachBai = v); y += RowH;

            var lbl2 = new Label { Text = "Salan/Năm/Chuyến", Font = SmallFont, Location = new Point(x, y + 3), Size = new Size(95, 18) };
            gb.Controls.Add(lbl2);
            var tbSalan = MakeTextBox(new Point(x + 97, y), new Size(90, 20));
            var tbNamSalan = MakeTextBox(new Point(x + 191, y), new Size(60, 20));
            var tbChuyenSalan = MakeTextBox(new Point(x + 255, y), new Size(60, 20));
            gb.Controls.Add(tbSalan); gb.Controls.Add(tbNamSalan); gb.Controls.Add(tbChuyenSalan);
            _textFields.Add(new TextBinding { Control = tbSalan, Label = "Mã Sà Lan", Getter = r => r.MaSaLan, Setter = (r, v) => r.MaSaLan = v });
            _textFields.Add(new TextBinding { Control = tbNamSalan, Label = "Năm Sà Lan", Getter = r => r.NamSaLan, Setter = (r, v) => r.NamSaLan = v });
            _textFields.Add(new TextBinding { Control = tbChuyenSalan, Label = "Chuyến Sà Lan", Getter = r => r.ChuyenSaLan, Setter = (r, v) => r.ChuyenSaLan = v });
            y += RowH;

            AddText(gb, x, y, "Phương thức vào", 95, 130, r => r.PhuongThucVao, (r, v) => r.PhuongThucVao = v); y += RowH;
            AddText(gb, x, y, "Phương thức ra", 95, 130, r => r.PhuongThucRa, (r, v) => r.PhuongThucRa = v); y += RowH;
        }

        // ================= NHÓM: GHI CHÚ =================

        private void BuildGhiChuGroup(Panel parent)
        {
            var gb = NewGroup(parent, "Ghi chú", new Point(1160, 10), new Size(230, 160));
            var txt = new TextBox
            {
                Location = new Point(12, 24), Size = new Size(206, 124),
                Multiline = true, Font = SmallFont, BorderStyle = BorderStyle.FixedSingle, BackColor = ColorFieldBg
            };
            gb.Controls.Add(txt);
            _textFields.Add(new TextBinding { Control = txt, Label = "Ghi chú", Getter = r => r.GhiChu, Setter = (r, v) => r.GhiChu = v });
        }

        // ================= NHÓM: GHI CHÚ GIÁM ĐỊNH =================

        private void BuildGhiChuGiamDinhGroup(Panel parent)
        {
            var gb = NewGroup(parent, "Ghi chú giám định", new Point(1160, 180), new Size(230, 300));
            var txt = new TextBox
            {
                Location = new Point(12, 24), Size = new Size(206, 130),
                Multiline = true, Font = SmallFont, BorderStyle = BorderStyle.FixedSingle, BackColor = ColorFieldBg
            };
            gb.Controls.Add(txt);
            _textFields.Add(new TextBinding { Control = txt, Label = "Ghi chú giám định", Getter = r => r.GhiChuGiamDinh, Setter = (r, v) => r.GhiChuGiamDinh = v });

            var btnReeferInfo = new Button
            {
                Text = "Reefer Information",
                Location = new Point(12, 164), Size = new Size(206, 30),
                Font = SmallFont, FlatStyle = FlatStyle.Flat, BackColor = Color.White
            };
            btnReeferInfo.Click += (s, e) => MessageBox.Show(this,
                "Chức năng quản lý thông tin container lạnh (Reefer) sẽ được bổ sung ở bản cập nhật sau.",
                "Đang phát triển", MessageBoxButtons.OK, MessageBoxIcon.Information);

            var btnReeferPayment = new Button
            {
                Text = "Reefer Payment",
                Location = new Point(12, 200), Size = new Size(206, 30),
                Font = SmallFont, FlatStyle = FlatStyle.Flat, BackColor = Color.White
            };
            btnReeferPayment.Click += (s, e) => MessageBox.Show(this,
                "Chức năng thanh toán phí container lạnh (Reefer) sẽ được bổ sung ở bản cập nhật sau.",
                "Đang phát triển", MessageBoxButtons.OK, MessageBoxIcon.Information);

            gb.Controls.Add(btnReeferInfo);
            gb.Controls.Add(btnReeferPayment);
        }

        // ================= NHÓM: CÁC THÔNG TIN LIÊN QUAN KHÁC =================

        private void BuildKhacGroup(Panel parent)
        {
            var gb = NewGroup(parent, "Các thông tin liên quan khác", new Point(10, 490), new Size(1140, 300));
            int xA = 12, xB = 400;
            int yA = 24, yB = 24;

            // ---- Cột A ----
            var lblThoiGian = new Label { Text = "Thời gian cập nhật", Font = SmallFont, Location = new Point(xA, yA + 3), Size = new Size(105, 18) };
            var txtThoiGian = new TextBox { Location = new Point(xA + 107, yA), Size = new Size(130, 20), Font = SmallFont, BorderStyle = BorderStyle.FixedSingle, BackColor = ColorFieldBgReadOnly, ReadOnly = true };
            gb.Controls.Add(lblThoiGian); gb.Controls.Add(txtThoiGian);
            _textFields.Add(new TextBinding { Control = txtThoiGian, Label = "Thời gian cập nhật", Getter = r => r.NgayCapNhat?.ToString("dd/MM/yyyy HH:mm:ss") ?? "", Setter = (r, v) => { } });
            yA += RowH;

            var lblUser = new Label { Text = "User cập nhật", Font = SmallFont, Location = new Point(xA, yA + 3), Size = new Size(105, 18) };
            var txtUser = new TextBox { Location = new Point(xA + 107, yA), Size = new Size(130, 20), Font = SmallFont, BorderStyle = BorderStyle.FixedSingle, BackColor = ColorFieldBgReadOnly, ReadOnly = true };
            gb.Controls.Add(lblUser); gb.Controls.Add(txtUser);
            _textFields.Add(new TextBinding { Control = txtUser, Label = "User cập nhật", Getter = r => r.NguoiCapNhat, Setter = (r, v) => { } });
            yA += RowH + 4;

            AddText(gb, xA, yA, "Số Booking", 105, 150, r => r.SoBooking, (r, v) => r.SoBooking = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Số vận đơn", 105, 150, r => r.SoVanDon, (r, v) => r.SoVanDon = v); yA += RowH;
            AddText(gb, xA, yA, "Lệnh nhận", 105, 150, r => r.LenhGiaoNhan, (r, v) => r.LenhGiaoNhan = v, required: true); yA += RowH;
            AddText(gb, xA, yA, "Lệnh giao", 105, 150, r => r.LenhGiao, (r, v) => r.LenhGiao = v); yA += RowH;

            AddDate(gb, xA, yA, "Ngày lệnh", 105, 150, r => r.NgayLenh, (r, v) => r.NgayLenh = v, withTime: true);
            AddCheckInline(gb, xA + 260, yA + 3, "Đổi chiều", r => r.DoiChieu, (r, v) => r.DoiChieu = v);
            AddCheckInline(gb, xA + 340, yA + 3, "Hủy", r => r.Huy, (r, v) => r.Huy = v);
            yA += RowH;

            AddDate(gb, xA, yA, "Ngày hết hạn", 105, 150, r => r.NgayHetHan, (r, v) => r.NgayHetHan = v);
            yA += RowH;
            AddCheckInline(gb, xA, yA + 3, "Đã chỉ định cấp cho chủ hàng", r => r.DaChiDinhCap, (r, v) => r.DaChiDinhCap = v);
            yA += RowH;

            AddText(gb, xA, yA, "Chủ hàng", 105, 150, r => r.ChuHang, (r, v) => r.ChuHang = v, required: true); yA += RowH;

            // ---- Cột B ----
            AddText(gb, xB, yB, "Thanh lý HQ", 100, 150, r => r.ThanhLyHaiQuan, (r, v) => r.ThanhLyHaiQuan = v, required: true); yB += RowH;
            AddText(gb, xB, yB, "Cảng xếp", 100, 150, r => r.CangXep, (r, v) => r.CangXep = v, required: true); yB += RowH;
            AddText(gb, xB, yB, "Cảng dỡ", 100, 150, r => r.CangDo, (r, v) => r.CangDo = v, required: true); yB += RowH;
            AddText(gb, xB, yB, "Cảng đích", 100, 150, r => r.CangDich, (r, v) => r.CangDich = v); yB += RowH;
            AddText(gb, xB, yB, "POT", 100, 150, r => r.Pot, (r, v) => r.Pot = v); yB += RowH;
        }

        // ================= NHÓM: OOG =================

        private void BuildOogGroup(Panel parent)
        {
            var gb = NewGroup(parent, "OOG (Out of Gauge)", new Point(1160, 490), new Size(230, 220));
            int x = 12, y = 24;
            AddDecimal(gb, x, y, "OOG Top", 70, 110, r => r.OogTop, (r, v) => r.OogTop = v); y += RowH;
            AddDecimal(gb, x, y, "OOG Left", 70, 110, r => r.OogLeft, (r, v) => r.OogLeft = v); y += RowH;
            AddDecimal(gb, x, y, "OOG Right", 70, 110, r => r.OogRight, (r, v) => r.OogRight = v); y += RowH;
            AddDecimal(gb, x, y, "OOG Back", 70, 110, r => r.OogBack, (r, v) => r.OogBack = v); y += RowH;
            AddDecimal(gb, x, y, "OOG Front", 70, 110, r => r.OogFront, (r, v) => r.OogFront = v); y += RowH;
        }

        // ================= HELPER TẠO FIELD =================

        private TextBox MakeTextBox(Point location, Size size)
        {
            return new TextBox
            {
                Location = location,
                Size = size,
                Font = SmallFont,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = ColorFieldBg
            };
        }

        private void AddText(GroupBox gb, int x, int y, string label, int labelW, int fieldW,
            Func<ContainerRecord, string> getter, Action<ContainerRecord, string> setter,
            bool required = false, bool readOnly = false)
        {
            var lbl = new Label
            {
                Text = required ? $"{label} *" : label,
                Font = SmallFont,
                ForeColor = required ? ColorDanger : ColorTextDark,
                Location = new Point(x, y + 3),
                Size = new Size(labelW, 18)
            };
            var tb = new TextBox
            {
                Location = new Point(x + labelW + 2, y),
                Size = new Size(fieldW, 20),
                Font = SmallFont,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = readOnly ? ColorFieldBgReadOnly : ColorFieldBg,
                ReadOnly = readOnly
            };
            gb.Controls.Add(lbl);
            gb.Controls.Add(tb);
            _textFields.Add(new TextBinding { Control = tb, Label = label, Required = required, Getter = getter, Setter = setter });
        }

        private void AddDecimal(GroupBox gb, int x, int y, string label, int labelW, int fieldW,
            Func<ContainerRecord, decimal?> getter, Action<ContainerRecord, decimal?> setter, bool required = false)
        {
            var lbl = new Label
            {
                Text = required ? $"{label} *" : label,
                Font = SmallFont,
                ForeColor = required ? ColorDanger : ColorTextDark,
                Location = new Point(x, y + 3),
                Size = new Size(labelW, 18)
            };
            var tb = new TextBox
            {
                Location = new Point(x + labelW + 2, y),
                Size = new Size(fieldW, 20),
                Font = SmallFont,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = ColorFieldBg,
                TextAlign = HorizontalAlignment.Right
            };
            gb.Controls.Add(lbl);
            gb.Controls.Add(tb);
            _decimalFields.Add(new DecimalBinding { Control = tb, Label = label, Required = required, Getter = getter, Setter = setter });
        }

        private void AddDate(GroupBox gb, int x, int y, string label, int labelW, int fieldW,
            Func<ContainerRecord, DateTime?> getter, Action<ContainerRecord, DateTime?> setter,
            bool required = false, bool withTime = false)
        {
            var lbl = new Label
            {
                Text = required ? $"{label} *" : label,
                Font = SmallFont,
                ForeColor = required ? ColorDanger : ColorTextDark,
                Location = new Point(x, y + 3),
                Size = new Size(labelW, 18)
            };
            var dt = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = withTime ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy",
                Location = new Point(x + labelW + 2, y),
                Size = new Size(fieldW, 20),
                Font = SmallFont,
                ShowCheckBox = !required,
                Checked = required
            };
            gb.Controls.Add(lbl);
            gb.Controls.Add(dt);
            _dateFields.Add(new DateBinding { Control = dt, Label = label, Required = required, Getter = getter, Setter = setter });
        }

        private void AddCheckInline(GroupBox gb, int x, int y, string label,
            Func<ContainerRecord, bool> getter, Action<ContainerRecord, bool> setter)
        {
            var chk = new CheckBox { Text = label, Font = SmallFont, Location = new Point(x, y), AutoSize = true };
            gb.Controls.Add(chk);
            _boolFields.Add(new BoolBinding { Control = chk, Getter = getter, Setter = setter });
        }

        // ================= LOAD / SAVE =================

        private void LoadValues()
        {
            _txtSoContainer.Text = Result.SoContainer;
            foreach (var b in _textFields) b.Control.Text = b.Getter(Result) ?? "";
            foreach (var b in _decimalFields) b.Control.Text = b.Getter(Result)?.ToString(CultureInfo.InvariantCulture) ?? "";
            foreach (var b in _boolFields) b.Control.Checked = b.Getter(Result);
            foreach (var b in _dateFields)
            {
                var val = b.Getter(Result);
                if (val.HasValue)
                {
                    b.Control.Value = val.Value;
                    b.Control.Checked = true;
                }
                else
                {
                    b.Control.Checked = false;
                }
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            _lblError.Text = "";

            if (string.IsNullOrWhiteSpace(_txtSoContainer.Text))
            {
                ShowFieldError(_txtSoContainer, "Vui lòng nhập \"Số Container\" (bắt buộc).");
                return;
            }

            foreach (var b in _textFields)
            {
                if (b.Required && string.IsNullOrWhiteSpace(b.Control.Text))
                {
                    ShowFieldError(b.Control, $"Vui lòng nhập \"{b.Label}\" (bắt buộc).");
                    return;
                }
            }

            foreach (var b in _decimalFields)
            {
                if (b.Required && string.IsNullOrWhiteSpace(b.Control.Text))
                {
                    ShowFieldError(b.Control, $"Vui lòng nhập \"{b.Label}\" (bắt buộc).");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(b.Control.Text) && !TryParseDecimal(b.Control.Text, out _))
                {
                    ShowFieldError(b.Control, $"\"{b.Label}\" phải là một số hợp lệ (ví dụ: 2200 hoặc 2200.5).");
                    return;
                }
            }

            foreach (var b in _dateFields)
            {
                if (b.Required && !b.Control.Checked)
                {
                    ShowFieldError(b.Control, $"Vui lòng chọn \"{b.Label}\" (bắt buộc).");
                    return;
                }
            }

            // Ghi dữ liệu vào Result
            Result.SoContainer = _txtSoContainer.Text.Trim();
            foreach (var b in _textFields) b.Setter(Result, b.Control.Text.Trim());
            foreach (var b in _decimalFields)
            {
                if (string.IsNullOrWhiteSpace(b.Control.Text))
                {
                    b.Setter(Result, null);
                }
                else
                {
                    TryParseDecimal(b.Control.Text, out var v);
                    b.Setter(Result, v);
                }
            }
            foreach (var b in _boolFields) b.Setter(Result, b.Control.Checked);
            foreach (var b in _dateFields) b.Setter(Result, b.Control.Checked ? b.Control.Value : (DateTime?)null);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowFieldError(Control control, string message)
        {
            _lblError.Text = message;
            _contentPanel.ScrollControlIntoView(control);
            control.Focus();
            if (control is TextBoxBase tb) tb.SelectAll();
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            text = text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                value = 0;
                return false;
            }
            return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out value)
                || decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out value);
        }
    }
}
