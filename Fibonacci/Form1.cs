using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace FibonacciApp
{
    public class MainForm : Form
    {
        private Label lblTitle;
        private Label lblInput;
        private TextBox txtLimit;
        private Button btnCalculate;
        private ListBox lstResults;
        private Panel pnlHeader;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Configurações do Formulário
            this.Text = "Gerador de Fibonacci Moderno";
            this.Size = new Size(400, 550);
            this.BackColor = Color.FromArgb(30, 30, 30); // Fundo Grafite Escuro
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Painel de Cabeçalho (Colorido)
            pnlHeader = new Panel();
            pnlHeader.Size = new Size(400, 80);
            pnlHeader.BackColor = Color.FromArgb(108, 92, 231); // Roxo Vibrante
            pnlHeader.Dock = DockStyle.Top;

            // Título
            lblTitle = new Label();
            lblTitle.Text = "Sequência de Fibonacci";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Size = new Size(300, 40);
            lblTitle.Location = new Point(50, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            pnlHeader.Controls.Add(lblTitle);

            // Label de Instrução
            lblInput = new Label();
            lblInput.Text = "Quantos números deseja gerar?";
            lblInput.ForeColor = Color.FromArgb(220, 221, 225);
            lblInput.Font = new Font("Segoe UI", 10);
            lblInput.Location = new Point(30, 100);
            lblInput.Size = new Size(250, 20);

            // TextBox Estilizada
            txtLimit = new TextBox();
            txtLimit.Location = new Point(30, 125);
            txtLimit.Size = new Size(325, 30);
            txtLimit.Font = new Font("Segoe UI", 12);
            txtLimit.BackColor = Color.FromArgb(45, 52, 54);
            txtLimit.ForeColor = Color.Cyan;
            txtLimit.BorderStyle = BorderStyle.FixedSingle;

            // Botão Calcular
            btnCalculate = new Button();
            btnCalculate.Text = "GERAR SEQUÊNCIA";
            btnCalculate.Location = new Point(30, 170);
            btnCalculate.Size = new Size(325, 45);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.BackColor = Color.FromArgb(0, 184, 148); // Verde Esmeralda
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCalculate.Cursor = Cursors.Hand;
            btnCalculate.Click += BtnCalculate_Click;

            // ListBox de Resultados
            lstResults = new ListBox();
            lstResults.Location = new Point(30, 230);
            lstResults.Size = new Size(325, 250);
            lstResults.Font = new Font("Consolas", 12);
            lstResults.BackColor = Color.FromArgb(45, 52, 54);
            lstResults.ForeColor = Color.FromArgb(255, 234, 167); // Amarelo Pastel
            lstResults.BorderStyle = BorderStyle.None;

            // Adicionando controles ao Form
            this.Controls.Add(pnlHeader);
            this.Controls.Add(lblInput);
            this.Controls.Add(txtLimit);
            this.Controls.Add(btnCalculate);
            this.Controls.Add(lstResults);
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            lstResults.Items.Clear();

            if (int.TryParse(txtLimit.Text, out int n) && n > 0)
            {
                long a = 0, b = 1;
                
                for (int i = 0; i < n; i++)
                {
                    lstResults.Items.Add($"{i + 1}º número: {a}");
                    long temp = a;
                    a = b;
                    b = temp + b;
                }
            }
            else
            {
                MessageBox.Show("Por favor, insira um número inteiro positivo válido.", 
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}