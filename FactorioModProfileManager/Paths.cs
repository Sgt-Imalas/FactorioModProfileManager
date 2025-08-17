using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorioModProfileManager
{
    class Paths
    {
        public static readonly string DATA_DIR = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "factorio");
		public static readonly string MOD_DIR = System.IO.Path.Combine(DATA_DIR, "mods");
		public static readonly string PROFILE_DIR = System.IO.Path.Combine(DATA_DIR, "modprofiles");

		public static readonly string MOD_LIST_PATH = System.IO.Path.Combine(MOD_DIR, "mod-list.json");

	}
}
