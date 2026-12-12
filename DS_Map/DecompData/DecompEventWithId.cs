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
using static DSPRE.DecompEvent;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompEventWithId : DecompEvent
    {
        [JsonPropertyName("id")]
        public string EventId {get; set;}

        [JsonIgnore]
        public bool HasId {get; set;}

        [JsonConstructor]
        protected DecompEventWithId (int xCoord, int zCoord, string eventId=null) : base(xCoord, zCoord) 
        {
            EventId = eventId;
            HasId = EventId != null;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" + 
            $"Has Id: {HasId}\n" +
            (HasId ? $"Event Id: {EventId}\n" : "");
            
        }
    }
}
