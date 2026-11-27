using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Game.ConquerStructures.Society
{
    public class Enemy : Interfaces.IKnownPerson
    {
        public uint ID
        {
            get;
            set;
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
       
        public Client.GameState Client
        {
            get
            {
                return Kernel.GamePool[ID];
            }
        }
    }
}