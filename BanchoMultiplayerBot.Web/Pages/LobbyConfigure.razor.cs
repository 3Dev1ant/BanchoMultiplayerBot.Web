using BanchoMultiplayerBot.Web.Data;
using BanchoMultiplayerBot.Web.Pages.BehaviorConfigurations;
using BanchoMultiplayerBot.Web.Services;
using BanchoMultiplayerBot.Web.State;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BanchoMultiplayerBot.Web.Pages;

public partial class LobbyConfigure(LobbyService lobbyService) : ComponentBase
{
    [Parameter]
    public int LobbyId { get; set; }
    
    private LobbyState State { get; set; } = null!;
    
    private LobbyConfigurationModel ConfigurationModel { get; set; } = new();

    private IEnumerable<string> _tempSelectedBehaviors = [];

    private IEnumerable<string> _tempSelectedMods = [];

    private MapManagerBehaviorConfig? _mapManagerConfig;
    
    private async Task OnBehaviorSelectionClosed()
    {
        var config = await lobbyService.GetConfiguration(LobbyId);
        
        config.Behaviours = _tempSelectedBehaviors.ToArray();
        
        if (await lobbyService.SaveConfiguration(LobbyId, config))
        {
            ConfigurationModel.Behaviours = _tempSelectedBehaviors.ToArray();
        }
    }

    private async Task SaveAllAsync()
    {
        ConfigurationModel.Behaviours = _tempSelectedBehaviors.ToArray();
        ConfigurationModel.Mods = _tempSelectedMods.ToArray();
        var savedLobby = await lobbyService.SaveConfiguration(LobbyId, ConfigurationModel);

        if (_mapManagerConfig != null)
        {
            await _mapManagerConfig.SaveAsync();
        }

        if (savedLobby)
        {
            Snackbar.Add("Configuration saved! Restart the bot to apply behavior limits.", Severity.Success);
        }
        else
        {
            Snackbar.Add("Failed to save configuration.", Severity.Error);
        }
    }
    
    protected override async Task OnParametersSetAsync()
    {
        State = lobbyService.Lobbies.First(x => x.Id == LobbyId);
        ConfigurationModel = await lobbyService.GetConfiguration(LobbyId);
        _tempSelectedBehaviors = ConfigurationModel.Behaviours ?? [];
        _tempSelectedMods = ConfigurationModel.Mods ?? [];
        
        await base.OnParametersSetAsync();
    }
}
