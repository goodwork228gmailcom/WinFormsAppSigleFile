using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAppSigleFile.modele

{
    internal class Passager
    {
        public Passager()
        {
        }

        public int CodePassager { get; set; }
        public  string? Nom { get; set; }
        public string? Prenom { get; set; }
        public string? Adresse { get; set; }
        public string? Telephone { get; set; }
        public string? Ville { get; set; }
        public string? Pays { get; set; }
        public string? Statut { get; set; }

        public Passager(int codePassager, string nom, string prenom, string adresse, string telephone, string ville, string pays, string statut)
        {
            CodePassager = codePassager;
            Nom = nom;
            Prenom = prenom;
            Adresse = adresse;
            Telephone = telephone;
            Ville = ville;
            Pays = pays;
            Statut = statut;
        }

        public override string ToString()
        {

            return $"Code Passager {CodePassager} , Nom {Nom} , Prenom {Prenom} , Adresse {Adresse} , Telephone {Telephone}" +
                $" Ville {Ville} , Statut {Statut} ";

        }

        
    }

}
