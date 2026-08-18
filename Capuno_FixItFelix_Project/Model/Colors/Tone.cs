using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capuno_FixItFelix_Project.Model.Colors
{
    internal class Tone
    {
        // Base Color: #2A3B19 -> RGB(42, 59, 25)

     
        // TONES (Base color mixed with Gray - RGB 128,128,128)
        

        // Base Color (0% Gray)
        public Color deepOlive = Color.FromArgb(42, 59, 25);

        // 10% Gray
        public Color mutedOlive = Color.FromArgb(51, 66, 35);

        // 20% Gray
        public Color dustyOlive = Color.FromArgb(59, 73, 46);

        // 30% Gray
        public Color sageGray = Color.FromArgb(68, 80, 56);

        // 40% Gray
        public Color slateMoss = Color.FromArgb(76, 87, 66);

        // 50% Gray
        public Color washedForest = Color.FromArgb(85, 94, 77);

        // 60% Gray
        public Color neutralOlive = Color.FromArgb(94, 100, 87);

        // 70% Gray
        public Color smokySage = Color.FromArgb(102, 107, 97);

        // 80% Gray
        public Color ashOlive = Color.FromArgb(111, 114, 107);

        // 90% Gray
        public Color paleSlate = Color.FromArgb(119, 121, 118);

        // 100% Gray
        public Color pureGray = Color.FromArgb(128, 128, 128);
    }
}