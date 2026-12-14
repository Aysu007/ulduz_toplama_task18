namespace UlduzToplama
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelUst = new Panel();
            lblVaxt = new Label();
            lblXal = new Label();
            btnBasla = new Button();
            btnUlduz = new Button();
            timerUlduz = new System.Windows.Forms.Timer(components);
            timerVaxt = new System.Windows.Forms.Timer(components);
            panelUst.SuspendLayout();
            SuspendLayout();
            // 
            // panelUst
            // 
            panelUst.BorderStyle = BorderStyle.FixedSingle;
            panelUst.Controls.Add(lblVaxt);
            panelUst.Controls.Add(lblXal);
            panelUst.Controls.Add(btnBasla);
            panelUst.Dock = DockStyle.Top;
            panelUst.Location = new Point(0, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(560, 52);
            panelUst.TabIndex = 0;
            // 
            // lblVaxt
            // 
            lblVaxt.AutoSize = true;
            lblVaxt.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblVaxt.Location = new Point(430, 12);
            lblVaxt.Name = "lblVaxt";
            lblVaxt.Size = new Size(95, 25);
            lblVaxt.TabIndex = 2;
            lblVaxt.Text = "Vaxt: 30";
            // 
            // lblXal
            // 
            lblXal.AutoSize = true;
            lblXal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblXal.Location = new Point(140, 12);
            lblXal.Name = "lblXal";
            lblXal.Size = new Size(73, 25);
            lblXal.TabIndex = 1;
            lblXal.Text = "Xal: 0";
            // 
            // btnBasla
            // 
            btnBasla.Location = new Point(12, 9);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(100, 32);
            btnBasla.TabIndex = 0;
            btnBasla.Text = "Başla";
            btnBasla.UseVisualStyleBackColor = true;
            btnBasla.Click += btnBasla_Click;
            // 
            // btnUlduz
            // 
            btnUlduz.Font = new Font("Segoe UI Symbol", 18F);
            btnUlduz.ForeColor = Color.FromArgb(245, 176, 0);
            btnUlduz.Location = new Point(300, 200);
            btnUlduz.Name = "btnUlduz";
            btnUlduz.Size = new Size(50, 50);
            btnUlduz.TabIndex = 1;
            btnUlduz.Text = "★";
            btnUlduz.UseVisualStyleBackColor = true;
            btnUlduz.Click += btnUlduz_Click;
            // 
            // timerUlduz
            // 
            timerUlduz.Interval = 800;
            timerUlduz.Tick += timerUlduz_Tick;
            // 
            // timerVaxt
            // 
            timerVaxt.Interval = 1000;
            timerVaxt.Tick += timerVaxt_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 420);
            Controls.Add(btnUlduz);
            Controls.Add(panelUst);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ulduz toplama";
            panelUst.ResumeLayout(false);
            panelUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Button btnBasla;
        private Label lblXal;
        private Label lblVaxt;
        private Button btnUlduz;
        private System.Windows.Forms.Timer timerUlduz;
        private System.Windows.Forms.Timer timerVaxt;
    }
}
