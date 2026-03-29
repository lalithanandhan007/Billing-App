using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace VegetableShopBilling
{
    public partial class Form1 : Form
    {
        private List<BillItem> billItems = new List<BillItem>();
        private decimal totalAmount = 0;
        private ListBox billListBox;
        private Label totalLabel;
        private const int ButtonHeight = 80;
        private const int ButtonWidth = 250;
        private readonly Font buttonFont = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        private readonly Font titleFont = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
        private readonly Font listFont = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
        private readonly Font totalFont = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
        private readonly Font actionButtonFont = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        
        private class VegetableInfo
        {
            public string EnglishName { get; set; }
            public string TamilName { get; set; }
            public decimal Price { get; set; }
            public string ImageName { get; set; }

            public string DisplayName => $"{EnglishName} ({TamilName})";
            public string BillDisplay => $"{DisplayName} - ₹{Price}";
        }

        private readonly List<VegetableInfo> vegetables = new List<VegetableInfo>
        {
            new VegetableInfo { EnglishName = "Tomato", TamilName = "தக்காளி", Price = 30, ImageName = "tomato.png" },
            new VegetableInfo { EnglishName = "Potato", TamilName = "உருளைக்கிழங்கு", Price = 40, ImageName = "potato.png" },
            new VegetableInfo { EnglishName = "Onion", TamilName = "வெங்காயம்", Price = 35, ImageName = "onion.png" },
            new VegetableInfo { EnglishName = "Carrot", TamilName = "கேரட்", Price = 25, ImageName = "carrot.png" },
            new VegetableInfo { EnglishName = "Brinjal", TamilName = "கத்தரிக்காய்", Price = 30, ImageName = "brinjal.png" },
            new VegetableInfo { EnglishName = "Beans", TamilName = "பீன்ஸ்", Price = 50, ImageName = "beans.png" },
            new VegetableInfo { EnglishName = "Cabbage", TamilName = "முட்டைகோஸ்", Price = 20, ImageName = "cabbage.png" },
            new VegetableInfo { EnglishName = "Chilli", TamilName = "மிளகாய்", Price = 60, ImageName = "chilli.png" },
            new VegetableInfo { EnglishName = "Cauliflower", TamilName = "காலிஃபிளவர்", Price = 35, ImageName = "cauliflower.png" },
            new VegetableInfo { EnglishName = "Beetroot", TamilName = "பீட்ரூட்", Price = 30, ImageName = "beetroot.png" }
        };

        public Form1()
        {
            InitializeComponent();
            this.Text = "FATHER VEGETABLE SHOP";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Main form settings
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
        
            // Title label
            Label titleLabel = new Label
            {
                Text = "FATHER VEGETABLE SHOP",
                Font = titleFont,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100,
                ForeColor = Color.DarkGreen,
                BackColor = Color.WhiteSmoke,
                Margin = new Padding(0, 0, 0, 20)
            };

            // Main container with split panels
            SplitContainer mainSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = this.ClientSize.Width / 2,
                FixedPanel = FixedPanel.Panel1
            };

            // Left panel for items
            FlowLayoutPanel leftPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            
            // Right panel for bill
            Panel rightPanel = new Panel { Dock = DockStyle.Fill };

            // Add items buttons
            foreach (var veg in vegetables)
            {
                Button btn = CreateVegetableButton(veg);
                leftPanel.Controls.Add(btn);
            }

            // Bill list box
            billListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = listFont,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 30
            };

            // Total label
            totalLabel = new Label
            {
                Text = "TOTAL : ₹ 0",
                Font = totalFont,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Bottom,
                Height = 80,
                ForeColor = Color.DarkGreen,
                BackColor = Color.WhiteSmoke,
                Margin = new Padding(0, 10, 0, 10)
            };

            // Buttons panel
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                Padding = new Padding(10)
            };

            // Clear button
            Button btnClear = new Button
            {
                Text = "CLEAR BILL",
                Font = actionButtonFont,
                BackColor = Color.FromArgb(220, 53, 69), // Red
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 200,
                Height = 60,
                Dock = DockStyle.Left,
                Margin = new Padding(0, 0, 10, 0)
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearBill();

            // Print button
            Button btnPrint = new Button
            {
                Text = "PRINT BILL",
                Font = actionButtonFont,
                BackColor = Color.FromArgb(40, 167, 69), // Green
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 200,
                Height = 60,
                Dock = DockStyle.Right,
                Margin = new Padding(10, 0, 0, 0)
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += (s, e) => PrintBill();

            buttonPanel.Controls.Add(btnClear);
            buttonPanel.Controls.Add(btnPrint);

            // Add controls to right panel
            rightPanel.Controls.Add(billListBox);
            rightPanel.Controls.Add(totalLabel);
            rightPanel.Controls.Add(buttonPanel);

            // Add panels to split container
            mainSplit.Panel1.Controls.Add(leftPanel);
            mainSplit.Panel2.Controls.Add(rightPanel);

            // Add all to form
            this.Controls.Add(mainSplit);
            this.Controls.Add(titleLabel);
        }

        private Button CreateVegetableButton(VegetableInfo veg)
        {
            Button btn = new Button
            {
                Text = $"{veg.EnglishName} ({veg.TamilName})\n₹{veg.Price}",
                Font = buttonFont,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Height = 90,
                Width = ButtonWidth,
                Margin = new Padding(0, 0, 0, 10),
                Tag = veg,
                Padding = new Padding(10, 5, 10, 5)
            };

            try
            {
                string imagePath = Path.Combine("Images", veg.ImageName);
                if (File.Exists(imagePath))
                {
                    btn.Image = Image.FromFile(imagePath);
                    btn.Image = new Bitmap(btn.Image, new Size(60, 60));
                }
            }
            catch (Exception)
            {
                // If image loading fails, continue without image
            }

            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.LightGray;
            
            btn.Click += (s, e) =>
            {
                var existingItem = billItems.FirstOrDefault(i => i.Name == veg.EnglishName);
                
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    billItems.Add(new BillItem { 
                        Name = veg.EnglishName, 
                        TamilName = veg.TamilName,
                        Price = veg.Price, 
                        Quantity = 1 
                    });
                }

                totalAmount += veg.Price;
                UpdateBillDisplay();
            };

            return btn;
        }

        private void UpdateBillDisplay()
        {
            billListBox.Items.Clear();
            foreach (var item in billItems)
            {
                var veg = vegetables.FirstOrDefault(v => v.EnglishName == item.Name);
                string displayName = veg != null ? 
                    $"{veg.EnglishName} ({veg.TamilName})" : 
                    item.Name;
                
                billListBox.Items.Add($"{displayName} x {item.Quantity} = ₹{item.Price * item.Quantity}");
            }
            totalLabel.Text = $"TOTAL : ₹ {totalAmount}";
        }

        private void ClearBill()
        {
            billItems.Clear();
            totalAmount = 0;
            UpdateBillDisplay();
        }

        private void PrintBill()
        {
            if (billItems.Count == 0)
            {
                MessageBox.Show("No items in the bill!", "Empty Bill", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string bill = "--------------------------------\n";
            bill += "FATHER VEGETABLE SHOP\n";
            bill += "--------------------------------\n\n";
            
            foreach (var item in billItems)
            {
                var veg = vegetables.FirstOrDefault(v => v.EnglishName == item.Name);
                string displayName = veg != null ? 
                    $"{veg.EnglishName} ({veg.TamilName})" : 
                    item.Name;
                
                bill += $"{displayName}  ₹{item.Price * item.Quantity}\n";
            }
            
            bill += "--------------------------------\n";
            bill += $"TOTAL: ₹{totalAmount}\n";
            bill += "THANK YOU!\n";
            bill += "--------------------------------";

            MessageBox.Show(bill, "Bill Receipt", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            ClearBill();
        }
    }

    public class BillItem
    {
        public string Name { get; set; }
        public string TamilName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
