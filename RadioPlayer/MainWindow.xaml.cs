using NAudio.Wave;
using System;
using System.Windows;

namespace RadioPlayer
{
    public partial class MainWindow : Window
    {
        private WaveOutEvent outputDevice;
        private MediaFoundationReader mediaReader;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            string url = UrlTextBox.Text.Trim();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Введите ссылку на поток.");
                return;
            }

            try
            {
                StopPlayback();

                mediaReader = new MediaFoundationReader(url);
                outputDevice = new WaveOutEvent();
                outputDevice.Init(mediaReader);
                outputDevice.Play();

                StartButton.IsEnabled = false;
                StopButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка воспроизведения: {ex.Message}");
                StopPlayback();
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            StopPlayback();
            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;
        }

        private void StopPlayback()
        {
            outputDevice?.Stop();
            outputDevice?.Dispose();
            outputDevice = null;

            mediaReader?.Dispose();
            mediaReader = null;
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            StopPlayback();
        }
    }
}