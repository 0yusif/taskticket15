using System.ComponentModel.DataAnnotations;
using Ticket15N.Models.Base;

namespace Ticket15N.Models
{
    public class Member:BaseEntity
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Job { get; set; }

        public string Img { get; set; }
    }
}
