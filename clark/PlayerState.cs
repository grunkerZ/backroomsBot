using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackroomsBot
{
    public class PlayerState
    {
        public ulong UserId { get; set; }

        public int hazmatIntegrity { get; set; } = 100;
        public int flashlightCharge { get; set; } = 100;
        public int sanity { get; set; } = 100;
        public int stamina { get; set; } = 100;

        public int depth { get; set; } = 0;
        public string connection { get; set; } = "Linked";

        public PlayerState(ulong userId)
        {
            UserId = userId;
        }

    }
}
