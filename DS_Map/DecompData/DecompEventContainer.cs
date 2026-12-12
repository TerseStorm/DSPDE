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
using static DSPRE.DecompBGEvent;
using static DSPRE.DecompCoordEvent;
using static DSPRE.DecompObjectEvent;
using static DSPRE.DecompWarpEvent;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompEventContainer
    {
        [JsonPropertyName("bg_events")]
        public List<DecompBGEvent> BGEvent {get; set;}
        [JsonPropertyName("coord_events")]
        public List<DecompCoordEvent> CoordEvent {get; set;}
        [JsonPropertyName("object_events")]
        public List<DecompObjectEvent> ObjectEvent {get; set;}
        [JsonPropertyName("warp_events")]
        public List<DecompWarpEvent> WarpEvent {get; set;}
    

        public DecompEventContainer(List<DecompBGEvent> bgEvent, 
                                List<DecompCoordEvent> coordEvent, 
                                List<DecompObjectEvent> objectEvent, List<DecompWarpEvent> warpEvent)
        {
            BGEvent = bgEvent;
            CoordEvent = coordEvent;
            ObjectEvent = objectEvent;
            WarpEvent = warpEvent;
        }

        public static DecompEventContainer FromJson(string jsonText)
        {
            JsonElement item = JsonDocument.Parse(jsonText).RootElement;
            DecompEventContainer eventContainer = new DecompEventContainer(
                item.GetProperty("bg_events").Deserialize<List<DecompBGEvent>>(),
                item.GetProperty("coord_events").Deserialize<List<DecompCoordEvent>>(),
                item.GetProperty("object_events").Deserialize<List<DecompObjectEvent>>(),
                item.GetProperty("warp_events").Deserialize<List<DecompWarpEvent>>()
            );
            return eventContainer;
        }

        public override string ToString()
        {
            return "\n" + 
            $"BG Events: {GetListStringRepresentations(BGEvent)}\n" +
            $"Coord Events: {GetListStringRepresentations(CoordEvent)}\n" +
            $"Object Events: {GetListStringRepresentations(ObjectEvent)}\n" + 
            $"Warp Events: {GetListStringRepresentations(WarpEvent)}\n";
        }

        public static string GetListStringRepresentations<T>(List<T> ts)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (T t in ts)
            {
                stringBuilder.Append(t.ToString());
                stringBuilder.AppendLine();
            }
            return stringBuilder.ToString();
        }
    }
}