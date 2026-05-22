using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCadastro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void movimentaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ajudaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void versãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "AppCadastro" + Environment.NewLine +
                Environment.NewLine+
                "Versão 1.0.0" + Environment.NewLine +
                "Desenvolvido por : Murilo"
                );
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cadastro de cliente");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox1.BackColor =panel1.BackColor;
        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.LightGray;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            pictureBox1.BackColor = panel1.BackColor;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //PerformClick(), aplicar em outro botão
            //Botão clicando em outro
            versãoToolStripMenuItem.PerformClick();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Datetime.Now Data e hora atual da máquina
            //ToLongDateString(); apresenta somente a hora e o dia
            //lblHora = DateTime.Now.ToLongTimeString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //o intervalor= é em milisegundos
            // ou seja, 1 segundo é 1000 milisegundos
            lblHora.Text = DateTime.Now.ToLongTimeString();
            lblData.Text = DateTime.Now.ToShortDateString();
        }

        private void saiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //iremos chamar tela de cadastro para isso é preciso
            //intstanciar a tela na memória
            // ouseja, carregar a tela na memória ram

            //para realizar um instancia, é preciso chamar o tipo de dados 
            //definir uma váriavel
            // usar a palavra reservada new
            //o chamar  o método constructor do Dado 
            // ou seja, o mesmo do tipo de dados com o parenteses
            // no final ex: Cliente cliente = new Cliente();

            frmCadCliente frm = new frmCadCliente();
            //Agora posso chamar a abertura da tela
            ////irei  abrir a tela separa do formAnterior 
            //frm.Show();

            //irei abrir a tela trava a tela anterior
            //geralmente utilizada em telas de cadastro
            frm.ShowDialog();
        }

        private void vendasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //chamar a tela de movimentação no modo venda
            //para isso basta adicionar o parametro no momento 
            //da instancia da tela 
            //0 - orçamento
            //1 - venda

            frmMovimentacao movimentacao = new frmMovimentacao(0);
            movimentacao.ShowDialog();


            
        }

        private void orçamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMovimentacao movimentacao = new frmMovimentacao(1);
            movimentacao.ShowDialog();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manipuladorDeArquivosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmManipulaArquivos tela a ser aberta
            //frm váriável que receberá a instancia da tela
            //ou seja, será a propria tela desejada
            //new frmManipulaArquivo() criada a instancia da tela 
            //desejada em memória (RAM), ou seja é o mesmo nome
            //da tela adicionando os parenteses no final()
            //ele representam a chamada do constructor
            //método responsável por cirar a tela em memória
            //frm.Show(); irá realizar a exibição da tela
            frmManipulaArquivo frm = new frmManipulaArquivo();
            frm.Show();
        }

        private void configuraçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Chamar a tela de configuração
            frmConfiguracoes frm = new frmConfiguracoes();
            frm.Show();
        }
    }
}
