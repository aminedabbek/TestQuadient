using System;
using System.Collections.Generic;
using System.Linq;

namespace TestQuadient
{
    // Classe principale qui implémente le score et la suggestion.
    public class SuggesterTerms : IAmTheTest, IScore
    {
        // ce record est nécessaire pour mettre l'ordre dans le résultat
        private record ScoredChoice(string Term, int Score, int Length);

        // Constante pour signaler que le mot est trop court (score invalide).
        private const int InvalidLengthScore = int.MaxValue;

        public int GetDifferenceScore(string term, string choice)
        {
            // Rejet si la longueur n'est pas suffisante.
            if (choice.Length < term.Length)
                return InvalidLengthScore;

            int minDiff = InvalidLengthScore;
            int lenTerm = term.Length;
            int lenChoice = choice.Length;


            for (int i = 0; i <= lenChoice - lenTerm; i++)
            {
                int diff = 0;

                // Calcul des différences (Distance de Hamming)
                for (int j = 0; j < lenTerm; j++)
                {
                    if (term[j] != choice[i + j])
                        diff++;
                }

                // Mise à jour du score min
                if (diff < minDiff)
                    minDiff = diff;

                // On peut arreter si on trouve un match parfait.
                if (minDiff == 0)
                    return 0;
            }

            return minDiff;
        }

        public IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions)
        {
            // Validation
            if (string.IsNullOrEmpty(term))
            {
                return Enumerable.Empty<string>();
            }

            string normalizedTerm = term.ToLowerInvariant();
            int targetLength = normalizedTerm.Length;

            // Étape 1: Calcul des scores et filtrage des candidats non valide.
            var scoredChoices = choices
                .Select(c =>
                {
                    string normalizedChoice = c.ToLowerInvariant();
                    int score = GetDifferenceScore(normalizedTerm, normalizedChoice);
                    return new ScoredChoice(normalizedChoice, score, normalizedChoice.Length);
                })
                .Where(c => c.Score != InvalidLengthScore)
                .ToList();

            // Étape 2: Tri en trois niveau.
            var sorted = scoredChoices
                .OrderBy(c => c.Score)                          // 1. Score le plus bas
                .ThenBy(c => Math.Abs(c.Length - targetLength)) // 2. Proximite de longueur
                .ThenBy(c => c.Term)                            // 3. Ordre alphabetique

                // Étape 3: Projection et limite des résultats.
                .Select(c => c.Term)
                .Take(numberOfSuggestions);

            return sorted;
        }
    }
}