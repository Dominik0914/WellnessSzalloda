using System;
using System.Collections.Generic;
using System.Text;

namespace WellnessSzalloda
{
    public class Foglalas
    {
        public string VendegNev { get; set; }
        public string SzobaTipus { get; set; }
        public int EjszakakSzama { get; set; }
        public int VendegekSzama { get; set; }
        public bool WellnessCsomag { get; set; }


        public Foglalas(string sor)
        {
            var adatok = sor.Split(';');
            VendegNev = adatok[0];
            SzobaTipus = adatok[1];
            EjszakakSzama = int.Parse(adatok[2]);
            VendegekSzama = int.Parse(adatok[3]);
            WellnessCsomag = bool.Parse(adatok[4]);
        }
        public int FizetendoOsszeg()
        {
            int szobadij=0;
            if(SzobaTipus=="STANDARD")
            {
                szobadij += 22000*EjszakakSzama;
            }
            else
            {
                szobadij += 38000*EjszakakSzama;
            }

            if (WellnessCsomag)
            {
                szobadij +=EjszakakSzama*VendegekSzama*4500;
            }
            if (EjszakakSzama > 5)
            {
                szobadij = (int)(szobadij * 0.9);
            }
            return szobadij;
        }
        public override string ToString()
        {
            string soba = "";
            if (WellnessCsomag)
            {
                soba = "Wellnessel";
            }    
            else
            {
                soba = "Wellness nélkül";
            }
            return $"{VendegNev} ({SzobaTipus}): {EjszakakSzama} éjszaka, 2 fő [{soba}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
