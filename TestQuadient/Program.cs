// See https://aka.ms/new-console-template for more information
using TestQuadient;

IAmTheTest test = new SuggesterTerms();
var res = test.GetSuggestions("gros", new List<string>() { "gros", "gras", "graisse", "aggressif", "go" }, 1);
//var res = test.GetSuggestions("cod", new List<string>() { "coder", "coté", "decodeur", "cod", "coq", "cool", "chode" }, 5);

foreach (var item in res)
{
    Console.WriteLine(item);
}