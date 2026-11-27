using System;

namespace KhaledMohamed.Interfaces
{
    public unsafe interface IProf
    {
        uint Experience { get; set; }
        uint NeededExperience { get; set; }
        ushort ID { get; set; }
        byte Level { get; set; }
        byte TempLevel { get; set; }
        byte PreviousLevel { get; set; }
        bool Available { get; set; }
        void Send(Client.GameState client);
    }
}
