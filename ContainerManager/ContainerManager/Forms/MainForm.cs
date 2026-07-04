using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ContainerManager.Controls;
using ContainerManager.Models;
using ContainerManager.Services;

namespace ContainerManager.Forms
{
    public class MainForm : Form
    {
        // ---- Bảng màu hiện đại (design tokens) ----
        private static readonly Color ColorBg = Color.FromArgb(241, 245, 249);       // slate-100
        private static readonly Color ColorHeader = Color.FromArgb(30, 27, 75);      // indigo-950
        private static readonly Color ColorAccent = Color.FromArgb(79, 70, 229);     // indigo-600
        private static readonly Color ColorAccentHover = Color.FromArgb(67, 56, 202);// indigo-700
        private static readonly Color ColorAccentLight = Color.FromArgb(238, 242, 255); // indigo-50
        private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);     // red-600
        private static readonly Color ColorTextDark = Color.FromArgb(30, 41, 59);    // slate-800
        private static readonly Color ColorTextMuted = Color.FromArgb(100, 116, 139);// slate-500
        private static readonly Color ColorBorder = Color.FromArgb(226, 232, 240);   // slate-200
        private static readonly Color ColorRowAlt = Color.FromArgb(248, 250, 252);   // slate-50

        // ---- Định nghĩa toàn bộ cột hiển thị trong bảng (tên cột, tiêu đề, thuộc tính dữ liệu,
        //      khóa dùng để sắp xếp, độ rộng khởi tạo, có cho sắp xếp hay không) ----
        private static readonly (string Name, string Header, string DataProperty, string SortKey, int Width, bool Sortable)[] ColumnDefs = new[]
        {
            ("Stt",             "STT",              "SttDisplay",             "",                       55,  false),
            ("SoContainer",     "CONTAINER",         "SoContainer",            "SoContainer",            120, true),
            ("TrangThai",       "TRẠNG THÁI",        "TrangThai",              "TrangThai",              110, true),
            ("ThanhLyHaiQuan",  "THANH LÝ HQ",        "ThanhLyHaiQuan",         "ThanhLyHaiQuan",         110, true),
            ("SoToKhai",        "SỐ TỜ KHAI",        "SoToKhai",               "SoToKhai",               120, true),
            ("SoTkVcdl",        "TK VCĐL",           "SoTkVcdl",               "SoTkVcdl",               110, true),
            ("KichThuocNoiBo",  "KT NỘI BỘ",          "KichThuocNoiBo",         "KichThuocNoiBo",         100, true),
            ("KichThuocIso",    "KT ISO",            "KichThuocIso",           "KichThuocIso",           90,  true),
            ("Fe",              "F/E",               "Fe",                     "Fe",                     60,  true),
            ("CntrClass",       "CNTR CLASS",        "CntrClass",              "CntrClass",              100, true),
            ("MaSaLan",         "MÃ SÀ LAN",          "MaSaLan",                "MaSaLan",                100, true),
            ("NamSaLan",        "NĂM SÀ LAN",         "NamSaLan",               "NamSaLan",               100, true),
            ("ChuyenSaLan",     "CHUYẾN SÀ LAN",     "ChuyenSaLan",            "ChuyenSaLan",            120, true),
            ("MaTau",           "MÃ TÀU",            "MaTau",                  "MaTau",                  90,  true),
            ("Nam",             "NĂM",               "Nam",                    "Nam",                    70,  true),
            ("Chuyen",          "CHUYẾN",            "Chuyen",                 "Chuyen",                 90,  true),
            ("PhuongAnVao",     "PHƯƠNG ÁN VÀO",     "PhuongAnVao",            "PhuongAnVao",            130, true),
            ("PhuongAnRa",      "PHƯƠNG ÁN RA",      "PhuongAnRa",             "PhuongAnRa",             130, true),
            ("PhuongThucVao",   "PHƯƠNG THỨC VÀO",   "PhuongThucVao",          "PhuongThucVao",          140, true),
            ("PhuongThucRa",    "PHƯƠNG THỨC RA",    "PhuongThucRa",           "PhuongThucRa",           140, true),
            ("SoSeal",          "SỐ SEAL",           "SoSeal",                 "SoSeal",                 100, true),
            ("SoSeal1",         "SEAL 1",            "SoSeal1",                "SoSeal1",                90,  true),
            ("SoSeal2",         "SEAL 2",            "SoSeal2",                "SoSeal2",                90,  true),
            ("MaHangTau",       "MÃ HÃNG TÀU",       "MaHangTau",              "MaHangTau",              120, true),
            ("CangXep",         "CẢNG XẾP",          "CangXep",                "CangXep",                110, true),
            ("CangDo",          "CẢNG DỠ",           "CangDo",                 "CangDo",                 110, true),
            ("CangDich",        "CẢNG ĐÍCH",         "CangDich",               "CangDich",               110, true),
            ("NgayVaoBai",      "NGÀY VÀO BÃI",      "NgayVaoBaiDisplay",      "NgayVaoBai",             120, true),
            ("NgayRaBai",       "NGÀY RA BÃI",       "NgayRaBaiDisplay",       "NgayRaBai",              120, true),
            ("SoBooking",       "SỐ BOOKING",        "SoBooking",              "SoBooking",              120, true),
            ("SoVanDon",        "SỐ VẬN ĐƠN",        "SoVanDon",               "SoVanDon",               120, true),
            ("LenhGiaoNhan",    "LỆNH GIAO NHẬN",    "LenhGiaoNhan",           "LenhGiaoNhan",           130, true),
            ("TrongLuongVo",    "TRỌNG LƯỢNG VỎ",    "TrongLuongVoDisplay",    "TrongLuongVo",           125, true),
            ("TrongLuongHang",  "TRỌNG LƯỢNG HÀNG",  "TrongLuongHangDisplay",  "TrongLuongHang",         135, true),
            ("LoaiHang",        "LOẠI HÀNG",         "LoaiHang",               "LoaiHang",               110, true),
            ("ChuHang",         "CHỦ HÀNG",          "ChuHang",                "ChuHang",                130, true),
            ("HangHoa",         "HÀNG HÓA",          "HangHoa",                "HangHoa",                130, true),
            ("HangNoiNgoai",    "NỘI/NGOẠI",         "HangNoiNgoai",           "HangNoiNgoai",           100, true),
            ("GhiChu",          "GHI CHÚ",           "GhiChu",                 "GhiChu",                 160, true),
            ("NguoiCapNhat",    "CẬP NHẬT CUỐI",     "NguoiCapNhat",           "",                       140, false),
        };

