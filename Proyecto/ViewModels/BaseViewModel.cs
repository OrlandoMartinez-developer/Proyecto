using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace Proyecto.ViewModels
{
    public class BaseViewModel: INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
    
        protected virtual void OnPropertyChanged([CallerMemberName] string nomprePropiedad = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomprePropiedad));
        }
        public INavigation Navigation;

        protected bool EstablecerPropiedad<T>(ref T almacenamiento, T valor, [CallerMemberName] string nombrePropiedad = null)
        {
            if (EqualityComparer<T>.Default.Equals(almacenamiento, valor))
                return false;
            almacenamiento = valor;
            OnPropertyChanged(nombrePropiedad);
            return true;
        }

        private bool _ocupado;
        public bool Ocupado
        {
            get => _ocupado;
            set => EstablecerPropiedad(ref _ocupado, value);
        }

        private string _titulo;
        public string Titulo
        {
            get => _titulo;
            set => EstablecerPropiedad(ref _titulo, value);
        }
    }
}
