namespace Account_holders
{
    partial class Form1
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
            this.SignUpB = new System.Windows.Forms.Button();
            this.FName = new System.Windows.Forms.TextBox();
            this.LName = new System.Windows.Forms.TextBox();
            this.EmailAdd = new System.Windows.Forms.TextBox();
            this.PasswordAdd = new System.Windows.Forms.TextBox();
            this.UsernameAdd = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.RemoveAc = new System.Windows.Forms.Button();
            this.ResetPass = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.ThemeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // SignUpB
            // 
            this.SignUpB.Location = new System.Drawing.Point(110, 349);
            this.SignUpB.Name = "SignUpB";
            this.SignUpB.Size = new System.Drawing.Size(75, 23);
            this.SignUpB.TabIndex = 0;
            this.SignUpB.Text = "Sign Up";
            this.SignUpB.UseVisualStyleBackColor = true;
            this.SignUpB.Click += new System.EventHandler(this.SignUpB_Click);
            // 
            // FName
            // 
            this.FName.Location = new System.Drawing.Point(43, 63);
            this.FName.Name = "FName";
            this.FName.Size = new System.Drawing.Size(201, 20);
            this.FName.TabIndex = 1;
            this.FName.TextChanged += new System.EventHandler(this.FName_TextChanged);
            // 
            // LName
            // 
            this.LName.Location = new System.Drawing.Point(43, 116);
            this.LName.Name = "LName";
            this.LName.Size = new System.Drawing.Size(201, 20);
            this.LName.TabIndex = 2;
            this.LName.TextChanged += new System.EventHandler(this.LName_TextChanged);
            // 
            // EmailAdd
            // 
            this.EmailAdd.Location = new System.Drawing.Point(43, 172);
            this.EmailAdd.Name = "EmailAdd";
            this.EmailAdd.Size = new System.Drawing.Size(201, 20);
            this.EmailAdd.TabIndex = 3;
            this.EmailAdd.TextChanged += new System.EventHandler(this.EmailAdd_TextChanged);
            // 
            // PasswordAdd
            // 
            this.PasswordAdd.Location = new System.Drawing.Point(43, 284);
            this.PasswordAdd.Name = "PasswordAdd";
            this.PasswordAdd.Size = new System.Drawing.Size(201, 20);
            this.PasswordAdd.TabIndex = 5;
            this.PasswordAdd.TextChanged += new System.EventHandler(this.PasswordAdd_TextChanged);
            // 
            // UsernameAdd
            // 
            this.UsernameAdd.Location = new System.Drawing.Point(44, 231);
            this.UsernameAdd.Name = "UsernameAdd";
            this.UsernameAdd.Size = new System.Drawing.Size(201, 20);
            this.UsernameAdd.TabIndex = 4;
            this.UsernameAdd.TextChanged += new System.EventHandler(this.UsernameAdd_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "First Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Last Name";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(51, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Email";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Username";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(51, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Password";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(293, 47);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(486, 288);
            this.dataGridView1.TabIndex = 11;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // RemoveAc
            // 
            this.RemoveAc.Location = new System.Drawing.Point(293, 348);
            this.RemoveAc.Name = "RemoveAc";
            this.RemoveAc.Size = new System.Drawing.Size(75, 23);
            this.RemoveAc.TabIndex = 12;
            this.RemoveAc.Text = "Remove Account";
            this.RemoveAc.UseVisualStyleBackColor = true;
            this.RemoveAc.Click += new System.EventHandler(this.RemoveAc_Click);
            // 
            // ResetPass
            // 
            this.ResetPass.Location = new System.Drawing.Point(394, 348);
            this.ResetPass.Name = "ResetPass";
            this.ResetPass.Size = new System.Drawing.Size(126, 23);
            this.ResetPass.TabIndex = 13;
            this.ResetPass.Text = "Reset Password";
            this.ResetPass.UseVisualStyleBackColor = true;
            this.ResetPass.Click += new System.EventHandler(this.ResetPass_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(43, 317);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(66, 17);
            this.checkBox1.TabIndex = 14;
            this.checkBox1.Text = "Premium";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // ThemeButton
            // 
            this.ThemeButton.Location = new System.Drawing.Point(653, 348);
            this.ThemeButton.Name = "ThemeButton";
            this.ThemeButton.Size = new System.Drawing.Size(126, 23);
            this.ThemeButton.TabIndex = 15;
            this.ThemeButton.Text = "Play Theme Song";
            this.ThemeButton.UseVisualStyleBackColor = true;
            this.ThemeButton.Click += new System.EventHandler(this.ThemeButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ThemeButton);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.ResetPass);
            this.Controls.Add(this.RemoveAc);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.UsernameAdd);
            this.Controls.Add(this.PasswordAdd);
            this.Controls.Add(this.EmailAdd);
            this.Controls.Add(this.LName);
            this.Controls.Add(this.FName);
            this.Controls.Add(this.SignUpB);
            this.Name = "Form1";
            this.Text = "Account Manager";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button SignUpB;
        private System.Windows.Forms.TextBox FName;
        private System.Windows.Forms.TextBox LName;
        private System.Windows.Forms.TextBox EmailAdd;
        private System.Windows.Forms.TextBox PasswordAdd;
        private System.Windows.Forms.TextBox UsernameAdd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button RemoveAc;
        private System.Windows.Forms.Button ResetPass;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button ThemeButton;
    }
}

