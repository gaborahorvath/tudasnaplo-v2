using tudasnaplo.Models;

namespace tudasnaplo.Services;

public class AiSummaryService
{

    public async Task<string> GenerateSummaryAsync(List<StudentNote> notes)
    {
        await Task.Delay(2000);

        if (notes == null || notes.Count == 0)
            return "Még nincsenek jegyzeteid, amiből dolgozhatnék.";

        var topics = string.Join(", ", notes.Select(n => n.Content).Take(3));
        if (topics.Length > 50) topics = topics.Substring(0, 50) + "...";

        return $@"
        ✨ AI Elemzés (Gemini Szimuláció):
        
        Szia! Átnéztem a hónapban írt {notes.Count} db bejegyzésedet.
        
        Fő témáid voltak: {topics}
        
        Nagyon jól haladsz a tananyaggal! Látszik a fejlődésed a C# és .NET területén. 
        A jegyzeteid alapján javaslom, hogy a jövő héten fókuszálj a gyakorlati példákra. Csak így tovább! 🚀";
    }
}