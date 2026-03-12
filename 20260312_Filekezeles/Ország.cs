using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260312_Filekezeles
{
    internal class Ország
    {
        string név;
        double terület;
        int lakosság;
        int népsűrűség;
        int gdp;
        string főváros;

        public string Név { get => név; set => név = value; }
        public double Terület { get => terület; set => terület = value; }
        public int Lakosság { get => lakosság; set => lakosság = value; }
        public int Népsűrűség { get => népsűrűség; set => népsűrűség = value; }
        public int Gdp { get => gdp; set => gdp = value; }
        public string Főváros { get => főváros; set => főváros = value; }

        public Ország(string sor)
        {
            string[] részek = sor.Split(";");
            this.Név        = részek[0];
            this.Terület    = Convert.ToDouble(részek[1]);
            this.Lakosság   = Convert.ToInt32(részek[2].Replace(" ", ""));
            this.Népsűrűség = Convert.ToInt32(részek[3].Replace(" ", ""));
            this.Gdp        = Convert.ToInt32(részek[4]);
            this.Név        = részek[5];
        }
    }
}
