using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestQuadient
{
    public interface IAmTheTest
    {
        // Example:GetSuggestions("gros", new List<string>{"gros", "gras", "graisse", "aggressif", "go"}, 2);
        // returns the suggestions in the rigth order {"gros", "gras"}
        IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions);
    }
}
