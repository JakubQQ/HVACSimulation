using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace HVACSimulation
{
    public partial class Form1 : Form
    {
        //wcisniecie[0] - pozar, wcisniecie[1] - frost nagrzewnica, wcisniecie[2] - frost bypass, wcisniecie[3,4] - filtry
        bool[] wcisniecie = { false, false, false, false, false };

        PidKontroler PI = new PidKontroler(kp: 1.5, ki: 0.1, kd: 0.0, minWyjscie: 16, maxWyjscie: 30, punktPracy : 22); 
        PidKontroler PID = new PidKontroler(kp: 1, ki: 0.5, kd: 0.1, minWyjscie: -15, maxWyjscie: 15, punktPracy : 0);
        KontrolaZaworu zawory = new KontrolaZaworu();

        public double TempZadana = 20.0;
        public double TempPomieszczenia = 25.0;
        public double TempNawiewu = 25.0;
        public double TempCzerpni = 24.0;
        public double MaxMocGrzewcza = 40.0; // nagrzewnica na 100% mo¿e podnieœæ o 40 stopni
        public double MaxMocChlodnicza = 15.0;
        public double StalaCzasowaWyminnika = 30.0;
        public double StalaCzasowaPomieszczenia = 50.0;

        public double StrefaMartwa = 1;

        public double dt = 1.0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Pozar_Click(object sender, EventArgs e)
        {
            //w³¹czenie alarmu
            if (wcisniecie[0] == false)
            {
                this.PozarLabel.Show();
                this.Pozar.BackColor = Color.Red;
                this.StanNButton.BackColor = Color.Red;
                this.Ch³odnicaStanButton.BackColor = Color.Red;
            }
            //wy³¹czenie alarmu
            else
            {
                this.PozarLabel.Hide();
                this.Pozar.BackColor = Color.Lime;
            }
            wcisniecie[0] = !wcisniecie[0];
        }

        private void FrostN_Click(object sender, EventArgs e)
        {
            //w³¹czenie alarmu
            if (wcisniecie[1] == false)
            {
                this.FrostNlabel.Show();
                this.FrostN.BackColor = Color.Red;
            }
            //wy³¹czenie alarmu
            else
            {
                this.FrostNlabel.Hide();
                this.FrostN.BackColor = Color.Lime;
            }
            wcisniecie[1] = !wcisniecie[1];

        }

        private void FrostB_Click(object sender, EventArgs e)
        {
            //w³¹czenie alarmu
            if (wcisniecie[2] == false)
            {
                this.FrostBlabel.Show();
                this.FrostB.BackColor = Color.Red;
            }
            //wy³¹czenie alarmu
            else
            {
                this.FrostBlabel.Hide();
                this.FrostB.BackColor = Color.Lime;
            }
            wcisniecie[2] = !wcisniecie[2];

        }

        private void FiltrCz_Click(object sender, EventArgs e)
        {
            //w³¹czenie alarmu
            if (wcisniecie[3] == false)
            {
                this.FiltrCzlabel.Show();
                this.FiltrCz.BackColor = Color.Red;
            }
            //wy³¹czenie alarmu
            else
            {
                this.FiltrCzlabel.Hide();
                this.FiltrCz.BackColor = Color.Lime;
            }
            wcisniecie[3] = !wcisniecie[3];

        }

        private void FiltrWy_Click(object sender, EventArgs e)
        {
            //w³¹czenie alarmu
            if (wcisniecie[4] == false)
            {
                this.FiltrWylabel.Show();
                this.FiltrWy.BackColor = Color.Red;
            }
            //wy³¹czenie alarmu
            else
            {
                this.FiltrWylabel.Hide();
                this.FiltrWy.BackColor = Color.Lime;
            }
            wcisniecie[4] = !wcisniecie[4];

        }

        private void ZastosujButton_Click(object sender, EventArgs e)
        {
            if (double.TryParse(TempCzTextBox.Text, out double parsowanaTempCz))
            {
                TempCzerpni = parsowanaTempCz;
            }
            else
            {
                MessageBox.Show("Nieprawid³owa wartoœæ dla czerpni");
            }

            if (double.TryParse(TemperaturaNTextBox.Text, out double parsowanaTempN))
            {
                TempNawiewu = parsowanaTempN;
            }
            else
            {
                MessageBox.Show("Nieprawid³owa wartoœæ dla Nawiewu");
            }

            if (double.TryParse(TemperaturaPTextBox.Text, out double parsowanaTempP))
            {
                TempPomieszczenia = parsowanaTempP;
            }
            else
            {
                MessageBox.Show("Nieprawid³owa wartoœæ dla pomieszczenia");
            }
            if (double.TryParse(TemperaturaZTextBox.Text, out double parsowanaTempZ))
            {
                TempZadana = parsowanaTempZ;
            }
            else
            {
                MessageBox.Show("Nieprawid³owa wartoœæ dla zadanej temperatury");
            }
            PI.ResetujPamiec();
            PID.ResetujPamiec();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            double uchybP = TempZadana - TempPomieszczenia;


            double wymaganaTempNawiewu = PI.wylicz(TempZadana, TempPomieszczenia, dt);
            double SygnalLimit = Math.Clamp(wymaganaTempNawiewu, 16.0, 30.0);
            double SygnalSterujacy = PID.wylicz(SygnalLimit, TempNawiewu, dt);

            var (ZaworChlodzenie, ZaworGrzanie) = zawory.ObliczWartosc(SygnalSterujacy);
            if (wcisniecie[0] == true) // pozar ify ustawiam priorytetowy
            {
                ZaworCh.Value = 0;
                ZaworNa.Value = 0;
                this.PrzepustnicaCzerp.BackColor = Color.Red;
            }
            else if (wcisniecie[1] == true) // Frost Nagrzewnica
            {
                ZaworNa.Value = 100;
                ZaworCh.Value = 0;
                this.PrzepustnicaCzerp.BackColor = Color.Red;
            }
            else if (wcisniecie[2] == true) // Frost Bypass
            {
                this.PrzepustnicaCzerp.BackColor = Color.Red;
                this.PrzepustnicaBypass.BackColor = Color.Red;
                this.AlarmFrostBypassButton.BackColor = Color.Red;
            }
            else
            {
                this.PrzepustnicaCzerp.BackColor = Color.Lime;
                this.PrzepustnicaBypass.BackColor = Color.Lime;
                this.AlarmFrostBypassButton.BackColor = Color.Lime;
                ZaworCh.Value = (int)Math.Clamp(Math.Round(ZaworChlodzenie), 0, 100);
                ZaworNa.Value = (int)Math.Clamp(Math.Round(ZaworGrzanie), 0, 100);
            }
            if (ZaworCh.Value > 0)
            {
                this.Ch³odnicaStanButton.BackColor = Color.Lime;
            }
            else
            {
                this.Ch³odnicaStanButton.BackColor = Color.Red;
            }
            if (ZaworNa.Value > 0)
            {
                this.StanNButton.BackColor = Color.Lime;
            }
            else
            {
                this.StanNButton.BackColor = Color.Red;
            }

            if (wcisniecie[3] == true)
            {
                this.AlarmFiltrNButton.BackColor = Color.Red;
            }
            else
            {
                this.AlarmFiltrNButton.BackColor = Color.Lime;
            }

            if (wcisniecie[4] == true)
            {
                this.AlarmFiltrWyButton.BackColor = Color.Red;
            }
            else
            {
                this.AlarmFiltrWyButton.BackColor = Color.Lime;
            }
            if (Math.Abs(uchybP) <= StrefaMartwa)
            {
                this.Ch³odnicaStanButton.BackColor = Color.Red;
                this.StanNButton.BackColor = Color.Red;
            }

            double TempDocelowaWymiennika = TempCzerpni + (ZaworGrzanie / 100.0) * MaxMocGrzewcza - (ZaworChlodzenie / 100.0) * MaxMocChlodnicza;
            TempNawiewu += (TempDocelowaWymiennika - TempNawiewu) * (dt / StalaCzasowaWyminnika);
            TempPomieszczenia += (TempNawiewu - TempPomieszczenia) * (dt / StalaCzasowaPomieszczenia);
            AktualnaNLabel.Text = "Temperatura Nawiewu: " + TempNawiewu.ToString("F1") + " °C";
            AktualnaPLabel.Text = "Temperatura Pomieszczenia: " + TempPomieszczenia.ToString("F1") + " °C";
            PILabel.Text = "Wyjœcie PI (Cel Nawiewu): " + wymaganaTempNawiewu.ToString("F2");
            PIDLabel.Text = "Wyjœcie PID (Sygna³ Zaworów): " + SygnalSterujacy.ToString("F2");
        }
    }
}

