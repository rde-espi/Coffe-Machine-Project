namespace Coffe_Machine_Project
{
    partial class btn_projeto_maquinaCafe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(btn_projeto_maquinaCafe));
            this.btn_coffeMachine = new System.Windows.Forms.Button();
            this.btn_gestaoTurma = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_coffeMachine
            // 
            this.btn_coffeMachine.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btn_coffeMachine.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_coffeMachine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_coffeMachine.Font = new System.Drawing.Font("Segoe Script", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_coffeMachine.ForeColor = System.Drawing.Color.Black;
            this.btn_coffeMachine.Location = new System.Drawing.Point(26, 22);
            this.btn_coffeMachine.Name = "btn_coffeMachine";
            this.btn_coffeMachine.Size = new System.Drawing.Size(296, 91);
            this.btn_coffeMachine.TabIndex = 0;
            this.btn_coffeMachine.Text = "Projeto - Coffe Machine";
            this.btn_coffeMachine.UseVisualStyleBackColor = false;
            this.btn_coffeMachine.Click += new System.EventHandler(this.btn_coffeMachine_Click);
            // 
            // btn_gestaoTurma
            // 
            this.btn_gestaoTurma.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btn_gestaoTurma.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_gestaoTurma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_gestaoTurma.Font = new System.Drawing.Font("Segoe Script", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_gestaoTurma.ForeColor = System.Drawing.Color.Black;
            this.btn_gestaoTurma.Location = new System.Drawing.Point(26, 129);
            this.btn_gestaoTurma.Name = "btn_gestaoTurma";
            this.btn_gestaoTurma.Size = new System.Drawing.Size(296, 91);
            this.btn_gestaoTurma.TabIndex = 1;
            this.btn_gestaoTurma.Text = "Projeto - Gestão de Turma";
            this.btn_gestaoTurma.UseVisualStyleBackColor = false;
            this.btn_gestaoTurma.Click += new System.EventHandler(this.btn_gestaoTurma_Click);
            // 
            // btn_projeto_maquinaCafe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateGray;
            this.ClientSize = new System.Drawing.Size(349, 250);
            this.Controls.Add(this.btn_gestaoTurma);
            this.Controls.Add(this.btn_coffeMachine);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "btn_projeto_maquinaCafe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício de Avaliação";
            this.ResumeLayout(false);

        }

        #endregion

        private Button btn_coffeMachine;
        private Button btn_gestaoTurma;
    }
}