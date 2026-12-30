using companyZITS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.ModelDto
{
    public class ContactDTO
    {
        public string? Mobile {  get; set; }
        public string? Name {  get; set; }
        public string? Address { get; set; }
        public int? UserMenuId { get; set; }
        public int? UserId { get; set; }
        public string? ClientId { get; set; }
        public int? CityId { get; set; }
        public int? GovernmentId { get; set; }
    }
}