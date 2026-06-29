using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practiceKP
{
    class StyleStudent
    {
        public static Color PrimaryColor = Color.FromArgb(102, 153, 255);  // світло-синій
        public static Color BackgroundColor = Color.White;
        public static Color AccentColor = Color.FromArgb(235, 242, 255);
        public static Color TextColor = Color.FromArgb(40, 40, 40);

        public static Font DefaultFont = new Font("Segoe UI", 10);

        public static void ApplyTheme(Form form)
        {
            //form.BackColor = BackgroundColor;
            form.BackColor = AccentColor;
            form.Font = DefaultFont;
            ApplyToControls(form.Controls);
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = PrimaryColor;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(80, 130, 230);
                    btn.MouseLeave += (s, e) => btn.BackColor = PrimaryColor;
                }
                else if (ctrl is Panel panel)
                {
                    panel.BackColor = AccentColor;
                }
                else if (ctrl is Label lbl)
                {
                    lbl.ForeColor = TextColor;
                }

                if (ctrl.HasChildren)
                    ApplyToControls(ctrl.Controls);
            }
        }
    }
}
