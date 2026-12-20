using ServiceLayer;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SaladMakerGUI
{
    public class MainForm : Form
    {
        private readonly ISaladService _service = new SaladService();

        private CardGroupBox _grpCatalog;
        private CardGroupBox _grpSalad;
        private CardGroupBox _grpAnalysis;

        private TreeView _treeCatalog;
        private Label _lblGrams;
        private NumericUpDown _numGrams;
        private ModernButton _btnAdd;

        private ListBox _listSalad;
        private Label _lblSummary;
        private Label _lblExtremes;
        private ModernButton _btnRemove;
        private ModernButton _btnClear;
        private ModernButton _btnSave;
        private ModernButton _btnSavePdf;

        private Label _lblSort;
        private ComboBox _cmbSortBy;
        private CheckBox _chkDescending;
        private ModernButton _btnSortVegetables;
        private Label _lblRange, _lblFrom, _lblTo, _lblRes;
        private NumericUpDown _numMinCal;
        private NumericUpDown _numMaxCal;
        private ModernButton _btnFilterVegetables;
        private ListBox _listVegetablesResult;

        private Image _bgImage;

        public MainForm()
        {
            SetStyle(ControlStyles.ResizeRedraw |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint, true);

            string bgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "background.jpg");
            if (File.Exists(bgPath))
            {
                try { _bgImage = Image.FromFile(bgPath); } catch { }
            }

            InitializeLayout();
            LoadCatalog();
            SeedInitialSalad();
            RefreshSaladView();

            this.Shown += (s, e) =>
            {
                _treeCatalog.SelectedNode = null;
                _listSalad.SelectedIndex = -1;
                this.ActiveControl = null;
            };
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutControls();
            Invalidate();
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            if (_bgImage != null)
            {
                g.DrawImage(_bgImage, 0, 0, w, h);
                using var overlay = new SolidBrush(Color.FromArgb(210, 240, 248, 238));
                g.FillRectangle(overlay, 0, 0, w, h);
            }
            else
            {
                using var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, w, h),
                    Color.FromArgb(234, 246, 230),
                    Color.FromArgb(202, 229, 198),
                    LinearGradientMode.ForwardDiagonal);
                g.FillRectangle(brush, 0, 0, w, h);

                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var c1 = new SolidBrush(Color.FromArgb(40, 129, 199, 132));
                g.FillEllipse(c1, w - 260, -90, 320, 320);
                using var c2 = new SolidBrush(Color.FromArgb(30, 102, 187, 106));
                g.FillEllipse(c2, -100, h - 220, 280, 280);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var headerBrush = new LinearGradientBrush(
                new Rectangle(16, 12, w - 32, 62),
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(102, 187, 106),
                LinearGradientMode.Horizontal);
            using var path = RoundedRect(new Rectangle(16, 12, w - 32, 62), 14);
            g.FillPath(headerBrush, path);

            using var titleFont = new Font("Segoe UI", 16f, FontStyle.Bold);
            g.DrawString("Шеф-повар", titleFont, Brushes.White, 32, 26);
        }
        private void InitializeLayout()
        {
            Text = "Шеф-повар";
            ClientSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;
            MinimumSize = new Size(1120, 690);

            _grpCatalog = new CardGroupBox
            {
                Text = "1. Каталог ингредиентов",
                Location = new Point(16, 84),
                Size = new Size(320, 550)
            };

            _treeCatalog = new TreeView
            {
                Location = new Point(12, 42),
                Size = new Size(296, 425),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 253, 250),
                LineColor = Color.FromArgb(129, 199, 132),
                Font = new Font("Segoe UI", 9.5f)
            };

            _lblGrams = new Label { Text = "Масса (г):", Location = new Point(12, 478), AutoSize = true, ForeColor = Color.FromArgb(27, 94, 32) };
            _numGrams = new NumericUpDown { Location = new Point(95, 475), Width = 95, Minimum = 1, Maximum = 5000, Value = 100 };
            _btnAdd = new ModernButton
            {
                Text = "Добавить в салат",
                Location = new Point(12, 508),
                Size = new Size(296, 32)
            };
            _btnAdd.Click += BtnAdd_Click;

            _grpCatalog.Controls.AddRange(new Control[] { _treeCatalog, _lblGrams, _numGrams, _btnAdd });

            _grpSalad = new CardGroupBox
            {
                Text = "2. Состав салата и калорийность",
                Location = new Point(348, 84),
                Size = new Size(360, 550)
            };

            _listSalad = new ListBox
            {
                Location = new Point(12, 42),
                Size = new Size(336, 310),
                HorizontalScrollbar = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 253, 250)
            };

            _lblSummary = new Label
            {
                Location = new Point(12, 360),
                Size = new Size(336, 46),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 94, 32),
                BackColor = Color.FromArgb(232, 245, 233),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                Text = "Общий вес: 0 г\nОбщая калорийность: 0 ккал"
            };

            _lblExtremes = new Label
            {
                Location = new Point(12, 414),
                Size = new Size(336, 44),
                ForeColor = Color.FromArgb(69, 90, 100),
                Text = "Мин/Макс калорийность: —"
            };

            _btnRemove = new ModernButton
            {
                Text = "Удалить выбранный",
                Location = new Point(12, 465),
                Size = new Size(162, 32),
                NormalColor = Color.FromArgb(239, 108, 0),
                HoverColor = Color.FromArgb(230, 81, 0),
                PressColor = Color.FromArgb(191, 54, 12)
            };
            _btnRemove.Click += BtnRemove_Click;

            _btnClear = new ModernButton
            {
                Text = "Очистить салат",
                Location = new Point(186, 465),
                Size = new Size(162, 32),
                NormalColor = Color.FromArgb(117, 117, 117),
                HoverColor = Color.FromArgb(97, 97, 97),
                PressColor = Color.FromArgb(66, 66, 66)
            };
            _btnClear.Click += BtnClear_Click;

            _btnSave = new ModernButton
            {
                Text = "Сохранить (.txt)",
                Location = new Point(12, 506),
                Size = new Size(162, 32)
            };
            _btnSave.Click += BtnSave_Click;

            _btnSavePdf = new ModernButton
            {
                Text = "Сохранить (.pdf)",
                Location = new Point(186, 506),
                Size = new Size(162, 32),
                NormalColor = Color.FromArgb(198, 40, 40),
                HoverColor = Color.FromArgb(183, 28, 28),
                PressColor = Color.FromArgb(136, 14, 79)
            };
            _btnSavePdf.Click += BtnSavePdf_Click;

            _grpSalad.Controls.AddRange(new Control[] { _listSalad, _lblSummary, _lblExtremes, _btnRemove, _btnClear, _btnSave, _btnSavePdf });
            _grpAnalysis = new CardGroupBox
            {
                Text = "3. Сортировка и поиск овощей",
                Location = new Point(720, 84),
                Size = new Size(362, 550)
            };

            _lblSort = new Label { Text = "Параметр сортировки овощей:", Location = new Point(12, 40), AutoSize = true, ForeColor = Color.FromArgb(27, 94, 32) };
            _cmbSortBy = new ComboBox { Location = new Point(12, 62), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbSortBy.Items.AddRange(new object[] { "По калорийности (ккал/100г)", "По массе в салате (г)" });
            _cmbSortBy.SelectedIndex = 0;

            _chkDescending = new CheckBox
            {
                Text = "По убыванию",
                Location = new Point(232, 64),
                AutoSize = true,
                ForeColor = Color.FromArgb(27, 94, 32),
                BackColor = Color.Transparent
            };
            _btnSortVegetables = new ModernButton
            {
                Text = "Отсортировать овощи",
                Location = new Point(12, 96),
                Size = new Size(338, 32)
            };
            _btnSortVegetables.Click += BtnSortVegetables_Click;

            _lblRange = new Label { Text = "Диапазон калорийности (ккал/100г):", Location = new Point(12, 142), AutoSize = true, ForeColor = Color.FromArgb(27, 94, 32) };
            _lblFrom = new Label { Text = "От:", Location = new Point(12, 170), AutoSize = true, ForeColor = Color.FromArgb(27, 94, 32) };
            _numMinCal = new NumericUpDown { Location = new Point(45, 167), Width = 80, Minimum = 0, Maximum = 1000, Value = 15 };
            _lblTo = new Label { Text = "До:", Location = new Point(142, 170), AutoSize = true, ForeColor = Color.FromArgb(27, 94, 32) };
            _numMaxCal = new NumericUpDown { Location = new Point(175, 167), Width = 80, Minimum = 0, Maximum = 1000, Value = 40 };

            _btnFilterVegetables = new ModernButton
            {
                Text = "Найти овощи в диапазоне",
                Location = new Point(12, 202),
                Size = new Size(338, 32)
            };
            _btnFilterVegetables.Click += BtnFilterVegetables_Click;

            _lblRes = new Label { Text = "Результат выборки / сортировки:", Location = new Point(12, 246), AutoSize = true, ForeColor = Color.FromArgb(27, 94, 32) };
            _listVegetablesResult = new ListBox
            {
                Location = new Point(12, 270),
                Size = new Size(338, 266),
                HorizontalScrollbar = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 253, 250)
            };

            _grpAnalysis.Controls.AddRange(new Control[]
            {
                _lblSort, _cmbSortBy, _chkDescending, _btnSortVegetables,
                _lblRange, _lblFrom, _numMinCal, _lblTo, _numMaxCal, _btnFilterVegetables,
                _lblRes, _listVegetablesResult
            });

            Controls.AddRange(new Control[] { _grpCatalog, _grpSalad, _grpAnalysis });

            LayoutControls();
        }

        private void LayoutControls()
        {
            if (_grpCatalog == null || _grpSalad == null || _grpAnalysis == null) return;

            int top = 84;
            int bottomMargin = 16;
            int gap = 12;
            int sideMargin = 16;

            int height = Math.Max(450, ClientSize.Height - top - bottomMargin);

            int extra = Math.Max(0, ClientSize.Width - 1100);
            int w1 = 320 + (int)(extra * 0.30);
            int w2 = 360 + (int)(extra * 0.35);
            int w3 = Math.Max(362, ClientSize.Width - sideMargin * 2 - gap * 2 - w1 - w2);

            _grpCatalog.Bounds = new Rectangle(sideMargin, top, w1, height);
            _grpSalad.Bounds = new Rectangle(sideMargin + w1 + gap, top, w2, height);
            _grpAnalysis.Bounds = new Rectangle(sideMargin + w1 + gap + w2 + gap, top, w3, height);

            int innerW1 = _grpCatalog.Width - 24;
            _treeCatalog.Bounds = new Rectangle(12, 42, innerW1, Math.Max(120, _grpCatalog.Height - 125));
            _lblGrams.Location = new Point(12, _grpCatalog.Height - 72);
            _numGrams.Location = new Point(95, _grpCatalog.Height - 75);
            _btnAdd.Bounds = new Rectangle(12, _grpCatalog.Height - 42, innerW1, 32);

            int innerW2 = _grpSalad.Width - 24;
            _listSalad.Bounds = new Rectangle(12, 42, innerW2, Math.Max(120, _grpSalad.Height - 240));
            _lblSummary.Bounds = new Rectangle(12, _grpSalad.Height - 190, innerW2, 46);
            _lblExtremes.Bounds = new Rectangle(12, _grpSalad.Height - 136, innerW2, 44);

            int halfBtn = (innerW2 - 12) / 2;
            _btnRemove.Bounds = new Rectangle(12, _grpSalad.Height - 85, halfBtn, 32);
            _btnClear.Bounds = new Rectangle(12 + halfBtn + 12, _grpSalad.Height - 85, halfBtn, 32);
            int halfBtnSave = (innerW2 - 12) / 2;
            _btnSave.Bounds = new Rectangle(12, _grpSalad.Height - 44, halfBtnSave, 32);
            _btnSavePdf.Bounds = new Rectangle(12 + halfBtnSave + 12, _grpSalad.Height - 44, halfBtnSave, 32);

            int innerW3 = _grpAnalysis.Width - 24;
            _cmbSortBy.Bounds = new Rectangle(12, 62, Math.Max(100, innerW3 - 128), 25);
            _chkDescending.Location = new Point(_grpAnalysis.Width - 125, 64);
            _btnSortVegetables.Bounds = new Rectangle(12, 96, innerW3, 32);
            _btnFilterVegetables.Bounds = new Rectangle(12, 202, innerW3, 32);
            _listVegetablesResult.Bounds = new Rectangle(12, 270, innerW3, Math.Max(120, _grpAnalysis.Height - 284));
        }

        private void LoadCatalog()
        {
            _treeCatalog.Nodes.Clear();
            var catalog = _service.GetCatalog();

            foreach (var category in catalog)
            {
                var catNode = new TreeNode(category.Key);
                foreach (var product in category.Value)
                {
                    var prodNode = new TreeNode($"{product.Name} ({product.Calories} ккал/100г)")
                    {
                        Tag = product.Name
                    };
                    catNode.Nodes.Add(prodNode);
                }
                _treeCatalog.Nodes.Add(catNode);
            }
            _treeCatalog.ExpandAll();
        }

        private void SeedInitialSalad()
        {
            _service.AddIngredientToSalad("Морковь", 100);
            _service.AddIngredientToSalad("Помидор", 110);
            _service.AddIngredientToSalad("Листья салата", 60);
            _service.AddIngredientToSalad("Огурец", 125);
            _service.AddIngredientToSalad("Оливковое масло", 25);
        }

        private void RefreshSaladView()
        {
            _listSalad.Items.Clear();
            foreach (var item in _service.GetSaladItems())
            {
                _listSalad.Items.Add(item.ToString());
            }

            _lblSummary.Text = $"Общий вес: {_service.GetTotalWeight():F1} г\n" +
                               $"Общая калорийность: {_service.GetTotalCalories():F1} ккал";

            var lowest = _service.GetLowestCalorieItem();
            var highest = _service.GetHighestCalorieItem();

            if (lowest != null && highest != null)
            {
                _lblExtremes.Text = $"Мин. кал.: {lowest.Product.Name} ({lowest.Product.Calories} ккал/100г)\n" +
                                    $"Макс. кал.: {highest.Product.Name} ({highest.Product.Calories} ккал/100г)";
            }
            else
            {
                _lblExtremes.Text = "Мин/Макс калорийность: салат пуст";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (_treeCatalog.SelectedNode?.Tag is string productName)
            {
                try
                {
                    _service.AddIngredientToSalad(productName, (double)_numGrams.Value);
                    RefreshSaladView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Выберите конкретный ингредиент в дереве каталога.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (_listSalad.SelectedIndex >= 0)
            {
                _service.RemoveIngredientAt(_listSalad.SelectedIndex);
                _listVegetablesResult.Items.Clear();
                RefreshSaladView();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _service.ClearSalad();
            _listVegetablesResult.Items.Clear();
            RefreshSaladView();
        }

        private void BtnSortVegetables_Click(object sender, EventArgs e)
        {
            bool byWeight = _cmbSortBy.SelectedIndex == 1;
            bool descending = _chkDescending.Checked;

            var sorted = _service.GetSortedVegetables(byWeight, descending);
            _listVegetablesResult.Items.Clear();

            foreach (var item in sorted)
            {
                _listVegetablesResult.Items.Add(item.ToString());
            }
        }

        private void BtnFilterVegetables_Click(object sender, EventArgs e)
        {
            try
            {
                double minCal = (double)_numMinCal.Value;
                double maxCal = (double)_numMaxCal.Value;

                var filtered = _service.FindVegetablesInCalorieRange(minCal, maxCal);
                _listVegetablesResult.Items.Clear();

                if (filtered.Count == 0)
                {
                    _listVegetablesResult.Items.Add("Овощи в заданном диапазоне не найдены.");
                }
                else
                {
                    foreach (var item in filtered)
                    {
                        _listVegetablesResult.Items.Add(item.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка диапазона", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "Текстовый файл (*.txt)|*.txt", FileName = "SaladRecipe.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _service.ExportSaladToFile(sfd.FileName);
                    MessageBox.Show("Рецепт салата успешно сохранён!", "Экспорт завершён", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void BtnSavePdf_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "PDF-файл (*.pdf)|*.pdf", FileName = "SaladRecipe.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _service.ExportSaladToPdf(sfd.FileName);
                        MessageBox.Show("Отчёт PDF успешно сохранён!", "Экспорт завершён", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось сохранить PDF: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        internal static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class CardGroupBox : GroupBox
    {
        public CardGroupBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(27, 94, 32);
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            var headerRect = new Rectangle(0, 0, Width, 32);
            using (var headerBrush = new LinearGradientBrush(headerRect,
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(76, 175, 80),
                LinearGradientMode.Horizontal))
            {
                g.FillRectangle(headerBrush, headerRect);
            }

            g.DrawString(Text, Font, Brushes.White, new PointF(12, 6));
            using var pen = new Pen(Color.FromArgb(165, 214, 167), 1.5f);
            g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width > 20 && Height > 20)
            {
                using var path = MainForm.RoundedRect(new Rectangle(0, 0, Width, Height), 10);
                Region = new Region(path);
            }
        }
    }

    public class ModernButton : Button
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color NormalColor { get; set; } = Color.FromArgb(67, 160, 71);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color HoverColor { get; set; } = Color.FromArgb(56, 142, 60);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color PressColor { get; set; } = Color.FromArgb(46, 125, 50);

        private bool _hover;
        private bool _pressed;

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Color.White);

            Color fill = _pressed ? PressColor : (_hover ? HoverColor : NormalColor);

            using var path = MainForm.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 8);
            using var brush = new SolidBrush(fill);
            g.FillPath(brush, path);

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}