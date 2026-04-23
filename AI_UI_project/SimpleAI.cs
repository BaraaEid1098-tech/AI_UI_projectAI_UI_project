using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project
{
    internal class SimpleAI
    {
        private static readonly Random random = new Random();
        private Dictionary<char, List<string>> graph;  
        public HashSet<string> Used { get; set; } = new HashSet<string>();

        public SimpleAI()
        {
            graph = BuildRandomGraph();
        }

      
        private Dictionary<char, List<string>> BuildRandomGraph()
        {
            var fullDictionary = Dictionary.dictionary;
            var groups = fullDictionary
                .Select(w => w.ToLower())
                .GroupBy(w => w[0])
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = new Dictionary<char, List<string>>();
            foreach (var kvp in groups)
            {
                int maxPossible = kvp.Value.Count;
                if (maxPossible == 0) continue;
                int count = random.Next(3, Math.Min(10, maxPossible) + 1);
                var selected = kvp.Value.OrderBy(x => random.Next()).Take(count).ToList();
                result[kvp.Key] = selected;
            }
            return result;
        }


        public async Task<string> PlayAsync(string lastWord)
        {
            await Task.Delay(800); 

            char needed = string.IsNullOrEmpty(lastWord) ? '\0' : lastWord.Last();
            char targetChar;

            if (needed == '\0') 
            {
                var availableLetters = graph.Keys.ToList();
                if (availableLetters.Count == 0) return null;
                targetChar = availableLetters[random.Next(availableLetters.Count)];
            }
            else
            {
                targetChar = needed;
                if (!graph.ContainsKey(targetChar)) return null;
            }

            var availableWords = graph[targetChar]
                .Where(w => !Used.Contains(w))
                .ToList();

            if (availableWords.Count == 0) return null;

            string chosen = availableWords[random.Next(availableWords.Count)];
            Used.Add(chosen);
            return chosen;
        }

       
        public string Play(string lastWord, List<string> dictionary)
        {
            char needed = string.IsNullOrEmpty(lastWord) ? '\0' : lastWord.Last();
            char targetChar;

            if (needed == '\0')
            {
                var availableLetters = graph.Keys.ToList();
                if (availableLetters.Count == 0) return null;
                targetChar = availableLetters[random.Next(availableLetters.Count)];
            }
            else
            {
                targetChar = needed;
                if (!graph.ContainsKey(targetChar)) return null;
            }

            var availableWords = graph[targetChar]
                .Where(w => !Used.Contains(w))
                .ToList();

            if (availableWords.Count == 0) return null;

            string chosen = availableWords[random.Next(availableWords.Count)];
            Used.Add(chosen);
            return chosen;
        }
    }
}