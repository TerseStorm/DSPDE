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
using static DSPRE.ScriptedDecompEvent;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompCoordEvent : ScriptedDecompEvent
    {
        [JsonPropertyName("width")]
        public int Width {get; set;}
        [JsonPropertyName("length")]
        public int Length {get; set;}
        [JsonPropertyName("var")]
        public string MapVar {get; set;}
        [JsonPropertyName("value")]
        public int MapValue {get; set;}

        public DecompCoordEvent(int xCoord, int zCoord, int yCoord, int width, int length, string mapVar, int mapValue, string scriptId = null, string eventId=null) : base(xCoord, zCoord, yCoord, scriptId, eventId)
        {
            Width = width;
            Length = length;
            MapVar = mapVar;
            MapValue = mapValue;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" + 
            $"Width: {Width}\n" +
            $"Length: {Length}\n" +
            $"Var: {MapVar}\n" +
            $"Value: {MapValue}\n";
        }
    }
}