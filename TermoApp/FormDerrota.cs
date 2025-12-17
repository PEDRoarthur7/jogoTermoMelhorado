using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using TermoApp.Properties;

namespace TermoApp
{
    public partial class FormDerrota : Form
    {
        public FormDerrota(string palavraCorreta)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.ClientSize = new Size(400, 420);
            this.Text = "Fim de jogo";

            PictureBox img = new PictureBox();
            img.SizeMode = PictureBoxSizeMode.Zoom;
            img.Dock = DockStyle.Top;
            img.Height = 200;

            // 🔹 Caminho seguro para a imagem (funciona mesmo compilado)
            var caminhoImagem = Resources.derrota;
            if (caminhoImagem != null)
            {
                img.Image = caminhoImagem;
            }
            else
            {
                // fallback visual se a imagem não existir
                img.BackColor = Color.FromArgb(50, 0, 0);
                Label semImg = new Label
                {
                    Text = "Imagem de derrota não encontrada",
                    ForeColor = Color.Gray,
                    Font = new Font("Bahnschrift", 12, FontStyle.Italic),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                img.Controls.Add(semImg);
            }

            Label lblMsg = new Label();
            lblMsg.Text = "💀 VOCÊ PERDEU!";
            lblMsg.Font = new Font("Bahnschrift", 20, FontStyle.Bold);
            lblMsg.ForeColor = Color.FromArgb(255, 215, 0);
            lblMsg.TextAlign = ContentAlignment.MiddleCenter;
            lblMsg.Dock = DockStyle.Top;
            lblMsg.Height = 60;

            Label lblPalavra = new Label();
            lblPalavra.Text = $"A palavra era: {palavraCorreta.ToUpper()}";
            lblPalavra.Font = new Font("Bahnschrift", 16, FontStyle.Regular);
            lblPalavra.ForeColor = Color.White;
            lblPalavra.TextAlign = ContentAlignment.MiddleCenter;
            lblPalavra.Dock = DockStyle.Top;
            lblPalavra.Height = 60;

            Button btnOk = new Button();
            btnOk.Text = "TENTAR NOVAMENTE";
            btnOk.Font = new Font("Bahnschrift", 12, FontStyle.Bold);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.BackColor = Color.FromArgb(138, 43, 226);
            btnOk.ForeColor = Color.White;
            btnOk.Height = 50;
            btnOk.Width = 250;
            btnOk.Top = 320;
            btnOk.Left = (this.ClientSize.Width - btnOk.Width) / 2;
            btnOk.Anchor = AnchorStyles.Bottom;
            btnOk.Click += (s, e) => this.Close();

            this.Controls.Add(btnOk);
            this.Controls.Add(lblPalavra);
            this.Controls.Add(lblMsg);
            this.Controls.Add(img);
        }
    }
}


