using TestQuadient;
namespace TestSolution
{
    [TestClass]
    public sealed class TestScore
    {
        [TestMethod]
        public void Test_gros_gros()
        {
            IScore suggester = new SuggesterTerms();
            int score = suggester.GetDifferenceScore("gros", "gros");
            Assert.AreEqual(score, 0);
        }

        [TestMethod]
        public void Test_gros_gras()
        {
            IScore suggester = new SuggesterTerms();
            int score = suggester.GetDifferenceScore("gros", "gras");
            Assert.AreEqual(score, 1);
        }

        [TestMethod]
        public void Test_gros_graisse()
        {
            IScore suggester = new SuggesterTerms();
            int score = suggester.GetDifferenceScore("gros", "graisse");
            Assert.AreEqual(score, 2);
        }
        [TestMethod]
        public void Test_gros_aggressif()
        {
            IScore suggester = new SuggesterTerms();
            int score = suggester.GetDifferenceScore("gros", "aggressif");
            Assert.AreEqual(score, 1);
        }

        [TestMethod]
        public void Test_gros_go()
        {
            IScore suggester = new SuggesterTerms();
            int score = suggester.GetDifferenceScore("gros", "go");
            Assert.AreEqual(score, int.MaxValue);
        }

        [TestMethod]
        public void Test_gros_ros()
        {
            IScore suggester = new SuggesterTerms();
            int score = suggester.GetDifferenceScore("gros", "ros");
            Assert.AreEqual(score, int.MaxValue);
        }

        [TestMethod]
        public void Test_gros_gro()
        {
            IScore suggester = new SuggesterTerms();
            int score = suggester.GetDifferenceScore("gros", "gro");
            Assert.AreEqual(score, int.MaxValue);
        }
    }
}
