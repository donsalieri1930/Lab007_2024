using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab07;

public enum Status
{
    Failed,
    OverLoaded,
    Running,
    Stopped
}

internal class Server : IAddressable, INotifyPropertyChanged
{

    public string Address { get; }
    private string _name;
    public string Name // wazny schemat
    {
        get => _name;
        set
            {
            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
    }
    private Status _status;
    public Status Status
    {
        get => _status;
        set
        {
            _status = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
        }
    }
    private double _load;
    public double Load
    {
        get => _load;
        set
        {
            _load = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Load)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public Server(string address, string name, Status status = Status.Stopped, double load = 0)
    {
        // nie przypisywac do wlasciwosci zeby nie bylo eventu!!
        // address jest ok bo nie ma eventu
        Address = address;
        _name = name;
        _status = status;
        _load = load;
    }

    public override string ToString()
    {
        return $"{Name} [{Address}]";
    }

}
