namespace Soundboard.Infrastructure.Audio;

using NAudio.Wave;
using Serilog;
using Soundboard.Core.Interfaces;
using Soundboard.Core.Models;

/// <summary>
/// Editor de audio usando NAudio
/// </summary>
public class AudioEditor : IAudioEditor
{
    private readonly ILogger _logger = Log.ForContext<AudioEditor>();

    public event EventHandler<AudioEditEventArgs>? EditStarted;
    public event EventHandler<AudioEditEventArgs>? EditCompleted;
    public event EventHandler<AudioEditErrorEventArgs>? EditError;

    public async Task<bool> TrimAudioAsync(AudioFile audioFile, double startSeconds, double endSeconds, string outputPath)
    {
        return await Task.Run(() =>
        {
            try
            {
                EditStarted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "Trim" });

                if (!File.Exists(audioFile.FilePath))
                    throw new FileNotFoundException($"Archivo no encontrado: {audioFile.FilePath}");

                using var reader = new AudioFileReader(audioFile.FilePath);
                var waveFormat = reader.WaveFormat;
                var startSample = (long)(startSeconds * waveFormat.SampleRate);
                var endSample = (long)(endSeconds * waveFormat.SampleRate);
                var samplesToRead = (int)(endSample - startSample);

                reader.Seek(startSample, SeekOrigin.Begin);
                var buffer = new float[samplesToRead];
                reader.Read(buffer, 0, samplesToRead);

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "");
                using var writer = new WaveFileWriter(outputPath, waveFormat);
                writer.WriteSamples(buffer, 0, samplesToRead);

                _logger.Information("Audio recortado: {OutputPath}", outputPath);
                EditCompleted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "Trim" });
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error recortando audio");
                EditError?.Invoke(this, new AudioEditErrorEventArgs { ErrorMessage = ex.Message, Exception = ex });
                return false;
            }
        });
    }

    public async Task<bool> CutAudioAsync(AudioFile audioFile, double startSeconds, double endSeconds, string outputPath)
    {
        return await TrimAudioAsync(audioFile, startSeconds, endSeconds, outputPath);
    }

    public async Task<bool> ConcatenateAudioAsync(List<AudioFile> audioFiles, string outputPath)
    {
        return await Task.Run(() =>
        {
            try
            {
                if (audioFiles.Count == 0) return false;

                EditStarted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFiles[0], Operation = "Concatenate" });

                using var writer = new WaveFileWriter(outputPath, new WaveFormat(44100, 16, 2));

                foreach (var audioFile in audioFiles)
                {
                    if (!File.Exists(audioFile.FilePath)) continue;

                    using var reader = new AudioFileReader(audioFile.FilePath);
                    var buffer = new float[reader.WaveFormat.SampleRate * reader.WaveFormat.Channels];
                    int samplesRead;
                    while ((samplesRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                        writer.WriteSamples(buffer, 0, samplesRead);
                }

                _logger.Information("Audio concatenado: {OutputPath}", outputPath);
                EditCompleted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFiles[0], Operation = "Concatenate" });
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error concatenando audio");
                EditError?.Invoke(this, new AudioEditErrorEventArgs { ErrorMessage = ex.Message, Exception = ex });
                return false;
            }
        });
    }

    public async Task<bool> NormalizeAudioAsync(AudioFile audioFile, string outputPath)
    {
        return await Task.Run(() =>
        {
            try
            {
                EditStarted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "Normalize" });

                using var reader = new AudioFileReader(audioFile.FilePath);
                var waveFormat = reader.WaveFormat;
                var buffer = new float[(int)reader.Length];
                reader.Read(buffer, 0, (int)reader.Length);

                float maxAmplitude = buffer.Max(Math.Abs);
                if (maxAmplitude > 0)
                {
                    float factor = 0.95f / maxAmplitude;
                    for (int i = 0; i < buffer.Length; i++)
                        buffer[i] *= factor;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "");
                using var writer = new WaveFileWriter(outputPath, waveFormat);
                writer.WriteSamples(buffer, 0, buffer.Length);

                _logger.Information("Audio normalizado: {OutputPath}", outputPath);
                EditCompleted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "Normalize" });
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error normalizando audio");
                EditError?.Invoke(this, new AudioEditErrorEventArgs { ErrorMessage = ex.Message, Exception = ex });
                return false;
            }
        });
    }

    public async Task<bool> ApplyFadeInAsync(AudioFile audioFile, double durationSeconds, string outputPath)
    {
        return await Task.Run(() =>
        {
            try
            {
                EditStarted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "FadeIn" });

                using var reader = new AudioFileReader(audioFile.FilePath);
                var waveFormat = reader.WaveFormat;
                var fadeSamples = (int)(durationSeconds * waveFormat.SampleRate);
                var buffer = new float[(int)reader.Length];
                reader.Read(buffer, 0, (int)reader.Length);

                for (int i = 0; i < fadeSamples && i < buffer.Length; i++)
                {
                    float factor = (float)i / fadeSamples;
                    buffer[i] *= factor;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "");
                using var writer = new WaveFileWriter(outputPath, waveFormat);
                writer.WriteSamples(buffer, 0, buffer.Length);

                _logger.Information("Fade in aplicado: {OutputPath}", outputPath);
                EditCompleted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "FadeIn" });
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error aplicando fade in");
                EditError?.Invoke(this, new AudioEditErrorEventArgs { ErrorMessage = ex.Message, Exception = ex });
                return false;
            }
        });
    }

    public async Task<bool> ApplyFadeOutAsync(AudioFile audioFile, double durationSeconds, string outputPath)
    {
        return await Task.Run(() =>
        {
            try
            {
                EditStarted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "FadeOut" });

                using var reader = new AudioFileReader(audioFile.FilePath);
                var waveFormat = reader.WaveFormat;
                var fadeSamples = (int)(durationSeconds * waveFormat.SampleRate);
                var buffer = new float[(int)reader.Length];
                reader.Read(buffer, 0, (int)reader.Length);

                var startFade = buffer.Length - fadeSamples;
                for (int i = 0; i < fadeSamples && startFade + i < buffer.Length; i++)
                {
                    float factor = 1f - ((float)i / fadeSamples);
                    buffer[startFade + i] *= factor;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "");
                using var writer = new WaveFileWriter(outputPath, waveFormat);
                writer.WriteSamples(buffer, 0, buffer.Length);

                _logger.Information("Fade out aplicado: {OutputPath}", outputPath);
                EditCompleted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "FadeOut" });
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error aplicando fade out");
                EditError?.Invoke(this, new AudioEditErrorEventArgs { ErrorMessage = ex.Message, Exception = ex });
                return false;
            }
        });
    }

    public async Task<bool> ConvertFormatAsync(AudioFile audioFile, string newFormat, string outputPath)
    {
        return await Task.Run(() =>
        {
            try
            {
                EditStarted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "Convert" });

                using var reader = new AudioFileReader(audioFile.FilePath);
                var waveFormat = reader.WaveFormat;
                var buffer = new float[(int)reader.Length];
                reader.Read(buffer, 0, (int)reader.Length);

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "");
                using var writer = new WaveFileWriter(outputPath, waveFormat);
                writer.WriteSamples(buffer, 0, buffer.Length);

                _logger.Information("Audio convertido: {OutputPath}", outputPath);
                EditCompleted?.Invoke(this, new AudioEditEventArgs { AudioFile = audioFile, Operation = "Convert" });
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error convirtiendo formato");
                EditError?.Invoke(this, new AudioEditErrorEventArgs { ErrorMessage = ex.Message, Exception = ex });
                return false;
            }
        });
    }

    public async Task<byte[]> GetWaveformDataAsync(AudioFile audioFile, int width = 512, int height = 100)
    {
        return await Task.Run(() => Array.Empty<byte>());
    }

    public async Task<AudioFileInfo?> GetAudioInfoAsync(string filePath)
    {
        return await Task.Run(() =>
        {
            try
            {
                if (!File.Exists(filePath)) return null;

                using var reader = new AudioFileReader(filePath);
                var waveFormat = reader.WaveFormat;

                return new AudioFileInfo
                {
                    DurationSeconds = reader.TotalTime.TotalSeconds,
                    SampleRate = waveFormat.SampleRate,
                    Channels = waveFormat.Channels,
                    BitsPerSample = waveFormat.BitsPerSample,
                    Bitrate = (waveFormat.SampleRate * waveFormat.BitsPerSample * waveFormat.Channels) / 1000,
                    Format = Path.GetExtension(filePath).ToUpper()
                };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error extrayendo información de audio");
                return null;
            }
        });
    }
}