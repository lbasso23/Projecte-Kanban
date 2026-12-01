using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjecteKanban.Models
{
    public class ColumnaEstat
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
            set { _id = value; }
        }
        public string Nom
        {
            get { return _nom; }
            set { _nom = value; }
        }
        public int Ordre
        {
            get { return _ordre; }
            set { _ordre = value; }
        }
        public bool Fixe
        {
            get { return _fixe;}
            set { _fixe = value; }
        }

        // Mètodes
    }
}
