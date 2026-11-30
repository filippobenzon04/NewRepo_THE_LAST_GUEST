using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Authentication.ExtendedProtection;
using System.Text;

namespace GiocoNarrativo_BENZON
{
    internal class Story
    {
        private Mike M;

        public Story(Mike mike)
        {
            M = mike;
        }

        public void startStoryA()
        {

            Console.WriteLine();
            int i = 0;
            while (i < 100)
            {
                Console.Write("-");
                i++;
            }

            Console.WriteLine("\n\n--> Nuova Pratita ");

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

            M.MikeControls(1,this);

        }

        public void startStoryB_1()
        {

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


            M.MikeControls(21,this);
        }

        public void startStoryB_2()
        {
            
            Console.WriteLine("\nMike prende la fotografia.\n");

            Console.WriteLine("Nella fotografia compaiono una donna e due bambini.\n" +
                "Mike riconosce immediatamente il proprio volto.\n" +
                "Accanto a lui c'è una bambina.\n" +
                "Sul retro della fotografia è scritto:\n");

            Console.WriteLine("  \u001b[3m«Mike ed Emily. Estate 2016. La famiglia Blackwood.»\u001b[0m\n");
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


            M.MikeControls(22, this);
        }


        public void startStoryC_ilCorridoio()
        {
            Console.WriteLine("\nSono le 23:41");
            Console.ReadKey(true);

            Console.WriteLine("\nMike raggiunge un lungo corridoio.\n" +
                "Alla sua sinistra si trova una porta che conduce al piano superiore\n" +
                "Alla sua destra, una scala scende verso una porta di legno massiccio.\n");

            Console.ReadKey(true);
            Console.WriteLine("Dalla porta inferiore provengono tre colpi.\n");
            Console.ReadKey(true);

            Console.WriteLine(" \u001b[3m* Toc Toc Toc *\u001b[0m \n");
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

            M.MikeControls(3, this);

        }

