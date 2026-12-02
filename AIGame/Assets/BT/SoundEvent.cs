using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/SoundEvent")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "SoundEvent", message: "Noise is made at a [location]", category: "Events", id: "948a559846a3245c4f431d987aecb301")]
public sealed partial class SoundEvent : EventChannel<Vector3> { }

