namespace ZanzibaRRA
{
    partial class Form2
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
            panel1 = new Panel();
            label5 = new Label();
            label6 = new Label();
            pass_reg = new TextBox();
            surname = new TextBox();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            login_reg = new TextBox();
            name = new TextBox();
            REG = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PaleGreen;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(pass_reg);
            panel1.Controls.Add(surname);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(login_reg);
            panel1.Controls.Add(name);
            panel1.Controls.Add(REG);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-3, -37);
            panel1.Name = "panel1";
            panel1.Size = new Size(1357, 577);
            panel1.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Sitka Heading", 24F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label5.ForeColor = Color.Green;
            label5.Location = new Point(182, 350);
            label5.Name = "label5";
            label5.Size = new Size(182, 58);
            label5.TabIndex = 10;
            label5.Text = "Фамилия";
            label5.TextAlign = ContentAlignment.TopCenter;
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Sitka Heading", 24F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label6.ForeColor = Color.Green;
            label6.Location = new Point(771, 334);
            label6.Name = "label6";
            label6.Size = new Size(150, 58);
            label6.TabIndex = 9;
            label6.Text = "Пароль";
            label6.TextAlign = ContentAlignment.TopCenter;
            label6.Click += label6_Click;
            // 
            // pass_reg
            // 
            pass_reg.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            pass_reg.Location = new Point(927, 350);
            pass_reg.Name = "pass_reg";
            pass_reg.Size = new Size(275, 42);
            pass_reg.TabIndex = 8;
            // 
            // surname
            // 
            surname.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            surname.Location = new Point(370, 366);
            surname.Name = "surname";
            surname.Size = new Size(275, 42);
            surname.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Arial", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label4.Location = new Point(952, 536);
            label4.Name = "label4";
            label4.Size = new Size(229, 17);
            label4.TabIndex = 1;
            label4.Text = "Уже были зарегистрированны?";
            label4.Click += label4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.cute_zebra_badge_element_vector;
            pictureBox1.Location = new Point(458, 62);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 145);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sitka Heading", 24F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(791, 247);
            label3.Name = "label3";
            label3.Size = new Size(130, 58);
            label3.TabIndex = 6;
            label3.Text = "Логин";
            label3.TextAlign = ContentAlignment.TopCenter;
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Heading", 24F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.Green;
            label2.Location = new Point(263, 247);
            label2.Name = "label2";
            label2.Size = new Size(101, 58);
            label2.TabIndex = 5;
            label2.Text = "Имя";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // login_reg
            // 
            login_reg.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            login_reg.Location = new Point(927, 263);
            login_reg.Name = "login_reg";
            login_reg.Size = new Size(275, 42);
            login_reg.TabIndex = 4;
            // 
            // name
            // 
            name.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            name.Location = new Point(370, 263);
            name.Name = "name";
            name.Size = new Size(275, 42);
            name.TabIndex = 3;
            name.TextChanged += name_TextChanged;
            // 
            // REG
            // 
            REG.BackColor = Color.MediumSlateBlue;
            REG.BackgroundImageLayout = ImageLayout.None;
            REG.Cursor = Cursors.Hand;
            REG.FlatStyle = FlatStyle.Popup;
            REG.Font = new Font("Sitka Banner", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            REG.ForeColor = Color.Honeydew;
            REG.Location = new Point(880, 461);
            REG.Name = "REG";
            REG.Size = new Size(364, 59);
            REG.TabIndex = 2;
            REG.Text = "Зарегистрироваться";
            REG.UseVisualStyleBackColor = true;
            REG.UseWaitCursor = true;
            REG.Click += REG_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Sitka Banner", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.RoyalBlue;
            label1.Location = new Point(73, 81);
            label1.Name = "label1";
            label1.Size = new Size(368, 89);
            label1.TabIndex = 1;
            label1.Text = "Регистрация";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1343, 536);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label5;
        private Label label6;
        private TextBox pass_reg;
        private TextBox surname;
        private Label label4;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label2;
        private TextBox login_reg;
        private TextBox name;
        private Button REG;
        private Label label1;
    }
}