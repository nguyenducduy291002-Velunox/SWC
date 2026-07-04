using System;
using System.Text.Json.Serialization;

namespace ContainerManager.Models
{
    /// <summary>
    /// Đại diện cho một dòng dữ liệu container trong sổ theo dõi.
    /// Tên thuộc tính JSON khớp với tên cột trong bảng Supabase (container_records).
    /// </summary>
    public class ContainerRecord
    {
        [JsonPropertyName("id")]
        public long? Id { get; set; }

        // ---- Thông tin cơ bản ----
        [JsonPropertyName("so_container")]
        public string SoContainer { get; set; } = string.Empty;

        [JsonPropertyName("so_to_khai")]
        public string SoToKhai { get; set; } = string.Empty;

        [JsonPropertyName("so_tk_vcdl")]
        public string SoTkVcdl { get; set; } = string.Empty;

        [JsonPropertyName("trang_thai")]
        public string TrangThai { get; set; } = string.Empty;

        [JsonPropertyName("thanh_ly_hai_quan")]
        public string ThanhLyHaiQuan { get; set; } = string.Empty;

        [JsonPropertyName("kich_thuoc_noi_bo")]
        public string KichThuocNoiBo { get; set; } = string.Empty;

        [JsonPropertyName("kich_thuoc_iso")]
        public string KichThuocIso { get; set; } = string.Empty;

        [JsonPropertyName("fe")]
        public string Fe { get; set; } = string.Empty;

        [JsonPropertyName("cntr_class")]
        public string CntrClass { get; set; } = string.Empty;

        // ---- Sà lan ----
        [JsonPropertyName("ma_sa_lan")]
        public string MaSaLan { get; set; } = string.Empty;

        [JsonPropertyName("nam_sa_lan")]
        public string NamSaLan { get; set; } = string.Empty;

        [JsonPropertyName("chuyen_sa_lan")]
        public string ChuyenSaLan { get; set; } = string.Empty;

        // ---- Tàu ----
        [JsonPropertyName("ma_tau")]
        public string MaTau { get; set; } = string.Empty;

        [JsonPropertyName("nam")]
        public string Nam { get; set; } = string.Empty;

        [JsonPropertyName("chuyen")]
        public string Chuyen { get; set; } = string.Empty;

        // ---- Phương án / phương thức ----
        [JsonPropertyName("phuong_an_vao")]
        public string PhuongAnVao { get; set; } = string.Empty;

        [JsonPropertyName("phuong_an_ra")]
        public string PhuongAnRa { get; set; } = string.Empty;

        [JsonPropertyName("phuong_thuc_vao")]
        public string PhuongThucVao { get; set; } = string.Empty;

        [JsonPropertyName("phuong_thuc_ra")]
        public string PhuongThucRa { get; set; } = string.Empty;

        // ---- Seal & hãng tàu ----
        [JsonPropertyName("so_seal")]
        public string SoSeal { get; set; } = string.Empty;

        [JsonPropertyName("so_seal_1")]
        public string SoSeal1 { get; set; } = string.Empty;

        [JsonPropertyName("so_seal_2")]
        public string SoSeal2 { get; set; } = string.Empty;

        [JsonPropertyName("ma_hang_tau")]
        public string MaHangTau { get; set; } = string.Empty;

        // ---- Cảng ----
        [JsonPropertyName("cang_xep")]
        public string CangXep { get; set; } = string.Empty;

        [JsonPropertyName("cang_do")]
        public string CangDo { get; set; } = string.Empty;

        [JsonPropertyName("cang_dich")]
        public string CangDich { get; set; } = string.Empty;

        // ---- Ngày vào/ra bãi ----
        [JsonPropertyName("ngay_vao_bai")]
        public DateTime? NgayVaoBai { get; set; }

        [JsonPropertyName("ngay_ra_bai")]
        public DateTime? NgayRaBai { get; set; }

        // ---- Trọng lượng & hàng hóa ----
        [JsonPropertyName("trong_luong_vo")]
        public decimal? TrongLuongVo { get; set; }

        [JsonPropertyName("trong_luong_hang")]
        public decimal? TrongLuongHang { get; set; }

        [JsonPropertyName("loai_hang")]
        public string LoaiHang { get; set; } = string.Empty;

        [JsonPropertyName("chu_hang")]
        public string ChuHang { get; set; } = string.Empty;

        [JsonPropertyName("so_booking")]
        public string SoBooking { get; set; } = string.Empty;

        [JsonPropertyName("so_van_don")]
        public string SoVanDon { get; set; } = string.Empty;

        [JsonPropertyName("hang_hoa")]
        public string HangHoa { get; set; } = string.Empty;

        [JsonPropertyName("lenh_giao_nhan")]
        public string LenhGiaoNhan { get; set; } = string.Empty;

        [JsonPropertyName("hang_noi_ngoai")]
        public string HangNoiNgoai { get; set; } = string.Empty;

        // ---- Khác ----
        [JsonPropertyName("ghi_chu")]
        public string GhiChu { get; set; } = string.Empty;

        [JsonPropertyName("ngay_tao")]
        public DateTime NgayTao { get; set; } = DateTime.Today;

        [JsonPropertyName("nguoi_cap_nhat")]
        public string NguoiCapNhat { get; set; } = string.Empty;

        [JsonPropertyName("ngay_cap_nhat")]
        public DateTime? NgayCapNhat { get; set; }

