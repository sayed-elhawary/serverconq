using System;

namespace KhaledMohamed.Game
{
    public enum EntityFlag : byte
    {
        Monster = 2,
        Entity = 1
    }
}
namespace KhaledMohamed.Interfaces
{
    public interface IBaseEntity
    {
        bool Dead { get; set; }
        ushort Defence { get; set; }
        byte Dodge { get; set; }
        Game.EntityFlag EntityFlag { get; set; }
        uint Hitpoints { get; set; }
        uint MagicAttack { get; set; }
        ushort MapID { get; set; }
        uint MaxAttack { get; set; }
        uint MaxHitpoints { get; set; }
        ushort MagicDefence { get; set; }
        uint MinAttack { get; set; }
        Client.GameState Owner { get; set; }
        uint UID { get; set; }
        ushort X { get; set; }
        ushort Y { get; set; }
    }
}
