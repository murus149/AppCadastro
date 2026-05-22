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

namespace AppCadastro
{
    public partial class frmConfiguracoes : Form
    {
        public frmConfiguracoes()
        {
            InitializeComponent();
            //Iremos carregar a imagem salvar
            //Durante a abertura da tela

            //Carregar o pictureBox
            pcbImagem.ImageLocation = CarregarImagem();
            //Carregar o textBox
            //Pegamos o conteudo direto do PictureBox
            //Para não passar pelas rotinas do CarregarImagem novamente
            txtDiretorio.Text = pcbImagem.ImageLocation;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            //realizar a seleção de imagem pelo componente
            //OpenFileDialog que ira chamar a tela de seleção
            //de arquivo do proprio windows

            //Seguindo o padrão da seleção de pasta
            //preciso recuperar o retorno do componente
            //se foi clicar em OK ou cancelar
            DialogResult retorno = openFileDialog1.ShowDialog();

            if (retorno == DialogResult.OK)
            {
                //se realmente houve uma seleção de arquivo
                ////podemos popular o textBox e atualizar o
                // pictureBox
                txtDiretorio.Text = openFileDialog1.FileName;

                //iremos carregar a imagem diretamente no pictureBox
                //OBS: Iremos apenas exibir a imagem que está no dispositivo
                //essa função não importa a imagem para dentro do projeto
                pcbImagem.ImageLocation = openFileDialog1.FileName;
            }
        }

        //Método para salvar o arquivo de configuração
        //Arquivo fixo chamado config.conf
        //.conf fazreferência a arquivos de configuração
        //é a mesma coisa que um arquivo de texto .txt tradicional
        //só mudamos a extensão para dificultar o acesso ao usuario
        //por usuario comns

        void SalvarArquivo(string conteudo)
        {
            //Para salvar o arquivo, precisamos de 3 informações
            //1- A pasta raiz da aplicação
            // 2- pasta padrão de configurações
            // 3- o nome padrão do arquivo
            string dirRaiz = AppDomain.CurrentDomain.BaseDirectory;
            string dirPasta = Path.Combine(dirRaiz, "Configuracoes");
            string dirArquivo = Path.Combine(dirPasta, "Config.conf");

            try
            {
                //Seguir o padrão para salvar arquivo
                //validar o diretorio
                //Se não a pasta Configurações iremos cria-la
                if (!Directory.Exists(dirPasta))
                    Directory.CreateDirectory(dirPasta);

                File.WriteAllText(dirArquivo, conteudo);

                MessageBox.Show("Configuração salva com sucesso.", "Informação");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao salvar a configuração." +
               Environment.NewLine +
               "Erro original:" + ex.Message,
               "Erro");
            }
        }

        //Método salvar imagem
        //pois iremos adicionar no arquivo o campo e o diretorio da imagem
        //Ex: Imagem=C:\Imagemens\carro.png

        void SalvarImagem(string dirImagem)
        {
            SalvarArquivo("Imagem" + dirImagem);
        }
        


        private void btnSalvar_Click(object sender, EventArgs e)
        {
            //De fato salva a imagem selecionada
            SalvarImagem(txtDiretorio.Text);

        }

        //Função para carregar a configuração da imagem
        //Ou seja iremos ler o arquivo de configuração
        //e retornar o diretorio da imagem salva

        string CarregarImagem()
        {
            //Criar uma Variavel para o diretorio
            //com o valor padrão vazio
            //pois caso ocorra algum  problema na leitura do arquivo
            //o retorno pode ser null, como a função precisa retornar
            //uma string e só tiver null, irá gerar erro
            //para corrigir definimos um valor de string padrão
            //caso ocorra erro será retornado o padrão
            //Lembrando que vazio ("") é diferente de null
            string conteudo = "";

            //Agora precisamos montar o diretorio de acesso ao arquivo
            //Pasta Raiz + Pasta Padrão + Nome Arquivo
            //Ex: C:\AppCadastro\Configuracoes\Config.conf
            string diretorio =
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, //Pasta Raiz
                             "Configuracoes", //Pasta padrão
                              "Config.conf"); //Nome Arquivo

            //Validar a existencia do arquivo de configuração
            //Se o arquivo existir
            //Leio o conteudo dele

            if (File.Exists(diretorio))
                conteudo = File.ReadAllText(diretorio);

            //Extrair o diretorio da imagem do conteudo
            //Para isso precisamos remover o nome do campo
            //Ou seja remover o "Imagem="
            //Para iremos usar o recurso Replace
            //Que serve para substituir uma string
            //por outra nesse caso iremos remover o nome do campo vazio, deixando odiretorio
            //Ex: Imagem=C:\Imagens\carro.png
            //Iremos remover o Imagem= e colocar vazio no lugar
            //C:\Imagens\carro.png
            return conteudo.Replace("Imagem=", "");

        }
    }
}
