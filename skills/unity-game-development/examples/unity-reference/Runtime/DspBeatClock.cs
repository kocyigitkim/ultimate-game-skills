using System;
using UnityEngine;

namespace AGDL.Reference
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class DspBeatClock : MonoBehaviour
    {
        AudioSource source;
        double start;
        bool scheduled;
        void Awake() => source = GetComponent<AudioSource>();
        public void Schedule(AudioClip clip, double leadSeconds = 0.25)
        {
            if (clip == null || !(leadSeconds > 0) || double.IsInfinity(leadSeconds)) throw new ArgumentException();
            source.Stop(); source.clip = clip;
            start = AudioSettings.dspTime + leadSeconds;
            source.PlayScheduled(start);
            scheduled = true;
        }
        public double SongTime => scheduled ? AudioSettings.dspTime - start : double.NaN;
        // Caller maps the device timestamp to DSP time and consumes a matched note only once.
        // Pause/resume, device changes and calibration require a game-specific policy.
        public int Grade(double eventDspTime, double noteSeconds, double calibrationSeconds, double perfect, double good)
        {
            if (!scheduled) throw new InvalidOperationException("No scheduled clip");
            return GameRules.TimingGrade(eventDspTime - start - calibrationSeconds - noteSeconds, perfect, good);
        }
    }
}
