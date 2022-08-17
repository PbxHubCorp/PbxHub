using System;
using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Sounds;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.SoundFiles
{
    public partial class SoundFileList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<SoundFile> SoundFiles { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<SoundFile> OnEditSound { get; set; }

        [Parameter] public EventCallback<string> OnPlaySound { get; set; }

        [Parameter] public EventCallback OnPauseSound { get; set; }

        [Parameter] public EventCallback<SoundFile> OnDownloadSound { get; set; }

        [Parameter] public EventCallback<SoundFile> OnDeleteSoundFile { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<SoundFile> table;
        private string SearchText = null;
        private int _clientId;

        protected override void OnInitialized()
        {
            _clientId = ClientId;
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (_clientId != ClientId)
            {
                _clientId = ClientId;
                _ = table.ReloadServerData();
            }
            base.OnParametersSet();
        }

        private async Task<TableData<SoundFile>> ReloadTable(TableState state)
        {
            try
            {
                var param = new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                };

                await OnReloadTable.InvokeAsync(param);
              

                switch (state.SortLabel)
                {
                    case "sound_file":
                        SoundFiles = (SoundFiles.OrderByDirection(state.SortDirection, o => o.soundFile)).ToList();
                        break;
                }
                
                return new TableData<SoundFile> { TotalItems = TotalItems, Items = SoundFiles };
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }
        
        private async Task OnEditHandler(SoundFile soundFile)
        {
            await OnEditSound.InvokeAsync(soundFile);
        }

        private async Task OnPlaySoundHandler(SoundFile soundFile)
        {
            soundFile.playStatus = !soundFile.playStatus;
            if (soundFile.playStatus)
            {
                await OnPlaySound.InvokeAsync(soundFile.soundId);
            }
            else
            {
                await OnPauseSound.InvokeAsync();
            }
        }

        private async Task OnDownloadHandler(SoundFile soundFile)
        {
            await OnDownloadSound.InvokeAsync(soundFile);
        }

        private async Task OnDeleteHandler(SoundFile soundFile)
        {
            await OnDeleteSoundFile.InvokeAsync(soundFile);
            _ = table.ReloadServerData();
        }
    }
}
