using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace Wecker
{

       internal static class Wecker
    {
        public static bool beep = false;

        public static void WeckerKliengelt(TimeSpan date)
        {
            SoundPlayer player = new SoundPlayer("alarm.wav"); // Datei muss existieren

            while (!beep)
            {
                if (date.ToString() == DateTime.Now.ToLongTimeString())
                {
                    beep = true;
                    Console.WriteLine("Wecker kliengelt!");

                    player.PlayLooping(); // Dauerschleife

                    Console.WriteLine("Drücke eine Taste, um zu stoppen...");
                    Console.ReadKey();

                    player.Stop();
                    //Console.Beep(4000, 3000);

                }

            }

        }


    }
}
