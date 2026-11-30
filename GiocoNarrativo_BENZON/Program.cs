using System;
using System.ComponentModel.Design;
using System.Security.AccessControl;
using System.Threading.Channels;

namespace GiocoNarrativo_BENZON
{
    internal class Program
    {
        static void Main()
        {
            int rigiocare;

            Console.ForegroundColor = ConsoleColor.Red;

            Intro inizio = new Intro();
            inizio.Title();
            inizio.startIntro();

            Console.Write("\x1b[2J\x1b[3J\x1b[H");
            Console.Clear();

            inizio.Title();

            Mike M = new Mike();
            Story racconto = new Story(M);
            racconto.startStoryA();

            Console.Write("Vuoi rigiocare?\n" +
                "1) SI\n" +
                "2) NO\n");
            Console.WriteLine();

            while (!int.TryParse(Console.ReadLine(), out rigiocare) && rigiocare != 1 && rigiocare != 2)
            {
                Console.WriteLine("\nDigita 1 oppure 2:");
            }

            if (rigiocare == 1)
            {
                Console.Write("\x1b[2J\x1b[3J\x1b[H");
                Console.Clear();

                inizio.Title();
                racconto.startStoryA();
            }
            else
            {
                Console.WriteLine("\nGrazie per aver giocato!! :D");
                return;
            }


        }
    }
}
