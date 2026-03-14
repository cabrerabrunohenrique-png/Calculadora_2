namespace Calculadora_2
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.La_Resultado = new System.Windows.Forms.Label();
            this.text_Entrada = new System.Windows.Forms.TextBox();
            this.bt_ParOuImpar = new System.Windows.Forms.Button();
            this.bt_QualMaior = new System.Windows.Forms.Button();
            this.text_A = new System.Windows.Forms.TextBox();
            this.text_B = new System.Windows.Forms.TextBox();
            this.text_C = new System.Windows.Forms.TextBox();
            this.text_Letra = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.text_Mes = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.bt_mediaNota = new System.Windows.Forms.Button();
            this.text_Nota1 = new System.Windows.Forms.TextBox();
            this.text_Nota2 = new System.Windows.Forms.TextBox();
            this.text_Nota3 = new System.Windows.Forms.TextBox();
            this.text_Nome = new System.Windows.Forms.TextBox();
            this.text_Salario = new System.Windows.Forms.TextBox();
            this.bt_CalcularSalario = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // La_Resultado
            // 
            this.La_Resultado.AutoSize = true;
            this.La_Resultado.Location = new System.Drawing.Point(75, 105);
            this.La_Resultado.Name = "La_Resultado";
            this.La_Resultado.Size = new System.Drawing.Size(81, 13);
            this.La_Resultado.TabIndex = 0;
            this.La_Resultado.Text = "Digite o numero";
            this.La_Resultado.Click += new System.EventHandler(this.La_Resultado_Click);
            // 
            // text_Entrada
            // 
            this.text_Entrada.Location = new System.Drawing.Point(12, 82);
            this.text_Entrada.Name = "text_Entrada";
            this.text_Entrada.Size = new System.Drawing.Size(188, 20);
            this.text_Entrada.TabIndex = 1;
            this.text_Entrada.TextChanged += new System.EventHandler(this.text_Entrada_TextChanged);
            // 
            // bt_ParOuImpar
            // 
            this.bt_ParOuImpar.Location = new System.Drawing.Point(12, 124);
            this.bt_ParOuImpar.Name = "bt_ParOuImpar";
            this.bt_ParOuImpar.Size = new System.Drawing.Size(211, 64);
            this.bt_ParOuImpar.TabIndex = 2;
            this.bt_ParOuImpar.Text = "Positivo  ou Negativo ?";
            this.bt_ParOuImpar.UseVisualStyleBackColor = true;
            this.bt_ParOuImpar.Click += new System.EventHandler(this.bt_ParOuImpar_Click);
            // 
            // bt_QualMaior
            // 
            this.bt_QualMaior.Location = new System.Drawing.Point(12, 275);
            this.bt_QualMaior.Name = "bt_QualMaior";
            this.bt_QualMaior.Size = new System.Drawing.Size(211, 50);
            this.bt_QualMaior.TabIndex = 3;
            this.bt_QualMaior.Text = "Qual maior numero ?";
            this.bt_QualMaior.UseVisualStyleBackColor = true;
            this.bt_QualMaior.Click += new System.EventHandler(this.bt_QualMaior_Click);
            // 
            // text_A
            // 
            this.text_A.Location = new System.Drawing.Point(12, 331);
            this.text_A.Name = "text_A";
            this.text_A.Size = new System.Drawing.Size(100, 20);
            this.text_A.TabIndex = 4;
            // 
            // text_B
            // 
            this.text_B.Location = new System.Drawing.Point(12, 358);
            this.text_B.Name = "text_B";
            this.text_B.Size = new System.Drawing.Size(100, 20);
            this.text_B.TabIndex = 5;
            // 
            // text_C
            // 
            this.text_C.Location = new System.Drawing.Point(12, 384);
            this.text_C.Name = "text_C";
            this.text_C.Size = new System.Drawing.Size(100, 20);
            this.text_C.TabIndex = 6;
            // 
            // text_Letra
            // 
            this.text_Letra.Location = new System.Drawing.Point(346, 82);
            this.text_Letra.Name = "text_Letra";
            this.text_Letra.Size = new System.Drawing.Size(100, 20);
            this.text_Letra.TabIndex = 7;
            this.text_Letra.TextChanged += new System.EventHandler(this.text_Letra_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(346, 130);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(121, 53);
            this.button1.TabIndex = 8;
            this.button1.Text = "Vogal ou Consoante";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // text_Mes
            // 
            this.text_Mes.Location = new System.Drawing.Point(606, 82);
            this.text_Mes.Name = "text_Mes";
            this.text_Mes.Size = new System.Drawing.Size(100, 20);
            this.text_Mes.TabIndex = 9;
            this.text_Mes.TextChanged += new System.EventHandler(this.text_Mes_TextChanged);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(606, 130);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 53);
            this.button2.TabIndex = 10;
            this.button2.Text = "Descubra o mes";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // bt_mediaNota
            // 
            this.bt_mediaNota.Location = new System.Drawing.Point(346, 233);
            this.bt_mediaNota.Name = "bt_mediaNota";
            this.bt_mediaNota.Size = new System.Drawing.Size(137, 50);
            this.bt_mediaNota.TabIndex = 11;
            this.bt_mediaNota.Text = "Media nota";
            this.bt_mediaNota.UseVisualStyleBackColor = true;
            this.bt_mediaNota.Click += new System.EventHandler(this.bt_mediaNota_Click);
            // 
            // text_Nota1
            // 
            this.text_Nota1.Location = new System.Drawing.Point(346, 291);
            this.text_Nota1.Name = "text_Nota1";
            this.text_Nota1.Size = new System.Drawing.Size(137, 20);
            this.text_Nota1.TabIndex = 12;
            // 
            // text_Nota2
            // 
            this.text_Nota2.Location = new System.Drawing.Point(346, 317);
            this.text_Nota2.Name = "text_Nota2";
            this.text_Nota2.Size = new System.Drawing.Size(137, 20);
            this.text_Nota2.TabIndex = 13;
            // 
            // text_Nota3
            // 
            this.text_Nota3.Location = new System.Drawing.Point(346, 358);
            this.text_Nota3.Name = "text_Nota3";
            this.text_Nota3.Size = new System.Drawing.Size(137, 20);
            this.text_Nota3.TabIndex = 14;
            // 
            // text_Nome
            // 
            this.text_Nome.Location = new System.Drawing.Point(346, 391);
            this.text_Nome.Name = "text_Nome";
            this.text_Nome.Size = new System.Drawing.Size(137, 20);
            this.text_Nome.TabIndex = 15;
            // 
            // text_Salario
            // 
            this.text_Salario.Location = new System.Drawing.Point(581, 233);
            this.text_Salario.Name = "text_Salario";
            this.text_Salario.Size = new System.Drawing.Size(100, 20);
            this.text_Salario.TabIndex = 17;
            this.text_Salario.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // bt_CalcularSalario
            // 
            this.bt_CalcularSalario.Location = new System.Drawing.Point(581, 291);
            this.bt_CalcularSalario.Name = "bt_CalcularSalario";
            this.bt_CalcularSalario.Size = new System.Drawing.Size(100, 61);
            this.bt_CalcularSalario.TabIndex = 18;
            this.bt_CalcularSalario.Text = "Calcular salario";
            this.bt_CalcularSalario.UseVisualStyleBackColor = true;
            this.bt_CalcularSalario.Click += new System.EventHandler(this.bt_CalcularSalario_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(343, 414);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "Digite o nome";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(603, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Escreva o mes";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(588, 256);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 13);
            this.label3.TabIndex = 21;
            this.label3.Text = "Digite o salario";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(118, 338);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Digite um numero";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(118, 361);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 13);
            this.label5.TabIndex = 23;
            this.label5.Text = "Digite outro numero";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(118, 391);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 13);
            this.label6.TabIndex = 24;
            this.label6.Text = "Digite mais um numero";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(343, 105);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 13);
            this.label7.TabIndex = 25;
            this.label7.Text = "Digite uma letra";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bt_CalcularSalario);
            this.Controls.Add(this.text_Salario);
            this.Controls.Add(this.text_Nome);
            this.Controls.Add(this.text_Nota3);
            this.Controls.Add(this.text_Nota2);
            this.Controls.Add(this.text_Nota1);
            this.Controls.Add(this.bt_mediaNota);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.text_Mes);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.text_Letra);
            this.Controls.Add(this.text_C);
            this.Controls.Add(this.text_B);
            this.Controls.Add(this.text_A);
            this.Controls.Add(this.bt_QualMaior);
            this.Controls.Add(this.bt_ParOuImpar);
            this.Controls.Add(this.text_Entrada);
            this.Controls.Add(this.La_Resultado);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label La_Resultado;
        private System.Windows.Forms.TextBox text_Entrada;
        private System.Windows.Forms.Button bt_ParOuImpar;
        private System.Windows.Forms.Button bt_QualMaior;
        private System.Windows.Forms.TextBox text_A;
        private System.Windows.Forms.TextBox text_B;
        private System.Windows.Forms.TextBox text_C;
        private System.Windows.Forms.TextBox text_Letra;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox text_Mes;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button bt_mediaNota;
        private System.Windows.Forms.TextBox text_Nota1;
        private System.Windows.Forms.TextBox text_Nota2;
        private System.Windows.Forms.TextBox text_Nota3;
        private System.Windows.Forms.TextBox text_Nome;
        private System.Windows.Forms.TextBox text_Salario;
        private System.Windows.Forms.Button bt_CalcularSalario;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}

