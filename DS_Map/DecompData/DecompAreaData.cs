using DSPRE.Resources;
using DSPRE.ROMFiles;
using LibGit2Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xaml;
using static DSPRE.RomInfo;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store data for a given matrix.</summary>
    
    public class DecompAreaData
    {
        public string MapPropSet {get; set;}
        public string MapTexturesFile {get; set;}
        public string LightingSet {get; set;}
        public int Dummy {get; set;}

        public DecompAreaData(
            string mapPropSet,
            string mapTexturesFile,
            string lightingSet,
            int dummy
        )
        {
            MapPropSet = mapPropSet;
            MapTexturesFile = mapTexturesFile;
            LightingSet = lightingSet;
            Dummy = dummy;  
        }

        public static DecompAreaData FromJson(string path)
        {
            try
            {
                string text = File.ReadAllText(path);
            using (JsonDocument json = JsonDocument.Parse(text))
            {
                JsonElement item = json.RootElement;
                DecompAreaData areaData = new DecompAreaData(
                    item.GetProperty("mapPropSet").Deserialize<string>(),
                    item.GetProperty("mapTextureSet").Deserialize<string>(),
                    item.GetProperty("lightingSet").Deserialize<string>(),
                    item.GetProperty("dummy").Deserialize<int>()
                );
                return areaData;
            }
            } catch (IOException e)
            {
                AppLogger.Error(e.ToString());
                throw new IOException(e.ToString());
            }
        }

        public override string ToString()
        {
            return $"Map Prop Set: {MapPropSet}\n" +
                $"Map Textures File: {MapTexturesFile}\n" +
                $"Lighting Set: {LightingSet}\n" +
                $"Dummy: {Dummy}\n";
        }

        public int MapPropSetAsInt()
        {
            string mapPropString = MapPropSet.Replace("prop_model_set_","");
            return Convert.ToInt32(mapPropString);
        }

        public int MapTextureSetAsInt()
        {
            string mapTextureString = MapTexturesFile.Replace("map_texture_set_","");
            return Convert.ToInt32(mapTextureString);
        }

        public int LightingSetAsInt()
        {
            string lightingString = LightingSet.Replace("lighting_set_","");
            return Convert.ToInt32(lightingString);
        }
    }
}