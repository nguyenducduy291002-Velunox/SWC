using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ContainerManager.Controls
{
    /// <summary>
    /// Nút bấm bo góc với hiệu ứng đổi màu khi rê chuột (hover),
    /// giúp giao diện WinForms trông hiện đại hơn nút mặc định.
    /// </summary>
    public class RoundedButton : Button
    {
        public int CornerRadius { get; set; } = 8;
        public Color NormalBackColor { get; set; } = Color.FromArgb(79, 70, 229);
        public Color HoverBackColor { get; set; } = Color.FromArgb(67, 56, 202);
        public Color NormalTextColor { get; set; } = Color.White;

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = NormalBackColor;
            ForeColor = NormalTextColor;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);

            MouseEnter += (s, e) => BackColor = HoverBackColor;
            MouseLeave += (s, e) => BackColor = NormalBackColor;
        }

        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            ApplyRoundedRegion();
        }

        private void ApplyRoundedRegion()
        {
            if (Width <= 0 || Height <= 0) return;

            var path = new GraphicsPath();
            int r = CornerRadius;
            var rect = new Rectangle(0, 0, Width, Height);

            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseAllFigures();

            Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            base.OnPaint(pevent);
        }
    }
}
