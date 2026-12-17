namespace SaglamliqProqrami
{
    partial class BmiForm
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
            pnlBody = new Panel();
            cmbGender = new ComboBox();
            lblGender = new Label();
            txtAge = new TextBox();
            lblAge = new Label();
            btnClear = new Button();
            btnCalculate = new Button();
            txtWeight = new TextBox();
            lblWeight = new Label();
            txtHeight = new TextBox();
            lblHeight = new Label();
            pnlResult = new Panel();
            lblResult = new Label();
            pnlResultStripe = new Panel();
            btnClose = new Button();
            pnlTop.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlResult.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(16, 185, 129);
            pnlTop.Controls.Add(lblSub);
            pnlTop.Controls.Add(lblHeader);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(460, 82);
            pnlTop.TabIndex = 3;
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.ForeColor = Color.FromArgb(209, 250, 229);
            lblSub.Location = new Point(27, 48);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(269, 17);
            lblSub.TabIndex = 0;
            lblSub.Text = "BKİ, ideal çəki aralığı və günlük kalori ehtiyacı";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(24, 16);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(280, 30);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "⚖  BKİ və Kalori Norması";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(cmbGender);
            pnlBody.Controls.Add(lblGender);
            pnlBody.Controls.Add(txtAge);
            pnlBody.Controls.Add(lblAge);
            pnlBody.Controls.Add(btnClear);
            pnlBody.Controls.Add(btnCalculate);
            pnlBody.Controls.Add(txtWeight);
            pnlBody.Controls.Add(lblWeight);
            pnlBody.Controls.Add(txtHeight);
            pnlBody.Controls.Add(lblHeight);
            pnlBody.Location = new Point(26, 102);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(408, 240);
            pnlBody.TabIndex = 2;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Font = new Font("Segoe UI", 11F);
            cmbGender.Items.AddRange(new object[] { "Kişi", "Qadın" });
            cmbGender.Location = new Point(214, 110);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(168, 28);
            cmbGender.TabIndex = 0;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGender.ForeColor = Color.FromArgb(51, 65, 85);
            lblGender.Location = new Point(214, 88);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(34, 17);
            lblGender.TabIndex = 1;
            lblGender.Text = "Cins";
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.FromArgb(248, 250, 252);
            txtAge.BorderStyle = BorderStyle.FixedSingle;
            txtAge.Font = new Font("Segoe UI", 11.5F);
            txtAge.Location = new Point(24, 110);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(168, 28);
            txtAge.TabIndex = 2;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAge.ForeColor = Color.FromArgb(51, 65, 85);
            lblAge.Location = new Point(24, 88);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(28, 17);
            lblAge.TabIndex = 3;
            lblAge.Text = "Yaş";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(241, 245, 249);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(71, 85, 105);
            btnClear.Location = new Point(268, 166);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(114, 44);
            btnClear.TabIndex = 4;
            btnClear.Text = "Təmizlə";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(16, 185, 129);
            btnCalculate.Cursor = Cursors.Hand;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(24, 166);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(230, 44);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Hesabla";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtWeight
            // 
            txtWeight.BackColor = Color.FromArgb(248, 250, 252);
            txtWeight.BorderStyle = BorderStyle.FixedSingle;
            txtWeight.Font = new Font("Segoe UI", 11.5F);
            txtWeight.Location = new Point(214, 44);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(168, 28);
            txtWeight.TabIndex = 6;
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWeight.ForeColor = Color.FromArgb(51, 65, 85);
            lblWeight.Location = new Point(214, 22);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(63, 17);
            lblWeight.TabIndex = 7;
            lblWeight.Text = "Çəki (kq)";
            // 
            // txtHeight
            // 
            txtHeight.BackColor = Color.FromArgb(248, 250, 252);
            txtHeight.BorderStyle = BorderStyle.FixedSingle;
            txtHeight.Font = new Font("Segoe UI", 11.5F);
            txtHeight.Location = new Point(24, 44);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(168, 28);
            txtHeight.TabIndex = 8;
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHeight.ForeColor = Color.FromArgb(51, 65, 85);
            lblHeight.Location = new Point(24, 22);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(63, 17);
            lblHeight.TabIndex = 9;
            lblHeight.Text = "Boy (sm)";
            // 
            // pnlResult
            // 
            pnlResult.BackColor = Color.White;
            pnlResult.Controls.Add(lblResult);
            pnlResult.Controls.Add(pnlResultStripe);
            pnlResult.Location = new Point(26, 360);
            pnlResult.Name = "pnlResult";
            pnlResult.Size = new Size(408, 100);
            pnlResult.TabIndex = 1;
            // 
            // lblResult
            // 
            lblResult.Dock = DockStyle.Fill;
            lblResult.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblResult.ForeColor = Color.FromArgb(100, 116, 139);
            lblResult.Location = new Point(6, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(402, 100);
            lblResult.TabIndex = 0;
            lblResult.Text = "Nəticə burada görünəcək";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlResultStripe
            // 
            pnlResultStripe.BackColor = Color.FromArgb(148, 163, 184);
            pnlResultStripe.Dock = DockStyle.Left;
            pnlResultStripe.Location = new Point(0, 0);
            pnlResultStripe.Name = "pnlResultStripe";
            pnlResultStripe.Size = new Size(6, 100);
            pnlResultStripe.TabIndex = 1;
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
            btnClose.Location = new Point(155, 478);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 36);
            btnClose.TabIndex = 0;
            btnClose.Text = "←  Əsas Menyu";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // BmiForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(460, 534);
            Controls.Add(btnClose);
            Controls.Add(pnlResult);
            Controls.Add(pnlBody);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "BmiForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BKİ və Kalori Kalkulyatoru";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlResult.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop, pnlBody, pnlResult, pnlResultStripe;
        private System.Windows.Forms.Label lblHeader, lblSub, lblHeight, lblWeight, lblAge, lblGender, lblResult;
        private System.Windows.Forms.TextBox txtHeight, txtWeight, txtAge;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Button btnCalculate, btnClear, btnClose;
    }
}