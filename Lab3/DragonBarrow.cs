using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab3
{
    public class DragonBarrow : Location
    {
        public const string _name = "логово дракона";

        protected override Enemy spawnEnemy() => new Dragon();

        protected override string getLocationName() => _name;
    }
}
