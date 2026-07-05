using System.ComponentModel.DataAnnotations;

namespace nationalParkAPI.Models
{
    public class NationalPark
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string state { get; set; }
        public byte[]? Picture{ get; set; }
        public DateTime Created { get; set; }
        public DateTime Established { get; set; }
    }

}
