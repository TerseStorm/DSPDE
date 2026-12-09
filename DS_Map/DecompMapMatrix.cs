using DSPRE.Resources;
using DSPRE.ROMFiles;
using LibGit2Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xaml;
using static DSPRE.RomInfo;
using Path = System.IO.Path;

namespace DSPRE
{
    /// <summary>Class to store data for a given matrix.</summary>
    
    public class DecompMapMatrix
    {
        public class MatrixItem
        {
            public string owHeaderId {get; set;}

            public int owAltitude {get; set;}

            public int owMapId {get; set;}

            public static readonly int EMPTY = 65535;

            

            public MatrixItem(string headerId, int altitude, int mapId)
            {
                owHeaderId = headerId;
                owAltitude = altitude;
                owMapId = mapId;
            }
        }

        public string matrixId {get; set;}

        public string matrixName {get; set;}

        public MatrixItem[,] mapMatrix {get; set;}

        public bool hasHeadersSection { get; set; }
        public bool hasHeightsSection { get; set; }

        public int width { get; set; }
        public int height { get; set; }

        public DecompMapMatrix(string id, string name, string[,] headers, int[,] altitiudes, string[,] maps)
        {
            matrixId = id;
            matrixName = name;
            mapMatrix = generateMatrix(headers, altitiudes, maps);
            height = mapMatrix.GetLength(0);
            width = mapMatrix.GetLength(1);
            hasHeadersSection = headers.Length != 0;
            hasHeightsSection = headers.Length != 0;
        }

        private MatrixItem[,] generateMatrix(string[,] headers, int[,] altitiudes, string[,] maps)
        {
            int matrixHeight = maps.GetLength(0);
            int matrixWidth = maps.GetLength(1);
            MatrixItem[,] mapMatrix = new MatrixItem[matrixHeight, matrixWidth];
            for (int i = 0; i < matrixHeight; i++)
            {
                for (int j = 0; j < matrixWidth; j++)
                {
                    MatrixItem item = new MatrixItem(getOrDefault(headers, i, j, "None"), getOrDefault(altitiudes, i, j, 0), toMapId(getOrDefault(maps, i, j, "None")));
                    mapMatrix[i, j] = item;
                }
            }
            return mapMatrix;
        }

        private int toMapId(string stringId)
        {
            if (stringId.Equals("None"))
            {
                throw new Exception("A map matrix must have at least one map.");
            } else if (stringId.Equals("MAP_NONE"))
            {
                return MatrixItem.EMPTY;
            } else if (stringId.StartsWith("MAP_"))
            {
                string numString = stringId.Substring(4);
                AppLogger.Info($"Map ID: {numString}");
                if (int.TryParse(numString, out int mapId))
                {
                    return mapId;
                } else
                {
                    throw new Exception("Invalid map ID format.");
                }
            }
            return MatrixItem.EMPTY;
        }

        private T getOrDefault<T>(T[,] arr, int i, int j, T fallback)
        {
            if (arr != null &&
            i >= 0 && i < arr.GetLength(0) &&
            j >= 0 && j < arr.GetLength(1)
            )
            {
                return arr[i, j];
            }
            return fallback;
        }

        
    }
}