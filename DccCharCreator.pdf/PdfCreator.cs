using DccCharCreator.core.CharacterData;
using DccCharCreator.core.CharacterData.Klasse;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.AcroForms;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using System;
using System.IO;

namespace DccCharCreator.pdf
{
    public static class PdfCreator
    {
        static PdfCreator()
        {
            GlobalFontSettings.FontResolver ??= new SystemFontResolver();
        }

        public static MemoryStream ErzeugeZwergBogen(Zwerg zwerg)
        {
            using var pdf = OpenTemplate("DCC_Zwerg_ausfüllbar.pdf");

            FillZwerg(zwerg, pdf.AcroForm!);

            var stream = new MemoryStream();
            pdf.Save(stream, false);
            pdf.Dispose();
            return stream;
        }

        private static void FillZwerg(Zwerg zwerg, PdfAcroForm form)
        {
            var fields = form.Fields;
            FillBase(fields, zwerg);

            fields.Set("Klasse", "Zwerg");
            //Sternzeichen muss noch gesetzt werden.
        }

        public static MemoryStream ErzeugeHalblingBogen(Halbling halbling)
        {
            using var pdf = OpenTemplate("DCC_Halbling_ausfüllbar.pdf");

            FillHalbling(halbling, pdf.AcroForm!);

            var stream = new MemoryStream();
            pdf.Save(stream, false);
            pdf.Dispose();
            return stream;
        }

        private static void FillHalbling(Halbling halbling, PdfAcroForm form)
        {
            var fields = form.Fields;
            FillBase(fields, halbling);

            fields.Set("Klasse", "Halbling");
            fields.Set("Schleichen", halbling.SchleichenVerstecken.ToString());
            
        }

        public static MemoryStream ErzeugeElfBogen(Elf elf)
        {
            using var pdf = OpenTemplate("DCC_Elf_ausfüllbar.pdf");

            FillElf(elf, pdf.AcroForm!);

            var stream = new MemoryStream();
            pdf.Save(stream, false);
            pdf.Dispose();
            return stream;
        }

        private static void FillElf(Elf elf, PdfAcroForm form)
        {
            var fields = form.Fields;
            FillBase(fields, elf);

            fields.Set("Klasse", "Elf");
            fields.Set("BasisZauberwurf", elf.Zauberstufe.ToString());
            //Sternzeichen muss noch gesetzt werden.

            var i = 0;
            foreach (var zauber in elf.Zauberbuch)
            {
                i++;
                fields.Set($"Zauber{i}", $"{zauber.Name} S.{zauber.Seite}\n{zauber.Manifestation.Beschreibung}");
                if (i == 8) break;
            }
        }

        public static MemoryStream ErzeugeZauberkundigerBogen(Zauberkundiger zauberkundiger)
        {
            using var pdf = OpenTemplate("DCC_Zauberer_ausfüllbar.pdf");
            
            FillZauberkundiger(zauberkundiger, pdf.AcroForm!);

            var leereSeiten = 4 - (zauberkundiger.Zauberbuch.Count / 4);
            for (var i = 0; i < leereSeiten; i++)
            {
                var position = pdf.Pages.Count - 1;
                var page = pdf.Pages[position];
                PdfDictionary? resource = page.Elements.GetDictionary("/Resources");
                if (resource != null)
                {
                    PdfDictionary? objects = resource.Elements.GetDictionary("/XObject");
                    if (objects != null)
                    {
                        foreach (string itemKey in objects.Elements.Keys)
                        {
                            PdfItem? item = objects.Elements[itemKey];
                            if (item is PdfReference reference)
                            {
                                if (reference.Value is PdfDictionary xObject && xObject.Elements.GetString("/Subtype") == "/Image")
                                {
                                    pdf.Internals.RemoveObject((PdfObject)reference.Value); // remove image from internal document table
                                    objects.Elements.Remove(itemKey); // remove image from page resource
                                }
                            }
                        }
                    }
                }

                pdf.Pages.RemoveAt(position);
            }

            
            var stream = new MemoryStream();
            pdf.Save(stream, false);
            pdf.Dispose();
            return stream;
        }

