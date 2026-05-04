using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teve
{
    public class csapat
    {
      public List<teve> tevecsapat { get; set; }
      public string nev { get; set; }

        public csapat()
        {
            tevecsapat = tevecsapat;
            nev = nev;
        }
        public csapat(string nev)
        {
            this.nev = nev;
        }
        public csapat(List<teve> tevecsapat, string nev)
        {
            this.tevecsapat = tevecsapat;
            this.nev = nev;
        }
        public override string ToString()
        {
            return $"csapat neve: {nev}, tevecsapat: {string.Join(", ", tevecsapat)}";
        }
        public void hozzaadas(teve teve)
        {
            tevecsapat.Add(teve);
        }
        public double összteherbiras()
        {
            double ossz = 0;
            foreach (teve teve in tevecsapat)
            {
                ossz += teve.teherbiras;
            }
            return ossz;
        }
        public double atlageletkor()
        {
            double ossz = 0;
            foreach (teve teve in tevecsapat)
            {
                ossz += teve.kor;
            }
            return ossz / tevecsapat.Count;
        }
        public string legidosebb()
        {
            int max = 0;
            string nev = "";
            foreach (teve teve in tevecsapat)
            {
                if (teve.kor > max)
                {
                    max = teve.kor;
                    nev = teve.fajta;
                }
            }
            return nev;
        }

    }
}
