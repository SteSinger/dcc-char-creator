using DccCharCreator.core.Zauberbuch;
using System.Collections.Generic;

namespace DccCharCreator.web.Models
{
    public class ZauberbuchViewModel
    {
        public required int Glueck { get; init; }
        public required int Intelligenz { get; init; }
        public required int Stufe { get; init; }
        public required IList<Zauber> Zauberbuch { get; init; }
        public required Klasse Klasse { get; init; }
    }
}
