namespace Coffe_Machine_Project
{
    partial class EscolherBebidas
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_cafe = new System.Windows.Forms.Button();
            this.btn_cappuccino = new System.Windows.Forms.Button();
            this.btn_chocolate = new System.Windows.Forms.Button();
            this.btn_cha = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_saldo1 = new System.Windows.Forms.Label();
            this.btn_terminar = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btn_cafe, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_cappuccino, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_chocolate, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btn_cha, 1, 1);
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(1, 37);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(557, 344);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btn_cafe
            // 
            this.btn_cafe.BackgroundImage = global::Coffe_Machine_Project.Properties.Resources.espresso_1;
            this.btn_cafe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_cafe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_cafe.FlatAppearance.BorderSize = 2;
            this.btn_cafe.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Azure;
            this.btn_cafe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cafe.Font = new System.Drawing.Font("Segoe Script", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_cafe.ForeColor = System.Drawing.Color.Azure;
            this.btn_cafe.Location = new System.Drawing.Point(3, 3);
            this.btn_cafe.Name = "btn_cafe";
            this.btn_cafe.Size = new System.Drawing.Size(272, 166);
            this.btn_cafe.TabIndex = 0;
            this.btn_cafe.Text = "Café-0,25€";
            this.btn_cafe.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btn_cafe.UseVisualStyleBackColor = true;
            this.btn_cafe.Click += new System.EventHandler(this.btn_cafe_Click);
            // 
            // btn_cappuccino
            // 
            this.btn_cappuccino.BackgroundImage = global::Coffe_Machine_Project.Properties.Resources.Capuccino_jpg;
            this.btn_cappuccino.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_cappuccino.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_cappuccino.FlatAppearance.BorderSize = 2;
            this.btn_cappuccino.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_cappuccino.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cappuccino.Font = new System.Drawing.Font("Segoe Script", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_cappuccino.ForeColor = System.Drawing.Color.Black;
            this.btn_cappuccino.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_cappuccino.Location = new System.Drawing.Point(281, 3);
            this.btn_cappuccino.Name = "btn_cappuccino";
            this.btn_cappuccino.Size = new System.Drawing.Size(273, 166);
            this.btn_cappuccino.TabIndex = 1;
            this.btn_cappuccino.Text = "Cappuccino-0,30€";
            this.btn_cappuccino.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_cappuccino.UseVisualStyleBackColor = true;
            this.btn_cappuccino.Click += new System.EventHandler(this.btn_cappuccino_Click);
            // 
            // btn_chocolate
            // 
            this.btn_chocolate.BackgroundImage = global::Coffe_Machine_Project.Properties.Resources.images__1_;
            this.btn_chocolate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_chocolate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_chocolate.FlatAppearance.BorderSize = 2;
            this.btn_chocolate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_chocolate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_chocolate.Font = new System.Drawing.Font("Segoe Print", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_chocolate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_chocolate.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_chocolate.Location = new System.Drawing.Point(3, 175);
            this.btn_chocolate.Name = "btn_chocolate";
            this.btn_chocolate.Size = new System.Drawing.Size(272, 166);
            this.btn_chocolate.TabIndex = 2;
            this.btn_chocolate.Text = "Chocolate-0.35€";
            this.btn_chocolate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_chocolate.UseVisualStyleBackColor = true;
            this.btn_chocolate.Click += new System.EventHandler(this.btn_chocolate_Click);
            // 
            // btn_cha
            // 
            this.btn_cha.BackgroundImage = global::Coffe_Machine_Project.Properties.Resources.cover_21;
            this.btn_cha.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_cha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_cha.FlatAppearance.BorderSize = 2;
            this.btn_cha.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_cha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cha.Font = new System.Drawing.Font("Segoe Print", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_cha.ForeColor = System.Drawing.Color.Transparent;
            this.btn_cha.Location = new System.Drawing.Point(281, 175);
            this.btn_cha.Name = "btn_cha";
            this.btn_cha.Size = new System.Drawing.Size(273, 166);
            this.btn_cha.TabIndex = 3;
            this.btn_cha.Text = "Chá-0,20€";
            this.btn_cha.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_cha.UseVisualStyleBackColor = true;
            this.btn_cha.Click += new System.EventHandler(this.btn_cha_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Tan;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Segoe Print", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(4, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(388, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Por Favor Selecione sua Bebida";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbl_saldo1
            // 
            this.lbl_saldo1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_saldo1.BackColor = System.Drawing.Color.Tan;
            this.lbl_saldo1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_saldo1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_saldo1.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_saldo1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_saldo1.Location = new System.Drawing.Point(398, 1);
            this.lbl_saldo1.Name = "lbl_saldo1";
            this.lbl_saldo1.Size = new System.Drawing.Size(151, 39);
            this.lbl_saldo1.TabIndex = 2;
            this.lbl_saldo1.Text = "Saldo";
            this.lbl_saldo1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_terminar
            // 
            this.btn_terminar.BackColor = System.Drawing.Color.Tan;
            this.btn_terminar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_terminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_terminar.Font = new System.Drawing.Font("Segoe Print", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_terminar.Location = new System.Drawing.Point(12, 393);
            this.btn_terminar.Name = "btn_terminar";
            this.btn_terminar.Size = new System.Drawing.Size(543, 44);
            this.btn_terminar.TabIndex = 4;
            this.btn_terminar.Text = "Terminar";
            this.btn_terminar.UseVisualStyleBackColor = false;
            this.btn_terminar.Click += new System.EventHandler(this.btn_terminar_Click);
            // 
            // EscolherBebidas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Coffe_Machine_Project.Properties.Resources.cafe_xicara_scaled_ppcmku4iadarusb5ej8iwccdgkyyx6to11szwg6ufc;
            this.ClientSize = new System.Drawing.Size(561, 444);
            this.Controls.Add(this.btn_terminar);
            this.Controls.Add(this.lbl_saldo1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EscolherBebidas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Escolher Bebidas";
            this.Load += new System.EventHandler(this.EscolherBebidas_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_cafe;
        private Button btn_cappuccino;
        private Button btn_chocolate;
        private Button btn_cha;
        private Label label1;
        private Label lbl_saldo1;
        private Button btn_terminar;
    }
}