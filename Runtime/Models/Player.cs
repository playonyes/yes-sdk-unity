using System;

namespace Yes
{
    /// <summary>Current player information.</summary>
    [Serializable]
    public sealed class Player
    {
        public string id;
        public string username;
        public string avatarUrl;
    }
}
