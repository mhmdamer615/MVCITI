using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraningMangement.BLL.VM
{
    public class InstructorVM
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        public string Bio { get; set; }

        [Required]
        public string Specialization { get; set; } 

        public bool IsActive { get; set; }
    }
}
