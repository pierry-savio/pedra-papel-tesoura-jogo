namespace Pedra__Papel_e_Tesoura
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pedra_picturebox = new System.Windows.Forms.PictureBox();
            this.papel_picturebox = new System.Windows.Forms.PictureBox();
            this.tesouro_picturebox = new System.Windows.Forms.PictureBox();
            this.result_label = new System.Windows.Forms.Label();
            this.machine_play_picturebox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pedra_picturebox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.papel_picturebox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tesouro_picturebox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.machine_play_picturebox)).BeginInit();
            this.SuspendLayout();
            // 
            // pedra_picturebox
            // 
            this.pedra_picturebox.BackColor = System.Drawing.Color.Transparent;
            this.pedra_picturebox.BackgroundImage = global::Pedra__Papel_e_Tesoura.Properties.Resources.pedra;
            this.pedra_picturebox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pedra_picturebox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pedra_picturebox.Location = new System.Drawing.Point(329, 422);
            this.pedra_picturebox.Name = "pedra_picturebox";
            this.pedra_picturebox.Size = new System.Drawing.Size(120, 120);
            this.pedra_picturebox.TabIndex = 0;
            this.pedra_picturebox.TabStop = false;
            this.pedra_picturebox.Click += new System.EventHandler(this.pedra_picturebox_Click);
            // 
            // papel_picturebox
            // 
            this.papel_picturebox.BackColor = System.Drawing.Color.Transparent;
            this.papel_picturebox.BackgroundImage = global::Pedra__Papel_e_Tesoura.Properties.Resources.papel;
            this.papel_picturebox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.papel_picturebox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.papel_picturebox.Location = new System.Drawing.Point(570, 422);
            this.papel_picturebox.Name = "papel_picturebox";
            this.papel_picturebox.Size = new System.Drawing.Size(120, 120);
            this.papel_picturebox.TabIndex = 1;
            this.papel_picturebox.TabStop = false;
            this.papel_picturebox.Click += new System.EventHandler(this.papel_picturebox_Click);
            // 
            // tesouro_picturebox
            // 
            this.tesouro_picturebox.BackColor = System.Drawing.Color.Transparent;
            this.tesouro_picturebox.BackgroundImage = global::Pedra__Papel_e_Tesoura.Properties.Resources.tesoura;
            this.tesouro_picturebox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tesouro_picturebox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tesouro_picturebox.Location = new System.Drawing.Point(812, 422);
            this.tesouro_picturebox.Name = "tesouro_picturebox";
            this.tesouro_picturebox.Size = new System.Drawing.Size(120, 120);
            this.tesouro_picturebox.TabIndex = 2;
            this.tesouro_picturebox.TabStop = false;
            this.tesouro_picturebox.Click += new System.EventHandler(this.tesouro_picturebox_Click);
            // 
            // result_label
            // 
            this.result_label.BackColor = System.Drawing.Color.Transparent;
            this.result_label.Font = new System.Drawing.Font("Century Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result_label.ForeColor = System.Drawing.Color.White;
            this.result_label.Location = new System.Drawing.Point(465, 282);
            this.result_label.Name = "result_label";
            this.result_label.Size = new System.Drawing.Size(339, 40);
            this.result_label.TabIndex = 3;
            this.result_label.Text = "Faça a sua jogada!";
            this.result_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // machine_play_picturebox
            // 
            this.machine_play_picturebox.BackColor = System.Drawing.Color.Transparent;
            this.machine_play_picturebox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.machine_play_picturebox.Location = new System.Drawing.Point(560, 95);
            this.machine_play_picturebox.Name = "machine_play_picturebox";
            this.machine_play_picturebox.Size = new System.Drawing.Size(150, 150);
            this.machine_play_picturebox.TabIndex = 4;
            this.machine_play_picturebox.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Pedra__Papel_e_Tesoura.Properties.Resources.background_interface;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.machine_play_picturebox);
            this.Controls.Add(this.result_label);
            this.Controls.Add(this.tesouro_picturebox);
            this.Controls.Add(this.papel_picturebox);
            this.Controls.Add(this.pedra_picturebox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pedra_picturebox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.papel_picturebox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tesouro_picturebox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.machine_play_picturebox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pedra_picturebox;
        private System.Windows.Forms.PictureBox papel_picturebox;
        private System.Windows.Forms.PictureBox tesouro_picturebox;
        private System.Windows.Forms.Label result_label;
        private System.Windows.Forms.PictureBox machine_play_picturebox;
    }
}

