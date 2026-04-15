using System;
using System.Threading;
using System.Threading.Tasks;
using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

namespace MyNamespace
{
    class Program
    {
        static SemaphoreSlim _semaSlim = new SemaphoreSlim(3);
        static CancellationTokenSource source = new CancellationTokenSource();
        static CancellationToken token = source.Token;

        static async Task Download(string url)
        {
            Console.WriteLine($"Waiting: {url}");

            await _semaSlim.WaitAsync();

            try
            {
                Console.WriteLine($"Start: {url}");

                var youtube = new YoutubeClient();

                var video = await youtube.Videos.GetAsync(url);
                var manifest = await youtube.Videos.Streams.GetManifestAsync(url);

                var stream = manifest.GetMuxedStreams().GetWithHighestVideoQuality();

                string path = @"C:\Users\UM535QE\OneDrive - ITM STEP MMC\Desktop\Nureli\" +
                              (video.Title ?? "video") + ".mp4";

                await youtube.Videos.Streams.DownloadAsync(
                    stream,
                    path,
                    null,
                    token
                );

                Console.WriteLine($"Finished: {url}");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Stopped: {url}");
            }
            catch
            {
                Console.WriteLine($"Error: {url}");
            }
            finally
            {
                _semaSlim.Release();
            }
        }

        static void Main(string[] args)
        {
            while (true)
            {
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input == "stopall")
                {
                    source.Cancel();
                    source = new CancellationTokenSource();
                    token = source.Token;

                    Console.WriteLine("All stopped");
                    continue;
                }

                Task.Run(() => Download(input));
            }
        }
    }
}