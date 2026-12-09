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

        public Dictionary<List<int>, (Color background, Color foreground)> MapCellsColorDictionary {get; set;}

        public List<DecompMapMatrix> Matrices {get; set;}

        public DecompInfo(string generatedFolderName, string includeFolderName, string resourceFolderName, string srcFolderName)
        {
            this.GeneratedFolderName = generatedFolderName;
            this.IncludeFolderName = includeFolderName;
            this.ResourceFolderName = resourceFolderName;
            this.SrcFolderName = srcFolderName;

            this.Matrices = getMatrices();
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
        }

        private List<DecompMapMatrix> getMatrices()
        {
            try
            {
            string matrixJSONPath = Path.Combine(ResourceFolderName, "field", "maps", "groups.json");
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
            return File.ReadLines(matrixJSONPath).Count() - 1;
        }

        public void ResetMapCellsColorDictionary()
        {
            MapCellsColorDictionary = PokeDatabase.System.MatrixCellColors.DPPtmatrixColorsDict;
        }
    }
}