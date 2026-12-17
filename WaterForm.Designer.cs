namespace SaglamliqProqrami
{
    partial class WaterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblSub = new Label();
            lblHeader = new Label();
            pnlWaterCard = new Panel();
            btnResetWater = new Button();
            btnAddWater = new Button();
            prgWater = new ProgressBar();
            lblWater = new Label();
            pnlHabitsCard = new Panel();
            clbHabits = new CheckedListBox();
            lblHabitsTitle = new Label();
            btnSaveReport = new Button();
            btnClose = new Button();
            pnlTop.SuspendLayout();
            pnlWaterCard.SuspendLayout();
            pnlHabitsCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(14, 165, 233);
            pnlTop.Controls.Add(lblSub);
            pnlTop.Controls.Add(lblHeader);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(500, 82);
            pnlTop.TabIndex = 4;
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.ForeColor = Color.FromArgb(224, 242, 254);
            lblSub.Location = new Point(27, 48);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(295, 17);
            lblSub.TabIndex = 0;
            lblSub.Text = "Gündəlik hədəf: 2000 ml su və 5 sağlamlıq vərdişi";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(24, 16);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(303, 30);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "💧  Su İzləyicisi və Vərdişlər";
            // 
            // pnlWaterCard
            // 
            pnlWaterCard.BackColor = Color.White;
            pnlWaterCard.Controls.Add(btnResetWater);
            pnlWaterCard.Controls.Add(btnAddWater);
            pnlWaterCard.Controls.Add(prgWater);
            pnlWaterCard.Controls.Add(lblWater);
            pnlWaterCard.Location = new Point(26, 102);
            pnlWaterCard.Name = "pnlWaterCard";
            pnlWaterCard.Size = new Size(448, 145);
            pnlWaterCard.TabIndex = 3;
            // 
            // btnResetWater
            // 
            btnResetWater.BackColor = Color.FromArgb(241, 245, 249);
            btnResetWater.Cursor = Cursors.Hand;
            btnResetWater.FlatAppearance.BorderSize = 0;
            btnResetWater.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            btnResetWater.FlatStyle = FlatStyle.Flat;
            btnResetWater.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetWater.ForeColor = Color.FromArgb(71, 85, 105);
            btnResetWater.Location = new Point(296, 90);
            btnResetWater.Name = "btnResetWater";
            btnResetWater.Size = new Size(130, 38);
            btnResetWater.TabIndex = 0;
            btnResetWater.Text = "Sıfırla";
            btnResetWater.UseVisualStyleBackColor = false;
            btnResetWater.Click += btnResetWater_Click;
            // 
            // btnAddWater
            // 
            btnAddWater.BackColor = Color.FromArgb(14, 165, 233);
            btnAddWater.Cursor = Cursors.Hand;
            btnAddWater.FlatAppearance.BorderSize = 0;
            btnAddWater.FlatAppearance.MouseOverBackColor = Color.FromArgb(2, 132, 199);
            btnAddWater.FlatStyle = FlatStyle.Flat;
            btnAddWater.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddWater.ForeColor = Color.White;
            btnAddWater.Location = new Point(22, 90);
            btnAddWater.Name = "btnAddWater";
            btnAddWater.Size = new Size(260, 38);
            btnAddWater.TabIndex = 1;
            btnAddWater.Text = "+ 1 Stəkan (250 ml)";
            btnAddWater.UseVisualStyleBackColor = false;
            btnAddWater.Click += btnAddWater_Click;
            // 
            // prgWater
            // 
            prgWater.Location = new Point(22, 50);
            prgWater.Maximum = 2000;
            prgWater.Name = "prgWater";
            prgWater.Size = new Size(404, 24);
            prgWater.TabIndex = 2;
            // 
            // lblWater
            // 
            lblWater.AutoSize = true;
            lblWater.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblWater.ForeColor = Color.FromArgb(2, 132, 199);
            lblWater.Location = new Point(22, 18);
            lblWater.Name = "lblWater";
            lblWater.Size = new Size(253, 20);
            lblWater.TabIndex = 3;
            lblWater.Text = "İçilən su: 0 ml / 2000 ml (0 stəkan)";
            // 
            // pnlHabitsCard
            // 
            pnlHabitsCard.BackColor = Color.White;
            pnlHabitsCard.Controls.Add(clbHabits);
            pnlHabitsCard.Controls.Add(lblHabitsTitle);
            pnlHabitsCard.Location = new Point(26, 265);
            pnlHabitsCard.Name = "pnlHabitsCard";
            pnlHabitsCard.Size = new Size(448, 195);
            pnlHabitsCard.TabIndex = 2;
            // 
            // clbHabits
            // 
            clbHabits.BorderStyle = BorderStyle.None;
            clbHabits.CheckOnClick = true;
            clbHabits.Font = new Font("Segoe UI", 10F);
            clbHabits.ForeColor = Color.FromArgb(51, 65, 85);
            clbHabits.Location = new Point(22, 48);
            clbHabits.Name = "clbHabits";
            clbHabits.Size = new Size(404, 120);
            clbHabits.TabIndex = 0;
            // 
            // lblHabitsTitle
            // 
            lblHabitsTitle.AutoSize = true;
            lblHabitsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHabitsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblHabitsTitle.Location = new Point(22, 16);
            lblHabitsTitle.Name = "lblHabitsTitle";
            lblHabitsTitle.Size = new Size(243, 20);
            lblHabitsTitle.TabIndex = 1;
            lblHabitsTitle.Text = "✔  Gündəlik Sağlamlıq Vərdişləri";
            // 
            // btnSaveReport
            // 
            btnSaveReport.BackColor = Color.FromArgb(16, 185, 129);
            btnSaveReport.Cursor = Cursors.Hand;
            btnSaveReport.FlatAppearance.BorderSize = 0;
            btnSaveReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            btnSaveReport.FlatStyle = FlatStyle.Flat;
            btnSaveReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveReport.ForeColor = Color.White;
            btnSaveReport.Location = new Point(26, 478);
            btnSaveReport.Name = "btnSaveReport";
            btnSaveReport.Size = new Size(260, 40);
            btnSaveReport.TabIndex = 1;
            btnSaveReport.Text = "📄 Tam Hesabatı Saxla (.txt)";
            btnSaveReport.UseVisualStyleBackColor = false;
            btnSaveReport.Click += btnSaveReport_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(15, 23, 42);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(304, 478);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(170, 40);
            btnClose.TabIndex = 0;
            btnClose.Text = "←  Əsas Menyu";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // WaterForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(500, 538);
            Controls.Add(btnClose);
            Controls.Add(btnSaveReport);
            Controls.Add(pnlHabitsCard);
            Controls.Add(pnlWaterCard);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "WaterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Su İzləyicisi və Vərdişlər";
            Load += WaterForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlWaterCard.ResumeLayout(false);
            pnlWaterCard.PerformLayout();
            pnlHabitsCard.ResumeLayout(false);
            pnlHabitsCard.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop, pnlWaterCard, pnlHabitsCard;
        private System.Windows.Forms.Label lblHeader, lblSub, lblWater, lblHabitsTitle;
        private System.Windows.Forms.ProgressBar prgWater;
        private System.Windows.Forms.CheckedListBox clbHabits;
        private System.Windows.Forms.Button btnAddWater, btnResetWater, btnSaveReport, btnClose;
    }
}