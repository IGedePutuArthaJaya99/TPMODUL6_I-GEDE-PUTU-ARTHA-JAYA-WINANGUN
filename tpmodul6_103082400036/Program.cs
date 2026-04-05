using System;
using System.Diagnostics; // Dibutuhkan untuk Debug.Assert

namespace tpmodul6_103082400036
{
    public class SayaTubeVideo
    {
        private int id;
        private string title;
        private int playCount;

        public SayaTubeVideo(string title)
        {
            // Prekondisi: Judul maksimal 100 karakter dan tidak null
            Debug.Assert(title != null && title.Length <= 100, "Judul video maksimal 100 karakter dan tidak berupa null");
            if (title == null || title.Length > 100)
            {
                throw new ArgumentException("Judul video tidak valid.");
            }

            Random rnd = new Random();
            this.id = rnd.Next(10000, 99999);
            this.title = title;
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            // Prekondisi: Input penambahan maksimal 10.000.000 per panggilan
            Debug.Assert(count <= 10000000 && count >= 0, "Input penambahan play count maksimal 10.000.000 dan tidak negatif");
            if (count > 10000000 || count < 0)
            {
                throw new ArgumentOutOfRangeException("Penambahan melebihi batas maksimal.");
            }

            // Keyword checked untuk memastikan tidak terjadi overflow melewati batas Integer
            checked
            {
                playCount += count;
            }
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
            try
            {
                SayaTubeVideo video = new SayaTubeVideo("Tutorial Design By Contract - I Gede Putu Artha Jaya Winangun");

                Console.WriteLine("=== Detail Awal Video ===");
                video.PrintVideoDetails();

                Console.WriteLine("\n=== Menambahkan Play Count Normal ===");
                video.IncreasePlayCount(10000000); // Penambahan
                video.PrintVideoDetails();

                Console.WriteLine("\n=== Menguji Exception & Overflow ===");
                // Menggunakan for loop untuk mempercepat overflow
                for (int i = 0; i < 215; i++)
                {
                    video.IncreasePlayCount(10000000);
                }

                // Baris di bawah ini tidak akan tereksekusi karena program akan melempar exception
                video.PrintVideoDetails();
            }
            catch (OverflowException ex)
            {
       
                Console.WriteLine("Error tertangkap: " + ex.Message + " (Terjadi Overflow pada nilai Play Count!)");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error umum tertangkap: " + ex.Message);
            }
        }
    }
}