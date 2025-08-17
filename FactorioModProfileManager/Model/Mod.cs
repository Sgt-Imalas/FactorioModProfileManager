using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorioModProfileManager.Model
{
    public class Mod
    {
        public string name;
        public bool enabled;

        [JsonIgnore]
        public string Name { get => name; set => name = value; }

		[JsonIgnore]
		public bool Enabled { get => enabled; set => enabled = value; }
		[JsonIgnore]
		public bool CanToggle => name != "base";
	}
}
