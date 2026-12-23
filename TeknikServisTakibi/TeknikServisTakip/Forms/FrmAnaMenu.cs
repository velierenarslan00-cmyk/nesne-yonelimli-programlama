namespace TeknikServisTakip.Forms;

public partial class FrmAnaMenu : Form
{
    public FrmAnaMenu()
    {
        InitializeComponent();
        BackColor = Color.FromArgb(19, 78, 74); // sol menü rengi
        pnlIcerik.BackColor = Color.FromArgb(245, 245, 244);
        lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        Ac(new FrmTakip()); // açılışta iş emri listesi
    }

    private void btnMusteri_Click(object sender, EventArgs e) => Ac(new FrmMusteri());
    private void btnPersonel_Click(object sender, EventArgs e) => Ac(new FrmPersonel());
    private void btnIsEmri_Click(object sender, EventArgs e) => Ac(new FrmIsEmri());
    private void btnTakip_Click(object sender, EventArgs e) => Ac(new FrmTakip());

    // Seçilen ekran ayrı pencerede değil, sağdaki panelin içinde açılır.
    private void Ac(Form form)
    {
        foreach (Control eski in pnlIcerik.Controls.Cast<Control>().ToArray())
            eski.Dispose();

        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.MinimumSize = Size.Empty;
        form.Dock = DockStyle.Fill;
        pnlIcerik.Controls.Add(form);
        form.Show();
    }
}
