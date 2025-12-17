using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TermoLib;

namespace TermoApp
{
    public partial class FormJogo : Form
    {
        public Termo termo;
        int coluna = 1;
        Button botaoSelecionado = null;

        public FormJogo()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            Resetbtn.FlatStyle = FlatStyle.Flat;
            Resetbtn.FlatAppearance.BorderSize = 0;
            Resetbtn.UseVisualStyleBackColor = false;
            Resetbtn.BackColor = Color.FromArgb(1, Color.White);
            Resetbtn.ForeColor = Color.Black;
            Resetbtn.Font = new Font("Bahnschrift", 14, FontStyle.Bold);
            Resetbtn.TextAlign = ContentAlignment.MiddleCenter;
            Resetbtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            Font fonteTabuleiro = new Font("Bahnschrift", 22, FontStyle.Bold);
            Font fonteTeclado = new Font("Bahnschrift", 14, FontStyle.Bold);

            groupBox1.BackColor = Color.Transparent;
            groupBox2.BackColor = Color.Transparent;

            foreach (Control c in groupBox1.Controls)
            {
                if (c is Button b)
                {
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                    b.UseVisualStyleBackColor = false;
                    b.BackColor = Color.FromArgb(80, Color.White);
                    b.ForeColor = Color.Black;
                    b.Font = fonteTabuleiro;
                    b.TextAlign = ContentAlignment.MiddleCenter;
                    b.Click += btnTabuleiro_Click;
                }
            }

            foreach (Control c in groupBox2.Controls)
            {
                if (c is Button b)
                {
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                    b.UseVisualStyleBackColor = false;
                    b.BackColor = Color.FromArgb(80, Color.White);
                    b.ForeColor = Color.Black;
                    b.Font = fonteTeclado;
                    b.TextAlign = ContentAlignment.MiddleCenter;
                }
            }

            // termo = new Termo(); // <--- MUDANÇA AQUI (linha removida)
            this.Load += FormJogo_Load; // <--- MUDANÇA AQUI (linha adicionada)

            this.KeyPreview = true;
            this.KeyDown += FormJogo_KeyDown;
            this.ActiveControl = null;
            this.Focus();
        }

