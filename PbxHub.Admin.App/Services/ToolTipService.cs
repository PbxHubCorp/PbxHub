using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.App.Services
{
    public interface IToolTipService
    {
        public IEnumerable<string> GetCategories();
        public (IEnumerable<ToolTip>, int) GetToolTips(ToolTipListParameters param);
        public bool UpdateToolTip(ToolTip toolTip);
        public IEnumerable<ToolTip> GetToolTipsByCategory(string category);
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

        public (IEnumerable<ToolTip>, int) GetToolTips(ToolTipListParameters param)
        {
            List<ToolTip> tooltips = new List<ToolTip>();
            int totalNumber = 0;
            string json = string.Empty;

            if (param.Category.ToLower() == "all")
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
                tooltips.AddRange(GetToolTipsByCategory(param.Category).ToList());
            }

            if (string.IsNullOrEmpty(param.SearchTerm) == false)
            {
                tooltips = tooltips
                    .FindAll(x => (x.name.ToLower().Contains(param.SearchTerm.ToLower()) || x.description.ToLower().Contains(param.SearchTerm.ToLower())));
            }

            totalNumber = tooltips.Count;
            tooltips = tooltips
                .Skip((param.PageNumber - 1) * param.PageSize)
                .Take(param.PageSize)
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
