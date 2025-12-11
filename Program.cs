using System.Globalization;
using System.Media;
using System.Net.NetworkInformation;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Wecker
{
    internal class Program
    {
         

        public static string eingabe; 
        static void Main(string[] args)
        {

            Console.WriteLine("Geben Sie die Uhrzeit im Format \"HH:MM:SS\" an: ");
            eingabe = Console.ReadLine();
           
            
            if (TimeSpan.TryParse(eingabe, out TimeSpan zeit))
            {
               // Console.WriteLine(zeit);
                Wecker.WeckerKliengelt(zeit);
            }
            else
            {
                Console.WriteLine("Falsches Format! Bitte verwenden Sie HH:MM:SS (z. B. 14:35:22).");
            }
           
        }
    }
}
