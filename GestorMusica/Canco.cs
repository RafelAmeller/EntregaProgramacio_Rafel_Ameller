using GestorMusica;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestorMusica
{

    public class Canco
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
        public string Album { get; set; }
        public int NumeroPista { get; set; }




        public Canco() { }

        public Canco(string id = "", string titol = "", string autor = "", int any = 0,
            List<string> etiquetes = null, string ruta = "", string genere = "",
            Bitrate bitrate = Bitrate.Kbps128, TimeSpan durada = new TimeSpan(),
            bool stereo = true)
        {
            Id = id;
            Titol = titol;
            Autor = autor;
            AnyCreacio = any;
            Etiquetes = etiquetes;
            RutaFitxer = ruta;
            Genere = genere;
            BitrateKBPS = bitrate;
            Durada = durada;
            EsStereo = stereo;
        }

        public Canco(string liniaCSV)
        {
            
            string[] parts = liniaCSV.Split(';');

            
            Id = parts[0];
            Titol = parts[1];
            Autor = parts[2];
            AnyCreacio = int.Parse(parts[3]);


            Etiquetes = new List<string>();
            string[] tags = parts[4].Split('|');

            foreach (string t in tags)
            {
                Etiquetes.Add(t);
            }

            RutaFitxer = parts[5];
            Genere = parts[6];

            
            BitrateKBPS = (Bitrate)Enum.Parse(typeof(Bitrate), parts[7]);

            
            EsStereo = bool.Parse(parts[8]);

            Durada = new TimeSpan(0, 0, int.Parse(parts[9]));

            Album = parts[10];

            NumeroPista = int.Parse(parts[11]);


        }

        public override string ToString()
        {
            return "[Canco] " + Titol + " (" + AnyCreacio + ") - " + Autor;
        }

        public override bool Equals(object obj)
        {
            bool iguals;

            if (obj == null) iguals = false;
            else if (obj is not Canco) iguals = false;
            else
            {
                Canco altreCanco = (Canco)obj;
                iguals = this.Id == altreCanco.Id;
            }

            return iguals;
        }


    }
}
