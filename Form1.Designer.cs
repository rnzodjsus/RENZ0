namespace StudentGradeApplicationS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.engtxt = new System.Windows.Forms.TextBox();
            this.mathtxt = new System.Windows.Forms.TextBox();
            this.scitxt = new System.Windows.Forms.TextBox();
            this.filtxt = new System.Windows.Forms.TextBox();
            this.histxt = new System.Windows.Forms.TextBox();
            this.btn = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-3, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(749, 422);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "English";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(48, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Math";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(48, 195);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Science";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(48, 224);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Filipino";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(48, 260);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "History";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(89, 47);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(369, 20);
            this.txtName.TabIndex = 7;
            // 
            // engtxt
            // 
            this.engtxt.Location = new System.Drawing.Point(145, 133);
            this.engtxt.Name = "engtxt";
            this.engtxt.Size = new System.Drawing.Size(56, 20);
            this.engtxt.TabIndex = 8;
            // 
            // mathtxt
            // 
            this.mathtxt.Location = new System.Drawing.Point(145, 161);
            this.mathtxt.Name = "mathtxt";
            this.mathtxt.Size = new System.Drawing.Size(56, 20);
            this.mathtxt.TabIndex = 9;
            // 
            // scitxt
            // 
            this.scitxt.Location = new System.Drawing.Point(145, 192);
            this.scitxt.Name = "scitxt";
            this.scitxt.Size = new System.Drawing.Size(56, 20);
            this.scitxt.TabIndex = 10;
            // 
            // filtxt
            // 
            this.filtxt.Location = new System.Drawing.Point(145, 221);
            this.filtxt.Name = "filtxt";
            this.filtxt.Size = new System.Drawing.Size(56, 20);
            this.filtxt.TabIndex = 11;
            // 
            // histxt
            // 
            this.histxt.Location = new System.Drawing.Point(145, 257);
            this.histxt.Name = "histxt";
            this.histxt.Size = new System.Drawing.Size(56, 20);
            this.histxt.TabIndex = 12;
            // 
            // btn
            // 
            this.btn.Location = new System.Drawing.Point(126, 341);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(75, 41);
            this.btn.TabIndex = 13;
            this.btn.Text = "Generate Average";
            this.btn.UseVisualStyleBackColor = true;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(223, 125);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 20);
            this.lblResult.TabIndex = 14;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(444, 306);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 25);
            this.lblStatus.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(741, 416);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btn);
            this.Controls.Add(this.histxt);
            this.Controls.Add(this.filtxt);
            this.Controls.Add(this.scitxt);
            this.Controls.Add(this.mathtxt);
            this.Controls.Add(this.engtxt);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox engtxt;
        private System.Windows.Forms.TextBox mathtxt;
        private System.Windows.Forms.TextBox scitxt;
        private System.Windows.Forms.TextBox filtxt;
        private System.Windows.Forms.TextBox histxt;
        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblStatus;
    }
}

