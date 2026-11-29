using System.Drawing.Printing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.IO;

namespace Criptografia
{
    public partial class frmPrincipal : Form
    {
        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern IntPtr CriptografaUTF16(string texto, string chave, StringBuilder erro);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern IntPtr DesCriptografaUTF16(string texto, string chave, StringBuilder erro);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern IntPtr CriptografaUTF8(string texto, string chave, StringBuilder erro);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern IntPtr DesCriptografaUTF8(string texto, string chave, StringBuilder erro);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern IntPtr CriptografaModoCompativel(string texto, string chave, StringBuilder erro);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern IntPtr DesCriptografaModoCompativel(string texto, string chave, StringBuilder erro);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern IntPtr CriptografiaAssimetrica(string texto, string chave, StringBuilder erro, ushort saidaTamanhoFixo);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern void RaionCrypto_LiberarMemoria(IntPtr ponteiro);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private static extern bool StringParaArrayInteiro(string texto, [Out] ushort[] saida);

        [DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr ArrayInteiroParaString([In] ushort[] entrada, int tamanhoEntrada);

        private void Alerta(string mensagem)
        {
            MessageBox.Show(
                mensagem,
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        private void Informacao(string mensagem)
        {
            MessageBox.Show(
                mensagem,
                "Informação",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        private void Erro(string mensagem)
        {
            MessageBox.Show(
                mensagem,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        private bool Pergunta(string mensagem)
        {
            return MessageBox.Show(
                mensagem,
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;
        }

        private void AtivaDesativaComponentes(Control sender, bool acao, params string[] excecoes)
        {
            foreach (Control componente in sender.Controls)
            {
                bool autorizar = !excecoes.Any(
                    nome => string.Equals(nome, componente.Name, StringComparison.OrdinalIgnoreCase)
                );

                if (autorizar)
                {
                    if (componente is TextBox ||
                        componente is Button ||
                        componente is CheckBox ||
                        componente is RadioButton ||
                        componente is ComboBox ||
                        componente is RichTextBox)
                    {
                        componente.Enabled = acao;
                    }
                }

                if (componente is Panel ||
                    componente is GroupBox ||
                    componente is TabPage)
                {
                    AtivaDesativaComponentes(componente, acao, excecoes);
                }
            }
        }

        private void LimparTela()
        {
            txtInicial.Clear();
            txtSaida.Clear();
            txtChave.Clear();
            btnSalvar.Tag = 0;
        }

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Shown(object sender, EventArgs e)
        {
            LimparTela();

            toolTipPrincipal.SetToolTip(btnColar, "Colar da Área de Transferência");
            toolTipPrincipal.SetToolTip(btnAbrir, "Abrir arquivo criptografado anteriormente");
            toolTipPrincipal.SetToolTip(btnLimpar, "Limpar tudo");

            toolTipPrincipal.SetToolTip(btnAreaTransferencia, "Copiar resultado para a Área de Transferência");
            toolTipPrincipal.SetToolTip(btnSalvar, "Salvar em arquivo (texto plano)");

            toolTipPrincipal.SetToolTip(rbAssimetrica, "Criptografia destinada a senhas, utilizando Modo Compatível de caracteres.");
            toolTipPrincipal.SetToolTip(rbModoCompativel, "Modo Compatível. Criptografia utiliza um conjunto limitado de caracteres, visando manter a compatibilidade com diferentes sistemas.");
            toolTipPrincipal.SetToolTip(rbUTF8, "Criptografia com suporte a caracteres representados no padrão UTF-8.");
            toolTipPrincipal.SetToolTip(rbUTF16, "Criptografia com suporte a caracteres Unicode UTF-16.");
        }
        private void chkVerChave_Click(object sender, EventArgs e)
        {
            if (chkVerChave.Checked)
            {
                txtChave.PasswordChar = '\0';
            }
            else
            {
                txtChave.PasswordChar = (char)42;
            }
        }
        private void frmPrincipal_Resize(object sender, EventArgs e)
        {
            const int DISTANCIA_ENTRE_ITENS = 5;
            const int MARGENS = 16;

            txtInicial.Width = this.Width - ((txtInicial.Left * 2) + MARGENS);
            txtInicial.Height = (this.Height / 2) - (lblInicial.Top + lblInicial.Height + (DISTANCIA_ENTRE_ITENS * 6) + ((btnCriptografar.Height + (DISTANCIA_ENTRE_ITENS * 2)) / 2) + DISTANCIA_ENTRE_ITENS);

            lblSaida.Top = txtInicial.Top + txtInicial.Height + DISTANCIA_ENTRE_ITENS;
            txtSaida.Top = lblSaida.Top + lblSaida.Height + (DISTANCIA_ENTRE_ITENS * 2);

            txtSaida.Width = txtInicial.Width;
            txtSaida.Height = txtInicial.Height;
            btnAreaTransferencia.Top = lblSaida.Top - 2;
            btnSalvar.Top = lblSaida.Top - 2;

            btnCriptografar.Top = txtSaida.Top + txtSaida.Height + (DISTANCIA_ENTRE_ITENS * 2);
            btnDescriptografar.Top = btnCriptografar.Top;
            lblChave.Top = btnCriptografar.Top + 2;
            chkVerChave.Top = btnCriptografar.Top + 1;
            txtChave.Top = btnCriptografar.Top + lblChave.Height + DISTANCIA_ENTRE_ITENS + 2;
            txtChave.Width = (txtSaida.Width + txtSaida.Left) - txtChave.Left;

            lnkURL.Top = txtChave.Top + txtChave.Height + (DISTANCIA_ENTRE_ITENS * 2) +2;
            lnkURL.Left = (this.Width - lnkURL.Width) / 2;

            if (txtChave.Width > 750)
            {
                txtChave.Width = 750;
            }
            else if (txtChave.Width < lblChave.Width)
            {
                txtChave.Width = lblChave.Width;
            }
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparTela();
        }

        private void btnColar_Click(object sender, EventArgs e)
        {
            AtivaDesativaComponentes(this, false);

            txtInicial.Clear();

            if (Clipboard.ContainsText())
                txtInicial.Paste();

            AtivaDesativaComponentes(this, true);
        }

        private void btnAreaTransferencia_Click(object sender, EventArgs e)
        {
            AtivaDesativaComponentes(this, false, []);

            if (!string.IsNullOrWhiteSpace(txtSaida.Text))
                Clipboard.SetText(txtSaida.Text);

            AtivaDesativaComponentes(this, true, []);
        }

        private void lnkURL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = lnkURL.Text,
                    UseShellExecute = true
                }
            );
        }

        private void btnCriptografar_Click(object sender, EventArgs e)
        {
            string textoOriginal, textoSaida = "", textoVerificacao;
            IntPtr textoSaidaPtr, textoVerificacaoPtr;
            StringBuilder erroBuffer = new StringBuilder(256);

            if (!rbAssimetrica.Checked &&
                !rbModoCompativel.Checked &&
                !rbUTF8.Checked &&
                !rbUTF16.Checked)
            {
                Alerta("Defina um Modo para Criptografia.");
                return;
            }

            if (txtInicial.Text.Length < 1)
            {
                Alerta("Insira um texto para criptografar.");
                return;
            }

            if (txtChave.Text.Length < 1)
            {
                Alerta("Informe uma Chave para criptografar.");
                return;
            }

            try
            {
                AtivaDesativaComponentes(this, false);
                txtSaida.Clear();
                btnSalvar.Tag = 0;
                Application.DoEvents();

                textoOriginal = txtInicial.Text.Replace("\r\n", "\r");

                if (rbUTF16.Checked)
                {
                    erroBuffer.Clear();

                    textoSaidaPtr = CriptografaUTF16(
                        textoOriginal,
                        txtChave.Text,
                        erroBuffer
                    );

                    if (textoSaidaPtr == IntPtr.Zero)
                    {
                        Erro(erroBuffer.ToString());
                        return;
                    }

                    try
                    {
                        textoSaida = Marshal.PtrToStringUni(textoSaidaPtr)!;
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(textoSaidaPtr);
                    }

                    erroBuffer.Clear();

                    textoVerificacaoPtr = DesCriptografaUTF16(
                        textoSaida,
                        txtChave.Text,
                        erroBuffer
                    );

                    if (textoVerificacaoPtr == IntPtr.Zero)
                    {
                        Erro(erroBuffer.ToString());
                        return;
                    }

                    try
                    {
                        textoVerificacao = Marshal.PtrToStringUni(textoVerificacaoPtr)!;
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(textoVerificacaoPtr);
                    }

                    if (textoVerificacao != textoOriginal)
                    {
                        Erro("Falha na Criptografia!");
                        return;
                    }
                }
                else if (rbUTF8.Checked)
                {
                    erroBuffer.Clear();

                    textoSaidaPtr = CriptografaUTF8(
                        textoOriginal,
                        txtChave.Text,
                        erroBuffer
                    );

                    if (textoSaidaPtr == IntPtr.Zero)
                    {
                        Erro(erroBuffer.ToString());
                        return;
                    }

                    try
                    {
                        textoSaida = Marshal.PtrToStringUni(textoSaidaPtr)!;
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(textoSaidaPtr);
                    }

                    erroBuffer.Clear();

                    textoVerificacaoPtr = DesCriptografaUTF8(
                        textoSaida,
                        txtChave.Text,
                        erroBuffer
                    );

                    if (textoVerificacaoPtr == IntPtr.Zero)
                    {
                        Erro(erroBuffer.ToString());
                        return;
                    }

                    try
                    {
                        textoVerificacao = Marshal.PtrToStringUni(textoVerificacaoPtr)!;
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(textoVerificacaoPtr);
                    }

                    if (textoVerificacao != textoOriginal)
                    {
                        Erro("Falha na Criptografia!");
                        return;
                    }
                }
                else if (rbModoCompativel.Checked)
                {
                    erroBuffer.Clear();

                    textoSaidaPtr = CriptografaModoCompativel(
                        textoOriginal,
                        txtChave.Text,
                        erroBuffer
                    );

                    if (textoSaidaPtr == IntPtr.Zero)
                    {
                        Erro(erroBuffer.ToString());
                        return;
                    }

                    try
                    {
                        textoSaida = Marshal.PtrToStringUni(textoSaidaPtr)!;
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(textoSaidaPtr);
                    }

                    erroBuffer.Clear();

                    textoVerificacaoPtr = DesCriptografaModoCompativel(
                        textoSaida,
                        txtChave.Text,
                        erroBuffer
                    );

                    if (textoVerificacaoPtr == IntPtr.Zero)
                    {
                        Erro(erroBuffer.ToString());
                        return;
                    }

                    try
                    {
                        textoVerificacao = Marshal.PtrToStringUni(textoVerificacaoPtr)!;
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(textoVerificacaoPtr);
                    }

                    if (textoVerificacao != textoOriginal)
                    {
                        Erro("Falha na Criptografia!");
                        return;
                    }
                }
                else
                {
                    erroBuffer.Clear();

                    textoSaidaPtr = CriptografiaAssimetrica(
                        textoOriginal,
                        txtChave.Text,
                        erroBuffer,
                        0
                    );

                    if (textoSaidaPtr == IntPtr.Zero)
                    {
                        Erro(erroBuffer.ToString());
                        return;
                    }

                    try
                    {
                        textoSaida = Marshal.PtrToStringUni(textoSaidaPtr)!;
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(textoSaidaPtr);
                    }
                }

                btnSalvar.Tag = 1;
            }
            finally
            {
                if (Convert.ToInt32(btnSalvar.Tag) == 0)
                {
                    Erro("Falha na Criptografia! Operação não foi efetuada.");
                }
                else
                {
                    txtSaida.Text = textoSaida;

                    if (rbAssimetrica.Checked)
                        btnSalvar.Tag = 0;
                }

                AtivaDesativaComponentes(this, true);
            }
        }
        private void btnDescriptografar_Click(object sender, EventArgs e)
        {
            string texto;
            IntPtr textoSaidaPtr = IntPtr.Zero;
            StringBuilder erroBuffer = new StringBuilder(256);

            try
            {
                if (!rbAssimetrica.Checked &&
                    !rbModoCompativel.Checked &&
                    !rbUTF8.Checked &&
                    !rbUTF16.Checked)
                {
                    Alerta("Defina um Modo para Descriptografia.");
                    return;
                }

                if (txtInicial.Text.Length < 1)
                {
                    Alerta("Insira os dados para descriptografar.");
                    return;
                }
                else if (txtChave.Text.Length < 1)
                {
                    Alerta("Informe uma Chave para descriptografar.");
                    return;
                }

                AtivaDesativaComponentes(this, false);
                txtSaida.Clear();
                Application.DoEvents();

                texto = txtInicial.Text.Replace("\r\n", "\r");

                erroBuffer.Clear();

                if (rbUTF16.Checked)
                {
                    textoSaidaPtr = DesCriptografaUTF16(
                        texto,
                        txtChave.Text,
                        erroBuffer
                    );
                }
                else if (rbUTF8.Checked)
                {
                    textoSaidaPtr = DesCriptografaUTF8(
                        texto,
                        txtChave.Text,
                        erroBuffer
                    );
                }
                else if (rbModoCompativel.Checked)
                {
                    textoSaidaPtr = DesCriptografaModoCompativel(
                        texto,
                        txtChave.Text,
                        erroBuffer
                    );
                }
                else
                {
                    Erro("Não existe descriptografia assimétrica.");
                    return;
                }

                if (textoSaidaPtr == IntPtr.Zero)
                {
                    Erro(erroBuffer.ToString());
                    return;
                }

                try
                {
                    txtSaida.Text = Marshal.PtrToStringUni(textoSaidaPtr) ?? "";
                }
                finally
                {
                    RaionCrypto_LiberarMemoria(textoSaidaPtr);
                }
            }
            finally
            {
                AtivaDesativaComponentes(this, true);
                btnSalvar.Tag = 0;
            }
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            int tamanho;
            string texto;
            ushort[] aInt;
            bool retorno;

            if (txtSaida.Text.Length < 1)
            {
                Alerta("Não existe conteúdo em \"Resultado do Texto\" para ser salvo.");
                return;
            }

            if (Convert.ToInt32(btnSalvar.Tag) == 0)
            {
                Erro("O conteúdo em \"Resultado do Texto\" não corresponde a um texto criptografado.");
                return;
            }

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (File.Exists(saveFileDialog1.FileName))
                    {
                        if (!Pergunta(
                            "O arquivo já existe!\r\n" +
                            saveFileDialog1.FileName +
                            "\r\n\r\nDeseja sobrescrever?"))
                        {
                            return;
                        }
                    }

                    AtivaDesativaComponentes(this, false);

                    texto = txtSaida.Text.Replace("\r\n", "\r");

                    tamanho = texto.Length;
                    aInt = new ushort[tamanho];

                    retorno = StringParaArrayInteiro(texto, aInt);

                    if (!retorno)
                        throw new Exception("Falha na conversão do texto para array de inteiros.");

                    byte[] dados = new byte[tamanho * sizeof(ushort)];

                    Buffer.BlockCopy(aInt, 0, dados, 0, dados.Length);

                    File.WriteAllBytes(saveFileDialog1.FileName, dados);

                    Informacao("Arquivo criptografado gravado com sucesso!");
                }
                catch (Exception E)
                {
                    Erro(E.Message);
                }
                finally
                {
                    AtivaDesativaComponentes(this, true);
                }
            }
        }
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            ushort[] aInt;
            int tamanho;
            IntPtr resultadoPtr;

            if (!rbAssimetrica.Checked &&
                !rbModoCompativel.Checked &&
                !rbUTF8.Checked &&
                !rbUTF16.Checked)
            {
                Alerta("Defina um Modo para Descriptografia.");
                return;
            }

            if (txtChave.Text.Length < 1)
            {
                Alerta("Informe uma Chave para descriptografar o arquivo.");
                return;
            }

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    AtivaDesativaComponentes(this, false);

                    txtInicial.Clear();
                    Application.DoEvents();

                    byte[] dados = File.ReadAllBytes(openFileDialog1.FileName);

                    tamanho = dados.Length;

                    if ((tamanho % sizeof(ushort)) != 0)
                        throw new Exception("Arquivo com tamanho inválido.");

                    aInt = new ushort[tamanho / sizeof(ushort)];

                    if (tamanho > 0)
                        Buffer.BlockCopy(dados, 0, aInt, 0, tamanho);

                    resultadoPtr = ArrayInteiroParaString(aInt, aInt.Length);

                    if (resultadoPtr == IntPtr.Zero)
                        throw new Exception("Falha na conversão do arquivo.");

                    try
                    {
                        txtInicial.Text = Marshal.PtrToStringUni(resultadoPtr) ?? "";
                    }
                    finally
                    {
                        RaionCrypto_LiberarMemoria(resultadoPtr);
                    }

                    Application.DoEvents();

                    btnDescriptografar_Click(sender, e);
                }
                catch (Exception E)
                {
                    Erro(E.Message);
                }
                finally
                {
                    AtivaDesativaComponentes(this, true);
                }
            }
        }
    }
}
