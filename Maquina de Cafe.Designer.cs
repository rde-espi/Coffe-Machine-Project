namespace Coffe_Machine_Project
{
    partial class Maquina_de_Cafe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Maquina_de_Cafe));
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_saldo = new System.Windows.Forms.Label();
            this.btn_cinco = new System.Windows.Forms.Button();
            this.btn_dez = new System.Windows.Forms.Button();
            this.btn_vinte = new System.Windows.Forms.Button();
            this.btn_cinquenta = new System.Windows.Forms.Button();
            this.btn_umEuro = new System.Windows.Forms.Button();
            this.btn_doisEuros = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_pedirBebida = new System.Windows.Forms.Button();
            this.btn_cancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Segoe Script", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.Color.Azure;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(436, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ola! Por Favor Carregue o Saldo";
            // 
            // lbl_saldo
            // 
            this.lbl_saldo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_saldo.BackColor = System.Drawing.Color.Transparent;
            this.lbl_saldo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_saldo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_saldo.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_saldo.ForeColor = System.Drawing.Color.Azure;
            this.lbl_saldo.Location = new System.Drawing.Point(454, 9);
            this.lbl_saldo.Name = "lbl_saldo";
            this.lbl_saldo.Size = new System.Drawing.Size(107, 42);
            this.lbl_saldo.TabIndex = 1;
            this.lbl_saldo.Text = "Saldo";
            this.lbl_saldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_cinco
            // 
            this.btn_cinco.AutoSize = true;
            this.btn_cinco.BackColor = System.Drawing.Color.Transparent;
            this.btn_cinco.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_cinco.FlatAppearance.BorderSize = 2;
            this.btn_cinco.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cinco.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_cinco.ForeColor = System.Drawing.Color.Azure;
            this.btn_cinco.Location = new System.Drawing.Point(22, 74);
            this.btn_cinco.Name = "btn_cinco";
            this.btn_cinco.Size = new System.Drawing.Size(100, 51);
            this.btn_cinco.TabIndex = 2;
            this.btn_cinco.Text = "0,05€";
            this.btn_cinco.UseVisualStyleBackColor = false;
            this.btn_cinco.Click += new System.EventHandler(this.btn_cinco_Click);
            // 
            // btn_dez
            // 
            this.btn_dez.AutoSize = true;
            this.btn_dez.BackColor = System.Drawing.Color.Transparent;
            this.btn_dez.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_dez.FlatAppearance.BorderSize = 2;
            this.btn_dez.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_dez.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_dez.ForeColor = System.Drawing.Color.Azure;
            this.btn_dez.Location = new System.Drawing.Point(140, 74);
            this.btn_dez.Name = "btn_dez";
            this.btn_dez.Size = new System.Drawing.Size(100, 51);
            this.btn_dez.TabIndex = 2;
            this.btn_dez.Text = "0,10€";
            this.btn_dez.UseVisualStyleBackColor = false;
            this.btn_dez.Click += new System.EventHandler(this.btn_dez_Click);
            // 
            // btn_vinte
            // 
            this.btn_vinte.AutoSize = true;
            this.btn_vinte.BackColor = System.Drawing.Color.Transparent;
            this.btn_vinte.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_vinte.FlatAppearance.BorderSize = 2;
            this.btn_vinte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_vinte.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_vinte.ForeColor = System.Drawing.Color.Azure;
            this.btn_vinte.Location = new System.Drawing.Point(256, 74);
            this.btn_vinte.Name = "btn_vinte";
            this.btn_vinte.Size = new System.Drawing.Size(100, 51);
            this.btn_vinte.TabIndex = 2;
            this.btn_vinte.Text = "0,20€";
            this.btn_vinte.UseVisualStyleBackColor = false;
            this.btn_vinte.Click += new System.EventHandler(this.btn_vinte_Click);
            // 
            // btn_cinquenta
            // 
            this.btn_cinquenta.AutoSize = true;
            this.btn_cinquenta.BackColor = System.Drawing.Color.Transparent;
            this.btn_cinquenta.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_cinquenta.FlatAppearance.BorderSize = 2;
            this.btn_cinquenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cinquenta.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_cinquenta.ForeColor = System.Drawing.Color.Azure;
            this.btn_cinquenta.Location = new System.Drawing.Point(22, 143);
            this.btn_cinquenta.Name = "btn_cinquenta";
            this.btn_cinquenta.Size = new System.Drawing.Size(100, 51);
            this.btn_cinquenta.TabIndex = 2;
            this.btn_cinquenta.Text = "0,50€";
            this.btn_cinquenta.UseVisualStyleBackColor = false;
            this.btn_cinquenta.Click += new System.EventHandler(this.btn_cinquenta_Click);
            // 
            // btn_umEuro
            // 
            this.btn_umEuro.AutoSize = true;
            this.btn_umEuro.BackColor = System.Drawing.Color.Transparent;
            this.btn_umEuro.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_umEuro.FlatAppearance.BorderSize = 2;
            this.btn_umEuro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_umEuro.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_umEuro.ForeColor = System.Drawing.Color.Azure;
            this.btn_umEuro.Location = new System.Drawing.Point(140, 143);
            this.btn_umEuro.Name = "btn_umEuro";
            this.btn_umEuro.Size = new System.Drawing.Size(100, 51);
            this.btn_umEuro.TabIndex = 2;
            this.btn_umEuro.Text = "1€";
            this.btn_umEuro.UseVisualStyleBackColor = false;
            this.btn_umEuro.Click += new System.EventHandler(this.btn_umEuro_Click);
            // 
            // btn_doisEuros
            // 
            this.btn_doisEuros.AutoSize = true;
            this.btn_doisEuros.BackColor = System.Drawing.Color.Transparent;
            this.btn_doisEuros.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_doisEuros.FlatAppearance.BorderSize = 2;
            this.btn_doisEuros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_doisEuros.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_doisEuros.ForeColor = System.Drawing.Color.Azure;
            this.btn_doisEuros.Location = new System.Drawing.Point(256, 143);
            this.btn_doisEuros.Name = "btn_doisEuros";
            this.btn_doisEuros.Size = new System.Drawing.Size(100, 51);
            this.btn_doisEuros.TabIndex = 2;
            this.btn_doisEuros.Text = "2€";
            this.btn_doisEuros.UseVisualStyleBackColor = false;
            this.btn_doisEuros.Click += new System.EventHandler(this.btn_doisEuros_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = global::Coffe_Machine_Project.Properties.Resources._916t1VsCg2qoo;
            this.pictureBox1.Location = new System.Drawing.Point(386, 74);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(175, 120);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // btn_pedirBebida
            // 
            this.btn_pedirBebida.AutoSize = true;
            this.btn_pedirBebida.BackColor = System.Drawing.Color.Transparent;
            this.btn_pedirBebida.Enabled = false;
            this.btn_pedirBebida.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_pedirBebida.FlatAppearance.BorderSize = 2;
            this.btn_pedirBebida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pedirBebida.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_pedirBebida.ForeColor = System.Drawing.Color.Azure;
            this.btn_pedirBebida.Location = new System.Drawing.Point(12, 230);
            this.btn_pedirBebida.Name = "btn_pedirBebida";
            this.btn_pedirBebida.Size = new System.Drawing.Size(344, 51);
            this.btn_pedirBebida.TabIndex = 2;
            this.btn_pedirBebida.Text = "Pedir Bebida";
            this.btn_pedirBebida.UseVisualStyleBackColor = false;
            this.btn_pedirBebida.Click += new System.EventHandler(this.btn_pedirBebida_Click);
            // 
            // btn_cancelar
            // 
            this.btn_cancelar.AutoSize = true;
            this.btn_cancelar.BackColor = System.Drawing.Color.Transparent;
            this.btn_cancelar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_cancelar.FlatAppearance.BorderSize = 2;
            this.btn_cancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancelar.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_cancelar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_cancelar.Location = new System.Drawing.Point(398, 230);
            this.btn_cancelar.Name = "btn_cancelar";
            this.btn_cancelar.Size = new System.Drawing.Size(159, 51);
            this.btn_cancelar.TabIndex = 4;
            this.btn_cancelar.Text = "Cancelar";
            this.btn_cancelar.UseVisualStyleBackColor = false;
            this.btn_cancelar.Click += new System.EventHandler(this.btn_cancelar_Click);
            // 
            // Maquina_de_Cafe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Chocolate;
            this.BackgroundImage = global::Coffe_Machine_Project.Properties.Resources.cafe_xicara_scaled_ppcmku4iadarusb5ej8iwccdgkyyx6to11szwg6ufc;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(569, 309);
            this.Controls.Add(this.btn_cancelar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_doisEuros);
            this.Controls.Add(this.btn_umEuro);
            this.Controls.Add(this.btn_pedirBebida);
            this.Controls.Add(this.btn_cinquenta);
            this.Controls.Add(this.btn_vinte);
            this.Controls.Add(this.btn_dez);
            this.Controls.Add(this.btn_cinco);
            this.Controls.Add(this.lbl_saldo);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Maquina_de_Cafe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Maquina de Cafe";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label lbl_saldo;
        private Button btn_cinco;
        private Button btn_dez;
        private Button btn_vinte;
        private Button btn_cinquenta;
        private Button btn_umEuro;
        private Button btn_doisEuros;
        private PictureBox pictureBox1;
        private Button btn_pedirBebida;
        private Button btn_cancelar;
    }
}