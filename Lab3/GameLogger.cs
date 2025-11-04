using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab3
{
    public class GameLogger
    {
        private static GameLogger instance;

        private GameLogger() { }

        public static GameLogger getInstance()
        {
            if (instance == null) instance = new GameLogger();
            return instance;
        }

        public void log(string message)
        {
            Console.WriteLine("[GAME LOG]: " + message);
        }
    }
}
