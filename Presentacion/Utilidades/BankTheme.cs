using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Presentacion.Utilidades
{
    public static class BankTheme
    {
        // PALETA DE COLORES
        public static readonly Color Primary = Color.FromArgb(67, 88, 149);
        public static readonly Color PrimaryDark = Color.FromArgb(45, 61, 107);
        public static readonly Color PrimaryLight = Color.FromArgb(90, 111, 176);
        public static readonly Color Secondary = Color.FromArgb(107, 125, 184);

        public static readonly Color Success = Color.FromArgb(16, 185, 129);
        public static readonly Color SuccessLight = Color.FromArgb(209, 250, 229);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color WarningLight = Color.FromArgb(255, 243, 224);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color DangerLight = Color.FromArgb(254, 226, 226);
        public static readonly Color Info = Color.FromArgb(59, 130, 246);

        public static readonly Color Gray50 = Color.FromArgb(249, 250, 251);
        public static readonly Color Gray100 = Color.FromArgb(243, 244, 246);
        public static readonly Color Gray200 = Color.FromArgb(229, 231, 235);
        public static readonly Color Gray300 = Color.FromArgb(209, 213, 219);
        public static readonly Color Gray600 = Color.FromArgb(75, 85, 99);
        public static readonly Color Gray700 = Color.FromArgb(55, 65, 81);
        public static readonly Color Gray800 = Color.FromArgb(31, 41, 55);

        // FUENTES
        public static readonly Font FontTitle = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font FontHeader = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontBold = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font FontRegular = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FontSmall = new Font("Segoe UI", 8F, FontStyle.Regular);

        // MÉTODOS DE ESTILO
        public static void EstilarBotonPrimario(Button btn)
        {
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = PrimaryDark;
            btn.MouseLeave += (s, e) => btn.BackColor = Primary;
        }

        public static void EstilarBotonSuccess(Button btn)
        {
            btn.BackColor = Success;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(5, 150, 105);
            btn.MouseLeave += (s, e) => btn.BackColor = Success;
        }

        public static void EstilarBotonWarning(Button btn)
        {
            btn.BackColor = Warning;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(217, 119, 6);
            btn.MouseLeave += (s, e) => btn.BackColor = Warning;
        }

        public static void EstilarBotonDanger(Button btn)
        {
            btn.BackColor = Danger;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(220, 38, 38);
            btn.MouseLeave += (s, e) => btn.BackColor = Danger;
        }

        public static void EstilarBotonOutline(Button btn)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = Gray700;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Gray300;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Gray50;
                btn.ForeColor = Primary;
                btn.FlatAppearance.BorderColor = Primary;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Gray700;
                btn.FlatAppearance.BorderColor = Gray300;
            };
        }

        public static void EstilarDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Gray200;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);
            dgv.ColumnHeadersHeight = 45;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Gray700;
            dgv.DefaultCellStyle.Font = FontRegular;
            dgv.DefaultCellStyle.SelectionBackColor = Gray100;
            dgv.DefaultCellStyle.SelectionForeColor = Primary;
            dgv.DefaultCellStyle.Padding = new Padding(10, 8, 10, 8);
            dgv.RowTemplate.Height = 50;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Gray50;
        }

        public static void EstilarTextBox(TextBox txt)
        {
            txt.Font = FontRegular;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Height = 28;
        }

        public static void EstilarComboBox(ComboBox cbo)
        {
            cbo.Font = FontRegular;
            cbo.FlatStyle = FlatStyle.Flat;
            cbo.Height = 28;
        }

        public static Panel CrearPanelCard(int borderLeft = 0, Color? borderColor = null)
        {
            Panel panel = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(borderLeft > 0 ? borderLeft : 0, 0, 0, 0)
            };

            if (borderLeft > 0)
            {
                panel.Paint += (s, e) =>
                {
                    using (SolidBrush brush = new SolidBrush(borderColor ?? Primary))
                    {
                        e.Graphics.FillRectangle(brush, 0, 0, borderLeft, panel.Height);
                    }
                };
            }

            return panel;
        }

        public static Label CrearLabel(string texto, Font fuente, Color color)
        {
            return new Label
            {
                Text = texto,
                Font = fuente,
                ForeColor = color,
                AutoSize = true
            };
        }
    }
}