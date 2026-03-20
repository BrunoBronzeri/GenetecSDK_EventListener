using System.Collections.Generic;

namespace GenetecEventListener
{
    public class GenetecConfiguration
    {
        public string Directory { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public List<string> Partitions { get; set; }
    }
}
