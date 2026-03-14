using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void text_Entrada_TextChanged(object sender, EventArgs e)
        {

        }

        private void bt_ParOuImpar_Click(object sender, EventArgs e)
        {
            if (text_Entrada.Text != string.Empty)
            {
                int numero = int.Parse(text_Entrada.Text);
                if (numero > 0)
                {
                    MessageBox.Show("Numero escolhido foi " + numero, "Positivo");
                }
                if (numero < 0)
                {
                    MessageBox.Show("Numero escolhido foi " + numero, "Negativo");
                }
                if (numero == 0)
                {
                    MessageBox.Show("Escolheu o 0", "zeROOOOO");
                }
            }

        }

        private void bt_QualMaior_Click(object sender, EventArgs e)
        {

            int primeiraEscolha = int.Parse(text_A.Text);
            int segundaEscolha = int.Parse(text_B.Text);
            int terceiraEscolha = int.Parse(text_C.Text);

            if (primeiraEscolha > segundaEscolha && primeiraEscolha > terceiraEscolha)
            {
                MessageBox.Show("Numero maior é " + primeiraEscolha);
            }
            else if (segundaEscolha > primeiraEscolha && segundaEscolha > terceiraEscolha)
            {
                MessageBox.Show("Numero maior é " + segundaEscolha);
            }
            else if (terceiraEscolha> primeiraEscolha && terceiraEscolha > segundaEscolha)
            {
                MessageBox.Show("Numero maior é " + terceiraEscolha);
            }
            else
            {
                MessageBox.Show("Dois numeros OU MAIS  foram repitidos, refaça", "ATENCAO");
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (text_Letra.Text != string.Empty)
            {
                string letra = text_Letra.Text;

               


                if (letra =="a" || letra == "e" || letra == "i" || letra == "o" || letra == "u" || letra == "A" || letra == "E" || letra == "I" || letra == "O" || letra == "U")
                {
                    MessageBox.Show("Voce escoheu uma VOGAL sendo  " + letra, "VOGAL");
                }
                               
                else
                {
                    MessageBox.Show("Voce escoheu uma CONSOANTE sendo " + letra, "CONSOANTE");
                }

              
            }

        }

        private void text_Letra_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void text_Mes_TextChanged(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {

            string mes = text_Mes.Text;
            if (mes == "janeiro" || mes == "JANEIRO" || mes == "marco" || mes == "MARCO" ||
            mes == "maio" || mes == "MAIO" || mes == "julho" || mes == "JULHO" || mes == "AGOSTO" ||
            mes == "agosto" || mes == "outubro" || mes == "OUTUBRO" || mes == "dezembro" || mes == "DEZEMBRO")
            {
                MessageBox.Show("O mes de " + mes + " tem 31 dias no ano de 2026", mes);
            } else if (mes == "abril" || mes == "ABRIL" || mes == "junho" || mes == "JUNHO" || mes == "setembro" || mes == "SETEMBRO")
            {
                MessageBox.Show("O mes de " + mes + " tem 30 dias no ano de 2026");
            }

            else if (mes == "fevereiro" || mes == "FEVEREIRO")
            {
                MessageBox.Show("O mes de " + mes + " tem 28 dias no ano de 2026", mes);
            }
            else
            {
                MessageBox.Show("Nao é uma mes");
            }
            
        }

        private void bt_mediaNota_Click(object sender, EventArgs e)
        {
            if (text_Nota1.Text != string.Empty)
            {
                int nota1 = int.Parse(text_Nota1.Text);
                int nota2 = int.Parse(text_Nota2.Text);
                int nota3 = int.Parse(text_Nota3.Text);
                int notaMedia = (nota1 + nota2 + nota3) / 3;
                string nome = text_Nome.Text;
                if (notaMedia >= 7 && nome == "bruno")
                {
                    MessageBox.Show("Aprovado media foi " + notaMedia, "APROVADO");
                }
                if (notaMedia < 7 && nome == "bruno")
                {
                    MessageBox.Show("Reprovado media foi " + notaMedia, "REPROVADO");
                }

                if (notaMedia >= 7 && nome == "")
                {
                    MessageBox.Show("Coloque o nome correto");
                }
                if (notaMedia < 7 && nome == "")
                {
                    MessageBox.Show("Coloque o nome correto");
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

            
        }

        private void bt_CalcularSalario_Click(object sender, EventArgs e)
        {
            double salarioReajustado;

            if (text_Salario.Text != string.Empty)
            {
                double salario = double.Parse(text_Salario.Text);
                if (salario < 1000)
                {
                    salarioReajustado = salario * 1.20;
                    MessageBox.Show("Salario foi rajustado com mais 20%. Passando a ser o valor de R$" + salarioReajustado);
                }
                if (salario >= 1000 && salario <= 2000)
                {
                    salarioReajustado = salario * 1.15;
                    MessageBox.Show("Salario foi reajustado com mais 15%. Passando a ser o valor de R$" + salarioReajustado);
                }
                if (salario >2000)
                {
                    salarioReajustado = salario * 1.10;
                    MessageBox.Show("Salario foi reajustado com mais 10%. Passando a ser o valor de R$" + salarioReajustado);
                }
            }




        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void La_Resultado_Click(object sender, EventArgs e)
        {

        }
    } }  