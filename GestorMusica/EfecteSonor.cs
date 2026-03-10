using System;
using System.Collections.Generic;
using System.Text;

namespace GestorMusica
{
    internal class EfecteSonor
    {
        public string Id { get; set; }
        public string Titol { get; set; }
        public string Autor { get; set; }
        public int AnyCreacio { get; set; }
        public List<string> Etiquetes { get; set; }
        public string RutaFitxer { get; set; }
        public string Genere { get; set; }
        public Bitrate BitrateKBPS { get; set; }
        public TimeSpan Durada { get; set; }
        public bool EsStereo { get; set; }

        public EfecteSonor()
        {
        }

        public EfecteSonor(string id, string titol, string autor, int anyCreacio,
            List<string> etiquetes, string rutaFitxer, string genere,
            Bitrate bitrate, TimeSpan durada, bool esStereo)
        {
            Id = id;
            Titol = titol;
            Autor = autor;
            AnyCreacio = anyCreacio;
            Etiquetes = etiquetes;
            RutaFitxer = rutaFitxer;
            Genere = genere;
            BitrateKBPS = bitrate;
            Durada = durada;
            EsStereo = esStereo;
        }

        public EfecteSonor(string liniaCSV)
        {
            string[] parts = liniaCSV.Split(';');

            Id = parts[0];
            Titol = parts[1];
            Autor = parts[2];
            AnyCreacio = Convert.ToInt32(parts[3]);

            Etiquetes = new List<string>();
            string[] tags = parts[4].Split('|');

            foreach (string t in tags)
            {
                Etiquetes.Add(t);
            }

            RutaFitxer = parts[5];
            Genere = parts[6];

            BitrateKBPS = Bitrate.Kbps128;
            Durada = new TimeSpan();
            EsStereo = true;
        }

        public override string ToString()
        {
            return "[EfecteSonor] " + Titol + " (" + AnyCreacio + ") - " + Autor;
        }

        public override bool Equals(object obj)
        {
            bool iguals;

            if (obj == null) iguals = false;
            else if (obj is not EfecteSonor) iguals = false;
            else
            {
                EfecteSonor altreEfecteSonor = (EfecteSonor)obj;
                iguals = this.Id == altreEfecteSonor.Id;
            }

            return iguals;
        }


    }
}
