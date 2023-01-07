using NAudio.Wave;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Services;
using System;
using System.IO;

namespace PbxHubApi.Helpers
{
    public class SoundFileHelper
    {

        public static byte[] ProcessIncomingAudioData(SoundData soundData)
        {
            try
            {
                var folderName = Path.Combine("StaticFiles", "Sounds");
                var pathToSave = Path.Combine("c:\\", folderName);
                if (Directory.Exists(pathToSave) == false)
                {
                    Directory.CreateDirectory(pathToSave);
                }
                var inputPath = Path.Combine(pathToSave, Guid.NewGuid().ToString("N"));
                var outputPath = Path.Combine(pathToSave, Guid.NewGuid().ToString("N"));

                using (var stream = new FileStream(inputPath, FileMode.Create))
                {
                    stream.Write(soundData.Data);
                    stream.Close();
                }

                var sampleRate = 0;
                var fileType = GetAudioFileType(inputPath);
                switch (fileType)
                {
                    case AudioFileType.Mp3:
                        sampleRate = GetMp3SampleRate(inputPath);
                        if (sampleRate != 8000)
                        {
                            Mp3ToWavWithResample(inputPath, outputPath);
                        }
                        else
                        {
                            Mp3ToWav(inputPath, outputPath);
                        }
                        break;
                    case AudioFileType.Wav:
                        sampleRate = GetWavSampleRate(inputPath);
                        if (sampleRate != 8000)
                        {
                            ReSampleWav(inputPath, outputPath);
                        }
                        else
                        {
                            outputPath = inputPath;
                        }
                        break;
                    default:
                        throw new Exception("FileType Must Be .Mp3 or .Wav");
                }

                var sound = ExtractRawAudioData(outputPath);
                try
                {
                    File.Delete(inputPath);
                    File.Delete(outputPath);
                }
                catch
                {

                }

                return sound;

            }
            catch
            {
                throw;
            }
        }
        public static int Mp3ToWav(string mp3File, string outputFile)
        {
            var ret = 0;
            using (var reader = new Mp3FileReader(mp3File))
            {
                ret = reader.WaveFormat.SampleRate;
                using (WaveStream pcmStream = WaveFormatConversionStream.CreatePcmStream(reader))
                {
                    WaveFileWriter.CreateWaveFile(outputFile, pcmStream);
                }
            }
            return ret;
        }

        public static int GetMp3SampleRate(string mp3File)
        {
            var ret = 0;
            using (var reader = new Mp3FileReader(mp3File))
            {
                ret = reader.WaveFormat.SampleRate;
            }
            return ret;
        }

        public static int GetWavSampleRate(string mp3File)
        {
            var ret = 0;
            using (var reader = new WaveFileReader(mp3File))
            {
                ret = reader.WaveFormat.SampleRate;
            }
            return ret;
        }

        public static void Mp3ToWavWithResample(string mp3File, string outputFile)
        {
            int outRate = 8000;
            using (var reader = new Mp3FileReader(mp3File))
            {
                var outFormat = new WaveFormat(outRate, reader.WaveFormat.Channels);
                using (var resampler = new MediaFoundationResampler(reader, outFormat))
                {
                    // resampler.ResamplerQuality = 60;
                    WaveFileWriter.CreateWaveFile(outputFile, resampler);
                }
            }
        }

        public static void ReSampleWav(string wavFile, string outputFile)
        {
            int outRate = 8000;
            using (var reader = new WaveFileReader(wavFile))
            {
                var outFormat = new WaveFormat(outRate, reader.WaveFormat.Channels);
                using (var resampler = new MediaFoundationResampler(reader, outFormat))
                {
                    // resampler.ResamplerQuality = 60;
                    WaveFileWriter.CreateWaveFile(outputFile, resampler);
                }
            }
        }

        public static AudioFileType GetAudioFileType(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Input file not found");
            }

            byte[] buffer = new byte[4];
            using (var fileStream = new FileStream(filePath, FileMode.Open))
            {
                int bytesRead = fileStream.Read(buffer, 0, buffer.Length);
                if (bytesRead < buffer.Length)
                {
                    throw new Exception("Error reading file");
                }
            }

            
            if (buffer[0] == 82 && buffer[1] == 73 && buffer[2] == 70 && buffer[3] == 70) return AudioFileType.Wav;

            if (buffer[0] == 73 && buffer[1] == 68 && buffer[2] == 51) return AudioFileType.Mp3;

            //ToDo Add more File Types

            return AudioFileType.Unknown;
        }

        public static byte[] ExtractRawAudioData(string wavFilePath)
        {
            // Check if the input file exists
            if (!File.Exists(wavFilePath))
            {
                throw new FileNotFoundException("Input file not found");
            }

            // Create a new WaveFileReader to read the input file
            using (var reader = new WaveFileReader(wavFilePath))
            {
                // Get the total number of bytes in the input file
                long totalBytes = reader.Length;

                // Get the size of the .wav header in bytes
                int headerBytes = 44;

                // Calculate the number of bytes of audio data in the file
                int audioBytes = (int)(totalBytes - headerBytes);

                // Create a buffer to hold the audio data
                byte[] buffer = new byte[audioBytes];

                // Read the audio data from the input file into the buffer
                int bytesRead = reader.Read(buffer, 0, audioBytes);

                // Check that the correct number of bytes was read
                if (bytesRead != audioBytes)
                {
                    throw new Exception("Error reading audio data");
                }

                // Create a new byte array to hold the audio data
                byte[] audioData = new byte[audioBytes];

                // Copy the audio data from the buffer into the audioData array
                Buffer.BlockCopy(buffer, 0, audioData, 0, audioBytes);

                // Return the audio data
                return audioData;
            }
        }
        #region PreviouslyTriedMethods

