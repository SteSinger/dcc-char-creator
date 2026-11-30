using DccCharCreator.core.CharacterData;
using DccCharCreator.core.Würfel;
using System;

namespace DccCharCreator.core
{
    public record CharacterFactory(Random Random)
    {
        public Character Default()
        {
            var würfel = new WürfelFactory(Random);
            var berufWürfel = würfel.W100;
            var zeichenWürfel = würfel.W30;
            var attributWürfel = würfel._3W6;
            var trefferWürfel = würfel.W4;
            var handelsWarenWürfel = würfel.W24;
            var geldWürfel = würfel._5W12;

            return new Character(attributWürfel, berufWürfel, zeichenWürfel, trefferWürfel, geldWürfel, handelsWarenWürfel);
        }
    }
}
