using System;
using UnityEngine;

// This script makes the clock on the wall show the REAL time.
public class Clock : MonoBehaviour
{
    // Drag the 3 clock hands into these boxes in the Inspector
    public Transform hourHand;
    public Transform minuteHand;
    public Transform secondHand;

    void Update()
    {
        // Ask the computer: "What time is it right now?"
        DateTime now = DateTime.Now;

        // A clock is a circle, and a circle is 360 degrees.

        // 60 seconds go all the way round, so each second = 360 / 60 = 6 degrees
        secondHand.localRotation = Quaternion.Euler(now.Second * 6f, 0f, 0f);

        // 60 minutes go all the way round, so each minute = 6 degrees too
        minuteHand.localRotation = Quaternion.Euler(now.Minute * 6f, 0f, 0f);

        // 12 hours go all the way round, so each hour = 360 / 12 = 30 degrees
        // (% 12 turns 13 o'clock into 1 o'clock)
        // The hour hand also creeps forward a tiny bit every minute (30 / 60 = 0.5 degrees)
        hourHand.localRotation = Quaternion.Euler((now.Hour % 12) * 30f + now.Minute * 0.5f, 0f, 0f);
    }
}
