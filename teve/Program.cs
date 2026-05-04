namespace teve
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileManager fileManager = new FileManager();
            List<teve> tevek = fileManager.ReadFile("teve.csv");
            

            foreach (teve teve in tevek)
            {
                Console.WriteLine(teve);
            }
            csapat csapat1 = new csapat("csapat1");
            csapat csapat2 = new csapat("csapat2");
            for (int i = 0; i < tevek.Count; i++)
            {
                if (i % 2 == 0)
                {
                    csapat1.tevehozzaadas(tevek[i]);
                }
                else
                {
                    csapat2.tevehozzaadas(tevek[i]);
                }
            }
            Farm farm = new Farm("Farm1");
            farm.hozzaadas(csapat1);
            farm.hozzaadas(csapat2);
            double osszteherbiras = 0;
            foreach (csapat csapat in farm.csapatok)
            {
                osszteherbiras += csapat.összteherbiras();
            }
            Console.WriteLine($"Az Osszteherbirasa a csapatoknak{osszteherbiras}");
            double atlagEletkor = 0;
            foreach (csapat csapat in farm.csapatok)
            {
                atlagEletkor += csapat.atlageletkor();
            }
            Console.WriteLine($"Az atlagEletkor {atlagEletkor}");
            teve legidosebb = csapat1.tevecsapat[0];
            foreach (csapat csapat in farm.csapatok)
            {
                if (legidosebb.kor < csapat.LegidosebbTeve().kor)
                {
                    legidosebb = csapat.LegidosebbTeve();
                }
            }
            Console.WriteLine($"A legidosebb teve: {legidosebb}");
            Console.WriteLine($"A legnagyobb teherbirasu csapat: {farm.LegnagyobbTeherbirasuCsapat().nev}");
        }
    }
}
