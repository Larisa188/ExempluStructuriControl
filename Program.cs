/*
 * Suma/diferenta a doua numere preluate de la tastatura
 */

namespace ExempluStructuriControl
{
    class Program
    {
        static void Main()
        {
            int varsta = 0;
            int inaltimea = 0;

            Console.Write("Introduceti varsta: ");
            //	Preluarea varstei de la tastatura ca un sir de caractere
            string varstaCaString = Console.ReadLine();
            //	Conversia sirului de caractere la tipul 'integer'
            int.TryParse(varstaCaString, out varsta);

            Console.Write("Introduceti inaltimea (in centimetri): ");
            string inaltimeaCaString = Console.ReadLine();
            int.TryParse(inaltimeaCaString, out inaltimea);

            double greutateIdeala = (inaltimea - 100 + varsta / 10) * 0.9;
            const double c = 0.1;
            double greutatea = 0;
            string rezultat = "";
            while (rezultat != "Normala")
            {
                Console.Write("Introduceti greutatea dumneavoastra: ");
                string greutateCaString = Console.ReadLine();
                double.TryParse(greutateCaString, out greutatea);

                if ((greutatea - greutatea * c) > greutateIdeala)
                {
                    rezultat = "Supraponderala";
                }
                else if ((greutatea + greutatea * c) < greutateIdeala)
                {
                    rezultat = "Subponderala";
                }
                else
                {
                    rezultat = "Normala";
                }
                Console.WriteLine($" O persoana cu greutatea de {greutatea} kg este: {rezultat}");
                if(rezultat=="Normala")
                { 
                    Console.WriteLine(" Greutate ideala");
                    break;
                }
            }

            //	Citirea unui caracter de la tastatura (echivalentul functiei getch() din C)
            Console.ReadKey();
        }
    }
}
