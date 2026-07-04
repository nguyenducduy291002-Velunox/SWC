using System.Windows.Forms;

namespace ContainerManager.Controls
{
    /// <summary>
    /// DataGridView có hỗ trợ cuộn ngang (trái/phải) bằng thao tác vuốt 2 ngón trên touchpad laptop.
    /// Windows gửi thông điệp WM_MOUSEHWHEEL riêng cho thao tác này, WinForms mặc định không xử lý
    /// nên phải bắt thủ công rồi tự dịch chuyển thanh cuộn ngang.
    /// </summary>
    public class ScrollableDataGridView : DataGridView
    {
        private const int WM_MOUSEHWHEEL = 0x020E;
        private const int PixelsPerNotch = 45; // vuốt càng mạnh, số bước dịch chuyển càng nhiều

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_MOUSEHWHEEL)
            {
                // 16 bit cao của wParam chứa độ lớn/hướng vuốt (dương = sang phải, âm = sang trái)
                short delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);
                int step = (delta / 120) * PixelsPerNotch;

                int newOffset = HorizontalScrollingOffset + step;
                if (newOffset < 0) newOffset = 0;

                int maxOffset = GetMaxHorizontalOffset();
                if (newOffset > maxOffset) newOffset = maxOffset;

                if (Columns.Count > 0 && maxOffset > 0)
                {
                    HorizontalScrollingOffset = newOffset;
                }

                return; // đã xử lý xong, không cho control gốc xử lý tiếp
            }

            base.WndProc(ref m);
        }

        private int GetMaxHorizontalOffset()
        {
            int totalColumnsWidth = 0;
            foreach (DataGridViewColumn col in Columns)
            {
                if (col.Visible) totalColumnsWidth += col.Width;
            }

            int rowHeaderWidth = RowHeadersVisible ? RowHeadersWidth : 0;
            int visibleWidth = ClientSize.Width - rowHeaderWidth;
            int max = totalColumnsWidth - visibleWidth;
            return max > 0 ? max : 0;
        }
    }
}
