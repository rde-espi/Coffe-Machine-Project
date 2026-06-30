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
    public partial class Maquina_de_Cafe : Form
    {
        public static decimal saldo;
        public Maquina_de_Cafe()
        {
            InitializeComponent();
            ControlarSaldo();
        }
       public void ControlarSaldo()//ativa e desativa botões de modo a não passal o saldo maximo
        {
            if(saldo>=(byte)0.20) //até que haja saldo para no minimo uma un da bebida mais barada permanece em false
            {
                btn_pedirBebida.Enabled = true;
            }
            if (saldo >= 5)//defende o saldo máximo
            {
                btn_cinco.Enabled = false;
                btn_dez.Enabled = false;
                btn_vinte.Enabled = false;
                btn_cinquenta.Enabled = false;
                btn_umEuro.Enabled = false;
                btn_doisEuros.Enabled = false;
                MessageBox.Show("Saldo maximo atingido");
                btn_pedirBebida.Focus();
            }
            //Condições para controlar a possibilidade de passar o saldo máximo
            if (saldo > 3)
            {
                btn_doisEuros.Enabled = false;
            }
            if (saldo > 4)
            {
                btn_umEuro.Enabled = false;
            }
            if (saldo > (decimal)4.50)
            {
                btn_cinquenta.Enabled = false;
            }
            if (saldo > (decimal)4.80)
            {
                btn_vinte.Enabled = false;
            }
            if (saldo > (decimal)4.90)
            {
                btn_dez.Enabled = false;
            }
            if (saldo > (decimal)4.95)
            {
                btn_cinco.Enabled = false;
            }
        }
        private void btn_cinco_Click(object sender, EventArgs e)
        {
            saldo = saldo + (decimal)0.05;
            lbl_saldo.Text = (saldo.ToString("C"));
            ControlarSaldo();
        }

        private void btn_dez_Click(object sender, EventArgs e)
        {
            saldo = saldo + (decimal)0.10;
                lbl_saldo.Text = (saldo.ToString("C"));
            ControlarSaldo();
        }

        private void btn_vinte_Click(object sender, EventArgs e)
        {
            saldo = saldo + (decimal)0.20;
                lbl_saldo.Text = (saldo.ToString("C"));
            ControlarSaldo();
        }

        private void btn_cinquenta_Click(object sender, EventArgs e)
        {
            saldo = saldo + (decimal)0.50;
                lbl_saldo.Text = (saldo.ToString("C"));
            ControlarSaldo();
        }

        private void btn_umEuro_Click(object sender, EventArgs e)
        {
            saldo = saldo + 1;
                lbl_saldo.Text = (saldo.ToString("C"));
            ControlarSaldo();
        }

        private void btn_doisEuros_Click(object sender, EventArgs e)
        {
           
            saldo = saldo + 2;
                lbl_saldo.Text = (saldo.ToString("C"));
           ControlarSaldo();
            
        }

        private void btn_pedirBebida_Click(object sender, EventArgs e)
        {
            //abre o form de seleção
            Funcoes_e_Variaveis_Globais.saldo = saldo;
            EscolherBebidas Escolher = new EscolherBebidas();
            Escolher.ShowDialog();
            Close();
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
