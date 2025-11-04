using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab3
{
    public class Forest : Location
    {
        public const string _name = "мистический лес";

        protected override Enemy spawnEnemy() => new Goblin();

        protected override string getLocationName() => _name;
    }
}
