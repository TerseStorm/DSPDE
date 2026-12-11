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
    /// <summary>Class to store indices of map data to populate the Map Editor GUI.</summary>
    
    public class DecompMapDataIndices
    {
        public List<string> MapModels {get; set;}
        public List<string> MapProps {get; set;}
        public List<string> MapTextures {get; set;}
        public List<string> BuildingTextures {get; set;}
        public string MapModelsPath {get; set;}
        public string MapPropsPath {get; set;}
        public string MapTexturesPath{get; set;}
        public string BuildingTexturesPath {get; set;}

        public DecompMapDataIndices(List<string> mapModels, List<string> mapProps, List<string> mapTextures, List<string> buildingTextures,
                                    string mapModelsPath, string mapPropsPath, string mapTexturesPath, string buildingTexturesPath)
        {
            MapModels = mapModels;
            MapProps = mapProps;
            MapTextures = mapTextures;
            BuildingTextures = buildingTextures;

            MapModelsPath = mapModelsPath;
            MapPropsPath = mapPropsPath;
            MapTexturesPath = mapTexturesPath;
            BuildingTexturesPath = buildingTexturesPath;
        }

        public static DecompMapDataIndices CreateIndex(string resourceFolderName)
        {
            string mapModelsPath = Path.Combine(resourceFolderName, "field", "mapmodels", "data");
            string mapPropsPath = Path.Combine(resourceFolderName, "field", "props", "models");
            string mapTexturesPath = Path.Combine(resourceFolderName, "field", "mapmodels", "texture_sets");
            string buildingTexturesPath = Path.Combine(resourceFolderName, "field", "props", "texture_sets");

            string mapModelsOrderPath = Path.Combine(mapModelsPath, "map_data.order");
            string mapPropsOrderPath = Path.Combine(mapPropsPath, "map_prop_models.order");
            string mapTexturesOrderPath = Path.Combine(mapTexturesPath, "map_texture_sets.order");
            string buildingTexturesOrderPath = Path.Combine(buildingTexturesPath, "prop_texture_sets.order");

            List<string> mapModels = new List<string>(File.ReadAllLines(mapModelsOrderPath));
            List<string> mapProps = new List<string>(File.ReadAllLines(mapPropsOrderPath));
            List<string> mapTextures = FormatTextureNames(new List<string>(File.ReadAllLines(mapTexturesOrderPath)));
            List<string> buildingTextures = new List<string>(File.ReadAllLines(buildingTexturesOrderPath));
            DecompMapDataIndices mapDataIndices = new DecompMapDataIndices(
                mapModels, mapProps, mapTextures, buildingTextures,
                mapModelsPath, mapPropsPath, mapTexturesPath, buildingTexturesPath
                );
            return mapDataIndices;
        }

        public static List<string> FormatTextureNames(List<string> mapTextures)
        {
            List<string> newMapTextures = new List<string>();
            foreach (string texture in mapTextures)
            {
                newMapTextures.Add(texture + ".nsbtx");
            }
            return newMapTextures;
        }

        public override string ToString()
        {
            var lines = new List<string>
            {
                $"MapModelsPath: {MapModelsPath}",
                $"MapPropsPath: {MapPropsPath}",
                $"MapTexturesPath: {MapTexturesPath}",
                $"BuildingTexturesPath: {BuildingTexturesPath}",
                $"MapModels ({MapModels?.Count ?? 0}): {string.Join(", ", MapModels ?? new List<string>())}",
                $"MapProps ({MapProps?.Count ?? 0}): {string.Join(", ", MapProps ?? new List<string>())}",
                $"MapTextures ({MapTextures?.Count ?? 0}): {string.Join(", ", MapTextures ?? new List<string>())}",
                $"BuildingTextures ({BuildingTextures?.Count ?? 0}): {string.Join(", ", BuildingTextures ?? new List<string>())}",
            };

            return string.Join(Environment.NewLine, lines);
        }
    }

}