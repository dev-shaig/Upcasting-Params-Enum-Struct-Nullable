using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Upcasting_Params_Enum_Struct_Nullable.Practice
{
    public abstract class Log : Root
    {
        public override void Growth()
        {
            Console.WriteLine("Growing...");
        }

    }
}
