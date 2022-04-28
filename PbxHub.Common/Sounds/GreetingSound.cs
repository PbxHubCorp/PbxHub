using System;

namespace PbxHub.Common.Sounds
{
    public class GreetingSound
    {
        public GreetingSound()
        {
            soundId = Guid.Empty.ToString();
            soundFile = "";
        }

        public string soundId { get; set; }
        public string soundFile { get; set; }

        public static GreetingSound FromSoundFile(SoundFile soundFile) => new GreetingSound()
            { soundId = soundFile.soundId, soundFile = soundFile.soundFile };
    }
}