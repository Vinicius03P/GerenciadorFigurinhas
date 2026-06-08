namespace NeyWordCup
{
    partial class frmCadFigurinha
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
            this.pcbFigurinha = new System.Windows.Forms.PictureBox();
            this.btnSelecionar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtSelecao = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbRaridade = new System.Windows.Forms.ComboBox();
            this.chkObtido = new System.Windows.Forms.CheckBox();
            this.chkDesejos = new System.Windows.Forms.CheckBox();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pcbFigurinha)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pcbFigurinha
            // 
            this.pcbFigurinha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pcbFigurinha.InitialImage = null;
            this.pcbFigurinha.Location = new System.Drawing.Point(12, 82);
            this.pcbFigurinha.Name = "pcbFigurinha";
            this.pcbFigurinha.Size = new System.Drawing.Size(137, 181);
            this.pcbFigurinha.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbFigurinha.TabIndex = 0;
            this.pcbFigurinha.TabStop = false;
            // 
            // btnSelecionar
            // 
            this.btnSelecionar.Location = new System.Drawing.Point(12, 53);
            this.btnSelecionar.Name = "btnSelecionar";
            this.btnSelecionar.Size = new System.Drawing.Size(137, 23);
            this.btnSelecionar.TabIndex = 1;
            this.btnSelecionar.Text = "Selecionar Figurinha";
            this.btnSelecionar.UseVisualStyleBackColor = true;
            this.btnSelecionar.Click += new System.EventHandler(this.btnSelecionar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(187, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nome do jogador";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(190, 89);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(128, 20);
            this.txtNome.TabIndex = 3;
            // 
            // txtSelecao
            // 
            this.txtSelecao.Location = new System.Drawing.Point(190, 128);
            this.txtSelecao.Name = "txtSelecao";
            this.txtSelecao.Size = new System.Drawing.Size(128, 20);
            this.txtSelecao.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(190, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Seleção";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(190, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Raridade";
            // 
            // cbbRaridade
            // 
            this.cbbRaridade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbRaridade.FormattingEnabled = true;
            this.cbbRaridade.Items.AddRange(new object[] {
            "Comum",
            "Especial"});
            this.cbbRaridade.Location = new System.Drawing.Point(190, 167);
            this.cbbRaridade.Name = "cbbRaridade";
            this.cbbRaridade.Size = new System.Drawing.Size(128, 21);
            this.cbbRaridade.TabIndex = 7;
            // 
            // chkObtido
            // 
            this.chkObtido.AutoSize = true;
            this.chkObtido.Location = new System.Drawing.Point(267, 203);
            this.chkObtido.Name = "chkObtido";
            this.chkObtido.Size = new System.Drawing.Size(57, 17);
            this.chkObtido.TabIndex = 8;
            this.chkObtido.Text = "Obtido";
            this.chkObtido.UseVisualStyleBackColor = true;
            // 
            // chkDesejos
            // 
            this.chkDesejos.AutoSize = true;
            this.chkDesejos.Location = new System.Drawing.Point(190, 203);
            this.chkDesejos.Name = "chkDesejos";
            this.chkDesejos.Size = new System.Drawing.Size(71, 17);
            this.chkDesejos.TabIndex = 9;
            this.chkDesejos.Text = "Desejado";
            this.chkDesejos.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(190, 240);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(75, 23);
            this.btnSalvar.TabIndex = 10;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(372, 41);
            this.panel1.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Cadastre sua Figurinha";
            // 
            // frmCadFigurinha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(372, 313);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.chkDesejos);
            this.Controls.Add(this.chkObtido);
            this.Controls.Add(this.cbbRaridade);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtSelecao);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSelecionar);
            this.Controls.Add(this.pcbFigurinha);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmCadFigurinha";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCadFigurinha";
            ((System.ComponentModel.ISupportInitialize)(this.pcbFigurinha)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pcbFigurinha;
        private System.Windows.Forms.Button btnSelecionar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtSelecao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbRaridade;
        private System.Windows.Forms.CheckBox chkObtido;
        private System.Windows.Forms.CheckBox chkDesejos;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
    }
}