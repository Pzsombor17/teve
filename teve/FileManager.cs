using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teve
{
    internal class FileManager
    {
        public FileManager() { }
        public List<teve> ReadFile(string path)
        {
            List<teve> tevek = new List<teve>();
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] data = line.Split(';');
                teve teve = new teve(data);
                tevek.Add(teve);
            }
            return tevek;
        }
    }
}


