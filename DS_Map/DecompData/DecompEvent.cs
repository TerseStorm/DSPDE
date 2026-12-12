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
using static DSPRE.StringOrListConverter;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompEvent
    {
        [JsonPropertyName("x")]
        public int XCoord {get; set;}
        
        [JsonPropertyName("z")]
        public int ZCoord {get; set;}

        [JsonConstructor]
        protected DecompEvent(int xCoord, int zCoord)
        {
            XCoord = xCoord;
            ZCoord = zCoord;
        }

        public override string ToString()
        {
            return "\n" +
            $"X Coord: {XCoord}\n" +
            $"Z Coord: {ZCoord}\n";
        }
    }
}