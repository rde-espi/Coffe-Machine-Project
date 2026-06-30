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
    public partial class ChangeAprentation : Form
    {
        public ChangeAprentation()
        {
            InitializeComponent();
        }

        private void ChangeAprentation_Load(object sender, EventArgs e)
        {
            if (EscolherBebidas.saldoAtual == EscolherBebidas.saldoInicial)//caso nada seja comprado
            {
                lbl_mensagemFinal.Text=("Lamentamos não ter nada do seu agrado\nNão esqueça o seu dinheiro" + EscolherBebidas.saldoAtual.ToString("C"));
            }
            if (EscolherBebidas.saldoAtual != 5)
            {
                lbl_mensagemFinal.Text=("Não esqueça o seu troco de " + EscolherBebidas.saldoAtual.ToString("C") + "\nObrigado!");
            }
                if(EscolherBebidas.saldoAtual>=2&& EscolherBebidas.saldoAtual>0)
                {
                do
                {
                    Funcoes_e_Variaveis_Globais.moedaDois++;
                    EscolherBebidas.saldoAtual = EscolherBebidas.saldoAtual - 2;
                } while (EscolherBebidas.saldoAtual >= 2);
                }
                lbl_doisEuro.Text = Funcoes_e_Variaveis_Globais.moedaDois.ToString()+"X";
                if(EscolherBebidas.saldoAtual>=1 && EscolherBebidas.saldoAtual > 0)
                {
                do
                {
                    Funcoes_e_Variaveis_Globais.moedaUm++;
                    EscolherBebidas.saldoAtual = EscolherBebidas.saldoAtual - 1;
                } while (EscolherBebidas.saldoAtual >= 1);
                }
                lbl_umEuro.Text=Funcoes_e_Variaveis_Globais.moedaUm.ToString()+"X";
                if(EscolherBebidas.saldoAtual>=(decimal)0.50 && EscolherBebidas.saldoAtual > 0)
                {
                do
                {
                    Funcoes_e_Variaveis_Globais.moedaCinquenta++;
                    EscolherBebidas.saldoAtual = EscolherBebidas.saldoAtual - (decimal)0.50;
                } while (EscolherBebidas.saldoAtual >= (decimal)0.50);
                }
                lbl_cinquenta.Text = Funcoes_e_Variaveis_Globais.moedaCinquenta.ToString()+"X";
                if(EscolherBebidas.saldoAtual >= (decimal)0.20 && EscolherBebidas.saldoAtual > 0)
                {
                do
                {
                    Funcoes_e_Variaveis_Globais.moedaVinte++;
                    EscolherBebidas.saldoAtual = EscolherBebidas.saldoAtual - (decimal)0.2m;
                   
                } while (EscolherBebidas.saldoAtual >= (decimal)0.20);
                }
                lbl_vinte.Text = Funcoes_e_Variaveis_Globais.moedaVinte.ToString() + "X";
                if(EscolherBebidas.saldoAtual >= (decimal)0.10 && EscolherBebidas.saldoAtual > 0)
                {
                do
                {
                    Funcoes_e_Variaveis_Globais.moedaDez++;
                    EscolherBebidas.saldoAtual = EscolherBebidas.saldoAtual - (decimal)0.10;
                } while (EscolherBebidas.saldoAtual >= (decimal)0.10);
                }
                lbl_dez.Text = Funcoes_e_Variaveis_Globais.moedaDez.ToString() + "X";
                if(EscolherBebidas.saldoAtual>=(decimal)0.05)
                {
                do
                {
                    Funcoes_e_Variaveis_Globais.moedaCinco++;
                    EscolherBebidas.saldoAtual = EscolherBebidas.saldoAtual-(decimal)0.05;
                    Math.Round(EscolherBebidas.saldoAtual, 2);
                } while (EscolherBebidas.saldoAtual != 0 && EscolherBebidas.saldoAtual >(decimal)0.05);
                }
                lbl_cinco.Text = Funcoes_e_Variaveis_Globais.moedaCinco.ToString() + "X";
            
        }

        private void btn_terminar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
