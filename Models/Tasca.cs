using ProjecteKanban.Helpers;
using System;

namespace ProjecteKanban.Models
{
    public class Tasca : ObservableObject
    {
        // Atributs
        private int _id;
        private string _descripcio;
        private DateTime _dataCreacio = DateTime.Today;
        private DateTime _dataPrevisio;
        private Prioritat _prioritat = Prioritat.Baixa;
        private int _columnaId;
        private int? _responsableId;

        // Accessors
        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Codi));
            }
        }
        public string Descripcio
        {
            get { return _descripcio; }
            set
            {
                _descripcio = value;
                OnPropertyChanged();
            }
        }
        public DateTime DataCreacio
        {
            get { return _dataCreacio; }
            set
            {
                _dataCreacio = value.Date;
                OnPropertyChanged();
            }
        }
        public DateTime DataPrevisio
        {
            get { return _dataPrevisio; }
            set
            {
                _dataPrevisio = value.Date;
                OnPropertyChanged();
            }
        }
        public Prioritat Prioritat
        {
            get { return _prioritat; }
            set
            {
                _prioritat = value;
                OnPropertyChanged();
            }
        }
        public int ColumnaId
        {
            get { return _columnaId; }
            set
            {
                _columnaId = value;
                OnPropertyChanged();
            }
        }
        public int? ResponsableId
        {
            get { return _responsableId; }
            set
            {
                _responsableId = value;
                OnPropertyChanged();
            }
        }
        public string Codi
        {
            get { return ("#" + Id.ToString("000")); }
        }

        // Mètodes
        public bool EsPotMoureDeToDo()
        {
            return ResponsableId != null;
        }
    }
}
