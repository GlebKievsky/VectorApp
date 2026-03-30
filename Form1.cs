using System;
using System.Drawing;
using System.Windows.Forms;
// TODO: КРОК 1. Підключи бібліотеку через директиву using

namespace VectorApp
{
    public partial class Form1 : Form
    {
        private PictureBox canvas;
        private ListBox logBox;
        private TextBox txtVx, txtVy, txtSx1, txtSy1, txtSx2, txtSy2;
        private Button btnAddVector, btnAddSegment, btnCheckPoint, btnClear;

        private float scale = 10f;

        // TODO: КРОК 2. Створи два списки для зберігання об'єктів твоєї бібліотеки (векторів і сегментів).

        public Form1()
        {
            InitializeComponentSetup();
        }

        private void InitializeComponentSetup()
        {
            this.Text = "Вектори та Відрізки (Оболонка)";
            this.Size = new Size(800, 600);

            Panel panel = new Panel { Parent = this, Dock = DockStyle.Right, Width = 300 };

            canvas = new PictureBox { Parent = this, Dock = DockStyle.Fill, BackColor = Color.White };
            canvas.Paint += Canvas_Paint;

            int y = 10;
            Label lblV = new Label { Parent = panel, Text = "Вектор/Точка (X; Y):", Location = new Point(10, y), AutoSize = true };
            y += 25;
            txtVx = new TextBox { Parent = panel, Location = new Point(10, y), Width = 50, Text = "5" };
            txtVy = new TextBox { Parent = panel, Location = new Point(70, y), Width = 50, Text = "5" };
            btnAddVector = new Button { Parent = panel, Location = new Point(130, y - 2), Text = "Додати", Width = 80 };
            btnAddVector.Click += BtnAddVector_Click;

            y += 40;
            Label lblS = new Label { Parent = panel, Text = "Відрізок (X1; Y1) - (X2; Y2):", Location = new Point(10, y), AutoSize = true };
            y += 25;
            txtSx1 = new TextBox { Parent = panel, Location = new Point(10, y), Width = 40, Text = "-5" };
            txtSy1 = new TextBox { Parent = panel, Location = new Point(55, y), Width = 40, Text = "-5" };
            txtSx2 = new TextBox { Parent = panel, Location = new Point(105, y), Width = 40, Text = "10" };
            txtSy2 = new TextBox { Parent = panel, Location = new Point(150, y), Width = 40, Text = "10" };
            btnAddSegment = new Button { Parent = panel, Location = new Point(200, y - 2), Text = "Додати", Width = 80 };
            btnAddSegment.Click += BtnAddSegment_Click;

            y += 40;
            btnCheckPoint = new Button { Parent = panel, Location = new Point(10, y), Text = "Перевірити: Точка належить Відрізку?", Width = 270 };
            btnCheckPoint.Click += BtnCheckPoint_Click;

            y += 40;
            btnClear = new Button { Parent = panel, Location = new Point(10, y), Text = "Очистити полотно", Width = 270 };
            btnClear.Click += (s, e) =>
            {
                // TODO: КРОК 3. Доповни функціонал кнопки "Очистити полотно", очистивши списки методом Clear()
                logBox.Items.Clear();
                canvas.Invalidate();
            };

            y += 40;
            logBox = new ListBox { Parent = panel, Location = new Point(10, y), Width = 270, Height = 250 };

            panel.BringToFront();
        }

        private PointF ToScreen(double x, double y)
        {
            float screenX = (float)(canvas.Width / 2f + x * scale);
            float screenY = (float)(canvas.Height / 2f - y * scale);
            return new PointF(screenX, screenY);
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen axisPen = new Pen(Color.LightGray, 1);
            g.DrawLine(axisPen, 0, canvas.Height / 2, canvas.Width, canvas.Height / 2);
            g.DrawLine(axisPen, canvas.Width / 2, 0, canvas.Width / 2, canvas.Height);

            // TODO: КРОК 4. Малювання об'єктів: розкоментуй код нижче

            /*
            Pen segmentPen = new Pen(Color.Blue, 2);
            foreach (var seg in segments)
            {
                // Отримуємо координати початку та кінця з твого класу Segment (seg.Begin.X, seg.Begin.Y тощо)
                PointF p1 = ToScreen(seg.Begin.X, seg.Begin.Y);
                PointF p2 = ToScreen(seg.End.X, seg.End.Y);
                
                // Малюємо лінію відрізка
                g.DrawLine(segmentPen, p1, p2);
                
                // Малюємо точки на кінцях відрізка
                g.FillEllipse(Brushes.Blue, p1.X - 3, p1.Y - 3, 6, 6);
                g.FillEllipse(Brushes.Blue, p2.X - 3, p2.Y - 3, 6, 6);
            }

            Pen vectorPen = new Pen(Color.Red, 2);
            vectorPen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
            PointF center = ToScreen(0, 0); // Початок координат (0;0)

            foreach (var v in vectors)
            {
                // Отримуємо координати з твого класу Vector
                PointF p = ToScreen(v.X, v.Y);
                
                // Малюємо вектор як стрілку з центру
                g.DrawLine(vectorPen, center, p); 
                
                // Малюємо саму точку на кінці вектора
                g.FillEllipse(Brushes.DarkRed, p.X - 4, p.Y - 4, 8, 8); 
            }
        */

        }


        private void BtnAddVector_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtVx.Text, out double x) && double.TryParse(txtVy.Text, out double y))
            {
                // TODO: КРОК 5. Робота з класом Vector з бібліотеки
                // 1. Створи об'єкт вектора з координатами x та y
                // 2. Додай вектор у список
                // 3. Знайди довжину вектора та запиши в змінну length
                // 4. Додай такий рядок для виведення повідомлення: logBox.Items.Add($"Вектор/Точка ({v.X}; {v.Y}), Довжина: {length:F2}");
                canvas.Invalidate();
            }
            else
            {
                MessageBox.Show("Будь ласка, введіть коректні числа для координат вектора.", "Помилка вводу");
            }
        }

        private void BtnAddSegment_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtSx1.Text, out double x1) && double.TryParse(txtSy1.Text, out double y1) &&
                double.TryParse(txtSx2.Text, out double x2) && double.TryParse(txtSy2.Text, out double y2))
            {
                // TODO: КРОК 6. Робота з класом Segment з бібліотеки
                // 1. Створи об'єкт сегменту з векторів з координатами (x1;y1) і (x2;y2)
                // 2. Додай сегмент у список
                // 3. Знайди довжину сегмента та запиши в змінну length
                // 4. Додай такий рядок для виведення повідомлення: logBox.Items.Add($"Відрізок ({s.Begin.X};{s.Begin.Y})-({s.End.X};{s.End.Y}), Довжина: {length:F2}");
                canvas.Invalidate();
            }
            else
            {
                MessageBox.Show("Будь ласка, введіть коректні числа для координат відрізка.", "Помилка вводу");
            }
        }

        private void BtnCheckPoint_Click(object sender, EventArgs e)
        {
            // TODO: КРОК 7. Перевірка належності точки відрізку: розкоментуй код нижче

            /*

            if (vectors.Count == 0 || segments.Count == 0)
            {
                MessageBox.Show("Додайте хоча б одну точку (вектор) і один відрізок для перевірки!", "Увага");
                return;
            }
           
            Vector v = vectors[vectors.Count - 1]; 
            Segment s = segments[segments.Count - 1];
           
            bool isInside = v.Belongs(s); 

            string resultText = isInside ? "ТАК" : "НІ";
            logBox.Items.Add($"Чи належить точка ({v.X}; {v.Y}) відрізку? {resultText}");

            */
        }
    }
}