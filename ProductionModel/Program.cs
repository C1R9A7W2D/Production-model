// See https://aka.ms/new-console-template for more information
using ProductionModel;
using System.Data;

var kb = new KnowledgeBase();
kb.LoadFromFile("Knowledge base.txt");

// Прямой вывод
var forwardResults = kb.ForwardChain("PropertyX");
Console.WriteLine("Forward Results:");
foreach (var result in forwardResults)
{
    Console.WriteLine(result.ToString());
}

// Обратный вывод
var backwardResults = kb.BackwardChain("Будьте уверены в своих действиях, и они принесут стабильность в будущем.");
Console.WriteLine("Backward Results:");
foreach (var result in backwardResults)
{
    Console.WriteLine(result.ToString());
}