namespace modul3_GUI_quiz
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
            this.Soal = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.hasil = new System.Windows.Forms.Label();
            this.ans1 = new System.Windows.Forms.Button();
            this.ans2 = new System.Windows.Forms.Button();
            this.ans3 = new System.Windows.Forms.Button();
            this.ans4 = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Soal
            // 
            this.Soal.AutoSize = true;
            this.Soal.Location = new System.Drawing.Point(179, 43);
            this.Soal.Name = "Soal";
            this.Soal.Size = new System.Drawing.Size(409, 16);
            this.Soal.TabIndex = 0;
            this.Soal.Text = "Pada bulan apakah ibadah puasa bagi umat Muslim dilaksanakan?";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.ans1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.ans2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.ans3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.ans4, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(256, 116);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(264, 176);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // hasil
            // 
            this.hasil.AutoSize = true;
            this.hasil.Location = new System.Drawing.Point(341, 350);
            this.hasil.Name = "hasil";
            this.hasil.Size = new System.Drawing.Size(76, 16);
            this.hasil.TabIndex = 2;
            this.hasil.Text = "Keterangan";
            // 
            // ans1
            // 
            this.ans1.Location = new System.Drawing.Point(3, 3);
            this.ans1.Name = "ans1";
            this.ans1.Size = new System.Drawing.Size(126, 82);
            this.ans1.TabIndex = 0;
            this.ans1.Text = "A. Ramadhan";
            this.ans1.UseVisualStyleBackColor = true;
            this.ans1.Click += new System.EventHandler(this.ans1_Click);
            // 
            // ans2
            // 
            this.ans2.Location = new System.Drawing.Point(135, 3);
            this.ans2.Name = "ans2";
            this.ans2.Size = new System.Drawing.Size(126, 82);
            this.ans2.TabIndex = 1;
            this.ans2.Text = "B. Desember";
            this.ans2.UseVisualStyleBackColor = true;
            this.ans2.Click += new System.EventHandler(this.ans2_Click);
            // 
            // ans3
            // 
            this.ans3.Location = new System.Drawing.Point(3, 91);
            this.ans3.Name = "ans3";
            this.ans3.Size = new System.Drawing.Size(126, 82);
            this.ans3.TabIndex = 2;
            this.ans3.Text = "C. Muharram";
            this.ans3.UseVisualStyleBackColor = true;
            this.ans3.Click += new System.EventHandler(this.ans3_Click);
            // 
            // ans4
            // 
            this.ans4.Location = new System.Drawing.Point(135, 91);
            this.ans4.Name = "ans4";
            this.ans4.Size = new System.Drawing.Size(126, 82);
            this.ans4.TabIndex = 3;
            this.ans4.Text = "D. Rabi\'ul Awal";
            this.ans4.UseVisualStyleBackColor = true;
            this.ans4.Click += new System.EventHandler(this.ans4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 409);
            this.Controls.Add(this.hasil);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.Soal);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Soal;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button ans1;
        private System.Windows.Forms.Button ans2;
        private System.Windows.Forms.Button ans3;
        private System.Windows.Forms.Button ans4;
        private System.Windows.Forms.Label hasil;
    }
}

