namespace Criptografia
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            lblInicial = new Label();
            lblSaida = new Label();
            btnCriptografar = new Button();
            txtChave = new TextBox();
            lblChave = new Label();
            btnDescriptografar = new Button();
            chkVerChave = new CheckBox();
            btnColar = new Button();
            btnAbrir = new Button();
            btnLimpar = new Button();
            btnSalvar = new Button();
            btnAreaTransferencia = new Button();
            toolTipPrincipal = new ToolTip(components);
            txtInicial = new RichTextBox();
            grModos = new GroupBox();
            rbUTF16 = new RadioButton();
            rbUTF8 = new RadioButton();
            rbModoCompativel = new RadioButton();
            rbAssimetrica = new RadioButton();
            txtSaida = new RichTextBox();
            lnkURL = new LinkLabel();
            saveFileDialog1 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            grModos.SuspendLayout();
            SuspendLayout();
            // 
            // lblInicial
            // 
            lblInicial.AutoSize = true;
            lblInicial.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInicial.Location = new Point(10, 28);
            lblInicial.Name = "lblInicial";
            lblInicial.Size = new Size(217, 21);
            lblInicial.TabIndex = 0;
            lblInicial.Text = "Insira um Texto Plano aqui:";
            // 
            // lblSaida
            // 
            lblSaida.AutoSize = true;
            lblSaida.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSaida.Location = new Point(9, 271);
            lblSaida.Name = "lblSaida";
            lblSaida.Size = new Size(160, 21);
            lblSaida.TabIndex = 2;
            lblSaida.Text = "Resultado do Texto:";
            // 
            // btnCriptografar
            // 
            btnCriptografar.Font = new Font("Tahoma", 11F);
            btnCriptografar.Image = (Image)resources.GetObject("btnCriptografar.Image");
            btnCriptografar.ImageAlign = ContentAlignment.BottomCenter;
            btnCriptografar.Location = new Point(10, 514);
            btnCriptografar.Name = "btnCriptografar";
            btnCriptografar.Size = new Size(120, 55);
            btnCriptografar.TabIndex = 4;
            btnCriptografar.Text = "Criptografar";
            btnCriptografar.TextAlign = ContentAlignment.TopCenter;
            btnCriptografar.UseVisualStyleBackColor = true;
            btnCriptografar.Click += btnCriptografar_Click;
            // 
            // txtChave
            // 
            txtChave.Font = new Font("Segoe UI", 12F);
            txtChave.Location = new Point(295, 539);
            txtChave.Name = "txtChave";
            txtChave.PasswordChar = '*';
            txtChave.Size = new Size(515, 29);
            txtChave.TabIndex = 5;
            // 
            // lblChave
            // 
            lblChave.AutoSize = true;
            lblChave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChave.Location = new Point(291, 512);
            lblChave.Name = "lblChave";
            lblChave.Size = new Size(195, 21);
            lblChave.TabIndex = 6;
            lblChave.Text = "Chave para Criptografia:";
            // 
            // btnDescriptografar
            // 
            btnDescriptografar.Font = new Font("Tahoma", 11F);
            btnDescriptografar.Image = (Image)resources.GetObject("btnDescriptografar.Image");
            btnDescriptografar.ImageAlign = ContentAlignment.BottomCenter;
            btnDescriptografar.Location = new Point(149, 514);
            btnDescriptografar.Name = "btnDescriptografar";
            btnDescriptografar.Size = new Size(120, 55);
            btnDescriptografar.TabIndex = 7;
            btnDescriptografar.Text = "Descriptografar";
            btnDescriptografar.TextAlign = ContentAlignment.TopCenter;
            btnDescriptografar.UseVisualStyleBackColor = true;
            btnDescriptografar.Click += btnDescriptografar_Click;
            // 
            // chkVerChave
            // 
            chkVerChave.AutoSize = true;
            chkVerChave.Font = new Font("Segoe UI", 12F);
            chkVerChave.Location = new Point(506, 510);
            chkVerChave.Name = "chkVerChave";
            chkVerChave.Size = new Size(99, 25);
            chkVerChave.TabIndex = 8;
            chkVerChave.Text = "Ver Chave";
            chkVerChave.UseVisualStyleBackColor = true;
            chkVerChave.Click += chkVerChave_Click;
            // 
            // btnColar
            // 
            btnColar.Image = (Image)resources.GetObject("btnColar.Image");
            btnColar.Location = new Point(279, 21);
            btnColar.Name = "btnColar";
            btnColar.Size = new Size(32, 32);
            btnColar.TabIndex = 9;
            btnColar.UseVisualStyleBackColor = true;
            btnColar.Click += btnColar_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Image = (Image)resources.GetObject("btnAbrir.Image");
            btnAbrir.Location = new Point(325, 21);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(32, 32);
            btnAbrir.TabIndex = 10;
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Image = (Image)resources.GetObject("btnLimpar.Image");
            btnLimpar.Location = new Point(371, 21);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(32, 32);
            btnLimpar.TabIndex = 11;
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Image = (Image)resources.GetObject("btnSalvar.Image");
            btnSalvar.Location = new Point(325, 263);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(32, 32);
            btnSalvar.TabIndex = 13;
            btnSalvar.Tag = "0";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnAreaTransferencia
            // 
            btnAreaTransferencia.Image = (Image)resources.GetObject("btnAreaTransferencia.Image");
            btnAreaTransferencia.Location = new Point(279, 263);
            btnAreaTransferencia.Name = "btnAreaTransferencia";
            btnAreaTransferencia.Size = new Size(32, 32);
            btnAreaTransferencia.TabIndex = 12;
            btnAreaTransferencia.UseVisualStyleBackColor = true;
            btnAreaTransferencia.Click += btnAreaTransferencia_Click;
            // 
            // txtInicial
            // 
            txtInicial.Font = new Font("Consolas", 13F);
            txtInicial.Location = new Point(10, 56);
            txtInicial.Name = "txtInicial";
            txtInicial.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
            txtInicial.Size = new Size(804, 201);
            txtInicial.TabIndex = 18;
            txtInicial.Text = "";
            // 
            // grModos
            // 
            grModos.Controls.Add(rbUTF16);
            grModos.Controls.Add(rbUTF8);
            grModos.Controls.Add(rbModoCompativel);
            grModos.Controls.Add(rbAssimetrica);
            grModos.Location = new Point(433, 3);
            grModos.Name = "grModos";
            grModos.Size = new Size(380, 48);
            grModos.TabIndex = 19;
            grModos.TabStop = false;
            grModos.Text = "  Modos de Criptografia  ";
            // 
            // rbUTF16
            // 
            rbUTF16.AutoSize = true;
            rbUTF16.Location = new Point(309, 19);
            rbUTF16.Name = "rbUTF16";
            rbUTF16.Size = new Size(57, 19);
            rbUTF16.TabIndex = 22;
            rbUTF16.TabStop = true;
            rbUTF16.Text = "UTF16";
            rbUTF16.UseVisualStyleBackColor = true;
            // 
            // rbUTF8
            // 
            rbUTF8.AutoSize = true;
            rbUTF8.Location = new Point(237, 19);
            rbUTF8.Name = "rbUTF8";
            rbUTF8.Size = new Size(51, 19);
            rbUTF8.TabIndex = 20;
            rbUTF8.TabStop = true;
            rbUTF8.Text = "UTF8";
            rbUTF8.UseVisualStyleBackColor = true;
            // 
            // rbModoCompativel
            // 
            rbModoCompativel.AutoSize = true;
            rbModoCompativel.Location = new Point(127, 19);
            rbModoCompativel.Name = "rbModoCompativel";
            rbModoCompativel.Size = new Size(86, 19);
            rbModoCompativel.TabIndex = 16;
            rbModoCompativel.TabStop = true;
            rbModoCompativel.Text = "Compatível";
            rbModoCompativel.UseVisualStyleBackColor = true;
            // 
            // rbAssimetrica
            // 
            rbAssimetrica.AutoSize = true;
            rbAssimetrica.Location = new Point(16, 19);
            rbAssimetrica.Name = "rbAssimetrica";
            rbAssimetrica.Size = new Size(86, 19);
            rbAssimetrica.TabIndex = 15;
            rbAssimetrica.TabStop = true;
            rbAssimetrica.Text = "Assimétrica";
            rbAssimetrica.UseVisualStyleBackColor = true;
            // 
            // txtSaida
            // 
            txtSaida.BackColor = SystemColors.Info;
            txtSaida.Font = new Font("Consolas", 13F);
            txtSaida.Location = new Point(9, 300);
            txtSaida.Name = "txtSaida";
            txtSaida.ReadOnly = true;
            txtSaida.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
            txtSaida.Size = new Size(804, 201);
            txtSaida.TabIndex = 20;
            txtSaida.Text = "";
            // 
            // lnkURL
            // 
            lnkURL.AutoSize = true;
            lnkURL.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkURL.Location = new Point(234, 577);
            lnkURL.Name = "lnkURL";
            lnkURL.Size = new Size(336, 15);
            lnkURL.TabIndex = 22;
            lnkURL.TabStop = true;
            lnkURL.Text = "https://github.com/anderson-asouza/raioncrypto-criptografia";
            lnkURL.LinkClicked += lnkURL_LinkClicked;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 605);
            Controls.Add(lnkURL);
            Controls.Add(txtSaida);
            Controls.Add(grModos);
            Controls.Add(txtInicial);
            Controls.Add(btnSalvar);
            Controls.Add(btnAreaTransferencia);
            Controls.Add(btnLimpar);
            Controls.Add(btnAbrir);
            Controls.Add(btnColar);
            Controls.Add(chkVerChave);
            Controls.Add(btnDescriptografar);
            Controls.Add(lblChave);
            Controls.Add(txtChave);
            Controls.Add(btnCriptografar);
            Controls.Add(lblSaida);
            Controls.Add(lblInicial);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RaionCrypto – Ferramenta de Criptografia";
            Shown += frmPrincipal_Shown;
            Resize += frmPrincipal_Resize;
            grModos.ResumeLayout(false);
            grModos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInicial;
        private Label lblSaida;
        private Button btnCriptografar;
        private TextBox txtChave;
        private Label lblChave;
        private Button btnDescriptografar;
        private CheckBox chkVerChave;
        private Button btnColar;
        private Button btnAbrir;
        private Button btnLimpar;
        private Button btnSalvar;
        private Button btnAreaTransferencia;
        private ToolTip toolTipPrincipal;
        private RichTextBox txtInicial;
        private GroupBox grModos;
        private RadioButton rbUTF8;
        private RadioButton rbModoCompativel;
        private RadioButton rbAssimetrica;
        private RadioButton rbUTF16;
        private RichTextBox txtSaida;
        private LinkLabel lnkURL;
        private SaveFileDialog saveFileDialog1;
        private OpenFileDialog openFileDialog1;
    }
}
