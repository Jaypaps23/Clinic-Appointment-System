using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class ConsultationRecord
    {
        [Key]
        public int ConsId { get; set; }
        public int AppId { get; set; }
        public int PtId { get; set; }
        public int DocId { get; set; }
        public DateTime ConsDate { get; set; }
        public string ConsSymptoms { get; set; } = string.Empty;
        public string ConsDiagnosis { get; set; } = string.Empty;
        public string ConsTreatmentNotes { get; set; } = string.Empty;
        public string ConsPrescription { get; set; } = string.Empty;
        public bool ConsIsConfidential { get; set; }
    }
}