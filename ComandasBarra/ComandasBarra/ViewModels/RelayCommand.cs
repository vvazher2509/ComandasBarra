using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ComandasBarra.ViewModels
{
    // ICommand mínimo que guarda la acción y la ejecuta
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _ejecutar;
        public RelayCommand(Action<object?> ejecutar)
        {
            _ejecutar = ejecutar;
        }
        public event EventHandler? CanExecuteChanged { 
            add { } 
            remove { } 
        } // nunca cambia ya que siempre se puede ejecutar
        public bool CanExecute(object? parametro) 
        {
            return true;
        }
        public void Execute(object? parametro)
        {
            _ejecutar(parametro);
        }
    }
}
