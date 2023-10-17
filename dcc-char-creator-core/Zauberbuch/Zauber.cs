using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DccCharCreator.core.Zauberbuch
{
    public class Zauber(int wurf, string seite, string name, string beschreibung)
    {
        public Zauber(ZauberTemplate zauberTemplate) : this(zauberTemplate.Wurf, zauberTemplate.Seite, zauberTemplate.Name, zauberTemplate.Beschreibung)
        {
        }

        public int Wurf { get; } = wurf;
        public string Seite { get; } = seite;
        public string Name { get; } = name;
        public string Beschreibung { get; } = beschreibung;
        public required Manifestation Manifestation { get; init; }
        public IList<LauneDerMagie> LaunenDerMagie { get; set; } = ReadOnlyCollection<LauneDerMagie>.Empty;

        public int Grad { get; }
    }
}
