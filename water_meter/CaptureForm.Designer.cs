namespace water_meter
{
    partial class CaptureForm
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
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            this.before = new System.Windows.Forms.Button();
            this.labelUsageTitle = new System.Windows.Forms.Label();
            this.labelCurrentTitle = new System.Windows.Forms.Label();
            this.labelBeforeTitle = new System.Windows.Forms.Label();
            this.after = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.labelCostTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.start = new System.Windows.Forms.Button();
            this.txtUsage = new System.Windows.Forms.TextBox();
            this.txtBefore = new System.Windows.Forms.TextBox();
            this.txtCurrent = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // openFileDialog2
            // 
            this.openFileDialog2.FileName = "openFileDialog2";
            // 
            // before
            // 
            this.before.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.before.Location = new System.Drawing.Point(180, 111);
            this.before.Name = "before";
            this.before.Size = new System.Drawing.Size(205, 36);
            this.before.TabIndex = 0;
            this.before.Text = "อัพโหลดรูปภาพ (ก่อน)";
            this.before.UseVisualStyleBackColor = true;
            this.before.Click += new System.EventHandler(this.before_Click);
            // 
            // labelUsageTitle
            // 
            this.labelUsageTitle.AutoSize = true;
            this.labelUsageTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUsageTitle.Location = new System.Drawing.Point(996, 166);
            this.labelUsageTitle.Name = "labelUsageTitle";
            this.labelUsageTitle.Size = new System.Drawing.Size(145, 24);
            this.labelUsageTitle.TabIndex = 2;
            this.labelUsageTitle.Text = "จำนวนหน่วยที่ใช้ :";
            // 
            // labelCurrentTitle
            // 
            this.labelCurrentTitle.AutoSize = true;
            this.labelCurrentTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCurrentTitle.Location = new System.Drawing.Point(996, 297);
            this.labelCurrentTitle.Name = "labelCurrentTitle";
            this.labelCurrentTitle.Size = new System.Drawing.Size(168, 24);
            this.labelCurrentTitle.TabIndex = 3;
            this.labelCurrentTitle.Text = "เลขครั้งนี้             :     ";
            // 
            // labelBeforeTitle
            // 
            this.labelBeforeTitle.AutoSize = true;
            this.labelBeforeTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBeforeTitle.Location = new System.Drawing.Point(996, 235);
            this.labelBeforeTitle.Name = "labelBeforeTitle";
            this.labelBeforeTitle.Size = new System.Drawing.Size(147, 24);
            this.labelBeforeTitle.TabIndex = 4;
            this.labelBeforeTitle.Text = "เลขครั้งก่อน         : ";
            // 
            // after
            // 
            this.after.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.after.Location = new System.Drawing.Point(643, 111);
            this.after.Name = "after";
            this.after.Size = new System.Drawing.Size(205, 36);
            this.after.TabIndex = 5;
            this.after.Text = "อัพโหลดรูปภาพ (หลัง)";
            this.after.UseVisualStyleBackColor = true;
            this.after.Click += new System.EventHandler(this.after_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pictureBox2.Location = new System.Drawing.Point(525, 166);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(434, 310);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // labelCostTitle
            // 
            this.labelCostTitle.AutoSize = true;
            this.labelCostTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCostTitle.Location = new System.Drawing.Point(996, 362);
            this.labelCostTitle.Name = "labelCostTitle";
            this.labelCostTitle.Size = new System.Drawing.Size(142, 24);
            this.labelCostTitle.TabIndex = 10;
            this.labelCostTitle.Text = "ค่าน้ำรวม           : ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pictureBox1.Location = new System.Drawing.Point(56, 166);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(434, 310);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.27826F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(475, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(286, 30);
            this.label5.TabIndex = 13;
            this.label5.Text = "ระบบอ่านมิเตอร์น้ำอัตโนมัติ";
            // 
            // start
            // 
            this.start.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.start.Location = new System.Drawing.Point(1000, 440);
            this.start.Name = "start";
            this.start.Size = new System.Drawing.Size(205, 36);
            this.start.TabIndex = 14;
            this.start.Text = "เริ่มคำนวณ";
            this.start.UseVisualStyleBackColor = true;
            this.start.Click += new System.EventHandler(this.start_Click);
            // 
            // txtUsage
            // 
            this.txtUsage.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsage.Location = new System.Drawing.Point(1144, 166);
            this.txtUsage.Name = "txtUsage";
            this.txtUsage.ReadOnly = true;
            this.txtUsage.Size = new System.Drawing.Size(125, 29);
            this.txtUsage.TabIndex = 15;
            // 
            // txtBefore
            // 
            this.txtBefore.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBefore.Location = new System.Drawing.Point(1144, 235);
            this.txtBefore.Name = "txtBefore";
            this.txtBefore.ReadOnly = true;
            this.txtBefore.Size = new System.Drawing.Size(125, 29);
            this.txtBefore.TabIndex = 16;
            // 
            // txtCurrent
            // 
            this.txtCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrent.Location = new System.Drawing.Point(1144, 297);
            this.txtCurrent.Name = "txtCurrent";
            this.txtCurrent.ReadOnly = true;
            this.txtCurrent.Size = new System.Drawing.Size(125, 29);
            this.txtCurrent.TabIndex = 17;
            // 
            // txtCost
            // 
            this.txtCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCost.Location = new System.Drawing.Point(1144, 362);
            this.txtCost.Name = "txtCost";
            this.txtCost.ReadOnly = true;
            this.txtCost.Size = new System.Drawing.Size(125, 29);
            this.txtCost.TabIndex = 18;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(921, 111);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(38, 37);
            this.button1.TabIndex = 19;
            this.button1.Text = "R";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // CaptureForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1322, 613);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.txtCurrent);
            this.Controls.Add(this.txtBefore);
            this.Controls.Add(this.txtUsage);
            this.Controls.Add(this.start);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelCostTitle);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.after);
            this.Controls.Add(this.labelBeforeTitle);
            this.Controls.Add(this.labelCurrentTitle);
            this.Controls.Add(this.labelUsageTitle);
            this.Controls.Add(this.before);
            this.Name = "CaptureForm";
            this.Text = "CaptureForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog2;
        private System.Windows.Forms.Button before;
        private System.Windows.Forms.Label labelUsageTitle;
        private System.Windows.Forms.Label labelCurrentTitle;
        private System.Windows.Forms.Label labelBeforeTitle;
        private System.Windows.Forms.Button after;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label labelCostTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button start;
        private System.Windows.Forms.TextBox txtUsage;
        private System.Windows.Forms.TextBox txtBefore;
        private System.Windows.Forms.TextBox txtCurrent;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Button button1;
    }
}