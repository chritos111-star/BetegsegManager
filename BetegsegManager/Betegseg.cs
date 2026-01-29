using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace BetegsegManager
{
    public enum BetegsegTipus
    {
        Bakterialis,
        Virus,
    }
    public enum BetegsegLefolyas
    {
        enyhe,
        heveny,
        veszelyes,
    }
    internal class Betegseg
    {
        public string nev;
        private BetegsegTipus tipus;
        private BetegsegLefolyas lefolyas;

       

        public string Nev { 
        
            get => nev;
            private set
            {
                if(value.Length >= 3)
                {
                    Nev = value;
                }
                else
                {
                    Nev = "Hibás";
                }
            }
               
        }

        public BetegsegTipus Tipus { get => tipus; set => tipus = value; }
        public BetegsegLefolyas Lefolyas { get => lefolyas; set => lefolyas = value; }
        public Betegseg(string nev, BetegsegTipus tipus, BetegsegLefolyas lefolyas)
        {
            Nev = nev;
            Tipus = tipus;
            Lefolyas = lefolyas;
        }
        public override string ToString()
        {
            return $"{Nev}";
        }
        public string CSVFormatum()
        {
            return Nev + ";" + (int)Tipus + ";" + (int)Lefolyas;
        }
        public static void Szerializalas(string fajlNev, Betegseg[] betegsegek)
        {
            StreamWriter kiir = new StreamWriter(fajlNev, false, Encoding.UTF8);
            foreach (Betegseg item in betegsegek)
            {
                kiir.WriteLine(item.CSVFormatum());
            }
            kiir.Close();
        }
        public static Betegseg[] Deszerializalas(string fajlNev)
        {
            string[] sorok = File.ReadAllLines(fajlNev, Encoding.UTF8);
            Betegseg[] betegsegek = new Betegseg[sorok.Length];
            for (int i = 0; i < sorok.Length; i++)
            {
                string[] sor = sorok[i].Split(';');
                betegsegek[i] = new Betegseg(sor[0],
                    (BetegsegTipus)int.Parse(sor[1]),
                    (BetegsegLefolyas)int.Parse(sor[2]));
            }
            return betegsegek;
        }
    }
}
