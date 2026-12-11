namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class Patient
    {
        public int Pt_id { get; set; }
        public string Pt_fname { get; set; } = string.Empty;
        public string Pt_lname { get; set; } = string.Empty;
        public DateTime Pt_birthday { get; set; }
        public string Pt_gender { get; set; } = string.Empty;
        public string Pt_contact_number { get; set; } = string.Empty;
        public string Pt_email { get; set; } = string.Empty;
        public string Pt_address { get; set; } = string.Empty;
    }
}