        private static void FillZauberkundiger(Zauberkundiger zauberkundiger, PdfAcroForm form)
        {
            var fields = form.Fields;
            FillBase(fields, zauberkundiger);

            fields.Set("Klasse", "Zauberkundiger");
            fields.Set("BasisZauberwurf", zauberkundiger.Zauberstufe.ToString());
            //Sternzeichen muss noch gesetzt werden.

            var i = 0;
            foreach (var zauber in zauberkundiger.Zauberbuch)
            {
                
                if (i < 8)
                {
                    i++;
                    fields.Set($"Zauber{i}", $"{zauber.Name} (S. {zauber.Seite})");
                }

                fields.Set($"Name{i}", $"{zauber.Name}");
                fields.Set($"Seite{i}", $"{zauber.Seite}");
                fields.Set($"LaunenDerMagie{i}", $"{string.Join(", ", zauber.LaunenDerMagie)}");
                fields.Set($"Manifestation{i}", $"{zauber.Manifestation.Beschreibung}");
                fields.Set($"Beschreibung{i}", $"{zauber.Beschreibung}");
            }
        }

        public static MemoryStream ErzeugeKlerikerBogen(Kleriker kleriker)
        {
            using var pdf = OpenTemplate("DCC_Kleriker_ausfüllbar.pdf");

            FillKleriker(kleriker, pdf.AcroForm!);

            var stream = new MemoryStream();
            pdf.Save(stream, false);
            pdf.Dispose();
            return stream;
        }

        private static void FillKleriker(Kleriker kleriker, PdfAcroForm form)
        {
            var fields = form.Fields;
            FillBase(fields, kleriker);

            fields.Set("Klasse", "Kleriker");
            fields.Set("Zauberwurf", kleriker.Zauberstufe.ToString());
            //Sternzeichen muss noch gesetzt werden.

            var i = 0;
            foreach (var zauber in kleriker.Zauberbuch)
            {
                i++;
                fields.Set($"Zauber{i}", $"{zauber.Name} S.{zauber.Seite}\n{zauber.Manifestation.Beschreibung}");
            }
        }

        public static MemoryStream ErzeugeDiebBogen(Dieb dieb)
        {
            using var pdf = OpenTemplate("DCC_Dieb_ausfüllbar.pdf");

            FillDieb(dieb, pdf.AcroForm!);

            var stream = new MemoryStream();
            pdf.Save(stream, false);
            pdf.Dispose();
            return stream;
        }

        private static void FillDieb(Dieb dieb, PdfAcroForm form)
        {
            var fields = form.Fields;
            FillBase(fields, dieb);

            fields.Set("Klasse", "Dieb");

            fields.Set("DiebGlück", dieb.Glückswürfel);
            fields.Set("DiebHinterhalt", dieb.HinterhältigerAngriff.ToString());
            fields.Set("DiebSchleichen", dieb.LautlosSchleichen.ToString());
            fields.Set("DiebSchatten", dieb.ImSchattenVerstecken.ToString());
            fields.Set("DiebKnacken", dieb.SchlösserKnacken.ToString());
            fields.Set("DiebKlettern", dieb.Fassadenklettern.ToString());
            fields.Set("DiebDiebstahl", dieb.Taschendiebstahl.ToString());
            fields.Set("DiebEntdecken", dieb.FallenEntdecken.ToString());
            fields.Set("DiebEntschärfen", dieb.FallenEntschärfen.ToString());
            fields.Set("DiebFälschen", dieb.UrkundeFälschen.ToString());
            fields.Set("DiebVerkleiden", dieb.Verkleiden.ToString());
            fields.Set("DiebSprachen", dieb.SprachenLesen.ToString());
            fields.Set("DiebGift", dieb.GiftMischen.ToString());
            fields.Set("DiebZaubern", dieb.ZauberVonEinerSchriftrolleWirken.ToString());


        }

        public static MemoryStream ErzeugeKriegerBogen(Krieger krieger)
        {
            using var pdf = OpenTemplate("DCC_Krieger_ausfüllbar.pdf");

            FillKrieger(krieger, pdf.AcroForm!);

            var stream = new MemoryStream();
            pdf.Save(stream, false);
            pdf.Dispose();
            return stream;
        }

