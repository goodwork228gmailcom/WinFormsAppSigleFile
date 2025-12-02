
namespace WinFormsAppSigleFile.modele
{
    internal class Reservation
    {
        public Reservation()
        {
        }

        public int CodeReservation { get; set; }
        public string? StatutReservation { get; set; }
        public DateTime DateReservation { get; set; }
        public int CodePassager { get; set; }

        public Reservation(int codeReservation, string statutReservation, DateTime dateReservation, int codePassager)
        {
            CodeReservation = codeReservation;
            StatutReservation = statutReservation;
            DateReservation = dateReservation;
            CodePassager = codePassager;
        }
        public override string ToString() {

            return $"Code de Reservation: {CodeReservation} , Statut de reservation: {StatutReservation} ," +
                $" date de reservation: {DateReservation} , code de passager: {CodePassager} ";
        
        }
    }




}
