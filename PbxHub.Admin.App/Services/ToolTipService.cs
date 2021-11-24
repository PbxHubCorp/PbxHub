using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.App.Services
{
    public interface IToolTipService
    {
        IEnumerable<ToolTip> GetClientToolTips();
    }

    public class ToolTipService : IToolTipService
    {
        public IEnumerable<ToolTip> GetClientToolTips()
        {
            string json = File.ReadAllText("wwwroot/tooltips/clients.json");
            return JsonConvert.DeserializeObject<ToolTip[]>(json);
        }
    }
}
