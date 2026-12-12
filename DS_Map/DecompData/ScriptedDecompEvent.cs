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
using static DSPRE.NumberOrStringConverter;
using static DSPRE.DecompEventWithId;
using Path = System.IO.Path;



namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class ScriptedDecompEvent : DecompEventWithId
    {
        [JsonPropertyName("script")]
        [JsonConverter(typeof(NumberOrStringConverter))]
        public string ScriptId {get; set;}
        [JsonPropertyName("y")]
        public int YCoord {get; set;}
        [JsonIgnore]
        public bool HasScriptId {get; set;}
        [JsonConstructor]
        protected ScriptedDecompEvent(int xCoord, int zCoord, int yCoord, string scriptId=null, string eventId=null) : base(xCoord, zCoord, eventId)
        {
            ScriptId = scriptId;
            YCoord = yCoord;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" +
            $"Has Script Id: {HasScriptId}\n" +
            (HasScriptId ? $"Script Id: {ScriptId}\n" : "") +
            $"Y Coord: {YCoord}\n";
        }
    }
}