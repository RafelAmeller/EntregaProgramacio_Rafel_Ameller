using System;
using System.Collections.Generic;
using System.Text;

namespace GestorMusica
{
    internal class Podcast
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

        public string Presentador { get; set; }

        public int NumeroEpisodi { get; set; }

        public TemaPodcast Tema { get; set; }

        public Podcast()
        {
        }

        public Podcast(string id, string titol, string autor, int anyCreacio,
            List<string> etiquetes, string rutaFitxer, string genere,
            Bitrate bitrate, TimeSpan durada, bool esStereo, TemaPodcast tema)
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
            Tema = tema;
        }

        public Podcast(string liniaCSV)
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

            string textBitrate = parts[7];
            if (textBitrate == "Kbps64") BitrateKBPS = Bitrate.Kbps64;
            else if (textBitrate == "Kbps96") BitrateKBPS = Bitrate.Kbps96;
            else if (textBitrate == "Kbps128") BitrateKBPS = Bitrate.Kbps128;
            else BitrateKBPS = Bitrate.Kbps192;

            EsStereo = bool.Parse(parts[8]);

            Durada = new TimeSpan(0, 0, int.Parse(parts[9]));

            Presentador = parts[10];

            NumeroEpisodi = int.Parse(parts[11]);

            string temaTexto = parts[12].Split('|')[0];

            if (temaTexto == "Tecnologia") Tema = TemaPodcast.Tecnologia;
            else if (temaTexto == "Societat") Tema = TemaPodcast.Societat;
            else if (temaTexto == "Cultura") Tema = TemaPodcast.Cultura;
            else if (temaTexto == "Psicologia") Tema = TemaPodcast.Psicologia;
            else if (temaTexto == "Hàbits") Tema = TemaPodcast.Habits;
      
        }

        public override string ToString()
        {
            return "[Podcast] " + Titol + " (" + AnyCreacio + ") - " + Autor;
        }

        public override bool Equals(object obj)
        {
            bool iguals;

            if (obj == null) iguals = false;
            else if (obj is not Podcast) iguals = false;
            else
            {
                Podcast altrePodcast = (Podcast)obj;
                iguals = this.Id == altrePodcast.Id;
            }
            return iguals;

        }
    }
}
