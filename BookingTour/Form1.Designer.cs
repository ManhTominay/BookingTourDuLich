namespace BookingTour
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.flpHeaderTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblHeading = new System.Windows.Forms.Label();
            this.pnlSearchOuter = new System.Windows.Forms.Panel();
            this.tlpSearch = new System.Windows.Forms.TableLayoutPanel();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.flpMainContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHeader.SuspendLayout();
            this.flpHeaderTop.SuspendLayout();
            this.pnlSearchOuter.SuspendLayout();
            this.tlpSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(53)))), ((int)(((byte)(128)))));
            this.pnlHeader.Controls.Add(this.flpHeaderTop);
            this.pnlHeader.Controls.Add(this.lblHeading);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1300, 150);
            this.pnlHeader.TabIndex = 2;
            // 
            // flpHeaderTop
            // 
            this.flpHeaderTop.BackColor = System.Drawing.Color.Transparent;
            this.flpHeaderTop.Controls.Add(this.lblBrand);
            this.flpHeaderTop.Controls.Add(this.btnRegister);
            this.flpHeaderTop.Controls.Add(this.btnLogin);
            this.flpHeaderTop.Location = new System.Drawing.Point(60, 25);
            this.flpHeaderTop.Name = "flpHeaderTop";
            this.flpHeaderTop.Size = new System.Drawing.Size(1200, 50);
            this.flpHeaderTop.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(0, 0, 30, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(232, 40);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "Booking.com";
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(108)))), ((int)(((byte)(228)))));
            this.btnRegister.Location = new System.Drawing.Point(962, 5);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(700, 5, 10, 0);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(100, 35);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "Đăng ký";
            this.btnRegister.UseVisualStyleBackColor = false;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(108)))), ((int)(((byte)(228)))));
            this.btnLogin.Location = new System.Drawing.Point(1072, 5);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(100, 35);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Location = new System.Drawing.Point(60, 75);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(449, 54);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Tìm chỗ nghỉ tiếp theo";
            // 
            // pnlSearchOuter
            // 
            this.pnlSearchOuter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSearchOuter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(183)))), ((int)(((byte)(0)))));
            this.pnlSearchOuter.Controls.Add(this.tlpSearch);
            this.pnlSearchOuter.Location = new System.Drawing.Point(65, 165);
            this.pnlSearchOuter.Name = "pnlSearchOuter";
            this.pnlSearchOuter.Padding = new System.Windows.Forms.Padding(3);
            this.pnlSearchOuter.Size = new System.Drawing.Size(1170, 60);
            this.pnlSearchOuter.TabIndex = 1;
            // 
            // tlpSearch
            // 
            this.tlpSearch.BackColor = System.Drawing.Color.White;
            this.tlpSearch.ColumnCount = 2;
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 88F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tlpSearch.Controls.Add(this.txtLocation, 0, 0);
            this.tlpSearch.Controls.Add(this.btnSearch, 1, 0);
            this.tlpSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSearch.Location = new System.Drawing.Point(3, 3);
            this.tlpSearch.Name = "tlpSearch";
            this.tlpSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpSearch.Size = new System.Drawing.Size(1164, 54);
            this.tlpSearch.TabIndex = 0;
            // 
            // txtLocation
            // 
            this.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtLocation.Location = new System.Drawing.Point(15, 12);
            this.txtLocation.Margin = new System.Windows.Forms.Padding(15, 12, 3, 3);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(1006, 32);
            this.txtLocation.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(108)))), ((int)(((byte)(228)))));
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(1027, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(134, 48);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Tìm";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // flpMainContainer
            // 
            this.flpMainContainer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMainContainer.AutoSize = true;
            this.flpMainContainer.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMainContainer.Location = new System.Drawing.Point(65, 250);
            this.flpMainContainer.Name = "flpMainContainer";
            this.flpMainContainer.Padding = new System.Windows.Forms.Padding(0, 0, 0, 100);
            this.flpMainContainer.Size = new System.Drawing.Size(200, 100);
            this.flpMainContainer.TabIndex = 0;
            this.flpMainContainer.WrapContents = false;
            // 
            // Form1
            // 
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1300, 850);
            this.Controls.Add(this.flpMainContainer);
            this.Controls.Add(this.pnlSearchOuter);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Form1";
            this.Text = "Booking.com - Tour Booking System";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.flpHeaderTop.ResumeLayout(false);
            this.flpHeaderTop.PerformLayout();
            this.pnlSearchOuter.ResumeLayout(false);
            this.tlpSearch.ResumeLayout(false);
            this.tlpSearch.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.FlowLayoutPanel flpHeaderTop;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Panel pnlSearchOuter;
        private System.Windows.Forms.TableLayoutPanel tlpSearch;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.FlowLayoutPanel flpMainContainer;
    }
}