using System;

namespace DistributeurBoissons
{
    public class Carte
    {
        public string CodeDistributeur { get; }
        public int Id { get; }
        public decimal Solde { get; set; }

        public Carte(string codeDistributeur, int id)
        {
            CodeDistributeur = codeDistributeur;
            Id = id;
        }
    }

    public enum TypesBoissons { Café, Chocolat, Thé }

    public class Boisson
    {
        public TypesBoissons Type { get; set; }
        public int DoseSucre { get; set; }
    }

    public class Distributeur
    {
        public static readonly decimal PRIX_BOISSON = 1m; // Prix des boissons
        public static readonly string CODE_DISTRI = "XYZ"; // Code distributeur pour vérif des cartes

        public static readonly int CAFE = 0, CHOCOLAT = 1, THE = 2, SUCRE = 3, EAU = 4, GOBELETS = 5;

        private int[] _stocks = new int[6]; // Stocks de café, chocolat, thé, sucre, eau et gobelets

        public void Recharger(int nbUnits, int indiceStock = -1)
        {
            if (nbUnits < 0 || nbUnits > 100)
                throw new ArgumentOutOfRangeException(nameof(nbUnits), "Le nombre d'unités doit être entre 0 et 100.");

            if (indiceStock < -1 || indiceStock > 5)
                throw new ArgumentOutOfRangeException(nameof(indiceStock), "L'indice de stock doit être entre -1 et 5.");

            if (indiceStock >= 0)
            {
                _stocks[indiceStock] = nbUnits;
            }
            else
            {
                for (int i = 0; i < _stocks.Length; i++)
                    _stocks[i] = nbUnits;
            }
        }

        public Boisson CommanderBoisson(Carte carte, TypesBoissons type, int doseSucre)
        {
            ValiderCarte(carte);
            VérifierStocks(type);
            DébiterCarte(carte, PRIX_BOISSON);
            Boisson boisson = PreparerBoisson(type, doseSucre);
            return boisson;
        }

        private void ValiderCarte(Carte carte)
        {
            if (carte.CodeDistributeur != CODE_DISTRI)
                throw new Exception("Carte non reconnue par ce distributeur.");
        }

        private void VérifierStocks(TypesBoissons typeBoisson)
        {
            if (_stocks[(int)typeBoisson] <= 0)
                throw new Exception("Stock de poudre insuffisant.");

            if (_stocks[EAU] <= 0)
                throw new Exception("Stock d'eau insuffisant.");

            if (_stocks[GOBELETS] <= 0)
                throw new Exception("Stock de gobelets insuffisant.");
        }

        private void DébiterCarte(Carte carte, decimal montant)
        {
            if (carte.Solde < montant)
                throw new Exception("Solde de carte insuffisant.");

            carte.Solde -= montant;
        }

        private Boisson PreparerBoisson(TypesBoissons type, int doseSucre = 3)
        {
            _stocks[(int)type]--;

            if (doseSucre > _stocks[SUCRE])
            {
                doseSucre = _stocks[SUCRE];
                _stocks[SUCRE] = 0;
            }
            else
                _stocks[SUCRE] -= doseSucre;

            _stocks[EAU]--;
            _stocks[GOBELETS]--;

            Boisson b = new() { Type = type, DoseSucre = doseSucre };
            return b;
        }
    }
}