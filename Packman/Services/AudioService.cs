using System;
using System.IO;
using NAudio.Wave;

namespace Packman.Services
{
    public class AudioService : IDisposable
    {
        private IWavePlayer? outputDevice;
        private AudioFileReader? audioFile;

        private readonly string baseDirectory = AppContext.BaseDirectory;

        public void PlayBackgroundMusic(string relativeFilePath, bool loop = true)
        {
            Stop();

            var fullPath = Path.Combine(baseDirectory, relativeFilePath);

            if (!File.Exists(fullPath))
            {
                Console.WriteLine($"Archivo de audio no encontrado: {fullPath}");
                return;
            }

            outputDevice = new WaveOutEvent();
            audioFile = new AudioFileReader(fullPath);

            if (loop)
            {
                var loopStream = new LoopStream(audioFile);
                outputDevice.Init(loopStream);
            }
            else
            {
                outputDevice.Init(audioFile);
            }

            outputDevice.Play();
        }

        public void Stop()
        {
            outputDevice?.Stop();
            outputDevice?.Dispose();
            audioFile?.Dispose();
            outputDevice = null;
            audioFile = null;
        }

        public void Dispose()
        {
            Stop();
        }
    }

    public class LoopStream : WaveStream
    {
        private readonly WaveStream sourceStream;

        public LoopStream(WaveStream source)
        {
            sourceStream = source;
        }

        public override WaveFormat WaveFormat => sourceStream.WaveFormat;
        public override long Length => long.MaxValue;
        public override long Position
        {
            get => sourceStream.Position;
            set => sourceStream.Position = value;
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int totalBytesRead = 0;

            while (totalBytesRead < count)
            {
                int bytesRead = sourceStream.Read(buffer, offset + totalBytesRead, count - totalBytesRead);
                if (bytesRead == 0)
                {
                    sourceStream.Position = 0;
                }
                totalBytesRead += bytesRead;
            }

            return totalBytesRead;
        }
    }
}

