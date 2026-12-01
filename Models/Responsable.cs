namespace ProjecteKanban.Models
{
    public class Responsable
    {
        // Atributs
        private int _id;
        private string _nom;
        private string _cognom;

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
        public string Cognom
        {
            get { return _cognom; }
            set { _cognom = value; }
        }
        public string NomComplet
        {
            get { return (Nom + " " + Cognom).Trim(); }
        }

        // Mètodes
        public bool EsPotEliminar(int tasquesAssignades)
        {
            return tasquesAssignades == 0;
        }
    }
}
