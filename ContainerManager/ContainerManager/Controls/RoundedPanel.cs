using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ContainerManager.Controls
{
    /// <summary>
    /// Panel bo góc có viền, dùng để bọc TextBox tìm kiếm cho trông giống ô tìm kiếm
    /// bo tròn hiện đại (kiểu "pill") thay vì ô vuông mặc định của WinForms.
    /// </summary>
    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 10;
        public Color BorderColor { get; set; } = Color.FromArgb(226, 232, 240);

        public RoundedPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }

        protected override void OnResize(System.EventArgs eventargs)
        {
            base.OnResize(eventargs);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int r = CornerRadius;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseAllFigures();

            Region = new Region(path);

            using var bg = new SolidBrush(BackColor);
            e.Graphics.FillPath(bg, path);

            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
