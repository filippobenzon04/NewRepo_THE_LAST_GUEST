using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace GiocoNarrativo_BENZON
{
    class Mike
    {
        private bool conservaLaFoto = false;
        private bool fidatiDiEmily = false;
        private bool ammettiLeTueColpe = false;

        public void MikeControls(int scelta, Story s)
        {
            int sceltaA = 1,
                sceltaB1 = 21, sceltaB2 = 22,
                sceltaC = 3,
                sceltaD1 = 41, sceltaD2 = 42,
                sceltaFinale = 100;

            switch (scelta)
            {
                case 1:     // PRIMA SCELTA 
                    while (!int.TryParse(Console.ReadLine(), out sceltaA) || (sceltaA != 1 && sceltaA != 2))
                    {
                        Console.WriteLine("Scelta non valida. Riprova\n");
                    }
                    if (sceltaA == 1)
                    {
                        conservaLaFoto = false;
                        Console.WriteLine("--> 1.Rispondi al telefono");
                        s.startStoryB_1();  // porterà alla scena B1
                    }
                    else
                    {

                        Console.WriteLine("--> 2.Osservi la fotografia");
                        s.startStoryB_2(); // porterà alla scena B2
                    }
                    break;

                case 21:    // B1 1.Rispondi al telefono
                    while (!int.TryParse(Console.ReadLine(), out sceltaB1) || (sceltaB1 != 1 && sceltaB1 != 2))
                    {
                        Console.WriteLine("Scelta non valida. Riprova\n");
                    }

                    if (sceltaB1 == 1)
                    {
                        fidatiDiEmily = true;
                        Console.WriteLine("--> 1.Segui la voce");
                        s.startStoryC_ilCorridoio(); // porterà alla scena C
                    }
                    else
                    {
                        fidatiDiEmily = false;
                        Console.WriteLine("--> 2.Cerchi una via di fuga");
                        s.startStoryC_ilCorridoio(); // porterà alla scena C
                    }
                    break;

                case 22:    // B2 2.Osservi la fotografia
                    while (!int.TryParse(Console.ReadLine(), out sceltaB2) || (sceltaB2 != 1 && sceltaB2 != 2))
                    {
                        Console.WriteLine("Scelta non valida. Riprova\n");
                    }

                    if (sceltaB2 == 1)
                    {
                        conservaLaFoto = true;
                        Console.WriteLine("--> 1.Metti in tasca la fotografia");
                        s.startStoryC_ilCorridoio(); // porterà alla scena C
                    }
                    else
                    {
                        conservaLaFoto = false;
                        Console.WriteLine("--> 2.Ignori la fotografia e prosegui");
                        s.startStoryC_ilCorridoio(); // porterà alla scena C
                    }
                    break;

                case 3:    // C il Corridoio
                    while (!int.TryParse(Console.ReadLine(), out sceltaC) || (sceltaC != 1 && sceltaC != 2))
                    {
                        Console.WriteLine("Scelta non valida. Riprova\n");
                    }

                    if (sceltaC == 1)
                    {
                        fidatiDiEmily = true;
                        Console.WriteLine("--> 1.Procedi verso la cantina");
                        s.startStoryD_1();  // porterà alla scena D1
                    }
                    else
                    {
                        fidatiDiEmily = false;
                        Console.WriteLine("--> 2.Procedi verso il piano superiore");
                        s.startStoryD_2();  // porterà alla scena D2
                    }
                    break;

                case 41:    // D1 1.Procedi verso la cantina
                    while (!int.TryParse(Console.ReadLine(), out sceltaD1) || (sceltaD1 != 1 && sceltaD1 != 2))
                    {
                        Console.WriteLine("Scelta non valida. Riprova\n");
                    }

                    if (sceltaD1 == 1)
                    {

                        ammettiLeTueColpe = true;
                        Console.WriteLine("--> 1.Ti confessi e chiedi perdono a Emily");
                        s.startStoryScenaFinale();
                    }
                    else
                    {
                        ammettiLeTueColpe = false;
                        Console.WriteLine("--> 2.Lasci perdere, sono solo frottole...");
                        s.startStoryScenaFinale();
                    }
                    break;


                case 42:    // D2 2.Procedi verso il piano superiore
                    while (!int.TryParse(Console.ReadLine(), out sceltaD2) || (sceltaD2 != 1 && sceltaD2 != 2))
                    {
                        Console.WriteLine("Scelta non valida. Riprova\n");
                    }

                    if (sceltaD2 == 1)
                    {
                        fidatiDiEmily = true;
                        Console.WriteLine("--> 1.Apri l'armadietto");
                        s.startStoryF_1();  // porterà alla scena F1
                    }
                    else
                    {
                        fidatiDiEmily = false;
                        Console.WriteLine("--> 2.Ignori la voce e crechi di fuggire!!");
                        s.startStoryF_2();  // porterà alla scena F2
                    }
                    break;

                case 100:
                    while (!int.TryParse(Console.ReadLine(), out sceltaFinale) || (sceltaFinale != 1 && sceltaFinale != 2 && sceltaFinale != 3))
                    {
                        Console.WriteLine("Scelta non valida. Riprova\n");
                    }

                    switch (sceltaFinale)
                    {
                        case 1:
                            Console.WriteLine("\nRisultati:");
                            Console.WriteLine("Conserva Foto: " + conservaLaFoto);
                            Console.WriteLine("Ascolta Emily: " + fidatiDiEmily);
                            Console.WriteLine("Ammetti le tue Colpe: " + ammettiLeTueColpe);

                            if (conservaLaFoto == true &&
                                fidatiDiEmily == true &&
                                ammettiLeTueColpe == true)
                            {
                                Console.OutputEncoding = Encoding.UTF8;
                                Console.WriteLine("\nFinale sbloccato - ♥ THE LAST GOODBYE ♥");
                                s.EndStory1();
                            }
                            else
                            {
                                Console.OutputEncoding = Encoding.UTF8;
                                Console.WriteLine("\nFinale sbloccato - † THE NEW GUEST †");
                                s.EndStory2();
                            }

                            break;


                        case 2:
                            Console.WriteLine("\nRisultati:");
                            Console.WriteLine("Conserva Foto: " + conservaLaFoto);
                            Console.WriteLine("Ascolta Emily: " + fidatiDiEmily);
                            Console.WriteLine("Ammetti le tue Colpe: " + ammettiLeTueColpe);

                            if (conservaLaFoto == true &&
                                fidatiDiEmily == true &&
                                ammettiLeTueColpe == false
                                ||
                                conservaLaFoto == true &&
                                fidatiDiEmily == true &&
                                ammettiLeTueColpe == true
                                )
                            {
                                Console.OutputEncoding = Encoding.UTF8;
                                Console.WriteLine("\nFinale sbloccato - † THE NEW GUEST †");
                                s.EndStory2();
                            }
                            else
                            {
                                Console.OutputEncoding = Encoding.UTF8;
                                Console.WriteLine("\nFinale sbloccato - ✕ NO ESCAPE ✕");
                                s.EndStory3();
                            }

                            break;

                        case 3:
                            Console.WriteLine("\nRisultati:");
                            Console.WriteLine("Conserva Foto: " + conservaLaFoto);
                            Console.WriteLine("Ascolta Emily: " + fidatiDiEmily);
                            Console.WriteLine("Ammetti le tue Colpe: " + ammettiLeTueColpe);

                            Console.OutputEncoding = Encoding.UTF8;
                            Console.WriteLine("\nFinale sbloccato - ✕ NO ESCAPE ✕");
                            s.EndStory3();

                            break;
                    }
                    break;


            }

        }
    }
}
