using DccCharCreator.core.CharacterData;

namespace DccCharCreator.web.Models
{
    public class CharacterViewModel
    {
        public required Character[] Characters { get; init; }

        public required int Seed { get; init; }
    }
}