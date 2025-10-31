using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestQuadient;

namespace TestSolution
{
    [TestClass]
    public sealed class TestSuggester
    {
        [TestMethod]
        public void test_Original()
        {
            IAmTheTest test = new SuggesterTerms();
            var result = test.GetSuggestions("gros", new List<string>() { "gros", "gras", "graisse", "aggressif", "go" }, 2).ToList<string>();
            Assert.AreEqual(result.Count, 2);
            Assert.AreEqual(result[0], "gros");
            Assert.AreEqual(result[1], "gras");
            
        }

        [TestMethod]
        public void test_ori_plus_long()
        {
            IAmTheTest test = new SuggesterTerms();
            var result = test.GetSuggestions("gros", new List<string>() { "gros", "gras", "graisse", "aggressif", "go" }, 3).ToList<string>();
            Assert.AreEqual(result.Count, 3);
            Assert.AreEqual(result[0], "gros");
            Assert.AreEqual(result[1], "gras");
            Assert.AreEqual(result[2], "aggressif");

        }

        [TestMethod]
        public void test_ori_pour_verifier_l_ordre()
        {
            IAmTheTest test = new SuggesterTerms();
            var result = test.GetSuggestions("gros", new List<string>() { "graisse", "aggressif", "go" }, 2).ToList<string>();
            Assert.AreEqual(result.Count, 2);
            Assert.AreEqual(result[0], "aggressif");
            Assert.AreEqual(result[1], "graisse");
            

        }

        [TestMethod]
        public void test_Vide()
        {
            // s'il n'y a pas de similarité, on retourne une liste vide
            IAmTheTest test = new SuggesterTerms();
            var result = test.GetSuggestions("gros", new List<string>() { "fr", "go" }, 3).ToList<string>();
            Assert.AreEqual(result.Count, 0);
            

        }
    }
}