        private static readonly Dictionary<string, (string Header, string SortKey)> ColumnMeta =
            ColumnDefs.ToDictionary(d => d.Name, d => (d.Header, d.SortKey));

        private static readonly Dictionary<string, Func<ContainerRecord, IComparable>> SortSelectors = new()
        {
            ["SoContainer"] = r => r.SoContainer,
            ["TrangThai"] = r => r.TrangThai,
            ["ThanhLyHaiQuan"] = r => r.ThanhLyHaiQuan,
            ["SoToKhai"] = r => r.SoToKhai,
            ["SoTkVcdl"] = r => r.SoTkVcdl,
            ["KichThuocNoiBo"] = r => r.KichThuocNoiBo,
            ["KichThuocIso"] = r => r.KichThuocIso,
            ["Fe"] = r => r.Fe,
            ["CntrClass"] = r => r.CntrClass,
            ["MaSaLan"] = r => r.MaSaLan,
            ["NamSaLan"] = r => r.NamSaLan,
            ["ChuyenSaLan"] = r => r.ChuyenSaLan,
            ["MaTau"] = r => r.MaTau,
            ["Nam"] = r => r.Nam,
            ["Chuyen"] = r => r.Chuyen,
            ["PhuongAnVao"] = r => r.PhuongAnVao,
            ["PhuongAnRa"] = r => r.PhuongAnRa,
            ["PhuongThucVao"] = r => r.PhuongThucVao,
            ["PhuongThucRa"] = r => r.PhuongThucRa,
            ["SoSeal"] = r => r.SoSeal,
            ["SoSeal1"] = r => r.SoSeal1,
            ["SoSeal2"] = r => r.SoSeal2,
            ["MaHangTau"] = r => r.MaHangTau,
            ["CangXep"] = r => r.CangXep,
            ["CangDo"] = r => r.CangDo,
            ["CangDich"] = r => r.CangDich,
            ["NgayVaoBai"] = r => r.NgayVaoBai ?? DateTime.MinValue,
            ["NgayRaBai"] = r => r.NgayRaBai ?? DateTime.MinValue,
            ["SoBooking"] = r => r.SoBooking,
            ["SoVanDon"] = r => r.SoVanDon,
            ["LenhGiaoNhan"] = r => r.LenhGiaoNhan,
            ["TrongLuongVo"] = r => r.TrongLuongVo ?? 0,
            ["TrongLuongHang"] = r => r.TrongLuongHang ?? 0,
            ["LoaiHang"] = r => r.LoaiHang,
            ["ChuHang"] = r => r.ChuHang,
            ["HangHoa"] = r => r.HangHoa,
            ["HangNoiNgoai"] = r => r.HangNoiNgoai,
            ["GhiChu"] = r => r.GhiChu,
        };

