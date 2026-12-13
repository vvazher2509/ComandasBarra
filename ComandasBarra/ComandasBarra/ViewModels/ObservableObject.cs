using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace ComandasBarra.ViewModels
{
    // Clase base que avisa a la vista cuando cambia una propiedad
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // '[CallerMemberName]' pone solo el nombre de la propiedad que llama
        protected void OnPropertyChanged([CallerMemberName] string? nombre = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }

        // Asigna y avisa solo si el valor cambia y devuelve 'true' si cambió
        protected bool SetProperty<T>(ref T campo, T valor, [CallerMemberName] string? nombre = null)
        {
            if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
            campo = valor;
            OnPropertyChanged(nombre);
            return true;
        }
    }
}
