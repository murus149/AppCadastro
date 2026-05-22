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
    public partial class frmCadCliente : Form
    {
        public frmCadCliente()
        {
            InitializeComponent();
        }

        //Criar métodos para padronizar a exibição de mensagens
        void MsgAtencao(string Msg)
        {
            //Montar um menssageBox  com icone Amarelo de Warning
            MessageBox.Show(Msg, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //Ex: de uso
            //MsgAtençao("texto a ser exibido")
        }

        void MsgInfo(string Msg)
        {
            //Montar um MessageBox com icone Azul de information
            MessageBox.Show(Msg, "Informação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            //Ex: de uso
            //MsgAtencao("texto a ser exibido");
        }

        //Função de Manipulação de Arquivo .txt
        //Função para validar a existencia do arquivo
        bool ArquivoExiste(string caminho)
        {
            //Validar se o arquivo ja existe no caso utilizaremos o CPF
            //como nome do arquivo pode ser um identificado unico para cada cadastro
            //Desta forma se o arquivo ja existir, quer dizer
            //que ja possui um componente File e o Método Exists
            //Se File apresentar erro
            //basta importar a biblioteca no começo do arquivo
            //using System.IO;
            return File.Exists(caminho);

        }

        //Método de Gravar o arquivo
        void GravarArquivo(string caminho, string Conteudo)
        {
            //Iremos para rotina de gravação do arquivo
            //Caso for o primeiro arquivo a ser cadastrado
            //o Diretório não existira//Este diretorio será um pasta para o tipo de cadastro
            //que será criada no mesmo local onde o progama
            //está sendo executado

            //OBS: Não utilizaremos o TRY CATCH neste momento
            //Pois estara no método principal

            //Validar a existencia do diretorio
            //se não existir eu crio
            //Recuperar o diretorio do parametro usando
            //GetDirectoryName
            string pasta = Path.GetDirectoryName(caminho);
            if (!Directory.Exists(pasta))
                Directory.CreateDirectory(pasta);

            //Gravar o conteudo
            File.WriteAllText(caminho, Conteudo);
        }

        //Função que retorna o caminho do arquivo completo
        string GetDirArquivo(string TipoCadastro, string NomeArquivo)
        {
            //O caminho será montado:
            //Diretorio Raiz do executável
            //Tipo do cadastro: Cliente
            //Nome arquivo: CPF
            //Ex: C:/Programas/AppCadastros/00000000000(11).txt

            //Diretorio Raiz
            //AppDomain = O exeutável em si
            //CurrentDomain = O processo em ecução (gerenciador de tarefas)
            //BaseDirectory = local da onde o .exe está sendo executado
            string raiz = AppDomain.CurrentDomain.BaseDirectory;

            //Montar o diretorio
            return Path.Combine(
                raiz, TipoCadastro, NomeArquivo + ".txt");

                //OBS: A extensão é opcional como tambem o uso
                //de arquivo de texto, pois o sistema ira ler o arquivo
                //bruto, a extensaõ não tem impacto
                //mudar ou não usar extensão dificulta o uso de
                //engenharia reversa para roubo de dados
        }

        //Função de montagem do conteudo do arquivo
        
        string GetCadastro()
        {
            //Iremos concatenar a informação da tela
            //em um unica string
            //ja no formato de cadastro
            //assim salvando tudo no arquivo
            //cada linha do arquivo será um campo

            string cadastro =
                "CPF=" + txtCPF.Text +
                Environment.NewLine + //quebra de linha
                "Nome=" + txtNome.Text +
                Environment.NewLine +
                "DTNASC=" + dtpDtNascimento.Value +
                Environment.NewLine +
                "RG=" + txtRG.Text;

            return cadastro;
        }

        //Método Principal
        //Salvar o cadastro, reuni todos os demais método e funções
        void Salvar()
        {
            //Primeiro precisamos montar/recuperar o diretorio do arquivo
            string diretorio = GetDirArquivo("Cliente", txtCPF.Text);

            //Validar a existencia do arquivo se ja existir
            // quer dizer que possui um cadastro
            try
            {
                //Validacao
                if(ArquivoExiste(diretorio))
                {
                    MsgAtencao("já existe um cadastro com este CPF.");
                    return; //abortar a rotina
                }
            }
            catch (Exception ex)
            {
                MsgAtencao("Falha ao validar o arquivo." + Environment.NewLine +
                    "Erro original:" + ex.Message);
                return; //aborta a rotina
            }

            //Parte de gravação  de arquivo 
            try
            {
                //Gravar o cadastro
                GravarArquivo(diretorio, GetCadastro());

                //notificar o usuario
                MsgInfo("Cadastro realizado com sucesso!");

                //Apenas para carater de TESTE
                //iremos exibir uma mensagem informando onde o arquivo
                //foi salvo
                //Esta mensagem não deve ir na versão final do sistema
                MsgInfo("Salvo em:" + diretorio);
            }
            catch (Exception ex )
            {
                MsgAtencao("Falha ao salvar o cadastro." + Environment.NewLine +
                    "Erro original:" + ex.Message);
                //não precisa do return para abortar por ser o final da rotina
            }
        }


        private void frmCadCliente_Load(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();

            //Limpar os campos 
            txtCPF.Clear();
            txtNome.Clear();
            txtRG.Clear();

            //O unico diferente é o campo de data
            //pois iremos resetar a data, usando a data atual
            //DateTime componente de Data e Hora
            //Now retorna a data e hora atual do computador
            dtpDtNascimento.Value = DateTime.Now;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            //Validação se realmente deseja cancelar
            bool resultado =
                MessageBox.Show("Deseja realmente cancelar?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == 
                //Validando se foi clicado no botão sim
                DialogResult.Yes; 

            if (resultado)
            {
                this.Close(); //fechamos a tela

                //se clicar em não, não realizamos nenhuma ação
            }
                
        }
    }
}
