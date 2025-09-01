namespace WindowsFormsApp1
{
    partial class Bike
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
            this.button1 = new System.Windows.Forms.Button();
            this.updatebtn = new System.Windows.Forms.Button();
            this.Deletebtn = new System.Windows.Forms.Button();
            this.addbtn = new System.Windows.Forms.Button();
            this.avelBox = new System.Windows.Forms.ComboBox();
            this.bikeboxid = new System.Windows.Forms.TextBox();
            this.makeBox = new System.Windows.Forms.TextBox();
            this.modelBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.bikegridview = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bikegridview)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Yellow;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(532, 273);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 40);
            this.button1.TabIndex = 12;
            this.button1.Text = "BACK";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // updatebtn
            // 
            this.updatebtn.BackColor = System.Drawing.Color.Yellow;
            this.updatebtn.FlatAppearance.BorderSize = 0;
            this.updatebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updatebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updatebtn.Location = new System.Drawing.Point(210, 273);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(134, 40);
            this.updatebtn.TabIndex = 11;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = false;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click_1);
            // 
            // Deletebtn
            // 
            this.Deletebtn.BackColor = System.Drawing.Color.Red;
            this.Deletebtn.FlatAppearance.BorderSize = 0;
            this.Deletebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Deletebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Deletebtn.Location = new System.Drawing.Point(369, 273);
            this.Deletebtn.Name = "Deletebtn";
            this.Deletebtn.Size = new System.Drawing.Size(134, 40);
            this.Deletebtn.TabIndex = 10;
            this.Deletebtn.Text = "Delete";
            this.Deletebtn.UseVisualStyleBackColor = false;
            // 
            // addbtn
            // 
            this.addbtn.BackColor = System.Drawing.Color.Yellow;
            this.addbtn.FlatAppearance.BorderSize = 0;
            this.addbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addbtn.Location = new System.Drawing.Point(48, 273);
            this.addbtn.Name = "addbtn";
            this.addbtn.Size = new System.Drawing.Size(134, 40);
            this.addbtn.TabIndex = 9;
            this.addbtn.Text = "ADD";
            this.addbtn.UseVisualStyleBackColor = false;
            this.addbtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // avelBox
            // 
            this.avelBox.FormattingEnabled = true;
            this.avelBox.Items.AddRange(new object[] {
            "YES",
            "NO"});
            this.avelBox.Location = new System.Drawing.Point(420, 181);
            this.avelBox.Name = "avelBox";
            this.avelBox.Size = new System.Drawing.Size(135, 21);
            this.avelBox.TabIndex = 7;
            // 
            // bikeboxid
            // 
            this.bikeboxid.Location = new System.Drawing.Point(128, 114);
            this.bikeboxid.Name = "bikeboxid";
            this.bikeboxid.Size = new System.Drawing.Size(135, 20);
            this.bikeboxid.TabIndex = 6;
            this.bikeboxid.TextChanged += new System.EventHandler(this.bikebox_TextChanged);
            // 
            // makeBox
            // 
            this.makeBox.Location = new System.Drawing.Point(420, 114);
            this.makeBox.Name = "makeBox";
            this.makeBox.Size = new System.Drawing.Size(135, 20);
            this.makeBox.TabIndex = 5;
            // 
            // modelBox
            // 
            this.modelBox.Location = new System.Drawing.Point(128, 183);
            this.modelBox.Name = "modelBox";
            this.modelBox.Size = new System.Drawing.Size(135, 20);
            this.modelBox.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Cornsilk;
            this.label4.Location = new System.Drawing.Point(314, 188);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "AVAILABLE";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Cornsilk;
            this.label3.Location = new System.Drawing.Point(58, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "MODEL";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Cornsilk;
            this.label2.Location = new System.Drawing.Point(314, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "MAKE";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Cornsilk;
            this.label1.Location = new System.Drawing.Point(58, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "BIKE ID";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // bikegridview
            // 
            this.bikegridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.bikegridview.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bikegridview.Location = new System.Drawing.Point(0, 361);
            this.bikegridview.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.bikegridview.Name = "bikegridview";
            this.bikegridview.ReadOnly = true;
            this.bikegridview.RowHeadersWidth = 51;
            this.bikegridview.RowTemplate.Height = 24;
            this.bikegridview.Size = new System.Drawing.Size(932, 212);
            this.bikegridview.TabIndex = 20;
            this.bikegridview.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.bikegridview_CellClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Cornsilk;
            this.label5.Location = new System.Drawing.Point(22, 21);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(182, 36);
            this.label5.TabIndex = 21;
            this.label5.Text = "Bike Detaills";
            // 
            // Bike
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.Screenshot_2025_05_21_223126;
            this.ClientSize = new System.Drawing.Size(932, 573);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.bikegridview);
            this.Controls.Add(this.Deletebtn);
            this.Controls.Add(this.addbtn);
            this.Controls.Add(this.avelBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bikeboxid);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.makeBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.modelBox);
            this.Controls.Add(this.label4);
            this.Name = "Bike";
            this.Text = "Bike";
            ((System.ComponentModel.ISupportInitialize)(this.bikegridview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox bikeboxid;
        private System.Windows.Forms.TextBox makeBox;
        private System.Windows.Forms.TextBox modelBox;
        private System.Windows.Forms.ComboBox avelBox;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button Deletebtn;
        private System.Windows.Forms.Button addbtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView bikegridview;
        private System.Windows.Forms.Label label5;
    }
}