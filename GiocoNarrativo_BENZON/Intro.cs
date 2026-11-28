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
                  "La lettera contiene soltanto una frase:\n\n");

            Console.WriteLine("  \u001b[3m«Sono passati dieci anni. È arrivato il momento di tornare a casa.»\u001b[0m\n");
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("\nMike non ricorda di aver mai visitato quella villa.\n" +
                  "Tuttavia, appena arriva davanti al cancello, prova una sensazione inspiegabile di familiarità.\n" +
                  "La porta d'ingresso è aperta.\n" +
                  "All'interno trova un telefono fisso, una fotografia di famiglia e un orologio fermo sulle 23:47.\n" +
                  "Quando il telefono squilla, una voce femminile strozzata pronuncia il suo nome.\n" +
                  "È sua sorella Emily.\n" +
                  "Il problema è che Emily è morta dieci anni prima.\n" +
                  "Da quel momento Daniel dovrà decidere se scoprire cosa è realmente successo quella notte\n" +
                  "oppure cercare una via di fuga...\n");

            Console.WriteLine("\n-> PREMI UN TASTO PER INIZIARE UNA PARTITA...\n");
            Console.ReadKey(true);
        }

    }
}
