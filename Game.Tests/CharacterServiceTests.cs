using Game.Data;
using Game.Models;

public class CharacterServiceTests
{
    private readonly CharacterService _service = new();

    [Theory]
    [InlineData(-1)]
    [InlineData(50)]
    [InlineData(int.MaxValue)]
    public void Rejects_icon_out_of_range(int iconId)
    {
        Assert.Null(_service.TryUpdate("a", new CharacterState { IconId = iconId }));
        Assert.Empty(_service.Characters);
    }

    [Fact]
    public void Rejects_icon_taken_by_another_player_but_lets_owner_move()
    {
        Assert.NotNull(_service.TryUpdate("a", new CharacterState { IconId = 3 }));
        Assert.Null(_service.TryUpdate("b", new CharacterState { IconId = 3 }));
        Assert.NotNull(_service.TryUpdate("a", new CharacterState { IconId = 3, X = 10 }));
        Assert.Equal(10, _service.Characters["a"].X);
    }

    [Fact]
    public void Clamps_position_to_map()
    {
        var stored = _service.TryUpdate("a", new CharacterState { IconId = 0, X = -500, Y = 99999 })!;
        Assert.Equal((0, CharacterService.MaxPosition), (stored.X, stored.Y));
    }

    [Fact]
    public void Stores_a_copy_not_the_callers_object()
    {
        var state = new CharacterState { IconId = 0, X = 1 };
        _service.TryUpdate("a", state);
        state.X = 999;
        Assert.Equal(1, _service.Characters["a"].X);
    }

    [Fact]
    public void Remove_frees_the_icon()
    {
        _service.TryUpdate("a", new CharacterState { IconId = 3 });
        _service.RemoveCharacter("a");
        Assert.NotNull(_service.TryUpdate("b", new CharacterState { IconId = 3 }));
    }
}
