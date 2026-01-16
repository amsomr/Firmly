using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Downloader;

namespace UniversalFirmwareHub.Core.Services
{
    public class DownloadManager : INotifyPropertyChanged
    {
        private readonly DownloadService _downloader;
        private string _status = "Idle";

        public event EventHandler<DownloadProgressChangedEventArgs>? ProgressChanged;
        public event EventHandler<AsyncCompletedEventArgs>? DownloadCompleted;
        public event PropertyChangedEventHandler? PropertyChanged;

        public string Status
        {
            get => _status;
            private set
            {
                _status = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            }
        }

        public DownloadManager()
        {
            var downloadOpt = new DownloadConfiguration
            {
                ChunkCount = 8, // Multi-threaded
                ParallelDownload = true
            };
            _downloader = new DownloadService(downloadOpt);
            
            _downloader.DownloadProgressChanged += OnDownloadProgressChanged;
            _downloader.DownloadFileCompleted += OnDownloadFileCompleted;
        }

        public async Task StartDownloadAsync(string url, string path)
        {
            Status = "Downloading";
            await _downloader.DownloadFileTaskAsync(url, path);
        }

        public void Pause()
        {
            _downloader.Pause();
            Status = "Paused";
        }

        public void Resume()
        {
            _downloader.Resume();
            Status = "Downloading";
        }
        
        public void Cancel()
        {
            _downloader.CancelAsync();
            Status = "Cancelled";
        }

        private void OnDownloadProgressChanged(object? sender, DownloadProgressChangedEventArgs e)
        {
            ProgressChanged?.Invoke(this, e);
        }

        private void OnDownloadFileCompleted(object? sender, AsyncCompletedEventArgs e)
        {
            Status = e.Cancelled ? "Cancelled" : (e.Error != null ? "Error" : "Completed");
            DownloadCompleted?.Invoke(this, e);
        }
    }
}
