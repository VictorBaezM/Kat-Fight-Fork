using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
    public GameObject feedbackPanel;

    private const int BASE_FREQ = 44100;
    private const int BASE_CHANNELS = 2;
    private const int BASE_SPLIT_SAMPLE_SIZE = 2205;
    private const float BEAT_THRESHOLD = 0.1f;
    private const int BPM_RESOLUTION = 10;
    private const int MAX_BPM = 180;
    private const int MIN_BPM = 60;
    private Color FEEDBACK_COLOR_BAD = Color.red;
    private Color FEEDBACK_COLOR_OKAY = Color.white;
    private Color FEEDBACK_COLOR_GOOD = Color.yellow;
    private Color FEEDBACK_COLOR_PERFECT = Color.green;

    private struct BPMMatchData
    {
        public int bpm;
        public float match;
    }

    private static BPMMatchData[] bpmData = new BPMMatchData[(MAX_BPM - MIN_BPM) / BPM_RESOLUTION + 1];
    private int computedBPM;
    private float cycleLength;
    private GameObject feedbackTextBad;
    private GameObject feedbackTextOkay;
    private GameObject feedbackTextGood;
    private GameObject feedbackTextPerfect;
    private bool hitRegisteredThisCycle = false;
    private AudioSource m_AudioSource;
    private GameObject rhythmMidpoint;
    private float timeCounter = 0;
    private int uiAlphaValue = 255;
    private float fadeTimer = 5f;

    private void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
        m_AudioSource.loop = true;
        m_AudioSource.volume = 0.107f;
        SetupClips();

        if (rhythmPanel != null)
        {
            rhythmMidpoint = rhythmPanel.transform.GetChild(0).gameObject;
            if (rhythmMidpoint == null)
            {
                // Debug.LogWarning("Could not get midpoint of beat panel!");
            }
        }
        else
        {
            // Debug.LogWarning("Cannot find rhythm indicator panel!");
        }

        if (feedbackPanel != null)
        {
            feedbackTextBad = feedbackPanel.transform.GetChild(0).gameObject;
            feedbackTextOkay = feedbackPanel.transform.GetChild(1).gameObject;
            feedbackTextGood = feedbackPanel.transform.GetChild(2).gameObject;
            feedbackTextPerfect = feedbackPanel.transform.GetChild(3).gameObject;
        }
        else
        {
            // Debug.LogWarning("Cannot get rhythm feedback panel!");
        }

        uiAlphaValue = 255;
        fadeTimer = 5f;

        DisableAllFeedbackText();

        if (nowPlaying == null)
            // TODO: Remove this, for testing only
            LoadTrack("MAIN_MENU");
        TogglePlayPause();
    }

    private void Update()
    {
        if (m_AudioSource.isPlaying) timeCounter += Time.deltaTime;

        onBeat = CheckOnBeat();

        if (timeCounter >= cycleLength) timeCounter -= cycleLength;

        UpdateUI();
    }

    // Should be called when a music change is needed.
    public void LoadTrack(string key)
    {
        m_AudioSource.clip = Resources.Load<AudioClip>(backgroundMusicMap[key]);
        nowPlaying = m_AudioSource.clip;
        computedBPM = AnalyzeBPM();
        cycleLength = 1f / (computedBPM / 60);
    }

    // Should be called when the player attempts to parry. Will change the
    // midpoint and background of the rhythm indicator to a color that corresponds
    //  to how close we are to being on-beat.
    public void RegisterHit(bool forceBad = false)
    {
        if (feedbackPanel == null) return;
        DisableAllFeedbackText();
        var midpointImage = rhythmMidpoint.GetComponent<RawImage>();
        var panelImage = rhythmPanel.GetComponent<Image>();
        var feedbackPanelImage = feedbackPanel.GetComponent<Image>();

        feedbackPanelImage.color = Color.white;
        hitRegisteredThisCycle = true;

        switch (forceBad ? BeatAccuracyMultiplier.Bad : onBeat)
        {
            case BeatAccuracyMultiplier.Bad:
                midpointImage.color = new Vector4(FEEDBACK_COLOR_BAD.r, FEEDBACK_COLOR_BAD.g, FEEDBACK_COLOR_BAD.b, uiAlphaValue);
                panelImage.color = new Vector4(FEEDBACK_COLOR_BAD.r, FEEDBACK_COLOR_BAD.g, FEEDBACK_COLOR_BAD.b, uiAlphaValue);
                feedbackTextBad.SetActive(true);
                break;
            case BeatAccuracyMultiplier.Okay:
                midpointImage.color = new Vector4(FEEDBACK_COLOR_OKAY.r, FEEDBACK_COLOR_OKAY.g, FEEDBACK_COLOR_OKAY.b, uiAlphaValue);
                panelImage.color = new Vector4(FEEDBACK_COLOR_OKAY.r, FEEDBACK_COLOR_OKAY.g, FEEDBACK_COLOR_OKAY.b, uiAlphaValue);
                feedbackTextOkay.SetActive(true);
                break;
            case BeatAccuracyMultiplier.Good:
                midpointImage.color = new Vector4(FEEDBACK_COLOR_GOOD.r, FEEDBACK_COLOR_GOOD.g, FEEDBACK_COLOR_GOOD.b, uiAlphaValue);
                feedbackPanelImage.color = new Vector4(FEEDBACK_COLOR_GOOD.r, FEEDBACK_COLOR_GOOD.g, FEEDBACK_COLOR_GOOD.b, uiAlphaValue);
                feedbackTextGood.SetActive(true);
                break;
            case BeatAccuracyMultiplier.Perfect:
                midpointImage.color = new Vector4(FEEDBACK_COLOR_PERFECT.r, FEEDBACK_COLOR_PERFECT.g, FEEDBACK_COLOR_PERFECT.b, uiAlphaValue);
                panelImage.color = new Vector4(FEEDBACK_COLOR_PERFECT.r, FEEDBACK_COLOR_PERFECT.g, FEEDBACK_COLOR_PERFECT.b, uiAlphaValue);
                feedbackPanelImage.color = Color.grey;
                feedbackTextPerfect.SetActive(true);
                break;
            default:
                // Debug.LogWarning("Invalid on beat type");
                break;
        }
    }

    private void DisableAllFeedbackText()
    {
        if (feedbackTextBad != null) {
            feedbackTextBad.SetActive(false);
        }
        if (feedbackTextOkay != null) {
            feedbackTextOkay.SetActive(false);
        }
        if (feedbackTextGood != null) {
            feedbackTextGood.SetActive(false);
        }
        if (feedbackTextPerfect != null) {
            feedbackTextPerfect.SetActive(false);
        }
    }

    // Adds the music tracks to the backgroundMusicMap, to be loaded with
    // LoadTrack().
    private void SetupClips()
    {
        backgroundMusicMap.Add("MAIN_MENU", "AudioClips/Ether_Disco");
        backgroundMusicMap.Add("TUTORIAL", "AudioClips/Juniper");

        // TODO: Maybe add sanity checking for all AudioClips?
    }

    // Should be used to start or stop the music and rhythm tracking.
    public void TogglePlayPause()
    {
        if (m_AudioSource.isPlaying)
            m_AudioSource.Pause();
        else
            m_AudioSource.Play();
    }

    // Returns a BeatAccuracyMultipler indicating how close or far the player is
    // to be on or off-beat. Also checks to see whether the player has missed
    // this cycle entirely.
    private BeatAccuracyMultiplier CheckOnBeat()
    {
        var checkVal = BeatAccuracyMultiplier.Bad;
        var progress = timeCounter / cycleLength;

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
        else
        {
            checkVal = BeatAccuracyMultiplier.Bad;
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

    // Adds moving rhythm indicators to the rhythm panel to show the player when the
    // next beat will arrive.
    private void UpdateUI()
    {
        if (nowPlaying == null) return;

        if (rhythmPanel == null) return;

        var currentValue = cycleLength - timeCounter;
        var panelWidth = ((RectTransform)rhythmPanel.transform).rect.width;

        if (hitRegisteredThisCycle)
        {
            fadeTimer = 5f;
            uiAlphaValue = 255;
        }
        else
        {
            fadeTimer -= Time.deltaTime;

            if (fadeTimer <= 3f)
            {
                uiAlphaValue = (int)(255 * fadeTimer / 15);
                if (fadeTimer < 0f)
                {
                    fadeTimer = 0f;
                    uiAlphaValue = 0;
                }
                rhythmPanel.GetComponent<Image>().color = FEEDBACK_COLOR_OKAY;
                rhythmMidpoint.GetComponent<RawImage>().color = FEEDBACK_COLOR_OKAY;
                DisableAllFeedbackText();
            }
        }

        var rhythmColor = rhythmPanel.GetComponent<Image>().color;
        rhythmPanel.GetComponent<Image>().color = new Vector4(rhythmColor.r, rhythmColor.g, rhythmColor.b, uiAlphaValue);

        var feedbackColor = feedbackPanel.GetComponent<Image>().color;
        feedbackPanel.GetComponent<Image>().color = new Vector4(feedbackColor.r, feedbackColor.g, feedbackColor.b, uiAlphaValue);

        var midpointColor = rhythmMidpoint.GetComponent<RawImage>().color;
        rhythmMidpoint.GetComponent<RawImage>().color = new Vector4(midpointColor.r, midpointColor.g, midpointColor.b, uiAlphaValue);

        while (currentValue < 2.5)
        {
            var left = Instantiate(rhythmIndicatorPrefab, rhythmMidpoint.transform);
            var right = Instantiate(rhythmIndicatorPrefab, rhythmMidpoint.transform);

            left.transform.localPosition = new Vector3(0, 0, 0);
            left.transform.position -= new Vector3(currentValue / 5f * panelWidth, 0, 0);
            right.transform.localPosition = new Vector3(0, 0, 0);
            right.transform.position += new Vector3(currentValue / 5f * panelWidth, 0, 0);

            // Set desired alpha to new rhythm elements
            Color c = left.GetComponent<RawImage>().color;
            left.GetComponent<RawImage>().color = new Vector4(c.r, c.g, c.b, uiAlphaValue);
            right.GetComponent<RawImage>().color = new Vector4(c.r, c.g, c.b, uiAlphaValue);
            currentValue += cycleLength;

            Destroy(left, 0.05f);
            Destroy(right, 0.05f);
        }

        hitRegisteredThisCycle = false;
    }

    // Much of the below is adapted from https://github.com/westhillapps/UniBpmAnalyzer
    private int AnalyzeBPM()
    {
        for (var i = 0; i < bpmData.Length; i++) bpmData[i].match = 0f;

        var freq = nowPlaying.frequency;
        var channels = nowPlaying.channels;
        var splitFrameSize = Mathf.FloorToInt(freq / BASE_FREQ * (channels / BASE_CHANNELS) * BASE_SPLIT_SAMPLE_SIZE);

        var samples = new float[nowPlaying.samples * channels];
        nowPlaying.GetData(samples, 0);

        var volume = CreateVolumeArray(samples, freq, channels, splitFrameSize);

        var bpm = FindBPM(volume, freq, splitFrameSize);

        // Debug.Log("BPM: " + bpm);

        return bpm;
    }

    private float[] CreateVolumeArray(float[] samples, int frequency, int channels, int splitFrameSize)
    {
        // Do not remove this cast!
        var volumeArray = new float[Mathf.CeilToInt((float)samples.Length / (float)splitFrameSize)];
        var powerIndex = 0;

        for (var sampleIndex = 0; sampleIndex < samples.Length; sampleIndex += splitFrameSize)
        {
            var sum = 0f;
            for (var frameIndex = sampleIndex; frameIndex < sampleIndex + splitFrameSize; frameIndex++)
            {
                if (samples.Length <= frameIndex)
                    break;
                var absVal = Mathf.Abs(samples[frameIndex]);
                if (absVal > 1f) continue;

                sum += absVal * absVal;
            }

            volumeArray[powerIndex] = Mathf.Sqrt(sum / splitFrameSize);
            powerIndex++;
        }

        var maxVolume = volumeArray.Max();
        for (var i = 0; i < volumeArray.Length; i++) volumeArray[i] = volumeArray[i] / maxVolume;

        return volumeArray;
    }

    private int FindBPM(float[] volumeArray, int freq, int splitFrameSize)
    {
        var diffList = new List<float>();
        for (var i = 1; i < volumeArray.Length; i++) diffList.Add(Mathf.Max(volumeArray[i] - volumeArray[i - 1], 0f));

        var index = 0;
        var splitFreq = (float)freq / (float)splitFrameSize;

        for (var bpm = MIN_BPM; bpm <= MAX_BPM; bpm += BPM_RESOLUTION, index++)
        {
            var sinMatch = 0f;
            var cosMatch = 0f;
            var bps = (float)bpm / 60f;

            if (diffList.Count > 0)
            {
                for (var i = 0; i < diffList.Count; i++)
                {
                    sinMatch += diffList[i] * Mathf.Sin(i * 2f * Mathf.PI * bps / splitFreq);
                    cosMatch += diffList[i] * Mathf.Cos(i * 2f * Mathf.PI * bps / splitFreq);
                }

                sinMatch *= 1f / diffList.Count;
                cosMatch *= 1f / diffList.Count;
            }

            var match = Mathf.Sqrt(sinMatch * sinMatch + cosMatch * cosMatch);

            bpmData[index].bpm = bpm;
            bpmData[index].match = match;
        }

        var matchIndex = Array.FindIndex(bpmData, x => x.match == bpmData.Max(y => y.match));

        return bpmData[matchIndex].bpm;
    }
}