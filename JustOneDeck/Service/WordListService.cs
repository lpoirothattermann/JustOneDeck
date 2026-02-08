using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace JustOneDeck.Service;

public class WordListService
{
    private string[] _words;

    public WordListService()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = "JustOneDeck.Resources.word-list.csv"; // Namespace.Chemin.Fichier

        using var stream = assembly.GetManifestResourceStream(resourceName);
        using var reader = new StreamReader(stream);

        _words = reader.ReadToEnd()
            .Split(Environment.NewLine);
    }

    public string[] Get5Words()
    {
        return Random.Shared.GetItems(_words, 5)
            .Select(y => char.ToUpper(y[0]) + y[1..])
            .ToArray();
    }
}