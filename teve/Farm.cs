using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using teve;

namespace teve
{
    public class Farm 
    {
        public List<csapat> csapatok { get; set; }
        public string nev { get; set; }

        public Farm()
        {
            csapatok = csapatok;
            nev = nev;
        }
        public Farm(string nev)
        {
            this.nev = nev;
        }

        public void hozzaadas(csapat csapat)
        {
            csapatok.Add(csapat);
        }
        public int tevekSzama()
        {
            int ossz = 0;
            foreach (csapat csapat in csapatok)
            {
                ossz += csapat.tevecsapat.Count;
            }
            return ossz;
        }
        public csapat LegnagyobbTeherbirasuCsapat()
        {
            csapat legnagyobb = this.csapatok[0];
            foreach (csapat csapat in this.csapatok)
            {
                if (csapat.összteherbiras() > legnagyobb.összteherbiras())
                {
                    legnagyobb = csapat;
                }
            }
            return legnagyobb;
        }

    }
}
