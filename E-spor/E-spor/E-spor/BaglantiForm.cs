using Npgsql;

namespace E_spor
{
    public class BaglantiForm : Form
    {
        private readonly TextBox txtHost;
        private readonly TextBox txtPort;
        private readonly TextBox txtDatabase;
        private readonly TextBox txtUsername;
        private readonly TextBox txtPassword;
        private readonly Button btnBaglan;
        private readonly Button btnIptal;

        public string BaglantiCumlesi { get; private set; } = string.Empty;

        public BaglantiForm()
        {
            Text = "PostgreSQL Veritabani Baglantisi";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(380, 265);
            BackColor = Color.WhiteSmoke;

            var lblHost = new Label { Text = "Sunucu (Host):", Location = new Point(20, 22), AutoSize = true };
            txtHost = new TextBox { Text = "localhost", Location = new Point(145, 19), Size = new Size(210, 25) };

            var lblPort = new Label { Text = "Port:", Location = new Point(20, 58), AutoSize = true };
            txtPort = new TextBox { Text = "5432", Location = new Point(145, 55), Size = new Size(210, 25) };

            var lblDb = new Label { Text = "Veritabani Adi:", Location = new Point(20, 94), AutoSize = true };
            txtDatabase = new TextBox { Text = "ESpor Tournament", Location = new Point(145, 91), Size = new Size(210, 25) };

            var lblUser = new Label { Text = "Kullanici Adi:", Location = new Point(20, 130), AutoSize = true };
            txtUsername = new TextBox { Text = "postgres", Location = new Point(145, 127), Size = new Size(210, 25) };

            var lblPass = new Label { Text = "Sifre:", Location = new Point(20, 166), AutoSize = true };
            txtPassword = new TextBox
            {
                Location = new Point(145, 163),
                Size = new Size(210, 25),
                UseSystemPasswordChar = true,
                PlaceholderText = "PostgreSQL sifrenizi girin"
            };

            btnBaglan = new Button
            {
                Text = "Baglan",
                Location = new Point(145, 208),
                Size = new Size(100, 34),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnBaglan.Click += BtnBaglan_Click;

            btnIptal = new Button
            {
                Text = "Iptal",
                Location = new Point(255, 208),
                Size = new Size(100, 34),
                DialogResult = DialogResult.Cancel
            };

            Controls.AddRange(new Control[]
            {
                lblHost, txtHost,
                lblPort, txtPort,
                lblDb, txtDatabase,
                lblUser, txtUsername,
                lblPass, txtPassword,
                btnBaglan, btnIptal
            });

            AcceptButton = btnBaglan;
            CancelButton = btnIptal;
            ActiveControl = txtPassword;
        }

        private void BtnBaglan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port <= 0)
            {
                MessageBox.Show("Gecerli bir port numarasi girin (orn. 5432).", "Uyari",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = txtHost.Text.Trim(),
                Port = port,
                Database = txtDatabase.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };

            try
            {
                btnBaglan.Enabled = false;
                using var conn = new NpgsqlConnection(builder.ConnectionString);
                conn.Open();
                BaglantiCumlesi = builder.ConnectionString;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanina baglanilamadi:\n\n" + ex.Message, "Baglanti Hatasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnBaglan.Enabled = true;
            }
        }
    }
}
