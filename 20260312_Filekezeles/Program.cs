using System.Text;
namespace _20260312_Filekezeles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fájlNév = "európa.csv";
            List<Ország> országok = new List<Ország>();
            if (File.Exists(fájlNév))
            {
                országok = File.ReadLines(fájlNév, Encoding.UTF8)
                               .Skip(1)
                               .Select(sor => new Ország(sor))
                               .ToList();
            }

            StreamWriter sw = new StreamWriter("teszt.txt", false, Encoding.UTF8);
            sw.WriteLine("Ez egy teszt.");
            sw.WriteLine($"{DateTime.Now.ToLongDateString()}: A fájlban {országok.Count} adatsor van.");
            sw.Flush();
            sw.Close();

            //List<Ország> országok = new List<Ország>();
            //FileStream fs = File.OpenRead(fájlNév);
            //StreamReader sr = new StreamReader(fs);
            //string fejléc = sr.ReadLine();
            //while (!sr.EndOfStream)
            //{
            //    string sor = sr.ReadLine();
            //    //Ország;Terület;Lakosságszám;Népsűrűség;GDP;Főváros;
            //    országok.Add(new Ország(sor));
            //}
            //sr.Close();

            Console.WriteLine($"A fájlban {országok.Count} adatsor van.");
        }
    }
}
