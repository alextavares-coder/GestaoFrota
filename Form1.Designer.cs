namespace GestaoFrota
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRemover = new Button();
            btnAdicionar = new Button();
            lblEspecifico = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtPlaca = new TextBox();
            txtModelo = new TextBox();
            txtAno = new TextBox();
            txtValorDiaria = new TextBox();
            txtEspecifico = new TextBox();
            cmbTipoVeiculo = new ComboBox();
            dgvFrota = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvFrota).BeginInit();
            SuspendLayout();
            // 
            // btnRemover
            // 
            btnRemover.Location = new Point(174, 716);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(511, 29);
            btnRemover.TabIndex = 0;
            btnRemover.Text = "Remover Selecionado";
            btnRemover.UseVisualStyleBackColor = true;
            btnRemover.Click += btnRemover_Click_1;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(174, 300);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(511, 29);
            btnAdicionar.TabIndex = 1;
            btnAdicionar.Text = "Adicionar Veículo";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click_1;
            // 
            // lblEspecifico
            // 
            lblEspecifico.AutoSize = true;
            lblEspecifico.Location = new Point(107, 200);
            lblEspecifico.Name = "lblEspecifico";
            lblEspecifico.Size = new Size(76, 20);
            lblEspecifico.TabIndex = 2;
            lblEspecifico.Text = "Especifico";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(107, 93);
            label2.Name = "label2";
            label2.Size = new Size(44, 20);
            label2.TabIndex = 3;
            label2.Text = "Placa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(107, 245);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 4;
            label3.Text = "Modelo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(107, 134);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 5;
            label4.Text = "Ano";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(107, 168);
            label5.Name = "label5";
            label5.Size = new Size(87, 20);
            label5.TabIndex = 6;
            label5.Text = "Valor Diaria";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(157, 90);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(511, 27);
            txtPlaca.TabIndex = 8;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(174, 242);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(511, 27);
            txtModelo.TabIndex = 9;
            // 
            // txtAno
            // 
            txtAno.Location = new Point(157, 131);
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(511, 27);
            txtAno.TabIndex = 10;
            // 
            // txtValorDiaria
            // 
            txtValorDiaria.Location = new Point(200, 165);
            txtValorDiaria.Name = "txtValorDiaria";
            txtValorDiaria.Size = new Size(511, 27);
            txtValorDiaria.TabIndex = 11;
            // 
            // txtEspecifico
            // 
            txtEspecifico.Location = new Point(189, 197);
            txtEspecifico.Name = "txtEspecifico";
            txtEspecifico.Size = new Size(511, 27);
            txtEspecifico.TabIndex = 12;
            // 
            // cmbTipoVeiculo
            // 
            cmbTipoVeiculo.FormattingEnabled = true;
            cmbTipoVeiculo.Location = new Point(107, 36);
            cmbTipoVeiculo.Name = "cmbTipoVeiculo";
            cmbTipoVeiculo.Size = new Size(561, 28);
            cmbTipoVeiculo.TabIndex = 13;
            // 
            // dgvFrota
            // 
            dgvFrota.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFrota.Location = new Point(92, 345);
            dgvFrota.Name = "dgvFrota";
            dgvFrota.RowHeadersWidth = 51;
            dgvFrota.Size = new Size(619, 353);
            dgvFrota.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 806);
            Controls.Add(dgvFrota);
            Controls.Add(cmbTipoVeiculo);
            Controls.Add(txtEspecifico);
            Controls.Add(txtValorDiaria);
            Controls.Add(txtAno);
            Controls.Add(txtModelo);
            Controls.Add(txtPlaca);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblEspecifico);
            Controls.Add(btnAdicionar);
            Controls.Add(btnRemover);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestão de Frota";
            ((System.ComponentModel.ISupportInitialize)dgvFrota).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRemover;
        private Button btnAdicionar;
        private Label lblEspecifico;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtPlaca;
        private TextBox txtModelo;
        private TextBox txtAno;
        private TextBox txtValorDiaria;
        private TextBox txtEspecifico;
        private ComboBox cmbTipoVeiculo;
        private DataGridView dgvFrota;
    }
}
