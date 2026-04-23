using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project
{
    internal class Ai
    {
        private static Random random = new Random();
        public Dictionary<char, List<string>> Graph { get; set; }
        public int Score { get; set; } = 0;

        public Ai(List<string> dictionary)
        {
            Graph = BuildRandomGraph(dictionary);
        }

        private Dictionary<char, List<string>> BuildRandomGraph(List<string> words)
        {
            var groups = words
                .Select(w => w.ToLower())
                .GroupBy(w => w[0])
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = new Dictionary<char, List<string>>();
            foreach (var kvp in groups)
            {
                int maxCount = Math.Min(10, kvp.Value.Count);
                int count = random.Next(3, maxCount + 1);
                var selected = kvp.Value.OrderBy(x => random.Next()).Take(count).ToList();
                result[kvp.Key] = selected;
            }
            return result;
        }

        public async Task<string> PlayBFSAsync(string lastWord, HashSet<string> usedWords)
        {
            char needed = string.IsNullOrEmpty(lastWord) ? '\0' : lastWord.Last();
            var letters = Graph.Keys.OrderBy(c => c).ToList(); 

            foreach (char letter in letters)
            {
          
                await Task.Delay(100);
                if (needed != '\0' && letter != needed) continue;

                foreach (var word in Graph[letter])
                { 
                    await Task.Delay(80);
                    if (!usedWords.Contains(word))
                    {
                        Score++;
                        return word;
                    }
                }
           
                return null;
            }
            return null;
        }


        public async Task<string> PlayDFSAsync(string lastWord, HashSet<string> usedWords)
        {
            char needed = string.IsNullOrEmpty(lastWord) ? '\0' : lastWord.Last();
            var letters = Graph.Keys.OrderBy(c => c).ToList();

            foreach (char letter in letters)
            {
                await Task.Delay(100);
                if (needed != '\0' && letter != needed) continue;

            
                var stack = new Stack<string>(Graph[letter]);
                while (stack.Count > 0)
                {
                    var word = stack.Pop();
                    await Task.Delay(80);
                    if (!usedWords.Contains(word))
                    {
                        Score++;
                        return word;
                    }
                }
                
                return null;
            }
            return null;
        }
    }
}