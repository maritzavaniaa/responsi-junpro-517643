namespace responsi_junpro_517643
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_NamaDev = new System.Windows.Forms.TextBox();
            this.cb_proyek = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cb_kontrak = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tb_fitur = new System.Windows.Forms.TextBox();
            this.tb_bug = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dgv_dev = new System.Windows.Forms.DataGridView();
            this.bt_insert = new System.Windows.Forms.Button();
            this.bt_update = new System.Windows.Forms.Button();
            this.bt_delete = new System.Windows.Forms.Button();
            this.bt_loadData = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dev)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.Location = new System.Drawing.Point(157, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(476, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Developer Team Performance Tracker";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(289, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Maritza Vania Adelia | 23/517643/TK/56944";
            // 
            // tb_NamaDev
            // 
            this.tb_NamaDev.Location = new System.Drawing.Point(205, 127);
            this.tb_NamaDev.Name = "tb_NamaDev";
            this.tb_NamaDev.Size = new System.Drawing.Size(356, 20);
            this.tb_NamaDev.TabIndex = 2;
            // 
            // cb_proyek
            // 
            this.cb_proyek.FormattingEnabled = true;
            this.cb_proyek.Location = new System.Drawing.Point(205, 163);
            this.cb_proyek.Name = "cb_proyek";
            this.cb_proyek.Size = new System.Drawing.Size(356, 21);
            this.cb_proyek.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(44, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "DATA DEVELOPER";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(44, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "Nama Developer";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.Location = new System.Drawing.Point(44, 163);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 17);
            this.label5.TabIndex = 6;
            this.label5.Text = "Pilih Proyek";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label6.Location = new System.Drawing.Point(44, 197);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 17);
            this.label6.TabIndex = 7;
            this.label6.Text = "Status Kontrak";
            // 
            // cb_kontrak
            // 
            this.cb_kontrak.FormattingEnabled = true;
            this.cb_kontrak.Location = new System.Drawing.Point(205, 197);
            this.cb_kontrak.Name = "cb_kontrak";
            this.cb_kontrak.Size = new System.Drawing.Size(356, 21);
            this.cb_kontrak.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label7.Location = new System.Drawing.Point(44, 246);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 17);
            this.label7.TabIndex = 9;
            this.label7.Text = "DATA KINERJA";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label8.Location = new System.Drawing.Point(44, 283);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 17);
            this.label8.TabIndex = 10;
            this.label8.Text = "Fitur Selesai";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label9.Location = new System.Drawing.Point(44, 320);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 17);
            this.label9.TabIndex = 11;
            this.label9.Text = "Jumlah Bug";
            // 
            // tb_fitur
            // 
            this.tb_fitur.Location = new System.Drawing.Point(205, 283);
            this.tb_fitur.Name = "tb_fitur";
            this.tb_fitur.Size = new System.Drawing.Size(147, 20);
            this.tb_fitur.TabIndex = 12;
            // 
            // tb_bug
            // 
            this.tb_bug.Location = new System.Drawing.Point(205, 320);
            this.tb_bug.Name = "tb_bug";
            this.tb_bug.Size = new System.Drawing.Size(147, 20);
            this.tb_bug.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label10.Location = new System.Drawing.Point(371, 286);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(195, 17);
            this.label10.TabIndex = 14;
            this.label10.Text = "(Jumlah fitur yang dikerjakan)";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label11.Location = new System.Drawing.Point(371, 323);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(195, 17);
            this.label11.TabIndex = 15;
            this.label11.Text = "(Jumlah bug yang ditemukan)";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label12.Location = new System.Drawing.Point(44, 422);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(168, 17);
            this.label12.TabIndex = 16;
            this.label12.Text = "DATA PERFORMA TEAM";
            // 
            // dgv_dev
            // 
            this.dgv_dev.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dev.Location = new System.Drawing.Point(47, 465);
            this.dgv_dev.Name = "dgv_dev";
            this.dgv_dev.Size = new System.Drawing.Size(683, 150);
            this.dgv_dev.TabIndex = 17;
            // 
            // bt_insert
            // 
            this.bt_insert.BackColor = System.Drawing.Color.PaleGreen;
            this.bt_insert.Location = new System.Drawing.Point(47, 372);
            this.bt_insert.Name = "bt_insert";
            this.bt_insert.Size = new System.Drawing.Size(161, 30);
            this.bt_insert.TabIndex = 18;
            this.bt_insert.Text = "INSERT";
            this.bt_insert.UseVisualStyleBackColor = false;
            this.bt_insert.Click += new System.EventHandler(this.bt_insert_Click);
            // 
            // bt_update
            // 
            this.bt_update.BackColor = System.Drawing.Color.Yellow;
            this.bt_update.Location = new System.Drawing.Point(224, 372);
            this.bt_update.Name = "bt_update";
            this.bt_update.Size = new System.Drawing.Size(161, 30);
            this.bt_update.TabIndex = 19;
            this.bt_update.Text = "UPDATE";
            this.bt_update.UseVisualStyleBackColor = false;
            this.bt_update.Click += new System.EventHandler(this.bt_update_Click);
            // 
            // bt_delete
            // 
            this.bt_delete.BackColor = System.Drawing.Color.LightSalmon;
            this.bt_delete.Location = new System.Drawing.Point(400, 372);
            this.bt_delete.Name = "bt_delete";
            this.bt_delete.Size = new System.Drawing.Size(161, 30);
            this.bt_delete.TabIndex = 20;
            this.bt_delete.Text = "DELETE";
            this.bt_delete.UseVisualStyleBackColor = false;
            this.bt_delete.Click += new System.EventHandler(this.bt_delete_Click);
            // 
            // bt_loadData
            // 
            this.bt_loadData.BackColor = System.Drawing.Color.LightSkyBlue;
            this.bt_loadData.Location = new System.Drawing.Point(569, 372);
            this.bt_loadData.Name = "bt_loadData";
            this.bt_loadData.Size = new System.Drawing.Size(161, 30);
            this.bt_loadData.TabIndex = 21;
            this.bt_loadData.Text = "LOAD DATA";
            this.bt_loadData.UseVisualStyleBackColor = false;
            this.bt_loadData.Click += new System.EventHandler(this.bt_loadData_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(793, 658);
            this.Controls.Add(this.bt_loadData);
            this.Controls.Add(this.bt_delete);
            this.Controls.Add(this.bt_update);
            this.Controls.Add(this.bt_insert);
            this.Controls.Add(this.dgv_dev);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tb_bug);
            this.Controls.Add(this.tb_fitur);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cb_kontrak);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cb_proyek);
            this.Controls.Add(this.tb_NamaDev);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dev)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_NamaDev;
        private System.Windows.Forms.ComboBox cb_proyek;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cb_kontrak;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tb_fitur;
        private System.Windows.Forms.TextBox tb_bug;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridView dgv_dev;
        private System.Windows.Forms.Button bt_insert;
        private System.Windows.Forms.Button bt_update;
        private System.Windows.Forms.Button bt_delete;
        private System.Windows.Forms.Button bt_loadData;
    }
}

