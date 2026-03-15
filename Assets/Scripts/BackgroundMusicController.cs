using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusicController : MonoBehaviour
{
    // Should be used to calculate how much score a player is given for a given parry
    public enum BeatAccuracyMultiplier
    {
        Bad = 0,
        Okay = 1,
        Good = 2,
        Perfect = 4
    }
    public AudioClip nowPlaying;
    public BeatAccuracyMultiplier onBeat;
    public Dictionary<string, string> backgroundMusicMap = new();
    public GameObject rhythmPanel;
    public GameObject rhythmIndicatorPrefab;

    private const int MIN_BPM = 60;
    private const int MAX_BPM = 180;
    private const int BPM_RESOLUTION = 10;
    private const int BASE_FREQ = 44100;
    private const int BASE_CHANNELS = 2;
    private const int BASE_SPLIT_SAMPLE_SIZE = 2205;
    private const float BEAT_THRESHOLD = 0.1f;

    private struct BPMMatchData
    {
        public int bpm;
        public float match;
    }

    private AudioSource m_AudioSource;
    private int computedBPM;
    private float cycleLength;
    private float timeCounter = 0;
    private GameObject rhythmMidpoint;
    private readonly GameObject[] indicators;

    private static BPMMatchData[] bpmData = new BPMMatchData[(MAX_BPM - MIN_BPM) / BPM_RESOLUTION + 1];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
        SetupClips();

        if (rhythmPanel != null)
        {
            rhythmMidpoint = rhythmPanel.transform.GetChild(0).gameObject;
            if (rhythmMidpoint == null)
            {
                Debug.LogWarning("Could not get midpoint of beat panel!");
            }
        }

        // For testing; should be done dynamically
        LoadTrack("MAIN_MENU");
        TogglePlayPause();
    }

    // Update is called once per frame
    void Update()
    {
        if (m_AudioSource.isPlaying)
        {
            timeCounter += Time.deltaTime;
        }

        onBeat = CheckOnBeat();

        if (timeCounter >= cycleLength)
        {
            timeCounter -= cycleLength;
        }

        UpdateUI();
    }

    private void SetupClips()
    {
        backgroundMusicMap.Add("MAIN_MENU", "AudioClips/Ether_Disco");
        backgroundMusicMap.Add("TUTORIAL", "AudioClips/Juniper");

        // TODO: Maybe add sanity checking for all AudioClips?
    }

    // Should be called when a music change is needed.
    public void LoadTrack(string key)
    {
        m_AudioSource.clip = Resources.Load<AudioClip>(backgroundMusicMap[key]);
        nowPlaying = m_AudioSource.clip;
        computedBPM = AnalyzeBPM();
        cycleLength = 1f / (computedBPM / 60);
    }

    private void TogglePlayPause()
    {
        if (m_AudioSource.isPlaying)
        {
            m_AudioSource.Pause();
        }
        else
        {
            m_AudioSource.Play();
        }
    }

    private BeatAccuracyMultiplier CheckOnBeat()
    {
        BeatAccuracyMultiplier checkVal = BeatAccuracyMultiplier.Bad;
        float progress = timeCounter / cycleLength;

        if (progress < BEAT_THRESHOLD || progress > 1 - BEAT_THRESHOLD)
        {
            checkVal = BeatAccuracyMultiplier.Perfect;
        }
        else if (progress < BEAT_THRESHOLD * 2 || progress > 1 - BEAT_THRESHOLD * 2)
        {
            checkVal = BeatAccuracyMultiplier.Good;
        }
        else if (progress < BEAT_THRESHOLD * 3 || progress > 1 - BEAT_THRESHOLD * 3)
        {
            checkVal = BeatAccuracyMultiplier.Okay;
        }
        if (checkVal != onBeat)
        {
            if ((int)checkVal > 0)
            {
                // Debug.Log("We are ON beat, score multiplier " + checkVal);
            }
            else
            {
                // Debug.Log("We are OFF beat");
            }
        }

        return checkVal;
    }

    private void UpdateUI()
    {
        if (nowPlaying == null)
        {
            return;
        }

        if (rhythmPanel == null) return;

        float currentValue = cycleLength - timeCounter;
        float panelWidth = ((RectTransform)rhythmPanel.transform).rect.width;

        while (currentValue < 2.5)
        {
            GameObject left = Instantiate(rhythmIndicatorPrefab, rhythmMidpoint.transform);
            GameObject right = Instantiate(rhythmIndicatorPrefab, rhythmMidpoint.transform);

            left.transform.localPosition = new Vector3(0, 0, 0);
            left.transform.position -= new Vector3(currentValue / 5f * panelWidth, 0, 0);
            right.transform.localPosition = new Vector3(0, 0, 0);
            right.transform.position += new Vector3(currentValue / 5f * panelWidth, 0, 0);

            currentValue += cycleLength;

            Destroy(left, 0.05f);
            Destroy(right, 0.05f);
        }
    }

    // Much of the below is adapted from https://github.com/westhillapps/UniBpmAnalyzer
    int AnalyzeBPM()
    {
        for (int i = 0; i < bpmData.Length; i++)
        {
            bpmData[i].match = 0f;
        }

        int freq = nowPlaying.frequency;
        int channels = nowPlaying.channels;
        int splitFrameSize = Mathf.FloorToInt((freq / BASE_FREQ) * (channels / BASE_CHANNELS) * BASE_SPLIT_SAMPLE_SIZE);

        var samples = new float[nowPlaying.samples * channels];
        nowPlaying.GetData(samples, 0);

        var volume = CreateVolumeArray(samples, freq, channels, splitFrameSize);

        int bpm = FindBPM(volume, freq, splitFrameSize);

        Debug.Log("BPM: " + bpm);

        return bpm;
    }

    float[] CreateVolumeArray(float[] samples, int frequency, int channels, int splitFrameSize)
    {
        // Do not remove this cast!
        var volumeArray = new float[Mathf.CeilToInt((float)samples.Length / (float)splitFrameSize)];
        int powerIndex = 0;

        for (int sampleIndex = 0; sampleIndex < samples.Length; sampleIndex += splitFrameSize)
        {
            float sum = 0f;
            for (int frameIndex = sampleIndex; frameIndex < sampleIndex + splitFrameSize; frameIndex++)
            {
                if (samples.Length <= frameIndex)
                    break;
                float absVal = Mathf.Abs(samples[frameIndex]);
                if (absVal > 1f) continue;

                sum += (absVal * absVal);
            }
            volumeArray[powerIndex] = Mathf.Sqrt(sum / splitFrameSize);
            powerIndex++;
        }

        float maxVolume = volumeArray.Max();
        for (int i = 0; i < volumeArray.Length; i++)
        {
            volumeArray[i] = volumeArray[i] / maxVolume;
        }

        return volumeArray;
    }

    int FindBPM(float[] volumeArray, int freq, int splitFrameSize)
    {
        var diffList = new List<float>();
        for (int i = 1; i < volumeArray.Length; i++)
        {
            diffList.Add(Mathf.Max(volumeArray[i] - volumeArray[i - 1], 0f));
        }

        int index = 0;
        float splitFreq = (float)freq / (float)splitFrameSize;

        for (int bpm = MIN_BPM; bpm <= MAX_BPM; bpm += BPM_RESOLUTION, index++)
        {
            float sinMatch = 0f;
            float cosMatch = 0f;
            float bps = (float)bpm / 60f;

            if (diffList.Count > 0)
            {
                for (int i = 0; i < diffList.Count; i++)
                {
                    sinMatch += diffList[i] * Mathf.Sin(i * 2f * Mathf.PI * bps / splitFreq);
                    cosMatch += diffList[i] * Mathf.Cos(i * 2f * Mathf.PI * bps / splitFreq);
                }

                sinMatch *= 1f / diffList.Count;
                cosMatch *= 1f / diffList.Count;
            }

            float match = Mathf.Sqrt((sinMatch * sinMatch) + (cosMatch * cosMatch));

            bpmData[index].bpm = bpm;
            bpmData[index].match = match;
        }

        int matchIndex = Array.FindIndex(bpmData, x => x.match == bpmData.Max(y => y.match));

        return bpmData[matchIndex].bpm;
    }

}
