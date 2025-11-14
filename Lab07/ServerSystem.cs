using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab07
{
    internal class ServerSystem: INotyfyingCollection<Server>
    {
        public event EventHandler<CollectionChangedEventArgs<Server>>? ElementAdded; // jesli implementujemy interfejs z eventami trzeba powtorzyc delaracje!!!
        public event EventHandler<CollectionChangedEventArgs<Server>>? ElementRemoved;
        public event EventHandler<ElementPropertyChangedEventArgs<Server>>? ElementPropertyChanged;
        public void OnServerPropertyChanged(object? sender, PropertyChangedEventArgs e) // zawsze sender + jakis obiekt EventArgs
        {
            if (sender is Server server)
            {
                ElementPropertyChanged?.Invoke(this, new ElementPropertyChangedEventArgs<Server>(e.PropertyName ?? "", server));
            }
        }
        private Dictionary<string, Server> servers;
        
        public bool Add(Server server)
        {
            if (servers.ContainsKey(server.Name))
                return false;

            servers.Add(server.Address, server);
            server.PropertyChanged += OnServerPropertyChanged;
            ElementAdded?.Invoke(this, new CollectionChangedEventArgs<Server>(server));
            return true;
        }

        public bool Remove(string address)
        {
            if (!servers.ContainsKey(address))
                return false;
            Server server = servers[address];
            server.PropertyChanged -= OnServerPropertyChanged; // pamietac zeby odsubowac
            ElementRemoved?.Invoke(this, new CollectionChangedEventArgs<Server>(server));
            servers.Remove(address);
            return true;
        }

        public IEnumerator<Server> GetEnumerator()
        {
            foreach (string address in servers.Keys)
            {
                yield return servers[address];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public ServerSystem()
        {
            servers = new Dictionary<string, Server>();
        }
    }
}
