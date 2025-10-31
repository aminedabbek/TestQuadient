using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestQuadient
{
    public class SuggesterTerms : IAmTheTest, IScore
    {
        // ce record est nécessaire pour mettre l'ordre dans le résultat
        private record ScoredChoice(string Term, int Score, int Length);
        public int GetDifferenceScore(string term, string choice)
        {
            // Selon l'exemple ('go', 'ros', 'gro' sont rejetés si on cherche 'gros'),
            // on ne doit considérer que les choix ayant une longueur suffisante.
            // L'interprétation la plus simple qui satisfait l'exemple est : 
            // la longueur du terme recherché DOIT être <= à la longueur du terme candidat 
            // ET on doit pouvoir trouver le terme recherché dans le candidat (avec différences).

            if (term.Length > choice.Length)
            {
                // Ros (3) vs Gros (4) -> Ros rejeté.
                // Gro (3) vs Gros (4) -> Gro rejeté.
                return int.MaxValue; // Score spécial pour "pas assez de lettres"
            }

            int minDifferences = int.MaxValue;
            int lenTerm = term.Length;
            int lenChoice = choice.Length;

            // On cherche où le 'term' peut être inséré (avec différences) dans 'choice'.
            // Ex: "gros" dans "graisse"
            // graisse
            // gros. . .  -> 2 différences (r/a, s/i, s/s, e/s) -> Non, c'est sur la longueur du terme recherché.
            // "gros" vs "grai" -> 'r' vs 'a', 'o' vs 'i', 's' vs 's'

            // Pour "gros" vs "graisse" (4 vs 7), la similarité doit être sur une sous-chaîne de "graisse" de longueur 4.
            // Sous-chaînes de "graisse": "grai", "rais", "aiss", "isse"

            // La règle dit: "La similarité est déterminée par le nombre de lettre à remplacer 
            // (on ne cherchera pas en insérant des lettres) pour retrouver le terme".
            // Ceci implique qu'on compare le 'term' (court) avec des sous-chaînes de 'choice' (long) de même longueur.

            for (int i = 0; i <= lenChoice - lenTerm; i++)
            {
                int currentDifferences = 0;
                string subChoice = choice.Substring(i, lenTerm);

                for (int j = 0; j < lenTerm; j++)
                {
                    if (term[j] != subChoice[j])
                    {
                        currentDifferences++;
                    }
                }

                if (currentDifferences < minDifferences)
                {
                    minDifferences = currentDifferences;
                }
            }

            // Si term.Length == choice.Length, la boucle n'a qu'une itération, i=0, ce qui est correct.
            return minDifferences;
        }

        public IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions)
        {
            // Étape 1 : Calculer le score pour chaque choix
            var scoredChoices = new List<ScoredChoice>();
            int targetLength = term.Length;

            foreach (var choice in choices)
            {
                // Normalisation (si elle n'est pas déjà faite). 
                // L'énoncé dit qu'ils sont en minuscule/alphanumérique.
                string lowerChoice = choice.ToLowerInvariant();

                int score = GetDifferenceScore(term, lowerChoice);

                // Score de int.MaxValue signifie "pas assez de lettres/taille incorrecte" (ex: go, ros, gro)
                // on ne suggère que s'il y a "similarité"
                if (score != int.MaxValue)
                {
                    scoredChoices.Add(new ScoredChoice(lowerChoice, score, lowerChoice.Length));
                }
                
                
            }

            // Étape 2 : Trier les suggestions
            var sortedSuggestions = scoredChoices
                .OrderBy(c => c.Score) // 1. Score de différence (le plus petit d'abord)
                .ThenBy(c => Math.Abs(c.Length - targetLength)) // 2. Différence de longueur la plus petite
                .ThenBy(c => c.Term) // 3. Ordre alphabétique
                .Select(c => c.Term)
                .Take(numberOfSuggestions); // Étape 3 : Prendre les N premières

            return sortedSuggestions;
        }
    }
}
