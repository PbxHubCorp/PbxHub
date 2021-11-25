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
        IEnumerable<string> GetCategories();
        (IEnumerable<ToolTip>, int) GetToolTips(string category, int pageNumber, int pageSize, string searchText);
        IEnumerable<ToolTip> GetClientToolTips();
        IEnumerable<ToolTip> GetAutoAttendantToolTips();
    }

    public class ToolTipService : IToolTipService
    {
        public IEnumerable<string> GetCategories()
        {
            List<string> categories = new List<string>();

            categories.Add("All");

            DirectoryInfo d = new DirectoryInfo($"wwwroot/tooltips");
            FileInfo[] files = d.GetFiles("*.json");

            foreach(FileInfo file in files)
            {
                var name = Path.GetFileNameWithoutExtension(file.Name);
                categories.Add($"{name}");
            }

            return categories;
        }

        public (IEnumerable<ToolTip>, int) GetToolTips(string category, int pageNumber, int pageSize, string searchText)
        {
            List<ToolTip> tooltips = new List<ToolTip>();
            int totalNumber = 0;
            string json = string.Empty;

            if (category.ToLower() == "all")
            {
                DirectoryInfo d = new DirectoryInfo($"wwwroot/tooltips");
                FileInfo[] files = d.GetFiles("*.json");

                foreach (FileInfo file in files)
                {
                    json = File.ReadAllText($"wwwroot/tooltips/{file.Name}");
                    tooltips.AddRange(JsonConvert.DeserializeObject<ToolTip[]>(json));
                }
            }
            else
            {
                json = File.ReadAllText($"wwwroot/tooltips/{category}.json");
                tooltips.AddRange(JsonConvert.DeserializeObject<ToolTip[]>(json));
            }

            if (string.IsNullOrEmpty(searchText) == false)
            {
                tooltips = tooltips.FindAll(x => x.name.ToLower().Contains(searchText.ToLower()));
            }

            totalNumber = tooltips.Count;
            tooltips = tooltips
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (tooltips, totalNumber);
        }

        public IEnumerable<ToolTip> GetClientToolTips()
        {
            string json = File.ReadAllText("wwwroot/tooltips/Clients.json");
            return JsonConvert.DeserializeObject<ToolTip[]>(json);
        }

        public IEnumerable<ToolTip> GetAutoAttendantToolTips()
        {
            string json = File.ReadAllText("wwwroot/tooltips/AutoAttendants.json");
            return JsonConvert.DeserializeObject<ToolTip[]>(json);
        }
    }
}
