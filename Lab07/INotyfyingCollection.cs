using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab07
{
    internal interface INotyfyingCollection<T>: IEnumerable<T> 
        where T: IAddressable, INotifyPropertyChanged // wazna skladnia: dziediczenie + ograniczenie na T
    {
        bool Add(T item);
        bool Remove(string address);

        public event EventHandler<CollectionChangedEventArgs<T>>? ElementAdded;
        public event EventHandler<CollectionChangedEventArgs<T>>? ElementRemoved;
        public event EventHandler<ElementPropertyChangedEventArgs<T>>? ElementPropertyChanged;
    }

    // customowe klasy argumentow eventu
    public class CollectionChangedEventArgs<T> : EventArgs
    {
        public T Element { get; }
        public CollectionChangedEventArgs(T element)
        {
            Element = element;
        }
    }

    public class ElementPropertyChangedEventArgs<T> : EventArgs
    {
        public string PropertyName { get; }
        public T Element { get; }
        public ElementPropertyChangedEventArgs(string name, T element)
        {
            PropertyName = name;
            Element = element;
        }
    }
}
