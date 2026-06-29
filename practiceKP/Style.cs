using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practiceKP
{
    class Style
    {
        public static Color PrimaryColor = Color.FromArgb(70, 130, 180);   // SteelBlue
        public static Color SecondaryColor = Color.WhiteSmoke;
        public static Color AccentColor = Color.FromArgb(220, 235, 245);
        public static Color TextColor = Color.FromArgb(40, 40, 40);

        // Основний шрифт
        public static Font DefaultFont = new Font("Segoe UI", 10);

        // Застосування стилів до всієї форми
        public static void ApplyTheme(Form form)
        {
            form.BackColor = SecondaryColor;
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

                    btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(60, 110, 160);
                    btn.MouseLeave += (s, e) => btn.BackColor = PrimaryColor;
                }
                else if (ctrl is Label lbl)
                {
                    lbl.ForeColor = TextColor;
                }
                else if (ctrl is TabControl tab)
                {
                    tab.BackColor = SecondaryColor;
                    tab.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
                else if (ctrl is Panel panel)
                {
                    panel.BackColor = AccentColor;
                }

                // рекурсивно для внутрішніх контролів
                if (ctrl.HasChildren)
                    ApplyToControls(ctrl.Controls);
            }
        }
    }
}