        private SupabaseService? _service;
        private readonly BindingSource _bindingSource = new();
        private List<ContainerRecord> _allRecords = new();

        private readonly TextBox _txtSearch = new();
        private readonly ScrollableDataGridView _grid = new();
        private readonly Label _lblCount = new();
        private readonly Label _lblStatus = new();
        private readonly Label _lblStatusDot = new();
        private readonly RoundedButton _btnAdd = new();
        private readonly RoundedButton _btnEdit = new();
        private readonly RoundedButton _btnDelete = new();
        private readonly RoundedButton _btnRefresh = new();

        private string _sortColumn = "SoContainer";
        private bool _sortAscending = true;
        private bool _isBusy = false;
        private bool _hasAutoFittedColumns = false;

        public MainForm()
        {
            BuildUi();
            Load += async (s, e) => await InitializeAsync();
        }

        private async System.Threading.Tasks.Task InitializeAsync()
        {
            try
            {
                _service = new SupabaseService();
                SetStatus(true, $"Đã kết nối - {AppConfig.SupabaseUrl}");
                await LoadDataAsync();
            }
            catch (InvalidOperationException ex)
            {
                SetStatus(false, "Chưa cấu hình Supabase");
                MessageBox.Show(this, ex.Message, "Thiếu cấu hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BuildUi()
        {
            Text = "Sổ theo dõi Container & Tờ khai";
            Size = new Size(1280, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            MinimumSize = new Size(820, 480);
            BackColor = ColorBg;

            // ================= HEADER =================
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = ColorHeader,
                Padding = new Padding(24, 0, 24, 0)
            };

            var lblTitle = new Label
            {
                Text = "📦  Sổ theo dõi Container & Tờ khai",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false, // AutoSize đôi khi tính thiếu chiều cao cho dấu tiếng Việt, gây hụt nét bên dưới
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(24, 10),
                Size = new Size(700, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            var lblSubtitle = new Label
            {
                Text = "Dữ liệu đồng bộ trên cloud - nhiều người dùng chung",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(165, 180, 252),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(26, 48),
                Size = new Size(600, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblTitle);

            // ================= TOOLBAR =================
            var toolbarOuter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.White
            };
            var toolbarBottomBorder = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = ColorBorder };
            toolbarOuter.Controls.Add(toolbarBottomBorder);

            var toolbarFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(24, 14, 0, 0)
            };

            var searchWrap = new RoundedPanel
            {
                Size = new Size(300, 40),
                Margin = new Padding(0, 0, 12, 0),
                CornerRadius = 20,
                BorderColor = ColorBorder
            };
            var lblSearchIcon = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI Emoji", 10f),
                Location = new Point(12, 10),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            _txtSearch.BorderStyle = BorderStyle.None;
            _txtSearch.Location = new Point(38, 11);
            _txtSearch.Size = new Size(250, 20);
            _txtSearch.Font = new Font("Segoe UI", 10f);
            _txtSearch.PlaceholderText = "Tìm container, seal, tờ khai, booking...";
            _txtSearch.TextChanged += async (s, e) => await LoadDataAsync();
            searchWrap.Controls.Add(lblSearchIcon);
            searchWrap.Controls.Add(_txtSearch);

            _btnAdd.Text = "+  Thêm dòng mới";
            _btnAdd.UseMnemonic = false;
            _btnAdd.Size = new Size(160, 40);
            _btnAdd.Margin = new Padding(0, 0, 8, 0);
            _btnAdd.NormalBackColor = ColorAccent;
            _btnAdd.HoverBackColor = ColorAccentHover;
            _btnAdd.BackColor = ColorAccent;
            _btnAdd.Click += async (s, e) => await AddRecordAsync();

            _btnEdit.Text = "Sửa";
            _btnEdit.UseMnemonic = false;
            _btnEdit.Size = new Size(85, 40);
            _btnEdit.Margin = new Padding(0, 0, 8, 0);
            _btnEdit.NormalBackColor = Color.White;
            _btnEdit.HoverBackColor = ColorAccentLight;
            _btnEdit.BackColor = Color.White;
            _btnEdit.NormalTextColor = ColorTextDark;
            _btnEdit.ForeColor = ColorTextDark;
            _btnEdit.FlatAppearance.BorderSize = 1;
            _btnEdit.FlatAppearance.BorderColor = ColorBorder;
            _btnEdit.Click += async (s, e) => await EditSelectedRecordAsync();

            _btnDelete.Text = "Xóa";
            _btnDelete.UseMnemonic = false;
            _btnDelete.Size = new Size(85, 40);
            _btnDelete.Margin = new Padding(0, 0, 8, 0);
            _btnDelete.NormalBackColor = Color.White;
            _btnDelete.HoverBackColor = Color.FromArgb(254, 226, 226);
            _btnDelete.BackColor = Color.White;
            _btnDelete.NormalTextColor = ColorDanger;
            _btnDelete.ForeColor = ColorDanger;
            _btnDelete.FlatAppearance.BorderSize = 1;
            _btnDelete.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            _btnDelete.Click += async (s, e) => await DeleteSelectedRecordAsync();

            _btnRefresh.Text = "Làm mới";
            _btnRefresh.UseMnemonic = false;
            _btnRefresh.Size = new Size(105, 40);
            _btnRefresh.NormalBackColor = Color.White;
            _btnRefresh.HoverBackColor = ColorAccentLight;
            _btnRefresh.BackColor = Color.White;
            _btnRefresh.NormalTextColor = ColorTextDark;
            _btnRefresh.ForeColor = ColorTextDark;
            _btnRefresh.FlatAppearance.BorderSize = 1;
            _btnRefresh.FlatAppearance.BorderColor = ColorBorder;
            _btnRefresh.Click += async (s, e) => await LoadDataAsync();

            toolbarFlow.Controls.Add(searchWrap);
            toolbarFlow.Controls.Add(_btnAdd);
            toolbarFlow.Controls.Add(_btnEdit);
            toolbarFlow.Controls.Add(_btnDelete);
            toolbarFlow.Controls.Add(_btnRefresh);

            _lblCount.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _lblCount.ForeColor = ColorTextMuted;
            _lblCount.AutoSize = true;
            _lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _lblCount.Location = new Point(toolbarOuter.Width - 120, 26);
            _lblCount.Text = "0 DÒNG";

            toolbarOuter.Controls.Add(_lblCount);
            toolbarOuter.Controls.Add(toolbarFlow);

            // ================= GRID =================
            var gridWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 14, 16, 14),
                BackColor = ColorBg
            };

            _grid.Dock = DockStyle.Fill;
            _grid.AutoGenerateColumns = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.ReadOnly = true;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.RowHeadersVisible = false;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.Single; // kẻ lưới kiểu Excel
            _grid.GridColor = Color.FromArgb(203, 213, 225);
            _grid.EnableHeadersVisualStyles = false;
            _grid.Font = new Font("Segoe UI", 9.3f);
            _grid.ScrollBars = ScrollBars.Both;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 255);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 48, 163);
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.7f, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = 38;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            _grid.RowTemplate.Height = 34;
            _grid.DefaultCellStyle.BackColor = Color.White;
            _grid.DefaultCellStyle.ForeColor = ColorTextDark;
            _grid.DefaultCellStyle.SelectionBackColor = ColorAccentLight;
            _grid.DefaultCellStyle.SelectionForeColor = ColorTextDark;
            _grid.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            _grid.AlternatingRowsDefaultCellStyle.BackColor = ColorRowAlt;
            _grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColorAccentLight;
            _grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColorTextDark;

