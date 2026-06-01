namespace HVACSimulation
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            openFileDialog1 = new OpenFileDialog();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            Pozar = new Button();
            FrostN = new Button();
            FrostB = new Button();
            FiltrCz = new Button();
            FiltrWy = new Button();
            ZaworNa = new ProgressBar();
            ZaworCh = new ProgressBar();
            LiczbaZaworN = new Label();
            LiczbaZaworCh = new Label();
            TempNawLabel = new Label();
            TempPomLabel = new Label();
            PozarLabel = new Label();
            FrostNlabel = new Label();
            FrostBlabel = new Label();
            FiltrCzlabel = new Label();
            FiltrWylabel = new Label();
            backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            TempZLabel = new Label();
            TCzLabel = new Label();
            TempCzTextBox = new TextBox();
            TemperaturaNTextBox = new TextBox();
            TemperaturaPTextBox = new TextBox();
            TemperaturaZTextBox = new TextBox();
            PompaNLabel = new Label();
            PompaChLabel = new Label();
            StanNButton = new Button();
            ChłodnicaStanButton = new Button();
            ZastosujButton = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            PrzepustnicaCzerp = new Button();
            PrzepustnicaWywiew = new Button();
            PrzepustnicaBypass = new Button();
            AlarmFrostBypassButton = new Button();
            AlarmFrostNButton = new Button();
            pictureBox1 = new PictureBox();
            AlarmFiltrNButton = new Button();
            AlarmFiltrWyButton = new Button();
            AktualnaNLabel = new Label();
            AktualnaPLabel = new Label();
            PILabel = new Label();
            PIDLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Pozar
            // 
            Pozar.BackColor = Color.Lime;
            Pozar.Location = new Point(1081, 1);
            Pozar.Name = "Pozar";
            Pozar.Size = new Size(80, 53);
            Pozar.TabIndex = 1;
            Pozar.Text = "Pozar";
            Pozar.UseVisualStyleBackColor = false;
            Pozar.Click += Pozar_Click;
            // 
            // FrostN
            // 
            FrostN.BackColor = Color.Lime;
            FrostN.Location = new Point(1081, 60);
            FrostN.Name = "FrostN";
            FrostN.Size = new Size(80, 53);
            FrostN.TabIndex = 2;
            FrostN.Text = "FrostN";
            FrostN.UseVisualStyleBackColor = false;
            FrostN.Click += FrostN_Click;
            // 
            // FrostB
            // 
            FrostB.BackColor = Color.Lime;
            FrostB.Location = new Point(1081, 118);
            FrostB.Name = "FrostB";
            FrostB.Size = new Size(80, 53);
            FrostB.TabIndex = 3;
            FrostB.Text = "FrostB";
            FrostB.UseVisualStyleBackColor = false;
            FrostB.Click += FrostB_Click;
            // 
            // FiltrCz
            // 
            FiltrCz.BackColor = Color.Lime;
            FiltrCz.Location = new Point(1081, 177);
            FiltrCz.Name = "FiltrCz";
            FiltrCz.Size = new Size(80, 53);
            FiltrCz.TabIndex = 4;
            FiltrCz.Text = "FiltrCz";
            FiltrCz.UseVisualStyleBackColor = false;
            FiltrCz.Click += FiltrCz_Click;
            // 
            // FiltrWy
            // 
            FiltrWy.BackColor = Color.Lime;
            FiltrWy.Location = new Point(1081, 232);
            FiltrWy.Name = "FiltrWy";
            FiltrWy.Size = new Size(80, 53);
            FiltrWy.TabIndex = 5;
            FiltrWy.Text = "FiltrWy";
            FiltrWy.UseVisualStyleBackColor = false;
            FiltrWy.Click += FiltrWy_Click;
            // 
            // ZaworNa
            // 
            ZaworNa.Location = new Point(12, 291);
            ZaworNa.Name = "ZaworNa";
            ZaworNa.Size = new Size(334, 29);
            ZaworNa.TabIndex = 6;
            // 
            // ZaworCh
            // 
            ZaworCh.Location = new Point(12, 326);
            ZaworCh.Name = "ZaworCh";
            ZaworCh.Size = new Size(334, 29);
            ZaworCh.TabIndex = 7;
            // 
            // LiczbaZaworN
            // 
            LiczbaZaworN.AutoSize = true;
            LiczbaZaworN.Location = new Point(352, 291);
            LiczbaZaworN.Name = "LiczbaZaworN";
            LiczbaZaworN.Size = new Size(163, 20);
            LiczbaZaworN.TabIndex = 8;
            LiczbaZaworN.Text = "Zawór nagrzewnicy [%]";
            // 
            // LiczbaZaworCh
            // 
            LiczbaZaworCh.AutoSize = true;
            LiczbaZaworCh.Location = new Point(352, 326);
            LiczbaZaworCh.Name = "LiczbaZaworCh";
            LiczbaZaworCh.Size = new Size(144, 20);
            LiczbaZaworCh.TabIndex = 9;
            LiczbaZaworCh.Text = "Zawór chłodnicy [%]";
            // 
            // TempNawLabel
            // 
            TempNawLabel.AutoSize = true;
            TempNawLabel.Font = new Font("Segoe UI", 21F);
            TempNawLabel.Location = new Point(12, 430);
            TempNawLabel.Name = "TempNawLabel";
            TempNawLabel.Size = new Size(382, 47);
            TempNawLabel.TabIndex = 11;
            TempNawLabel.Text = "Temperatura Nawiewu :";
            // 
            // TempPomLabel
            // 
            TempPomLabel.AutoSize = true;
            TempPomLabel.Font = new Font("Segoe UI", 21F);
            TempPomLabel.Location = new Point(12, 488);
            TempPomLabel.Name = "TempPomLabel";
            TempPomLabel.Size = new Size(465, 47);
            TempPomLabel.TabIndex = 12;
            TempPomLabel.Text = "Temperatura Pomieszczenia :";
            // 
            // PozarLabel
            // 
            PozarLabel.AutoSize = true;
            PozarLabel.Font = new Font("Segoe UI", 18F);
            PozarLabel.Location = new Point(1167, 13);
            PozarLabel.Name = "PozarLabel";
            PozarLabel.Size = new Size(191, 41);
            PozarLabel.TabIndex = 13;
            PozarLabel.Text = "Alarm : Pożar";
            PozarLabel.Visible = false;
            // 
            // FrostNlabel
            // 
            FrostNlabel.AutoSize = true;
            FrostNlabel.Font = new Font("Segoe UI", 18F);
            FrostNlabel.Location = new Point(1167, 72);
            FrostNlabel.Name = "FrostNlabel";
            FrostNlabel.Size = new Size(405, 41);
            FrostNlabel.TabIndex = 14;
            FrostNlabel.Text = "Alarm : Nagrzewnica zamarza";
            FrostNlabel.Visible = false;
            // 
            // FrostBlabel
            // 
            FrostBlabel.AutoSize = true;
            FrostBlabel.Font = new Font("Segoe UI", 18F);
            FrostBlabel.Location = new Point(1167, 130);
            FrostBlabel.Name = "FrostBlabel";
            FrostBlabel.Size = new Size(326, 41);
            FrostBlabel.TabIndex = 15;
            FrostBlabel.Text = "Alarm : Bypass zamarza";
            FrostBlabel.Visible = false;
            // 
            // FiltrCzlabel
            // 
            FiltrCzlabel.AutoSize = true;
            FiltrCzlabel.Font = new Font("Segoe UI", 18F);
            FiltrCzlabel.Location = new Point(1167, 189);
            FiltrCzlabel.Name = "FiltrCzlabel";
            FiltrCzlabel.Size = new Size(415, 41);
            FiltrCzlabel.TabIndex = 16;
            FiltrCzlabel.Text = "Filtr czerpni wymaga wymiany";
            FiltrCzlabel.Visible = false;
            // 
            // FiltrWylabel
            // 
            FiltrWylabel.AutoSize = true;
            FiltrWylabel.Font = new Font("Segoe UI", 18F);
            FiltrWylabel.Location = new Point(1167, 244);
            FiltrWylabel.Name = "FiltrWylabel";
            FiltrWylabel.Size = new Size(440, 41);
            FiltrWylabel.TabIndex = 17;
            FiltrWylabel.Text = "Filtr wywiewu wymaga wymiany";
            FiltrWylabel.Visible = false;
            // 
            // TempZLabel
            // 
            TempZLabel.AutoSize = true;
            TempZLabel.Font = new Font("Segoe UI", 21F);
            TempZLabel.Location = new Point(12, 547);
            TempZLabel.Name = "TempZLabel";
            TempZLabel.Size = new Size(353, 47);
            TempZLabel.TabIndex = 22;
            TempZLabel.Text = "Temperatura zadana :";
            // 
            // TCzLabel
            // 
            TCzLabel.AutoSize = true;
            TCzLabel.Font = new Font("Segoe UI", 21F);
            TCzLabel.Location = new Point(12, 373);
            TCzLabel.Name = "TCzLabel";
            TCzLabel.Size = new Size(359, 47);
            TCzLabel.TabIndex = 10;
            TCzLabel.Text = "Temperatura Czerpni :";
            // 
            // TempCzTextBox
            // 
            TempCzTextBox.Location = new Point(483, 393);
            TempCzTextBox.Name = "TempCzTextBox";
            TempCzTextBox.Size = new Size(125, 27);
            TempCzTextBox.TabIndex = 28;
            // 
            // TemperaturaNTextBox
            // 
            TemperaturaNTextBox.Location = new Point(483, 450);
            TemperaturaNTextBox.Name = "TemperaturaNTextBox";
            TemperaturaNTextBox.Size = new Size(125, 27);
            TemperaturaNTextBox.TabIndex = 29;
            // 
            // TemperaturaPTextBox
            // 
            TemperaturaPTextBox.Location = new Point(483, 508);
            TemperaturaPTextBox.Name = "TemperaturaPTextBox";
            TemperaturaPTextBox.Size = new Size(125, 27);
            TemperaturaPTextBox.TabIndex = 30;
            // 
            // TemperaturaZTextBox
            // 
            TemperaturaZTextBox.Location = new Point(483, 566);
            TemperaturaZTextBox.Name = "TemperaturaZTextBox";
            TemperaturaZTextBox.Size = new Size(125, 27);
            TemperaturaZTextBox.TabIndex = 31;
            // 
            // PompaNLabel
            // 
            PompaNLabel.AutoSize = true;
            PompaNLabel.Font = new Font("Segoe UI", 21F);
            PompaNLabel.Location = new Point(12, 637);
            PompaNLabel.Name = "PompaNLabel";
            PompaNLabel.Size = new Size(337, 47);
            PompaNLabel.TabIndex = 32;
            PompaNLabel.Text = "Pompa Nagrzewnica";
            // 
            // PompaChLabel
            // 
            PompaChLabel.AutoSize = true;
            PompaChLabel.Font = new Font("Segoe UI", 21F);
            PompaChLabel.Location = new Point(12, 700);
            PompaChLabel.Name = "PompaChLabel";
            PompaChLabel.Size = new Size(295, 47);
            PompaChLabel.TabIndex = 33;
            PompaChLabel.Text = "Pompa Chłodnica";
            // 
            // StanNButton
            // 
            StanNButton.BackColor = Color.Red;
            StanNButton.Location = new Point(397, 637);
            StanNButton.Name = "StanNButton";
            StanNButton.Size = new Size(56, 53);
            StanNButton.TabIndex = 34;
            StanNButton.UseVisualStyleBackColor = false;
            // 
            // ChłodnicaStanButton
            // 
            ChłodnicaStanButton.BackColor = Color.Red;
            ChłodnicaStanButton.Location = new Point(397, 706);
            ChłodnicaStanButton.Name = "ChłodnicaStanButton";
            ChłodnicaStanButton.Size = new Size(56, 53);
            ChłodnicaStanButton.TabIndex = 35;
            ChłodnicaStanButton.UseVisualStyleBackColor = false;
            // 
            // ZastosujButton
            // 
            ZastosujButton.Location = new Point(678, 391);
            ZastosujButton.Name = "ZastosujButton";
            ZastosujButton.Size = new Size(94, 86);
            ZastosujButton.TabIndex = 36;
            ZastosujButton.Text = "Zatwierdź zmiany";
            ZastosujButton.UseVisualStyleBackColor = true;
            ZastosujButton.Click += ZastosujButton_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // PrzepustnicaCzerp
            // 
            PrzepustnicaCzerp.BackColor = Color.Lime;
            PrzepustnicaCzerp.Location = new Point(81, 60);
            PrzepustnicaCzerp.Name = "PrzepustnicaCzerp";
            PrzepustnicaCzerp.Size = new Size(27, 27);
            PrzepustnicaCzerp.TabIndex = 37;
            PrzepustnicaCzerp.UseVisualStyleBackColor = false;
            // 
            // PrzepustnicaWywiew
            // 
            PrzepustnicaWywiew.BackColor = Color.Lime;
            PrzepustnicaWywiew.Location = new Point(745, 60);
            PrzepustnicaWywiew.Name = "PrzepustnicaWywiew";
            PrzepustnicaWywiew.Size = new Size(27, 27);
            PrzepustnicaWywiew.TabIndex = 38;
            PrzepustnicaWywiew.UseVisualStyleBackColor = false;
            // 
            // PrzepustnicaBypass
            // 
            PrzepustnicaBypass.BackColor = Color.Lime;
            PrzepustnicaBypass.Location = new Point(352, 60);
            PrzepustnicaBypass.Name = "PrzepustnicaBypass";
            PrzepustnicaBypass.Size = new Size(27, 27);
            PrzepustnicaBypass.TabIndex = 39;
            PrzepustnicaBypass.UseVisualStyleBackColor = false;
            // 
            // AlarmFrostBypassButton
            // 
            AlarmFrostBypassButton.BackColor = Color.Lime;
            AlarmFrostBypassButton.Location = new Point(415, 118);
            AlarmFrostBypassButton.Name = "AlarmFrostBypassButton";
            AlarmFrostBypassButton.Size = new Size(27, 27);
            AlarmFrostBypassButton.TabIndex = 40;
            AlarmFrostBypassButton.UseVisualStyleBackColor = false;
            // 
            // AlarmFrostNButton
            // 
            AlarmFrostNButton.BackColor = Color.Lime;
            AlarmFrostNButton.Location = new Point(755, 215);
            AlarmFrostNButton.Name = "AlarmFrostNButton";
            AlarmFrostNButton.Size = new Size(27, 27);
            AlarmFrostNButton.TabIndex = 41;
            AlarmFrostNButton.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.schemat;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(1, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1074, 284);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // AlarmFiltrNButton
            // 
            AlarmFiltrNButton.BackColor = Color.Lime;
            AlarmFiltrNButton.Location = new Point(175, 60);
            AlarmFiltrNButton.Name = "AlarmFiltrNButton";
            AlarmFiltrNButton.Size = new Size(27, 27);
            AlarmFiltrNButton.TabIndex = 42;
            AlarmFiltrNButton.UseVisualStyleBackColor = false;
            // 
            // AlarmFiltrWyButton
            // 
            AlarmFiltrWyButton.BackColor = Color.Lime;
            AlarmFiltrWyButton.Location = new Point(655, 60);
            AlarmFiltrWyButton.Name = "AlarmFiltrWyButton";
            AlarmFiltrWyButton.Size = new Size(27, 27);
            AlarmFiltrWyButton.TabIndex = 43;
            AlarmFiltrWyButton.UseVisualStyleBackColor = false;
            // 
            // AktualnaNLabel
            // 
            AktualnaNLabel.AutoSize = true;
            AktualnaNLabel.Font = new Font("Segoe UI", 18F);
            AktualnaNLabel.Location = new Point(483, 649);
            AktualnaNLabel.Name = "AktualnaNLabel";
            AktualnaNLabel.Size = new Size(336, 41);
            AktualnaNLabel.TabIndex = 44;
            AktualnaNLabel.Text = "Temperatura Nawiewu : ";
            // 
            // AktualnaPLabel
            // 
            AktualnaPLabel.AutoSize = true;
            AktualnaPLabel.Font = new Font("Segoe UI", 18F);
            AktualnaPLabel.Location = new Point(483, 718);
            AktualnaPLabel.Name = "AktualnaPLabel";
            AktualnaPLabel.Size = new Size(408, 41);
            AktualnaPLabel.TabIndex = 45;
            AktualnaPLabel.Text = "Temperatura Pomieszczenia : ";
            // 
            // PILabel
            // 
            PILabel.AutoSize = true;
            PILabel.Font = new Font("Segoe UI", 18F);
            PILabel.Location = new Point(1081, 649);
            PILabel.Name = "PILabel";
            PILabel.Size = new Size(336, 41);
            PILabel.TabIndex = 47;
            PILabel.Text = "Temperatura Nawiewu : ";
            // 
            // PIDLabel
            // 
            PIDLabel.AutoSize = true;
            PIDLabel.Font = new Font("Segoe UI", 18F);
            PIDLabel.Location = new Point(1081, 718);
            PIDLabel.Name = "PIDLabel";
            PIDLabel.Size = new Size(336, 41);
            PIDLabel.TabIndex = 48;
            PIDLabel.Text = "Temperatura Nawiewu : ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1662, 773);
            Controls.Add(PIDLabel);
            Controls.Add(PILabel);
            Controls.Add(AktualnaPLabel);
            Controls.Add(AktualnaNLabel);
            Controls.Add(AlarmFiltrWyButton);
            Controls.Add(AlarmFiltrNButton);
            Controls.Add(AlarmFrostNButton);
            Controls.Add(AlarmFrostBypassButton);
            Controls.Add(PrzepustnicaBypass);
            Controls.Add(PrzepustnicaWywiew);
            Controls.Add(PrzepustnicaCzerp);
            Controls.Add(ZastosujButton);
            Controls.Add(ChłodnicaStanButton);
            Controls.Add(StanNButton);
            Controls.Add(PompaChLabel);
            Controls.Add(PompaNLabel);
            Controls.Add(TemperaturaZTextBox);
            Controls.Add(TemperaturaPTextBox);
            Controls.Add(TemperaturaNTextBox);
            Controls.Add(TempCzTextBox);
            Controls.Add(TempZLabel);
            Controls.Add(FiltrWylabel);
            Controls.Add(FiltrCzlabel);
            Controls.Add(FrostBlabel);
            Controls.Add(FrostNlabel);
            Controls.Add(PozarLabel);
            Controls.Add(TempPomLabel);
            Controls.Add(TempNawLabel);
            Controls.Add(TCzLabel);
            Controls.Add(LiczbaZaworCh);
            Controls.Add(LiczbaZaworN);
            Controls.Add(ZaworCh);
            Controls.Add(ZaworNa);
            Controls.Add(FiltrWy);
            Controls.Add(FiltrCz);
            Controls.Add(FrostB);
            Controls.Add(FrostN);
            Controls.Add(Pozar);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private OpenFileDialog openFileDialog1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button Pozar;
        private Button FrostN;
        private Button FrostB;
        private Button FiltrCz;
        private Button FiltrWy;
        private ProgressBar ZaworNa;
        private ProgressBar ZaworCh;
        private Label LiczbaZaworN;
        private Label LiczbaZaworCh;
        private Label TempNawLabel;
        private Label TempPomLabel;
        private Label PozarLabel;
        private Label FrostNlabel;
        private Label FrostBlabel;
        private Label FiltrCzlabel;
        private Label FiltrWylabel;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private Label TempZLabel;
        private Label TCzLabel;
        private TextBox TempCzTextBox;
        private TextBox TemperaturaNTextBox;
        private TextBox TemperaturaPTextBox;
        private TextBox TemperaturaZTextBox;
        private Label PompaNLabel;
        private Label PompaChLabel;
        private Button StanNButton;
        private Button ChłodnicaStanButton;
        private Button ZastosujButton;
        private System.Windows.Forms.Timer timer1;
        private Button PrzepustnicaCzerp;
        private Button PrzepustnicaWywiew;
        private Button PrzepustnicaBypass;
        private Button AlarmFrostBypassButton;
        private Button AlarmFrostNButton;
        private PictureBox pictureBox1;
        private Button AlarmFiltrNButton;
        private Button AlarmFiltrWyButton;
        private Label AktualnaNLabel;
        private Label AktualnaPLabel;
        private Label PILabel;
        private Label PIDLabel;
    }
}
