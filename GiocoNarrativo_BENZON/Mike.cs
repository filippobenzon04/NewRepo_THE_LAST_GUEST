using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace GiocoNarrativo_BENZON
{
    class Mike : Story 
    {
        public void MikeControls()
        {
            Story s = new Story ();
            int sceltaA, sceltaB;

            // Scelta A
            while(!int.TryParse(Console.ReadLine(),out sceltaA) || (sceltaA != 1 && sceltaA != 2))
            {
                Console.WriteLine("\nScelta non valida. Riprova\n");
            }
            if (sceltaA ==1) s.startStoryA1 ();
            else if (sceltaA == 2) s.startStoryA2();


            // Scelta B
            while (!int.TryParse(Console.ReadLine(), out sceltaB) || (sceltaB != 1 && sceltaB != 2))
            {
                Console.WriteLine("\nScelta non valida. Riprova\n");
            }
            if (sceltaB == 1) s.startStoryB_1ilCorridoio();
            else if (sceltaB == 2) s.startStoryB_2ilCorridoio();

            
        }

        public override void startStoryB_1ilCorridoio()
        {

            base.startStoryB_1ilCorridoio();
        }
    }
}
