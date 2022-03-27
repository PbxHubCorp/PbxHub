namespace PbxHubApi.Common.SharedModels
{
    public class Destination
    {
        public Destination()
        {

        }

        public Destination(int Id, string name, DestinationTypes type)
        {
            id = Id;
            Name = name;
            Type = new DestinationType(type);
        }

        public int id { get; set; }
        public string Name { get; set; }
        public DestinationType Type { get; set; }
    }

    public class DestinationType
    {
        public DestinationType()
        {

        }

        public DestinationType(DestinationTypes type)
        {
            id = (int)type;
            Name = type.ToString();
        }

        public int id { get; set; }
        public string Name { get; set; }
    }

    public enum DestinationTypes
    {
        Unassigned,
        User,
        AutoAttendant,
        CallFlow,
        Queue,
        Voicemail,
        Legacy
    }
}
