namespace WindowsFormsApp1
{
    partial class Rent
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CUSTEMERID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ADDbtn = new System.Windows.Forms.Button();
            this.UPDATEbtn = new System.Windows.Forms.Button();
            this.DELETEbtn = new System.Windows.Forms.Button();
            this.bckbtn = new System.Windows.Forms.Button();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.dateTimePickerRental = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxBikeName = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dateTimePickerReturn = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRentalPrice = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtNIC = new System.Windows.Forms.TextBox();
            this.richTextBoxBill = new System.Windows.Forms.RichTextBox();
            this.clear = new System.Windows.Forms.Button();
            this.RPTBTN = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Azure;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 354);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1072, 198);
            this.dataGridView1.TabIndex = 17;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Cornsilk;
            this.label4.Location = new System.Drawing.Point(20, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "CUSTOMER NO";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Cornsilk;
            this.label3.Location = new System.Drawing.Point(21, 199);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "BIKE NAME";
            // 
            // CUSTEMERID
            // 
            this.CUSTEMERID.AutoSize = true;
            this.CUSTEMERID.Location = new System.Drawing.Point(486, 351);
            this.CUSTEMERID.Name = "CUSTEMERID";
            this.CUSTEMERID.Size = new System.Drawing.Size(0, 13);
            this.CUSTEMERID.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Cornsilk;
            this.label2.Location = new System.Drawing.Point(381, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "RENTAL DATE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Cornsilk;
            this.label6.Location = new System.Drawing.Point(20, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(127, 15);
            this.label6.TabIndex = 8;
            this.label6.Text = "CUSTOMER NAME";
            // 
            // ADDbtn
            // 
            this.ADDbtn.BackColor = System.Drawing.Color.Yellow;
            this.ADDbtn.FlatAppearance.BorderSize = 0;
            this.ADDbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ADDbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ADDbtn.Location = new System.Drawing.Point(10, 301);
            this.ADDbtn.Name = "ADDbtn";
            this.ADDbtn.Size = new System.Drawing.Size(134, 40);
            this.ADDbtn.TabIndex = 14;
            this.ADDbtn.Text = "ADD";
            this.ADDbtn.UseVisualStyleBackColor = false;
            this.ADDbtn.Click += new System.EventHandler(this.ADDbtn_Click_1);
            // 
            // UPDATEbtn
            // 
            this.UPDATEbtn.BackColor = System.Drawing.Color.Yellow;
            this.UPDATEbtn.FlatAppearance.BorderSize = 0;
            this.UPDATEbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UPDATEbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UPDATEbtn.Location = new System.Drawing.Point(169, 301);
            this.UPDATEbtn.Name = "UPDATEbtn";
            this.UPDATEbtn.Size = new System.Drawing.Size(134, 40);
            this.UPDATEbtn.TabIndex = 16;
            this.UPDATEbtn.Text = "UPDATE";
            this.UPDATEbtn.UseVisualStyleBackColor = false;
            this.UPDATEbtn.Click += new System.EventHandler(this.UPDATEbtn_Click);
            // 
            // DELETEbtn
            // 
            this.DELETEbtn.BackColor = System.Drawing.Color.Red;
            this.DELETEbtn.FlatAppearance.BorderSize = 0;
            this.DELETEbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DELETEbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DELETEbtn.ForeColor = System.Drawing.Color.Cornsilk;
            this.DELETEbtn.Location = new System.Drawing.Point(326, 301);
            this.DELETEbtn.Name = "DELETEbtn";
            this.DELETEbtn.Size = new System.Drawing.Size(134, 40);
            this.DELETEbtn.TabIndex = 17;
            this.DELETEbtn.Text = "DELETE";
            this.DELETEbtn.UseVisualStyleBackColor = false;
            this.DELETEbtn.Click += new System.EventHandler(this.DELETEbtn_Click);
            // 
            // bckbtn
            // 
            this.bckbtn.BackColor = System.Drawing.Color.Yellow;
            this.bckbtn.FlatAppearance.BorderSize = 0;
            this.bckbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bckbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bckbtn.Location = new System.Drawing.Point(631, 301);
            this.bckbtn.Name = "bckbtn";
            this.bckbtn.Size = new System.Drawing.Size(134, 40);
            this.bckbtn.TabIndex = 18;
            this.bckbtn.Text = "BACK";
            this.bckbtn.UseVisualStyleBackColor = false;
            this.bckbtn.Click += new System.EventHandler(this.bckbtn_Click_1);
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(154, 74);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(192, 20);
            this.txtCustomerName.TabIndex = 19;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(154, 121);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(192, 20);
            this.txtPhone.TabIndex = 20;
            // 
            // dateTimePickerRental
            // 
            this.dateTimePickerRental.Location = new System.Drawing.Point(539, 74);
            this.dateTimePickerRental.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePickerRental.Name = "dateTimePickerRental";
            this.dateTimePickerRental.Size = new System.Drawing.Size(192, 20);
            this.dateTimePickerRental.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(9, 7);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(212, 36);
            this.label1.TabIndex = 23;
            this.label1.Text = "Rentel Detaills";
            // 
            // comboBoxBikeName
            // 
            this.comboBoxBikeName.FormattingEnabled = true;
            this.comboBoxBikeName.Location = new System.Drawing.Point(154, 200);
            this.comboBoxBikeName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBoxBikeName.Name = "comboBoxBikeName";
            this.comboBoxBikeName.Size = new System.Drawing.Size(192, 21);
            this.comboBoxBikeName.TabIndex = 24;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Cornsilk;
            this.label7.Location = new System.Drawing.Point(381, 116);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 15);
            this.label7.TabIndex = 8;
            this.label7.Text = "RETURN DATE";
            // 
            // dateTimePickerReturn
            // 
            this.dateTimePickerReturn.Location = new System.Drawing.Point(539, 116);
            this.dateTimePickerReturn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePickerReturn.Name = "dateTimePickerReturn";
            this.dateTimePickerReturn.Size = new System.Drawing.Size(192, 20);
            this.dateTimePickerReturn.TabIndex = 22;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Cornsilk;
            this.label5.Location = new System.Drawing.Point(380, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(168, 15);
            this.label5.TabIndex = 8;
            this.label5.Text = "RENTEL PRICE PER DAY";
            // 
            // txtRentalPrice
            // 
            this.txtRentalPrice.Location = new System.Drawing.Point(540, 163);
            this.txtRentalPrice.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRentalPrice.Name = "txtRentalPrice";
            this.txtRentalPrice.Size = new System.Drawing.Size(192, 20);
            this.txtRentalPrice.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Cornsilk;
            this.label8.Location = new System.Drawing.Point(380, 203);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(110, 15);
            this.label8.TabIndex = 8;
            this.label8.Text = "DEPOSITE PAID";
            // 
            // txtDeposit
            // 
            this.txtDeposit.Location = new System.Drawing.Point(539, 202);
            this.txtDeposit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(192, 20);
            this.txtDeposit.TabIndex = 19;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Cornsilk;
            this.label9.Location = new System.Drawing.Point(21, 164);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 15);
            this.label9.TabIndex = 2;
            this.label9.Text = "CUSTOMER NIC";
            // 
            // txtNIC
            // 
            this.txtNIC.Location = new System.Drawing.Point(154, 162);
            this.txtNIC.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNIC.Name = "txtNIC";
            this.txtNIC.Size = new System.Drawing.Size(192, 20);
            this.txtNIC.TabIndex = 20;
            // 
            // richTextBoxBill
            // 
            this.richTextBoxBill.Location = new System.Drawing.Point(796, 44);
            this.richTextBoxBill.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.richTextBoxBill.Name = "richTextBoxBill";
            this.richTextBoxBill.ReadOnly = true;
            this.richTextBoxBill.Size = new System.Drawing.Size(234, 297);
            this.richTextBoxBill.TabIndex = 25;
            this.richTextBoxBill.Text = "";
            // 
            // clear
            // 
            this.clear.BackColor = System.Drawing.Color.Yellow;
            this.clear.FlatAppearance.BorderSize = 0;
            this.clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clear.Location = new System.Drawing.Point(477, 301);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(134, 40);
            this.clear.TabIndex = 18;
            this.clear.Text = "CLEAR";
            this.clear.UseVisualStyleBackColor = false;
            this.clear.Click += new System.EventHandler(this.clear_Click);
            // 
            // RPTBTN
            // 
            this.RPTBTN.BackColor = System.Drawing.Color.Yellow;
            this.RPTBTN.FlatAppearance.BorderSize = 0;
            this.RPTBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RPTBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RPTBTN.Location = new System.Drawing.Point(486, 559);
            this.RPTBTN.Name = "RPTBTN";
            this.RPTBTN.Size = new System.Drawing.Size(114, 24);
            this.RPTBTN.TabIndex = 26;
            this.RPTBTN.Text = "REPORT";
            this.RPTBTN.UseVisualStyleBackColor = false;
            this.RPTBTN.Click += new System.EventHandler(this.RPTBTN_Click);
            // 
            // Rent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.Screenshot_2025_05_21_223126;
            this.ClientSize = new System.Drawing.Size(1132, 592);
            this.Controls.Add(this.RPTBTN);
            this.Controls.Add(this.richTextBoxBill);
            this.Controls.Add(this.comboBoxBikeName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePickerReturn);
            this.Controls.Add(this.dateTimePickerRental);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtNIC);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtDeposit);
            this.Controls.Add(this.txtRentalPrice);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.clear);
            this.Controls.Add(this.bckbtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.DELETEbtn);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.UPDATEbtn);
            this.Controls.Add(this.CUSTEMERID);
            this.Controls.Add(this.ADDbtn);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Name = "Rent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rent";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label CUSTEMERID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button ADDbtn;
        private System.Windows.Forms.Button UPDATEbtn;
        private System.Windows.Forms.Button DELETEbtn;
        private System.Windows.Forms.Button bckbtn;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.DateTimePicker dateTimePickerRental;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxBikeName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dateTimePickerReturn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRentalPrice;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtNIC;
        private System.Windows.Forms.RichTextBox richTextBoxBill;
        private System.Windows.Forms.Button clear;
        private System.Windows.Forms.Button RPTBTN;
    }
}