using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab07
{
    static class Extensions
    {
        public static void Shutdown(this ServerSystem system)
        {
            foreach (Server server in system)
            {
                server.Status = Status.Stopped;
                server.Load = 0;
            }
        }
        public static void AddLoadRule(this ServerSystem system, double threshold, Action<Server> rule)
        {
            system.ElementPropertyChanged += (sender, e) => // typy musza sie zgadzac: sender + dobry e
            {
                if (e.PropertyName == "Load" && e.Element.Load > threshold)
                {
                    rule(e.Element);
                }
            };
        }
    }
}