        /// <summary>
        /// Öffnet eine eingebettete PDF-Vorlage. Garantiert, dass ein AcroForm vorhanden ist
        /// (daher ist <c>pdf.AcroForm!</c> an den Aufrufstellen sicher) und setzt NeedAppearances,
        /// damit der PDF-Viewer die Feldinhalte selbst rendert.
        /// </summary>
        private static PdfDocument OpenTemplate(string resourceName)
        {
            using var template = typeof(PdfCreator).Assembly.GetManifestResourceStream($"DccCharCreator.pdf.Resources.{resourceName}")
                ?? throw new InvalidOperationException($"PDF-Vorlage '{resourceName}' nicht gefunden.");
            var pdf = PdfReader.Open(template);

            var form = pdf.AcroForm ?? throw new InvalidOperationException($"PDF-Vorlage '{resourceName}' enthält kein Formular.");
            form.Elements["/NeedAppearances"] = new PdfBoolean(true);
            return pdf;
        }

        private static void Set(this PdfAcroField.PdfAcroFieldCollection fields, string name, string value)
        {
            var field = fields[name] ?? throw new InvalidOperationException($"Formularfeld '{name}' nicht gefunden.");
            field.Value = new PdfString(value);
        }

        private static void TrySet(this PdfAcroField.PdfAcroFieldCollection fields, string name, string value)
        {
            if (fields[name] is { } field)
            {
                field.Value = new PdfString(value);
            }
        }

        private static void FillKrieger(Krieger krieger, PdfAcroForm form)
        {
            var fields = form.Fields;
            FillBase(fields, krieger);

            fields.Set("Klasse", "Krieger");

            fields.Set("KritBereichFäh", krieger.KritBereich);
            fields.Set("KritWürfelFäh", krieger.KritWürfel);
            fields.Set("PersWaffe", "");
        }

        private static void FillBase(PdfAcroField.PdfAcroFieldCollection fields, KlasseBase k)
        {
            fields.Set("Titel", k.Titel);
            fields.Set("Beruf", k.Beruf.Name);
            fields.Set("Bewegung", k.Bewegung);
            fields.Set("Stufe", k.Stufe.ToString());
            fields.Set("Erfahrung", k.Erfahrungspunkte);
            fields.Set("KritWürfel", k.KritWürfel);
            fields.Set("NahSchaden", k.Attribute.Stärke.Modifikator.ToString());
            fields.Set("RK", k.Rüstungsklasse.ToString());
            fields.Set("TP", k.Trefferpunkte.ToString());
            fields.Set("Max", k.Trefferpunkte.ToString());
            fields.Set("Ini", k.Initiative.ToString());
            fields.Set("Aktionswürfel", k.Aktionswürfel);
            fields.Set("Angriff", k.Angriffsmodifikator);
            fields.Set("KritTabelle", k.KritTabelle);
            fields.Set("ModStä", k.Attribute.Stärke.Modifikator.ToString());
            fields.Set("Stä", k.Attribute.Stärke.Value.ToString());
            fields.Set("ModGes", k.Attribute.Geschicklichkeit.Modifikator.ToString());
            fields.Set("Ges", k.Attribute.Geschicklichkeit.Value.ToString());
            fields.Set("Aus", k.Attribute.Ausdauer.Value.ToString());
            fields.Set("ModAus", k.Attribute.Ausdauer.Modifikator.ToString());
            fields.Set("Per", k.Attribute.Persönlichkeit.Value.ToString());
            fields.Set("ModPer", k.Attribute.Persönlichkeit.Modifikator.ToString());
            fields.Set("Glü", k.Attribute.Glück.Value.ToString());
            fields.Set("ModGlü", k.Attribute.Glück.Modifikator.ToString());
            fields.Set("Int", k.Attribute.Intelligenz.Value.ToString());
            fields.Set("ModInt", k.Attribute.Intelligenz.Modifikator.ToString());
            fields.Set("NahAngriff", k.Attribute.Stärke.Modifikator.ToString());
            fields.Set("FernSchaden", "");
            fields.Set("FernAngriff", k.Attribute.Geschicklichkeit.Modifikator.ToString());
            fields.Set("RefRW", k.Reflexe.ToString());
            fields.Set("ZähRW", k.Zähigkeit.ToString());
            fields.Set("WillRW", k.Willenskraft.ToString());
            fields.Set("Glückswurf", k.Attribute.Glück.Modifikator.ToString());
            fields.Set("Sprachen", string.Join('\n', k.Sprachen));
            fields.Set("Gesinnung", k.Gesinnung.ToString());
            fields.Set("Waffen", $"{k.Beruf.Startwaffe} ({k.Beruf.Schaden})");
            fields.Set("Ausrüstung", $"{k.Beruf.Handelsware}\n{k.Ausrüstung.Gegenstand} ({k.Ausrüstung.Preis})");
            fields.Set("Schätze", k.Startkapital);
            fields.TrySet("Notizen", $"{k.Geburtszeichen.Name}: {k.Geburtszeichen.Schicksalswurf} ({k.Geburtszeichen.Bonus})");
        }

