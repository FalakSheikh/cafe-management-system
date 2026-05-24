using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CafeSystemFinal
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Label lblError;
        private Panel leftPanel;
        private Panel rightPanel;
        private Timer timer;
        private Label lblDateTime;

        private const string VALID_USERNAME = "admin";
        private const string VALID_PASSWORD = "admin123";
        private static int loginAttempts = 0;
        private const int MAX_LOGIN_ATTEMPTS = 3;

        public LoginForm()
        {
            this.Text = "";
            this.Width = 900;
            this.Height = 550;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            SetupPremiumLoginUI();
            StartDateTimeTimer();

            // Drag move for borderless form
            this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { NativeMethods.ReleaseCapture(); NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0); } };
        }

        private void StartDateTimeTimer()
        {
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) => {
                lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  |  hh:mm:ss tt");
            };
            timer.Start();
        }

        private void SetupPremiumLoginUI()
        {
            // ========== LEFT PANEL (Branding Side) ==========
            leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;
            leftPanel.BackColor = Color.FromArgb(25, 35, 45);

            // Logo Circle
            Panel logoCircle = new Panel();
            logoCircle.Size = new Size(100, 100);
            logoCircle.Location = new Point(140, 80);
            logoCircle.BackColor = Color.FromArgb(241, 196, 15);
            logoCircle.BorderStyle = BorderStyle.None;

            Label logoIcon = new Label();
            logoIcon.Text = "☕";
            logoIcon.Font = new Font("Segoe UI", 48, FontStyle.Bold);
            logoIcon.ForeColor = Color.FromArgb(25, 35, 45);
            logoIcon.Size = new Size(60, 60);
            logoIcon.Location = new Point(20, 20);
            logoIcon.TextAlign = ContentAlignment.MiddleCenter;
            logoCircle.Controls.Add(logoIcon);

            // Brand Name
            Label lblBrand = new Label();
            lblBrand.Text = "CAFE SYSTEM";
            lblBrand.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(241, 196, 15);
            lblBrand.Size = new Size(300, 40);
            lblBrand.Location = new Point(40, 200);
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;

            // Tagline
            Label lblTagline = new Label();
            lblTagline.Text = "Premium Quality • Best Service";
            lblTagline.Font = new Font("Segoe UI", 10);
            lblTagline.ForeColor = Color.FromArgb(180, 180, 180);
            lblTagline.Size = new Size(300, 25);
            lblTagline.Location = new Point(40, 240);
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;

            // Decorative Line
            Panel line = new Panel();
            line.Size = new Size(60, 3);
            line.Location = new Point(160, 280);
            line.BackColor = Color.FromArgb(241, 196, 15);

            // Features
            string[] features = { "✓ Fresh Food", "✓ Fast Service", "✓ Best Price", "✓ Hygienic" };
            int yPos = 320;
            foreach (string feature in features)
            {
                Label lblFeature = new Label();
                lblFeature.Text = feature;
                lblFeature.Font = new Font("Segoe UI", 10);
                lblFeature.ForeColor = Color.FromArgb(200, 200, 200);
                lblFeature.Size = new Size(300, 30);
                lblFeature.Location = new Point(40, yPos);
                lblFeature.TextAlign = ContentAlignment.MiddleCenter;
                leftPanel.Controls.Add(lblFeature);
                yPos += 35;
            }

            leftPanel.Controls.Add(logoCircle);
            leftPanel.Controls.Add(lblBrand);
            leftPanel.Controls.Add(lblTagline);
            leftPanel.Controls.Add(line);

            // ========== RIGHT PANEL (Login Form) ==========
            rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.BackColor = Color.White;

            // Close Button
            Button btnClose = new Button();
            btnClose.Text = "✕";
            btnClose.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnClose.ForeColor = Color.Gray;
            btnClose.BackColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Size = new Size(35, 35);
            btnClose.Location = new Point(470, 10);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => Application.Exit();

            // Welcome Text
            Label lblWelcome = new Label();
            lblWelcome.Text = "Welcome Back!";
            lblWelcome.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(25, 35, 45);
            lblWelcome.Size = new Size(400, 50);
            lblWelcome.Location = new Point(70, 60);

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Sign in to your account";
            lblSubtitle.Font = new Font("Segoe UI", 11);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Size = new Size(400, 30);
            lblSubtitle.Location = new Point(70, 110);

            // Date/Time
            lblDateTime = new Label();
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  |  hh:mm:ss tt");
            lblDateTime.Font = new Font("Segoe UI", 9);
            lblDateTime.ForeColor = Color.FromArgb(150, 150, 150);
            lblDateTime.Size = new Size(400, 25);
            lblDateTime.Location = new Point(70, 145);

            // Username Field with Icon
            Panel userPanel = new Panel();
            userPanel.Size = new Size(380, 50);
            userPanel.Location = new Point(70, 200);
            userPanel.BackColor = Color.FromArgb(248, 249, 250);
            userPanel.BorderStyle = BorderStyle.FixedSingle;

            Label userIcon = new Label();
            userIcon.Text = "👤";
            userIcon.Font = new Font("Segoe UI", 14);
            userIcon.Size = new Size(40, 48);
            userIcon.Location = new Point(5, 0);
            userIcon.TextAlign = ContentAlignment.MiddleCenter;

            txtUsername = new TextBox();
            txtUsername.Size = new Size(320, 48);
            txtUsername.Location = new Point(45, 0);
            txtUsername.Font = new Font("Segoe UI", 11);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.BackColor = Color.FromArgb(248, 249, 250);
            txtUsername.Text = "admin";

            userPanel.Controls.Add(userIcon);
            userPanel.Controls.Add(txtUsername);

            // Password Field with Icon
            Panel passPanel = new Panel();
            passPanel.Size = new Size(380, 50);
            passPanel.Location = new Point(70, 265);
            passPanel.BackColor = Color.FromArgb(248, 249, 250);
            passPanel.BorderStyle = BorderStyle.FixedSingle;

            Label passIcon = new Label();
            passIcon.Text = "🔒";
            passIcon.Font = new Font("Segoe UI", 14);
            passIcon.Size = new Size(40, 48);
            passIcon.Location = new Point(5, 0);
            passIcon.TextAlign = ContentAlignment.MiddleCenter;

            txtPassword = new TextBox();
            txtPassword.Size = new Size(320, 48);
            txtPassword.Location = new Point(45, 0);
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.BackColor = Color.FromArgb(248, 249, 250);
            txtPassword.PasswordChar = '*';
            txtPassword.Text = "admin123";

            passPanel.Controls.Add(passIcon);
            passPanel.Controls.Add(txtPassword);

            // Error Label
            lblError = new Label();
            lblError.Text = "";
            lblError.Font = new Font("Segoe UI", 9);
            lblError.ForeColor = Color.FromArgb(231, 76, 60);
            lblError.Size = new Size(380, 25);
            lblError.Location = new Point(70, 325);

            // Login Button (Gradient)
            btnLogin = new Button();
            btnLogin.Text = "SIGN IN";
            btnLogin.Size = new Size(380, 50);
            btnLogin.Location = new Point(70, 365);
            btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            // Exit Button (Outline)
            btnExit = new Button();
            btnExit.Text = "EXIT";
            btnExit.Size = new Size(380, 45);
            btnExit.Location = new Point(70, 425);
            btnExit.BackColor = Color.White;
            btnExit.ForeColor = Color.FromArgb(231, 76, 60);
            btnExit.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(231, 76, 60);
            btnExit.FlatAppearance.BorderSize = 2;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += (s, e) => Application.Exit();

            // Demo Credentials Card
            Panel demoPanel = new Panel();
            demoPanel.Size = new Size(380, 50);
            demoPanel.Location = new Point(70, 485);
            demoPanel.BackColor = Color.FromArgb(241, 196, 15);

            Label lblDemo = new Label();
            lblDemo.Text = "📝 Demo: admin  /  admin123";
            lblDemo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDemo.ForeColor = Color.FromArgb(25, 35, 45);
            lblDemo.Size = new Size(380, 50);
            lblDemo.Location = new Point(0, 0);
            lblDemo.TextAlign = ContentAlignment.MiddleCenter;
            demoPanel.Controls.Add(lblDemo);

            rightPanel.Controls.Add(btnClose);
            rightPanel.Controls.Add(lblWelcome);
            rightPanel.Controls.Add(lblSubtitle);
            rightPanel.Controls.Add(lblDateTime);
            rightPanel.Controls.Add(userPanel);
            rightPanel.Controls.Add(passPanel);
            rightPanel.Controls.Add(lblError);
            rightPanel.Controls.Add(btnLogin);
            rightPanel.Controls.Add(btnExit);
            rightPanel.Controls.Add(demoPanel);

            // ========== ADD TO FORM ==========
            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblError.Text = "❌ Please enter username!";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "❌ Please enter password!";
                return;
            }

            if (loginAttempts >= MAX_LOGIN_ATTEMPTS)
            {
                MessageBox.Show("Too many failed attempts!", "Security Alert");
                Application.Exit();
                return;
            }

            if (txtUsername.Text == VALID_USERNAME && txtPassword.Text == VALID_PASSWORD)
            {
                // Animate button
                btnLogin.BackColor = Color.FromArgb(39, 174, 96);

                Timer t = new Timer();
                t.Interval = 500;
                t.Tick += (s, args) => {
                    t.Stop();
                    MainForm main = new MainForm();
                    main.Show();
                    this.Hide();
                };
                t.Start();
            }
            else
            {
                loginAttempts++;
                lblError.Text = $"❌ Invalid credentials! {MAX_LOGIN_ATTEMPTS - loginAttempts} attempts left";
                txtPassword.Text = "";
                txtPassword.Focus();

                // Shake animation
                int x = this.Location.X;
                for (int i = 0; i < 5; i++)
                {
                    this.Location = new Point(x + 10, this.Location.Y);
                    System.Threading.Thread.Sleep(30);
                    this.Location = new Point(x - 10, this.Location.Y);
                    System.Threading.Thread.Sleep(30);
                    this.Location = new Point(x, this.Location.Y);
                }
            }
        }
    }

    // Native methods for borderless form drag
    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
    }
}