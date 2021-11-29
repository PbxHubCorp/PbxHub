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
        Task<(IEnumerable<ToolTip>, int)> GetToolTips(string category, int pageNumber, int pageSize, string searchText);
        bool UpdateToolTip(ToolTip toolTip);
        IEnumerable<ToolTip> GetToolTipsByCategory(string category);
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

        public async Task<(IEnumerable<ToolTip>, int)> GetToolTips(string category, int pageNumber, int pageSize, string searchText)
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
                tooltips.AddRange(GetToolTipsByCategory(category).ToList());
            }

            if (string.IsNullOrEmpty(searchText) == false)
            {
                tooltips = tooltips
                    .FindAll(x => (x.name.ToLower().Contains(searchText.ToLower()) || x.description.ToLower().Contains(searchText.ToLower())));
            }

            totalNumber = tooltips.Count;
            tooltips = tooltips
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (tooltips, totalNumber);
        }

        public bool UpdateToolTip(ToolTip toolTip)
        {
            try
            {
                string json = File.ReadAllText($"wwwroot/tooltips/{toolTip.category}.json");
                var toolTips = JsonConvert.DeserializeObject<ToolTip[]>(json).ToList();
                int index = toolTips.FindIndex(x => x.name.ToLower() == toolTip.name.ToLower());
                toolTips.RemoveAt(index);
                toolTips.Insert(index, toolTip);
                string output = JsonConvert.SerializeObject(toolTips, Formatting.Indented);
                File.WriteAllText($"wwwroot/tooltips/{toolTip.category}.json", output);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<ToolTip> GetToolTipsByCategory(string category)
        {
            string json = File.ReadAllText($"wwwroot/tooltips/{category}.json");
            return JsonConvert.DeserializeObject<ToolTip[]>(json);
        }
    }
}
