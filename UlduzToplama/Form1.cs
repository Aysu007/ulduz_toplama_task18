namespace UlduzToplama
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int xal = 0;
        int qalanVaxt = 30;

        public Form1()
        {
            InitializeComponent();
            // oyun başlayana qədər ulduz görünmür
            btnUlduz.Visible = false;
        }

        // ulduzu ekranda təsadüfi yerə atır
        void UlduzuKocur()
        {
            // yuxarıdakı paneli keçmirik, ulduz onun altında qalmalıdır
            int maxX = ClientSize.Width - btnUlduz.Width;
            int maxY = ClientSize.Height - btnUlduz.Height;

            int x = rnd.Next(0, maxX);
            int y = rnd.Next(panelUst.Height, maxY);

            btnUlduz.Location = new Point(x, y);
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            xal = 0;
            qalanVaxt = 30;
            lblXal.Text = "Xal: " + xal;
            lblVaxt.Text = "Vaxt: " + qalanVaxt;

            btnBasla.Enabled = false;   // oyun gedən zaman basmaq olmasın
            btnUlduz.Visible = true;
            UlduzuKocur();

            timerUlduz.Start();
            timerVaxt.Start();
        }

        private void btnUlduz_Click(object sender, EventArgs e)
        {
            xal++;
            lblXal.Text = "Xal: " + xal;

            UlduzuKocur();

            // taymeri yenidən başladırıq ki, ulduz yeni yerdə 0.8 san. qalsın
            timerUlduz.Stop();
            timerUlduz.Start();
        }

        // hər 0.8 saniyədə ulduz özü yerini dəyişir
        private void timerUlduz_Tick(object sender, EventArgs e)
        {
            UlduzuKocur();
        }

        // hər saniyə vaxtı 1 azaldır
        private void timerVaxt_Tick(object sender, EventArgs e)
        {
            qalanVaxt--;
            lblVaxt.Text = "Vaxt: " + qalanVaxt;

            if (qalanVaxt == 0)
            {
                timerUlduz.Stop();
                timerVaxt.Stop();
                btnUlduz.Visible = false;
                btnBasla.Enabled = true;

                MessageBox.Show("Oyun bitdi! Yekun xal: " + xal);
            }
        }
    }
}
