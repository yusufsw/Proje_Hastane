namespace Proje_Hastane
{
    partial class FormGirisler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGirisler));
            this.buttonHastaGirisi = new System.Windows.Forms.Button();
            this.buttonDoktorGirisi = new System.Windows.Forms.Button();
            this.buttonSekreterGirisi = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonHastaGirisi
            // 
            this.buttonHastaGirisi.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonHastaGirisi.BackgroundImage")));
            this.buttonHastaGirisi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonHastaGirisi.Location = new System.Drawing.Point(54, 240);
            this.buttonHastaGirisi.Name = "buttonHastaGirisi";
            this.buttonHastaGirisi.Size = new System.Drawing.Size(178, 142);
            this.buttonHastaGirisi.TabIndex = 0;
            this.buttonHastaGirisi.UseVisualStyleBackColor = true;
            this.buttonHastaGirisi.Click += new System.EventHandler(this.buttonHastaGirisi_Click);
            // 
            // buttonDoktorGirisi
            // 
            this.buttonDoktorGirisi.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonDoktorGirisi.BackgroundImage")));
            this.buttonDoktorGirisi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonDoktorGirisi.Location = new System.Drawing.Point(322, 240);
            this.buttonDoktorGirisi.Name = "buttonDoktorGirisi";
            this.buttonDoktorGirisi.Size = new System.Drawing.Size(178, 142);
            this.buttonDoktorGirisi.TabIndex = 1;
            this.buttonDoktorGirisi.UseVisualStyleBackColor = true;
            this.buttonDoktorGirisi.Click += new System.EventHandler(this.buttonDoktorGirisi_Click);
            // 
            // buttonSekreterGirisi
            // 
            this.buttonSekreterGirisi.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonSekreterGirisi.BackgroundImage")));
            this.buttonSekreterGirisi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonSekreterGirisi.Location = new System.Drawing.Point(581, 240);
            this.buttonSekreterGirisi.Name = "buttonSekreterGirisi";
            this.buttonSekreterGirisi.Size = new System.Drawing.Size(178, 142);
            this.buttonSekreterGirisi.TabIndex = 2;
            this.buttonSekreterGirisi.UseVisualStyleBackColor = true;
            this.buttonSekreterGirisi.Click += new System.EventHandler(this.buttonSekreterGirisi_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(98, 385);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 29);
            this.label1.TabIndex = 3;
            this.label1.Text = "Hasta";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(369, 385);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Doktor";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(616, 385);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 29);
            this.label3.TabIndex = 5;
            this.label3.Text = "Sekreter";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(421, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(408, 229);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Harlow Solid Italic", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(37, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(300, 42);
            this.label4.TabIndex = 7;
            this.label4.Text = "Sea Green Hospital";
            // 
            // FormGirisler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.LightSeaGreen;
            this.ClientSize = new System.Drawing.Size(831, 461);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonSekreterGirisi);
            this.Controls.Add(this.buttonDoktorGirisi);
            this.Controls.Add(this.buttonHastaGirisi);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.Name = "FormGirisler";
            this.Tag = "";
            this.Text = "Sea Green Hospital Giris";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonHastaGirisi;
        private System.Windows.Forms.Button buttonDoktorGirisi;
        private System.Windows.Forms.Button buttonSekreterGirisi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
    }
}

