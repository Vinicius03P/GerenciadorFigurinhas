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


namespace NeyWordCup
{
    public partial class frmListFigurinha : Form
    {

        string[] _arquivos;
        string[] _registro;

        List<string[]> _lista = new List<string[]>();

        public frmListFigurinha()
        {
            InitializeComponent();
            //Carrega os dados na abertura da tela
            CarregarCadastro(txtFiltro.Text);
        }


        void CarregarArquivos()
        {            
            string caminho = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Figurinha");
            try
            {
                _arquivos = Directory.GetFiles(caminho, "*.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar arquivos: " + ex.Message);
            }            
        }

        void CarregarRegistros()
        {
            if (_arquivos == null || _arquivos.Length == 0)
            {
                MessageBox.Show("Nenhum arquivo encontrado.");
                return;
            }
            string[] linhas;
            _lista.Clear();

            try
            {
                for (int i = 0; i < _arquivos.Length; i++)
                {
                    linhas = File.ReadAllLines(_arquivos[i]);
                    _registro = new string[8];

                    _registro[0] = i.ToString();
                    _registro[1] = _arquivos[i];

                    _registro[2] = linhas[0].Replace("IMAGEM=", "");
                    _registro[3] = linhas[1].Replace("NOME=", "");
                    _registro[4] = linhas[2].Replace("SELEÇÃO=", "");
                    _registro[5] = linhas[3].Replace("RARIDADE=", "");
                    _registro[6] = linhas[4].Replace("OBTIDO=", "");
                    _registro[7] = linhas[5].Replace("DESEJADO=", "");

                    _lista.Add(_registro);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar registros: " + ex.Message);
            }
        }

        void FiltrarLista(string filtro)
        {
            if(cbxFiltro.SelectedIndex == -1)
            cbxFiltro.SelectedIndex = 0;

            int tipoFiltro = cbxFiltro.SelectedIndex + 3;  

            

            List<string[]> listaFiltrada = new List<string[]>();

            if (cbxFiltroAdq.Checked)
            {
                for (int i = 0; i < _lista.Count; i++)
                {
                    if (_lista[i][6].ToUpper().Contains("TRUE") && _lista[i][tipoFiltro].ToUpper().Contains(filtro.ToUpper()))
                    {
                        listaFiltrada.Add(_lista[i]);
                    }
                }
                for (int i = 0; i < listaFiltrada.Count; i++)
                {
                    listaFiltrada[i][0] = i.ToString();
                }
                _lista.Clear();                
            }


            if (cbxFiltroDes.Checked)
            {
                for (int i = 0; i < _lista.Count; i++)
                {
                    if (_lista[i][7].ToUpper().Contains("TRUE") && _lista[i][tipoFiltro].ToUpper().Contains(filtro.ToUpper()))
                    {
                        listaFiltrada.Add(_lista[i]);
                    }
                }
                for (int i = 0; i < listaFiltrada.Count; i++)
                {
                    listaFiltrada[i][0] = i.ToString();
                }
                _lista.Clear();
            }


            for (int i = 0; i < _lista.Count; i++)
            {
                if (_lista[i][tipoFiltro].ToUpper().Contains(filtro.ToUpper()))
                {
                    listaFiltrada.Add(_lista[i]);
                }
            }
            for (int i = 0; i < listaFiltrada.Count; i++)
            {
                listaFiltrada[i][0] = i.ToString();
            }
            _lista.Clear();
            _lista = listaFiltrada;
        }

        void CarregarListBox()
        {
            lstRegistro.Items.Clear();

            for (int i = 0; i < _lista.Count; i++)
            {
                lstRegistro.Items.Add(_lista[i][3]);              
            }
        }

        void CarregarCadastro(string filtro)
        {
            CarregarArquivos();
            CarregarRegistros();

            FiltrarLista(filtro);
            CarregarListBox();

            pcbVisualizar.Image = Properties.Resources.olhooff;
        }

        string[] GetRegistro()
        {
            if (lstRegistro.SelectedIndex == -1)
            {
                MessageBox.Show("Nenhuma Figurinha selecionada.");
                return null;
            }

            int indice = lstRegistro.SelectedIndex;
            return _lista[indice];
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Limpar();
            CarregarCadastro(txtFiltro.Text);
        }

        void CarregarImgs()
        {
            label5.Text = ("Alterar status");

            if (chkDesejada.Checked)
                pcbDesejado.Image = Properties.Resources.Coracao;
            else
                pcbDesejado.Image = Properties.Resources.CoracaoBorda;


            if (chkAdquirida.Checked)
                pcbObtida.Image = Properties.Resources.checkon;
            else
                pcbObtida.Image = Properties.Resources.checkoff;


            if (txtNome == null)
                pcbVisualizar.Image = Properties.Resources.olhooff;
            else
                pcbVisualizar.Image = Properties.Resources.olhoon;


            pcbLixeira.Image = Properties.Resources.lixeira;
        }

        
        private void btnVisualizar_Click_1(object sender, EventArgs e)
        {

        }

        bool view = true;
        int backup = 0;
        void ShowDetalhes(object sender, EventArgs e)
        {
            string[] registro = GetRegistro();

            if (registro == null)
                return;

            int contador = lstRegistro.SelectedIndex;

            if (contador != backup)
            {
                backup = contador;
                view = false;
            }
                

            if (!view)
            {
                pcbFigurinha.ImageLocation = registro[2];
                txtNome.Text = registro[3];
                txtSeleco.Text = registro[4];
                txtRaridade.Text = registro[5];
                chkAdquirida.Checked = bool.Parse(registro[6]);
                chkDesejada.Checked = bool.Parse(registro[7]);                
                CarregarImgs();

                view = true;
            }
            else
            {
                Limpar();
                view = false;

            }
        }

        void Limpar()
        {
            txtNome.Clear();
            pcbFigurinha.Image = null;
            txtSeleco.Clear();
            txtRaridade.Clear();
            chkAdquirida.Checked = false;
            chkDesejada.Checked = false;
            pcbDesejado.Image = null;
            pcbObtida.Image = null;
            pcbLixeira.Image = null;
            label5.Text = string.Empty;
            view = true;
            pcbVisualizar.Image = Properties.Resources.olhooff;
        }

        private void btnExcluir_Click_1(object sender, EventArgs e)
        {
            DialogResult retorno =
                MessageBox.Show("Deseja realmente excluir a Figurinha?",
                                "Confirmação",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

            if (retorno == DialogResult.Yes)
            {
                string[] registroSelecionado = GetRegistro();

                if (registroSelecionado != null)
                {
                    try
                    {
                        File.Delete(registroSelecionado[1]);
                        CarregarCadastro(txtFiltro.Text);
                        Limpar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Falha ao excluir o registro: " + ex.Message);
                    }
                }
            }
        }

        private void AlterarDejesada(object sender, EventArgs e)
        {
            string[] registro = GetRegistro();

            if (registro == null)
                return;

            string caminhoArquivo = registro[1];

            string[] linhas = File.ReadAllLines(caminhoArquivo);

            bool desejado = bool.Parse(registro[7]);

            desejado = !desejado;

            linhas[5] = "DESEJADO=" + desejado;

            File.WriteAllLines(caminhoArquivo, linhas);

            pcbDesejado.Image = desejado
                ? Properties.Resources.Coracao
                : Properties.Resources.CoracaoBorda;


            chkDesejada.Checked = desejado;
            CarregarCadastro(txtFiltro.Text);
            pcbVisualizar.Image = Properties.Resources.olhoon;

            if (desejado)
                MessageBox.Show("Status alterado para DESEJADA");
            else
                MessageBox.Show("Status alterado para NÃO DESEJADA");

            lstRegistro.SelectedIndex = backup;
        }

        private void AlterarObtida(object sender, EventArgs e)
        {
            string[] registro = GetRegistro();

            if (registro == null)
                return;

            string caminhoArquivo = registro[1];

            string[] linhas = File.ReadAllLines(caminhoArquivo);

            bool obtida = bool.Parse(registro[6]);

            obtida = !obtida;

            linhas[4] = "OBTIDO=" + obtida;

            File.WriteAllLines(caminhoArquivo, linhas);

            pcbObtida.Image = obtida
                ? Properties.Resources.checkon
                : Properties.Resources.checkoff;

            chkAdquirida.Checked = obtida;
            CarregarCadastro(txtFiltro.Text);
            pcbVisualizar.Image = Properties.Resources.olhoon;


            if (obtida)
                MessageBox.Show("Status alterado para OBTIDA");
            else
                MessageBox.Show("Status alterado para NÃO OBTIDA");

            lstRegistro.SelectedIndex = backup;
        }
    }
}