        // <--- MUDANÇA AQUI (MÉTODO INTEIRO ADICIONADO)
        // Este método roda quando o formulário termina de carregar
        private async void FormJogo_Load(object sender, EventArgs e)
        {
            try
            {
                // Tenta carregar da Internet
                string url = "https://raw.githubusercontent.com/Casdak7/palavras/master/palavras.txt";
                termo = await Termo.CriarJogoOnlineAsync(url);
            }
            catch (Exception ex)
            {
                // Se falhar, mostra o erro e carrega o jogo local
                MessageBox.Show("Falha ao carregar palavras da internet. Usando lista local.\nErro: " + ex.Message,
                                "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                termo = Termo.CriarJogoLocal("Palavras.txt");
            }
        }


        private void FormJogo_KeyDown(object sender, KeyEventArgs e)
        {
            string key = e.KeyCode.ToString().ToUpper();

            if (e.KeyCode == Keys.Enter)
            {
                btnEnter_Click(null, null);
                return;
            }

            if (e.KeyCode == Keys.Back)
            {
                btnBackspace_Click(null, null);
                return;
            }

            if (key.Length == 1 && key[0] >= 'A' && key[0] <= 'Z')
            {
                Control[] botoes = this.Controls.Find("btn" + key, true);
                if (botoes.Length > 0 && botoes[0] is Button botao)
                {
                    btnTeclado_Click(botao, EventArgs.Empty);
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnEnter_Click(null, null);
                return true;
            }
            if (keyData == Keys.Back)
            {
                btnBackspace_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnTabuleiro_Click(object sender, EventArgs e)
        {
            if (botaoSelecionado != null)
            {
                botaoSelecionado.FlatAppearance.BorderSize = 0;
            }

            botaoSelecionado = (Button)sender;

            // <--- CORREÇÃO DE BUGZINHO (adicionei .termo)
            // Se o 'termo' não for carregado a tempo, isso pode dar erro.
            // Vamos adicionar uma verificação.
            if (termo == null || !botaoSelecionado.Name.StartsWith("btn" + termo.palavraAtual))
            {
                botaoSelecionado = null;
                return;
            }

            botaoSelecionado.FlatAppearance.BorderSize = 2;
            botaoSelecionado.FlatAppearance.BorderColor = Color.DodgerBlue;
        }

        private void btnTeclado_Click(object sender, EventArgs e)
        {
            // Adiciona uma verificação para evitar erro se 'termo' ainda não carregou
            if (termo == null) return;

            var button = (Button)sender;
            var letra = button.Text;

            if (botaoSelecionado != null)
            {
                botaoSelecionado.Text = letra;
                botaoSelecionado.FlatAppearance.BorderSize = 0;
                botaoSelecionado = null;
            }
            else
            {
                for (int i = 1; i <= 5; i++)
                {
                    var nomeBotao = $"btn{termo.palavraAtual}{i}";
                    var botao = RetornaBotao(nomeBotao);
                    if (string.IsNullOrEmpty(botao.Text))
                    {
                        botao.Text = letra;
                        break;
                    }
                }
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            // Adiciona uma verificação para evitar erro se 'termo' ainda não carregou
            if (termo == null) return;

            var palavra = "";
            for (int i = 1; i <= 5; i++)
            {
                var nomeBotao = $"btn{termo.palavraAtual}{i}";
                var botao = RetornaBotao(nomeBotao);
                palavra += botao.Text;
            }

            if (palavra.Length < 5)
                return;

            try
            {
                termo.ChecaPalavra(palavra);
                AtualizaTabuleiro();

                bool ganhou = true;

                // evita erro se ainda não houver linha anterior preenchida
                int linhaIndex = termo.palavraAtual - 2;
                if (linhaIndex < 0 || linhaIndex >= termo.tabuleiro.Count)
                    ganhou = false;
                else
                {
                    for (int i = 0; i < 5; i++)
                    {
                        if (termo.tabuleiro[linhaIndex][i].Cor != 'V')
                        {
                            ganhou = false;
                            break;
                        }
                    }
                }


                if (ganhou)
                {
                    MessageBox.Show("🎉 Você acertou a palavra!", "Parabéns");
                    foreach (Control c in groupBox2.Controls)
                        if (c is Button b) b.Enabled = false;
                    return;
                }
                if (termo.palavraAtual > 6)
                {
                    string palavraSecreta = ObterPalavraSecreta();
                    var derrota = new FormDerrota(palavraSecreta);
                    derrota.ShowDialog();
                }

                coluna = 1;
                this.ActiveControl = null;
                this.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Palavra inválida", MessageBoxButtons.OK, MessageBoxIcon.Error);

                for (int i = 1; i <= 5; i++)
                {
                    var nomeBotao = $"btn{termo.palavraAtual}{i}";
                    var botao = RetornaBotao(nomeBotao);
                    botao.Text = "";
                }

                coluna = 1;
                this.ActiveControl = null;
                this.Focus();
            }
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            // Adiciona uma verificação para evitar erro se 'termo' ainda não carregou
            if (termo == null) return;

            if (botaoSelecionado != null)
            {
                botaoSelecionado.Text = "";
                botaoSelecionado.FlatAppearance.BorderSize = 0;
                botaoSelecionado = null;
                return;
            }


            int ultimaPreenchida = 0;
            for (int i = 1; i <= 5; i++)
            {
                var nomeBotao = $"btn{termo.palavraAtual}{i}";
                var botao = RetornaBotao(nomeBotao);
                if (!string.IsNullOrEmpty(botao.Text))
                    ultimaPreenchida = i;
            }

            if (ultimaPreenchida == 0)
                return;

            var nomeUlt = $"btn{termo.palavraAtual}{ultimaPreenchida}";
            var botaoUlt = RetornaBotao(nomeUlt);
            botaoUlt.Text = "";


            coluna = Math.Max(1, ultimaPreenchida);
        }


        private Button RetornaBotao(string name)
        {
            return (Button)Controls.Find(name, true)[0];
        }

        private void AtualizaTabuleiro()
        {
            Color corCorreta = Color.FromArgb(138, 43, 226);   // Roxo Royale
            Color corParcial = Color.FromArgb(255, 215, 0);    // Dourado
            Color corErrada = Color.FromArgb(30, 30, 30);      // Preto
            Color corPadrao = Color.FromArgb(150, 220, 0, 255); // Elixir translúcido

            // Protege contra índices inválidos
            int linhaIndex = termo.palavraAtual - 2;
            if (linhaIndex < 0 || linhaIndex >= termo.tabuleiro.Count)
                return;

            var linha = termo.tabuleiro[linhaIndex];

            for (int col = 1; col <= 5; col++)
            {
                if (col - 1 >= linha.Count) break; // segurança extra

                var letra = linha[col - 1];
                var nomeBotaoTab = $"btn{linhaIndex + 1}{col}";
                var botaoTab = RetornaBotao(nomeBotaoTab);

                var nomeBotaoKey = $"btn{letra.Caracter}";
                var botoesKey = Controls.Find(nomeBotaoKey, true);

                if (letra.Cor == 'V') // posição correta
                {
                    botaoTab.BackColor = corCorreta;
                    if (botoesKey.Length > 0 && botoesKey[0] is Button b1)
                        b1.BackColor = corCorreta;
                }
                else if (letra.Cor == 'A') // letra fora de posição
                {
                    botaoTab.BackColor = corParcial;
                    if (botoesKey.Length > 0 && botoesKey[0] is Button b2 && b2.BackColor != corCorreta)
                        b2.BackColor = corParcial;
                }
                else // errada
                {
                    botaoTab.BackColor = corErrada;
                    if (botoesKey.Length > 0 && botoesKey[0] is Button b3 && b3.BackColor != corCorreta && b3.BackColor != corParcial)
                        b3.BackColor = corErrada;
                }
            }

            // Atualiza o teclado
            foreach (Control c in groupBox2.Controls)
            {
                if (c is Button b)
                {
                    if (b.BackColor == SystemColors.Control || b.BackColor == Color.FromArgb(80, Color.White))
                    {
                        b.BackColor = corPadrao;
                        b.ForeColor = Color.White;
                    }
                    else if (b.BackColor == corErrada)
                        b.ForeColor = Color.Gray;
                    else
                        b.ForeColor = Color.Black;
                }
            }
        }

        private string ObterPalavraSecreta()
        {
            try
            {
                // Se 'termo' for nulo, retorna logo
                if (termo == null) return "(desconhecida)";

                var type = termo.GetType();


                var field = type.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                .FirstOrDefault(f => f.Name.ToLower().Contains("palavra"));
                if (field != null)
                {
                    var valor = field.GetValue(termo)?.ToString();
                    if (!string.IsNullOrEmpty(valor))
                        return valor;
                }


                var prop = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                .FirstOrDefault(p => p.Name.ToLower().Contains("palavra"));
                if (prop != null)
                {
                    var valor = prop.GetValue(termo)?.ToString();
                    if (!string.IsNullOrEmpty(valor))
                        return valor;
                }
            }
            catch { }

            return "(desconhecida)";
        }


        // <--- MUDANÇA AQUI (adicionado "async")
        private async void Resetbtn_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Text = "";
                    btn.BackColor = Color.FromArgb(80, Color.White);
                    btn.Enabled = true;
                    btn.FlatAppearance.BorderSize = 0;
                }
            }

            foreach (Control ctrl in groupBox2.Controls)
            {
                if (ctrl is Button btn)
                {
                    if (btn.Name == "btnEnter" || btn.Name == "btnBackspace")
                        continue;

                    btn.BackColor = Color.FromArgb(80, Color.White);
                    btn.Enabled = true;
                }
            }

            // <--- MUDANÇA AQUI (bloco "try/catch" substituiu o "new Termo()")
            try
            {
                // Tenta carregar da Internet
                string url = "https://raw.githubusercontent.com/Casdak7/palavras/master/palavras.txt";
                termo = await Termo.CriarJogoOnlineAsync(url);
            }
            catch (Exception ex)
            {
                // Se falhar, mostra o erro e carrega o jogo local
                MessageBox.Show("Falha ao carregar palavras da internet. Usando lista local.\nErro: " + ex.Message,
                                "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                termo = Termo.CriarJogoLocal("Palavras.txt");
            }
            // <--- FIM DA MUDANÇA


            coluna = 1;
            botaoSelecionado = null;

            this.ActiveControl = null;
            this.Focus();
        }
    }
}