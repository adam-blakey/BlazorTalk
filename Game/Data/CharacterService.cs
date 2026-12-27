using System.Collections.Concurrent;
using Blazicons;

namespace Game.Data
{
    public class CharacterService
    {
        // The 500px map minus the 50px character.
        public const int MaxPosition = 450;

        public IReadOnlyList<SvgIcon> Icons { get; } =
        [
            MdiIcon.AccountGroup,
            MdiIcon.AccountTie,
            MdiIcon.BikePedalMountain,
            MdiIcon.Bolt,
            MdiIcon.Cards,
            MdiIcon.Castle,
            MdiIcon.Cat,
            MdiIcon.ChessKnight,
            MdiIcon.Circle,
            MdiIcon.Cloud,
            MdiIcon.Compass,
            MdiIcon.Controller,
            MdiIcon.Crown,
            MdiIcon.Diamond,
            MdiIcon.Dice3,
            MdiIcon.DiceD20,
            MdiIcon.DiceMultiple,
            MdiIcon.Dog,
            MdiIcon.Fire,
            MdiIcon.FlagCheckered,
            MdiIcon.Forest,
            MdiIcon.Glasses,
            MdiIcon.Gold,
            MdiIcon.Heart,
            MdiIcon.Hexagon,
            MdiIcon.Keyboard,
            MdiIcon.MagicStaff,
            MdiIcon.MapMarker,
            MdiIcon.MoonFirstQuarter,
            MdiIcon.PacMan,
            MdiIcon.Penguin,
            MdiIcon.Puzzle,
            MdiIcon.Rabbit,
            MdiIcon.SailBoat,
            MdiIcon.Shield,
            MdiIcon.ShieldCross,
            MdiIcon.Skull,
            MdiIcon.Star,
            MdiIcon.SunCompass,
            MdiIcon.Sword,
            MdiIcon.SwordCross,
            MdiIcon.Target,
            MdiIcon.TreasureChest,
            MdiIcon.Triangle,
            MdiIcon.Trophy,
            MdiIcon.Turbine,
            MdiIcon.Video,
            MdiIcon.WashingMachine,
            MdiIcon.Water,
            MdiIcon.WizardHat
        ];

        private readonly ConcurrentDictionary<string, Models.CharacterState> _characters = new();
        public IReadOnlyDictionary<string, Models.CharacterState> Characters => _characters;

        // Validates untrusted client input; returns the stored state, or null if rejected.
        public Models.CharacterState? TryUpdate(string userId, Models.CharacterState state)
        {
            if (state.IconId < 0 || state.IconId >= Icons.Count) return null;

            lock (_characters)
            {
                if (_characters.Any(c => c.Key != userId && c.Value.IconId == state.IconId)) return null;

                return _characters[userId] = new Models.CharacterState
                {
                    IconId = state.IconId,
                    X = Math.Clamp(state.X, 0, MaxPosition),
                    Y = Math.Clamp(state.Y, 0, MaxPosition)
                };
            }
        }

        public void RemoveCharacter(string userId) => _characters.TryRemove(userId, out _);
    }
}
