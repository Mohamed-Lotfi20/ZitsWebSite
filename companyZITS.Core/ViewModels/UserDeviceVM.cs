using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.ViewModels
{
    public class UserDeviceVM
    {
        public int Id {  get; set; }
        public string FCM { get; set; }
        public string DeviceName { get; set; }
        public bool? IsLogin { get; set; }
    }
}
