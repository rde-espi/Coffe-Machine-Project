using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coffe_Machine_Project
{
    public partial class EscolherBebidas : Form
    {
        public static decimal saldoAtual;//Armazena o saldo e vai alterando conforme as compras
        public static decimal saldoInicial;//Armazena o saldo incial para dar a diferença para calcular o troco
        public EscolherBebidas()
        {
            InitializeComponent();
            saldoInicial = Funcoes_e_Variaveis_Globais.saldo;
        }

        private void btn_cafe_Click(object sender, EventArgs e)
        {
            saldoAtual = Funcoes_e_Variaveis_Globais.saldo - (decimal)0.25;//recebe o valor carregado no form anterior
            lbl_saldo1.Text = saldoAtual.ToString("C");//converte para currency
            Funcoes_e_Variaveis_Globais.saldo= saldoAtual;//atualiza o saldo após a compra
            if (Funcoes_e_Variaveis_Globais.saldo < (decimal)0.20 || Funcoes_e_Variaveis_Globais.saldo == 0)
            {
                //para evitar saldos negativos, bloqueia os botões e foca em terminar quando o saldo é inferior
                //ao valor da bebida mais barata
                btn_cafe.Enabled = false;
                btn_cappuccino.Enabled = false;
                btn_cha.Enabled = false;
                btn_chocolate.Enabled = false;
                MessageBox.Show("Saldo insuficiente\n Por Favor recarregue ou encerre");
                Form activeForm = Maquina_de_Cafe.ActiveForm;
            }
        }

        private void btn_cappuccino_Click(object sender, EventArgs e)
        {
            saldoAtual = Funcoes_e_Variaveis_Globais.saldo - (decimal)0.30;
            lbl_saldo1.Text = saldoAtual.ToString("C");
            Funcoes_e_Variaveis_Globais.saldo = saldoAtual;//recebe o valor para calculo do troco
            //verifica de o saldo é superior ao preço da bebida mais barata
            if (Funcoes_e_Variaveis_Globais.saldo < (decimal)0.20 || Funcoes_e_Variaveis_Globais.saldo == 0)
            {
                btn_cafe.Enabled = false;
                btn_cappuccino.Enabled = false;
                btn_cha.Enabled = false;
                btn_chocolate.Enabled = false;
                MessageBox.Show("Saldo insuficiente\n Por Favor recarregue ou encerre");
                btn_terminar.Focus();
            }
        }

        private void btn_chocolate_Click(object sender, EventArgs e)
        {
            saldoAtual = Funcoes_e_Variaveis_Globais.saldo - (decimal)0.35;
            lbl_saldo1.Text = saldoAtual.ToString("C");
            Funcoes_e_Variaveis_Globais.saldo = saldoAtual;//recebe o valor para calculo do troco
            //verifica de o saldo é superior ao preço da bebida mais barata
            if (Funcoes_e_Variaveis_Globais.saldo < (decimal)0.20 || Funcoes_e_Variaveis_Globais.saldo == 0)
            {
                btn_cafe.Enabled = false;
                btn_cappuccino.Enabled = false;
                btn_cha.Enabled = false;
                btn_chocolate.Enabled = false;
                MessageBox.Show("Saldo insuficiente\n Por Favor recarregue ou encerre");
                btn_terminar.Focus();
            }
        }

        private void btn_cha_Click(object sender, EventArgs e)
        {
            saldoAtual= Funcoes_e_Variaveis_Globais.saldo - (decimal)0.20;
            lbl_saldo1.Text = saldoAtual.ToString("C");
            Funcoes_e_Variaveis_Globais.saldo = saldoAtual;//recebe o valor para calculo do troco
            //verifica de o saldo é superior ao preço da bebida mais barata
            if (Funcoes_e_Variaveis_Globais.saldo < (decimal)0.20 || Funcoes_e_Variaveis_Globais.saldo == 0)
            {
                btn_cafe.Enabled = false;
                btn_cappuccino.Enabled = false;
                btn_cha.Enabled = false;
                btn_chocolate.Enabled = false;
                MessageBox.Show("Saldo insuficiente\n Por Favor recarregue ou encerre");
                btn_terminar.Focus();
            }
        }

        private void EscolherBebidas_Load(object sender, EventArgs e)
        {
            saldoAtual = Funcoes_e_Variaveis_Globais.saldo;
            lbl_saldo1.Text = saldoAtual.ToString("C");//exibe o saldo ja formatado para moeda
        }

        private void btn_terminar_Click(object sender, EventArgs e)
        {
            Close();
            ChangeAprentation mostraTroco = new ChangeAprentation();
            mostraTroco.ShowDialog();
        }
    }
}
