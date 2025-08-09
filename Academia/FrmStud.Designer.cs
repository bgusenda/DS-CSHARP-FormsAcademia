namespace Academia
{
    partial class FrmStud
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblShowLast = new System.Windows.Forms.Label();
            this.btnGoBack = new System.Windows.Forms.Button();
            this.btnSend = new System.Windows.Forms.Button();
            this.lblRes = new System.Windows.Forms.Label();
            this.cbFee = new System.Windows.Forms.ComboBox();
            this.txtNum = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblFee = new System.Windows.Forms.Label();
            this.lblNum = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblTraDay = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.clTraDay = new System.Windows.Forms.CheckedListBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(101)))), ((int)(((byte)(139)))));
            this.groupBox1.Controls.Add(this.clTraDay);
            this.groupBox1.Controls.Add(this.lblShowLast);
            this.groupBox1.Controls.Add(this.btnGoBack);
            this.groupBox1.Controls.Add(this.btnSend);
            this.groupBox1.Controls.Add(this.lblRes);
            this.groupBox1.Controls.Add(this.cbFee);
            this.groupBox1.Controls.Add(this.txtNum);
            this.groupBox1.Controls.Add(this.txtEmail);
            this.groupBox1.Controls.Add(this.txtAge);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.lblFee);
            this.groupBox1.Controls.Add(this.lblNum);
            this.groupBox1.Controls.Add(this.lblEmail);
            this.groupBox1.Controls.Add(this.lblAge);
            this.groupBox1.Controls.Add(this.lblTraDay);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Location = new System.Drawing.Point(9, 11);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(574, 305);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Matricula de aluno";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // lblShowLast
            // 
            this.lblShowLast.AutoSize = true;
            this.lblShowLast.BackColor = System.Drawing.Color.Transparent;
            this.lblShowLast.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowLast.ForeColor = System.Drawing.SystemColors.Info;
            this.lblShowLast.Location = new System.Drawing.Point(268, 64);
            this.lblShowLast.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblShowLast.Name = "lblShowLast";
            this.lblShowLast.Size = new System.Drawing.Size(265, 119);
            this.lblShowLast.TabIndex = 21;
            this.lblShowLast.Text = "ID:                                                            \r\nNome:           " +
    "                   \r\nIdade:\r\nEmail:\r\nTelefone:\r\nDias de Treino:\r\nPlano:";
            this.lblShowLast.Click += new System.EventHandler(this.Label1_Click);
            // 
            // btnGoBack
            // 
            this.btnGoBack.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnGoBack.Location = new System.Drawing.Point(118, 262);
            this.btnGoBack.Margin = new System.Windows.Forms.Padding(2);
            this.btnGoBack.Name = "btnGoBack";
            this.btnGoBack.Size = new System.Drawing.Size(90, 27);
            this.btnGoBack.TabIndex = 20;
            this.btnGoBack.Text = "Voltar";
            this.btnGoBack.UseVisualStyleBackColor = true;
            this.btnGoBack.Click += new System.EventHandler(this.btnGoBack_Click);
            // 
            // btnSend
            // 
            this.btnSend.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSend.Location = new System.Drawing.Point(20, 262);
            this.btnSend.Margin = new System.Windows.Forms.Padding(2);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(90, 27);
            this.btnSend.TabIndex = 19;
            this.btnSend.Text = "Enviar";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.BtnSend_Click);
            // 
            // lblRes
            // 
            this.lblRes.AutoSize = true;
            this.lblRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRes.Location = new System.Drawing.Point(267, 28);
            this.lblRes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(187, 20);
            this.lblRes.TabIndex = 18;
            this.lblRes.Text = "Último aluno matrículado:";
            // 
            // cbFee
            // 
            this.cbFee.FormattingEnabled = true;
            this.cbFee.Items.AddRange(new object[] {
            "Mensal - R$70,00",
            "Trimestral - R$165,00",
            "Anual - R$600,00",
            "15 dias - R$45,00",
            "Família - R$60,00"});
            this.cbFee.Location = new System.Drawing.Point(80, 222);
            this.cbFee.Margin = new System.Windows.Forms.Padding(2);
            this.cbFee.Name = "cbFee";
            this.cbFee.Size = new System.Drawing.Size(110, 21);
            this.cbFee.TabIndex = 14;
            this.cbFee.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtNum
            // 
            this.txtNum.Location = new System.Drawing.Point(80, 160);
            this.txtNum.Margin = new System.Windows.Forms.Padding(2);
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(110, 20);
            this.txtNum.TabIndex = 12;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(80, 126);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(110, 20);
            this.txtEmail.TabIndex = 11;
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(80, 93);
            this.txtAge.Margin = new System.Windows.Forms.Padding(2);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(110, 20);
            this.txtAge.TabIndex = 10;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(80, 60);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(110, 20);
            this.txtName.TabIndex = 9;
            // 
            // lblFee
            // 
            this.lblFee.AutoSize = true;
            this.lblFee.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFee.Location = new System.Drawing.Point(4, 223);
            this.lblFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFee.Name = "lblFee";
            this.lblFee.Size = new System.Drawing.Size(53, 20);
            this.lblFee.TabIndex = 7;
            this.lblFee.Text = "Plano:";
            // 
            // lblNum
            // 
            this.lblNum.AutoSize = true;
            this.lblNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNum.Location = new System.Drawing.Point(4, 157);
            this.lblNum.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNum.Name = "lblNum";
            this.lblNum.Size = new System.Drawing.Size(75, 20);
            this.lblNum.TabIndex = 6;
            this.lblNum.Text = "Telefone:";
            this.lblNum.Click += new System.EventHandler(this.lblNum_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(4, 123);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(52, 20);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email:";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAge.Location = new System.Drawing.Point(4, 90);
            this.lblAge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(54, 20);
            this.lblAge.TabIndex = 4;
            this.lblAge.Text = "Idade:";
            // 
            // lblTraDay
            // 
            this.lblTraDay.AutoSize = true;
            this.lblTraDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTraDay.Location = new System.Drawing.Point(4, 189);
            this.lblTraDay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTraDay.Name = "lblTraDay";
            this.lblTraDay.Size = new System.Drawing.Size(115, 20);
            this.lblTraDay.TabIndex = 3;
            this.lblTraDay.Text = "Dias de Treino:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(4, 57);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(55, 20);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Nome:";
            // 
            // clTraDay
            // 
            this.clTraDay.AllowDrop = true;
            this.clTraDay.CheckOnClick = true;
            this.clTraDay.FormattingEnabled = true;
            this.clTraDay.IntegralHeight = false;
            this.clTraDay.Items.AddRange(new object[] {
            "segunda-feira",
            "terça-feira",
            "quarta-feira",
            "quinta-feira",
            "sexta-feira",
            "sábado",
            "domingo"});
            this.clTraDay.Location = new System.Drawing.Point(118, 185);
            this.clTraDay.Name = "clTraDay";
            this.clTraDay.Size = new System.Drawing.Size(120, 34);
            this.clTraDay.TabIndex = 22;
            this.clTraDay.TabStop = false;
            this.clTraDay.UseTabStops = false;
            this.clTraDay.SelectedIndexChanged += new System.EventHandler(this.checkedListBox1_SelectedIndexChanged);
            // 
            // FrmStud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.ClientSize = new System.Drawing.Size(600, 332);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmStud";
            this.Text = "Matricula";
            this.Load += new System.EventHandler(this.FrmStud_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblTraDay;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.Label lblNum;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtNum;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cbFee;
        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.Button btnGoBack;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblName;
        public System.Windows.Forms.Label lblShowLast;
        private System.Windows.Forms.CheckedListBox clTraDay;
    }
}