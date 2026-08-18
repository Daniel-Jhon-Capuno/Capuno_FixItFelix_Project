using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capuno_FixItFelix_Project.Model.Colors
{
    internal class Shade
    {
        // Base Color: #2A3B19 -> RGB(42, 59, 25)

      
        // SHADES (Base color mixed with Black)
       

        // Base Color (0% Black)
        public Color deepOlive = Color.FromArgb(42, 59, 25);

        // 10% Black
        public Color darkOlive = Color.FromArgb(38, 53, 23);

        // 20% Black
        public Color forestOlive = Color.FromArgb(34, 47, 20);

        // 30% Black
        public Color deepForest = Color.FromArgb(29, 41, 18);

        // 40% Black
        public Color huntergreen = Color.FromArgb(25, 35, 15);

        // 50% Black
        public Color darkhunter = Color.FromArgb(21, 30, 12);

        // 60% Black
        public Color shadowgreen = Color.FromArgb(17, 24, 10);

        // 70% Black
        public Color onyxgreen = Color.FromArgb(13, 18, 8);

        // 80% Black
        public Color onyx = Color.FromArgb(8, 12, 5);

        // 90% Black
        public Color nearBlack = Color.FromArgb(4, 6, 3);

        // 100% Black
        public Color pureBlack = Color.FromArgb(0, 0, 0);
    }
}