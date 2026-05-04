using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teve
{
    public class teve
    {
        public string fajta { get; set; }
        public string szin { get; set; }
        public int kor { get; set; }
        public double teherbiras { get; set; }

        
        public teve(string[] data)
        {
            this.fajta = data[0];
            this.szin = data[1];
            this.kor = int.Parse(data[2]);
            this.teherbiras = double.Parse(data[3]);
        }
        public teve(string fajta, string szin, int kor, double teherbiras)
        {
            this.fajta = fajta;
            this.szin = szin;
            this.kor = kor;
            this.teherbiras = teherbiras;
        }
        public teve()
        {
            fajta = fajta;
            szin = szin;
            kor = kor;
            teherbiras = teherbiras;

        }
        public override string ToString()
        {
            return $"teve fajtaja: {fajta}, szine: {szin}, kora: {kor}, teherbirasa: {teherbiras}";
        }
    }
}






