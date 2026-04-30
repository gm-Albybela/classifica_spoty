namespace Classifica_Spotify
{
    internal class Program
    {

        //punto 2
        static void Titolo(List<string> brani, string artista)
        {
            using (StreamWriter sw = new StreamWriter("titoli_artista.txt"))
            {
                foreach (string brano in brani)
                {
                    if (brano.Contains(artista))
                    {
                        sw.WriteLine(brano.Split("|")[1]);
                    }
                }
            }
        }


        //punto 3
        static void piu3Stream(List<string> brani)
        {
            string[] stream;
            using (StreamWriter sw = new StreamWriter("super_streams.txt"))
            {
                foreach (string s in brani)
                {

                }
            }
        }

        static void ContaBrani(List<string> classi)
        {
            List<string> arti = new List<string>();
            string[] splitto;
            for (int i = 0; i < classi.Count; i++)
            {
                splitto = classi[i].Split("|");

                if (!arti.Contains(splitto[2]))
                {
                    arti.Add(splitto[2]);
                }
            }
            foreach (string s in arti)
            {
                Console.WriteLine(s);
            }
        }
        static void Main(string[] args)
        {

            //punto 1
            List<string> classifica = new List<string>();
            string[] riga_split;
            int anno = 0;

            using (StreamReader sw = new StreamReader("Classifica.txt"))
            {
                sw.ReadLine();

                string riga = sw.ReadLine();

                while (riga != null)
                {
                    riga_split = riga.Split('|');
                    anno = Convert.ToInt32((riga_split[3]));

                    if (anno >= 2000)
                    {
                        classifica.Add(riga);
                    }

                    riga = sw.ReadLine();
                }

                foreach (string rig in classifica)
                {
                    Console.WriteLine(rig);
                }

                //punto 2

                Titolo(classifica, "The Weeknd");

                //punto3
                Console.WriteLine("---------------------------------------------------");
                ContaBrani(classifica);


            }
        }
    }
}
