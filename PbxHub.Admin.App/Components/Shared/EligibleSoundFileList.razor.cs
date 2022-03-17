using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using MudBlazor;
using PbxHub.Common.Sounds;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleSoundFileList
    {
        [Parameter] public List<SoundFile> SoundFiles { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public SoundFile SelectedSound { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<SoundFile> OnSelectedSoundFile { get; set; }

        private HashSet<SoundFile> SelectedSoundFiles { get; set; }
        private MudTable<SoundFile> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedSoundFiles == null)
            {
                SelectedSoundFiles = new HashSet<SoundFile>();
            }

            if (SelectedSound != null)
            {
                SelectedSoundFiles.Clear();
                SelectedSoundFiles.Add(SelectedSound);
            }

            base.OnParametersSet();
        }

        private async Task<TableData<SoundFile>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchTerm = SearchText
                }
            );

            switch (state.SortLabel)
            {
                case "sound_id":
                    SoundFiles = (SoundFiles.OrderByDirection(state.SortDirection, o => o.soundId)).ToList();
                    break;
                case "file_name":
                    SoundFiles = (SoundFiles.OrderByDirection(state.SortDirection, o => o.soundFile)).ToList();
                    break;
            }

            return new TableData<SoundFile> { TotalItems = TotalItems, Items = SoundFiles };
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task OnSelectedItemsChanged(HashSet<SoundFile> selectedSounds)
        {
            if (selectedSounds.Count > 0)
            {
                SelectedSound = selectedSounds.Last();
                SelectedSoundFiles.Clear();
                SelectedSoundFiles.Add(SelectedSound);
            }
            else
            {
                SelectedSoundFiles.Clear();
                SelectedSound = null;
            }

            await OnSelectedSoundFile.InvokeAsync(SelectedSound);
        }
    }
}
