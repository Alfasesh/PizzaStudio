using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PizzaStudioDesign
{
    internal static class UiStyle
    {
        // Visual helper only; called once after InitializeComponent.
        public static void Round(Control control, int radius)
        {
            int w = control.Width, h = control.Height;
            if (w <= 0 || h <= 0) return;
            int d = System.Math.Min(radius * 2, System.Math.Min(w, h));
            if (d < 2) return;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(w - d, 0, d, d, 270, 90);
                path.AddArc(w - d, h - d, d, d, 0, 90);
                path.AddArc(0, h - d, d, d, 90, 90);
                path.CloseFigure();
                Region old = control.Region;
                control.Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }
    }
}
