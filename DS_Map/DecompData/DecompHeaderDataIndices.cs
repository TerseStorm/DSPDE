using DSPRE.Resources;
using DSPRE.ROMFiles;
using LibGit2Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xaml;
using static DSPRE.RomInfo;
using static DSPRE.DecompMapMatrix;
using static DSPRE.DecompMapHeaderInfo;
using static DSPRE.DecompLocationNameData;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store indices of header data to populate the Header Editor GUI.</summary>
    
    public class DecompHeaderDataIndices
    {
        
        public int AreaDataCount {get; set;}
        public List<DecompLocationNameData> LocationNames {get; set;}
        public List<string> TextBanks {get; set;}
        public List<string> MapLabels {get; set;}
        public List<string> WeatherTypes {get; set;}
        public List<string> CameraTypes {get; set;}
        public List<string> BattleBackgrounds {get; set;}
        public List<string> MapTypes {get; set;}
        public List<string> SoundFiles {get; set;}
        public List<string> MapHeaderIds {get; set;}
        public string AreaDataPath {get; set;}

        public DecompHeaderDataIndices(
            int areaDataCount,
            List<DecompLocationNameData> locationNames,
            List<string> textBanks,
            List<string> mapLabels,
            List<string> weatherTypes,
            List<string> cameraTypes,
            List<string> battleBackgrounds,
            List<string> mapTypes,
            List<string> soundFiles,
            List<string> mapHeaderIds,
            string areaDataPath
        )
        {
            AreaDataCount = areaDataCount;
            AreaDataPath = areaDataPath;
            LocationNames = locationNames;
            TextBanks = textBanks;
            MapLabels = mapLabels;
            WeatherTypes = weatherTypes;
            CameraTypes = cameraTypes;
            BattleBackgrounds = battleBackgrounds;
            MapTypes = mapTypes;
            SoundFiles = soundFiles;
            MapHeaderIds = mapHeaderIds;


            
        }


        public static DecompHeaderDataIndices CreateIndex(string resourceFolderName, string generatedFolderName, string dspdeFolderName)
        {
            // root/res/field/area_data/area_data.order (int)
            string areaDataPath = Path.Combine(resourceFolderName, "field", "area_data");
            string areaDataOrderPath = Path.Combine(areaDataPath, "area_data.order");
            int areaDataCount = File.ReadAllLines(areaDataOrderPath).Length;

            // root/res/text/location_names.json
            string locationNamePath = Path.Combine(resourceFolderName, "text", "location_names.json");
            List<DecompLocationNameData> locationNames = PopulateJsonVariable<DecompLocationNameData>(locationNamePath);

            string textBankListPath = Path.Combine(generatedFolderName, "text_banks.txt");
            string battleBackgroundsPath = Path.Combine(dspdeFolderName, "BattleBackgrounds.txt");
            string cameraTypesPath = Path.Combine(dspdeFolderName, "CameraTypes.txt");
            string mapHeaderIdsPath = Path.Combine(dspdeFolderName, "MapHeaderIDs.txt");
            string mapLabelsPath = Path.Combine(dspdeFolderName, "MapLabels.txt");
            string mapTypesPath = Path.Combine(dspdeFolderName, "MapTypes.txt");
            string soundFilesPath = Path.Combine(dspdeFolderName, "SoundFiles.txt");
            string weatherTypesPath = Path.Combine(dspdeFolderName, "WeatherTypes.txt");
            List<string> textBanks = getLines(textBankListPath);
            List<string> battleBackgrounds = getLines(battleBackgroundsPath);
            List<string> cameraTypes = getLines(cameraTypesPath);
            List<string> mapHeaderIds = getLines(mapHeaderIdsPath);
            List<string> mapLabels = getLines(mapLabelsPath);
            List<string> mapTypes = getLines(mapTypesPath);
            List<string> soundFiles = getLines(soundFilesPath);
            List<string> weatherTypes = getLines(weatherTypesPath);

            DecompHeaderDataIndices decompHeaderDataIndices = new DecompHeaderDataIndices(
                areaDataCount,
                locationNames,
                textBanks,
                mapLabels,
                weatherTypes,
                cameraTypes,
                battleBackgrounds,
                mapTypes,
                soundFiles,
                mapHeaderIds,
                areaDataPath
            );
            return decompHeaderDataIndices;
        }

        public static List<string> getLines(string dataPath)
        {
            return new List<string>(File.ReadAllLines(dataPath));
        }

        public static List<T> PopulateJsonVariable<T>(string dataPath) where T : new()
        {
            string jsonText = File.ReadAllText(dataPath);
            List<T> data = new List<T>();
            using (JsonDocument json = JsonDocument.Parse(jsonText))
            {
                foreach (JsonElement item in json.RootElement.GetProperty("messages").EnumerateArray())
                {
                    T type = (T)Activator.CreateInstance(typeof(T), item.GetProperty("id").Deserialize<string>(),
                        item.GetProperty("en_US").Deserialize<string>());
                    data.Add(type);
                }
            }
            return data;
        }


        public override string ToString()
        {
            var lines = new List<string>
            {
                $"AreaDataCount: {AreaDataCount}",
                $"LocationNames ({LocationNames?.Count ?? 0}): {string.Join(", ", LocationNames ?? new List<DecompLocationNameData>())}",
                $"TextBanks ({TextBanks?.Count ?? 0}): {string.Join(", ", TextBanks ?? new List<string>())}",
                $"MapLabels ({MapLabels?.Count ?? 0}): {string.Join(", ", MapLabels ?? new List<string>())}",
                $"WeatherTypes ({WeatherTypes?.Count ?? 0}): {string.Join(", ", WeatherTypes ?? new List<string>())}",
                $"CameraTypes ({CameraTypes?.Count ?? 0}): {string.Join(", ", CameraTypes ?? new List<string>())}",
                $"BattleBackgrounds ({BattleBackgrounds?.Count ?? 0}): {string.Join(", ", BattleBackgrounds ?? new List<string>())}",
                $"MapTypes ({MapTypes?.Count ?? 0}): {string.Join(", ", MapTypes ?? new List<string>())}",
                $"SoundFiles ({SoundFiles?.Count ?? 0}): {string.Join(", ", SoundFiles ?? new List<string>())}",
                $"MapHeaderIds ({MapHeaderIds?.Count ?? 0}): {string.Join(", ", MapHeaderIds ?? new List<string>())}"
            };

            return string.Join(Environment.NewLine, lines);
        }

        public int LocationNameDataIndexOf(string name)
        {
            for (int i = 0; i < LocationNames.Count; i++)
            {
                if (LocationNames[i].LocationNameId.Equals(name))
                {
                    return i;
                }
            }
            throw new ArgumentOutOfRangeException($"Argument {name} out of range for list {LocationNames}");
        }

        public List<string> LocationNamesOnly()
        {
            List<string> locationNamesOnly = new List<string>();   
            for (int i = 0; i < LocationNames.Count; i++)
                {
                    locationNamesOnly.Add(LocationNames[i].LocationNameText);
                }   
            return locationNamesOnly;
        }
    }
}