using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using DistributeurBoissons;

namespace DistributeurBoissons_Tests
{
    [TestClass]
    public class TestDistributeur
    {
        private Distributeur _distri = null!;
        private Carte _carte = null!;

        [TestInitialize]
        public void Init()
        {
            _distri = new Distributeur();                 // Distributeur vide
            _carte = new Carte("XYZ", 1) { Solde = 0m };  // Carte valide vide
        }

        [DataTestMethod]
        [DataRow(-1, -1)]
        [DataRow(101, -1)]
        [DataRow(10, -2)]
        [DataRow(10, 6)]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RechargerDistriDeFaçonIncorrecte(int nbUnits, int indiceStock)
        {
            _distri.Recharger(nbUnits, indiceStock);
        }

        [TestMethod]
        public void CommandeOk()
        {
            _carte.Solde = 5m;
            _distri.Recharger(10);

            Boisson b = _distri.CommanderBoisson(_carte, TypesBoissons.Chocolat, 3);

            Assert.AreEqual(TypesBoissons.Chocolat, b.Type);
        }

        [TestMethod]
        public void CommandeOkMaisSucreInsuffisant()
        {
            TypesBoissons type = TypesBoissons.Chocolat;
            int doseSucre = 6;           // sucre demandé
            int sucreDispo = 5;          // sucre réel

            _carte.Solde = 5m;

            _distri.Recharger(10);               // tout à 10
            _distri.Recharger(sucreDispo, 3);    // SUCRE = 3

            Boisson b = _distri.CommanderBoisson(_carte, type, doseSucre);

            Assert.AreEqual(type, b.Type);
            Assert.AreEqual(sucreDispo, b.DoseSucre);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void CommandeAvecCarteNonValide()
        {
            Carte carteInvalide = new Carte("BAD", 1) { Solde = 5m };
            _distri.Recharger(10);

            _distri.CommanderBoisson(carteInvalide, TypesBoissons.Thé, 2);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void CommandeAvecSoldeCarteInsuffisant()
        {
            _carte.Solde = 0m;
            _distri.Recharger(10);

            _distri.CommanderBoisson(_carte, TypesBoissons.Thé, 2);
        }
    }
}