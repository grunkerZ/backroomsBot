using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace BackroomsBot
{
    public class SessionManager
    {
        private readonly ConcurrentDictionary<ulong, PlayerState> _activeSession = new();

        public PlayerState StartNewSession(ulong userId)
        {
            var newState = new PlayerState(userId);
            _activeSession[userId] = newState;
            return newState;
        }

        public PlayerState GetSession(ulong userId)
        {
            _activeSession.TryGetValue(userId, out var state);
            return state;
        }

        public void EndSession(ulong userId)
        {
            _activeSession.TryRemove(userId, out _);
        }
    }
}