        //public static byte[] ConvertAudioData(byte[] audioData)
        //{
        //    // Create a new MemoryStream to hold the input audio data
        //    using (var inputStream = new MemoryStream(audioData))
        //    {
        //        // Create a new RawSourceWaveStream to read the input audio data
        //        using (var reader = new RawSourceWaveStream(inputStream, new WaveFormat(44100, 16, 1)))
        //        {
        //            // Create a new MemoryStream to hold the output .wav data
        //            using (var outputStream = new MemoryStream())
        //            {
        //                // Create a new WaveFormat with the desired sample rate and bit depth
        //                var waveFormat = new WaveFormat(8000, 16, 1);

        //                // Create a new WaveFormatConversionStream to convert the audio data to the desired format
        //                using (var conversionStream = new WaveFormatConversionStream(waveFormat, reader))
        //                {
        //                    // Create a new WaveFileWriter to write the output .wav data to the output stream
        //                    using (var writer = new WaveFileWriter(outputStream, waveFormat))
        //                    {
        //                        // Read the audio data from the conversion stream and write it to the output stream
        //                        conversionStream.CopyTo(writer);
        //                    }
        //                }

        //                // Return the output .wav data as a byte array
        //                return outputStream.ToArray();
        //            }
        //        }
        //    }
        //}

        //public static string GetAudioFileTypeOld(byte[] audioData)
        //{
        //    // Check for the .wav file header
        //    if (audioData.Length > 44 &&
        //        audioData[0] == 'R' && audioData[1] == 'I' && audioData[2] == 'F' && audioData[3] == 'F' &&
        //        audioData[8] == 'W' && audioData[9] == 'A' && audioData[10] == 'V' && audioData[11] == 'E')
        //    {
        //        return "wav";
        //    }

        //    // Check for the .mp3 file header
        //    if (audioData.Length > 3 &&
        //        audioData[0] == 0xFF && audioData[1] == 0xFB && audioData[2] == 0xE0)
        //    {
        //        return "mp3";
        //    }

        //    // Check for the .aac file header
        //    if (audioData.Length > 1 &&
        //        audioData[0] == 0xFF && audioData[1] == 0xF9)
        //    {
        //        return "aac";
        //    }

        //    // Check for the .ogg file header
        //    if (audioData.Length > 3 &&
        //        audioData[0] == 'O' && audioData[1] == 'g' && audioData[2] == 'g' && audioData[3] == 'S')
        //    {
        //        return "ogg";
        //    }

        //    // Check for the .flac file header
        //    if (audioData.Length > 4 &&
        //        audioData[0] == 'f' && audioData[1] == 'L' && audioData[2] == 'a' && audioData[3] == 'C')
        //    {
        //        return "flac";
        //    }

        //    // If no known file header was found, return an empty string
        //    return "";
        //}

        //public static byte[] ExtractRawAudioData(string wavFilePath)
        //{
        //    // Check if the input file exists
        //    if (!File.Exists(wavFilePath))
        //    {
        //        throw new FileNotFoundException("Input file not found");
        //    }

        //    // Create a new WaveFileReader to read the input file
        //    using (var reader = new WaveFileReader(wavFilePath))
        //    {
        //        // Read the audio data from the input file into a byte array
        //        return reader.ToArray(); 
        //    }
        //}

        //public static void ConvertAudioFile(string inputFilePath, string outputFilePath)
        //{
        //    // Check if the input file exists
        //    if (!File.Exists(inputFilePath))
        //    {
        //        throw new FileNotFoundException("Input file not found");
        //    }

        //    // Create a new WaveFormat with the desired sample rate and bit depth
        //    var waveFormat = new WaveFormat(8000, 16, 1);

        //    // Read the input file into an AudioFileReader
        //    using (var reader = new AudioFileReader(inputFilePath))
        //    {
        //        // Set the WaveFormat of the output file to the desired format
        //        reader.WaveFormat = waveFormat;

        //        // Create a new WaveFileWriter to write the output file
        //        using (var writer = new WaveFileWriter(outputFilePath, waveFormat))
        //        {
        //            // Read the audio data from the input file and write it to the output file
        //            reader.CopyTo(writer);
        //        }
        //    }
        //}

        //public static void ConvertAudioFile(string inputFilePath, string outputFilePath)
        //{
        //    // Check if the input file exists
        //    if (!File.Exists(inputFilePath))
        //    {
        //        throw new FileNotFoundException("Input file not found");
        //    }

        //    // Create a new WaveFormat with the desired sample rate and bit depth
        //    var waveFormat = new WaveFormat(8000, 16, 1);

        //    // Read the input file into an AudioFileReader
        //    using (var reader = new AudioFileReader(inputFilePath))
        //    {
        //        // Create a WaveFormatConversionStream to convert the audio data to the desired format
        //        using (var conversionStream = new WaveFormatConversionStream(waveFormat, reader))
        //        {
        //            // Create a new WaveFileWriter to write the output file
        //            using (var writer = new WaveFileWriter(outputFilePath, waveFormat))
        //            {
        //                // Read the audio data from the conversion stream and write it to the output file
        //                conversionStream.CopyTo(writer);
        //            }
        //        }
        //    }
        //}
        #endregion
    }

    public enum AudioFileType
    {
        Unknown = 0,
        Mp3 = 1,
        Wav = 2,
        Aac = 3,
        Flac = 4,
        Ogg = 5,
    }
}
