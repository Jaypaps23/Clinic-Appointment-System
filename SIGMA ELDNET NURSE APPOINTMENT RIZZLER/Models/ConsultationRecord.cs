using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class ConsultationRecord
    {
        [Key]
        public int Cons_id { get; set; }
        public int App_id { get; set; }
        public int Pt_id { get; set; }
        public int Doc_id { get; set; }
        public DateTime Cons_date { get; set; }
        public string Cons_symptoms { get; set; } = string.Empty;
        public string Cons_diagnosis { get; set; } = string.Empty;
        public string Cons_treatment_notes { get; set; } = string.Empty;
        public string Cons_prescription { get; set; } = string.Empty;
        public bool Cons_is_confidential { get; set; }
    }
}