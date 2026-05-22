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
    public partial class frmMovimentacao : Form
    {
        //para alterar o modo de abertura de tela 
        // é preciso receber um paramero durante a chamada

        //quando receber zero (0) será modo orçamento
        //quando receber um (1) será modo Venda
        //Para basta adicionar um parametro no constructor da tela
        //método abaixo que posssui o mesmo nome da tela 
        //Ex: public frmMovimentacao()

        //Também é preciso criar uma váriavel global
        // para salvar o método que a tela foi aberta
        // para determinar o cursor das rotinas

        //Váriaveis globais criamos fora dos métodos e funções
        //Ou seja aqui em baixo
        //Por padrão abrirá no modo orçamento

        int modoTela = 0;
        //este é constructor

        public frmMovimentacao(int ParametroModoTela)
        {
            InitializeComponent();

            //salvar o modo tela
            modoTela = ParametroModoTela;

            if(ParametroModoTela == 0)
            {
                lblModoTela.Text = "Venda";
                pnlModoTela.BackColor = Color.Blue;
            }
            else if (ParametroModoTela == 1 )
            {
                lblModoTela.Text = "Orçamento";
                pnlModoTela.BackColor = Color.Red;
            }

            //mudar o titulo da tela
            //this se refere a propria tela
            this.Text = lblModoTela.Text;
        }
    }
}
