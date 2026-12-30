using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class DemoRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ActivityType { get; set; }
        public string CompanyName { get; set; }
        public Nullable<bool> IsDone { get; set; }
        public int? ProgramId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(ProgramId))]
        public virtual OurProgram OurProgram { get; set; }
    }
}
