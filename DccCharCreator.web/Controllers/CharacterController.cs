using System;
using System.IO;
using DccCharCreator.core;
using DccCharCreator.core.CharacterData.Klasse;
using DccCharCreator.pdf;
using DccCharCreator.web.Models;
using Microsoft.AspNetCore.Mvc;

namespace DccCharCreator.web
{
    public class CharacterController : Controller
    {
        public IActionResult Index()
        {
            var seed = Environment.TickCount;

            var random = new Random(seed);
            var factory = new CharacterFactory(random);
            var c = new CharacterViewModel
            {
                Characters = [factory.Default(), factory.Default(), factory.Default(), factory.Default()],
                Seed = seed
            };

            return View(c);
        }

        public IActionResult Preview()
        {
            var seed = Environment.TickCount;

            var random = new Random(seed);
            var factory = new CharacterFactory(random);
            var c = new CharacterViewModel
            {
                Characters = [factory.Default(), factory.Default(), factory.Default(), factory.Default()],
                Seed = seed
            };

            return View("Preview", c);
        }

        public IActionResult Pdf(int seed, int character, Klasse klasse, int stufe, Gesinnung gesinnung)
        {
            MemoryStream? ms = klasse switch
            {
                Klasse.Dieb => PdfCreator.ErzeugeDiebBogen(new Dieb(seed, character, stufe, gesinnung)),
                Klasse.Elf => PdfCreator.ErzeugeElfBogen(new Elf(seed, character, stufe, gesinnung)),
                Klasse.Halbling => PdfCreator.ErzeugeHalblingBogen(new Halbling(seed, character, stufe, gesinnung)),
                Klasse.Kleriker => PdfCreator.ErzeugeKlerikerBogen(new Kleriker(seed, character, stufe, gesinnung)),
                Klasse.Krieger => PdfCreator.ErzeugeKriegerBogen(new Krieger(seed, character, stufe, gesinnung)),
                Klasse.Zauberkundiger => PdfCreator.ErzeugeZauberkundigerBogen(new Zauberkundiger(seed, character, stufe, gesinnung)),
                Klasse.Zwerg => PdfCreator.ErzeugeZwergBogen(new Zwerg(seed, character, stufe, gesinnung)),
                _ => null
            };

            if (ms is null)
            {
                return BadRequest();
            }

            return File(ms, "application/pdf", $"Charakterbogen_{klasse}_{seed}_{character}.pdf");
        }

        public IActionResult Print(int? seed)
        {
            if (!seed.HasValue)
            {
                seed = Environment.TickCount;
            }

            var random = new Random(seed.Value);

            var factory = new CharacterFactory(random);
            var characters = new[] { factory.Default(), factory.Default(), factory.Default(), factory.Default() };
            var stream = PdfCreator.ErzeugeNullerBogen(characters);

            return File(stream, "application/pdf", $"Charakterbogen_Nullen_{seed}.pdf");
        }

    }
}