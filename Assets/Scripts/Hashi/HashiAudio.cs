using System;
using UnityEngine;

namespace Puentes.Hashi
{
    public class HashiAudio : MonoBehaviour
    {
        private const string PrefMuted = "Puentes_Muted";
        private const int SampleRate = 44100;

        private AudioSource _source;
        private bool _muted;

        private AudioClip _bridgeSingleClip;
        private AudioClip _bridgeDoubleClip;
        private AudioClip _bridgeProvClip;
        private AudioClip _bridgeRemoveClip;
        private AudioClip _markXClip;
        private AudioClip _islandCompleteClip;
        private AudioClip _errorClip;
        private AudioClip _hintClip;
        private AudioClip _confirmClip;
        private AudioClip _discardClip;
        private AudioClip _victoryClip;

        public bool IsMuted => _muted;

        private void Awake()
        {
            _muted = PlayerPrefs.GetInt(PrefMuted, 0) == 1;
            _source = gameObject.GetComponent<AudioSource>();
            if (_source == null)
                _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;

            BuildClips();
        }

        public void ToggleMute()
        {
            _muted = !_muted;
            PlayerPrefs.SetInt(PrefMuted, _muted ? 1 : 0);
        }

        public void PlayBridgeAdd(int count, bool provisional)
        {
            if (provisional)
                Play(_bridgeProvClip, 0.32f, count == 2 ? 1.12f : 1.0f);
            else if (count == 2)
                Play(_bridgeDoubleClip, 0.40f, 1.0f);
            else
                Play(_bridgeSingleClip, 0.38f, 1.0f);
        }

        public void PlayBridgeRemove() => Play(_bridgeRemoveClip, 0.30f, 1.0f);
        public void PlayMarkX(bool placed) => Play(_markXClip, 0.24f, placed ? 1.0f : 0.80f);
        public void PlayIslandComplete() => Play(_islandCompleteClip, 0.28f, 1.0f);
        public void PlayError() => Play(_errorClip, 0.30f, 1.0f);
        public void PlayHint() => Play(_hintClip, 0.34f, 1.0f);
        public void PlayConfirm() => Play(_confirmClip, 0.36f, 1.0f);
        public void PlayDiscard() => Play(_discardClip, 0.30f, 1.0f);
        public void PlayVictory() => Play(_victoryClip, 0.42f, 1.0f);

        private void Play(AudioClip clip, float volume, float pitch)
        {
            if (_muted || clip == null || _source == null) return;
            _source.pitch = pitch;
            _source.PlayOneShot(clip, volume);
        }

        private void BuildClips()
        {
            _bridgeSingleClip = CreateTone("BridgeSingle", 0.085f, t =>
                Mathf.Sin(2f * Mathf.PI * 360f * t) * 0.7f +
                Mathf.Sin(2f * Mathf.PI * 720f * t) * 0.25f, 26f);

            _bridgeDoubleClip = CreateTone("BridgeDouble", 0.11f, t =>
                Mathf.Sin(2f * Mathf.PI * 480f * t) * 0.65f +
                Mathf.Sin(2f * Mathf.PI * 960f * t) * 0.30f, 22f);

            _bridgeProvClip = CreateTone("BridgeProv", 0.06f, t =>
                Mathf.Sin(2f * Mathf.PI * 660f * t) * 0.6f, 38f);

            _bridgeRemoveClip = CreateTone("BridgeRemove", 0.08f, t =>
            {
                float freq = Mathf.Lerp(320f, 190f, t / 0.08f);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f;
            }, 24f);

            _markXClip = CreateTone("MarkX", 0.05f, t =>
                Mathf.Sin(2f * Mathf.PI * 520f * t) * 0.45f +
                Mathf.Sin(2f * Mathf.PI * 780f * t) * 0.20f, 45f);

            _islandCompleteClip = CreateTone("IslandComplete", 0.19f, t =>
                Mathf.Sin(2f * Mathf.PI * 587.33f * t) * 0.55f +
                Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.35f, 12f);

            _errorClip = CreateTone("Error", 0.15f, t =>
                (Mathf.Sin(2f * Mathf.PI * 165f * t) * 0.65f +
                 Mathf.Sin(2f * Mathf.PI * 155f * t) * 0.45f), 14f);

            _hintClip = CreateSequence("Hint", new[] { 659.25f, 987.77f }, 0.085f, 0.24f);
            _confirmClip = CreateSequence("Confirm", new[] { 523.25f, 659.25f, 783.99f }, 0.06f, 0.20f);
            _discardClip = CreateSequence("Discard", new[] { 440f, 311.13f }, 0.07f, 0.16f);
            _victoryClip = CreateSequence("Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.50f }, 0.095f, 0.48f);
        }

        private static AudioClip CreateTone(string clipName, float duration, Func<float, float> wave, float decayRate)
        {
            int samples = Mathf.CeilToInt(duration * SampleRate);
            var data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float attack = Mathf.Clamp01(t / 0.006f);
                float env = attack * Mathf.Exp(-decayRate * t);
                data[i] = Mathf.Clamp(wave(t) * env, -1f, 1f);
            }

            var clip = AudioClip.Create(clipName, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateSequence(string clipName, float[] notes, float noteStep, float noteLen)
        {
            float totalDur = notes.Length * noteStep + noteLen;
            int samples = Mathf.CeilToInt(totalDur * SampleRate);
            var data = new float[samples];

            for (int n = 0; n < notes.Length; n++)
            {
                float start = n * noteStep;
                float freq = notes[n];
                int startIdx = Mathf.FloorToInt(start * SampleRate);
                int lenIdx = Mathf.CeilToInt(noteLen * SampleRate);

                for (int i = 0; i < lenIdx && startIdx + i < samples; i++)
                {
                    float t = i / (float)SampleRate;
                    float attack = Mathf.Clamp01(t / 0.008f);
                    float env = attack * Mathf.Exp(-8.5f * t);
                    float sample = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f +
                                    Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.2f) * env;
                    data[startIdx + i] = Mathf.Clamp(data[startIdx + i] + sample, -1f, 1f);
                }
            }

            var clip = AudioClip.Create(clipName, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
