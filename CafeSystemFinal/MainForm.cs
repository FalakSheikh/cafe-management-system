using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace CafeSystemFinal
{
    public class MainForm : Form
    {
        // Controls
        private Panel sidePanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel cartPanel;
        private Panel footerPanel;

        private FlowLayoutPanel menuFlow;
        private ListBox listCart;
        private TextBox txtQuantity;
        private Button btnAdd;
        private Button btnBill;
        private Button btnLogout;
        private Label lblTotal;
        private Label lblUserDisplay;
        private Label lblDateTime;

        private List<Product> products;
        private List<OrderItem> cart;

        // Timer for date/time
        private Timer timer;

        public MainForm()
        {
            this.Text = "Elite Cafe Management System - Pakistan";
            this.Width = 1300;
            this.Height = 750;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Icon = null;

            InitializeData();
            SetupProfessionalUI();
            StartDateTimeTimer();
        }

        private void InitializeData()
        {
            products = new List<Product>();
            cart = new List<OrderItem>();

            // Products with Pakistani Rupees (PKR)
            products.Add(new Product(1, "Karak Chai", 120, "🫖", "Hot Beverage", "Special Pakistani Tea"));
            products.Add(new Product(2, "Doodh Patti", 150, "🥛", "Hot Beverage", "Milk Tea"));
            products.Add(new Product(3, "Green Tea", 180, "🍵", "Hot Beverage", "Fresh Green Tea"));
            products.Add(new Product(4, "Espresso Coffee", 250, "☕", "Hot Beverage", "Italian Blend"));
            products.Add(new Product(5, "Cappuccino", 300, "☕", "Hot Beverage", "With Cream"));
            products.Add(new Product(6, "Cold Coffee", 250, "🥤", "Cold Beverage", "Iced Coffee"));
            products.Add(new Product(7, "Fresh Lime", 150, "🍋", "Cold Beverage", "Lemon Juice"));
            products.Add(new Product(8, "Pakola", 120, "🧃", "Cold Beverage", "Pakistani Drink"));
            products.Add(new Product(9, "Chicken Sandwich", 350, "🥪", "Food", "Grilled Chicken"));
            products.Add(new Product(10, "Chicken Burger", 400, "🍔", "Food", "With Fries"));
            products.Add(new Product(11, "Zinger Burger", 450, "🍔", "Food", "Spicy Zinger"));
            products.Add(new Product(12, "Chicken Roll", 250, "🌯", "Food", "Mint Mayo"));
            products.Add(new Product(13, "Biryani", 500, "🍚", "Food", "Chicken Biryani"));
            products.Add(new Product(14, "French Fries", 180, "🍟", "Snacks", "Crispy Fries"));
            products.Add(new Product(15, "Gulab Jamun", 200, "🍘", "Dessert", "Sweet Dish"));
            products.Add(new Product(16, "Ice Cream", 250, "🍦", "Dessert", "Vanilla/Chocolate"));
            products.Add(new Product(17, "Brownie", 300, "🍫", "Dessert", "With Chocolate"));
            products.Add(new Product(18, "Fresh Juice", 200, "🧃", "Cold Beverage", "Seasonal Fruit"));
        }

        private void StartDateTimeTimer()
        {
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) => {
                lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
            };
            timer.Start();
        }

        private void SetupProfessionalUI()
        {
            // ========== HEADER PANEL (Gradient Effect) ==========
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 90;
            headerPanel.BackColor = Color.FromArgb(25, 35, 45);

            // Logo Area
            Panel logoPanel = new Panel();
            logoPanel.SetBounds(20, 15, 60, 60);
            logoPanel.BackColor = Color.FromArgb(241, 196, 15);
            logoPanel.BorderStyle = BorderStyle.None;

            Label logoIcon = new Label();
            logoIcon.Text = "☕";
            logoIcon.Font = new Font("Segoe UI", 32);
            logoIcon.ForeColor = Color.FromArgb(25, 35, 45);
            logoIcon.SetBounds(10, 5, 50, 50);
            logoIcon.TextAlign = ContentAlignment.MiddleCenter;
            logoPanel.Controls.Add(logoIcon);

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "ELITE CAFE";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(241, 196, 15);
            lblTitle.SetBounds(95, 20, 200, 30);

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Pakistan's Premium Cafe";
            lblSubtitle.Font = new Font("Segoe UI", 9);
            lblSubtitle.ForeColor = Color.FromArgb(180, 180, 180);
            lblSubtitle.SetBounds(95, 50, 200, 20);

            // Date/Time
            lblDateTime = new Label();
            lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
            lblDateTime.Font = new Font("Segoe UI", 10);
            lblDateTime.ForeColor = Color.FromArgb(200, 200, 200);
            lblDateTime.SetBounds(this.Width - 280, 25, 250, 25);
            lblDateTime.TextAlign = ContentAlignment.MiddleRight;

            // User Display
            lblUserDisplay = new Label();
            lblUserDisplay.Text = "👤 Admin";
            lblUserDisplay.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUserDisplay.ForeColor = Color.FromArgb(241, 196, 15);
            lblUserDisplay.SetBounds(this.Width - 150, 55, 100, 25);
            lblUserDisplay.TextAlign = ContentAlignment.MiddleRight;

            // Logout Button
            btnLogout = new Button();
            btnLogout.Text = "🚪 Logout";
            btnLogout.SetBounds(this.Width - 100, 25, 85, 40);
            btnLogout.BackColor = Color.FromArgb(231, 76, 60);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += BtnLogout_Click;

            headerPanel.Controls.Add(logoPanel);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblDateTime);
            headerPanel.Controls.Add(lblUserDisplay);
            headerPanel.Controls.Add(btnLogout);

            // ========== SIDE PANEL (Categories - Modern) ==========
            sidePanel = new Panel();
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Width = 250;
            sidePanel.BackColor = Color.FromArgb(30, 40, 50);

            // Side Panel Header
            Panel sideHeader = new Panel();
            sideHeader.Dock = DockStyle.Top;
            sideHeader.Height = 60;
            sideHeader.BackColor = Color.FromArgb(25, 35, 45);

            Label lblCategories = new Label();
            lblCategories.Text = "📁 CATEGORIES";
            lblCategories.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblCategories.ForeColor = Color.FromArgb(241, 196, 15);
            lblCategories.SetBounds(20, 15, 200, 30);
            sideHeader.Controls.Add(lblCategories);

            sidePanel.Controls.Add(sideHeader);

            var categories = new Dictionary<string, string>
            {
                { "All Items", "🍽️" },
                { "Hot Beverage", "☕" },
                { "Cold Beverage", "🥤" },
                { "Food", "🍕" },
                { "Snacks", "🍟" },
                { "Dessert", "🍰" }
            };

            int yPos = 80;
            foreach (var cat in categories)
            {
                Button catBtn = new Button();
                catBtn.Text = $"{cat.Value}  {cat.Key}";
                catBtn.SetBounds(15, yPos, 220, 50);
                catBtn.BackColor = Color.FromArgb(40, 50, 60);
                catBtn.ForeColor = Color.White;
                catBtn.FlatStyle = FlatStyle.Flat;
                catBtn.TextAlign = ContentAlignment.MiddleLeft;
                catBtn.Font = new Font("Segoe UI", 10);
                catBtn.Tag = cat.Key;
                catBtn.Cursor = Cursors.Hand;
                catBtn.Click += CategoryButton_Click;
                sidePanel.Controls.Add(catBtn);
                yPos += 60;
            }

            // ========== CONTENT PANEL (Menu Items) ==========
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.FromArgb(248, 249, 250);
            contentPanel.Padding = new Padding(20);

            // Menu Header with Stats
            Panel menuHeader = new Panel();
            menuHeader.SetBounds(20, 10, 580, 50);
            menuHeader.BackColor = Color.White;

            Label lblMenuTitle = new Label();
            lblMenuTitle.Text = "🔥 OUR SPECIAL MENU";
            lblMenuTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblMenuTitle.ForeColor = Color.FromArgb(25, 35, 45);
            lblMenuTitle.SetBounds(15, 12, 250, 25);

            Label lblItemCount = new Label();
            lblItemCount.Text = $"{products.Count} Items Available";
            lblItemCount.Font = new Font("Segoe UI", 9);
            lblItemCount.ForeColor = Color.Gray;
            lblItemCount.SetBounds(400, 18, 150, 20);
            lblItemCount.TextAlign = ContentAlignment.MiddleRight;

            menuHeader.Controls.Add(lblMenuTitle);
            menuHeader.Controls.Add(lblItemCount);
            contentPanel.Controls.Add(menuHeader);

            // FlowLayout for Menu Items
            menuFlow = new FlowLayoutPanel();
            menuFlow.SetBounds(20, 70, 580, 480);
            menuFlow.AutoScroll = true;
            menuFlow.BackColor = Color.Transparent;

            LoadMenuItems(products);
            contentPanel.Controls.Add(menuFlow);

            // ========== CART PANEL (Right Side - Premium) ==========
            cartPanel = new Panel();
            cartPanel.Dock = DockStyle.Right;
            cartPanel.Width = 420;
            cartPanel.BackColor = Color.White;
            cartPanel.Padding = new Padding(15);

            // Cart Header with Gradient
            Panel cartHeader = new Panel();
            cartHeader.SetBounds(15, 15, 375, 60);
            cartHeader.BackColor = Color.FromArgb(25, 35, 45);

            Label lblCartTitle = new Label();
            lblCartTitle.Text = "🛒 YOUR ORDER";
            lblCartTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblCartTitle.ForeColor = Color.FromArgb(241, 196, 15);
            lblCartTitle.SetBounds(15, 15, 200, 30);

            Label lblCartCount = new Label();
            lblCartCount.Text = "0 items";
            lblCartCount.Font = new Font("Segoe UI", 9);
            lblCartCount.ForeColor = Color.Gray;
            lblCartCount.SetBounds(280, 20, 80, 25);
            lblCartCount.TextAlign = ContentAlignment.MiddleRight;
            lblCartCount.Name = "lblCartCount";
            cartHeader.Controls.Add(lblCartTitle);
            cartHeader.Controls.Add(lblCartCount);

            // Cart ListBox with Custom Style
            listCart = new ListBox();
            listCart.SetBounds(15, 85, 375, 300);
            listCart.Font = new Font("Segoe UI", 10);
            listCart.BackColor = Color.FromArgb(248, 249, 250);
            listCart.BorderStyle = BorderStyle.FixedSingle;
            listCart.ForeColor = Color.FromArgb(25, 35, 45);

            // Quantity Section
            Panel qtyPanel = new Panel();
            qtyPanel.SetBounds(15, 400, 375, 45);
            qtyPanel.BackColor = Color.FromArgb(248, 249, 250);

            Label lblQty = new Label();
            lblQty.Text = "Quantity:";
            lblQty.Font = new Font("Segoe UI", 10);
            lblQty.ForeColor = Color.FromArgb(25, 35, 45);
            lblQty.SetBounds(15, 12, 70, 25);

            txtQuantity = new TextBox();
            txtQuantity.Text = "1";
            txtQuantity.SetBounds(85, 8, 60, 30);
            txtQuantity.Font = new Font("Segoe UI", 10);
            txtQuantity.TextAlign = HorizontalAlignment.Center;
            txtQuantity.BackColor = Color.White;

            // Add Button with Icon
            btnAdd = new Button();
            btnAdd.Text = "+ Add to Cart";
            btnAdd.SetBounds(160, 6, 130, 35);
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.ForeColor = Color.White;
            btnAdd.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Click += BtnAdd_Click;

            qtyPanel.Controls.Add(lblQty);
            qtyPanel.Controls.Add(txtQuantity);
            qtyPanel.Controls.Add(btnAdd);

            // Total Section - Premium Card
            Panel totalPanel = new Panel();
            totalPanel.SetBounds(15, 455, 375, 100);
            totalPanel.BackColor = Color.FromArgb(25, 35, 45);

            Label lblTotalText = new Label();
            lblTotalText.Text = "TOTAL AMOUNT";
            lblTotalText.Font = new Font("Segoe UI", 10);
            lblTotalText.ForeColor = Color.FromArgb(200, 200, 200);
            lblTotalText.SetBounds(20, 15, 120, 25);

            lblTotal = new Label();
            lblTotal.Text = "₨ 0";
            lblTotal.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(241, 196, 15);
            lblTotal.SetBounds(20, 45, 200, 40);

            Label lblTaxInfo = new Label();
            lblTaxInfo.Text = "Including 5% GST";
            lblTaxInfo.Font = new Font("Segoe UI", 8);
            lblTaxInfo.ForeColor = Color.FromArgb(150, 150, 150);
            lblTaxInfo.SetBounds(250, 65, 100, 20);

            totalPanel.Controls.Add(lblTotalText);
            totalPanel.Controls.Add(lblTotal);
            totalPanel.Controls.Add(lblTaxInfo);

            // Bill Button - Premium Style
            btnBill = new Button();
            btnBill.Text = "💰 GENERATE BILL";
            btnBill.SetBounds(15, 570, 375, 55);
            btnBill.BackColor = Color.FromArgb(241, 196, 15);
            btnBill.ForeColor = Color.FromArgb(25, 35, 45);
            btnBill.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnBill.FlatStyle = FlatStyle.Flat;
            btnBill.Cursor = Cursors.Hand;
            btnBill.Click += BtnBill_Click;

            cartPanel.Controls.Add(cartHeader);
            cartPanel.Controls.Add(listCart);
            cartPanel.Controls.Add(qtyPanel);
            cartPanel.Controls.Add(totalPanel);
            cartPanel.Controls.Add(btnBill);

            // ========== FOOTER PANEL ==========
            footerPanel = new Panel();
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Height = 35;
            footerPanel.BackColor = Color.FromArgb(25, 35, 45);

            Label lblFooter = new Label();
            lblFooter.Text = "© 2024 Elite Cafe | Pakistan's Finest Cafe Experience | Follow us on Instagram @elitecafe";
            lblFooter.Font = new Font("Segoe UI", 8);
            lblFooter.ForeColor = Color.FromArgb(150, 150, 150);
            lblFooter.SetBounds(20, 8, 600, 20);
            lblFooter.TextAlign = ContentAlignment.MiddleLeft;

            footerPanel.Controls.Add(lblFooter);

            // Add all to form
            this.Controls.Add(contentPanel);
            this.Controls.Add(cartPanel);
            this.Controls.Add(sidePanel);
            this.Controls.Add(headerPanel);
            this.Controls.Add(footerPanel);
        }

        private void LoadMenuItems(List<Product> items)
        {
            menuFlow.Controls.Clear();

            foreach (var product in items)
            {
                // Modern Card Design
                Panel itemCard = new Panel();
                itemCard.Width = 270;
                itemCard.Height = 140;
                itemCard.BackColor = Color.White;
                itemCard.Margin = new Padding(0, 0, 15, 15);
                itemCard.Cursor = Cursors.Hand;
                itemCard.BorderStyle = BorderStyle.FixedSingle;

                // Icon Circle
                Panel iconPanel = new Panel();
                iconPanel.SetBounds(15, 15, 60, 60);
                iconPanel.BackColor = Color.FromArgb(241, 196, 15);
                iconPanel.BorderStyle = BorderStyle.None;

                Label lblIcon = new Label();
                lblIcon.Text = product.Icon;
                lblIcon.Font = new Font("Segoe UI", 28);
                lblIcon.ForeColor = Color.FromArgb(25, 35, 45);
                lblIcon.SetBounds(12, 10, 40, 40);
                lblIcon.TextAlign = ContentAlignment.MiddleCenter;
                iconPanel.Controls.Add(lblIcon);

                // Name
                Label lblName = new Label();
                lblName.Text = product.Name;
                lblName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                lblName.ForeColor = Color.FromArgb(25, 35, 45);
                lblName.SetBounds(85, 15, 170, 25);

                // Description
                Label lblDesc = new Label();
                lblDesc.Text = product.Description;
                lblDesc.Font = new Font("Segoe UI", 8);
                lblDesc.ForeColor = Color.Gray;
                lblDesc.SetBounds(85, 40, 170, 20);

                // Price - Pakistani Rupee
                Label lblPrice = new Label();
                lblPrice.Text = $"₨ {product.Price}";
                lblPrice.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                lblPrice.ForeColor = Color.FromArgb(46, 204, 113);
                lblPrice.SetBounds(85, 65, 100, 25);

                // Add Button
                Button btnBuy = new Button();
                btnBuy.Text = "Add +";
                btnBuy.SetBounds(190, 95, 65, 30);
                btnBuy.BackColor = Color.FromArgb(52, 152, 219);
                btnBuy.ForeColor = Color.White;
                btnBuy.FlatStyle = FlatStyle.Flat;
                btnBuy.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btnBuy.Cursor = Cursors.Hand;
                btnBuy.Tag = product;
                btnBuy.Click += (s, e) => QuickAddProduct(product);

                itemCard.Controls.Add(iconPanel);
                itemCard.Controls.Add(lblName);
                itemCard.Controls.Add(lblDesc);
                itemCard.Controls.Add(lblPrice);
                itemCard.Controls.Add(btnBuy);

                menuFlow.Controls.Add(itemCard);
            }
        }

        private void QuickAddProduct(Product product)
        {
            txtQuantity.Text = "1";

            var existing = cart.FirstOrDefault(c => c.ProductId == product.Id);
            if (existing != null)
            {
                existing.Quantity += 1;
            }
            else
            {
                cart.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    Icon = product.Icon
                });
            }

            UpdateCartDisplay();
            UpdateTotal();

            // Animation effect
            btnAdd.BackColor = Color.FromArgb(39, 174, 96);
            Timer timer = new Timer();
            timer.Interval = 200;
            timer.Tick += (s, e) => {
                btnAdd.BackColor = Color.FromArgb(46, 204, 113);
                timer.Stop();
            };
            timer.Start();

            MessageBox.Show($"✓ {product.Name} added to cart!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CategoryButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string category = btn.Tag.ToString();

            // Reset all buttons color
            foreach (Control ctrl in sidePanel.Controls)
            {
                if (ctrl is Button button && button != sidePanel.Controls[0])
                {
                    button.BackColor = Color.FromArgb(40, 50, 60);
                }
            }
            btn.BackColor = Color.FromArgb(241, 196, 15);
            btn.ForeColor = Color.FromArgb(25, 35, 45);

            if (category == "All Items")
            {
                LoadMenuItems(products);
            }
            else
            {
                var filtered = products.Where(p => p.Category == category).ToList();
                LoadMenuItems(filtered);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 1 || quantity > 50)
                {
                    MessageBox.Show("Please enter valid quantity (1-50)!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (products.Count > 0)
                {
                    var product = products[0];
                    var existing = cart.FirstOrDefault(c => c.ProductId == product.Id);
                    if (existing != null)
                    {
                        existing.Quantity += quantity;
                    }
                    else
                    {
                        cart.Add(new OrderItem
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Price = product.Price,
                            Quantity = quantity,
                            Icon = product.Icon
                        });
                    }

                    UpdateCartDisplay();
                    UpdateTotal();
                    MessageBox.Show($"✓ Added {quantity} {product.Name}!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void UpdateCartDisplay()
        {
            listCart.Items.Clear();
            int itemCount = 0;

            foreach (var item in cart)
            {
                decimal total = item.Price * item.Quantity;
                listCart.Items.Add($"{item.Icon}  {item.ProductName,-18} x{item.Quantity,2}  =  ₨ {total,6}");
                itemCount += item.Quantity;
            }

            if (cart.Count == 0)
            {
                listCart.Items.Add("═══════════════════════════════════");
                listCart.Items.Add("      Your cart is empty");
                listCart.Items.Add("   Add items from the menu");
                listCart.Items.Add("═══════════════════════════════════");
            }

            // Update cart count in header
            foreach (Control ctrl in cartPanel.Controls)
            {
                if (ctrl is Panel panel && panel.Controls.Find("lblCartCount", true).FirstOrDefault() is Label lblCount)
                {
                    lblCount.Text = $"{itemCount} items";
                }
            }
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (var item in cart)
            {
                total += item.Price * item.Quantity;
            }

            const decimal TAX = 0.05m;
            decimal grandTotal = total + (total * TAX);

            lblTotal.Text = $"₨ {grandTotal:F0}";
        }

        private void BtnBill_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Your cart is empty! Please add items first.",
                    "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = 0;
            foreach (var item in cart)
            {
                subtotal += item.Price * item.Quantity;
            }

            const decimal TAX = 0.05m;
            decimal tax = subtotal * TAX;
            decimal grandTotal = subtotal + tax;

            // Premium Bill Design
            string bill = "";
            bill += "╔════════════════════════════════════════════════════════╗\n";
            bill += "║                    ☕ ELITE CAFE ☕                     ║\n";
            bill += "║              Pakistan's Premium Cafe                   ║\n";
            bill += "╠════════════════════════════════════════════════════════╣\n";
            bill += "║                                                        ║\n";
            bill += $"║  Date: {DateTime.Now:dd/MM/yyyy hh:mm:ss tt}                    ║\n";
            bill += "║  Cashier: Admin                                        ║\n";
            bill += "║                                                        ║\n";
            bill += "║  Items:                                                ║\n";
            bill += "║                                                        ║\n";

            foreach (var item in cart)
            {
                decimal itemTotal = item.Price * item.Quantity;
                bill += $"║  {item.Icon} {item.ProductName,-20} x{item.Quantity,2} = ₨ {itemTotal,6} ║\n";
            }

            bill += "║                                                        ║\n";
            bill += "╠════════════════════════════════════════════════════════╣\n";
            bill += $"║  Subtotal:                                   ₨ {subtotal,7} ║\n";
            bill += $"║  GST (5%):                                   ₨ {tax,7} ║\n";
            bill += "╠════════════════════════════════════════════════════════╣\n";
            bill += $"║  GRAND TOTAL:                                ₨ {grandTotal,7} ║\n";
            bill += "╚════════════════════════════════════════════════════════╝\n\n";
            bill += "              Thank you for dining with us!              \n";
            bill += "              Follow us on Instagram @elitecafe          \n";
            bill += "              Visit again! 🇵🇰                            \n";

            MessageBox.Show(bill, "🧾 ELITE CAFE BILL",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult result = MessageBox.Show("Clear cart after bill?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                cart.Clear();
                UpdateCartDisplay();
                UpdateTotal();
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            cart.Clear();
            this.Close();
            LoginForm login = new LoginForm();
            login.Show();
        }
    }

    // Updated Product class with Description
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Icon { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        public Product(int id, string name, decimal price, string icon, string category, string description)
        {
            Id = id;
            Name = name;
            Price = price;
            Icon = icon;
            Category = category;
            Description = description;
        }
    }

    // OrderItem class
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Icon { get; set; }
        public decimal Discount { get; set; }
    }
}