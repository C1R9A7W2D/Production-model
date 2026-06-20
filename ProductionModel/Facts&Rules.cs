using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProductionModel
{
    public interface IProduction
    {
        string ToString();
    }

    public class Fact : IProduction
    {
        public int Index { get; set; }
        public string Name { get; set; }
        public string Property { get; set; }
        public string Comment { get; set; }
        public double Confidence { get; set; }

        public Fact(string line)
        {
            var parts = line.Split(';');
            Index = int.Parse(parts[0].Split('_')[1]);
            Name = parts[1];
            Property = parts[2];
            Comment = parts[3];
            Confidence = parts.Length > 4 ? double.Parse(parts[4]) : 1.0; // 1.0 по умолчанию, если не указан
        }

        public override string ToString()
        {
            return $"{Name} => {Property}";
        }
    }

    public class Rule : IProduction
    {
        public int Index { get; set; }
        public string Property1 { get; set; }
        public string Property2 { get; set; }
        public string Conclusion { get; set; }
        public string Comment { get; set; }
        public double Confidence { get; set; }

        public Rule(string line)
        {
            var parts = line.Split(';');
            Index = int.Parse(parts[0].Split('_')[1]);
            Property1 = parts[1];
            Property2 = parts[2];
            Conclusion = parts[3];
            Comment = parts[4];
            Confidence = parts.Length > 5 ? double.Parse(parts[5]) : 1.0; // 1.0 по умолчанию
        }

        public override string ToString()
        {
            return $"{Property1}, {Property2} => {Conclusion}";
        }
    }
}
