using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Models
{
    public class GateConfig
    {
        public string GateName { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string DefaultVehicleType { get; set; } = ""; // "Xe Máy", "Ô Tô", "Xe Tải"
    }
}
