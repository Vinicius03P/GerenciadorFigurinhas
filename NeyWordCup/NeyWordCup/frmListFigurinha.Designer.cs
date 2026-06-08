namespace NeyWordCup
{
    partial class frmListFigurinha
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtSeleco = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRaridade = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lstRegistro = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.txtFiltro = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkAdquirida = new System.Windows.Forms.CheckBox();
            this.chkDesejada = new System.Windows.Forms.CheckBox();
            this.cbxFiltro = new System.Windows.Forms.ComboBox();
            this.cbxFiltroDes = new System.Windows.Forms.CheckBox();
            this.cbxFiltroAdq = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.pcbLixeira = new System.Windows.Forms.PictureBox();
            this.pcbObtida = new System.Windows.Forms.PictureBox();
            this.pcbDesejado = new System.Windows.Forms.PictureBox();
            this.pcbFigurinha = new System.Windows.Forms.PictureBox();
            this.pcbVisualizar = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLixeira)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbObtida)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDesejado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbFigurinha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVisualizar)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtSeleco
            // 
            this.txtSeleco.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txtSeleco.Location = new System.Drawing.Point(379, 282);
            this.txtSeleco.Name = "txtSeleco";
            this.txtSeleco.ReadOnly = true;
            this.txtSeleco.Size = new System.Drawing.Size(151, 20);
            this.txtSeleco.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(379, 266);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Seleção";
            // 
            // txtRaridade
            // 
            this.txtRaridade.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txtRaridade.Location = new System.Drawing.Point(379, 321);
            this.txtRaridade.Name = "txtRaridade";
            this.txtRaridade.ReadOnly = true;
            this.txtRaridade.Size = new System.Drawing.Size(151, 20);
            this.txtRaridade.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(379, 305);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Raridade";
            // 
            // txtNome
            // 
            this.txtNome.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txtNome.Location = new System.Drawing.Point(379, 243);
            this.txtNome.Name = "txtNome";
            this.txtNome.ReadOnly = true;
            this.txtNome.Size = new System.Drawing.Size(215, 20);
            this.txtNome.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(379, 229);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Nome:";
            // 
            // lstRegistro
            // 
            this.lstRegistro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lstRegistro.FormattingEnabled = true;
            this.lstRegistro.Location = new System.Drawing.Point(24, 159);
            this.lstRegistro.Name = "lstRegistro";
            this.lstRegistro.Size = new System.Drawing.Size(164, 238);
            this.lstRegistro.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Figurinhas cadastradas";
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnPesquisar.Location = new System.Drawing.Point(177, 97);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(75, 23);
            this.btnPesquisar.TabIndex = 10;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // txtFiltro
            // 
            this.txtFiltro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtFiltro.Location = new System.Drawing.Point(100, 75);
            this.txtFiltro.Name = "txtFiltro";
            this.txtFiltro.Size = new System.Drawing.Size(199, 20);
            this.txtFiltro.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Pesquisar por filtro";
            // 
            // chkAdquirida
            // 
            this.chkAdquirida.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.chkAdquirida.AutoCheck = false;
            this.chkAdquirida.AutoSize = true;
            this.chkAdquirida.Location = new System.Drawing.Point(379, 347);
            this.chkAdquirida.Name = "chkAdquirida";
            this.chkAdquirida.Size = new System.Drawing.Size(57, 17);
            this.chkAdquirida.TabIndex = 17;
            this.chkAdquirida.Text = "Obtida";
            this.chkAdquirida.UseVisualStyleBackColor = true;
            // 
            // chkDesejada
            // 
            this.chkDesejada.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.chkDesejada.AutoCheck = false;
            this.chkDesejada.AutoSize = true;
            this.chkDesejada.Location = new System.Drawing.Point(434, 347);
            this.chkDesejada.Name = "chkDesejada";
            this.chkDesejada.Size = new System.Drawing.Size(71, 17);
            this.chkDesejada.TabIndex = 18;
            this.chkDesejada.Text = "Desejada";
            this.chkDesejada.UseVisualStyleBackColor = true;
            // 
            // cbxFiltro
            // 
            this.cbxFiltro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbxFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFiltro.FormattingEnabled = true;
            this.cbxFiltro.Items.AddRange(new object[] {
            "Nome",
            "Seleção",
            "Raridade"});
            this.cbxFiltro.Location = new System.Drawing.Point(24, 74);
            this.cbxFiltro.Name = "cbxFiltro";
            this.cbxFiltro.Size = new System.Drawing.Size(70, 21);
            this.cbxFiltro.TabIndex = 19;
            // 
            // cbxFiltroDes
            // 
            this.cbxFiltroDes.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbxFiltroDes.AutoSize = true;
            this.cbxFiltroDes.Location = new System.Drawing.Point(100, 101);
            this.cbxFiltroDes.Name = "cbxFiltroDes";
            this.cbxFiltroDes.Size = new System.Drawing.Size(71, 17);
            this.cbxFiltroDes.TabIndex = 21;
            this.cbxFiltroDes.Text = "Desejada";
            this.cbxFiltroDes.UseVisualStyleBackColor = true;
            // 
            // cbxFiltroAdq
            // 
            this.cbxFiltroAdq.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbxFiltroAdq.AutoSize = true;
            this.cbxFiltroAdq.Location = new System.Drawing.Point(24, 101);
            this.cbxFiltroAdq.Name = "cbxFiltroAdq";
            this.cbxFiltroAdq.Size = new System.Drawing.Size(57, 17);
            this.cbxFiltroAdq.TabIndex = 20;
            this.cbxFiltroAdq.Text = "Obtida";
            this.cbxFiltroAdq.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(379, 368);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 13);
            this.label5.TabIndex = 23;
            // 
            // pcbLixeira
            // 
            this.pcbLixeira.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pcbLixeira.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pcbLixeira.Location = new System.Drawing.Point(379, 428);
            this.pcbLixeira.Name = "pcbLixeira";
            this.pcbLixeira.Size = new System.Drawing.Size(46, 38);
            this.pcbLixeira.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLixeira.TabIndex = 26;
            this.pcbLixeira.TabStop = false;
            this.pcbLixeira.Click += new System.EventHandler(this.btnExcluir_Click_1);
            // 
            // pcbObtida
            // 
            this.pcbObtida.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pcbObtida.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pcbObtida.Location = new System.Drawing.Point(379, 384);
            this.pcbObtida.Name = "pcbObtida";
            this.pcbObtida.Size = new System.Drawing.Size(46, 38);
            this.pcbObtida.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbObtida.TabIndex = 25;
            this.pcbObtida.TabStop = false;
            this.pcbObtida.Click += new System.EventHandler(this.AlterarObtida);
            // 
            // pcbDesejado
            // 
            this.pcbDesejado.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pcbDesejado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pcbDesejado.Location = new System.Drawing.Point(431, 384);
            this.pcbDesejado.Name = "pcbDesejado";
            this.pcbDesejado.Size = new System.Drawing.Size(46, 38);
            this.pcbDesejado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbDesejado.TabIndex = 24;
            this.pcbDesejado.TabStop = false;
            this.pcbDesejado.Click += new System.EventHandler(this.AlterarDejesada);
            // 
            // pcbFigurinha
            // 
            this.pcbFigurinha.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pcbFigurinha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pcbFigurinha.Location = new System.Drawing.Point(379, 57);
            this.pcbFigurinha.Name = "pcbFigurinha";
            this.pcbFigurinha.Size = new System.Drawing.Size(123, 169);
            this.pcbFigurinha.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbFigurinha.TabIndex = 16;
            this.pcbFigurinha.TabStop = false;
            // 
            // pcbVisualizar
            // 
            this.pcbVisualizar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.pcbVisualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pcbVisualizar.Location = new System.Drawing.Point(215, 264);
            this.pcbVisualizar.Name = "pcbVisualizar";
            this.pcbVisualizar.Size = new System.Drawing.Size(46, 38);
            this.pcbVisualizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbVisualizar.TabIndex = 27;
            this.pcbVisualizar.TabStop = false;
            this.pcbVisualizar.Click += new System.EventHandler(this.ShowDetalhes);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.panel1.BackColor = System.Drawing.Color.GreenYellow;
            this.panel1.Location = new System.Drawing.Point(335, -7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(10, 535);
            this.panel1.TabIndex = 22;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SteelBlue;
            this.panel2.Controls.Add(this.label7);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(617, 41);
            this.panel2.TabIndex = 28;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 13);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(154, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Album de Figurinhas";
            // 
            // frmListFigurinha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 510);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pcbVisualizar);
            this.Controls.Add(this.pcbLixeira);
            this.Controls.Add(this.pcbObtida);
            this.Controls.Add(this.pcbDesejado);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cbxFiltroDes);
            this.Controls.Add(this.cbxFiltroAdq);
            this.Controls.Add(this.cbxFiltro);
            this.Controls.Add(this.chkDesejada);
            this.Controls.Add(this.chkAdquirida);
            this.Controls.Add(this.txtSeleco);
            this.Controls.Add(this.pcbFigurinha);
            this.Controls.Add(this.txtRaridade);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lstRegistro);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmListFigurinha";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmListFigurinha";
            ((System.ComponentModel.ISupportInitialize)(this.pcbLixeira)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbObtida)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDesejado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbFigurinha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVisualizar)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSeleco;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRaridade;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lstRegistro;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.TextBox txtFiltro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pcbFigurinha;
        private System.Windows.Forms.CheckBox chkAdquirida;
        private System.Windows.Forms.CheckBox chkDesejada;
        private System.Windows.Forms.ComboBox cbxFiltro;
        private System.Windows.Forms.CheckBox cbxFiltroDes;
        private System.Windows.Forms.CheckBox cbxFiltroAdq;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pcbDesejado;
        private System.Windows.Forms.PictureBox pcbObtida;
        private System.Windows.Forms.PictureBox pcbLixeira;
        private System.Windows.Forms.PictureBox pcbVisualizar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label7;
    }
}