using System;
using System.Collections.Generic;
using System.Text;

namespace GiocoNarrativo_BENZON
{
    class Intro
    {
        public void Title()
        {
            Console.Write("\n  †                                             †\n" +
                          "    ████████╗██╗  ██╗███████╗\n" +
                          "    ╚══██╔══╝██║  ██║██╔════╝\n" +
                          "       ██║   ███████║█████╗\n" +
                          "       ██║   ██╔══██║██╔══╝\n" +
                          "       ██║   ██║  ██║███████╗\n" +
                          "       ╚═╝   ╚═╝  ╚═╝╚══════╝\n" +
                          "    ██╗      █████╗ ███████╗████████╗\n" +
                          "    ██║     ██╔══██╗██╔════╝╚══██╔══╝\n" +
                          "    ██║     ███████║███████╗   ██║\n" +
                          "    ██║     ██╔══██║╚════██║   ██║\n" +
                          "    ███████╗██║  ██║███████║   ██║\n" +
                          "    ╚══════╝╚═╝  ╚═╝╚══════╝   ╚═╝\n" +
                          "     ██████╗ ██╗   ██╗███████╗███████╗████████╗\n" +
                          "    ██╔════╝ ██║   ██║██╔════╝██╔════╝╚══██╔══╝\n" +
                          "    ██║  ███╗██║   ██║█████╗  ███████╗   ██║\n" +
                          "    ██║   ██║██║   ██║██╔══╝  ╚════██║   ██║\n" +
                          "    ╚██████╔╝╚██████╔╝███████╗███████║   ██║\n" +
                          "     ╚═════╝  ╚═════╝ ╚══════╝╚══════╝   ╚═╝\n " +
                          " †                                             †\n" +
                          "\n      †  SOME DOORS SHOULD NEVER BE OPENED  †\n\n");
        }
        public void startIntro()
        {

            Console.WriteLine("-> PREMI UN TASTO PER CONTINUARE...\n");

            Console.ReadKey(true);

            Console.WriteLine("\nMike, ragazzo di 24 anni, riceve una lettera anonima che lo invita a raggiungere\n" +
                  "una vecchia villa chiamata Blackwood Manor.\n" +
                  "La lettera contiene soltanto una frase:\n");

            Console.WriteLine("  \u001b[3m«Sono passati dieci anni. È arrivato il momento di tornare a casa.»\u001b[0m\n");
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Mike non ricorda di aver mai visitato quella villa.\n" +
                  "Tuttavia, appena arriva davanti al cancello, prova una sensazione inspiegabile di familiarità.\n" +
                  "La porta d'ingresso è aperta.\n" +
                  "All'interno trova un telefono fisso, una fotografia di famiglia e un orologio fermo sulle 23:47.\n" +
                  "Quando il telefono squilla, una voce femminile strozzata pronuncia il suo nome.\n" +
                  "Da quel momento Mike dovrà decidere se scoprire cosa è realmente successo quella notte\n" +
                  "oppure cercare una via di fuga...\n");

            Console.ReadKey(true);

            Console.WriteLine("-> Il gioco che stai per giocare è un gioco narrativo a scelte multiple, gli unici comandi\n" +
                "   che devi conoscere sono i tasti 1 e 2.\n" +
                "   In base alle tue scelte, sarai in grado di decidere le sorti dell'intera partita.\"\n" +
                "   Quindi sii consapevole delle tue scelte.\n" +
                "   Buon divertimento!");

            Console.WriteLine("\n-> PREMI UN TASTO PER INIZIARE UNA PARTITA...\n");
            Console.ReadKey(true);
        }

    }
}
