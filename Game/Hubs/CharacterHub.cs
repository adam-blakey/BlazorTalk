using Game.Data;
using Microsoft.AspNetCore.SignalR;

// Identity is the connection itself, so a client can only ever move its own character.
public class CharacterHub(CharacterService characterService) : Hub
{
    public async Task<bool> UpdatePosition(Game.Models.CharacterState state)
    {
        var stored = characterService.TryUpdate(Context.ConnectionId, state);
        if (stored is null) return false;

        await Clients.All.SendAsync("ReceivePosition", Context.ConnectionId, stored);
        return true;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        characterService.RemoveCharacter(Context.ConnectionId);
        await Clients.All.SendAsync("ReceiveCharacterRemoval", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
