using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BookingTour
{
    public partial class Form1 : Form
    {
        private const string PlaceholderText = "Bạn muốn đến đâu?";

        public Form1()
        {
            InitializeComponent();
            SetupSearchPlaceholder();
            this.Load += (s, e) => LoadContent();
        }

        private void SetupSearchPlaceholder()
        {
            txtLocation.Text = PlaceholderText;
            txtLocation.ForeColor = Color.Gray;

            txtLocation.Enter += (s, e) => {
                if (txtLocation.Text == PlaceholderText)
                {
                    txtLocation.Text = "";
                    txtLocation.ForeColor = Color.Black;
                }
            };

            txtLocation.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtLocation.Text))
                {
                    txtLocation.Text = PlaceholderText;
                    txtLocation.ForeColor = Color.Gray;
                }
            };
        }

        private void LoadContent()
        {
            flpMainContainer.Controls.Clear();

            // PHẦN 1: CÁC ĐỊA ĐIỂM PHỔ BIẾN
            AddSectionTitle("Các địa điểm phổ biến");
            FlowLayoutPanel flpPopular = CreateHorizontalFlow();

            var popularTours = new List<(string Name, string Price, string Desc, string Img)> {
                ("Đỉnh Fansipan", "1.900.000đ", "Chinh phục nóc nhà Đông Dương.", "Fansipan.jpg"),
                ("Ninh Bình", "1.500.000đ", "Vẻ đẹp non nước hữu tình Tràng An.", "NinhBinh.jfif"),
                ("Đà Lạt", "2.200.000đ", "Thành phố mộng mơ ngàn hoa.", "DaLat.jfif")
            };

            foreach (var t in popularTours)
                flpPopular.Controls.Add(CreateTourCard(t.Name, t.Price, t.Desc, t.Img));

            flpMainContainer.Controls.Add(flpPopular);

            // PHẦN 2: TOUR LỄ 30/04
            AddSectionTitle("Tour Lễ 30/04 Nội Địa");
            FlowLayoutPanel flpHoliday = CreateHorizontalFlow();

            var holidayTours = new List<(string Name, string Price, string Desc, string Img)> {
                ("Tour Đà Nẵng", "5.690.000đ", "HCM - Đà Nẵng - Hội An.", "DaNang.jfif"),
                ("Tour Huế", "8.390.000đ", "Hà Nội - Sơn Trà - Bà Nà.", "Hue.jfif"),
                ("Côn Đảo", "6.990.000đ", "Vùng đất huyền thoại tâm linh.", "ConDao.jfif")
            };

            foreach (var t in holidayTours)
                flpHoliday.Controls.Add(CreateTourCard(t.Name, t.Price, t.Desc, t.Img));

            flpMainContainer.Controls.Add(flpHoliday);
        }

        private void AddSectionTitle(string title)
        {
            Label lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 35, 80),
                AutoSize = true,
                Margin = new Padding(0, 30, 0, 15)
            };
            flpMainContainer.Controls.Add(lbl);
        }

        private FlowLayoutPanel CreateHorizontalFlow()
        {
            return new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private Panel CreateTourCard(string name, string price, string desc, string imgName)
        {
            Panel card = new Panel
            {
                Size = new Size(380, 450),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 20, 10)
            };

            PictureBox pic = new PictureBox
            {
                Size = new Size(380, 200),
                Dock = DockStyle.Top,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            // Lưu ý: Kiểm tra đường dẫn ảnh của bạn
            string path = Path.Combine(@"C:\Users\Admin\Pictures", imgName);
            if (File.Exists(path)) pic.Image = Image.FromFile(path);

            Label lblName = new Label
            {
                Text = name,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(15, 215),
                Size = new Size(350, 35),
                ForeColor = Color.FromArgb(0, 53, 128)
            };

            Label lblDesc = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 255),
                Size = new Size(350, 60),
                ForeColor = Color.DimGray
            };

            Label lblPrice = new Label
            {
                Text = "Giá từ: " + price,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, 330),
                ForeColor = Color.DarkRed,
                AutoSize = true
            };

            Button btn = new Button
            {
                Text = "Xem chi tiết",
                Size = new Size(350, 45),
                Location = new Point(15, 385),
                BackColor = Color.FromArgb(0, 108, 228),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            card.Controls.AddRange(new Control[] { btn, lblPrice, lblDesc, lblName, pic });
            return card;
        }
    }
}