        public static MemoryStream ErzeugeNullerBogen(Character[] c)
        {
            using var pdf = OpenTemplate("Null_4.pdf");

            DrawNullCharacter(c[0], pdf.AcroForm!, 1);
            DrawNullCharacter(c[1], pdf.AcroForm!, 2);
            DrawNullCharacter(c[2], pdf.AcroForm!, 3);
            DrawNullCharacter(c[3], pdf.AcroForm!, 4);

            var stream = new MemoryStream();
            pdf.Save(stream, false);
            
            return stream;
        }

        private static void DrawNullCharacter(Character c, PdfAcroForm form, int character)
        {
            var fields = form.Fields;
            fields.Set($"Beruf{character}", c.Beruf.Name);
            fields.Set($"Stufe{character}", "0");
            fields.Set($"Ep{character}", "0");
            fields.Set($"St{character}", c.Attribute.Stärke.Value.ToString());
            fields.Set($"StMod{character}", c.Attribute.Stärke.Modifikator.ToString());
            fields.Set($"Ge{character}", c.Attribute.Geschicklichkeit.Value.ToString());
            fields.Set($"GeMod{character}", c.Attribute.Geschicklichkeit.Modifikator.ToString());
            fields.Set($"Au{character}", c.Attribute.Ausdauer.Value.ToString());
            fields.Set($"AuMod{character}", c.Attribute.Ausdauer.Modifikator.ToString());
            fields.Set($"Pe{character}", c.Attribute.Persönlichkeit.Value.ToString());
            fields.Set($"PeMod{character}", c.Attribute.Persönlichkeit.Modifikator.ToString());
            fields.Set($"In{character}", c.Attribute.Intelligenz.Value.ToString());
            fields.Set($"InMod{character}", c.Attribute.Intelligenz.Modifikator.ToString());
            fields.Set($"Gl{character}", c.Attribute.Glück.Value.ToString());
            fields.Set($"GlMod{character}", c.Attribute.Glück.Modifikator.ToString());
            fields.Set($"R{character}", c.Reflexe);
            fields.Set($"Z{character}", c.Zähigkeit);
            fields.Set($"W{character}", c.Willenskraft);
            fields.Set($"TpMax{character}", c.Trefferpunkte.ToString());
            fields.Set($"TpCur{character}", c.Trefferpunkte.ToString());
            fields.Set($"Rk{character}", c.Rüstungsklasse.ToString());
            fields.Set($"KampfZ1_{character}", $"{c.Beruf.Startwaffe} ({c.Beruf.Schaden})");
            fields.Set($"Notizen{character}", c.Beruf.Rassenvorteile());
            fields.Set($"Ausruestung{character}", $"{c.Beruf.Handelsware}\n{c.Ausrüstung.Gegenstand} {c.Ausrüstung.Preis}\n{c.Startkapital}");
            fields.Set($"BesFaehigk{character}", $"{c.Geburtszeichen.Name}: {c.Geburtszeichen.Schicksalswurf} ({c.Geburtszeichen.Bonus})");
        }
    }
}
