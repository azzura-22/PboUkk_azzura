namespace PboUkk_azzura
{
    partial class HomePage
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
            welcome = new Label();
            dataGridView1 = new DataGridView();
            textBox1 = new TextBox();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button2 = new Button();
            ubah = new Button();
            button4 = new Button();
            button5 = new Button();
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            cari = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // welcome
            // 
            welcome.AutoSize = true;
            welcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            welcome.Location = new Point(363, 9);
            welcome.Name = "welcome";
            welcome.Size = new Size(94, 21);
            welcome.TabIndex = 0;
            welcome.Text = "HomePage";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(98, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(422, 150);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(98, 312);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(621, 23);
            textBox1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(98, 386);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "tambah";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(526, 49);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(193, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // textBox4
            // 
            textBox4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox4.Location = new Point(98, 231);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(621, 23);
            textBox4.TabIndex = 7;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(98, 341);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(621, 23);
            textBox5.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1, 234);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 9;
            label2.Text = "nama_produk";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 265);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 10;
            label3.Text = "harga";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 294);
            label4.Name = "label4";
            label4.Size = new Size(29, 15);
            label4.TabIndex = 11;
            label4.Text = "stok";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 320);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 12;
            label5.Text = "deskripsi";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1, 349);
            label6.Name = "label6";
            label6.Size = new Size(91, 15);
            label6.TabIndex = 13;
            label6.Text = "gambar_produk";
            // 
            // button2
            // 
            button2.Location = new Point(507, 386);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 14;
            button2.Text = "hapus";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // ubah
            // 
            ubah.Location = new Point(363, 386);
            ubah.Name = "ubah";
            ubah.Size = new Size(75, 23);
            ubah.TabIndex = 15;
            ubah.Text = "ubah";
            ubah.UseVisualStyleBackColor = true;
            ubah.Click += ubah_Click;
            // 
            // button4
            // 
            button4.Location = new Point(644, 386);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 16;
            button4.Text = "logout";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(207, 386);
            button5.Name = "button5";
            button5.Size = new Size(125, 23);
            button5.TabIndex = 17;
            button5.Text = "tambah gambar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(98, 260);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(621, 23);
            numericUpDown1.TabIndex = 18;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(98, 286);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(621, 23);
            numericUpDown2.TabIndex = 19;
            // 
            // cari
            // 
            cari.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cari.Location = new Point(98, 415);
            cari.Name = "cari";
            cari.Size = new Size(621, 23);
            cari.TabIndex = 20;
            cari.TextChanged += cari_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1, 415);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 21;
            label1.Text = "cari produk";
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(cari);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(ubah);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(dataGridView1);
            Controls.Add(welcome);
            Name = "HomePage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HomePage";
            Load += HomePage_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label welcome;
        private DataGridView dataGridView1;
        private TextBox textBox1;
        private Button button1;
        private PictureBox pictureBox1;
        private TextBox textBox4;
        private TextBox textBox5;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button2;
        private Button ubah;
        private Button button4;
        private Button button5;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown2;
        private TextBox cari;
        private Label label1;
    }
}