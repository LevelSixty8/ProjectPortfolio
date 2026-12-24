using System;
using System.Drawing;
using System.Windows.Forms;

namespace CypherWinFormsClient
{
    public partial class Form1 : Form
    {
        private TextBox txtMessage;
        private TextBox txtSeed;
        private TextBox txtEncrypted;
        private TextBox txtReceived;
        private TextBox txtReceiverSeed;
        private TextBox txtDecrypted;

        private Button btnEncrypt;
        private Button btnSendToReceiver;
        private Button btnDecrypt;
        private Button btnReturn;

        private string encryptedMessage = "";

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            this.Text = "Cypher Encryption and Decryption Client";
            this.Size = new Size(850, 430);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblSenderTitle = new Label();
            lblSenderTitle.Text = "Sender Page";
            lblSenderTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSenderTitle.Location = new Point(30, 20);
            lblSenderTitle.AutoSize = true;
            this.Controls.Add(lblSenderTitle);

            Label lblMessage = new Label();
            lblMessage.Text = "Please type your message in the text box";
            lblMessage.Location = new Point(30, 60);
            lblMessage.AutoSize = true;
            this.Controls.Add(lblMessage);

            txtMessage = new TextBox();
            txtMessage.Location = new Point(30, 85);
            txtMessage.Size = new Size(330, 25);
            this.Controls.Add(txtMessage);

            Label lblSeed = new Label();
            lblSeed.Text = "Enter seed";
            lblSeed.Location = new Point(30, 120);
            lblSeed.AutoSize = true;
            this.Controls.Add(lblSeed);

            txtSeed = new TextBox();
            txtSeed.Location = new Point(30, 145);
            txtSeed.Size = new Size(100, 25);
            this.Controls.Add(txtSeed);

            btnEncrypt = new Button();
            btnEncrypt.Text = "Encrypt Now";
            btnEncrypt.Location = new Point(30, 185);
            btnEncrypt.Size = new Size(120, 35);
            btnEncrypt.Click += btnEncrypt_Click;
            this.Controls.Add(btnEncrypt);

            Label lblEncrypted = new Label();
            lblEncrypted.Text = "Encrypted message";
            lblEncrypted.Location = new Point(30, 235);
            lblEncrypted.AutoSize = true;
            this.Controls.Add(lblEncrypted);

            txtEncrypted = new TextBox();
            txtEncrypted.Location = new Point(30, 260);
            txtEncrypted.Size = new Size(330, 25);
            txtEncrypted.ReadOnly = true;
            this.Controls.Add(txtEncrypted);

            btnSendToReceiver = new Button();
            btnSendToReceiver.Text = "Send to Receiver";
            btnSendToReceiver.Location = new Point(30, 305);
            btnSendToReceiver.Size = new Size(140, 35);
            btnSendToReceiver.Click += btnSendToReceiver_Click;
            this.Controls.Add(btnSendToReceiver);

            Label lblReceiverTitle = new Label();
            lblReceiverTitle.Text = "Receiver Page";
            lblReceiverTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblReceiverTitle.Location = new Point(450, 20);
            lblReceiverTitle.AutoSize = true;
            this.Controls.Add(lblReceiverTitle);

            Label lblReceived = new Label();
            lblReceived.Text = "The message received";
            lblReceived.Location = new Point(450, 60);
            lblReceived.AutoSize = true;
            this.Controls.Add(lblReceived);

            txtReceived = new TextBox();
            txtReceived.Location = new Point(450, 85);
            txtReceived.Size = new Size(330, 25);
            txtReceived.ReadOnly = true;
            this.Controls.Add(txtReceived);

            Label lblReceiverSeed = new Label();
            lblReceiverSeed.Text = "Enter seed";
            lblReceiverSeed.Location = new Point(450, 120);
            lblReceiverSeed.AutoSize = true;
            this.Controls.Add(lblReceiverSeed);

            txtReceiverSeed = new TextBox();
            txtReceiverSeed.Location = new Point(450, 145);
            txtReceiverSeed.Size = new Size(100, 25);
            this.Controls.Add(txtReceiverSeed);

            btnDecrypt = new Button();
            btnDecrypt.Text = "Decrypt Now";
            btnDecrypt.Location = new Point(450, 185);
            btnDecrypt.Size = new Size(120, 35);
            btnDecrypt.Click += btnDecrypt_Click;
            this.Controls.Add(btnDecrypt);

            Label lblDecrypted = new Label();
            lblDecrypted.Text = "Decrypted message";
            lblDecrypted.Location = new Point(450, 235);
            lblDecrypted.AutoSize = true;
            this.Controls.Add(lblDecrypted);

            txtDecrypted = new TextBox();
            txtDecrypted.Location = new Point(450, 260);
            txtDecrypted.Size = new Size(330, 25);
            txtDecrypted.ReadOnly = true;
            this.Controls.Add(txtDecrypted);

            btnReturn = new Button();
            btnReturn.Text = "Return to Sender Page";
            btnReturn.Location = new Point(450, 305);
            btnReturn.Size = new Size(170, 35);
            btnReturn.Click += btnReturn_Click;
            this.Controls.Add(btnReturn);
        }

        private int GetSeed(TextBox seedBox)
        {
            int seed;

            if (!int.TryParse(seedBox.Text, out seed))
            {
                MessageBox.Show("Please enter a valid integer seed between 2 and 5.");
                return 2;
            }

            if (seed < 2 || seed > 5)
            {
                MessageBox.Show("Seed must be between 2 and 5. The service will adjust it.");
            }

            return seed;
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            CypherServiceRef.Service1Client proxy = new CypherServiceRef.Service1Client();

            int seed = GetSeed(txtSeed);
            encryptedMessage = proxy.cypherencrypt(txtMessage.Text, seed);

            txtEncrypted.Text = encryptedMessage;

            proxy.Close();
        }

        private void btnSendToReceiver_Click(object sender, EventArgs e)
        {
            txtReceived.Text = encryptedMessage;
            txtReceiverSeed.Text = txtSeed.Text;
            MessageBox.Show("Message sent to receiver.");
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            CypherServiceRef.Service1Client proxy = new CypherServiceRef.Service1Client();

            int seed = GetSeed(txtReceiverSeed);
            string decrypted = proxy.cypherdecrypt(txtReceived.Text, seed);

            txtDecrypted.Text = decrypted;

            proxy.Close();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Returning to sender now.");
        }
}
}