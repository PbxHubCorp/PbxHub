using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Sounds;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleSoundFileList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public string SelectedId { get; set; }

        [Parameter] public EventCallback<SoundFile> OnSelectedSoundFile { get; set; }

        [Inject] public IClientsService ClientsService { get; set; }

        private bool _isLoading = true;        
        private MudTable<SoundFile> _table;
        private string _searchText = null;
        private HashSet<SoundFile> _selectedSoundFiles = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<SoundFile>> Reload(TableState state)
        {
            _isLoading = true;
            var soundFiles = new List<SoundFile>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetSoundFilesAsync(ClientId, param);
                soundFiles = response.Data;
                totalItems = response.TotalRecords;

                soundFiles = state.SortLabel switch
                {
                    "sound_id" => (soundFiles.OrderByDirection(state.SortDirection, o => o.soundId)).ToList(),
                    "file_name" => (soundFiles.OrderByDirection(state.SortDirection, o => o.soundFile)).ToList(),
                    _ => soundFiles
                };

                _selectedSoundFiles.Add(soundFiles.Find(
                    x => String.Equals(x.soundId, SelectedId, StringComparison.InvariantCultureIgnoreCase)));
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<SoundFile> { TotalItems = totalItems, Items = soundFiles };
        }

        private async Task OnSelectedItemsChanged(HashSet<SoundFile> selectedSounds)
        {
            if (selectedSounds.Count > 0)
            {
                var selectedSound = selectedSounds.Last();
                _selectedSoundFiles.Clear();
                _selectedSoundFiles.Add(selectedSound);
                await OnSelectedSoundFile.InvokeAsync(selectedSound);
            }
            else
            {
                _selectedSoundFiles.Clear();
            }
        }
    }
}