public class PidKontroler
{
    public double Kp { get; set; }
    public double Ki { get; set; }
    public double Kd { get; set; }
    public double PunktPracy { get; set; }
    public double StrefaMartwa { get; set; }


    private double _integral;
    private double _poprzedniUchyb;
    private double wyjscie;
    private double MaxWyjscie;
    private double MinWyjscie;

    public PidKontroler(double kp, double ki, double kd, double minWyjscie, double maxWyjscie, double punktPracy = 0.0,double strefaMartwa =0.0)
    {
        Kp = kp;
        Ki = ki;
        Kd = kd;
        MinWyjscie = minWyjscie;
        MaxWyjscie = maxWyjscie;
        PunktPracy = punktPracy;
        StrefaMartwa = strefaMartwa;
    }

    public double wylicz(double wartosc_zadana, double wartosc_aktualna, double dt)
    {
        if (dt <= 0) return 0;

        double uchyb = wartosc_zadana - wartosc_aktualna;

        if(Math.Abs(uchyb) <= StrefaMartwa)
        {
            uchyb = 0;
        }
        double P = Kp * uchyb;
        double pochodna = (uchyb - _poprzedniUchyb) / dt;
        double D = Kd * pochodna;
        _poprzedniUchyb = uchyb;

        _integral += uchyb * dt;

        if (Ki > 0)
        {
            double maxCalka = (MaxWyjscie - PunktPracy) / Ki;
            double minCalka = (MinWyjscie - PunktPracy) / Ki;
            _integral = Math.Clamp(_integral, minCalka, maxCalka);
        }

        double I = Ki * _integral;

        double wyjscie = PunktPracy + P + I + D;

        return Math.Clamp(wyjscie, MinWyjscie, MaxWyjscie);
    }
    public void ResetujPamiec()
    {
        _integral = 0;
        _poprzedniUchyb = 0;
    }
}

public class KontrolaZaworu
{
    public (double chlodzenie, double grzanie) ObliczWartosc(double wyjsciePID)
    {
        double grzanieY1 = 0;
        double chlodzenieY2 = 0;

        if (wyjsciePID > 3)
        {
            if (wyjsciePID >= 8)
            {
                grzanieY1 = 100;
            }
            else
            {
                grzanieY1 = 20 * (wyjsciePID - 3);
            }
        }
        if (wyjsciePID < -3)
        {
            if (wyjsciePID <= -8)
            {
                chlodzenieY2 = 100;
            }
            else
            {
                chlodzenieY2 = -20 * (wyjsciePID + 3);
            }
        }
        return (chlodzenieY2, grzanieY1);

    }
}