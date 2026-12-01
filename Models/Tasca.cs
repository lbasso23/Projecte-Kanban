using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjecteKanban.Models
{
    public class Tasca
    {
        // Atributs
        private int _id;
        private string _descripcio;
        private DateTime _dataCreacio;
        private DateTime _dataPrevisio;
        private Prioritat _prioritat;
        private int _columnaId;
        private int? _responsableId;

        // Accessors
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string Descripcio
        {
            get { return _descripcio; }
            set { _descripcio = value; }
        }
        public DateTime DataCreacio
        {
            get { return _dataCreacio; }
            set { _dataCreacio = value; }
        }
        public DateTime DataPrevisio
        {
            get { return _dataPrevisio; }
            set { _dataPrevisio = value; }
        }
        public Prioritat Prioritat
        {
            get { return _prioritat; }
            set { _prioritat = value; }
        }

        // Mètodes
    }
}
