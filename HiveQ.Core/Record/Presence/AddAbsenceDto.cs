

namespace HiveQ.Core.Record.Presence
{
    public class AddAbsenceDto
    {
        public int UserMatricule { get; set; }
        public string? RefProduit { get; set; }
        public bool EstPresent { get; set; }
        public string? Motif { get; set; }
    }

}
