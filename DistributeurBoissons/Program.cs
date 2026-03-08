using System;

namespace DistributeurBoissons
{
    class Program
    {
        static void Main(string[] args)
        {
            // Création d'une carte valide
            Carte carte = new Carte(Distributeur.CODE_DISTRI, 1);
            carte.Solde = 12;

            // Création du distributeur
            Distributeur dist = new Distributeur();

            // Recharge des stocks
            dist.Recharger(5);

            try
            {
                for (int i = 1; i <= 15; i++)
                {
                    Boisson b = dist.CommanderBoisson(carte, TypesBoissons.Thé, 2);

                    Console.WriteLine($"Thé N°{i} sucré à {b.DoseSucre} servi. Solde de carte : {carte.Solde} €");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}