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
        private DateTime _dataCreacio = DateTime.Today;
        private DateTime _dataPrevisio;
        private Prioritat _prioritat = Prioritat.Baixa;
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
            set { _dataCreacio = value.Date; }
        }
        public DateTime DataPrevisio
        {
            get { return _dataPrevisio; }
            set { _dataPrevisio = value.Date; }
        }
        public Prioritat Prioritat
        {
            get { return _prioritat; }
            set { _prioritat = value; }
        }
        public int ColumnaId
        {
            get { return _columnaId; }
            set { _columnaId = value; }
        }
        public int? ResponsableId
        {
            get { return _responsableId; }
            set { _responsableId = value; }
        }
        public string Codi
        {
            get { return ("#" + Id.ToString("000")); }
        }

        // Mètodes
    }
}