        // ================= BỔ SUNG THEO MẪU PHẦN MỀM THAM KHẢO =================

        // ---- Nhiệt độ (container lạnh) ----
        [JsonPropertyName("nhiet_do_cai_dat")]
        public string NhietDoCaiDat { get; set; } = string.Empty;

        [JsonPropertyName("nhiet_do_cam")]
        public string NhietDoCam { get; set; } = string.Empty;

        // ---- Vị trí bãi ----
        [JsonPropertyName("vi_tri_bai")]
        public string ViTriBai { get; set; } = string.Empty;

        [JsonPropertyName("vi_tri_ke_hoach_bai")]
        public string ViTriKeHoachBai { get; set; } = string.Empty;

        // ---- Tờ khai nhập/xuất ----
        [JsonPropertyName("tk_hang_nhap")]
        public string TkHangNhap { get; set; } = string.Empty;

        [JsonPropertyName("tk_hang_xuat")]
        public string TkHangXuat { get; set; } = string.Empty;

        // ---- Hàng nguy hiểm / thông gió / sản xuất ----
        [JsonPropertyName("unno")]
        public string Unno { get; set; } = string.Empty;

        [JsonPropertyName("hazmat_class")]
        public string HazmatClass { get; set; } = string.Empty;

        [JsonPropertyName("ventilation")]
        public string Ventilation { get; set; } = string.Empty;

        [JsonPropertyName("ventilation_unit")]
        public string VentilationUnit { get; set; } = string.Empty;

        [JsonPropertyName("lot_order")]
        public string LotOrder { get; set; } = string.Empty;

        [JsonPropertyName("manufacturing")]
        public string Manufacturing { get; set; } = string.Empty;

        [JsonPropertyName("phan_loai_may_lanh")]
        public string PhanLoaiMayLanh { get; set; } = string.Empty;

        [JsonPropertyName("tinh_trang")]
        public string TinhTrang { get; set; } = string.Empty;

        [JsonPropertyName("container_status")]
        public string ContainerStatus { get; set; } = string.Empty;

        // ---- Tàu ----
        [JsonPropertyName("ten_tau")]
        public string TenTau { get; set; } = string.Empty;

        [JsonPropertyName("chuyen_nx")]
        public string ChuyenNx { get; set; } = string.Empty;

        [JsonPropertyName("vi_tri_tren_tau")]
        public string ViTriTrenTau { get; set; } = string.Empty;

        [JsonPropertyName("etb")]
        public DateTime? Etb { get; set; }

        [JsonPropertyName("etd")]
        public DateTime? Etd { get; set; }

        [JsonPropertyName("atw")]
        public DateTime? Atw { get; set; }

        [JsonPropertyName("atc")]
        public DateTime? Atc { get; set; }

        // ---- Phương tiện vận chuyển ----
        [JsonPropertyName("phuong_tien_nhan")]
        public string PhuongTienNhan { get; set; } = string.Empty;

        [JsonPropertyName("phuong_tien_giao")]
        public string PhuongTienGiao { get; set; } = string.Empty;

        [JsonPropertyName("so_pt_van_chuyen")]
        public string SoPtVanChuyen { get; set; } = string.Empty;

        [JsonPropertyName("so_romooc")]
        public string SoRomooc { get; set; } = string.Empty;

        [JsonPropertyName("pt_giao_nhan")]
        public string PtGiaoNhan { get; set; } = string.Empty;

        // ---- Ghi chú giám định / lệnh giao / dịch vụ ----
        [JsonPropertyName("ghi_chu_giam_dinh")]
        public string GhiChuGiamDinh { get; set; } = string.Empty;

        [JsonPropertyName("lenh_giao")]
        public string LenhGiao { get; set; } = string.Empty;

        [JsonPropertyName("pot")]
        public string Pot { get; set; } = string.Empty;

        [JsonPropertyName("dich_vu")]
        public string DichVu { get; set; } = string.Empty;

        // ---- Trọng lượng / đo đạc ----
        [JsonPropertyName("gw")]
        public decimal? Gw { get; set; }

        [JsonPropertyName("max_gross")]
        public decimal? MaxGross { get; set; }

        [JsonPropertyName("do_am")]
        public decimal? DoAm { get; set; }

        // ---- OOG (Out of Gauge) ----
        [JsonPropertyName("oog_top")]
        public decimal? OogTop { get; set; }

        [JsonPropertyName("oog_left")]
        public decimal? OogLeft { get; set; }

        [JsonPropertyName("oog_right")]
        public decimal? OogRight { get; set; }

        [JsonPropertyName("oog_back")]
        public decimal? OogBack { get; set; }

        [JsonPropertyName("oog_front")]
        public decimal? OogFront { get; set; }

        // ---- Cờ đánh dấu ----
        [JsonPropertyName("vgm_verified")]
        public bool VgmVerified { get; set; }

        [JsonPropertyName("doi_chieu")]
        public bool DoiChieu { get; set; }

        [JsonPropertyName("huy")]
        public bool Huy { get; set; }

        [JsonPropertyName("da_chi_dinh_cap")]
        public bool DaChiDinhCap { get; set; }

        // ---- Ngày lệnh / hết hạn ----
        [JsonPropertyName("ngay_lenh")]
        public DateTime? NgayLenh { get; set; }

        [JsonPropertyName("ngay_het_han")]
        public DateTime? NgayHetHan { get; set; }
    }
}
