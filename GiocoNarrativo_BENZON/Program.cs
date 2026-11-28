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
            Console.ForegroundColor = ConsoleColor.Red;
            
            Intro inizio = new Intro();
            inizio.Title();
            inizio.startIntro();

            Console.Write("\x1b[2J\x1b[3J\x1b[H");     
            Console.Clear();    

            inizio.Title();         

            Story racconto = new Story();
            racconto.startStory();

        } 
    }
}
