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
using static DSPRE.ObjectEventCloneData;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompObjectEvent : ScriptedDecompEvent
    {
        [JsonPropertyName("graphics_id")]
        public string GraphicsId {get; set;}
        [JsonPropertyName("movement_type")]
        public string MovementType {get; set;}
        [JsonPropertyName("trainer_type")]
        public string TrainerType {get; set;}

        [JsonPropertyName("hidden_flag")]
        public string HiddenFlag{get; set;}
        
        [JsonPropertyName("initial_dir")]
        public string InitialDir {get; set;}

        [JsonPropertyName("data")]
        public List<int> Data {get; set;}

        [JsonPropertyName("movement_range_x")]
        public int MovementRangeX {get; set;}

        [JsonPropertyName("movement_range_z")]
        public int MovementRangeZ {get; set;}

        [JsonPropertyName("clone")]
        public ObjectEventCloneData Clone {get; set;}

        [JsonIgnore]
        public bool HasData {get; set;}

        [JsonIgnore]
        public bool HasClone {get; set;}
        

        public DecompObjectEvent(int xCoord, int zCoord, int yCoord, string graphicsId, string movementType,
        string trainerType, string hiddenFlag, string initialDir, int movementRangeX, int movementRangeZ, List<int> data = null, ObjectEventCloneData clone=null, string scriptId = null, string eventId=null) : base(xCoord, zCoord, yCoord, scriptId, eventId)
        {
            GraphicsId = graphicsId;
            MovementType = movementType;
            TrainerType = trainerType;
            HiddenFlag = hiddenFlag;
            InitialDir = initialDir;
            Data = data;
            MovementRangeX = movementRangeX;
            MovementRangeZ = movementRangeZ;
            Clone = clone;
            HasData = Data != null;
            HasClone = Clone != null;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" +
            $"Graphics Id: {GraphicsId}\n" +
            $"Movement Type: {MovementType}\n" +
            $"Trainer Type: {TrainerType}\n" +
            $"Hidden Flag: {HiddenFlag}\n" +
            $"Initial Dir: {InitialDir}\n" +
            $"Has Data: {HasData}\n" +
            (HasData ? $"Data: {Data}\n" : "") +
            $"Movement Range (X-Axis): {MovementRangeX}\n" +
            $"Movement Range (Z-Axis): {MovementRangeZ}\n" +
            $"Has Clone: {HasClone}" +
            (HasClone ? $"Clone Data: {Clone}\n" : "");
        }
    }
}