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
            return $"csapat neve: {nev}, tevecsapat: {String.Join(",", tevecsapat)}";
        }
        public void tevehozzaadas(teve teve)
        {
            this.tevecsapat.Add(teve);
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
        int legidosebb = 0;
        public teve LegidosebbTeve()
        {
            teve legidosebb = this.tevecsapat[0];
            foreach (teve teve in this.tevecsapat)
            {
                if (teve.kor > legidosebb.kor)
                {
                    legidosebb = teve;
                }
            }
            return legidosebb;
        }
    }
}
