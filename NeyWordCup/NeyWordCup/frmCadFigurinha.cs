using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace NeyWordCup
{
    public partial class frmCadFigurinha : Form
    {
        public frmCadFigurinha()
        {
            InitializeComponent();
        }

        bool ArquivoExiste(string caminho)
        {
            return File.Exists(caminho);
        }

        void GravarArquivo(string Caminho, string Conteudo)
        {
            string pasta = Path.GetDirectoryName(Caminho);
            if (!Directory.Exists(pasta))
                Directory.CreateDirectory(pasta);

            File.WriteAllText(Caminho, Conteudo);
        }

        string GetDirArquivo(string TipoCadastro, string NomeArquivo)
        {
            string raiz = AppDomain.CurrentDomain.BaseDirectory;

            return Path.Combine(
                raiz, TipoCadastro, NomeArquivo + ".txt");
        }

        string GetCadastro()
        {
            string cadastro =
                "IMAGEM=" + openFileDialog1.FileName +
                Environment.NewLine +
                "NOME=" + txtNome.Text +
                Environment.NewLine +
                "SELEÇÃO=" + txtSelecao.Text +
                Environment.NewLine +
                "RARIDADE=" + cbbRaridade.Text +
                Environment.NewLine +
                "OBTIDO=" + chkObtido.Checked +
                Environment.NewLine +
                "DESEJADO=" + chkDesejos.Checked;

            return cadastro;
        }

        void Salvar()
        {
            string diretorio = GetDirArquivo("Figurinha", txtNome.Text);
            try
            {
                if (ArquivoExiste(diretorio))
                {
                    MessageBox.Show("Figurinha já cadastrada.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao validar o arquivo." + Environment.NewLine +
                     "Erro oringinal: " + ex.Message, "Informação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtNome.Text == "" || txtSelecao.Text == "" || cbbRaridade.Text == "")
            {
                MessageBox.Show("Preencha todos os campos de texto");
                return;
            }            
            if (openFileDialog1.FileName == "openFileDialog1")
            {
                MessageBox.Show("Selecione uma imagem");
                return;
            }
            if (!chkDesejos.Checked && !chkObtido.Checked)
            {
                MessageBox.Show("Selecione um status");
                return;
            }


            try
            {
                GravarArquivo(diretorio, GetCadastro());
                MessageBox.Show("Cadastro realizado com sucesso!", "Informação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNome.Clear();
                pcbFigurinha.Image = null;
                txtSelecao.Clear();
                cbbRaridade.SelectedIndex = -1;
                chkDesejos.Checked = false;
                chkObtido.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao salvar o cadastro." + Environment.NewLine +
                    "Erro original: " + ex.Message, "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            DialogResult retorno = openFileDialog1.ShowDialog();

            if (retorno == DialogResult.OK)
            {
                pcbFigurinha.ImageLocation = openFileDialog1.FileName;
                pcbFigurinha.Refresh();
            }
        }
    }
}
