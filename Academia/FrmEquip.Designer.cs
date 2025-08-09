namespace Academia
{
    partial class FrmEquip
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
            this.gbEquip = new System.Windows.Forms.GroupBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.lblRes = new System.Windows.Forms.Label();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lblLoad = new System.Windows.Forms.Label();
            this.txtQuant = new System.Windows.Forms.TextBox();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.cbFunc = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblQuant = new System.Windows.Forms.Label();
            this.lblWeight = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblFunc = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblShowLast = new System.Windows.Forms.Label();
            this.txtMinLoad = new System.Windows.Forms.TextBox();
            this.txtMaxLoad = new System.Windows.Forms.TextBox();
            this.lblLoad1 = new System.Windows.Forms.Label();
            this.btnGoBack = new System.Windows.Forms.Button();
            this.gbEquip.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbEquip
            // 
            this.gbEquip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(101)))), ((int)(((byte)(139)))));
            this.gbEquip.Controls.Add(this.btnGoBack);
            this.gbEquip.Controls.Add(this.lblLoad1);
            this.gbEquip.Controls.Add(this.txtMaxLoad);
            this.gbEquip.Controls.Add(this.txtMinLoad);
            this.gbEquip.Controls.Add(this.lblShowLast);
            this.gbEquip.Controls.Add(this.btnSend);
            this.gbEquip.Controls.Add(this.lblRes);
            this.gbEquip.Controls.Add(this.rbLarge);
            this.gbEquip.Controls.Add(this.rbMedium);
            this.gbEquip.Controls.Add(this.rbSmall);
            this.gbEquip.Controls.Add(this.listBox1);
            this.gbEquip.Controls.Add(this.lblLoad);
            this.gbEquip.Controls.Add(this.txtQuant);
            this.gbEquip.Controls.Add(this.txtWeight);
            this.gbEquip.Controls.Add(this.cbFunc);
            this.gbEquip.Controls.Add(this.txtName);
            this.gbEquip.Controls.Add(this.lblQuant);
            this.gbEquip.Controls.Add(this.lblWeight);
            this.gbEquip.Controls.Add(this.lblSize);
            this.gbEquip.Controls.Add(this.lblFunc);
            this.gbEquip.Controls.Add(this.lblName);
            this.gbEquip.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbEquip.Location = new System.Drawing.Point(9, 14);
            this.gbEquip.Margin = new System.Windows.Forms.Padding(2);
            this.gbEquip.Name = "gbEquip";
            this.gbEquip.Padding = new System.Windows.Forms.Padding(2);
            this.gbEquip.Size = new System.Drawing.Size(574, 284);
            this.gbEquip.TabIndex = 0;
            this.gbEquip.TabStop = false;
            this.gbEquip.Text = "Registro de equipamento";
            this.gbEquip.Enter += new System.EventHandler(this.gbEquip_Enter);
            // 
            // btnSend
            // 
            this.btnSend.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSend.Location = new System.Drawing.Point(20, 246);
            this.btnSend.Margin = new System.Windows.Forms.Padding(2);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(90, 27);
            this.btnSend.TabIndex = 17;
            this.btnSend.Text = "Enviar";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // lblRes
            // 
            this.lblRes.AutoSize = true;
            this.lblRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRes.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRes.Location = new System.Drawing.Point(267, 21);
            this.lblRes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(239, 20);
            this.lblRes.TabIndex = 16;
            this.lblRes.Text = "Último Equipamento Registrado:";
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Location = new System.Drawing.Point(179, 97);
            this.rbLarge.Margin = new System.Windows.Forms.Padding(2);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(33, 17);
            this.rbLarge.TabIndex = 14;
            this.rbLarge.TabStop = true;
            this.rbLarge.Text = "G";
            this.rbLarge.UseVisualStyleBackColor = true;
            // 
            // rbMedium
            // 
            this.rbMedium.AutoSize = true;
            this.rbMedium.Location = new System.Drawing.Point(137, 97);
            this.rbMedium.Margin = new System.Windows.Forms.Padding(2);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(34, 17);
            this.rbMedium.TabIndex = 13;
            this.rbMedium.TabStop = true;
            this.rbMedium.Text = "M";
            this.rbMedium.UseVisualStyleBackColor = true;
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.CheckAlign = System.Drawing.ContentAlignment.TopLeft;
            this.rbSmall.Cursor = System.Windows.Forms.Cursors.Default;
            this.rbSmall.Location = new System.Drawing.Point(98, 97);
            this.rbSmall.Margin = new System.Windows.Forms.Padding(2);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(32, 17);
            this.rbSmall.TabIndex = 12;
            this.rbSmall.TabStop = true;
            this.rbSmall.Text = "P";
            this.rbSmall.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(110, 204);
            this.listBox1.Margin = new System.Windows.Forms.Padding(2);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(1, 4);
            this.listBox1.TabIndex = 10;
            // 
            // lblLoad
            // 
            this.lblLoad.AutoSize = true;
            this.lblLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoad.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblLoad.Location = new System.Drawing.Point(4, 197);
            this.lblLoad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLoad.Name = "lblLoad";
            this.lblLoad.Size = new System.Drawing.Size(56, 20);
            this.lblLoad.TabIndex = 9;
            this.lblLoad.Text = "Carga:";
            // 
            // txtQuant
            // 
            this.txtQuant.Location = new System.Drawing.Point(98, 165);
            this.txtQuant.Margin = new System.Windows.Forms.Padding(2);
            this.txtQuant.Name = "txtQuant";
            this.txtQuant.Size = new System.Drawing.Size(110, 20);
            this.txtQuant.TabIndex = 8;
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(98, 132);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(2);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(110, 20);
            this.txtWeight.TabIndex = 7;
            // 
            // cbFunc
            // 
            this.cbFunc.FormattingEnabled = true;
            this.cbFunc.Items.AddRange(new object[] {
            "Abdômen",
            "Core",
            "Costas",
            "Glúteos",
            "Isquiotibiais",
            "Membros inferiores",
            "Membros superiores",
            "Panturrilhas ",
            "Peito",
            "Quadríceps"});
            this.cbFunc.Location = new System.Drawing.Point(98, 60);
            this.cbFunc.Margin = new System.Windows.Forms.Padding(2);
            this.cbFunc.Name = "cbFunc";
            this.cbFunc.Size = new System.Drawing.Size(110, 21);
            this.cbFunc.TabIndex = 6;
            this.cbFunc.SelectedIndexChanged += new System.EventHandler(this.cbFuncEquip_SelectedIndexChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(98, 24);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(110, 20);
            this.txtName.TabIndex = 5;
            // 
            // lblQuant
            // 
            this.lblQuant.AutoSize = true;
            this.lblQuant.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuant.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQuant.Location = new System.Drawing.Point(4, 162);
            this.lblQuant.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQuant.Name = "lblQuant";
            this.lblQuant.Size = new System.Drawing.Size(96, 20);
            this.lblQuant.TabIndex = 4;
            this.lblQuant.Text = "Quantidade:";
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWeight.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblWeight.Location = new System.Drawing.Point(4, 128);
            this.lblWeight.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(49, 20);
            this.lblWeight.TabIndex = 3;
            this.lblWeight.Text = "Peso:";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSize.Location = new System.Drawing.Point(4, 93);
            this.lblSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(80, 20);
            this.lblSize.TabIndex = 2;
            this.lblSize.Text = "Tamanho:";
            // 
            // lblFunc
            // 
            this.lblFunc.AutoSize = true;
            this.lblFunc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFunc.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblFunc.Location = new System.Drawing.Point(4, 57);
            this.lblFunc.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFunc.Name = "lblFunc";
            this.lblFunc.Size = new System.Drawing.Size(67, 20);
            this.lblFunc.TabIndex = 1;
            this.lblFunc.Text = "Função:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblName.Location = new System.Drawing.Point(4, 24);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(55, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Nome:";
            // 
            // lblShowLast
            // 
            this.lblShowLast.AutoSize = true;
            this.lblShowLast.BackColor = System.Drawing.Color.Transparent;
            this.lblShowLast.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowLast.ForeColor = System.Drawing.SystemColors.Info;
            this.lblShowLast.Location = new System.Drawing.Point(268, 66);
            this.lblShowLast.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblShowLast.Name = "lblShowLast";
            this.lblShowLast.Size = new System.Drawing.Size(169, 102);
            this.lblShowLast.TabIndex = 22;
            this.lblShowLast.Text = "Nome:                              \r\nFunção:\r\nTamanho:\r\nPeso:\r\nQuantidade:\r\nCarga" +
    ":";
            // 
            // txtMinLoad
            // 
            this.txtMinLoad.Location = new System.Drawing.Point(98, 197);
            this.txtMinLoad.Margin = new System.Windows.Forms.Padding(2);
            this.txtMinLoad.Name = "txtMinLoad";
            this.txtMinLoad.Size = new System.Drawing.Size(55, 20);
            this.txtMinLoad.TabIndex = 23;
            // 
            // txtMaxLoad
            // 
            this.txtMaxLoad.Location = new System.Drawing.Point(153, 197);
            this.txtMaxLoad.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaxLoad.Name = "txtMaxLoad";
            this.txtMaxLoad.Size = new System.Drawing.Size(55, 20);
            this.txtMaxLoad.TabIndex = 24;
            this.txtMaxLoad.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // lblLoad1
            // 
            this.lblLoad1.AutoSize = true;
            this.lblLoad1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoad1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblLoad1.Location = new System.Drawing.Point(113, 216);
            this.lblLoad1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLoad1.Name = "lblLoad1";
            this.lblLoad1.Size = new System.Drawing.Size(86, 16);
            this.lblLoad1.TabIndex = 25;
            this.lblLoad1.Text = "min           max";
            // 
            // btnGoBack
            // 
            this.btnGoBack.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnGoBack.Location = new System.Drawing.Point(118, 246);
            this.btnGoBack.Margin = new System.Windows.Forms.Padding(2);
            this.btnGoBack.Name = "btnGoBack";
            this.btnGoBack.Size = new System.Drawing.Size(90, 27);
            this.btnGoBack.TabIndex = 26;
            this.btnGoBack.Text = "Voltar";
            this.btnGoBack.UseVisualStyleBackColor = true;
            this.btnGoBack.Click += new System.EventHandler(this.btnGoBack_Click_1);
            // 
            // FrmEquip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.ClientSize = new System.Drawing.Size(600, 311);
            this.Controls.Add(this.gbEquip);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmEquip";
            this.Text = "Equipamento";
            this.Load += new System.EventHandler(this.FrmEquip_Load);
            this.gbEquip.ResumeLayout(false);
            this.gbEquip.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbEquip;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblQuant;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblFunc;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lblLoad;
        private System.Windows.Forms.TextBox txtQuant;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.ComboBox cbFunc;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbSmall;
        public System.Windows.Forms.Label lblShowLast;
        private System.Windows.Forms.TextBox txtMaxLoad;
        private System.Windows.Forms.TextBox txtMinLoad;
        private System.Windows.Forms.Label lblLoad1;
        private System.Windows.Forms.Button btnGoBack;
    }
}