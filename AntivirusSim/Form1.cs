using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AntivirusSim
{
    public partial class Form1 : Form
    {
        private Button btnCreateTestVirus, btnSelectFile, btnScan, btnQuarantine;
        private Label lblPathTitle, lblPath, lblVerdictTitle, lblVerdict;
        private TextBox txtReason;

        private string selectedFilePath;

        public Form1()
        {
            InitializeComponent();
            BuildUi();   // Designer'a bağımlı değil
        }

        private void BuildUi()
        {
            // Form ayarları
            this.Text = "Antivirus Simulator";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 720;
            this.Height = 480;

            // Butonlar
            btnCreateTestVirus = new Button { Text = "Test Virüsü Oluştur", Left = 20, Top = 20, Width = 160, Height = 35 };
            btnSelectFile = new Button { Text = "Dosya Seç", Left = 200, Top = 20, Width = 120, Height = 35 };
            btnScan = new Button { Text = "Tara", Left = 340, Top = 20, Width = 120, Height = 35 };
            btnQuarantine = new Button { Text = "Karantinaya Al", Left = 480, Top = 20, Width = 160, Height = 35, Enabled = false };

            // Label'lar
            lblPathTitle = new Label { Text = "Seçilen Dosya:", Left = 20, Top = 75, AutoSize = true };
            lblPath = new Label { Text = "-", Left = 130, Top = 75, Width = 520 };

            lblVerdictTitle = new Label { Text = "Sonuç:", Left = 20, Top = 105, AutoSize = true };
            lblVerdict = new Label { Text = "-", Left = 130, Top = 105, Width = 520 };

            // TextBox
            txtReason = new TextBox
            {
                Left = 20,
                Top = 140,
                Width = 620,
                Height = 270,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical
            };

            // Eventler
            btnCreateTestVirus.Click += btnCreateTestVirus_Click;
            btnSelectFile.Click += btnSelectFile_Click;
            btnScan.Click += btnScan_Click;
            btnQuarantine.Click += btnQuarantine_Click;

            // Ekle
            this.Controls.Add(btnCreateTestVirus);
            this.Controls.Add(btnSelectFile);
            this.Controls.Add(btnScan);
            this.Controls.Add(btnQuarantine);

            this.Controls.Add(lblPathTitle);
            this.Controls.Add(lblPath);
            this.Controls.Add(lblVerdictTitle);
            this.Controls.Add(lblVerdict);

            this.Controls.Add(txtReason);
        }

        private void btnCreateTestVirus_Click(object sender, EventArgs e)
        {
            string eicar =
                "X5O!P%@AP[4\\PZX54(P^)7CC)7}$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*";

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "eicar.txt");
            File.WriteAllText(path, eicar, Encoding.UTF8);

            MessageBox.Show("Test virüsü oluşturuldu:\n" + path);
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Tüm Dosyalar (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = ofd.FileName;
                    lblPath.Text = selectedFilePath;

                    lblVerdict.Text = "-";
                    txtReason.Text = "";
                    btnQuarantine.Enabled = false;
                }
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
            {
                MessageBox.Show("Önce dosya seç.");
                return;
            }

            string content = File.ReadAllText(selectedFilePath, Encoding.UTF8);

            if (content.Contains("EICAR-STANDARD-ANTIVIRUS-TEST-FILE"))
            {
                lblVerdict.Text = "INFECTED (TEST)";
                txtReason.Text = "EICAR test imzası bulundu.\r\n(Zararsız test dosyası)";
                btnQuarantine.Enabled = true;

                Log("INFECTED", selectedFilePath);
            }
            else
            {
                lblVerdict.Text = "CLEAN";
                txtReason.Text = "Herhangi bir tehdit bulunamadı.";
                btnQuarantine.Enabled = false;

                Log("CLEAN", selectedFilePath);
            }
        }

        private void btnQuarantine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
                return;

            string quarantineDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Quarantine");
            Directory.CreateDirectory(quarantineDir);

            string newPath = Path.Combine(
                quarantineDir,
                DateTime.Now.ToString("yyyyMMdd_HHmmss_") + Path.GetFileName(selectedFilePath));

            File.Move(selectedFilePath, newPath);

            MessageBox.Show("Dosya karantinaya alındı:\n" + newPath);

            selectedFilePath = null;
            lblPath.Text = "-";
            lblVerdict.Text = "-";
            txtReason.Text = "";
            btnQuarantine.Enabled = false;
        }

        private void Log(string result, string file)
        {
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scan_log.txt");
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {result} | {file}";
            File.AppendAllText(logPath, line + Environment.NewLine);
        }
    }
}
