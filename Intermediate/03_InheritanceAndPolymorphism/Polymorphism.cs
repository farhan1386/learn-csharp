using System;
using System.Collections.Generic;

namespace Intermediate._03_InheritanceAndPolymorphism
{
    public class Polymorphism
    {
        public static void Run()
        {
            List<MediaFile> userPlaylist =
            [
                new VideoFile { Title = "C# OOP Tutorial", VideoResolution = "1080p" },
                new AudioFile { Title = "Lo-Fi Beats for Coding", BitrateKbps = 320 }
            ];

            Console.WriteLine("--- Starting Media Playlist --- \n");

            foreach (var media in userPlaylist)
            {
                media.Play();
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }

    public class MediaFile
    {
        public required string Title { get; set; }

        public virtual void Play()
        {
            Console.WriteLine($"[Media System] Opening generic media link for: {Title}");
        }
    }

    public class VideoFile : MediaFile
    {
        public required string VideoResolution { get; set; }

        public override void Play()
        {
            Console.WriteLine("[Video Engine] Initializing hardware decoding pipeline...");
            Console.WriteLine($"[Playing Video] \"{Title}\" rendering smoothly at {VideoResolution}.");
        }
    }

    public class AudioFile : MediaFile
    {
        public int BitrateKbps { get; set; }

        public override void Play()
        {
            Console.WriteLine("[Audio Engine] Buffering clean audio stream track...");
            Console.WriteLine($"[Playing Audio] \"{Title}\" streaming crisp output at {BitrateKbps} kbps.");
        }
    }
}