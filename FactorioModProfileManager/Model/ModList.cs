using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorioModProfileManager.Model
{
	public class ModList
	{
		public List<Mod> mods;

		[JsonIgnore]
		public FileInfo filePath;
		[JsonIgnore]
		public string Name => Path.GetFileNameWithoutExtension(filePath.Name);


		public ModList CloneRename(string newName, bool write = true)
		{
			ModList newProfile = new ModList();
			newProfile.mods = mods;
			newProfile.filePath = new FileInfo(Path.Combine(Paths.PROFILE_DIR, newName+".json"));
			if(write)
				newProfile.Write();
			return newProfile;
		}

		public void Delete()
		{
			if (filePath != null && filePath.Exists)
			{
				filePath.Delete();
			}
		}
		internal static ModList? ReadList(string path)
		{
			try
			{
				FileInfo fi = new FileInfo(path);
				if (!fi.Exists)
					return null;

				FileStream filestream = fi.OpenRead();
				using (var sr = new StreamReader(filestream))
				{
					string jsonString = sr.ReadToEnd();
					var obj = JsonConvert.DeserializeObject<ModList>(jsonString);
					if (obj == null) 
						return null;

					obj.filePath = fi;
					return obj;
				}
			}
			catch (Exception e)
			{
				Console.WriteLine("Could not read modlist file, Exception: " + e);
				return null;
			}
		}
		internal void ApplyList() => WriteList(Paths.MOD_LIST_PATH);

		internal void WriteList(string filePath)
		{
			if (!filePath.EndsWith(".json"))
				filePath += ".json";
			WriteList(new FileInfo(filePath));
		}
		private void Write()
		{
			if (filePath != null)
				WriteList(filePath);
		}

		internal void WriteList(FileInfo fileInfo)
		{
			try
			{
				FileStream fcreate = fileInfo.Open(FileMode.Create);

				var JsonString = JsonConvert.SerializeObject(this, Formatting.Indented);
				using (var streamWriter = new StreamWriter(fcreate))
				{
					streamWriter.Write(JsonString);
				}
			}
			catch (Exception e)
			{
				Console.WriteLine("Could not write file, Exception: " + e);
			}
		}
	}
}
