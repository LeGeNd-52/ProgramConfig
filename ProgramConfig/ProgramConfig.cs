using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic12_2
{
    internal class ProgramConfig
    {
        internal const string version = "1.0b";
        internal const string devname = "Matvey";

        internal static void info() { Console.WriteLine($"Версия: {version}, Разработчик: {devname}"); }
    }
}