            _grid.CellDoubleClick += async (s, e) => await EditSelectedRecordAsync();
            _grid.ColumnHeaderMouseClick += async (s, e) => await Grid_ColumnHeaderMouseClickAsync(e);

            foreach (var def in ColumnDefs)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = def.Name,
                    HeaderText = def.Header,
                    DataPropertyName = def.DataProperty,
                    Width = def.Width,
                    MinimumWidth = 45,
                    Resizable = def.Name == "Stt" ? DataGridViewTriState.False : DataGridViewTriState.True,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    SortMode = def.Sortable ? DataGridViewColumnSortMode.Programmatic : DataGridViewColumnSortMode.NotSortable
                };
                _grid.Columns.Add(col);
            }
            _grid.Columns["NguoiCapNhat"]!.DefaultCellStyle.ForeColor = ColorTextMuted;

            _grid.DataSource = _bindingSource;
            gridWrap.Controls.Add(_grid);
            UpdateColumnHeaderArrows();

            // ================= STATUS BAR =================
            var statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Color.White
            };
            var statusTopBorder = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = ColorBorder };
            statusPanel.Controls.Add(statusTopBorder);

            _lblStatusDot.Text = "●";
            _lblStatusDot.ForeColor = Color.FromArgb(148, 163, 184);
            _lblStatusDot.Location = new Point(20, 7);
            _lblStatusDot.AutoSize = true;

            _lblStatus.Location = new Point(36, 8);
            _lblStatus.AutoSize = true;
            _lblStatus.UseMnemonic = false;
            _lblStatus.Font = new Font("Segoe UI", 8.7f);
            _lblStatus.ForeColor = ColorTextMuted;
            _lblStatus.Text = "Đang kết nối...";

            statusPanel.Controls.Add(_lblStatusDot);
            statusPanel.Controls.Add(_lblStatus);

            // ================= GHÉP LAYOUT =================
            Controls.Add(gridWrap);
            Controls.Add(statusPanel);
            Controls.Add(toolbarOuter);
            Controls.Add(headerPanel);

            Resize += (s, e) => _lblCount.Location = new Point(Width - _lblCount.Width - 40, 26);
        }

        private void AutoFitColumnsOnce()
        {
            if (_hasAutoFittedColumns) return;
            _hasAutoFittedColumns = true;

            _grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }
        }

        private void SetStatus(bool ok, string text)
        {
            _lblStatusDot.ForeColor = ok ? Color.FromArgb(34, 197, 94) : Color.FromArgb(220, 38, 38);
            _lblStatus.Text = text;
        }

        private async System.Threading.Tasks.Task Grid_ColumnHeaderMouseClickAsync(DataGridViewCellMouseEventArgs e)
        {
            var column = _grid.Columns[e.ColumnIndex];
            if (!ColumnMeta.TryGetValue(column.Name, out var meta) || string.IsNullOrEmpty(meta.SortKey))
                return;

            if (_sortColumn == meta.SortKey)
                _sortAscending = !_sortAscending;
            else
            {
                _sortColumn = meta.SortKey;
                _sortAscending = true;
            }

            UpdateColumnHeaderArrows();
            ApplyLocalSort();
        }

        private void UpdateColumnHeaderArrows()
        {
            foreach (DataGridViewColumn col in _grid.Columns)
            {
                if (!ColumnMeta.TryGetValue(col.Name, out var meta) || string.IsNullOrEmpty(meta.SortKey))
                    continue;

                col.HeaderText = meta.SortKey == _sortColumn
                    ? $"{meta.Header} {(_sortAscending ? "▲" : "▼")}"
                    : meta.Header;
            }
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            _btnAdd.Enabled = !busy;
            _btnEdit.Enabled = !busy;
            _btnDelete.Enabled = !busy;
            _btnRefresh.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            if (_service == null || _isBusy) return;

            SetBusy(true);
            try
            {
                _allRecords = await _service.GetAllAsync(_txtSearch.Text);
                ApplyLocalSort();
                AutoFitColumnsOnce();
                SetStatus(true, $"Đã kết nối - {AppConfig.SupabaseUrl} - cập nhật lúc {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex)
            {
                SetStatus(false, "Mất kết nối");
                MessageBox.Show(this, ex.Message, "Lỗi tải dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ApplyLocalSort()
        {
            IEnumerable<ContainerRecord> query = _allRecords;

            if (SortSelectors.TryGetValue(_sortColumn, out var selector))
            {
                query = _sortAscending ? query.OrderBy(selector) : query.OrderByDescending(selector);
            }

            var list = query.ToList();
            var displayList = list.Select((r, idx) => new RecordRow(r, idx + 1)).ToList();

            _bindingSource.DataSource = displayList;
            _lblCount.Text = $"{list.Count} DÒNG";
        }

        private ContainerRecord? GetSelectedRecord()
        {
            if (_grid.CurrentRow?.DataBoundItem is RecordRow row)
                return row.Source;
            return null;
        }

        private async System.Threading.Tasks.Task AddRecordAsync()
        {
            if (_service == null) return;

            using var form = new RecordEditForm(null);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SetBusy(true);
                try
                {
                    await _service.InsertAsync(form.Result);
                    await LoadDataAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Lỗi thêm dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetBusy(false);
                }
            }
        }

        private async System.Threading.Tasks.Task EditSelectedRecordAsync()
        {
            if (_service == null) return;

            var selected = GetSelectedRecord();
            if (selected == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một dòng để sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new RecordEditForm(selected);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SetBusy(true);
                try
                {
                    await _service.UpdateAsync(form.Result);
                    await LoadDataAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Lỗi cập nhật dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetBusy(false);
                }
            }
        }

        private async System.Threading.Tasks.Task DeleteSelectedRecordAsync()
        {
            if (_service == null) return;

            var selected = GetSelectedRecord();
            if (selected == null || selected.Id == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một dòng để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(this,
                $"Xóa dòng \"{selected.SoContainer}\"? Hành động này không thể hoàn tác và sẽ ảnh hưởng tới mọi người đang dùng chung dữ liệu.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                SetBusy(true);
                try
                {
                    await _service.DeleteAsync(selected.Id.Value);
                    await LoadDataAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Lỗi xóa dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetBusy(false);
                }
            }
        }

        private class RecordRow
        {
            public ContainerRecord Source { get; }
            public int SttDisplay { get; }

            public string SoContainer => Source.SoContainer;
            public string TrangThai => Source.TrangThai;
            public string ThanhLyHaiQuan => Source.ThanhLyHaiQuan;
            public string SoToKhai => Source.SoToKhai;
            public string SoTkVcdl => Source.SoTkVcdl;
            public string KichThuocNoiBo => Source.KichThuocNoiBo;
            public string KichThuocIso => Source.KichThuocIso;
            public string Fe => Source.Fe;
            public string CntrClass => Source.CntrClass;
            public string MaSaLan => Source.MaSaLan;
            public string NamSaLan => Source.NamSaLan;
            public string ChuyenSaLan => Source.ChuyenSaLan;
            public string MaTau => Source.MaTau;
            public string Nam => Source.Nam;
            public string Chuyen => Source.Chuyen;
            public string PhuongAnVao => Source.PhuongAnVao;
            public string PhuongAnRa => Source.PhuongAnRa;
            public string PhuongThucVao => Source.PhuongThucVao;
            public string PhuongThucRa => Source.PhuongThucRa;
            public string SoSeal => Source.SoSeal;
            public string SoSeal1 => Source.SoSeal1;
            public string SoSeal2 => Source.SoSeal2;
            public string MaHangTau => Source.MaHangTau;
            public string CangXep => Source.CangXep;
            public string CangDo => Source.CangDo;
            public string CangDich => Source.CangDich;
            public string NgayVaoBaiDisplay => Source.NgayVaoBai?.ToString("dd/MM/yyyy") ?? "";
            public string NgayRaBaiDisplay => Source.NgayRaBai?.ToString("dd/MM/yyyy") ?? "";
            public string SoBooking => Source.SoBooking;
            public string SoVanDon => Source.SoVanDon;
            public string LenhGiaoNhan => Source.LenhGiaoNhan;
            public string TrongLuongVoDisplay => Source.TrongLuongVo?.ToString("#,##0.##", CultureInfo.InvariantCulture) ?? "";
            public string TrongLuongHangDisplay => Source.TrongLuongHang?.ToString("#,##0.##", CultureInfo.InvariantCulture) ?? "";
            public string LoaiHang => Source.LoaiHang;
            public string ChuHang => Source.ChuHang;
            public string HangHoa => Source.HangHoa;
            public string HangNoiNgoai => Source.HangNoiNgoai;
            public string GhiChu => Source.GhiChu;
            public string NguoiCapNhat => Source.NguoiCapNhat;

            public RecordRow(ContainerRecord source, int stt)
            {
                Source = source;
                SttDisplay = stt;
            }
        }
    }
}
