namespace ZanzibaRRA
{
    partial class autoriz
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
            Button buttonREG;
            panel1 = new Panel();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            PassBox = new TextBox();
            LoginBox = new TextBox();
            label1 = new Label();
            buttonREG = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonREG
            // 
            buttonREG.BackColor = Color.MediumSlateBlue;
            buttonREG.Cursor = Cursors.Hand;
            buttonREG.FlatStyle = FlatStyle.Popup;
            buttonREG.Font = new Font("Palatino Linotype", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonREG.ForeColor = Color.Cornsilk;
            buttonREG.Location = new Point(143, 447);
            buttonREG.Name = "buttonREG";
            buttonREG.Size = new Size(200, 76);
            buttonREG.TabIndex = 7;
            buttonREG.Text = "ВОЙТИ";
            buttonREG.UseVisualStyleBackColor = false;
            buttonREG.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.PaleGreen;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(PassBox);
            panel1.Controls.Add(LoginBox);
            panel1.Controls.Add(buttonREG);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(505, 610);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Arial", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label4.Location = new Point(166, 567);
            label4.Name = "label4";
            label4.Size = new Size(151, 17);
            label4.TabIndex = 1;
            label4.Text = "Ещё нет аккаунта?";
            label4.Click += label4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.cute_zebra_badge_element_vector;
            pictureBox1.Location = new Point(165, 112);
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
            label3.Location = new Point(29, 334);
            label3.Name = "label3";
            label3.Size = new Size(150, 58);
            label3.TabIndex = 6;
            label3.Text = "Пароль";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Heading", 24F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.Green;
            label2.Location = new Point(29, 247);
            label2.Name = "label2";
            label2.Size = new Size(130, 58);
            label2.TabIndex = 5;
            label2.Text = "Логин";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // PassBox
            // 
            PassBox.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            PassBox.Location = new Point(197, 350);
            PassBox.Name = "PassBox";
            PassBox.Size = new Size(275, 42);
            PassBox.TabIndex = 4;
            // 
            // LoginBox
            // 
            LoginBox.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LoginBox.Location = new Point(197, 263);
            LoginBox.Name = "LoginBox";
            LoginBox.Size = new Size(275, 42);
            LoginBox.TabIndex = 3;
            LoginBox.TextChanged += LoginBox_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Sitka Banner", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.RoyalBlue;
            label1.Location = new Point(58, 20);
            label1.Name = "label1";
            label1.Size = new Size(377, 89);
            label1.TabIndex = 1;
            label1.Text = "Авторизация";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // autoriz
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(503, 606);
            Controls.Add(panel1);
            Name = "autoriz";
            Text = "Авторизация";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button buttonREG;
        private TextBox PassBox;
        private TextBox LoginBox;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
        private Label label4;
    }
}
