using UnityEngine;
using System;

public static class DoorEvent
{
	public static event Action<DoorState> DoorStateChanged;
	public static void RaiseDoorStateChanged(DoorState state)
	{
		DoorStateChanged?.Invoke(state);
	}

	public enum DoorState
	{
		Locked,
		Unlocked
	}
}
