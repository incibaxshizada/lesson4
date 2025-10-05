namespace Lesson4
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
            groupBox1 = new GroupBox();
            label5 = new Label();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            maskedTextBox2 = new MaskedTextBox();
            maskedTextBox1 = new MaskedTextBox();
            comboBox2 = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            groupBox2 = new GroupBox();
            button1 = new Button();
            label9 = new Label();
            maskedTextBox3 = new MaskedTextBox();
            label8 = new Label();
            textBox4 = new TextBox();
            label7 = new Label();
            textBox3 = new TextBox();
            label6 = new Label();
            textBox2 = new TextBox();
            listBox1 = new ListBox();
            button2 = new Button();
            button3 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaption;
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(maskedTextBox2);
            groupBox1.Controls.Add(maskedTextBox1);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Location = new Point(33, 58);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(619, 524);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Marşurut";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(166, 374);
            label5.Name = "label5";
            label5.Size = new Size(46, 32);
            label5.TabIndex = 9;
            label5.Text = "Yer";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(238, 371);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(303, 39);
            textBox1.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(153, 310);
            label4.Name = "label4";
            label4.Size = new Size(59, 32);
            label4.TabIndex = 7;
            label4.Text = "Saat";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(151, 241);
            label3.Name = "label3";
            label3.Size = new Size(61, 32);
            label3.TabIndex = 6;
            label3.Text = "Tarix";
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.Location = new Point(239, 303);
            maskedTextBox2.Mask = "90:00";
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new Size(302, 39);
            maskedTextBox2.TabIndex = 5;
            maskedTextBox2.ValidatingType = typeof(DateTime);
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(239, 234);
            maskedTextBox1.Mask = "00/00/0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(302, 39);
            maskedTextBox1.TabIndex = 4;
            maskedTextBox1.ValidatingType = typeof(DateTime);
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Almaniya", "İtaliya", "Fransa", "Bakı", "Dubay" });
            comboBox2.Location = new Point(238, 166);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(302, 40);
            comboBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(125, 166);
            label2.Name = "label2";
            label2.Size = new Size(87, 32);
            label2.TabIndex = 2;
            label2.Text = "Haraya";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(109, 98);
            label1.Name = "label1";
            label1.Size = new Size(103, 32);
            label1.TabIndex = 1;
            label1.Text = "Haradan";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Almaniya", "İtaliya", "Fransa", "Bakı", "Dubay" });
            comboBox1.Location = new Point(238, 95);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(302, 40);
            comboBox1.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ActiveCaption;
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(maskedTextBox3);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Location = new Point(775, 58);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(619, 524);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sərnişin məlumatları";
            // 
            // button1
            // 
            button1.Location = new Point(115, 428);
            button1.Name = "button1";
            button1.Size = new Size(415, 56);
            button1.TabIndex = 17;
            button1.Text = "Bilet al";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(151, 310);
            label9.Name = "label9";
            label9.Size = new Size(93, 32);
            label9.TabIndex = 16;
            label9.Text = "Telefon";
            // 
            // maskedTextBox3
            // 
            maskedTextBox3.Location = new Point(275, 303);
            maskedTextBox3.Mask = "(999) 000-0000";
            maskedTextBox3.Name = "maskedTextBox3";
            maskedTextBox3.Size = new Size(302, 39);
            maskedTextBox3.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(173, 241);
            label8.Name = "label8";
            label8.Size = new Size(71, 32);
            label8.TabIndex = 14;
            label8.Text = "Email";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(275, 234);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(303, 39);
            textBox4.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(76, 173);
            label7.Name = "label7";
            label7.Size = new Size(164, 32);
            label7.TabIndex = 12;
            label7.Text = "ŞV.seriya nom";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(275, 166);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(303, 39);
            textBox3.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(100, 98);
            label6.Name = "label6";
            label6.Size = new Size(144, 32);
            label6.TabIndex = 10;
            label6.Text = "Ad və soyad";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(275, 98);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(303, 39);
            textBox2.TabIndex = 9;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(33, 616);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(1114, 132);
            listBox1.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(33, 799);
            button2.Name = "button2";
            button2.Size = new Size(386, 56);
            button2.TabIndex = 18;
            button2.Text = "Siyahını təmizlə";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(761, 799);
            button3.Name = "button3";
            button3.Size = new Size(386, 56);
            button3.TabIndex = 19;
            button3.Text = "Proqramdan çıx";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1494, 980);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(listBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label2;
        private Label label1;
        private ComboBox comboBox1;
        private Label label5;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private MaskedTextBox maskedTextBox2;
        private MaskedTextBox maskedTextBox1;
        private ComboBox comboBox2;
        private MaskedTextBox maskedTextBox3;
        private Label label8;
        private TextBox textBox4;
        private Label label7;
        private TextBox textBox3;
        private Label label6;
        private TextBox textBox2;
        private Button button1;
        private Label label9;
        private ListBox listBox1;
        private Button button2;
        private Button button3;
    }
}
