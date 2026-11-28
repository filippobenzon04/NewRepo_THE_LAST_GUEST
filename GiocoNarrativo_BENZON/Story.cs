using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace GiocoNarrativo_BENZON
{
    internal class Story
    {

        public void startStory()
        {
            Console.WriteLine();
            int i = 0;
            while (i < 100)
            {
                Console.Write("-");
                i++;
            }

            Console.WriteLine("\n\nNuova Pratita ");

            Console.WriteLine("\nLa pioggia cade incessantemente.\nMike parcheggia davanti a un enorme cancello arrugginito.\n" +
                "Davanti a lui si erge una villa che sembra abbandonata da decenni.\n" +
                "Il cancello è socchiuso.\n");

            Console.ReadKey(true);
            Dialogs("Mike", 0.1);
            Console.ReadKey(true);

            Console.WriteLine("\nMike raggiunge la porta d'ingresso. È aperta.\n" +
                "Lui Entra.\n" +
                "Un telefono fisso comincia a squillare.\n");

            Console.ReadKey(true);
            Dialogs("Mike", 0.2);
            Console.ReadKey(true);

            Console.WriteLine("\nDavanti a lui ci sono IL TELEFONO e una VECCHIA FOTOGRAFIA appoggiata su un mobile.\n");

            Console.ReadKey(true);
            Console.WriteLine("COSA VUOI FARE ?\n\n" +
                "1) Rispondere al telefono.\n" +
                "2) Osservare attentamente la fotografia.\n");

            Mike M = new Mike();
            M.MikeControls();

        }

        public void startStoryA1()
        {
            Console.WriteLine("\n--> 1.Rispondi al telefono");

            Console.WriteLine("\nMike solleva la cornetta.\n");

            Console.ReadKey(true);
            Dialogs("Emily", 1.1);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Mike", 1.2);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 1.3);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Mike", 1.4);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 1.5);
            Console.ReadKey(true);

            Console.WriteLine("\n \u001b[3m* Silenzio *\u001b[0m \n");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.ReadKey(true);
            Dialogs("Mike", 1.6);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 1.7);
            Console.ReadKey(true);
            
            Console.WriteLine("\nLa telefonata termina.\n");
            Console.ReadKey(true);
            Console.WriteLine("Mike rimane immobile.\n");
            Console.ReadKey(true);

            Console.WriteLine("COSA VUOI FARE ?\n\n" +
                "1) Seguire la voce e cercare la cantina.\n" +
                "2) Riagganciare e cercare un'uscita dalla villa.\n");
        }

        public void startStoryA2()
        {
            Console.WriteLine("\n--> 2.Osservi la fotografia");

            Console.WriteLine("\nMike prende la fotografia.\n");

            Console.WriteLine("Nella fotografia compaiono una donna e due bambini.\n" +
                "Mike riconosce immediatamente il proprio volto.\n" +
                "Accanto a lui c'è una bambina.\n" +
                "Sul retro della fotografia è scritto:\n");

            Console.WriteLine("\u001b[3m«Daniel ed Emily. Estate 2016. La famiglia Blackwood.»\u001b[0m\n");
            Console.ForegroundColor = ConsoleColor.Red;

            Console.ReadKey(true);
            Dialogs("Mike", 1.8);
            Console.ReadKey(true);

            Console.WriteLine("\nMike gira nuovamente la fotografia.\n" +
                "Sul retro, sotto la scritta, nota una frase incisa con una penna:\n");

            Console.ReadKey(true);
            Console.WriteLine("  \u001b[3m«Non aprire mai la porta dopo mezzanotte.»\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ReadKey(true);

            Console.WriteLine("COSA VUOI FARE ?\n\n" +
                "1) Conservare la fotografia.\n" +
                "2) Lasciare la fotografia e proseguire.\n");
        }


        public virtual void startStoryB_1ilCorridoio()
        {

            Console.WriteLine("\nSono le 23:41");
            Console.ReadKey(true);

            Console.WriteLine("\nMike raggiunge un lungo corridoio.\n" +
                "Alla sua sinistra si trova una porta che conduce al piano superiore\n" +
                "Alla sua destra, una scala scende verso una porta di legno massiccio.\n");

            Console.ReadKey(true);
            Console.WriteLine("Dalla porta inferiore provengono tre colpi.\n");
            Console.ReadKey(true);

            Console.WriteLine("\u001b[3m* Toc Toc Toc *\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;

            Console.ReadKey(true);
            Dialogs("Emily", 1.1);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Mike", 2.1);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 2.2);
            Console.ReadKey(true);

            Console.WriteLine("\nImprovvisamente, una voce maschile proviene dal piano superiore.\n");

            Console.ReadKey(true);
            Dialogs("???", 2.3);
            Console.ReadKey(true);

            Console.WriteLine();
            Console.WriteLine("COSA VUOI FARE ?\n\n" +
                "1) Scendere verso la cantina.\n" +
                "2) Salire al piano superiore.\n");

        }

        public void Dialogs(string nome, double dialogo)
        {
            Console.Write($"  {nome}: ");

            switch (dialogo)
            {
                case 0.1:
                    Console.WriteLine("«Che posto assurdo... Chi diavolo mi ha mandato qui?»");
                    break;
                case 0.2:
                    Console.WriteLine("«Ma certo... perché non dovrebbe esserci anche un telefono?»");
                    break;
                case 1.1:
                    Console.WriteLine("«Mike...?»");
                    break;
                case 1.2:
                    Console.WriteLine("«Chi parla?»");
                    break;
                case 1.3:
                    Console.WriteLine("«Sei finalmente tornato...»");
                    break;
                case 1.4:
                    Console.WriteLine("«Chi sei? Come conosci il mio nome?»");
                    break;
                case 1.5:
                    Console.WriteLine("«Non fare finta di non ricordare. Mi avevi promesso che saresti tornato a prendermi.»");
                    break;
                case 1.6:
                    Console.WriteLine("«Emily...?»");
                    break;
                case 1.7:
                    Console.WriteLine("«La porta della cantina è ancora chiusa. Ho freddo, Mike.»");
                    break;
                case 1.8:
                    Console.WriteLine("«No... non è possibile.»");
                    break;
                case 2.1:
                    Console.WriteLine("Emily, sei davvero tu ??");
                    break;
                case 2.2:
                    Console.WriteLine("«Aprimi... ti prego.»");
                    break;
                case 2.3:
                    Console.WriteLine("«Non ascoltarla.»");
                    break;
            }


        }



    }
}
