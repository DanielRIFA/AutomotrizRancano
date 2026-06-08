namespace AutomotrizRancaño1
{
    partial class Splash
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Splash));
            this.imgSplash = new System.Windows.Forms.PictureBox();
            this.pnlfondosplash = new System.Windows.Forms.Panel();
            this.lblCargando = new System.Windows.Forms.Label();
            this.pbSplash = new System.Windows.Forms.ProgressBar();
            this.tmrSplash = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.imgSplash)).BeginInit();
            this.pnlfondosplash.SuspendLayout();
            this.SuspendLayout();
            // 
            // imgSplash
            // 
            this.imgSplash.Image = ((System.Drawing.Image)(resources.GetObject("imgSplash.Image")));
            this.imgSplash.InitialImage = ((System.Drawing.Image)(resources.GetObject("imgSplash.InitialImage")));
            this.imgSplash.Location = new System.Drawing.Point(154, -11);
            this.imgSplash.Name = "imgSplash";
            this.imgSplash.Size = new System.Drawing.Size(473, 463);
            this.imgSplash.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgSplash.TabIndex = 1;
            this.imgSplash.TabStop = false;
            // 
            // pnlfondosplash
            // 
            this.pnlfondosplash.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlfondosplash.Controls.Add(this.pbSplash);
            this.pnlfondosplash.Controls.Add(this.imgSplash);
            this.pnlfondosplash.Controls.Add(this.lblCargando);
            this.pnlfondosplash.Location = new System.Drawing.Point(1, 0);
            this.pnlfondosplash.Name = "pnlfondosplash";
            this.pnlfondosplash.Size = new System.Drawing.Size(811, 468);
            this.pnlfondosplash.TabIndex = 2;
            // 
            // lblCargando
            // 
            this.lblCargando.AutoSize = true;
            this.lblCargando.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblCargando.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCargando.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblCargando.Location = new System.Drawing.Point(38, 402);
            this.lblCargando.Name = "lblCargando";
            this.lblCargando.Size = new System.Drawing.Size(91, 20);
            this.lblCargando.TabIndex = 0;
            this.lblCargando.Text = "Cargando...";
            // 
            // pbSplash
            // 
            this.pbSplash.Location = new System.Drawing.Point(135, 399);
            this.pbSplash.Name = "pbSplash";
            this.pbSplash.Size = new System.Drawing.Size(139, 23);
            this.pbSplash.TabIndex = 1;
            this.pbSplash.Click += new System.EventHandler(this.pbSplash_Click);
            // 
            // tmrSplash
            // 
            this.tmrSplash.Enabled = true;
            this.tmrSplash.Interval = 120;
            this.tmrSplash.Tick += new System.EventHandler(this.tmrSplash_Tick);
            // 
            // Splash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlfondosplash);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "Splash";
            this.Text = "Automotriz Rancaño";
            ((System.ComponentModel.ISupportInitialize)(this.imgSplash)).EndInit();
            this.pnlfondosplash.ResumeLayout(false);
            this.pnlfondosplash.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox imgSplash;
        private System.Windows.Forms.Panel pnlfondosplash;
        private System.Windows.Forms.ProgressBar pbSplash;
        private System.Windows.Forms.Label lblCargando;
        private System.Windows.Forms.Timer tmrSplash;
    }
}