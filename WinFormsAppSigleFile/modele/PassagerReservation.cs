using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAppSigleFile.modele
{
    internal class PassagerReservation
    {
        public int CodePassager { get; set; }
        public  string? Nom { get; set; }
        public  string? Prenom { get; set; }
        public  string? Statut { get; set; }

        public int? CodeReservation { get; set; }
        public DateTime? DateReservation { get; set; }
        public string? StatutReservation { get; set; }
    }
}
