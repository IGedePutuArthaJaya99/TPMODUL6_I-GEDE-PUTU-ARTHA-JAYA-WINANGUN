using System;

namespace tpmodul6_103082400036
{
    public class SayaTubeVideo
    {
        private int id;
        private string title;
        private int playCount;

        public SayaTubeVideo(string title)
        {
            // Generate id random 5 digit
            Random rnd = new Random();
            this.id = rnd.Next(10000, 99999);
            this.title = title;
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            playCount += count;
        }

        public void PrintVideoDetails()
        {
            Console.WriteLine($"ID Video: {id}");
            Console.WriteLine($"Judul Video: {title}");
            Console.WriteLine($"Play Count: {playCount}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            SayaTubeVideo video = new SayaTubeVideo("Tutorial Design By Contract - I Gede Putu Artha Jaya Winangun");

        
            video.IncreasePlayCount(1);
            video.PrintVideoDetails();
        }
    }
}