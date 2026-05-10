
using System;

namespace Gestion_des_ages
{
    class Program
    {
        static void Main(string[] args)
        {
            int nombreEtudiants;
            int[] ages;

            Console.WriteLine("Combien d'etudiants y a-t-il ?");
            nombreEtudiants = Convert.ToInt32(Console.ReadLine());

            ages = new int[nombreEtudiants];

            // saisie
            for (int i = 0; i < nombreEtudiants; i++)
            {
                Console.WriteLine("Entrer l'age de l'etudiant " + (i + 1));
                ages[i] = Convert.ToInt32(Console.ReadLine());
            }

            // affichage
            Console.WriteLine("Les ages des etudiants sont :");

            for (int i = 0; i < ages.Length; i++)
            {
                Console.WriteLine("L'etudiant n°" + (i + 1) + " a " + ages[i] + " ans");
            }

            Console.ReadLine();
        }
    }
}  