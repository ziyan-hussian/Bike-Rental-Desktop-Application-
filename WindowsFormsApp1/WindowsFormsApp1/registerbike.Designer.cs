namespace WindowsFormsApp1
{
    partial class registerbike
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
            this.purchaseDatePicker = new System.Windows.Forms.DateTimePicker();
            this.bikeGridView = new System.Windows.Forms.DataGridView();
            this.colorTxt = new System.Windows.Forms.TextBox();
            this.brandTxt = new System.Windows.Forms.TextBox();
            this.bikenameTxt = new System.Windows.Forms.TextBox();
            this.bckbtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.DELETEbtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.UPDATEbtn = new System.Windows.Forms.Button();
            this.CUSTEMERID = new System.Windows.Forms.Label();
            this.ADDbtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.bikenoTxt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.bikeGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(29, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 44);
            this.label1.TabIndex = 40;
            this.label1.Text = "BIKE REGISTER";
            // 
            // purchaseDatePicker
            // 
            this.purchaseDatePicker.Location = new System.Drawing.Point(760, 204);
            this.purchaseDatePicker.Name = "purchaseDatePicker";
            this.purchaseDatePicker.Size = new System.Drawing.Size(255, 22);
            this.purchaseDatePicker.TabIndex = 39;
            // 
            // bikeGridView
            // 
            this.bikeGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.bikeGridView.BackgroundColor = System.Drawing.Color.Azure;
            this.bikeGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.bikeGridView.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bikeGridView.Location = new System.Drawing.Point(0, 461);
            this.bikeGridView.Name = "bikeGridView";
            this.bikeGridView.RowHeadersWidth = 51;
            this.bikeGridView.RowTemplate.Height = 24;
            this.bikeGridView.Size = new System.Drawing.Size(1187, 268);
            this.bikeGridView.TabIndex = 33;
            this.bikeGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.bikeGridView_CellClick);
            // 
            // colorTxt
            // 
            this.colorTxt.Location = new System.Drawing.Point(206, 268);
            this.colorTxt.Name = "colorTxt";
            this.colorTxt.Size = new System.Drawing.Size(255, 22);
            this.colorTxt.TabIndex = 37;
            // 
            // brandTxt
            // 
            this.brandTxt.Location = new System.Drawing.Point(760, 142);
            this.brandTxt.Name = "brandTxt";
            this.brandTxt.Size = new System.Drawing.Size(255, 22);
            this.brandTxt.TabIndex = 36;
            // 
            // bikenameTxt
            // 
            this.bikenameTxt.Location = new System.Drawing.Point(206, 140);
            this.bikenameTxt.Name = "bikenameTxt";
            this.bikenameTxt.Size = new System.Drawing.Size(255, 22);
            this.bikenameTxt.TabIndex = 35;
            // 
            // bckbtn
            // 
            this.bckbtn.BackColor = System.Drawing.Color.Yellow;
            this.bckbtn.FlatAppearance.BorderSize = 0;
            this.bckbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bckbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bckbtn.Location = new System.Drawing.Point(700, 343);
            this.bckbtn.Margin = new System.Windows.Forms.Padding(4);
            this.bckbtn.Name = "bckbtn";
            this.bckbtn.Size = new System.Drawing.Size(179, 49);
            this.bckbtn.TabIndex = 34;
            this.bckbtn.Text = "BACK";
            this.bckbtn.UseVisualStyleBackColor = false;
            this.bckbtn.Click += new System.EventHandler(this.bckbtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Cornsilk;
            this.label4.Location = new System.Drawing.Point(56, 204);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 18);
            this.label4.TabIndex = 26;
            this.label4.Text = "BIKE NO";
            // 
            // DELETEbtn
            // 
            this.DELETEbtn.BackColor = System.Drawing.Color.Red;
            this.DELETEbtn.FlatAppearance.BorderSize = 0;
            this.DELETEbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DELETEbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DELETEbtn.ForeColor = System.Drawing.Color.Cornsilk;
            this.DELETEbtn.Location = new System.Drawing.Point(492, 343);
            this.DELETEbtn.Margin = new System.Windows.Forms.Padding(4);
            this.DELETEbtn.Name = "DELETEbtn";
            this.DELETEbtn.Size = new System.Drawing.Size(179, 49);
            this.DELETEbtn.TabIndex = 32;
            this.DELETEbtn.Text = "DELETE";
            this.DELETEbtn.UseVisualStyleBackColor = false;
            this.DELETEbtn.Click += new System.EventHandler(this.DELETEbtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Cornsilk;
            this.label3.Location = new System.Drawing.Point(56, 268);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 18);
            this.label3.TabIndex = 25;
            this.label3.Text = "COLOR";
            // 
            // UPDATEbtn
            // 
            this.UPDATEbtn.BackColor = System.Drawing.Color.Yellow;
            this.UPDATEbtn.FlatAppearance.BorderSize = 0;
            this.UPDATEbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UPDATEbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UPDATEbtn.Location = new System.Drawing.Point(282, 343);
            this.UPDATEbtn.Margin = new System.Windows.Forms.Padding(4);
            this.UPDATEbtn.Name = "UPDATEbtn";
            this.UPDATEbtn.Size = new System.Drawing.Size(179, 49);
            this.UPDATEbtn.TabIndex = 31;
            this.UPDATEbtn.Text = "UPDATE";
            this.UPDATEbtn.UseVisualStyleBackColor = false;
            this.UPDATEbtn.Click += new System.EventHandler(this.UPDATEbtn_Click);
            // 
            // CUSTEMERID
            // 
            this.CUSTEMERID.AutoSize = true;
            this.CUSTEMERID.Location = new System.Drawing.Point(648, 413);
            this.CUSTEMERID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CUSTEMERID.Name = "CUSTEMERID";
            this.CUSTEMERID.Size = new System.Drawing.Size(0, 16);
            this.CUSTEMERID.TabIndex = 24;
            // 
            // ADDbtn
            // 
            this.ADDbtn.BackColor = System.Drawing.Color.Yellow;
            this.ADDbtn.FlatAppearance.BorderSize = 0;
            this.ADDbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ADDbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ADDbtn.Location = new System.Drawing.Point(71, 343);
            this.ADDbtn.Margin = new System.Windows.Forms.Padding(4);
            this.ADDbtn.Name = "ADDbtn";
            this.ADDbtn.Size = new System.Drawing.Size(179, 49);
            this.ADDbtn.TabIndex = 30;
            this.ADDbtn.Text = "ADD";
            this.ADDbtn.UseVisualStyleBackColor = false;
            this.ADDbtn.Click += new System.EventHandler(this.ADDbtn_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Cornsilk;
            this.label5.Location = new System.Drawing.Point(583, 207);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(147, 18);
            this.label5.TabIndex = 27;
            this.label5.Text = "PURCHASE DATE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Cornsilk;
            this.label2.Location = new System.Drawing.Point(583, 142);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 18);
            this.label2.TabIndex = 28;
            this.label2.Text = "BRAND";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Cornsilk;
            this.label6.Location = new System.Drawing.Point(53, 140);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 18);
            this.label6.TabIndex = 29;
            this.label6.Text = "BIKE NAME";
            // 
            // bikenoTxt
            // 
            this.bikenoTxt.Location = new System.Drawing.Point(206, 200);
            this.bikenoTxt.Name = "bikenoTxt";
            this.bikenoTxt.Size = new System.Drawing.Size(255, 22);
            this.bikenoTxt.TabIndex = 35;
            // 
            // registerbike
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.Screenshot_2025_05_21_223126;
            this.ClientSize = new System.Drawing.Size(1187, 729);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.purchaseDatePicker);
            this.Controls.Add(this.bikeGridView);
            this.Controls.Add(this.colorTxt);
            this.Controls.Add(this.brandTxt);
            this.Controls.Add(this.bikenoTxt);
            this.Controls.Add(this.bikenameTxt);
            this.Controls.Add(this.bckbtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.DELETEbtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.UPDATEbtn);
            this.Controls.Add(this.CUSTEMERID);
            this.Controls.Add(this.ADDbtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Name = "registerbike";
            this.Text = "registerbike";
            ((System.ComponentModel.ISupportInitialize)(this.bikeGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker purchaseDatePicker;
        private System.Windows.Forms.DataGridView bikeGridView;
        private System.Windows.Forms.TextBox colorTxt;
        private System.Windows.Forms.TextBox brandTxt;
        private System.Windows.Forms.TextBox bikenameTxt;
        private System.Windows.Forms.Button bckbtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button DELETEbtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button UPDATEbtn;
        private System.Windows.Forms.Label CUSTEMERID;
        private System.Windows.Forms.Button ADDbtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox bikenoTxt;
    }
}