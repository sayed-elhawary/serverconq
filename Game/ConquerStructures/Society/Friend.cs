using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Game.ConquerStructures.Society
{
    public class Friend : Interfaces.IKnownPerson
    {
        public uint ID
        {
            get;
            set;
        }
        public bool IsBoy
        {
            get
            {
                if (Kernel.GamePool.ContainsKey(ID))
                    return Game.Features.Flowers.IsBoy(Kernel.GamePool[ID].Entity.Body);
                else
                    return false;
            }
        }
        public string Name
        {
            get;
            set;
        }
        public bool IsOnline
        {
            get
            {
                return Kernel.GamePool.ContainsKey(ID);
            }
        }
        public Client.GameState Client
        {
            get
            {
                return Kernel.GamePool[ID];
            }
        }
        public KhaledMohamed.Game.ConquerStructures.NobilityRank NobilityRank
        {
            get
            {
                if (Kernel.GamePool.ContainsKey(ID))
                    return Kernel.GamePool[ID].Entity.NobilityRank;
                else
                    return 0;
            }
        }
     
        public string Message
        {
            get;
            set;
        }
    }
}