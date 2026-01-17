using AltoHttp;

namespace DownloadUrl
{
    public partial class Form1 : Form
    {
        private HttpDownloader httpDownloader = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPasta_Click(object sender, EventArgs e)
        {
            var folderBrowse = new FolderBrowserDialog();

            if (folderBrowse.ShowDialog() == DialogResult.OK)
                lblPastaDestino.Text = folderBrowse.SelectedPath;
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            Download(txtUrl.Text, lblPastaDestino.Text);
        }

        private void Download(string url, string pastaDestino)
        {
            try
            {
                var arquivo = Path.GetFileName(url);

                httpDownloader = new HttpDownloader(url,$"{pastaDestino}/{arquivo}");
                httpDownloader.DownloadCompleted += HttpDownloader_DownloadCompleted;
                httpDownloader.ProgressChanged += HttpDownloader_ProgressChanged;
                httpDownloader.Start();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void HttpDownloader_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = (int)e.Progress;

            lblPercentual.Text = $"{e.Progress.ToString("0.00")}% ";
            lblTamanho.Text = string.Format("{0} MB", (httpDownloader.TotalBytesReceived / 1024d / 1024d).ToString
            ("0.00"));
            lblvelocidade.Text = string.Format("{0} MB/s", (e.SpeedInBytes / 1024d / 1024d).ToString("0.00"));

            lblvelocidade.Text = "Fazendo Download...";

        }


        private void HttpDownloader_DownloadCompleted(object sender, EventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                lblStatus.Text = "Download terminado";
            });
        }
    }
}
