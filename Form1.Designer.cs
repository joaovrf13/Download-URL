namespace DownloadUrl
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            txtUrl = new TextBox();
            btnPasta = new Button();
            btnDownload = new Button();
            lblPastaDestino = new Label();
            lblStatus = new Label();
            progressBar1 = new ProgressBar();
            lblPercentual = new Label();
            lblTamanho = new Label();
            lblvelocidade = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(49, 25);
            label1.TabIndex = 0;
            label1.Text = "URL:";
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(12, 58);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(520, 23);
            txtUrl.TabIndex = 1;
            // 
            // btnPasta
            // 
            btnPasta.FlatStyle = FlatStyle.Flat;
            btnPasta.Image = (Image)resources.GetObject("btnPasta.Image");
            btnPasta.ImageAlign = ContentAlignment.MiddleRight;
            btnPasta.Location = new Point(12, 109);
            btnPasta.Name = "btnPasta";
            btnPasta.Size = new Size(140, 47);
            btnPasta.TabIndex = 2;
            btnPasta.Text = "Pasta Destino";
            btnPasta.TextAlign = ContentAlignment.MiddleLeft;
            btnPasta.UseVisualStyleBackColor = true;
            btnPasta.Click += btnPasta_Click;
            // 
            // btnDownload
            // 
            btnDownload.FlatStyle = FlatStyle.Flat;
            btnDownload.Image = (Image)resources.GetObject("btnDownload.Image");
            btnDownload.ImageAlign = ContentAlignment.MiddleRight;
            btnDownload.Location = new Point(12, 197);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(140, 45);
            btnDownload.TabIndex = 3;
            btnDownload.Text = "Download";
            btnDownload.TextAlign = ContentAlignment.MiddleLeft;
            btnDownload.UseVisualStyleBackColor = true;
            btnDownload.Click += btnDownload_Click;
            // 
            // lblPastaDestino
            // 
            lblPastaDestino.BorderStyle = BorderStyle.FixedSingle;
            lblPastaDestino.Location = new Point(181, 124);
            lblPastaDestino.Name = "lblPastaDestino";
            lblPastaDestino.Size = new Size(335, 23);
            lblPastaDestino.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(181, 211);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(335, 23);
            lblStatus.TabIndex = 5;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(12, 325);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(520, 23);
            progressBar1.TabIndex = 6;
            // 
            // lblPercentual
            // 
            lblPercentual.BorderStyle = BorderStyle.FixedSingle;
            lblPercentual.Location = new Point(12, 290);
            lblPercentual.Name = "lblPercentual";
            lblPercentual.Size = new Size(140, 23);
            lblPercentual.TabIndex = 7;
            // 
            // lblTamanho
            // 
            lblTamanho.BorderStyle = BorderStyle.FixedSingle;
            lblTamanho.Location = new Point(181, 290);
            lblTamanho.Name = "lblTamanho";
            lblTamanho.Size = new Size(143, 23);
            lblTamanho.TabIndex = 8;
            // 
            // lblvelocidade
            // 
            lblvelocidade.BorderStyle = BorderStyle.FixedSingle;
            lblvelocidade.Location = new Point(352, 290);
            lblvelocidade.Name = "lblvelocidade";
            lblvelocidade.Size = new Size(143, 23);
            lblvelocidade.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 254);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 10;
            label2.Text = "Percentual";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(205, 254);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 11;
            label3.Text = "Tamanho";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(371, 254);
            label4.Name = "label4";
            label4.Size = new Size(105, 25);
            label4.TabIndex = 12;
            label4.Text = "Velocidade";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 360);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblvelocidade);
            Controls.Add(lblTamanho);
            Controls.Add(lblPercentual);
            Controls.Add(progressBar1);
            Controls.Add(lblStatus);
            Controls.Add(lblPastaDestino);
            Controls.Add(btnDownload);
            Controls.Add(btnPasta);
            Controls.Add(txtUrl);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUrl;
        private Button btnPasta;
        private Button btnDownload;
        private Label lblPastaDestino;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private Label lblPercentual;
        private Label lblTamanho;
        private Label lblvelocidade;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
