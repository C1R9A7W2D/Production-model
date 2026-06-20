using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionModel
{
    public class KnowledgeBaseException : Exception
    {
        public KnowledgeBaseException(string? message) : base(message)
        {
        }
    }

    public class KnowledgeBase
    {
        private struct Pair
        {
            public Pair(IProduction t, IProduction u)
            {
                First = t; Second = u;
            }

            public IProduction First;
            public IProduction Second;
        }

        private List<Fact> facts = new List<Fact>();
        private List<Rule> rules = new List<Rule>();

        public void LoadFromFile(string filePath)
        {
            foreach (var line in File.ReadAllLines(filePath))
            {
                if (line.StartsWith("факт"))
                {
                    facts.Add(new Fact(line));
                }
                else if (line.StartsWith("правило"))
                {
                    rules.Add(new Rule(line));
                }
            }
        }

        public List<Rule> ForwardChain(string property)
        {
            var results = new List<Rule>();
            var processed = new HashSet<string>();
            var added = true;

            while (added)
            {
                added = false;
                foreach (var rule in rules)
                {
                    if (!processed.Contains(rule.Conclusion) &&
                        facts.Exists(f => f.Property == rule.Property1) &&
                        facts.Exists(f => f.Property == rule.Property2))
                    {
                        results.Add(rule);
                        processed.Add(rule.Conclusion);
                        added = true;
                    }
                }
            }

            added = true;

            while (added)
            {
                added = false;
                foreach (var rule in rules)
                {
                    if (!processed.Contains(rule.Conclusion) &&
                        rules.Exists(r => r.Conclusion == rule.Property1) &&
                        rules.Exists(r => r.Conclusion == rule.Property2))
                    {
                        results.Add(rule);
                        processed.Add(rule.Conclusion);
                        added = true;
                    }
                }
            }

            return results;
        }

        public List<IProduction> BackwardChain(string goal)
        {
            var stack = new Stack<Pair>();
            var result = new List<IProduction>();
            var visited = new HashSet<Rule>();

            var last = rules.Find(r => r.Conclusion == goal);

            if (last == null)
                throw new KnowledgeBaseException($"Не существует правил, которые создают вывод: {goal}");

            stack.Push(new Pair(last, null));

            while (stack.Count > 0)
            {
                var stackTop = stack.Pop();
                var current = stackTop.First as Rule;
                if (visited.Contains(current))
                    continue;

                visited.Add(current);
                if (current != null)
                {
                    Rule rule1 = rules.Find(r => r.Conclusion == current.Property1);
                    Rule rule2 = rules.Find(r => r.Conclusion == current.Property2);
                    Fact fact1 = facts.Find(f => f.Property == current.Property1);
                    Fact fact2 = facts.Find(f => f.Property == current.Property2);

                    if (rule1 != null)
                        stack.Push(new Pair(rule1, current));
                    if (rule2 != null)
                        stack.Push(new Pair(rule2, current));
                    if (fact1 != null)
                        stack.Push(new Pair(fact1, current));
                    if (fact2 != null)
                        stack.Push(new Pair(fact2, current));
                }
                else
                {
                    var res = stackTop.First;
                    result.Add(stackTop.First);
                }
            }

            return result;
        }
    }

}
