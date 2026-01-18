namespace WindowsFormsApp1
{
    partial class coffee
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(coffee));
            this.lblCSM = new System.Windows.Forms.Label();
            this.lblL = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.bookStoreDBDataSet = new WindowsFormsApp1.BookStoreDBDataSet();
            this.tableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tableTableAdapter = new WindowsFormsApp1.BookStoreDBDataSetTableAdapters.TableTableAdapter();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.btn_chocolate_coffe = new System.Windows.Forms.Button();
            this.btn_mocha = new System.Windows.Forms.Button();
            this.btn_iced_latte = new System.Windows.Forms.Button();
            this.btn_cappuccino = new System.Windows.Forms.Button();
            this.btn_espresso = new System.Windows.Forms.Button();
            this.btn_black_coffee = new System.Windows.Forms.Button();
            this.btn_cafe_mocha = new System.Windows.Forms.Button();
            this.btn_latte = new System.Windows.Forms.Button();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_print = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)(this.bookStoreDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCSM
            // 
            this.lblCSM.AutoSize = true;
            this.lblCSM.Font = new System.Drawing.Font("Elephant", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCSM.Location = new System.Drawing.Point(12, 9);
            this.lblCSM.Name = "lblCSM";
            this.lblCSM.Size = new System.Drawing.Size(200, 27);
            this.lblCSM.TabIndex = 0;
            this.lblCSM.Text = "Cafe Shop Menu";
            // 
            // lblL
            // 
            this.lblL.AutoSize = true;
            this.lblL.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblL.Location = new System.Drawing.Point(52, 172);
            this.lblL.Name = "lblL";
            this.lblL.Size = new System.Drawing.Size(65, 52);
            this.lblL.TabIndex = 32;
            this.lblL.Text = "latte\r\n450/-";
            this.lblL.Click += new System.EventHandler(this.lblL_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(186, 172);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 52);
            this.label1.TabIndex = 33;
            this.label1.Text = "Espresso\r\n400/-";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(314, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 52);
            this.label2.TabIndex = 34;
            this.label2.Text = "Black Coffee\r\n650/-";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(52, 387);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 52);
            this.label3.TabIndex = 35;
            this.label3.Text = "Cappuccino\r\n1200/-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(186, 387);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 52);
            this.label4.TabIndex = 36;
            this.label4.Text = "Iced Latte\r\n730/-";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(314, 387);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 52);
            this.label5.TabIndex = 37;
            this.label5.Text = "Mocha\r\n850/-";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(471, 172);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 52);
            this.label6.TabIndex = 40;
            this.label6.Text = "Cafe Mocha\r\n750/-";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(659, 393);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 26);
            this.label7.TabIndex = 41;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(471, 387);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(182, 52);
            this.label8.TabIndex = 42;
            this.label8.Text = "Chocolate Coffee \n550/-";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(1031, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(23, 23);
            this.label9.TabIndex = 64;
            this.label9.Text = "X";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // bookStoreDBDataSet
            // 
            this.bookStoreDBDataSet.DataSetName = "BookStoreDBDataSet";
            this.bookStoreDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tableBindingSource
            // 
            this.tableBindingSource.DataMember = "Table";
            this.tableBindingSource.DataSource = this.bookStoreDBDataSet;
            // 
            // tableTableAdapter
            // 
            this.tableTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.name,
            this.qty,
            this.price,
            this.total});
            this.dataGridView1.Location = new System.Drawing.Point(609, 51);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(437, 256);
            this.dataGridView1.TabIndex = 80;
            this.dataGridView1.UseWaitCursor = true;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_2);
            this.dataGridView1.CurrentCellDirtyStateChanged += new System.EventHandler(this.dataGridView1_CurrentCellDirtyStateChanged_1);
            // 
            // name
            // 
            this.name.HeaderText = "Name";
            this.name.Name = "name";
            // 
            // qty
            // 
            this.qty.HeaderText = "Qty";
            this.qty.Name = "qty";
            // 
            // price
            // 
            this.price.HeaderText = "Price";
            this.price.Name = "price";
            // 
            // total
            // 
            this.total.HeaderText = "Total";
            this.total.Name = "total";
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.AutoSize = true;
            this.lblGrandTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrandTotal.Location = new System.Drawing.Point(697, 340);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(97, 31);
            this.lblGrandTotal.TabIndex = 81;
            this.lblGrandTotal.Text = "Total :";
            this.lblGrandTotal.Click += new System.EventHandler(this.lblGrandTotal_Click);
            // 
            // btn_chocolate_coffe
            // 
            this.btn_chocolate_coffe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_chocolate_coffe.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_chocolate_coffe.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_chocolate_coffe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_chocolate_coffe.Location = new System.Drawing.Point(471, 442);
            this.btn_chocolate_coffe.Name = "btn_chocolate_coffe";
            this.btn_chocolate_coffe.Size = new System.Drawing.Size(85, 38);
            this.btn_chocolate_coffe.TabIndex = 79;
            this.btn_chocolate_coffe.Text = "Add";
            this.btn_chocolate_coffe.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_chocolate_coffe.UseVisualStyleBackColor = false;
            this.btn_chocolate_coffe.Click += new System.EventHandler(this.btn_chocolate_coffe_Click);
            // 
            // btn_mocha
            // 
            this.btn_mocha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_mocha.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_mocha.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_mocha.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_mocha.Location = new System.Drawing.Point(314, 442);
            this.btn_mocha.Name = "btn_mocha";
            this.btn_mocha.Size = new System.Drawing.Size(85, 38);
            this.btn_mocha.TabIndex = 78;
            this.btn_mocha.Text = "Add";
            this.btn_mocha.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_mocha.UseVisualStyleBackColor = false;
            this.btn_mocha.Click += new System.EventHandler(this.btn_mocha_Click);
            // 
            // btn_iced_latte
            // 
            this.btn_iced_latte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_iced_latte.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_iced_latte.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_iced_latte.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_iced_latte.Location = new System.Drawing.Point(186, 442);
            this.btn_iced_latte.Name = "btn_iced_latte";
            this.btn_iced_latte.Size = new System.Drawing.Size(85, 38);
            this.btn_iced_latte.TabIndex = 77;
            this.btn_iced_latte.Text = "Add";
            this.btn_iced_latte.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_iced_latte.UseVisualStyleBackColor = false;
            this.btn_iced_latte.Click += new System.EventHandler(this.btn_iced_latte_Click);
            // 
            // btn_cappuccino
            // 
            this.btn_cappuccino.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_cappuccino.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_cappuccino.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_cappuccino.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cappuccino.Location = new System.Drawing.Point(52, 442);
            this.btn_cappuccino.Name = "btn_cappuccino";
            this.btn_cappuccino.Size = new System.Drawing.Size(85, 38);
            this.btn_cappuccino.TabIndex = 76;
            this.btn_cappuccino.Text = "Add";
            this.btn_cappuccino.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_cappuccino.UseVisualStyleBackColor = false;
            this.btn_cappuccino.Click += new System.EventHandler(this.btn_cappuccino_Click);
            // 
            // btn_espresso
            // 
            this.btn_espresso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_espresso.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_espresso.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_espresso.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_espresso.Location = new System.Drawing.Point(186, 231);
            this.btn_espresso.Name = "btn_espresso";
            this.btn_espresso.Size = new System.Drawing.Size(85, 38);
            this.btn_espresso.TabIndex = 75;
            this.btn_espresso.Text = "Add";
            this.btn_espresso.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_espresso.UseVisualStyleBackColor = false;
            this.btn_espresso.Click += new System.EventHandler(this.btn_espresso_Click);
            // 
            // btn_black_coffee
            // 
            this.btn_black_coffee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_black_coffee.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_black_coffee.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_black_coffee.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_black_coffee.Location = new System.Drawing.Point(314, 231);
            this.btn_black_coffee.Name = "btn_black_coffee";
            this.btn_black_coffee.Size = new System.Drawing.Size(85, 38);
            this.btn_black_coffee.TabIndex = 74;
            this.btn_black_coffee.Text = "Add";
            this.btn_black_coffee.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_black_coffee.UseVisualStyleBackColor = false;
            this.btn_black_coffee.Click += new System.EventHandler(this.btn_black_coffee_Click);
            // 
            // btn_cafe_mocha
            // 
            this.btn_cafe_mocha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_cafe_mocha.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_cafe_mocha.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_cafe_mocha.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cafe_mocha.Location = new System.Drawing.Point(471, 231);
            this.btn_cafe_mocha.Name = "btn_cafe_mocha";
            this.btn_cafe_mocha.Size = new System.Drawing.Size(85, 38);
            this.btn_cafe_mocha.TabIndex = 70;
            this.btn_cafe_mocha.Text = "Add";
            this.btn_cafe_mocha.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_cafe_mocha.UseVisualStyleBackColor = false;
            this.btn_cafe_mocha.Click += new System.EventHandler(this.btn_cafe_mocha_Click);
            // 
            // btn_latte
            // 
            this.btn_latte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_latte.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_latte.Image = global::WindowsFormsApp1.Properties.Resources.add;
            this.btn_latte.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_latte.Location = new System.Drawing.Point(52, 231);
            this.btn_latte.Name = "btn_latte";
            this.btn_latte.Size = new System.Drawing.Size(85, 38);
            this.btn_latte.TabIndex = 69;
            this.btn_latte.Text = "Add";
            this.btn_latte.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_latte.UseVisualStyleBackColor = false;
            this.btn_latte.Click += new System.EventHandler(this.btn_latte_Click);
            // 
            // pictureBox8
            // 
            this.pictureBox8.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox8.Image")));
            this.pictureBox8.Location = new System.Drawing.Point(471, 280);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(103, 104);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox8.TabIndex = 39;
            this.pictureBox8.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(471, 65);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(103, 104);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox7.TabIndex = 38;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(186, 280);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(103, 104);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 29;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(52, 280);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(103, 104);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 28;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(314, 280);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(103, 104);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 27;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(314, 65);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(103, 104);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 26;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(186, 65);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(103, 104);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 25;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(52, 65);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(103, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btn_clear
            // 
            this.btn_clear.Location = new System.Drawing.Point(719, 417);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Size = new System.Drawing.Size(75, 39);
            this.btn_clear.TabIndex = 82;
            this.btn_clear.Text = "clear";
            this.btn_clear.UseVisualStyleBackColor = true;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // btn_print
            // 
            this.btn_print.Location = new System.Drawing.Point(901, 417);
            this.btn_print.Name = "btn_print";
            this.btn_print.Size = new System.Drawing.Size(75, 39);
            this.btn_print.TabIndex = 83;
            this.btn_print.Text = "print";
            this.btn_print.UseVisualStyleBackColor = true;
            this.btn_print.Click += new System.EventHandler(this.btn_print_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // coffee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Tan;
            this.ClientSize = new System.Drawing.Size(1058, 501);
            this.Controls.Add(this.btn_print);
            this.Controls.Add(this.btn_clear);
            this.Controls.Add(this.lblGrandTotal);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn_chocolate_coffe);
            this.Controls.Add(this.btn_mocha);
            this.Controls.Add(this.btn_iced_latte);
            this.Controls.Add(this.btn_cappuccino);
            this.Controls.Add(this.btn_espresso);
            this.Controls.Add(this.btn_black_coffee);
            this.Controls.Add(this.btn_cafe_mocha);
            this.Controls.Add(this.btn_latte);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.pictureBox8);
            this.Controls.Add(this.pictureBox7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblL);
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblCSM);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "coffee";
            this.Text = "coffee";
            this.Load += new System.EventHandler(this.coffee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bookStoreDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCSM;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Label lblL;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private BookStoreDBDataSet bookStoreDBDataSet;
        private System.Windows.Forms.BindingSource tableBindingSource;
        private BookStoreDBDataSetTableAdapters.TableTableAdapter tableTableAdapter;
        private System.Windows.Forms.Button btn_latte;
        private System.Windows.Forms.Button btn_cafe_mocha;
        private System.Windows.Forms.Button btn_black_coffee;
        private System.Windows.Forms.Button btn_espresso;
        private System.Windows.Forms.Button btn_cappuccino;
        private System.Windows.Forms.Button btn_iced_latte;
        private System.Windows.Forms.Button btn_mocha;
        private System.Windows.Forms.Button btn_chocolate_coffe;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn name;
        private System.Windows.Forms.DataGridViewTextBoxColumn qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn price;
        private System.Windows.Forms.DataGridViewTextBoxColumn total;
        private System.Windows.Forms.Label lblGrandTotal;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_print;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
    }
}