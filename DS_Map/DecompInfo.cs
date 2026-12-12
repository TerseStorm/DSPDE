using DSPRE.Resources;
using DSPRE.ROMFiles;
using LibGit2Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xaml;
using static DSPRE.RomInfo;
using static DSPRE.DecompMapMatrix;
using static DSPRE.DecompMapHeaderInfo;
using static DSPRE.DecompHeaderDataIndices;
using static DSPRE.DecompMapDataIndices;
using static DSPRE.StringOrListConverter;
using static DSPRE.DecompAreaData;
using static DSPRE.DecompScriptData;
using static DSPRE.DecompEventContainer;
using static DSPRE.DecompBGEvent;
using static DSPRE.DecompCoordEvent;
using static DSPRE.DecompObjectEvent;
using static DSPRE.DecompWarpEvent;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompInfo
    {
        public string GeneratedFolderName {get; set;}
        public string IncludeFolderName {get; set;}
        public string ResourceFolderName {get; set;}
        public string SrcFolderName {get; set;}

        public string MapsFolderName {get; private set;}

        public string DSPDEDataFolderName {get; set;}

        public Dictionary<List<int>, (Color background, Color foreground)> MapCellsColorDictionary {get; set;}

        public List<DecompMapMatrix> Matrices {get; set;}

        public Dictionary<string, DecompMapHeaderInfo> HeaderMap {get; set;}

        public DecompHeaderDataIndices HeaderDataIndices{get; set;}

        public DecompMapDataIndices MapDataIndices {get; set;}

        public Dictionary<string, DecompAreaData> AreaDataMap {get; set;}

        public Dictionary<string, List<DecompTextData>> TextBank {get; set;}

        public Dictionary<string, DecompScriptData> ScriptBank {get; set;}

        public Dictionary<string, DecompEventContainer> EventBank {get; set;}

        

        public DecompInfo(string generatedFolderName, string includeFolderName, string resourceFolderName, string srcFolderName, string dspdeDataFolderName)
        {
            this.GeneratedFolderName = generatedFolderName;
            this.IncludeFolderName = includeFolderName;
            this.ResourceFolderName = resourceFolderName;
            this.SrcFolderName = srcFolderName;
            this.MapsFolderName = Path.Combine(ResourceFolderName, "field", "maps");
            this.DSPDEDataFolderName = dspdeDataFolderName;
            (this.HeaderMap, this.ScriptBank, this.EventBank) = getHeaderDataMap();
            this.HeaderDataIndices = DecompHeaderDataIndices.CreateIndex(resourceFolderName, generatedFolderName, dspdeDataFolderName);
            this.AreaDataMap = getAreaDataMap();
            this.MapDataIndices = DecompMapDataIndices.CreateIndex(resourceFolderName);
            this.Matrices = getMatrices();
            this.TextBank = getTextDataMap();

            AppLogger.Info("GeneratedFolderName: " + GeneratedFolderName);
            AppLogger.Info("IncludeFolderName: " + IncludeFolderName);
            AppLogger.Info("ResourceFolderName: " + ResourceFolderName);
            AppLogger.Info("SrcFolderName :" + SrcFolderName);
            int i = 0;
            foreach (DecompMapMatrix matrix in Matrices)
            {
                i++;
                AppLogger.Info($"Matrix {i} ID: " + matrix.matrixId);
                AppLogger.Info($"Matrix {i} Name: " + matrix.matrixName);
                
                for (int j = 0; j < matrix.mapMatrix.GetLength(0); j++)
                {
                    for (int k = 0; k < matrix.mapMatrix.GetLength(1); k++)
                    {
                        AppLogger.Info($"Matrix {i} Internal Representation Coord ({j},{k}) header ID: " + matrix.mapMatrix[j,k].owHeaderId);
                        AppLogger.Info($"Matrix {i} Internal Representation Coord ({j},{k}) map altitude: " + matrix.mapMatrix[j,k].owAltitude);
                        AppLogger.Info($"Matrix {i} Internal Representation Coord ({j},{k}) map ID: " + matrix.mapMatrix[j,k].owMapId);
                    }
                }

                
            }
            foreach (KeyValuePair<string, DecompMapHeaderInfo> entry in HeaderMap)
            {
                AppLogger.Info($"Header Name: {entry.Key}\nHeader Value {entry.Value}");
            }

            AppLogger.Info($"Header Indices: {HeaderDataIndices.ToString()}");
            AppLogger.Info($"Map Indices: {MapDataIndices.ToString()}");

            foreach (KeyValuePair<string, List<DecompTextData>> entry in TextBank)
            {
                AppLogger.Info($"Text Bank ID: {entry.Key}\nAssociated Value {entry.Value}");
            }

            foreach (KeyValuePair<string, DecompScriptData> entry in ScriptBank)
            {
                AppLogger.Info($"Script Bank ID: {entry.Key}\nAssociated Value {entry.Value}");
            }

            foreach (KeyValuePair<string, DecompEventContainer> entry in EventBank)
            {
                AppLogger.Info($"Event Bank ID: {entry.Key}\nAssociated Value {entry.Value}");
            }
        }

        private List<DecompMapMatrix> getMatrices()
        {
            try
            {
            string matrixJSONPath = Path.Combine(MapsFolderName, "groups.json");
            if (!File.Exists(matrixJSONPath))
            {
                AppLogger.Error("Matrix fetching failed");
                MessageBox.Show("Failed to fetch matrices: groups.json '<ProjectRoot>/res/field/maps/groups.json' not found");
                return new List<DecompMapMatrix>();
            }
            string jsonText = File.ReadAllText(matrixJSONPath);
            AppLogger.Info("Read JSON: " + jsonText);
            List<DecompMapMatrix> matrices = new List<DecompMapMatrix>();
            using (JsonDocument json = JsonDocument.Parse(jsonText))
                {
                    foreach (JsonElement item in json.RootElement.EnumerateArray())
                    {
                        DecompMapMatrix matrix = new DecompMapMatrix(
                            item.GetProperty("id").Deserialize<string>(),
                            item.GetProperty("name").Deserialize<string>(),
                            jaggedToMd(item.GetProperty("headers").Deserialize<string[][]>()),
                            jaggedToMd(item.GetProperty("altitudes").Deserialize<int[][]>()),
                            jaggedToMd(item.GetProperty("maps").Deserialize<string[][]>())
                            );
                        matrices.Add(matrix);
                    }
                }
            return matrices;
            } catch (Exception e)
            {
                AppLogger.Error(e.ToString());
                return new List<DecompMapMatrix>();
            }
        }

        private T[,] jaggedToMd<T>(T[][] jagged)
        {
            int rows = jagged.Length;
            int cols = rows > 0 ? jagged[0].Length : 0;
            T[,] mdArray = new T[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    mdArray[i, j] = jagged[i][j];
                }
            }
            return mdArray;
        }

        public int GetMatrixCount()
        {
            return Matrices.Count;
             
        }

        public int GetMapCount()
        {
            string matrixJSONPath = Path.Combine(ResourceFolderName, "field", "mapmodels", "data", "map_data.order");
            if (!File.Exists(matrixJSONPath))
            {
                AppLogger.Error("Matrix fetching failed");
                MessageBox.Show("Failed to fetch matrices: groups.json '<ProjectRoot>/res/field/mapmodels/data/map_data.order' not found");
                throw new Exception("Failed to fetch matrices: groups.json '<ProjectRoot>/res/field/mapmodels/data/map_data.order' not found");
            }
            return File.ReadLines(matrixJSONPath).Count();
        }

        public void ResetMapCellsColorDictionary()
        {
            MapCellsColorDictionary = PokeDatabase.System.MatrixCellColors.DPPtmatrixColorsDict;
        }


        // TODO: Add events and scripts to this, either as part of headerInfo or as separate maps.
        // Leaning towards adding them to DecompMapHeaderInfo. 
        public (Dictionary<string, DecompMapHeaderInfo> headerDict, Dictionary<string, DecompScriptData> scriptDict, Dictionary<string, DecompEventContainer> eventDict) getHeaderDataMap()
        {
            try
            {
                
                string[] headerFolders = Directory.GetDirectories(MapsFolderName);
                AppLogger.Info($"Header folders: {headerFolders}");
                Dictionary<string, DecompMapHeaderInfo> dictionary = new Dictionary<string, DecompMapHeaderInfo>();
                Dictionary<string, DecompScriptData> scriptDictionary = new Dictionary<string, DecompScriptData>();
                Dictionary<string, DecompEventContainer> eventDictionary = new Dictionary<string, DecompEventContainer>();
                foreach (string folderPath in headerFolders)
                {
                    string folderName = Path.GetFileName(folderPath);
                    DecompMapHeaderInfo header = DecompMapHeaderInfo.FromJson(folderPath, folderName);
                    AppLogger.Info($"Attempting to add {folderName}...");
                    dictionary.Add("MAP_HEADER_" + folderName.ToUpper(), header);


                    string initScriptPath = Path.Combine(folderPath, "init.s");
                    if (File.Exists(initScriptPath))
                    {
                        string initLines = File.ReadAllText(initScriptPath);
                        DecompScriptData init = new DecompScriptData(initLines, initScriptPath, false);
                        scriptDictionary.Add(initScriptPath, init); 
                    }

                    string scriptPath = Path.Combine(folderPath, "scripts.s");
                    if (File.Exists(scriptPath))
                    {
                        string scriptLines = File.ReadAllText(scriptPath);
                        DecompScriptData script = new DecompScriptData(scriptLines, scriptPath, false);
                        scriptDictionary.Add(scriptPath, script);
                    }
                    

                    string eventsPath = Path.Combine(folderPath, "events.json");
                    if (File.Exists(eventsPath))
                    {
                        string eventJson = File.ReadAllText(eventsPath);
                        DecompEventContainer eventContainer = DecompEventContainer.FromJson(eventJson);
                        eventDictionary.Add(eventsPath, eventContainer);
                    }
                    // we will create a custom dataclass.
                }
                return (dictionary, scriptDictionary, eventDictionary);
            } catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException("Unable to read maps directory. Please give access to it");
            }
        }

        public Dictionary<string, DecompAreaData> getAreaDataMap()
        {
            try
            {
                Dictionary<string, DecompAreaData> dictionary = new Dictionary<string, DecompAreaData>();
                string areaDataPath = HeaderDataIndices.AreaDataPath;
                string areaDataOrderPath = Path.Combine(areaDataPath, "area_data.order");
                string[] allFiles = File.ReadAllLines(areaDataOrderPath);
                foreach (string file in allFiles)
                {
                    string fullFileName = file + ".json";
                    string areaDataFilePath = Path.Combine(areaDataPath, fullFileName);
                    DecompAreaData areaData = DecompAreaData.FromJson(areaDataFilePath);
                    AppLogger.Info($"Attempting to add {file}...");
                    dictionary.Add(file, areaData);
                }
                return dictionary;
            } catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException("Unable to read area data directory. Please give access to it");
            }
        }

        public Dictionary<string, List<DecompTextData>> getTextDataMap()
        {
            try
            {
                Dictionary<string, List<DecompTextData>> dictionary = new Dictionary<string, List<DecompTextData>>();
                string textFolderName = Path.Combine(ResourceFolderName, "text");
                string[] files = Directory.GetFiles(textFolderName);
                foreach (string textFile in files)
                {
                    if (textFile.EndsWith(".json") && !textFile.Equals("location_names.json"))
                    {
                        string textPath = Path.Combine(textFolderName, textFile);
                        AppLogger.Info($"Text path: {textPath}");
                        List<DecompTextData> data = PopulateJsonVariable<DecompTextData>(textPath);
                        dictionary.Add(textFile, data);
                    }
                }
                return dictionary;
            } catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Unable to read text bank directory. Please give access to it");
                throw new UnauthorizedAccessException("Unable to read text bank directory. Please give access to it");
            }
        }



        public int GetHeaderCount()
        {
            return HeaderMap.Count;
        }

        public List<string> getMatrixMapGroupNames()
        {
            List<string> matrixNames = new List<string>();
            foreach (DecompMapMatrix matrix in Matrices) {
                matrixNames.Add(matrix.matrixId);
            }
            return matrixNames;
        }



        public int GetMapTexturesCount()
        {
            return MapDataIndices.MapTextures.Count;
        }

        public int GetBuildingTexturesCount()
        {
            return MapDataIndices.BuildingTextures.Count;
        }

        public bool GetHeaderFromMatrixId(string matrixId, out List<string> headerIds)
        {
            bool found = false;
            headerIds = new List<string>();
            foreach (DecompMapHeaderInfo value in HeaderMap.Values)
            {
                if (value.MapMatrixGroup.Equals(matrixId))
                {
                    headerIds.Add(value.HeaderId);
                    found = true;
                }
            }
            return found;
        }

        public static List<T> PopulateJsonVariable<T>(string dataPath) where T : new()
        {
            string jsonText = File.ReadAllText(dataPath);
            List<T> data = new List<T>();
            using (JsonDocument json = JsonDocument.Parse(jsonText))
            {
                foreach (JsonElement item in json.RootElement.GetProperty("messages").EnumerateArray())
                {
 
                    data.Add(item.Deserialize<T>());
                }
            }
            return data;
        }

        public int GetTextArchivesCount()
        {
            try
            {
                string textFolderName = Path.Combine(ResourceFolderName, "text");
                string[] files = Directory.GetFiles(textFolderName);
                return files.Length;
            } catch (IOException e)
            {
                AppLogger.Error(e.ToString());
                return 0;
            }
        }
    }
}