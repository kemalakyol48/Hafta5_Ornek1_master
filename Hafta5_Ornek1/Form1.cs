using System.Linq.Expressions;

namespace Hafta5_Ornek1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbSecim.SelectedIndex = 0;
            txtsayi1.Select();
        }

        private void btnDongu_Click(object sender, EventArgs e)
        {
            int i = 1;
            while (i < 10)
                i++;

            MessageBox.Show(i.ToString() + " xyz");

        }

        private void btnTopla_Click(object sender, EventArgs e)
        {
            int s1, s2, sonuc = 0, islemKodu;
            s1 = Convert.ToInt32(txtsayi1.Text);
            s2 = Convert.ToInt32(txtSayi2.Text);
            islemKodu = cmbSecim.SelectedIndex;
            if (islemKodu == 0)
                sonuc = s1 + s2;
            else if (islemKodu == 1)
                sonuc = s1 - s2;
            else if (islemKodu == 2)
                sonuc = s1 * s2;
            else if (islemKodu == 3)
                sonuc = s1 / s2;
            else if (islemKodu == 4)
                sonuc = s1 % s2;

            lblSonuc.Visible = true;
            lblSonuc.Text = sonuc.ToString();
            checkBox1.Checked = true;
        }

        private void btn_Islem2_Click(object sender, EventArgs e)
        {
            int s1, s2, sonuc = 0, islemKodu;
            s1 = Convert.ToInt32(txtsayi1.Text);
            s2 = Convert.ToInt32(txtSayi2.Text);
            islemKodu = cmbSecim.SelectedIndex;
            switch (islemKodu)
            {
                case 0: sonuc = s1 + s2; break;
                case 1: sonuc = s1 - s2; break;
                case 2: sonuc = s1 * s2; break;
                case 3: sonuc = s1 / s2; break;
                case 4: sonuc = s1 % s2; break;
                default: MessageBox.Show("Lütfen seçim yapýnýz"); break;
            }

            lblSonuc.Visible = true;
            lblSonuc.Text = sonuc.ToString();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                lblSonuc.Visible = true;
            else
                lblSonuc.Visible = false;
        }

        private void chbRenk_CheckedChanged(object sender, EventArgs e)
        {
            if (chbRenk.Checked)
            {
                lblSonuc.BackColor = Color.Yellow;
                chbRenk.BackColor = Color.Yellow;
            }
            else
            {
                lblSonuc.BackColor = Color.Blue;
                chbRenk.BackColor = Color.Blue;

            }
        }
        private void kontrolEt()
        {
            if (txtsayi1.Text.Length > 0 && txtSayi2.Text.Length > 0)
                button1.Enabled = true;
            else
                button1.Enabled = false;
        }
        private void txtsayi1_TextChanged(object sender, EventArgs e)
        {
            kontrolEt();

        }

        private void txtSayi2_TextChanged(object sender, EventArgs e)
        {
            kontrolEt();
        }
    }
}