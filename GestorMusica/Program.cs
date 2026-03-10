using GestorMusica;

public enum Bitrate
{
    Kbps64,
    Kbps96,
    Kbps128,
    Kbps192,
    Kbps360
}

[Flags]
public enum TemaPodcast
{
    Habits,
    Tecnologia,
    Benestar,
    Creativitat,
    Futur,
    Negocis,
    Cultura,
    Psicologia,
    Productivitat,
    Societat
}

class Program
{
    static void Main(string[] args)
    {

        const string rutaFitxer = "Cansons.csv";
        const string rutaFitxerPodcasts = "Podcats.csv";
        const string rutaFitxerAudiollibres = "Audiollibres.csv";
        const string rutaFitxerPartitures = "Partitures.csv";
        const string rutaFitxerEfectes = "Sons.csv";


        List<Canco> cancons = new List<Canco>();
        List<Podcast> podcasts = new List<Podcast>();
        List<Audiollibre> audiollibres = new List<Audiollibre>();
        List<Partitura> partitures = new List<Partitura>();
        List<EfecteSonor> efectes = new List<EfecteSonor>();

        // LECTURA DE CANÇONS
        StreamReader srCancons = new StreamReader(rutaFitxer);
        srCancons.ReadLine();
        string linia = srCancons.ReadLine();

        while(linia != null)
        {
            Canco novaCanco = new Canco(linia);
            cancons.Add(novaCanco);

            linia = srCancons.ReadLine();
        }

        srCancons.Close();

        ImprimirLlista(cancons);

        //LECTURA DE PODCASTS

        StreamReader srPodcats = new StreamReader(rutaFitxerPodcasts);
        srPodcats.ReadLine();
        string liniaPodcats = srPodcats.ReadLine();

        while (liniaPodcats != null)
        {
            Podcast nouPodcast = new Podcast(liniaPodcats);
            podcasts.Add(nouPodcast);

            liniaPodcats = srPodcats.ReadLine();
        }

        srPodcats.Close();



        ImprimirLlista(podcasts);
    }

    static void ImprimirLlista<T>(List<T> llista)
    {
        foreach (T element in llista)
        {
            Console.WriteLine(element);
        }
    }
}