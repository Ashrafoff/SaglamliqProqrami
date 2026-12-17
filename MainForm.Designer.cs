namespace SaglamliqProqrami
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblDate = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblBadge = new Label();
            pnlHeaderAccent = new Panel();
            pnlStats = new Panel();
            lblStatSummary = new Label();
            pnlStatsAccent = new Panel();
            pnlCardBmi = new Panel();
            btnOpenBmi = new Button();
            lblBmiDesc = new Label();
            lblBmiTitle = new Label();
            lblBmiIcon = new Label();
            pnlCardBmiTop = new Panel();
            pnlCardWater = new Panel();
            btnOpenWater = new Button();
            lblWaterDesc = new Label();
            lblWaterTitle = new Label();
            lblWaterIcon = new Label();
            pnlCardWaterTop = new Panel();
            btnExit = new Button();
            pnlHeader.SuspendLayout();
            pnlStats.SuspendLayout();
            pnlCardBmi.SuspendLayout();
            pnlCardWater.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(lblDate);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblBadge);
            pnlHeader.Controls.Add(pnlHeaderAccent);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(720, 125);
            pnlHeader.TabIndex = 4;
            // 
            // lblDate
            // 
            lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(203, 213, 225);
            lblDate.Location = new Point(585, 22);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(72, 17);
            lblDate.TabIndex = 0;
            lblDate.Text = "00.00.0000";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(34, 86);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(463, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "BKİ, ideal çəki, kalori norması, su balansı və vərdişlərin vahid idarəetmə paneli.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 46);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(403, 38);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Gündəlik Sağlamlıq Proqramı";
            // 
            // lblBadge
            // 
            lblBadge.AutoSize = true;
            lblBadge.BackColor = Color.FromArgb(6, 78, 59);
            lblBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblBadge.ForeColor = Color.FromArgb(110, 231, 183);
            lblBadge.Location = new Point(34, 18);
            lblBadge.Name = "lblBadge";
            lblBadge.Padding = new Padding(8, 3, 8, 3);
            lblBadge.Size = new Size(143, 21);
            lblBadge.TabIndex = 3;
            lblBadge.Text = "SAĞLAMLIQ & BALANS";
            // 
            // pnlHeaderAccent
            // 
            pnlHeaderAccent.BackColor = Color.FromArgb(16, 185, 129);
            pnlHeaderAccent.Dock = DockStyle.Bottom;
            pnlHeaderAccent.Location = new Point(0, 121);
            pnlHeaderAccent.Name = "pnlHeaderAccent";
            pnlHeaderAccent.Size = new Size(720, 4);
            pnlHeaderAccent.TabIndex = 4;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.White;
            pnlStats.Controls.Add(lblStatSummary);
            pnlStats.Controls.Add(pnlStatsAccent);
            pnlStats.Location = new Point(34, 146);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(652, 50);
            pnlStats.TabIndex = 3;
            // 
            // lblStatSummary
            // 
            lblStatSummary.Dock = DockStyle.Fill;
            lblStatSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblStatSummary.ForeColor = Color.FromArgb(30, 41, 59);
            lblStatSummary.Location = new Point(5, 0);
            lblStatSummary.Name = "lblStatSummary";
            lblStatSummary.Size = new Size(647, 50);
            lblStatSummary.TabIndex = 0;
            lblStatSummary.Text = "BKİ: Hesablanmayıb   |   Kalori: —   |   Su: 0 / 2000 ml";
            lblStatSummary.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStatsAccent
            // 
            pnlStatsAccent.BackColor = Color.FromArgb(15, 23, 42);
            pnlStatsAccent.Dock = DockStyle.Left;
            pnlStatsAccent.Location = new Point(0, 0);
            pnlStatsAccent.Name = "pnlStatsAccent";
            pnlStatsAccent.Size = new Size(5, 50);
            pnlStatsAccent.TabIndex = 1;
            // 
            // pnlCardBmi
            // 
            pnlCardBmi.BackColor = Color.White;
            pnlCardBmi.Controls.Add(btnOpenBmi);
            pnlCardBmi.Controls.Add(lblBmiDesc);
            pnlCardBmi.Controls.Add(lblBmiTitle);
            pnlCardBmi.Controls.Add(lblBmiIcon);
            pnlCardBmi.Controls.Add(pnlCardBmiTop);
            pnlCardBmi.Location = new Point(34, 218);
            pnlCardBmi.Name = "pnlCardBmi";
            pnlCardBmi.Size = new Size(312, 224);
            pnlCardBmi.TabIndex = 2;
            // 
            // btnOpenBmi
            // 
            btnOpenBmi.BackColor = Color.FromArgb(16, 185, 129);
            btnOpenBmi.Cursor = Cursors.Hand;
            btnOpenBmi.FlatAppearance.BorderSize = 0;
            btnOpenBmi.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            btnOpenBmi.FlatStyle = FlatStyle.Flat;
            btnOpenBmi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpenBmi.ForeColor = Color.White;
            btnOpenBmi.Location = new Point(24, 168);
            btnOpenBmi.Name = "btnOpenBmi";
            btnOpenBmi.Size = new Size(264, 38);
            btnOpenBmi.TabIndex = 0;
            btnOpenBmi.Text = "Bölməni Aç  →";
            btnOpenBmi.UseVisualStyleBackColor = false;
            btnOpenBmi.Click += btnOpenBmi_Click;
            // 
            // lblBmiDesc
            // 
            lblBmiDesc.Font = new Font("Segoe UI", 9.5F);
            lblBmiDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblBmiDesc.Location = new Point(24, 126);
            lblBmiDesc.Name = "lblBmiDesc";
            lblBmiDesc.Size = new Size(264, 38);
            lblBmiDesc.TabIndex = 1;
            lblBmiDesc.Text = "BKİ, ideal çəki aralığı və günlük kalori ehtiyacınızı hesablayın.";
            // 
            // lblBmiTitle
            // 
            lblBmiTitle.AutoSize = true;
            lblBmiTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblBmiTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblBmiTitle.Location = new Point(24, 96);
            lblBmiTitle.Name = "lblBmiTitle";
            lblBmiTitle.Size = new Size(178, 25);
            lblBmiTitle.TabIndex = 2;
            lblBmiTitle.Text = "BKİ & Kalori Norması";
            // 
            // lblBmiIcon
            // 
            lblBmiIcon.BackColor = Color.FromArgb(236, 253, 245);
            lblBmiIcon.Font = new Font("Segoe UI", 22F);
            lblBmiIcon.ForeColor = Color.FromArgb(5, 150, 105);
            lblBmiIcon.Location = new Point(24, 24);
            lblBmiIcon.Name = "lblBmiIcon";
            lblBmiIcon.Size = new Size(58, 58);
            lblBmiIcon.TabIndex = 3;
            lblBmiIcon.Text = "⚖";
            lblBmiIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlCardBmiTop
            // 
            pnlCardBmiTop.BackColor = Color.FromArgb(16, 185, 129);
            pnlCardBmiTop.Dock = DockStyle.Top;
            pnlCardBmiTop.Location = new Point(0, 0);
            pnlCardBmiTop.Name = "pnlCardBmiTop";
            pnlCardBmiTop.Size = new Size(312, 5);
            pnlCardBmiTop.TabIndex = 4;
            // 
            // pnlCardWater
            // 
            pnlCardWater.BackColor = Color.White;
            pnlCardWater.Controls.Add(btnOpenWater);
            pnlCardWater.Controls.Add(lblWaterDesc);
            pnlCardWater.Controls.Add(lblWaterTitle);
            pnlCardWater.Controls.Add(lblWaterIcon);
            pnlCardWater.Controls.Add(pnlCardWaterTop);
            pnlCardWater.Location = new Point(374, 218);
            pnlCardWater.Name = "pnlCardWater";
            pnlCardWater.Size = new Size(312, 224);
            pnlCardWater.TabIndex = 1;
            // 
            // btnOpenWater
            // 
            btnOpenWater.BackColor = Color.FromArgb(14, 165, 233);
            btnOpenWater.Cursor = Cursors.Hand;
            btnOpenWater.FlatAppearance.BorderSize = 0;
            btnOpenWater.FlatAppearance.MouseOverBackColor = Color.FromArgb(2, 132, 199);
            btnOpenWater.FlatStyle = FlatStyle.Flat;
            btnOpenWater.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpenWater.ForeColor = Color.White;
            btnOpenWater.Location = new Point(24, 168);
            btnOpenWater.Name = "btnOpenWater";
            btnOpenWater.Size = new Size(264, 38);
            btnOpenWater.TabIndex = 0;
            btnOpenWater.Text = "Bölməni Aç  →";
            btnOpenWater.UseVisualStyleBackColor = false;
            btnOpenWater.Click += btnOpenWater_Click;
            // 
            // lblWaterDesc
            // 
            lblWaterDesc.Font = new Font("Segoe UI", 9.5F);
            lblWaterDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblWaterDesc.Location = new Point(24, 126);
            lblWaterDesc.Name = "lblWaterDesc";
            lblWaterDesc.Size = new Size(264, 38);
            lblWaterDesc.TabIndex = 1;
            lblWaterDesc.Text = "Su balansını izləyin, vərdişləri qeyd edin və hesabat çıxarın.";
            // 
            // lblWaterTitle
            // 
            lblWaterTitle.AutoSize = true;
            lblWaterTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblWaterTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblWaterTitle.Location = new Point(24, 96);
            lblWaterTitle.Name = "lblWaterTitle";
            lblWaterTitle.Size = new Size(118, 25);
            lblWaterTitle.TabIndex = 2;
            lblWaterTitle.Text = "Su & Vərdişlər";
            // 
            // lblWaterIcon
            // 
            lblWaterIcon.BackColor = Color.FromArgb(224, 242, 254);
            lblWaterIcon.Font = new Font("Segoe UI", 22F);
            lblWaterIcon.ForeColor = Color.FromArgb(2, 132, 199);
            lblWaterIcon.Location = new Point(24, 24);
            lblWaterIcon.Name = "lblWaterIcon";
            lblWaterIcon.Size = new Size(58, 58);
            lblWaterIcon.TabIndex = 3;
            lblWaterIcon.Text = "💧";
            lblWaterIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlCardWaterTop
            // 
            pnlCardWaterTop.BackColor = Color.FromArgb(14, 165, 233);
            pnlCardWaterTop.Dock = DockStyle.Top;
            pnlCardWaterTop.Location = new Point(0, 0);
            pnlCardWaterTop.Name = "pnlCardWaterTop";
            pnlCardWaterTop.Size = new Size(312, 5);
            pnlCardWaterTop.TabIndex = 4;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(226, 232, 240);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 202, 202);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(51, 65, 85);
            btnExit.Location = new Point(275, 462);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(170, 36);
            btnExit.TabIndex = 0;
            btnExit.Text = "Proqramdan Çıxış";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(720, 518);
            Controls.Add(btnExit);
            Controls.Add(pnlCardWater);
            Controls.Add(pnlCardBmi);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gündəlik Sağlamlıq Proqramı";
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStats.ResumeLayout(false);
            pnlCardBmi.ResumeLayout(false);
            pnlCardBmi.PerformLayout();
            pnlCardWater.ResumeLayout(false);
            pnlCardWater.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader, pnlHeaderAccent, pnlStats, pnlStatsAccent;
        private System.Windows.Forms.Label lblBadge, lblTitle, lblSubtitle, lblDate, lblStatSummary;
        private System.Windows.Forms.Panel pnlCardBmi, pnlCardBmiTop;
        private System.Windows.Forms.Label lblBmiIcon, lblBmiTitle, lblBmiDesc;
        private System.Windows.Forms.Button btnOpenBmi;
        private System.Windows.Forms.Panel pnlCardWater, pnlCardWaterTop;
        private System.Windows.Forms.Label lblWaterIcon, lblWaterTitle, lblWaterDesc;
        private System.Windows.Forms.Button btnOpenWater;
        private System.Windows.Forms.Button btnExit;
    }
}