using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI
{
    class Program
    {
        static void Main(string[] args)
        {
            int option = int.Parse(Console.ReadLine());
            string from;
            string to;
            switch(option)
            {
                case 0:
                    from = Console.ReadLine();
                    to = Console.ReadLine();
                    byte[] array = File.ReadAllBytes(from);
                    Magic.Act(to, array);
                    break;
                case 1:
                    from = Console.ReadLine();
                    to = Console.ReadLine();
                    DirectoryInfo dir = new DirectoryInfo(from);
                    FileInfo[] files = dir.GetFiles();
                    Bitmap[] bitmaps = new Bitmap[files.Length];
                    for (int i = 0; i < bitmaps.Length;i++ )
                    {
                        bitmaps[i] = (Bitmap)Bitmap.FromFile(files[i].FullName);
                    }
                    Bitmap result = new Bitmap(bitmaps[0].Width * bitmaps.Length, bitmaps[0].Height);
                    Graphics gph = Graphics.FromImage(result);
                    gph.Clear(Color.Transparent);
                    for (int i = 0; i < bitmaps.Length; i++)
                    {
                        gph.DrawImage(bitmaps[i], new RectangleF(i * bitmaps[i].Width, 0, bitmaps[i].Width, bitmaps[i].Height));
                    }
                    result.Save(to+".png");
                    break;
            }
            Console.WriteLine("teh end");
            Console.ReadLine();
        }
    }
}
