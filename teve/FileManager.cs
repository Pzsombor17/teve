using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teve
{
    public class FileManager
    {
        public static List<teve> Readfile(string fileName)
        {
            List<teve> sorok = new List<teve>();
            try
            {
                foreach (string sor in File.ReadAllLines(fileName, Encoding.UTF8))
                {
                    string[] temp = sor.Split(";");

                    if (temp.Length == 3)
                    {
                        sorok.Add(new teve(temp));
                    }
                    

                }
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
            return sorok;

        }
    }
}


