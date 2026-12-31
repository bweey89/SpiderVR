using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

/// <summary>Replacement for the obsolete XRDevice.isPresent.</summary>
public static class XRStatus
{
    static readonly List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
    public static bool HeadsetActive
    {
        get
        {
            SubsystemManager.GetInstances(displays);
            foreach (var d in displays) if (d.running) return true;
            return false;
        }
    }
}
