namespace Lab10
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── оголошення ─────────────────────────────────────────
            this.tableMain   = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCol1     = new System.Windows.Forms.Panel();
            this.pnlCol2     = new System.Windows.Forms.Panel();
            this.pnlCol3     = new System.Windows.Forms.Panel();
            this.pnlBottom   = new System.Windows.Forms.Panel();

            // RTB
            this.rtbDes      = new System.Windows.Forms.RichTextBox();
            this.rtbSnefru   = new System.Windows.Forms.RichTextBox();
            this.rtbKnapsack = new System.Windows.Forms.RichTextBox();

            // Labels
            this.lblTitle1   = new System.Windows.Forms.Label();
            this.lblTitle2   = new System.Windows.Forms.Label();
            this.lblTitle3   = new System.Windows.Forms.Label();
            this.lblStatus1  = new System.Windows.Forms.Label();
            this.lblStatus2  = new System.Windows.Forms.Label();
            this.lblStatus3  = new System.Windows.Forms.Label();

            // Buttons
            this.btnStart1   = new System.Windows.Forms.Button();
            this.btnStop1    = new System.Windows.Forms.Button();
            this.btnClear1   = new System.Windows.Forms.Button();
            this.btnStart2   = new System.Windows.Forms.Button();
            this.btnStop2    = new System.Windows.Forms.Button();
            this.btnClear2   = new System.Windows.Forms.Button();
            this.btnStart3   = new System.Windows.Forms.Button();
            this.btnStop3    = new System.Windows.Forms.Button();
            this.btnClear3   = new System.Windows.Forms.Button();
            this.btnStartAll = new System.Windows.Forms.Button();
            this.btnStopAll  = new System.Windows.Forms.Button();

            this.tableMain.SuspendLayout();
            this.SuspendLayout();

            // ── helper: style button ───────────────────────────────
            System.Action<System.Windows.Forms.Button, string, System.Drawing.Color> SB =
                (b, t, c) =>
                {
                    b.Text      = t;
                    b.BackColor = c;
                    b.ForeColor = System.Drawing.Color.White;
                    b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                    b.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(50, 50, 50);
                    b.Font      = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
                    b.Height    = 28;
                    b.Cursor    = System.Windows.Forms.Cursors.Hand;
                };

            var cGreen  = System.Drawing.Color.FromArgb(0, 140, 70);
            var cOrange = System.Drawing.Color.FromArgb(200, 100, 0);
            var cGray   = System.Drawing.Color.FromArgb(90, 90, 100);
            var cBlue   = System.Drawing.Color.FromArgb(0, 100, 190);
            var cRed    = System.Drawing.Color.FromArgb(180, 30, 30);

            SB(btnStart1,   "▶ Запустити 1",   cGreen);
            SB(btnStop1,    "⏸ Пауза 1",        cOrange);
            SB(btnClear1,   "🗑 Очистити",       cGray);
            SB(btnStart2,   "▶ Запустити 2",   cGreen);
            SB(btnStop2,    "⏸ Пауза 2",        cOrange);
            SB(btnClear2,   "🗑 Очистити",       cGray);
            SB(btnStart3,   "▶ Запустити 3",   cGreen);
            SB(btnStop3,    "⏸ Пауза 3",        cOrange);
            SB(btnClear3,   "🗑 Очистити",       cGray);
            SB(btnStartAll, "▶▶ Запустити всі потоки",  cBlue);
            SB(btnStopAll,  "⏹ Зупинити всі потоки",    cRed);

            btnStop1.Enabled = false;
            btnStop2.Enabled = false;
            btnStop3.Enabled = false;

            btnStart1.Click   += new System.EventHandler(this.btnStart1_Click);
            btnStop1.Click    += new System.EventHandler(this.btnStop1_Click);
            btnClear1.Click   += new System.EventHandler(this.btnClear1_Click);
            btnStart2.Click   += new System.EventHandler(this.btnStart2_Click);
            btnStop2.Click    += new System.EventHandler(this.btnStop2_Click);
            btnClear2.Click   += new System.EventHandler(this.btnClear2_Click);
            btnStart3.Click   += new System.EventHandler(this.btnStart3_Click);
            btnStop3.Click    += new System.EventHandler(this.btnStop3_Click);
            btnClear3.Click   += new System.EventHandler(this.btnClear3_Click);
            btnStartAll.Click += new System.EventHandler(this.btnStartAll_Click);
            btnStopAll.Click  += new System.EventHandler(this.btnStopAll_Click);

            // ── helper: style label title ──────────────────────────
            System.Action<System.Windows.Forms.Label, string, System.Drawing.Color> SL =
                (l, t, c) =>
                {
                    l.Text      = t;
                    l.Dock      = System.Windows.Forms.DockStyle.Top;
                    l.Height    = 28;
                    l.BackColor = c;
                    l.ForeColor = System.Drawing.Color.White;
                    l.Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
                    l.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                };

            SL(lblTitle1, "Потік 1 — DES (блоковий шифр)",   System.Drawing.Color.FromArgb(30,90,160));
            SL(lblTitle2, "Потік 2 — Snefru (хешування)",     System.Drawing.Color.FromArgb(130,40,130));
            SL(lblTitle3, "Потік 3 — Алгоритм Рюкзака",       System.Drawing.Color.FromArgb(30,120,60));

            // ── helper: style status label ─────────────────────────
            System.Action<System.Windows.Forms.Label, string> SS =
                (l, t) =>
                {
                    l.Text      = t;
                    l.Dock      = System.Windows.Forms.DockStyle.Bottom;
                    l.Height    = 18;
                    l.BackColor = System.Drawing.Color.FromArgb(240,240,240);
                    l.ForeColor = System.Drawing.Color.FromArgb(60,60,60);
                    l.Font      = new System.Drawing.Font("Segoe UI", 8f);
                    l.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                };

            SS(lblStatus1, "DES: не запущено");
            SS(lblStatus2, "Snefru: не запущено");
            SS(lblStatus3, "Рюкзак: не запущено");

            // ── RTBs ──────────────────────────────────────────────
            System.Action<System.Windows.Forms.RichTextBox, System.Drawing.Color> SR =
                (r, fc) =>
                {
                    r.Dock        = System.Windows.Forms.DockStyle.Fill;
                    r.ReadOnly    = true;
                    r.BackColor   = System.Drawing.Color.FromArgb(22, 22, 30);
                    r.ForeColor   = fc;
                    r.Font        = new System.Drawing.Font("Consolas", 8.5f);
                    r.BorderStyle = System.Windows.Forms.BorderStyle.None;
                    r.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
                };

            SR(rtbDes,      System.Drawing.Color.FromArgb(100, 200, 255));
            SR(rtbSnefru,   System.Drawing.Color.FromArgb(220, 150, 255));
            SR(rtbKnapsack, System.Drawing.Color.FromArgb(100, 255, 160));

            // ── Column 1 ──────────────────────────────────────────
            var pnlBtns1 = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Bottom, Height = 34,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(2)
            };
            btnStart1.Width = 130; btnStop1.Width = 110; btnClear1.Width = 90;
            pnlBtns1.Controls.AddRange(new System.Windows.Forms.Control[]{ btnStart1, btnStop1, btnClear1 });

            this.pnlCol1.Controls.Add(rtbDes);
            this.pnlCol1.Controls.Add(pnlBtns1);
            this.pnlCol1.Controls.Add(lblStatus1);
            this.pnlCol1.Controls.Add(lblTitle1);
            this.pnlCol1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCol1.Padding = new System.Windows.Forms.Padding(2);

            // ── Column 2 ──────────────────────────────────────────
            var pnlBtns2 = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Bottom, Height = 34,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(2)
            };
            btnStart2.Width = 130; btnStop2.Width = 110; btnClear2.Width = 90;
            pnlBtns2.Controls.AddRange(new System.Windows.Forms.Control[]{ btnStart2, btnStop2, btnClear2 });

            this.pnlCol2.Controls.Add(rtbSnefru);
            this.pnlCol2.Controls.Add(pnlBtns2);
            this.pnlCol2.Controls.Add(lblStatus2);
            this.pnlCol2.Controls.Add(lblTitle2);
            this.pnlCol2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCol2.Padding = new System.Windows.Forms.Padding(2);

            // ── Column 3 ──────────────────────────────────────────
            var pnlBtns3 = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Bottom, Height = 34,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(2)
            };
            btnStart3.Width = 130; btnStop3.Width = 110; btnClear3.Width = 90;
            pnlBtns3.Controls.AddRange(new System.Windows.Forms.Control[]{ btnStart3, btnStop3, btnClear3 });

            this.pnlCol3.Controls.Add(rtbKnapsack);
            this.pnlCol3.Controls.Add(pnlBtns3);
            this.pnlCol3.Controls.Add(lblStatus3);
            this.pnlCol3.Controls.Add(lblTitle3);
            this.pnlCol3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCol3.Padding = new System.Windows.Forms.Padding(2);

            // ── Bottom panel ──────────────────────────────────────
            btnStartAll.Width = 240; btnStartAll.Height = 32;
            btnStopAll.Width  = 220; btnStopAll.Height  = 32;

            var pnlBtnsAll = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(6),
                BackColor = System.Drawing.Color.FromArgb(40,40,45)
            };
            pnlBtnsAll.Controls.AddRange(new System.Windows.Forms.Control[]{ btnStartAll, btnStopAll });

            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Height = 44;
            this.pnlBottom.Controls.Add(pnlBtnsAll);

            // ── TableLayoutPanel ──────────────────────────────────
            this.tableMain.ColumnCount = 3;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3f));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3f));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.4f));
            this.tableMain.RowCount = 1;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
            this.tableMain.Controls.Add(this.pnlCol1, 0, 0);
            this.tableMain.Controls.Add(this.pnlCol2, 1, 0);
            this.tableMain.Controls.Add(this.pnlCol3, 2, 0);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.BackColor = System.Drawing.Color.FromArgb(30, 30, 35);

            // ── Form ──────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 640);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Text = "Лабораторна №10 — Багатопотоковість | Варіант 1: DES • Snefru • Рюкзак";
            this.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 35);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.tableMain);
            this.Controls.Add(this.pnlBottom);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            this.tableMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // ── fields ─────────────────────────────────────────────────
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.Panel pnlCol1, pnlCol2, pnlCol3, pnlBottom;
        private System.Windows.Forms.RichTextBox rtbDes, rtbSnefru, rtbKnapsack;
        private System.Windows.Forms.Label lblTitle1, lblTitle2, lblTitle3;
        private System.Windows.Forms.Label lblStatus1, lblStatus2, lblStatus3;
        private System.Windows.Forms.Button btnStart1, btnStop1, btnClear1;
        private System.Windows.Forms.Button btnStart2, btnStop2, btnClear2;
        private System.Windows.Forms.Button btnStart3, btnStop3, btnClear3;
        private System.Windows.Forms.Button btnStartAll, btnStopAll;
    }
}
