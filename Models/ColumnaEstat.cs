using ProjecteKanban.Helpers;

namespace ProjecteKanban.Models
{
    public class ColumnaEstat : ObservableObject
    {
        // Atributs
        private int _id;
        private string _nom;
        private int _ordre;
        private bool _fixe;

        // Accessors
        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }
        public string Nom
        {
            get { return _nom; }
            set
            {
                _nom = value;
                OnPropertyChanged();
            }
        }
        public int Ordre
        {
            get { return _ordre; }
            set
            {
                _ordre = value;
                OnPropertyChanged();
            }
        }
        public bool Fixe
        {
            get { return _fixe;}
            set
            {
                _fixe = value;
                OnPropertyChanged();
            }
        }

        // Mètodes
    }
}