        public void startStoryD_1()
        {
            Console.WriteLine("\nMike scende lentamente le scale.\n");
            Console.ReadKey(true);

            Console.WriteLine("All'interno trova una piccola stanza con un tavolo, una sedia \n" +
                "e un vecchio registratore.\n");
            
            Console.ReadKey(true);
            Dialogs("Emily", 3.1);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Mike", 3.2);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 3.3);
            Console.ReadKey(true);

            Console.WriteLine("\nMike accende il registratore.\n");

            Console.ReadKey(true);
            Dialogs("Registrazione della Madre", 3.4);
            Console.ReadKey(true);

            Console.WriteLine("\n  \u001b[3m* Rumore di interferenza *\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;

            Console.ReadKey(true);
            Dialogs("Registrazione della Madre", 3.5);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Mike", 3.6);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Registrazione della Madre", 3.7);
            Console.ReadKey(true);

            Console.WriteLine("\n  \u001b[3m* Il registratore si spegne *\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ReadKey(true);

            Console.WriteLine("COSA VUOI FARE ?\n\n" +
                "1) Ammettere la propria responsabilità e chiedere perdono a Emily.\n" +
                "2) Rifiutare la registrazione e sostenere che sia tutto falso.\n");


            M.MikeControls(41, this);

        }

        public void startStoryD_2()
        {
            Console.WriteLine("\nMike entra in una vecchia camera da letto.\n" +
                "Ci sono giocattoli, disegni e un piccolo letto.\n" +
                "Sul comodino trova una lettera.\n");

            Console.ReadKey(true);
            Console.WriteLine("La lettera è indirizzata a Mike ed è firmata da sua madre.");
            Console.ReadKey(true);

            Console.WriteLine("\n  \u001b[3m«Mike, so che non ricordi nulla.\n" +
                "  Ho cercato di proteggerti, ma non posso più continuare a mentire.\n" +
                "  Emily non è scomparsa.\n" +
                "  È morta quella notte e tu eri l'unico che poteva salvarla.»\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ReadKey(true);

            Console.WriteLine("Mike lascia cadere la lettera.\n");

            Console.ReadKey(true);
            Dialogs("Mike", 3.8);
            Console.ReadKey(true);

            Console.WriteLine("\nUna risata infantile proviene dall'armadio.\n");

            Console.ReadKey(true);
            Dialogs("Emily", 3.9);
            Console.ReadKey(true);

            Console.WriteLine();
            Console.WriteLine("COSA VUOI FARE ?\n\n" +
                "1) Aprire l'armadio\n" +
                "2) Ignorare la voce e cercare un'altra via d'uscita.\n");

            M.MikeControls(42, this);
        }

        // 1.Ti confessi e chiedi perdono a Emily --> Scena finale


        // 2.Lasci perdere, sono solo frottole... --> Scena finale


        // 1.Apri l'armadietto
        public void startStoryF_1()
        {
            Console.WriteLine("\nMike apre lentamente l'armadio.\n" +
                "All'interno non c'è nessuno.\n" +
                "Soltanto una bambola con una fotografia legata al collo.\n");

            Console.ReadKey(true);
            Console.WriteLine("Nella fotografia, Mike ed Emily sono davanti alla porta della cantina.\n");
            Console.ReadKey(true);

            Console.WriteLine("Sul retro è scritto:");
            Console.ReadKey(true);

            Console.WriteLine("\n  \u001b[3m«La prossima volta non lasciarmi sola.»\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ReadKey(true);
            startStoryScenaFinale();
        }

        // 2.Ignori la voce e crechi di fuggire!!
        public void startStoryF_2()
        {
            Console.WriteLine("\nMike sente tre colpi provenire dall'interno dell'armadio.\n" +
                "Ma si voltò per cercare una via di fuga.");
            Console.ReadKey(true);
            startStoryScenaFinale();
        }

        public void startStoryScenaFinale()
        {
            Console.WriteLine("\nMike torna nell'atrio\nL'orologio senga le 23:58\n");
            Console.ReadKey(true);

            Console.WriteLine("La porta d'ingresso è ancora lì, ma adesso è completamente bloccata.\n");
            Console.ReadKey(true);

            Console.WriteLine("Una figura appare in fondo al corridoio.\n");
            Console.ReadKey(true);
            
            Console.WriteLine("È alta, immobile e completamente nera.\n");

            Console.ReadKey(true);
            Dialogs("Mike", 4.1);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("???", 4.2);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Mike", 4.3);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("???", 4.4);
            Console.ReadKey(true);

            Console.WriteLine("\n  \u001b[3m* La figura si avvicina *\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;

            Console.ReadKey(true);
            Dialogs("???", 4.5);
            Console.ReadKey(true);

            Console.WriteLine("\n");
            Console.WriteLine("† SCELTA FINALE † - COSA VUOI FARE ?\n\n" +
                "1) Confessare tutto e chiedere perdono.\n" +
                "2) Accettare di rimanere nella villa per sempre.\n" +
                "3) Distruggere la fotografia e cercare di scappare.\n");

            M.MikeControls(100, this);

        }

        public void EndStory1()
        {
            Console.WriteLine("\nMike si inginocchia.\n");

            Console.ReadKey(true);
            Dialogs("Mike", 5.1);
            Console.ReadKey(true);

            Console.WriteLine("\n  \u001b[3m* La figura si immobilizza *\u001b[0m \n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ReadKey(true);

            Console.WriteLine("Dal corridoio emerge il fantasma di Emily.\n" +
                "Questa volta non sembra spaventosa.\n");

            Console.ReadKey(true);
            Dialogs("Emily", 5.2);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Mike", 5.3);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 5.4);
            Console.ReadKey(true);

            Console.WriteLine("\nEmily sorride. La figura nera scompare lentamente.\n");
            Console.ReadKey(true);

            Console.WriteLine("La porta d'ingresso si apre.\n");
            Console.ReadKey(true);

            Console.WriteLine("Mike esce dalla villa. La pioggia è cessata.\n" +
                "Per la prima volta dopo dieci anni, riesce a ricordare tutto.\n");

            Console.ReadKey(true);
            Console.WriteLine("Sul cancello trova un ultimo biglietto.");

            Console.ReadKey(true);
            Console.WriteLine("\n  \u001b[3m«Adesso puoi andare.»\u001b[0m");
            Console.ForegroundColor = ConsoleColor.Red;

            Console.ReadKey(true);
            Console.WriteLine("\n ♥ FINE ♥ \n");
            Console.ReadKey(true);
            return;

        }
        public void EndStory2()
        {
            Console.WriteLine("\nMike osserva la figura\n");

            Console.ReadKey(true);
            Dialogs("Mike", 6.1);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("???", 6.2);
            Console.ReadKey(true);

            Console.WriteLine("\nLe luci si spengono.\n");
            Console.ReadKey(true);

            Console.WriteLine("Quando tornano, Mike si trova seduto al tavolo dell'atrio.\n");
            Console.ReadKey(true);

            Console.WriteLine("Davanti a lui c'è una nuova fotografia di famiglia.\n");
            Console.ReadKey(true);

            Console.WriteLine("La madre, Emily e Mike.\n");
            Console.ReadKey(true);

            Console.WriteLine("Ma qualcosa non va.\n");
            Console.ReadKey(true);

            Console.WriteLine("Il volto di Mike è completamente nero.\n");

            Console.ReadKey(true);
            Dialogs("Emily", 6.3);
            Console.ReadKey(true);

            Console.WriteLine("\nIl telefono squilla.\n");
            Console.ReadKey(true);

            Console.WriteLine("Una nuova voce risponde dall'altra parte.\n");

            Console.ReadKey(true);
            Dialogs("Sconosciuto", 6.4);
            Console.ReadKey(true);

            Console.WriteLine("\nMike solleva lentamente la cornetta, avente una faccia senza volto.\n");

            Console.ReadKey(true);
            Dialogs("Mike", 6.5);
            Console.ReadKey(true);

            Console.WriteLine("\n † FINE † \n");
            Console.ReadKey(true);
            return;
        }
        public void EndStory3()
        {
            Console.WriteLine("\nMike vuole scappare, inizia a correre\n");

            Console.ReadKey(true);
            Dialogs("Mike", 7.1);
            Console.ReadKey(true);

            Console.WriteLine("\nLa figura emette un urlo assordante.\n");
            Console.ReadKey(true);

            Console.WriteLine("Le luci esplodono. La porta d'ingresso si spalanca.\n");
            Console.ReadKey(true);

            Console.WriteLine("Mike corre fuori dalla villa e raggiunge la macchina.\n");
            Console.ReadKey(true);

            Console.WriteLine("Dopo alcuni minuti, Mike raggiunge la strada principale.\n");
            Console.ReadKey(true);

            Console.WriteLine("Il telefono squilla.\n");
            Console.ReadKey(true);

            Console.WriteLine("È un numero sconosciuto.\n");
            Console.ReadKey(true);

            Console.WriteLine("Mike risponde.\n");

            Console.ReadKey(true);
            Dialogs("Emily", 1.1);
            Console.ReadKey(true);

            Console.WriteLine("\nMike inchioda\n");

            Console.ReadKey(true);
            Dialogs("Mike", 7.2);
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 7.3);
            Console.ReadKey(true);

            Console.WriteLine("\nLo specchietto retrovisore centrale si oscura.\n");
            Console.ReadKey(true);

            Console.WriteLine("Una figura è seduta sul sedile posteriore.");
            Console.ReadKey(true);

            Console.WriteLine();
            Dialogs("Emily", 7.4);
            Console.ReadKey(true);

            Console.WriteLine("\nMike svenne dalla paura e non si risvegliò più.");
            Console.ReadKey(true);


            Console.WriteLine("\n ✕ FINE ✕ \n");
            Console.ReadKey(true);
            return;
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
                case 3.1:
                    Console.WriteLine("«Sei arrivato...»");
                    break;
                case 3.2:
                    Console.WriteLine("«Dove sei?»");
                    break;
                case 3.3:
                    Console.WriteLine("«Non mi vedi? Sono sempre stata qui.»");
                    break;
                case 3.4:
                    Console.WriteLine("«Mike, se stai ascoltando questo messaggio, significa\n  che sei tornato alla villa.\n" +
                        "  Quello che è successo quella notte non è stato un incidente.»");
                    break;
                case 3.5:
                    Console.WriteLine("«Hai chiuso Emily nella cantina. Pensavi fosse uno scherzo.\n  Poi è scoppiato l'incendio...»");
                    break;
                case 3.6:
                    Console.WriteLine("«No... no, io non ricordo!»");
                    break;
                case 3.7:
                    Console.WriteLine("«Quando siamo riusciti a tornare, era troppo tardi.\n" +
                        "  Ma da quella notte qualcosa ha continuato a chiamarti con la sua voce.»");
                    break;
                case 3.8:
                    Console.WriteLine("«Perché nessuno me l'ha mai detto...?»");
                    break;
                case 3.9:
                    Console.WriteLine("«Non vuoi giocare con me, Mike?»");
                    break;
                case 4.1:
                    Console.WriteLine("«Chi... chi sei?»");
                    break;
                case 4.2:
                    Console.WriteLine("«Sono quello che hai lasciato qui.»");
                    break;
                case 4.3:
                    Console.WriteLine("«Lasciami uscire!»");
                    break;
                case 4.4:
                    Console.WriteLine("«Non puoi andartene. Non prima di aver ricordato.»");
                    break;
                case 4.5:
                    Console.WriteLine("«Emily ti aspetta da dieci anni.»");
                    break;
                case 5.1:
                    Console.WriteLine("«Emily... sono stato io.\n  Non volevo farti del male. Ero soltanto un bambino...\n" +
                        "  ma ti ho lasciata lì. Mi dispiace.»");
                    break;
                case 5.2:
                    Console.WriteLine("«Lo so, Mike. Ti ho aspettato così tanto...»");
                    break;
                case 5.3:
                    Console.WriteLine("«Puoi perdonarmi?»");
                    break;
                case 5.4:
                    Console.WriteLine("«Non devi più rimanere qui.»");
                    break;
                case 6.1:
                    Console.WriteLine("«Se è questo che vuoi... rimarrò.»");
                    break;
                case 6.2:
                    Console.WriteLine("«Finalmente qualcuno che capisce.»");
                    break;
                case 6.3:
                    Console.WriteLine("«Adesso siamo di nuovo una famiglia.»");
                    break;
                case 6.4:
                    Console.WriteLine("«Pronto? C'è qualcuno in casa?»");
                    break;
                case 6.5:
                    Console.WriteLine("«Benvenuto a Blackwood Manor.»");
                    break;
                case 7.1:
                    Console.WriteLine("«Basta! Non voglio più ricordare!»");
                    break;
                case 7.2:
                    Console.WriteLine("«No... no, non è possibile.»");
                    break;
                case 7.3:
                    Console.WriteLine("«Hai dimenticato qualcosa.»");
                    break;
                case 7.4:
                    Console.WriteLine("«Non puoi lasciarmi di nuovo.»");
                    break;

            }


        }



    }
}
