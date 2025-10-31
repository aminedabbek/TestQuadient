// See https://aka.ms/new-console-template for more information
using TestQuadient;

IAmTheTest test = new SuggesterTerms();
var res = test.GetSuggestions("gros", new List<string>() { "gros", "gras", "graisse", "aggressif", "go" }, 3);
foreach (var item in res)
{
    Console.WriteLine(item);
}