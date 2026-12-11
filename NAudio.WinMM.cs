using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using Microsoft.Win32;
using NAudio.CoreAudioApi;
using NAudio.Mixer;
using NAudio.Utils;
using NAudio.Wave.Compression;

namespace NAudio.Mixer
{
	/// <summary>
	/// Boolean mixer control
	/// </summary>
	public class BooleanMixerControl : MixerControl
	{
		private MixerInterop.MIXERCONTROLDETAILS_BOOLEAN boolDetails;

		/// <summary>
		/// The current value of the control
		/// </summary>
		public bool Value
		{
			get
			{
				GetControlDetails();
				return boolDetails.fValue == 1;
			}
			set
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				boolDetails.fValue = (value ? 1 : 0);
				mixerControlDetails.paDetails = Marshal.AllocHGlobal(Marshal.SizeOf(boolDetails));
				Marshal.StructureToPtr(boolDetails, mixerControlDetails.paDetails, fDeleteOld: false);
				MmException.Try(MixerInterop.mixerSetControlDetails(mixerHandle, ref mixerControlDetails, MixerFlags.Mixer | mixerHandleType), "mixerSetControlDetails");
				Marshal.FreeHGlobal(mixerControlDetails.paDetails);
			}
		}

		internal BooleanMixerControl(MixerInterop.MIXERCONTROL mixerControl, IntPtr mixerHandle, MixerFlags mixerHandleType, int nChannels)
		{
			base.mixerControl = mixerControl;
			base.mixerHandle = mixerHandle;
			base.mixerHandleType = mixerHandleType;
			base.nChannels = nChannels;
			mixerControlDetails = default;
			GetControlDetails();
		}

		/// <summary>
		/// Gets the details for this control
		/// </summary>
		/// <param name="pDetails">memory pointer</param>
		protected override void GetDetails(IntPtr pDetails)
		{
			boolDetails = Marshal.PtrToStructure<MixerInterop.MIXERCONTROLDETAILS_BOOLEAN>(pDetails);
		}
	}
	/// <summary>
	/// Custom Mixer control
	/// </summary>
	public class CustomMixerControl : MixerControl
	{
		internal CustomMixerControl(MixerInterop.MIXERCONTROL mixerControl, IntPtr mixerHandle, MixerFlags mixerHandleType, int nChannels)
		{
			base.mixerControl = mixerControl;
			base.mixerHandle = mixerHandle;
			base.mixerHandleType = mixerHandleType;
			base.nChannels = nChannels;
			mixerControlDetails = default;
			GetControlDetails();
		}

		/// <summary>
		/// Get the data for this custom control
		/// </summary>
		/// <param name="pDetails">pointer to memory to receive data</param>
		protected override void GetDetails(IntPtr pDetails)
		{
		}
	}
	/// <summary>
	/// List text mixer control
	/// </summary>
	public class ListTextMixerControl : MixerControl
	{
		internal ListTextMixerControl(MixerInterop.MIXERCONTROL mixerControl, IntPtr mixerHandle, MixerFlags mixerHandleType, int nChannels)
		{
			base.mixerControl = mixerControl;
			base.mixerHandle = mixerHandle;
			base.mixerHandleType = mixerHandleType;
			base.nChannels = nChannels;
			mixerControlDetails = default;
			GetControlDetails();
		}

		/// <summary>
		/// Get the details for this control
		/// </summary>
		/// <param name="pDetails">Memory location to read to</param>
		protected override void GetDetails(IntPtr pDetails)
		{
		}
	}
	/// <summary>Represents a Windows mixer device</summary>
	public class Mixer
	{
		private MixerInterop.MIXERCAPS caps;

		private IntPtr mixerHandle;

		private MixerFlags mixerHandleType;

		/// <summary>The number of mixer devices available</summary>	
		public static int NumberOfDevices => MixerInterop.mixerGetNumDevs();

		/// <summary>The number of destinations this mixer supports</summary>
		public int DestinationCount => (int)caps.cDestinations;

		/// <summary>The name of this mixer device</summary>
		public string Name => caps.szPname;

		/// <summary>The manufacturer code for this mixer device</summary>
		public Manufacturers Manufacturer => (Manufacturers)caps.wMid;

		/// <summary>The product identifier code for this mixer device</summary>
		public int ProductID => caps.wPid;

		/// <summary>
		/// A way to enumerate the destinations
		/// </summary>
		public IEnumerable<MixerLine> Destinations
		{
			get
			{
				for (int destination = 0; destination < DestinationCount; destination++)
				{
					yield return GetDestination(destination);
				}
			}
		}

		/// <summary>
		/// A way to enumerate all available devices
		/// </summary>
		public static IEnumerable<Mixer> Mixers
		{
			get
			{
				for (int device = 0; device < NumberOfDevices; device++)
				{
					yield return new Mixer(device);
				}
			}
		}

		/// <summary>Connects to the specified mixer</summary>
		/// <param name="mixerIndex">The index of the mixer to use. 
		/// This should be between zero and NumberOfDevices - 1</param>
		public Mixer(int mixerIndex)
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			if (mixerIndex < 0 || mixerIndex >= NumberOfDevices)
			{
				throw new ArgumentOutOfRangeException("mixerID");
			}
			caps = default;
			MmException.Try(MixerInterop.mixerGetDevCaps((IntPtr)mixerIndex, ref caps, Marshal.SizeOf(caps)), "mixerGetDevCaps");
			mixerHandle = (IntPtr)mixerIndex;
			mixerHandleType = MixerFlags.Mixer;
		}

		/// <summary>Retrieve the specified MixerDestination object</summary>
		/// <param name="destinationIndex">The ID of the destination to use.
		/// Should be between 0 and DestinationCount - 1</param>
		public MixerLine GetDestination(int destinationIndex)
		{
			if (destinationIndex < 0 || destinationIndex >= DestinationCount)
			{
				throw new ArgumentOutOfRangeException("destinationIndex");
			}
			return new MixerLine(mixerHandle, destinationIndex, mixerHandleType);
		}
	}
	/// <summary>
	/// Represents a mixer control
	/// </summary>
	public abstract class MixerControl
	{
		internal MixerInterop.MIXERCONTROL mixerControl;

		internal MixerInterop.MIXERCONTROLDETAILS mixerControlDetails;

		/// <summary>
		/// Mixer Handle
		/// </summary>
		protected IntPtr mixerHandle;

		/// <summary>
		/// Number of Channels
		/// </summary>
		protected int nChannels;

		/// <summary>
		/// Mixer Handle Type
		/// </summary>
		protected MixerFlags mixerHandleType;

		/// <summary>
		/// Mixer control name
		/// </summary>
		public string Name => mixerControl.szName;

		/// <summary>
		/// Mixer control type
		/// </summary>
		public MixerControlType ControlType => mixerControl.dwControlType;

		/// <summary>
		/// Is this a boolean control
		/// </summary>
		public bool IsBoolean => IsControlBoolean(mixerControl.dwControlType);

		/// <summary>
		/// True if this is a list text control
		/// </summary>
		public bool IsListText => IsControlListText(mixerControl.dwControlType);

		/// <summary>
		/// True if this is a signed control
		/// </summary>
		public bool IsSigned => IsControlSigned(mixerControl.dwControlType);

		/// <summary>
		/// True if this is an unsigned control
		/// </summary>
		public bool IsUnsigned => IsControlUnsigned(mixerControl.dwControlType);

		/// <summary>
		/// True if this is a custom control
		/// </summary>
		public bool IsCustom => IsControlCustom(mixerControl.dwControlType);

		/// <summary>
		/// Gets all the mixer controls
		/// </summary>
		/// <param name="mixerHandle">Mixer Handle</param>
		/// <param name="mixerLine">Mixer Line</param>
		/// <param name="mixerHandleType">Mixer Handle Type</param>
		/// <returns></returns>
		public static IList<MixerControl> GetMixerControls(IntPtr mixerHandle, MixerLine mixerLine, MixerFlags mixerHandleType)
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			List<MixerControl> list = new List<MixerControl>();
			if (mixerLine.ControlsCount > 0)
			{
				int num = Marshal.SizeOf<MixerInterop.MIXERCONTROL>();
				MixerInterop.MIXERLINECONTROLS mixerLineControls = default;
				IntPtr intPtr = Marshal.AllocHGlobal(num * mixerLine.ControlsCount);
				mixerLineControls.cbStruct = Marshal.SizeOf(mixerLineControls);
				mixerLineControls.dwLineID = mixerLine.LineId;
				mixerLineControls.cControls = mixerLine.ControlsCount;
				mixerLineControls.pamxctrl = intPtr;
				mixerLineControls.cbmxctrl = Marshal.SizeOf<MixerInterop.MIXERCONTROL>();
				try
				{
					MmResult val = MixerInterop.mixerGetLineControls(mixerHandle, ref mixerLineControls, MixerFlags.Mixer | mixerHandleType);
					if ((int)val != 0)
					{
						throw new MmException(val, "mixerGetLineControls");
					}
					for (int i = 0; i < mixerLineControls.cControls; i++)
					{
						MixerInterop.MIXERCONTROL mIXERCONTROL = Marshal.PtrToStructure<MixerInterop.MIXERCONTROL>((IntPtr)(intPtr.ToInt64() + num * i));
						MixerControl item = GetMixerControl(mixerHandle, mixerLine.LineId, mIXERCONTROL.dwControlID, mixerLine.Channels, mixerHandleType);
						list.Add(item);
					}
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			return list;
		}

		/// <summary>
		/// Gets a specified Mixer Control
		/// </summary>
		/// <param name="mixerHandle">Mixer Handle</param>
		/// <param name="nLineId">Line ID</param>
		/// <param name="controlId">Control ID</param>
		/// <param name="nChannels">Number of Channels</param>
		/// <param name="mixerFlags">Flags to use (indicates the meaning of mixerHandle)</param>
		/// <returns></returns>
		public static MixerControl GetMixerControl(IntPtr mixerHandle, int nLineId, int controlId, int nChannels, MixerFlags mixerFlags)
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			MixerInterop.MIXERLINECONTROLS mixerLineControls = default;
			MixerInterop.MIXERCONTROL structure = default;
			IntPtr intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(structure));
			mixerLineControls.cbStruct = Marshal.SizeOf(mixerLineControls);
			mixerLineControls.cControls = 1;
			mixerLineControls.dwControlID = controlId;
			mixerLineControls.cbmxctrl = Marshal.SizeOf(structure);
			mixerLineControls.pamxctrl = intPtr;
			mixerLineControls.dwLineID = nLineId;
			MmResult val = MixerInterop.mixerGetLineControls(mixerHandle, ref mixerLineControls, MixerFlags.ListText | mixerFlags);
			if ((int)val != 0)
			{
				Marshal.FreeCoTaskMem(intPtr);
				throw new MmException(val, "mixerGetLineControls");
			}
			structure = Marshal.PtrToStructure<MixerInterop.MIXERCONTROL>(mixerLineControls.pamxctrl);
			Marshal.FreeCoTaskMem(intPtr);
			if (IsControlBoolean(structure.dwControlType))
			{
				return new BooleanMixerControl(structure, mixerHandle, mixerFlags, nChannels);
			}
			if (IsControlSigned(structure.dwControlType))
			{
				return new SignedMixerControl(structure, mixerHandle, mixerFlags, nChannels);
			}
			if (IsControlUnsigned(structure.dwControlType))
			{
				return new UnsignedMixerControl(structure, mixerHandle, mixerFlags, nChannels);
			}
			if (IsControlListText(structure.dwControlType))
			{
				return new ListTextMixerControl(structure, mixerHandle, mixerFlags, nChannels);
			}
			if (IsControlCustom(structure.dwControlType))
			{
				return new CustomMixerControl(structure, mixerHandle, mixerFlags, nChannels);
			}
			throw new InvalidOperationException($"Unknown mixer control type {structure.dwControlType}");
		}

		/// <summary>
		/// Gets the control details
		/// </summary>
		protected void GetControlDetails()
		{
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			mixerControlDetails.cbStruct = Marshal.SizeOf(mixerControlDetails);
			mixerControlDetails.dwControlID = mixerControl.dwControlID;
			if (IsCustom)
			{
				mixerControlDetails.cChannels = 0;
			}
			else if ((mixerControl.fdwControl & 1) != 0)
			{
				mixerControlDetails.cChannels = 1;
			}
			else
			{
				mixerControlDetails.cChannels = nChannels;
			}
			if ((mixerControl.fdwControl & 2) != 0)
			{
				mixerControlDetails.hwndOwner = (IntPtr)mixerControl.cMultipleItems;
			}
			else if (IsCustom)
			{
				mixerControlDetails.hwndOwner = IntPtr.Zero;
			}
			else
			{
				mixerControlDetails.hwndOwner = IntPtr.Zero;
			}
			if (IsBoolean)
			{
				mixerControlDetails.cbDetails = Marshal.SizeOf<MixerInterop.MIXERCONTROLDETAILS_BOOLEAN>();
			}
			else if (IsListText)
			{
				mixerControlDetails.cbDetails = Marshal.SizeOf<MixerInterop.MIXERCONTROLDETAILS_LISTTEXT>();
			}
			else if (IsSigned)
			{
				mixerControlDetails.cbDetails = Marshal.SizeOf<MixerInterop.MIXERCONTROLDETAILS_SIGNED>();
			}
			else if (IsUnsigned)
			{
				mixerControlDetails.cbDetails = Marshal.SizeOf<MixerInterop.MIXERCONTROLDETAILS_UNSIGNED>();
			}
			else
			{
				mixerControlDetails.cbDetails = mixerControl.Metrics.customData;
			}
			int num = mixerControlDetails.cbDetails * mixerControlDetails.cChannels;
			if ((mixerControl.fdwControl & 2) != 0)
			{
				num *= (int)mixerControl.cMultipleItems;
			}
			IntPtr intPtr = Marshal.AllocCoTaskMem(num);
			mixerControlDetails.paDetails = intPtr;
			MmResult val = MixerInterop.mixerGetControlDetails(mixerHandle, ref mixerControlDetails, MixerFlags.Mixer | mixerHandleType);
			if ((int)val == 0)
			{
				GetDetails(mixerControlDetails.paDetails);
			}
			Marshal.FreeCoTaskMem(intPtr);
			if ((int)val != 0)
			{
				throw new MmException(val, "mixerGetControlDetails");
			}
		}

		/// <summary>
		/// Gets the control details
		/// </summary>
		/// <param name="pDetails"></param>
		protected abstract void GetDetails(IntPtr pDetails);

		/// <summary>
		/// Returns true if this is a boolean control
		/// </summary>
		/// <param name="controlType">Control type</param>
		private static bool IsControlBoolean(MixerControlType controlType)
		{
			switch (controlType)
			{
			case MixerControlType.BooleanMeter:
			case MixerControlType.Boolean:
			case MixerControlType.OnOff:
			case MixerControlType.Mute:
			case MixerControlType.Mono:
			case MixerControlType.Loudness:
			case MixerControlType.StereoEnhance:
			case MixerControlType.Button:
			case MixerControlType.SingleSelect:
			case MixerControlType.Mux:
			case MixerControlType.MultipleSelect:
			case MixerControlType.Mixer:
				return true;
			default:
				return false;
			}
		}

		/// <summary>
		/// Determines whether a specified mixer control type is a list text control
		/// </summary>
		private static bool IsControlListText(MixerControlType controlType)
		{
			if (controlType == MixerControlType.Equalizer || (uint)(controlType - 1879113728) <= 1u || (uint)(controlType - 1895890944) <= 1u)
			{
				return true;
			}
			return false;
		}

		private static bool IsControlSigned(MixerControlType controlType)
		{
			switch (controlType)
			{
			case MixerControlType.SignedMeter:
			case MixerControlType.PeakMeter:
			case MixerControlType.Signed:
			case MixerControlType.Decibels:
			case MixerControlType.Slider:
			case MixerControlType.Pan:
			case MixerControlType.QSoundPan:
				return true;
			default:
				return false;
			}
		}

		private static bool IsControlUnsigned(MixerControlType controlType)
		{
			switch (controlType)
			{
			case MixerControlType.UnsignedMeter:
			case MixerControlType.Unsigned:
			case MixerControlType.Percent:
			case MixerControlType.Fader:
			case MixerControlType.Volume:
			case MixerControlType.Bass:
			case MixerControlType.Treble:
			case MixerControlType.Equalizer:
			case MixerControlType.MicroTime:
			case MixerControlType.MilliTime:
				return true;
			default:
				return false;
			}
		}

		private static bool IsControlCustom(MixerControlType controlType)
		{
			return controlType == MixerControlType.Custom;
		}

		/// <summary>
		/// String representation for debug purposes
		/// </summary>
		public override string ToString()
		{
			return $"{Name} {ControlType}";
		}
	}
	[Flags]
	internal enum MixerControlClass
	{
		Custom = 0,
		Meter = 0x10000000,
		Switch = 0x20000000,
		Number = Meter | Switch,
		Slider = 0x40000000,
		Fader = Meter | Slider,
		Time = Switch | Slider,
		List = Number | Slider,
		Mask = List
	}
	[Flags]
	internal enum MixerControlSubclass
	{
		SwitchBoolean = 0,
		SwitchButton = 0x1000000,
		MeterPolled = 0,
		TimeMicrosecs = 0,
		TimeMillisecs = SwitchButton,
		ListSingle = 0,
		ListMultiple = SwitchButton,
		Mask = 0xF000000
	}
	[Flags]
	internal enum MixerControlUnits
	{
		Custom = 0,
		Boolean = 0x10000,
		Signed = 0x20000,
		Unsigned = Boolean | Signed,
		Decibels = 0x40000,
		Percent = Boolean | Decibels,
		Mask = 0xFF0000
	}
	/// <summary>
	/// Mixer control types
	/// </summary>
	public enum MixerControlType
	{
		/// <summary>Custom</summary>
		Custom = 0,
		/// <summary>Boolean meter</summary>
		BooleanMeter = 268500992,
		/// <summary>Signed meter</summary>
		SignedMeter = 268566528,
		/// <summary>Peak meter</summary>
		PeakMeter = 268566529,
		/// <summary>Unsigned meter</summary>
		UnsignedMeter = 268632064,
		/// <summary>Boolean</summary>
		Boolean = 536936448,
		/// <summary>On Off</summary>
		OnOff = 536936449,
		/// <summary>Mute</summary>
		Mute = 536936450,
		/// <summary>Mono</summary>
		Mono = 536936451,
		/// <summary>Loudness</summary>
		Loudness = 536936452,
		/// <summary>Stereo Enhance</summary>
		StereoEnhance = 536936453,
		/// <summary>Button</summary>
		Button = 553713664,
		/// <summary>Decibels</summary>
		Decibels = 805568512,
		/// <summary>Signed</summary>
		Signed = 805437440,
		/// <summary>Unsigned</summary>
		Unsigned = 805502976,
		/// <summary>Percent</summary>
		Percent = 805634048,
		/// <summary>Slider</summary>
		Slider = 1073872896,
		/// <summary>Pan</summary>
		Pan = 1073872897,
		/// <summary>Q-sound pan</summary>
		QSoundPan = 1073872898,
		/// <summary>Fader</summary>
		Fader = 1342373888,
		/// <summary>Volume</summary>
		Volume = 1342373889,
		/// <summary>Bass</summary>
		Bass = 1342373890,
		/// <summary>Treble</summary>
		Treble = 1342373891,
		/// <summary>Equaliser</summary>
		Equalizer = 1342373892,
		/// <summary>Single Select</summary>
		SingleSelect = 1879113728,
		/// <summary>Mux</summary>
		Mux = 1879113729,
		/// <summary>Multiple select</summary>
		MultipleSelect = 1895890944,
		/// <summary>Mixer</summary>
		Mixer = 1895890945,
		/// <summary>Micro time</summary>
		MicroTime = 1610809344,
		/// <summary>Milli time</summary>
		MilliTime = 1627586560
	}
	/// <summary>
	/// Mixer Interop Flags
	/// </summary>
	[Flags]
	public enum MixerFlags
	{
		/// <summary>
		/// MIXER_OBJECTF_HANDLE 	= 0x80000000;
		/// </summary>
		Handle = int.MinValue,
		/// <summary>
		/// MIXER_OBJECTF_MIXER 	= 0x00000000;
		/// </summary>
		Mixer = 0,
		/// <summary>
		/// MIXER_OBJECTF_HMIXER
		/// </summary>
		MixerHandle = Handle,
		/// <summary>
		/// MIXER_OBJECTF_WAVEOUT
		/// </summary>
		WaveOut = 0x10000000,
		/// <summary>
		/// MIXER_OBJECTF_HWAVEOUT
		/// </summary>
		WaveOutHandle = Handle | WaveOut,
		/// <summary>
		/// MIXER_OBJECTF_WAVEIN
		/// </summary>
		WaveIn = 0x20000000,
		/// <summary>
		/// MIXER_OBJECTF_HWAVEIN
		/// </summary>
		WaveInHandle = Handle | WaveIn,
		/// <summary>
		/// MIXER_OBJECTF_MIDIOUT
		/// </summary>
		MidiOut = WaveOut | WaveIn,
		/// <summary>
		/// MIXER_OBJECTF_HMIDIOUT
		/// </summary>
		MidiOutHandle = WaveOutHandle | WaveIn,
		/// <summary>
		/// MIXER_OBJECTF_MIDIIN
		/// </summary>
		MidiIn = 0x40000000,
		/// <summary>
		/// MIXER_OBJECTF_HMIDIIN
		/// </summary>
		MidiInHandle = Handle | MidiIn,
		/// <summary>
		/// MIXER_OBJECTF_AUX
		/// </summary>
		Aux = WaveOut | MidiIn,
		/// <summary>
		/// MIXER_GETCONTROLDETAILSF_VALUE      	= 0x00000000;
		/// MIXER_SETCONTROLDETAILSF_VALUE      	= 0x00000000;
		/// </summary>
		Value = 0,
		/// <summary>
		/// MIXER_GETCONTROLDETAILSF_LISTTEXT   	= 0x00000001;
		/// MIXER_SETCONTROLDETAILSF_LISTTEXT   	= 0x00000001;
		/// </summary>
		ListText = 1,
		/// <summary>
		/// MIXER_GETCONTROLDETAILSF_QUERYMASK  	= 0x0000000F;
		/// MIXER_SETCONTROLDETAILSF_QUERYMASK  	= 0x0000000F;
		/// MIXER_GETLINECONTROLSF_QUERYMASK    	= 0x0000000F;
		/// </summary>
		QueryMask = 0xF,
		/// <summary>
		/// MIXER_GETLINECONTROLSF_ALL          	= 0x00000000;
		/// </summary>
		All = 0,
		/// <summary>
		/// MIXER_GETLINECONTROLSF_ONEBYID      	= 0x00000001;
		/// </summary>
		OneById = ListText,
		/// <summary>
		/// MIXER_GETLINECONTROLSF_ONEBYTYPE    	= 0x00000002;
		/// </summary>
		OneByType = 2,
		/// <summary>
		/// MIXER_GETLINEINFOF_DESTINATION      	= 0x00000000;
		/// </summary>
		GetLineInfoOfDestination = 0,
		/// <summary>
		/// MIXER_GETLINEINFOF_SOURCE           	= 0x00000001;
		/// </summary>
		GetLineInfoOfSource = ListText,
		/// <summary>
		/// MIXER_GETLINEINFOF_LINEID           	= 0x00000002;
		/// </summary>
		GetLineInfoOfLineId = OneByType,
		/// <summary>
		/// MIXER_GETLINEINFOF_COMPONENTTYPE    	= 0x00000003;
		/// </summary>
		GetLineInfoOfComponentType = 3,
		/// <summary>
		/// MIXER_GETLINEINFOF_TARGETTYPE       	= 0x00000004;
		/// </summary>
		GetLineInfoOfTargetType = 4,
		/// <summary>
		/// MIXER_GETLINEINFOF_QUERYMASK        	= 0x0000000F;
		/// </summary>
		GetLineInfoOfQueryMask = QueryMask
	}
	internal class MixerInterop
	{
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public struct MIXERCONTROLDETAILS
		{
			public int cbStruct;

			public int dwControlID;

			public int cChannels;

			public IntPtr hwndOwner;

			public int cbDetails;

			public IntPtr paDetails;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct MIXERCAPS
		{
			public ushort wMid;

			public ushort wPid;

			public uint vDriverVersion;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string szPname;

			public uint fdwSupport;

			public uint cDestinations;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct MIXERLINECONTROLS
		{
			public int cbStruct;

			public int dwLineID;

			public int dwControlID;

			public int cControls;

			public int cbmxctrl;

			public IntPtr pamxctrl;
		}

		/// <summary>
		/// Mixer Line Flags
		/// </summary>
		[Flags]
		public enum MIXERLINE_LINEF
		{
			/// <summary>
			/// Audio line is active. An active line indicates that a signal is probably passing 
			/// through the line.
			/// </summary>
			MIXERLINE_LINEF_ACTIVE = 1,
			/// <summary>
			/// Audio line is disconnected. A disconnected line's associated controls can still be 
			/// modified, but the changes have no effect until the line is connected.
			/// </summary>
			MIXERLINE_LINEF_DISCONNECTED = 0x8000,
			/// <summary>
			/// Audio line is an audio source line associated with a single audio destination line. 
			/// If this flag is not set, this line is an audio destination line associated with zero 
			/// or more audio source lines.
			/// </summary>
			MIXERLINE_LINEF_SOURCE = int.MinValue
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct MIXERLINE
		{
			public int cbStruct;

			public int dwDestination;

			public int dwSource;

			public int dwLineID;

			public MIXERLINE_LINEF fdwLine;

			public IntPtr dwUser;

			public MixerLineComponentType dwComponentType;

			public int cChannels;

			public int cConnections;

			public int cControls;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
			public string szShortName;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			public string szName;

			public uint dwType;

			public uint dwDeviceID;

			public ushort wMid;

			public ushort wPid;

			public uint vDriverVersion;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string szPname;
		}

		/// <summary>
		/// BOUNDS structure
		/// </summary>
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct Bounds
		{
			/// <summary>
			/// dwMinimum / lMinimum / reserved 0
			/// </summary>
			public int minimum;

			/// <summary>
			/// dwMaximum / lMaximum / reserved 1
			/// </summary>
			public int maximum;

			/// <summary>
			/// reserved 2
			/// </summary>
			public int reserved2;

			/// <summary>
			/// reserved 3
			/// </summary>
			public int reserved3;

			/// <summary>
			/// reserved 4
			/// </summary>
			public int reserved4;

			/// <summary>
			/// reserved 5
			/// </summary>
			public int reserved5;
		}

		/// <summary>
		/// METRICS structure
		/// </summary>
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct Metrics
		{
			/// <summary>
			/// cSteps / reserved[0]
			/// </summary>
			public int step;

			/// <summary>
			/// cbCustomData / reserved[1], number of bytes for control details
			/// </summary>
			public int customData;

			/// <summary>
			/// reserved 2
			/// </summary>
			public int reserved2;

			/// <summary>
			/// reserved 3
			/// </summary>
			public int reserved3;

			/// <summary>
			/// reserved 4
			/// </summary>
			public int reserved4;

			/// <summary>
			/// reserved 5
			/// </summary>
			public int reserved5;
		}

		/// <summary>
		/// MIXERCONTROL struct
		/// http://msdn.microsoft.com/en-us/library/dd757293%28VS.85%29.aspx
		/// </summary>
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct MIXERCONTROL
		{
			public uint cbStruct;

			public int dwControlID;

			public MixerControlType dwControlType;

			public uint fdwControl;

			public uint cMultipleItems;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
			public string szShortName;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			public string szName;

			public Bounds Bounds;

			public Metrics Metrics;
		}

		public struct MIXERCONTROLDETAILS_BOOLEAN
		{
			public int fValue;
		}

		public struct MIXERCONTROLDETAILS_SIGNED
		{
			public int lValue;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct MIXERCONTROLDETAILS_LISTTEXT
		{
			public uint dwParam1;

			public uint dwParam2;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			public string szName;
		}

		public struct MIXERCONTROLDETAILS_UNSIGNED
		{
			public uint dwValue;
		}

		public const uint MIXERCONTROL_CONTROLF_UNIFORM = 1u;

		public const uint MIXERCONTROL_CONTROLF_MULTIPLE = 2u;

		public const uint MIXERCONTROL_CONTROLF_DISABLED = 2147483648u;

		public const int MAXPNAMELEN = 32;

		public const int MIXER_SHORT_NAME_CHARS = 16;

		public const int MIXER_LONG_NAME_CHARS = 64;

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern int mixerGetNumDevs();

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerOpen(out IntPtr hMixer, int uMxId, IntPtr dwCallback, IntPtr dwInstance, MixerFlags dwOpenFlags);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerClose(IntPtr hMixer);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerGetControlDetails(IntPtr hMixer, ref MIXERCONTROLDETAILS mixerControlDetails, MixerFlags dwDetailsFlags);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerGetDevCaps(IntPtr nMixerID, ref MIXERCAPS mixerCaps, int mixerCapsSize);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerGetID(IntPtr hMixer, out int mixerID, MixerFlags dwMixerIDFlags);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerGetLineControls(IntPtr hMixer, ref MIXERLINECONTROLS mixerLineControls, MixerFlags dwControlFlags);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerGetLineInfo(IntPtr hMixer, ref MIXERLINE mixerLine, MixerFlags dwInfoFlags);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerMessage(IntPtr hMixer, uint nMessage, IntPtr dwParam1, IntPtr dwParam2);

		[DllImport("winmm.dll", CharSet = CharSet.Ansi)]
		public static extern MmResult mixerSetControlDetails(IntPtr hMixer, ref MIXERCONTROLDETAILS mixerControlDetails, MixerFlags dwDetailsFlags);
	}
	/// <summary>
	/// Represents a mixer line (source or destination)
	/// </summary>
	public class MixerLine
	{
		private MixerInterop.MIXERLINE mixerLine;

		private IntPtr mixerHandle;

		private MixerFlags mixerHandleType;

		/// <summary>
		/// Mixer Line Name
		/// </summary>
		public string Name => mixerLine.szName;

		/// <summary>
		/// Mixer Line short name
		/// </summary>
		public string ShortName => mixerLine.szShortName;

		/// <summary>
		/// The line ID
		/// </summary>
		public int LineId => mixerLine.dwLineID;

		/// <summary>
		/// Component Type
		/// </summary>
		public MixerLineComponentType ComponentType => mixerLine.dwComponentType;

		/// <summary>
		/// Mixer destination type description
		/// </summary>
		public string TypeDescription => mixerLine.dwComponentType switch
		{
			MixerLineComponentType.DestinationUndefined => "Undefined Destination", 
			MixerLineComponentType.DestinationDigital => "Digital Destination", 
			MixerLineComponentType.DestinationLine => "Line Level Destination", 
			MixerLineComponentType.DestinationMonitor => "Monitor Destination", 
			MixerLineComponentType.DestinationSpeakers => "Speakers Destination", 
			MixerLineComponentType.DestinationHeadphones => "Headphones Destination", 
			MixerLineComponentType.DestinationTelephone => "Telephone Destination", 
			MixerLineComponentType.DestinationWaveIn => "Wave Input Destination", 
			MixerLineComponentType.DestinationVoiceIn => "Voice Recognition Destination", 
			MixerLineComponentType.SourceUndefined => "Undefined Source", 
			MixerLineComponentType.SourceDigital => "Digital Source", 
			MixerLineComponentType.SourceLine => "Line Level Source", 
			MixerLineComponentType.SourceMicrophone => "Microphone Source", 
			MixerLineComponentType.SourceSynthesizer => "Synthesizer Source", 
			MixerLineComponentType.SourceCompactDisc => "Compact Disk Source", 
			MixerLineComponentType.SourceTelephone => "Telephone Source", 
			MixerLineComponentType.SourcePcSpeaker => "PC Speaker Source", 
			MixerLineComponentType.SourceWaveOut => "Wave Out Source", 
			MixerLineComponentType.SourceAuxiliary => "Auxiliary Source", 
			MixerLineComponentType.SourceAnalog => "Analog Source", 
			_ => "Invalid Component Type", 
		};

		/// <summary>
		/// Number of channels
		/// </summary>
		public int Channels => mixerLine.cChannels;

		/// <summary>
		/// Number of sources
		/// </summary>
		public int SourceCount => mixerLine.cConnections;

		/// <summary>
		/// Number of controls
		/// </summary>
		public int ControlsCount => mixerLine.cControls;

		/// <summary>
		/// Is this destination active
		/// </summary>
		public bool IsActive => (mixerLine.fdwLine & MixerInterop.MIXERLINE_LINEF.MIXERLINE_LINEF_ACTIVE) != 0;

		/// <summary>
		/// Is this destination disconnected
		/// </summary>
		public bool IsDisconnected => (mixerLine.fdwLine & MixerInterop.MIXERLINE_LINEF.MIXERLINE_LINEF_DISCONNECTED) != 0;

		/// <summary>
		/// Is this destination a source
		/// </summary>
		public bool IsSource => (mixerLine.fdwLine & MixerInterop.MIXERLINE_LINEF.MIXERLINE_LINEF_SOURCE) != 0;

		/// <summary>
		/// Enumerator for the controls on this Mixer Limne
		/// </summary>
		public IEnumerable<MixerControl> Controls => MixerControl.GetMixerControls(mixerHandle, this, mixerHandleType);

		/// <summary>
		/// Enumerator for the sources on this Mixer Line
		/// </summary>
		public IEnumerable<MixerLine> Sources
		{
			get
			{
				for (int source = 0; source < SourceCount; source++)
				{
					yield return GetSource(source);
				}
			}
		}

		/// <summary>
		/// The name of the target output device
		/// </summary>
		public string TargetName => mixerLine.szPname;

		/// <summary>
		/// Creates a new mixer destination
		/// </summary>
		/// <param name="mixerHandle">Mixer Handle</param>
		/// <param name="destinationIndex">Destination Index</param>
		/// <param name="mixerHandleType">Mixer Handle Type</param>
		public MixerLine(IntPtr mixerHandle, int destinationIndex, MixerFlags mixerHandleType)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			this.mixerHandle = mixerHandle;
			this.mixerHandleType = mixerHandleType;
			mixerLine = default;
			mixerLine.cbStruct = Marshal.SizeOf(mixerLine);
			mixerLine.dwDestination = destinationIndex;
			MmException.Try(MixerInterop.mixerGetLineInfo(mixerHandle, ref mixerLine, mixerHandleType | MixerFlags.Mixer), "mixerGetLineInfo");
		}

		/// <summary>
		/// Creates a new Mixer Source For a Specified Source
		/// </summary>
		/// <param name="mixerHandle">Mixer Handle</param>
		/// <param name="destinationIndex">Destination Index</param>
		/// <param name="sourceIndex">Source Index</param>
		/// <param name="mixerHandleType">Flag indicating the meaning of mixerHandle</param>
		public MixerLine(IntPtr mixerHandle, int destinationIndex, int sourceIndex, MixerFlags mixerHandleType)
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			this.mixerHandle = mixerHandle;
			this.mixerHandleType = mixerHandleType;
			mixerLine = default;
			mixerLine.cbStruct = Marshal.SizeOf(mixerLine);
			mixerLine.dwDestination = destinationIndex;
			mixerLine.dwSource = sourceIndex;
			MmException.Try(MixerInterop.mixerGetLineInfo(mixerHandle, ref mixerLine, mixerHandleType | MixerFlags.ListText), "mixerGetLineInfo");
		}

		/// <summary>
		/// Creates a new Mixer Source
		/// </summary>
		/// <param name="waveInDevice">Wave In Device</param>
		public static int GetMixerIdForWaveIn(int waveInDevice)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			int mixerID = -1;
			MmException.Try(MixerInterop.mixerGetID((IntPtr)waveInDevice, out mixerID, MixerFlags.WaveIn), "mixerGetID");
			return mixerID;
		}

		/// <summary>
		/// Gets the specified source
		/// </summary>
		public MixerLine GetSource(int sourceIndex)
		{
			if (sourceIndex < 0 || sourceIndex >= SourceCount)
			{
				throw new ArgumentOutOfRangeException("sourceIndex");
			}
			return new MixerLine(mixerHandle, mixerLine.dwDestination, sourceIndex, mixerHandleType);
		}

		/// <summary>
		/// Describes this Mixer Line (for diagnostic purposes)
		/// </summary>
		public override string ToString()
		{
			return $"{Name} {TypeDescription} ({ControlsCount} controls, ID={mixerLine.dwLineID})";
		}
	}
	/// <summary>
	/// Mixer Line Component type enumeration
	/// </summary>
	public enum MixerLineComponentType
	{
		/// <summary>
		/// Audio line is a destination that cannot be defined by one of the standard component types. A mixer device is required to use this component type for line component types that have not been defined by Microsoft Corporation.
		/// MIXERLINE_COMPONENTTYPE_DST_UNDEFINED
		/// </summary>
		DestinationUndefined = 0,
		/// <summary>
		/// Audio line is a digital destination (for example, digital input to a DAT or CD audio device).
		/// MIXERLINE_COMPONENTTYPE_DST_DIGITAL 
		/// </summary>
		DestinationDigital = 1,
		/// <summary>
		/// Audio line is a line level destination (for example, line level input from a CD audio device) that will be the final recording source for the analog-to-digital converter (ADC). Because most audio cards for personal computers provide some sort of gain for the recording audio source line, the mixer device will use the MIXERLINE_COMPONENTTYPE_DST_WAVEIN type.
		/// MIXERLINE_COMPONENTTYPE_DST_LINE
		/// </summary>
		DestinationLine = 2,
		/// <summary>
		/// Audio line is a destination used for a monitor.
		/// MIXERLINE_COMPONENTTYPE_DST_MONITOR
		/// </summary>
		DestinationMonitor = 3,
		/// <summary>
		/// Audio line is an adjustable (gain and/or attenuation) destination intended to drive speakers. This is the typical component type for the audio output of audio cards for personal computers.
		/// MIXERLINE_COMPONENTTYPE_DST_SPEAKERS
		/// </summary>
		DestinationSpeakers = 4,
		/// <summary>
		/// Audio line is an adjustable (gain and/or attenuation) destination intended to drive headphones. Most audio cards use the same audio destination line for speakers and headphones, in which case the mixer device simply uses the MIXERLINE_COMPONENTTYPE_DST_SPEAKERS type.
		/// MIXERLINE_COMPONENTTYPE_DST_HEADPHONES
		/// </summary>
		DestinationHeadphones = 5,
		/// <summary>
		/// Audio line is a destination that will be routed to a telephone line.
		/// MIXERLINE_COMPONENTTYPE_DST_TELEPHONE
		/// </summary>
		DestinationTelephone = 6,
		/// <summary>
		/// Audio line is a destination that will be the final recording source for the waveform-audio input (ADC). This line typically provides some sort of gain or attenuation. This is the typical component type for the recording line of most audio cards for personal computers.
		/// MIXERLINE_COMPONENTTYPE_DST_WAVEIN
		/// </summary>
		DestinationWaveIn = 7,
		/// <summary>
		/// Audio line is a destination that will be the final recording source for voice input. This component type is exactly like MIXERLINE_COMPONENTTYPE_DST_WAVEIN but is intended specifically for settings used during voice recording/recognition. Support for this line is optional for a mixer device. Many mixer devices provide only MIXERLINE_COMPONENTTYPE_DST_WAVEIN.
		/// MIXERLINE_COMPONENTTYPE_DST_VOICEIN
		/// </summary>
		DestinationVoiceIn = 8,
		/// <summary>
		/// Audio line is a source that cannot be defined by one of the standard component types. A mixer device is required to use this component type for line component types that have not been defined by Microsoft Corporation.
		/// MIXERLINE_COMPONENTTYPE_SRC_UNDEFINED
		/// </summary>
		SourceUndefined = 4096,
		/// <summary>
		/// Audio line is a digital source (for example, digital output from a DAT or audio CD).
		/// MIXERLINE_COMPONENTTYPE_SRC_DIGITAL
		/// </summary>
		SourceDigital = 4097,
		/// <summary>
		/// Audio line is a line-level source (for example, line-level input from an external stereo) that can be used as an optional recording source. Because most audio cards for personal computers provide some sort of gain for the recording source line, the mixer device will use the MIXERLINE_COMPONENTTYPE_SRC_AUXILIARY type.
		/// MIXERLINE_COMPONENTTYPE_SRC_LINE
		/// </summary>
		SourceLine = 4098,
		/// <summary>
		/// Audio line is a microphone recording source. Most audio cards for personal computers provide at least two types of recording sources: an auxiliary audio line and microphone input. A microphone audio line typically provides some sort of gain. Audio cards that use a single input for use with a microphone or auxiliary audio line should use the MIXERLINE_COMPONENTTYPE_SRC_MICROPHONE component type.
		/// MIXERLINE_COMPONENTTYPE_SRC_MICROPHONE
		/// </summary>
		SourceMicrophone = 4099,
		/// <summary>
		/// Audio line is a source originating from the output of an internal synthesizer. Most audio cards for personal computers provide some sort of MIDI synthesizer (for example, an Adlib®-compatible or OPL/3 FM synthesizer).
		/// MIXERLINE_COMPONENTTYPE_SRC_SYNTHESIZER
		/// </summary>
		SourceSynthesizer = 4100,
		/// <summary>
		/// Audio line is a source originating from the output of an internal audio CD. This component type is provided for audio cards that provide an audio source line intended to be connected to an audio CD (or CD-ROM playing an audio CD).
		/// MIXERLINE_COMPONENTTYPE_SRC_COMPACTDISC
		/// </summary>
		SourceCompactDisc = 4101,
		/// <summary>
		/// Audio line is a source originating from an incoming telephone line.
		/// MIXERLINE_COMPONENTTYPE_SRC_TELEPHONE
		/// </summary>
		SourceTelephone = 4102,
		/// <summary>
		/// Audio line is a source originating from personal computer speaker. Several audio cards for personal computers provide the ability to mix what would typically be played on the internal speaker with the output of an audio card. Some audio cards support the ability to use this output as a recording source.
		/// MIXERLINE_COMPONENTTYPE_SRC_PCSPEAKER
		/// </summary>
		SourcePcSpeaker = 4103,
		/// <summary>
		/// Audio line is a source originating from the waveform-audio output digital-to-analog converter (DAC). Most audio cards for personal computers provide this component type as a source to the MIXERLINE_COMPONENTTYPE_DST_SPEAKERS destination. Some cards also allow this source to be routed to the MIXERLINE_COMPONENTTYPE_DST_WAVEIN destination.
		/// MIXERLINE_COMPONENTTYPE_SRC_WAVEOUT
		/// </summary>
		SourceWaveOut = 4104,
		/// <summary>
		/// Audio line is a source originating from the auxiliary audio line. This line type is intended as a source with gain or attenuation that can be routed to the MIXERLINE_COMPONENTTYPE_DST_SPEAKERS destination and/or recorded from the MIXERLINE_COMPONENTTYPE_DST_WAVEIN destination.
		/// MIXERLINE_COMPONENTTYPE_SRC_AUXILIARY
		/// </summary>
		SourceAuxiliary = 4105,
		/// <summary>
		/// Audio line is an analog source (for example, analog output from a video-cassette tape).
		/// MIXERLINE_COMPONENTTYPE_SRC_ANALOG
		/// </summary>
		SourceAnalog = 4106
	}
	/// <summary>
	/// Represents a signed mixer control
	/// </summary>
	public class SignedMixerControl : MixerControl
	{
		private MixerInterop.MIXERCONTROLDETAILS_SIGNED signedDetails;

		/// <summary>
		/// The value of the control
		/// </summary>
		public int Value
		{
			get
			{
				GetControlDetails();
				return signedDetails.lValue;
			}
			set
			{
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				signedDetails.lValue = value;
				mixerControlDetails.paDetails = Marshal.AllocHGlobal(Marshal.SizeOf(signedDetails));
				Marshal.StructureToPtr(signedDetails, mixerControlDetails.paDetails, fDeleteOld: false);
				MmException.Try(MixerInterop.mixerSetControlDetails(mixerHandle, ref mixerControlDetails, MixerFlags.Mixer | mixerHandleType), "mixerSetControlDetails");
				Marshal.FreeHGlobal(mixerControlDetails.paDetails);
			}
		}

		/// <summary>
		/// Minimum value for this control
		/// </summary>
		public int MinValue => mixerControl.Bounds.minimum;

		/// <summary>
		/// Maximum value for this control
		/// </summary>
		public int MaxValue => mixerControl.Bounds.maximum;

		/// <summary>
		/// Value of the control represented as a percentage
		/// </summary>
		public double Percent
		{
			get
			{
				return 100.0 * (double)(Value - MinValue) / (double)(MaxValue - MinValue);
			}
			set
			{
				Value = (int)((double)MinValue + value / 100.0 * (double)(MaxValue - MinValue));
			}
		}

		internal SignedMixerControl(MixerInterop.MIXERCONTROL mixerControl, IntPtr mixerHandle, MixerFlags mixerHandleType, int nChannels)
		{
			base.mixerControl = mixerControl;
			base.mixerHandle = mixerHandle;
			base.mixerHandleType = mixerHandleType;
			base.nChannels = nChannels;
			mixerControlDetails = default;
			GetControlDetails();
		}

		/// <summary>
		/// Gets details for this contrl
		/// </summary>
		protected override void GetDetails(IntPtr pDetails)
		{
			signedDetails = Marshal.PtrToStructure<MixerInterop.MIXERCONTROLDETAILS_SIGNED>(mixerControlDetails.paDetails);
		}

		/// <summary>
		/// String Representation for debugging purposes
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return $"{base.ToString()} {Percent}%";
		}
	}
	/// <summary>
	/// Represents an unsigned mixer control
	/// </summary>
	public class UnsignedMixerControl : MixerControl
	{
		private MixerInterop.MIXERCONTROLDETAILS_UNSIGNED[] unsignedDetails;

		/// <summary>
		/// The control value
		/// </summary>
		public uint Value
		{
			get
			{
				GetControlDetails();
				return unsignedDetails[0].dwValue;
			}
			set
			{
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				int num = Marshal.SizeOf(unsignedDetails[0]);
				mixerControlDetails.paDetails = Marshal.AllocHGlobal(num * nChannels);
				for (int i = 0; i < nChannels; i++)
				{
					unsignedDetails[i].dwValue = value;
					long num2 = mixerControlDetails.paDetails.ToInt64() + num * i;
					Marshal.StructureToPtr(unsignedDetails[i], (IntPtr)num2, fDeleteOld: false);
				}
				MmException.Try(MixerInterop.mixerSetControlDetails(mixerHandle, ref mixerControlDetails, MixerFlags.Mixer | mixerHandleType), "mixerSetControlDetails");
				Marshal.FreeHGlobal(mixerControlDetails.paDetails);
			}
		}

		/// <summary>
		/// The control's minimum value
		/// </summary>
		public uint MinValue => (uint)mixerControl.Bounds.minimum;

		/// <summary>
		/// The control's maximum value
		/// </summary>
		public uint MaxValue => (uint)mixerControl.Bounds.maximum;

		/// <summary>
		/// Value of the control represented as a percentage
		/// </summary>
		public double Percent
		{
			get
			{
				return 100.0 * (double)(Value - MinValue) / (double)(MaxValue - MinValue);
			}
			set
			{
				Value = (uint)((double)MinValue + value / 100.0 * (double)(MaxValue - MinValue));
			}
		}

		internal UnsignedMixerControl(MixerInterop.MIXERCONTROL mixerControl, IntPtr mixerHandle, MixerFlags mixerHandleType, int nChannels)
		{
			base.mixerControl = mixerControl;
			base.mixerHandle = mixerHandle;
			base.mixerHandleType = mixerHandleType;
			base.nChannels = nChannels;
			mixerControlDetails = default;
			GetControlDetails();
		}

		/// <summary>
		/// Gets the details for this control
		/// </summary>
		protected override void GetDetails(IntPtr pDetails)
		{
			unsignedDetails = new MixerInterop.MIXERCONTROLDETAILS_UNSIGNED[nChannels];
			for (int i = 0; i < nChannels; i++)
			{
				unsignedDetails[i] = Marshal.PtrToStructure<MixerInterop.MIXERCONTROLDETAILS_UNSIGNED>(mixerControlDetails.paDetails);
			}
		}

		/// <summary>
		/// String Representation for debugging purposes
		/// </summary>
		public override string ToString()
		{
			return $"{base.ToString()} {Percent}%";
		}
	}
}
namespace NAudio.Wave
{
	internal enum AcmMetrics
	{
		/// <summary>ACM_METRIC_COUNT_DRIVERS</summary>
		CountDrivers = 1,
		/// <summary>ACM_METRIC_COUNT_CODECS</summary>
		CountCodecs = 2,
		/// <summary>ACM_METRIC_COUNT_CONVERTERS</summary>
		CountConverters = 3,
		/// <summary>ACM_METRIC_COUNT_FILTERS</summary>
		CountFilters = 4,
		/// <summary>ACM_METRIC_COUNT_DISABLED</summary>
		CountDisabled = 5,
		/// <summary>ACM_METRIC_COUNT_HARDWARE</summary>
		CountHardware = 6,
		/// <summary>ACM_METRIC_COUNT_LOCAL_DRIVERS</summary>
		CountLocalDrivers = 20,
		/// <summary>ACM_METRIC_COUNT_LOCAL_CODECS</summary>
		CountLocalCodecs = 21,
		/// <summary>ACM_METRIC_COUNT_LOCAL_CONVERTERS</summary>
		CountLocalConverters = 22,
		/// <summary>ACM_METRIC_COUNT_LOCAL_FILTERS</summary>
		CountLocalFilters = 23,
		/// <summary>ACM_METRIC_COUNT_LOCAL_DISABLED</summary>
		CountLocalDisabled = 24,
		/// <summary>ACM_METRIC_HARDWARE_WAVE_INPUT</summary>
		HardwareWaveInput = 30,
		/// <summary>ACM_METRIC_HARDWARE_WAVE_OUTPUT</summary>
		HardwareWaveOutput = 31,
		/// <summary>ACM_METRIC_MAX_SIZE_FORMAT</summary>
		MaxSizeFormat = 50,
		/// <summary>ACM_METRIC_MAX_SIZE_FILTER</summary>
		MaxSizeFilter = 51,
		/// <summary>ACM_METRIC_DRIVER_SUPPORT</summary>
		DriverSupport = 100,
		/// <summary>ACM_METRIC_DRIVER_PRIORITY</summary>
		DriverPriority = 101
	}
	[Flags]
	internal enum AcmStreamConvertFlags
	{
		/// <summary>
		/// ACM_STREAMCONVERTF_BLOCKALIGN
		/// </summary>
		BlockAlign = 4,
		/// <summary>
		/// ACM_STREAMCONVERTF_START
		/// </summary>
		Start = 0x10,
		/// <summary>
		/// ACM_STREAMCONVERTF_END
		/// </summary>
		End = 0x20
	}
	/// <summary>
	/// MmTime
	/// http://msdn.microsoft.com/en-us/library/dd757347(v=VS.85).aspx
	/// </summary>
	[StructLayout(LayoutKind.Explicit)]
	public struct MmTime
	{
		public const int TIME_MS = 1;

		public const int TIME_SAMPLES = 2;

		public const int TIME_BYTES = 4;

		[FieldOffset(0)]
		public uint wType;

		[FieldOffset(4)]
		public uint ms;

		[FieldOffset(4)]
		public uint sample;

		[FieldOffset(4)]
		public uint cb;

		[FieldOffset(4)]
		public uint ticks;

		[FieldOffset(4)]
		public byte smpteHour;

		[FieldOffset(5)]
		public byte smpteMin;

		[FieldOffset(6)]
		public byte smpteSec;

		[FieldOffset(7)]
		public byte smpteFrame;

		[FieldOffset(8)]
		public byte smpteFps;

		[FieldOffset(9)]
		public byte smpteDummy;

		[FieldOffset(10)]
		public byte smptePad0;

		[FieldOffset(11)]
		public byte smptePad1;

		[FieldOffset(4)]
		public uint midiSongPtrPos;
	}
	/// <summary>
	/// Wave Callback Strategy
	/// </summary>
	public enum WaveCallbackStrategy
	{
		/// <summary>
		/// Use a function
		/// </summary>
		FunctionCallback,
		/// <summary>
		/// Create a new window (should only be done if on GUI thread)
		/// </summary>
		NewWindow,
		/// <summary>
		/// Use an existing window handle
		/// </summary>
		ExistingWindow,
		/// <summary>
		/// Use an event handle
		/// </summary>
		Event
	}
	/// <summary>
	/// WaveHeader interop structure (WAVEHDR)
	/// http://msdn.microsoft.com/en-us/library/dd743837%28VS.85%29.aspx
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	public sealed class WaveHeader
	{
		/// <summary>pointer to locked data buffer (lpData)</summary>
		public IntPtr dataBuffer;

		/// <summary>length of data buffer (dwBufferLength)</summary>
		public int bufferLength;

		/// <summary>used for input only (dwBytesRecorded)</summary>
		public int bytesRecorded;

		/// <summary>for client's use (dwUser)</summary>
		public IntPtr userData;

		/// <summary>assorted flags (dwFlags)</summary>
		public WaveHeaderFlags flags;

		/// <summary>loop control counter (dwLoops)</summary>
		public int loops;

		/// <summary>PWaveHdr, reserved for driver (lpNext)</summary>
		public IntPtr next;

		/// <summary>reserved for driver</summary>
		public IntPtr reserved;
	}
	/// <summary>
	/// Wave Header Flags enumeration
	/// </summary>
	[Flags]
	public enum WaveHeaderFlags
	{
		/// <summary>
		/// WHDR_BEGINLOOP
		/// This buffer is the first buffer in a loop.  This flag is used only with output buffers.
		/// </summary>
		BeginLoop = 4,
		/// <summary>
		/// WHDR_DONE
		/// Set by the device driver to indicate that it is finished with the buffer and is returning it to the application.
		/// </summary>
		Done = 1,
		/// <summary>
		/// WHDR_ENDLOOP
		/// This buffer is the last buffer in a loop.  This flag is used only with output buffers.
		/// </summary>
		EndLoop = 8,
		/// <summary>
		/// WHDR_INQUEUE
		/// Set by Windows to indicate that the buffer is queued for playback.
		/// </summary>
		InQueue = 0x10,
		/// <summary>
		/// WHDR_PREPARED
		/// Set by Windows to indicate that the buffer has been prepared with the waveInPrepareHeader or waveOutPrepareHeader function.
		/// </summary>
		Prepared = 2
	}
	/// <summary>
	/// WaveInCapabilities structure (based on WAVEINCAPS2 from mmsystem.h)
	/// http://msdn.microsoft.com/en-us/library/ms713726(VS.85).aspx
	/// </summary>
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	public struct WaveInCapabilities
	{
		/// <summary>
		/// wMid
		/// </summary>
		private short manufacturerId;

		/// <summary>
		/// wPid
		/// </summary>
		private short productId;

		/// <summary>
		/// vDriverVersion
		/// </summary>
		private int driverVersion;

		/// <summary>
		/// Product Name (szPname)
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		private string productName;

		/// <summary>
		/// Supported formats (bit flags) dwFormats 
		/// </summary>
		private SupportedWaveFormat supportedFormats;

		/// <summary>
		/// Supported channels (1 for mono 2 for stereo) (wChannels)
		/// Seems to be set to -1 on a lot of devices
		/// </summary>
		private short channels;

		/// <summary>
		/// wReserved1
		/// </summary>
		private short reserved;

		private Guid manufacturerGuid;

		private Guid productGuid;

		private Guid nameGuid;

		private const int MaxProductNameLength = 32;

		/// <summary>
		/// Number of channels supported
		/// </summary>
		public int Channels => channels;

		/// <summary>
		/// The product name
		/// </summary>
		public string ProductName => productName;

		/// <summary>
		/// The device name Guid (if provided)
		/// </summary>
		public Guid NameGuid => nameGuid;

		/// <summary>
		/// The product name Guid (if provided)
		/// </summary>
		public Guid ProductGuid => productGuid;

		/// <summary>
		/// The manufacturer guid (if provided)
		/// </summary>
		public Guid ManufacturerGuid => manufacturerGuid;

		/// <summary>
		/// Checks to see if a given SupportedWaveFormat is supported
		/// </summary>
		/// <param name="waveFormat">The SupportedWaveFormat</param>
		/// <returns>true if supported</returns>
		public bool SupportsWaveFormat(SupportedWaveFormat waveFormat)
		{
			return (supportedFormats & waveFormat) == waveFormat;
		}
	}
	public static class WaveCapabilitiesHelpers
	{
		public static readonly Guid MicrosoftDefaultManufacturerId = new Guid("d5a47fa8-6d98-11d1-a21a-00a0c9223196");

		public static readonly Guid DefaultWaveOutGuid = new Guid("E36DC310-6D9A-11D1-A21A-00A0C9223196");

		public static readonly Guid DefaultWaveInGuid = new Guid("E36DC311-6D9A-11D1-A21A-00A0C9223196");

		/// <summary>
		/// The device name from the registry if supported
		/// </summary>
		public static string GetNameFromGuid(Guid guid)
		{
			string result = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Control\\MediaCategories"))
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(guid.ToString("B"));
				if (registryKey2 != null)
				{
					result = registryKey2.GetValue("Name") as string;
				}
			}
			return result;
		}
	}
	/// <summary>
	/// MME Wave function interop
	/// </summary>
	public class WaveInterop
	{
		[Flags]
		public enum WaveInOutOpenFlags
		{
			/// <summary>
			/// CALLBACK_NULL
			/// No callback
			/// </summary>
			CallbackNull = 0,
			/// <summary>
			/// CALLBACK_FUNCTION
			/// dwCallback is a FARPROC 
			/// </summary>
			CallbackFunction = 0x30000,
			/// <summary>
			/// CALLBACK_EVENT
			/// dwCallback is an EVENT handle 
			/// </summary>
			CallbackEvent = 0x50000,
			/// <summary>
			/// CALLBACK_WINDOW
			/// dwCallback is a HWND 
			/// </summary>
			CallbackWindow = 0x10000,
			/// <summary>
			/// CALLBACK_THREAD
			/// callback is a thread ID 
			/// </summary>
			CallbackThread = 0x20000
		}

		public enum WaveMessage
		{
			/// <summary>
			/// WIM_OPEN
			/// </summary>
			WaveInOpen = 958,
			/// <summary>
			/// WIM_CLOSE
			/// </summary>
			WaveInClose = 959,
			/// <summary>
			/// WIM_DATA
			/// </summary>
			WaveInData = 960,
			/// <summary>
			/// WOM_CLOSE
			/// </summary>
			WaveOutClose = 956,
			/// <summary>
			/// WOM_DONE
			/// </summary>
			WaveOutDone = 957,
			/// <summary>
			/// WOM_OPEN
			/// </summary>
			WaveOutOpen = 955
		}

		public delegate void WaveCallback(IntPtr hWaveOut, WaveMessage message, IntPtr dwInstance, WaveHeader wavhdr, IntPtr dwReserved);

		[DllImport("winmm.dll")]
		public static extern int mmioStringToFOURCC([MarshalAs(UnmanagedType.LPStr)] string s, int flags);

		[DllImport("winmm.dll")]
		public static extern int waveOutGetNumDevs();

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutPrepareHeader(IntPtr hWaveOut, WaveHeader lpWaveOutHdr, int uSize);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutUnprepareHeader(IntPtr hWaveOut, WaveHeader lpWaveOutHdr, int uSize);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutWrite(IntPtr hWaveOut, WaveHeader lpWaveOutHdr, int uSize);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutOpen(out IntPtr hWaveOut, IntPtr uDeviceID, WaveFormat lpFormat, WaveCallback dwCallback, IntPtr dwInstance, WaveInOutOpenFlags dwFlags);

		[DllImport("winmm.dll", EntryPoint = "waveOutOpen")]
		public static extern MmResult waveOutOpenWindow(out IntPtr hWaveOut, IntPtr uDeviceID, WaveFormat lpFormat, IntPtr callbackWindowHandle, IntPtr dwInstance, WaveInOutOpenFlags dwFlags);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutReset(IntPtr hWaveOut);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutClose(IntPtr hWaveOut);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutPause(IntPtr hWaveOut);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutRestart(IntPtr hWaveOut);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutGetPosition(IntPtr hWaveOut, ref MmTime mmTime, int uSize);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutSetVolume(IntPtr hWaveOut, int dwVolume);

		[DllImport("winmm.dll")]
		public static extern MmResult waveOutGetVolume(IntPtr hWaveOut, out int dwVolume);

		[DllImport("winmm.dll", CharSet = CharSet.Auto)]
		public static extern MmResult waveOutGetDevCaps(IntPtr deviceID, out WaveOutCapabilities waveOutCaps, int waveOutCapsSize);

		[DllImport("winmm.dll")]
		public static extern int waveInGetNumDevs();

		[DllImport("winmm.dll", CharSet = CharSet.Auto)]
		public static extern MmResult waveInGetDevCaps(IntPtr deviceID, out WaveInCapabilities waveInCaps, int waveInCapsSize);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInAddBuffer(IntPtr hWaveIn, WaveHeader pwh, int cbwh);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInClose(IntPtr hWaveIn);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInOpen(out IntPtr hWaveIn, IntPtr uDeviceID, WaveFormat lpFormat, WaveCallback dwCallback, IntPtr dwInstance, WaveInOutOpenFlags dwFlags);

		[DllImport("winmm.dll", EntryPoint = "waveInOpen")]
		public static extern MmResult waveInOpenWindow(out IntPtr hWaveIn, IntPtr uDeviceID, WaveFormat lpFormat, IntPtr callbackWindowHandle, IntPtr dwInstance, WaveInOutOpenFlags dwFlags);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInPrepareHeader(IntPtr hWaveIn, WaveHeader lpWaveInHdr, int uSize);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInUnprepareHeader(IntPtr hWaveIn, WaveHeader lpWaveInHdr, int uSize);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInReset(IntPtr hWaveIn);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInStart(IntPtr hWaveIn);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInStop(IntPtr hWaveIn);

		[DllImport("winmm.dll")]
		public static extern MmResult waveInGetPosition(IntPtr hWaveIn, out MmTime mmTime, int uSize);
	}
	/// <summary>
	/// WaveOutCapabilities structure (based on WAVEOUTCAPS2 from mmsystem.h)
	/// http://msdn.microsoft.com/library/default.asp?url=/library/en-us/multimed/htm/_win32_waveoutcaps_str.asp
	/// </summary>
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	public struct WaveOutCapabilities
	{
		/// <summary>
		/// wMid
		/// </summary>
		private short manufacturerId;

		/// <summary>
		/// wPid
		/// </summary>
		private short productId;

		/// <summary>
		/// vDriverVersion
		/// </summary>
		private int driverVersion;

		/// <summary>
		/// Product Name (szPname)
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		private string productName;

		/// <summary>
		/// Supported formats (bit flags) dwFormats 
		/// </summary>
		private SupportedWaveFormat supportedFormats;

		/// <summary>
		/// Supported channels (1 for mono 2 for stereo) (wChannels)
		/// Seems to be set to -1 on a lot of devices
		/// </summary>
		private short channels;

		/// <summary>
		/// wReserved1
		/// </summary>
		private short reserved;

		/// <summary>
		/// Optional functionality supported by the device
		/// </summary>
		private WaveOutSupport support;

		private Guid manufacturerGuid;

		private Guid productGuid;

		private Guid nameGuid;

		private const int MaxProductNameLength = 32;

		/// <summary>
		/// Number of channels supported
		/// </summary>
		public int Channels => channels;

		/// <summary>
		/// Whether playback control is supported
		/// </summary>
		public bool SupportsPlaybackRateControl => (support & WaveOutSupport.PlaybackRate) == WaveOutSupport.PlaybackRate;

		/// <summary>
		/// The product name
		/// </summary>
		public string ProductName => productName;

		/// <summary>
		/// The device name Guid (if provided)
		/// </summary>
		public Guid NameGuid => nameGuid;

		/// <summary>
		/// The product name Guid (if provided)
		/// </summary>
		public Guid ProductGuid => productGuid;

		/// <summary>
		/// The manufacturer guid (if provided)
		/// </summary>
		public Guid ManufacturerGuid => manufacturerGuid;

		/// <summary>
		/// Checks to see if a given SupportedWaveFormat is supported
		/// </summary>
		/// <param name="waveFormat">The SupportedWaveFormat</param>
		/// <returns>true if supported</returns>
		public bool SupportsWaveFormat(SupportedWaveFormat waveFormat)
		{
			return (supportedFormats & waveFormat) == waveFormat;
		}
	}
	/// <summary>
	/// Supported wave formats for WaveOutCapabilities
	/// </summary>
	[Flags]
	public enum SupportedWaveFormat
	{
		/// <summary>
		/// 11.025 kHz, Mono,   8-bit
		/// </summary>
		WAVE_FORMAT_1M08 = 1,
		/// <summary>
		/// 11.025 kHz, Stereo, 8-bit
		/// </summary>
		WAVE_FORMAT_1S08 = 2,
		/// <summary>
		/// 11.025 kHz, Mono,   16-bit
		/// </summary>
		WAVE_FORMAT_1M16 = 4,
		/// <summary>
		/// 11.025 kHz, Stereo, 16-bit
		/// </summary>
		WAVE_FORMAT_1S16 = 8,
		/// <summary>
		/// 22.05  kHz, Mono,   8-bit
		/// </summary>
		WAVE_FORMAT_2M08 = 0x10,
		/// <summary>
		/// 22.05  kHz, Stereo, 8-bit 
		/// </summary>
		WAVE_FORMAT_2S08 = 0x20,
		/// <summary>
		/// 22.05  kHz, Mono,   16-bit
		/// </summary>
		WAVE_FORMAT_2M16 = 0x40,
		/// <summary>
		/// 22.05  kHz, Stereo, 16-bit
		/// </summary>
		WAVE_FORMAT_2S16 = 0x80,
		/// <summary>
		/// 44.1   kHz, Mono,   8-bit 
		/// </summary>
		WAVE_FORMAT_4M08 = 0x100,
		/// <summary>
		/// 44.1   kHz, Stereo, 8-bit 
		/// </summary>
		WAVE_FORMAT_4S08 = 0x200,
		/// <summary>
		/// 44.1   kHz, Mono,   16-bit
		/// </summary>
		WAVE_FORMAT_4M16 = 0x400,
		/// <summary>
		///  44.1   kHz, Stereo, 16-bit
		/// </summary>
		WAVE_FORMAT_4S16 = 0x800,
		/// <summary>
		/// 44.1   kHz, Mono,   8-bit 
		/// </summary>
		WAVE_FORMAT_44M08 = WAVE_FORMAT_4M08,
		/// <summary>
		/// 44.1   kHz, Stereo, 8-bit 
		/// </summary>
		WAVE_FORMAT_44S08 = WAVE_FORMAT_4S08,
		/// <summary>
		/// 44.1   kHz, Mono,   16-bit
		/// </summary>
		WAVE_FORMAT_44M16 = WAVE_FORMAT_4M16,
		/// <summary>
		/// 44.1   kHz, Stereo, 16-bit
		/// </summary>
		WAVE_FORMAT_44S16 = WAVE_FORMAT_4S16,
		/// <summary>
		/// 48     kHz, Mono,   8-bit 
		/// </summary>
		WAVE_FORMAT_48M08 = 0x1000,
		/// <summary>
		///  48     kHz, Stereo, 8-bit
		/// </summary>
		WAVE_FORMAT_48S08 = 0x2000,
		/// <summary>
		/// 48     kHz, Mono,   16-bit
		/// </summary>
		WAVE_FORMAT_48M16 = 0x4000,
		/// <summary>
		/// 48     kHz, Stereo, 16-bit
		/// </summary>
		WAVE_FORMAT_48S16 = 0x8000,
		/// <summary>
		/// 96     kHz, Mono,   8-bit 
		/// </summary>
		WAVE_FORMAT_96M08 = 0x10000,
		/// <summary>
		/// 96     kHz, Stereo, 8-bit
		/// </summary>
		WAVE_FORMAT_96S08 = 0x20000,
		/// <summary>
		/// 96     kHz, Mono,   16-bit
		/// </summary>
		WAVE_FORMAT_96M16 = 0x40000,
		/// <summary>
		/// 96     kHz, Stereo, 16-bit
		/// </summary>
		WAVE_FORMAT_96S16 = 0x80000
	}
	/// <summary>
	/// Flags indicating what features this WaveOut device supports
	/// </summary>
	[Flags]
	internal enum WaveOutSupport
	{
		/// <summary>supports pitch control (WAVECAPS_PITCH)</summary>
		Pitch = 1,
		/// <summary>supports playback rate control (WAVECAPS_PLAYBACKRATE)</summary>
		PlaybackRate = 2,
		/// <summary>supports volume control (WAVECAPS_VOLUME)</summary>
		Volume = 4,
		/// <summary>supports separate left-right volume control (WAVECAPS_LRVOLUME)</summary>
		LRVolume = 8,
		/// <summary>(WAVECAPS_SYNC)</summary>
		Sync = 0x10,
		/// <summary>(WAVECAPS_SAMPLEACCURATE)</summary>
		SampleAccurate = 0x20
	}
	/// <summary>
	/// MP3 Frame Decompressor using ACM
	/// </summary>
	public class AcmMp3FrameDecompressor : IMp3FrameDecompressor, IDisposable
	{
		private readonly AcmStream conversionStream;

		private readonly WaveFormat pcmFormat;

		private bool disposed;

		/// <summary>
		/// Output format (PCM)
		/// </summary>
		public WaveFormat OutputFormat => pcmFormat;

		/// <summary>
		/// Creates a new ACM frame decompressor
		/// </summary>
		/// <param name="sourceFormat">The MP3 source format</param>
		public AcmMp3FrameDecompressor(WaveFormat sourceFormat)
		{
			pcmFormat = AcmStream.SuggestPcmFormat(sourceFormat);
			try
			{
				conversionStream = new AcmStream(sourceFormat, pcmFormat);
			}
			catch (Exception)
			{
				disposed = true;
				GC.SuppressFinalize(this);
				throw;
			}
		}

		/// <summary>
		/// Decompresses a frame
		/// </summary>
		/// <param name="frame">The MP3 frame</param>
		/// <param name="dest">destination buffer</param>
		/// <param name="destOffset">Offset within destination buffer</param>
		/// <returns>Bytes written into destination buffer</returns>
		public int DecompressFrame(Mp3Frame frame, byte[] dest, int destOffset)
		{
			if (frame == null)
			{
				throw new ArgumentNullException("frame", "You must provide a non-null Mp3Frame to decompress");
			}
			Array.Copy(frame.RawData, conversionStream.SourceBuffer, frame.FrameLength);
			int num = conversionStream.Convert(frame.FrameLength, out var sourceBytesConverted);
			if (sourceBytesConverted != frame.FrameLength)
			{
				throw new InvalidOperationException($"Couldn't convert the whole MP3 frame (converted {sourceBytesConverted}/{frame.FrameLength})");
			}
			Array.Copy(conversionStream.DestBuffer, 0, dest, destOffset, num);
			return num;
		}

		/// <summary>
		/// Resets the MP3 Frame Decompressor after a reposition operation
		/// </summary>
		public void Reset()
		{
			conversionStream.Reposition();
		}

		/// <summary>
		/// Disposes of this MP3 frame decompressor
		/// </summary>
		public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
				if (conversionStream != null)
				{
					conversionStream.Dispose();
				}
				GC.SuppressFinalize(this);
			}
		}

		/// <summary>
		/// Finalizer ensuring that resources get released properly
		/// </summary>
		~AcmMp3FrameDecompressor()
		{
			Dispose();
		}
	}
	/// <summary>
	/// IWaveProvider that passes through an ACM Codec
	/// </summary>
	public class WaveFormatConversionProvider : IWaveProvider, IDisposable
	{
		private readonly AcmStream conversionStream;

		private readonly IWaveProvider sourceProvider;

		private readonly int preferredSourceReadSize;

		private int leftoverDestBytes;

		private int leftoverDestOffset;

		private int leftoverSourceBytes;

		private bool isDisposed;

		/// <summary>
		/// Gets the WaveFormat of this stream
		/// </summary>
		public WaveFormat WaveFormat { get; }

		/// <summary>
		/// Create a new WaveFormat conversion stream
		/// </summary>
		/// <param name="targetFormat">Desired output format</param>
		/// <param name="sourceProvider">Source Provider</param>
		public WaveFormatConversionProvider(WaveFormat targetFormat, IWaveProvider sourceProvider)
		{
			this.sourceProvider = sourceProvider;
			WaveFormat = targetFormat;
			conversionStream = new AcmStream(sourceProvider.WaveFormat, targetFormat);
			preferredSourceReadSize = Math.Min(sourceProvider.WaveFormat.AverageBytesPerSecond, conversionStream.SourceBuffer.Length);
			preferredSourceReadSize -= preferredSourceReadSize % sourceProvider.WaveFormat.BlockAlign;
		}

		/// <summary>
		/// Indicates that a reposition has taken place, and internal buffers should be reset
		/// </summary>
		public void Reposition()
		{
			leftoverDestBytes = 0;
			leftoverDestOffset = 0;
			leftoverSourceBytes = 0;
			conversionStream.Reposition();
		}

		/// <summary>
		/// Reads bytes from this stream
		/// </summary>
		/// <param name="buffer">Buffer to read into</param>
		/// <param name="offset">Offset in buffer to read into</param>
		/// <param name="count">Number of bytes to read</param>
		/// <returns>Number of bytes read</returns>
		public int Read(byte[] buffer, int offset, int count)
		{
			int i = 0;
			if (count % WaveFormat.BlockAlign != 0)
			{
				count -= count % WaveFormat.BlockAlign;
			}
			int num5;
			for (; i < count; i += num5)
			{
				int num = Math.Min(count - i, leftoverDestBytes);
				if (num > 0)
				{
					Array.Copy(conversionStream.DestBuffer, leftoverDestOffset, buffer, offset + i, num);
					leftoverDestOffset += num;
					leftoverDestBytes -= num;
					i += num;
				}
				if (i >= count)
				{
					break;
				}
				int num2 = Math.Min(preferredSourceReadSize, conversionStream.SourceBuffer.Length - leftoverSourceBytes);
				int num3 = sourceProvider.Read(conversionStream.SourceBuffer, leftoverSourceBytes, num2) + leftoverSourceBytes;
				if (num3 == 0)
				{
					break;
				}
				int num4 = conversionStream.Convert(num3, out var sourceBytesConverted);
				if (sourceBytesConverted == 0)
				{
					break;
				}
				leftoverSourceBytes = num3 - sourceBytesConverted;
				if (leftoverSourceBytes > 0)
				{
					Buffer.BlockCopy(conversionStream.SourceBuffer, sourceBytesConverted, conversionStream.SourceBuffer, 0, leftoverSourceBytes);
				}
				if (num4 <= 0)
				{
					break;
				}
				int val = count - i;
				num5 = Math.Min(num4, val);
				if (num5 < num4)
				{
					leftoverDestBytes = num4 - num5;
					leftoverDestOffset = num5;
				}
				Array.Copy(conversionStream.DestBuffer, 0, buffer, i + offset, num5);
			}
			return i;
		}

		/// <summary>
		/// Disposes this stream
		/// </summary>
		/// <param name="disposing">true if the user called this</param>
		protected virtual void Dispose(bool disposing)
		{
			if (!isDisposed)
			{
				isDisposed = true;
				conversionStream?.Dispose();
			}
		}

		/// <summary>
		/// Disposes this resource
		/// </summary>
		public void Dispose()
		{
			GC.SuppressFinalize(this);
			Dispose(disposing: true);
		}

		/// <summary>
		/// Finalizer
		/// </summary>
		~WaveFormatConversionProvider()
		{
			Dispose(disposing: false);
		}
	}
	/// <summary>
	/// WaveStream that passes through an ACM Codec
	/// </summary>
	public class WaveFormatConversionStream : WaveStream
	{
		private readonly WaveFormatConversionProvider conversionProvider;

		private readonly WaveFormat targetFormat;

		private readonly long length;

		private long position;

		private readonly WaveStream sourceStream;

		private bool isDisposed;

		/// <summary>
		/// Gets or sets the current position in the stream
		/// </summary>
		public override long Position
		{
			get
			{
				return position;
			}
			set
			{
				value -= value % ((WaveStream)this).BlockAlign;
				long num = EstimateDestToSource(value);
				((Stream)(object)sourceStream).Position = num;
				position = EstimateSourceToDest(((Stream)(object)sourceStream).Position);
				conversionProvider.Reposition();
			}
		}

		/// <summary>
		/// Returns the stream length
		/// </summary>
		public override long Length => length;

		/// <summary>
		/// Gets the WaveFormat of this stream
		/// </summary>
		public override WaveFormat WaveFormat => targetFormat;

		/// <summary>
		/// Create a new WaveFormat conversion stream
		/// </summary>
		/// <param name="targetFormat">Desired output format</param>
		/// <param name="sourceStream">Source stream</param>
		public WaveFormatConversionStream(WaveFormat targetFormat, WaveStream sourceStream)
		{
			this.sourceStream = sourceStream;
			this.targetFormat = targetFormat;
			conversionProvider = new WaveFormatConversionProvider(targetFormat, (IWaveProvider)(object)sourceStream);
			length = EstimateSourceToDest((int)((Stream)(object)sourceStream).Length);
			position = 0L;
		}

		/// <summary>
		/// Creates a stream that can convert to PCM
		/// </summary>
		/// <param name="sourceStream">The source stream</param>
		/// <returns>A PCM stream</returns>
		public static WaveStream CreatePcmStream(WaveStream sourceStream)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Invalid comparison between Unknown and I4
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			if ((int)sourceStream.WaveFormat.Encoding == 1)
			{
				return sourceStream;
			}
			WaveFormat val = AcmStream.SuggestPcmFormat(sourceStream.WaveFormat);
			if (val.SampleRate < 8000)
			{
				if ((int)sourceStream.WaveFormat.Encoding != 163)
				{
					throw new InvalidOperationException("Invalid suggested output format, please explicitly provide a target format");
				}
				val = new WaveFormat(8000, 16, 1);
			}
			return (WaveStream)(object)new WaveFormatConversionStream(val, sourceStream);
		}

		/// <summary>
		/// Converts source bytes to destination bytes
		/// </summary>
		[Obsolete("can be unreliable, use of this method not encouraged")]
		public int SourceToDest(int source)
		{
			return (int)EstimateSourceToDest(source);
		}

		private long EstimateSourceToDest(long source)
		{
			long num = source * targetFormat.AverageBytesPerSecond / sourceStream.WaveFormat.AverageBytesPerSecond;
			return num - num % targetFormat.BlockAlign;
		}

		private long EstimateDestToSource(long dest)
		{
			long num = dest * sourceStream.WaveFormat.AverageBytesPerSecond / targetFormat.AverageBytesPerSecond;
			return (int)(num - num % sourceStream.WaveFormat.BlockAlign);
		}

		/// <summary>
		/// Converts destination bytes to source bytes
		/// </summary>
		[Obsolete("can be unreliable, use of this method not encouraged")]
		public int DestToSource(int dest)
		{
			return (int)EstimateDestToSource(dest);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="buffer">Buffer to read into</param>
		/// <param name="offset">Offset within buffer to write to</param>
		/// <param name="count">Number of bytes to read</param>
		/// <returns>Bytes read</returns>
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = conversionProvider.Read(buffer, offset, count);
			position += num;
			return num;
		}

		/// <summary>
		/// Disposes this stream
		/// </summary>
		/// <param name="disposing">true if the user called this</param>
		protected override void Dispose(bool disposing)
		{
			if (!isDisposed)
			{
				isDisposed = true;
				if (disposing)
				{
					((Stream)(object)sourceStream).Dispose();
					conversionProvider.Dispose();
				}
			}
			base.Dispose(disposing);
		}
	}
	/// <summary>
	/// A buffer of Wave samples
	/// </summary>
	public class WaveInBuffer : IDisposable
	{
		private readonly WaveHeader header;

		private readonly int bufferSize;

		private readonly byte[] buffer;

		private GCHandle hBuffer;

		private IntPtr waveInHandle;

		private GCHandle hHeader;

		private GCHandle hThis;

		/// <summary>
		/// Provides access to the actual record buffer (for reading only)
		/// </summary>
		public byte[] Data => buffer;

		/// <summary>
		/// Indicates whether the Done flag is set on this buffer
		/// </summary>
		public bool Done => (header.flags & WaveHeaderFlags.Done) == WaveHeaderFlags.Done;

		/// <summary>
		/// Indicates whether the InQueue flag is set on this buffer
		/// </summary>
		public bool InQueue => (header.flags & WaveHeaderFlags.InQueue) == WaveHeaderFlags.InQueue;

		/// <summary>
		/// Number of bytes recorded
		/// </summary>
		public int BytesRecorded => header.bytesRecorded;

		/// <summary>
		/// The buffer size in bytes
		/// </summary>
		public int BufferSize => bufferSize;

		/// <summary>
		/// creates a new wavebuffer
		/// </summary>
		/// <param name="waveInHandle">WaveIn device to write to</param>
		/// <param name="bufferSize">Buffer size in bytes</param>
		public WaveInBuffer(IntPtr waveInHandle, int bufferSize)
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			this.bufferSize = bufferSize;
			buffer = new byte[bufferSize];
			hBuffer = GCHandle.Alloc(buffer, GCHandleType.Pinned);
			this.waveInHandle = waveInHandle;
			header = new WaveHeader();
			hHeader = GCHandle.Alloc(header, GCHandleType.Pinned);
			header.dataBuffer = hBuffer.AddrOfPinnedObject();
			header.bufferLength = bufferSize;
			header.loops = 1;
			hThis = GCHandle.Alloc(this);
			header.userData = (IntPtr)hThis;
			MmException.Try(WaveInterop.waveInPrepareHeader(waveInHandle, header, Marshal.SizeOf(header)), "waveInPrepareHeader");
		}

		/// <summary>
		/// Place this buffer back to record more audio
		/// </summary>
		public void Reuse()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			MmException.Try(WaveInterop.waveInUnprepareHeader(waveInHandle, header, Marshal.SizeOf(header)), "waveUnprepareHeader");
			MmException.Try(WaveInterop.waveInPrepareHeader(waveInHandle, header, Marshal.SizeOf(header)), "waveInPrepareHeader");
			MmException.Try(WaveInterop.waveInAddBuffer(waveInHandle, header, Marshal.SizeOf(header)), "waveInAddBuffer");
		}

		/// <summary>
		/// Finalizer for this wave buffer
		/// </summary>
		~WaveInBuffer()
		{
			Dispose(disposing: false);
		}

		/// <summary>
		/// Releases resources held by this WaveBuffer
		/// </summary>
		public void Dispose()
		{
			GC.SuppressFinalize(this);
			Dispose(disposing: true);
		}

		/// <summary>
		/// Releases resources held by this WaveBuffer
		/// </summary>
		protected void Dispose(bool disposing)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			if (waveInHandle != IntPtr.Zero)
			{
				WaveInterop.waveInUnprepareHeader(waveInHandle, header, Marshal.SizeOf(header));
				waveInHandle = IntPtr.Zero;
			}
			if (hHeader.IsAllocated)
			{
				hHeader.Free();
			}
			if (hBuffer.IsAllocated)
			{
				hBuffer.Free();
			}
			if (hThis.IsAllocated)
			{
				hThis.Free();
			}
		}
	}
	/// <summary>
	/// Recording using waveIn api with event callbacks.
	/// Use this for recording in non-gui applications
	/// Events are raised as recorded buffers are made available
	/// </summary>
	public class WaveInEvent : IWaveIn, IDisposable
	{
		private readonly AutoResetEvent callbackEvent;

		private readonly SynchronizationContext syncContext;

		private IntPtr waveInHandle;

		private volatile CaptureState captureState;

		private WaveInBuffer[] buffers;

		/// <summary>
		/// Returns the number of Wave In devices available in the system
		/// </summary>
		public static int DeviceCount => WaveInterop.waveInGetNumDevs();

		/// <summary>
		/// Milliseconds for the buffer. Recommended value is 100ms
		/// </summary>
		public int BufferMilliseconds { get; set; }

		/// <summary>
		/// Number of Buffers to use (usually 2 or 3)
		/// </summary>
		public int NumberOfBuffers { get; set; }

		/// <summary>
		/// The device number to use
		/// </summary>
		public int DeviceNumber { get; set; }

		/// <summary>
		/// WaveFormat we are recording in
		/// </summary>
		public WaveFormat WaveFormat { get; set; }

		/// <summary>
		/// Indicates recorded data is available 
		/// </summary>
		public event EventHandler<WaveInEventArgs> DataAvailable;

		/// <summary>
		/// Indicates that all recorded data has now been received.
		/// </summary>
		public event EventHandler<StoppedEventArgs> RecordingStopped;

		/// <summary>
		/// Prepares a Wave input device for recording
		/// </summary>
		public WaveInEvent()
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			callbackEvent = new AutoResetEvent(initialState: false);
			syncContext = SynchronizationContext.Current;
			DeviceNumber = 0;
			WaveFormat = new WaveFormat(8000, 16, 1);
			BufferMilliseconds = 100;
			NumberOfBuffers = 3;
			captureState = (CaptureState)0;
		}

		/// <summary>
		/// Retrieves the capabilities of a waveIn device
		/// </summary>
		/// <param name="devNumber">Device to test</param>
		/// <returns>The WaveIn device capabilities</returns>
		public static WaveInCapabilities GetCapabilities(int devNumber)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			WaveInCapabilities waveInCaps = default;
			int waveInCapsSize = Marshal.SizeOf(waveInCaps);
			MmException.Try(WaveInterop.waveInGetDevCaps((IntPtr)devNumber, out waveInCaps, waveInCapsSize), "waveInGetDevCaps");
			return waveInCaps;
		}

		private void CreateBuffers()
		{
			int num = BufferMilliseconds * WaveFormat.AverageBytesPerSecond / 1000;
			if (num % WaveFormat.BlockAlign != 0)
			{
				num -= num % WaveFormat.BlockAlign;
			}
			buffers = new WaveInBuffer[NumberOfBuffers];
			for (int i = 0; i < buffers.Length; i++)
			{
				buffers[i] = new WaveInBuffer(waveInHandle, num);
			}
		}

		private void OpenWaveInDevice()
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			CloseWaveInDevice();
			MmException.Try(WaveInterop.waveInOpenWindow(out waveInHandle, (IntPtr)DeviceNumber, WaveFormat, callbackEvent.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, WaveInterop.WaveInOutOpenFlags.CallbackEvent), "waveInOpen");
			CreateBuffers();
		}

		/// <summary>
		/// Start recording
		/// </summary>
		public void StartRecording()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			if ((int)captureState != 0)
			{
				throw new InvalidOperationException("Already recording");
			}
			OpenWaveInDevice();
			MmException.Try(WaveInterop.waveInStart(waveInHandle), "waveInStart");
			captureState = (CaptureState)1;
			ThreadPool.QueueUserWorkItem((object state) =>
			{
				RecordThread();
			}, null);
		}

		private void RecordThread()
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			Exception e = null;
			try
			{
				DoRecording();
			}
			catch (Exception ex)
			{
				e = ex;
			}
			finally
			{
				captureState = (CaptureState)0;
				RaiseRecordingStoppedEvent(e);
			}
		}

		private void DoRecording()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Invalid comparison between Unknown and I4
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Invalid comparison between Unknown and I4
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Expected Obj, but got Unknown
			captureState = (CaptureState)2;
			WaveInBuffer[] array = buffers;
			foreach (WaveInBuffer waveInBuffer in array)
			{
				if (!waveInBuffer.InQueue)
				{
					waveInBuffer.Reuse();
				}
			}
			while ((int)captureState == 2)
			{
				if (!callbackEvent.WaitOne())
				{
					continue;
				}
				array = buffers;
				foreach (WaveInBuffer waveInBuffer2 in array)
				{
					if (waveInBuffer2.Done)
					{
						if (waveInBuffer2.BytesRecorded > 0)
						{
							DataAvailable?.Invoke(this, new WaveInEventArgs(waveInBuffer2.Data, waveInBuffer2.BytesRecorded));
						}
						if ((int)captureState == 2)
						{
							waveInBuffer2.Reuse();
						}
					}
				}
			}
		}

		private void RaiseRecordingStoppedEvent(Exception e)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			EventHandler<StoppedEventArgs> handler = RecordingStopped;
			if (handler == null)
			{
				return;
			}
			if (syncContext == null)
			{
				handler(this, new StoppedEventArgs(e));
				return;
			}
			syncContext.Post((object state) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Expected Obj, but got Unknown
				handler(this, new StoppedEventArgs(e));
			}, null);
		}

		/// <summary>
		/// Stop recording
		/// </summary>
		public void StopRecording()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if ((int)captureState != 0)
			{
				captureState = (CaptureState)3;
				MmException.Try(WaveInterop.waveInStop(waveInHandle), "waveInStop");
				MmException.Try(WaveInterop.waveInReset(waveInHandle), "waveInReset");
				callbackEvent.Set();
			}
		}

		/// <summary>
		/// Gets the current position in bytes from the wave input device.
		/// it calls directly into waveInGetPosition)
		/// </summary>
		/// <returns>Position in bytes</returns>
		public long GetPosition()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			MmTime mmTime = new MmTime
			{
				wType = 4u
			};
			MmException.Try(WaveInterop.waveInGetPosition(waveInHandle, out mmTime, Marshal.SizeOf(mmTime)), "waveInGetPosition");
			if (mmTime.wType != 4)
			{
				throw new Exception($"waveInGetPosition: wType -> Expected {4}, Received {mmTime.wType}");
			}
			return mmTime.cb;
		}

		/// <summary>
		/// Dispose pattern
		/// </summary>
		protected virtual void Dispose(bool disposing)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (disposing)
			{
				if ((int)captureState != 0)
				{
					StopRecording();
				}
				CloseWaveInDevice();
			}
		}

		private void CloseWaveInDevice()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			WaveInterop.waveInReset(waveInHandle);
			if (buffers != null)
			{
				for (int i = 0; i < buffers.Length; i++)
				{
					buffers[i].Dispose();
				}
				buffers = null;
			}
			WaveInterop.waveInClose(waveInHandle);
			waveInHandle = IntPtr.Zero;
		}

		/// <summary>
		/// Microphone Level
		/// </summary>
		public MixerLine GetMixerLine()
		{
			if (waveInHandle != IntPtr.Zero)
			{
				return new MixerLine(waveInHandle, 0, MixerFlags.WaveInHandle);
			}
			return new MixerLine((IntPtr)DeviceNumber, 0, MixerFlags.WaveIn);
		}

		/// <summary>
		/// Dispose method
		/// </summary>
		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}
	/// <summary>
	/// A buffer of Wave samples for streaming to a Wave Output device
	/// </summary>
	public class WaveOutBuffer : IDisposable
	{
		private readonly WaveHeader header;

		private readonly int bufferSize;

		private readonly byte[] buffer;

		private readonly IWaveProvider waveStream;

		private readonly object waveOutLock;

		private GCHandle hBuffer;

		private IntPtr hWaveOut;

		private GCHandle hHeader;

		private GCHandle hThis;

		/// <summary>
		/// Whether the header's in queue flag is set
		/// </summary>
		public bool InQueue => (header.flags & WaveHeaderFlags.InQueue) == WaveHeaderFlags.InQueue;

		/// <summary>
		/// The buffer size in bytes
		/// </summary>
		public int BufferSize => bufferSize;

		/// <summary>
		/// creates a new wavebuffer
		/// </summary>
		/// <param name="hWaveOut">WaveOut device to write to</param>
		/// <param name="bufferSize">Buffer size in bytes</param>
		/// <param name="bufferFillStream">Stream to provide more data</param>
		/// <param name="waveOutLock">Lock to protect WaveOut API's from being called on &gt;1 thread</param>
		public WaveOutBuffer(IntPtr hWaveOut, int bufferSize, IWaveProvider bufferFillStream, object waveOutLock)
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			this.bufferSize = bufferSize;
			buffer = new byte[bufferSize];
			hBuffer = GCHandle.Alloc(buffer, GCHandleType.Pinned);
			this.hWaveOut = hWaveOut;
			waveStream = bufferFillStream;
			this.waveOutLock = waveOutLock;
			header = new WaveHeader();
			hHeader = GCHandle.Alloc(header, GCHandleType.Pinned);
			header.dataBuffer = hBuffer.AddrOfPinnedObject();
			header.bufferLength = bufferSize;
			header.loops = 1;
			hThis = GCHandle.Alloc(this);
			header.userData = (IntPtr)hThis;
			lock (waveOutLock)
			{
				MmException.Try(WaveInterop.waveOutPrepareHeader(hWaveOut, header, Marshal.SizeOf(header)), "waveOutPrepareHeader");
			}
		}

		/// <summary>
		/// Finalizer for this wave buffer
		/// </summary>
		~WaveOutBuffer()
		{
			Dispose(disposing: false);
		}

		/// <summary>
		/// Releases resources held by this WaveBuffer
		/// </summary>
		public void Dispose()
		{
			GC.SuppressFinalize(this);
			Dispose(disposing: true);
		}

		/// <summary>
		/// Releases resources held by this WaveBuffer
		/// </summary>
		protected void Dispose(bool disposing)
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			if (hHeader.IsAllocated)
			{
				hHeader.Free();
			}
			if (hBuffer.IsAllocated)
			{
				hBuffer.Free();
			}
			if (hThis.IsAllocated)
			{
				hThis.Free();
			}
			if (hWaveOut != IntPtr.Zero)
			{
				lock (waveOutLock)
				{
					WaveInterop.waveOutUnprepareHeader(hWaveOut, header, Marshal.SizeOf(header));
				}
				hWaveOut = IntPtr.Zero;
			}
		}

		/// this is called by the WAVE callback and should be used to refill the buffer
		public bool OnDone()
		{
			int num;
			lock (waveStream)
			{
				num = waveStream.Read(buffer, 0, buffer.Length);
			}
			if (num == 0)
			{
				return false;
			}
			for (int i = num; i < buffer.Length; i++)
			{
				buffer[i] = 0;
			}
			WriteToWaveOut();
			return true;
		}

		private void WriteToWaveOut()
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			MmResult val;
			lock (waveOutLock)
			{
				val = WaveInterop.waveOutWrite(hWaveOut, header, Marshal.SizeOf(header));
			}
			if ((int)val != 0)
			{
				throw new MmException(val, "waveOutWrite");
			}
			GC.KeepAlive(this);
		}
	}
	/// <summary>
	/// Alternative WaveOut class, making use of the Event callback
	/// </summary>
	public class WaveOutEvent : IWavePlayer, IDisposable, IWavePosition
	{
		private readonly object waveOutLock;

		private readonly SynchronizationContext syncContext;

		private IntPtr hWaveOut;

		private WaveOutBuffer[] buffers;

		private IWaveProvider waveStream;

		private volatile PlaybackState playbackState;

		private AutoResetEvent callbackEvent;

		/// <summary>
		/// Gets or sets the desired latency in milliseconds
		/// Should be set before a call to Init
		/// </summary>
		public int DesiredLatency { get; set; }

		/// <summary>
		/// Gets or sets the number of buffers used
		/// Should be set before a call to Init
		/// </summary>
		public int NumberOfBuffers { get; set; }

		/// <summary>
		/// Gets or sets the device number
		/// Should be set before a call to Init
		/// This must be between -1 and <see>DeviceCount</see> - 1.
		/// -1 means stick to default device even default device is changed
		/// </summary>
		public int DeviceNumber { get; set; } = -1;

		/// <summary>
		/// Gets a <see cref="T:NAudio.Wave.WaveFormat" /> instance indicating the format the hardware is using.
		/// </summary>
		public WaveFormat OutputWaveFormat => waveStream.WaveFormat;

		/// <summary>
		/// Playback State
		/// </summary>
		public PlaybackState PlaybackState
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return playbackState;
			}
		}

		/// <summary>
		/// Volume for this device 1.0 is full scale
		/// </summary>
		public float Volume
		{
			get
			{
				return WaveOutUtils.GetWaveOutVolume(hWaveOut, waveOutLock);
			}
			set
			{
				WaveOutUtils.SetWaveOutVolume(value, hWaveOut, waveOutLock);
			}
		}

		/// <summary>
		/// Indicates playback has stopped automatically
		/// </summary>
		public event EventHandler<StoppedEventArgs> PlaybackStopped;

		/// <summary>
		/// Opens a WaveOut device
		/// </summary>
		public WaveOutEvent()
		{
			syncContext = SynchronizationContext.Current;
			if (syncContext != null && (syncContext.GetType().Name == "LegacyAspNetSynchronizationContext" || syncContext.GetType().Name == "AspNetSynchronizationContext"))
			{
				syncContext = null;
			}
			DesiredLatency = 300;
			NumberOfBuffers = 2;
			waveOutLock = new object();
		}

		/// <summary>
		/// Initialises the WaveOut device
		/// </summary>
		/// <param name="waveProvider">WaveProvider to play</param>
		public void Init(IWaveProvider waveProvider)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			if ((int)playbackState != 0)
			{
				throw new InvalidOperationException("Can't re-initialize during playback");
			}
			if (hWaveOut != IntPtr.Zero)
			{
				DisposeBuffers();
				CloseWaveOut();
			}
			callbackEvent = new AutoResetEvent(initialState: false);
			waveStream = waveProvider;
			int bufferSize = waveProvider.WaveFormat.ConvertLatencyToByteSize((DesiredLatency + NumberOfBuffers - 1) / NumberOfBuffers);
			MmResult val;
			lock (waveOutLock)
			{
				val = WaveInterop.waveOutOpenWindow(out hWaveOut, (IntPtr)DeviceNumber, waveStream.WaveFormat, callbackEvent.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, WaveInterop.WaveInOutOpenFlags.CallbackEvent);
			}
			MmException.Try(val, "waveOutOpen");
			buffers = new WaveOutBuffer[NumberOfBuffers];
			playbackState = (PlaybackState)0;
			for (int i = 0; i < NumberOfBuffers; i++)
			{
				buffers[i] = new WaveOutBuffer(hWaveOut, bufferSize, waveStream, waveOutLock);
			}
		}

		/// <summary>
		/// Start playing the audio from the WaveStream
		/// </summary>
		public void Play()
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Invalid comparison between Unknown and I4
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (buffers == null || waveStream == null)
			{
				throw new InvalidOperationException("Must call Init first");
			}
			if ((int)playbackState == 0)
			{
				playbackState = (PlaybackState)1;
				callbackEvent.Set();
				ThreadPool.QueueUserWorkItem((object state) =>
				{
					PlaybackThread();
				}, null);
			}
			else if ((int)playbackState == 2)
			{
				Resume();
				callbackEvent.Set();
			}
		}

		private void PlaybackThread()
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			Exception e = null;
			try
			{
				DoPlayback();
			}
			catch (Exception ex)
			{
				e = ex;
			}
			finally
			{
				playbackState = (PlaybackState)0;
				RaisePlaybackStoppedEvent(e);
			}
		}

		private void DoPlayback()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			while ((int)playbackState != 0)
			{
				if (!callbackEvent.WaitOne(DesiredLatency))
				{
					_ = playbackState;
					_ = 1;
				}
				if ((int)playbackState != 1)
				{
					continue;
				}
				int num = 0;
				WaveOutBuffer[] array = buffers;
				foreach (WaveOutBuffer waveOutBuffer in array)
				{
					if (waveOutBuffer.InQueue || waveOutBuffer.OnDone())
					{
						num++;
					}
				}
				if (num == 0)
				{
					playbackState = (PlaybackState)0;
					callbackEvent.Set();
				}
			}
		}

		/// <summary>
		/// Pause the audio
		/// </summary>
		public void Pause()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if ((int)playbackState == 1)
			{
				playbackState = (PlaybackState)2;
				MmResult val;
				lock (waveOutLock)
				{
					val = WaveInterop.waveOutPause(hWaveOut);
				}
				if ((int)val != 0)
				{
					throw new MmException(val, "waveOutPause");
				}
			}
		}

		/// <summary>
		/// Resume playing after a pause from the same position
		/// </summary>
		private void Resume()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if ((int)playbackState == 2)
			{
				MmResult val;
				lock (waveOutLock)
				{
					val = WaveInterop.waveOutRestart(hWaveOut);
				}
				if ((int)val != 0)
				{
					throw new MmException(val, "waveOutRestart");
				}
				playbackState = (PlaybackState)1;
			}
		}

		/// <summary>
		/// Stop and reset the WaveOut device
		/// </summary>
		public void Stop()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if ((int)playbackState != 0)
			{
				playbackState = (PlaybackState)0;
				MmResult val;
				lock (waveOutLock)
				{
					val = WaveInterop.waveOutReset(hWaveOut);
				}
				if ((int)val != 0)
				{
					throw new MmException(val, "waveOutReset");
				}
				callbackEvent.Set();
			}
		}

		/// <summary>
		/// Gets the current position in bytes from the wave output device.
		/// (n.b. this is not the same thing as the position within your reader
		/// stream - it calls directly into waveOutGetPosition)
		/// </summary>
		/// <returns>Position in bytes</returns>
		public long GetPosition()
		{
			return WaveOutUtils.GetPositionBytes(hWaveOut, waveOutLock);
		}

		/// <summary>
		/// Closes this WaveOut device
		/// </summary>
		public void Dispose()
		{
			GC.SuppressFinalize(this);
			Dispose(disposing: true);
		}

		/// <summary>
		/// Closes the WaveOut device and disposes of buffers
		/// </summary>
		/// <param name="disposing">True if called from <see>Dispose</see></param>
		protected void Dispose(bool disposing)
		{
			Stop();
			if (disposing)
			{
				DisposeBuffers();
			}
			CloseWaveOut();
		}

		private void CloseWaveOut()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			if (callbackEvent != null)
			{
				callbackEvent.Close();
				callbackEvent = null;
			}
			lock (waveOutLock)
			{
				if (hWaveOut != IntPtr.Zero)
				{
					WaveInterop.waveOutClose(hWaveOut);
					hWaveOut = IntPtr.Zero;
				}
			}
		}

		private void DisposeBuffers()
		{
			if (buffers != null)
			{
				WaveOutBuffer[] array = buffers;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				buffers = null;
			}
		}

		/// <summary>
		/// Finalizer. Only called when user forgets to call <see>Dispose</see>
		/// </summary>
		~WaveOutEvent()
		{
			Dispose(disposing: false);
		}

		private void RaisePlaybackStoppedEvent(Exception e)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			EventHandler<StoppedEventArgs> handler = PlaybackStopped;
			if (handler == null)
			{
				return;
			}
			if (syncContext == null)
			{
				handler(this, new StoppedEventArgs(e));
				return;
			}
			syncContext.Post((object state) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Expected Obj, but got Unknown
				handler(this, new StoppedEventArgs(e));
			}, null);
		}
	}
	public static class WaveOutUtils
	{
		public static float GetWaveOutVolume(IntPtr hWaveOut, object lockObject)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			MmResult val;
			int dwVolume;
			lock (lockObject)
			{
				val = WaveInterop.waveOutGetVolume(hWaveOut, out dwVolume);
			}
			MmException.Try(val, "waveOutGetVolume");
			return (float)(dwVolume & 0xFFFF) / 65535f;
		}

		public static void SetWaveOutVolume(float value, IntPtr hWaveOut, object lockObject)
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			if (value < 0f)
			{
				throw new ArgumentOutOfRangeException("value", "Volume must be between 0.0 and 1.0");
			}
			if (value > 1f)
			{
				throw new ArgumentOutOfRangeException("value", "Volume must be between 0.0 and 1.0");
			}
			int dwVolume = (int)(value * 65535f) + ((int)(value * 65535f) << 16);
			MmResult val;
			lock (lockObject)
			{
				val = WaveInterop.waveOutSetVolume(hWaveOut, dwVolume);
			}
			MmException.Try(val, "waveOutSetVolume");
		}

		public static long GetPositionBytes(IntPtr hWaveOut, object lockObject)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			lock (lockObject)
			{
				MmTime mmTime = new MmTime
				{
					wType = 4u
				};
				MmException.Try(WaveInterop.waveOutGetPosition(hWaveOut, ref mmTime, Marshal.SizeOf(mmTime)), "waveOutGetPosition");
				if (mmTime.wType != 4)
				{
					throw new Exception($"waveOutGetPosition: wType -> Expected {4}, Received {mmTime.wType}");
				}
				return mmTime.cb;
			}
		}
	}
}
namespace NAudio.Wave.Compression
{
	/// <summary>
	/// Represents an installed ACM Driver
	/// </summary>
	public class AcmDriver : IDisposable
	{
		private static List<AcmDriver> drivers;

		private AcmDriverDetails details;

		private IntPtr driverId;

		private IntPtr driverHandle;

		private List<AcmFormatTag> formatTags;

		private List<AcmFormat> tempFormatsList;

		private IntPtr localDllHandle;

		/// <summary>
		/// Gets the maximum size needed to store a WaveFormat for ACM interop functions
		/// </summary>
		public int MaxFormatSize
		{
			get
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				MmException.Try(AcmInterop.acmMetrics(driverHandle, AcmMetrics.MaxSizeFormat, out var output), "acmMetrics");
				return output;
			}
		}

		/// <summary>
		/// The short name of this driver
		/// </summary>
		public string ShortName => details.shortName;

		/// <summary>
		/// The full name of this driver
		/// </summary>
		public string LongName => details.longName;

		/// <summary>
		/// The driver ID
		/// </summary>
		public IntPtr DriverId => driverId;

		/// <summary>
		/// The list of FormatTags for this ACM Driver
		/// </summary>
		public IEnumerable<AcmFormatTag> FormatTags
		{
			get
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				if (formatTags == null)
				{
					if (driverHandle == IntPtr.Zero)
					{
						throw new InvalidOperationException("Driver must be opened first");
					}
					formatTags = new List<AcmFormatTag>();
					AcmFormatTagDetails formatTagDetails = default;
					formatTagDetails.structureSize = Marshal.SizeOf(formatTagDetails);
					MmException.Try(AcmInterop.acmFormatTagEnum(driverHandle, ref formatTagDetails, AcmFormatTagEnumCallback, IntPtr.Zero, 0), "acmFormatTagEnum");
				}
				return formatTags;
			}
		}

		/// <summary>
		/// Helper function to determine whether a particular codec is installed
		/// </summary>
		/// <param name="shortName">The short name of the function</param>
		/// <returns>Whether the codec is installed</returns>
		public static bool IsCodecInstalled(string shortName)
		{
			foreach (AcmDriver item in EnumerateAcmDrivers())
			{
				if (item.ShortName == shortName)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Attempts to add a new ACM driver from a file
		/// </summary>
		/// <param name="driverFile">Full path of the .acm or dll file containing the driver</param>
		/// <returns>Handle to the driver</returns>
		public static AcmDriver AddLocalDriver(string driverFile)
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			IntPtr intPtr = NativeMethods.LoadLibrary(driverFile);
			if (intPtr == IntPtr.Zero)
			{
				throw new ArgumentException("Failed to load driver file");
			}
			IntPtr procAddress = NativeMethods.GetProcAddress(intPtr, "DriverProc");
			if (procAddress == IntPtr.Zero)
			{
				NativeMethods.FreeLibrary(intPtr);
				throw new ArgumentException("Failed to discover DriverProc");
			}
			MmResult val = AcmInterop.acmDriverAdd(out var hAcmDriver, intPtr, procAddress, 0, AcmDriverAddFlags.Function);
			if ((int)val != 0)
			{
				NativeMethods.FreeLibrary(intPtr);
				throw new MmException(val, "acmDriverAdd");
			}
			AcmDriver acmDriver = new AcmDriver(hAcmDriver);
			if (string.IsNullOrEmpty(acmDriver.details.longName))
			{
				acmDriver.details.longName = "Local driver: " + Path.GetFileName(driverFile);
				acmDriver.localDllHandle = intPtr;
			}
			return acmDriver;
		}

		/// <summary>
		/// Removes a driver previously added using AddLocalDriver
		/// </summary>
		/// <param name="localDriver">Local driver to remove</param>
		public static void RemoveLocalDriver(AcmDriver localDriver)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (localDriver.localDllHandle == IntPtr.Zero)
			{
				throw new ArgumentException("Please pass in the AcmDriver returned by the AddLocalDriver method");
			}
			MmResult val = AcmInterop.acmDriverRemove(localDriver.driverId, 0);
			NativeMethods.FreeLibrary(localDriver.localDllHandle);
			MmException.Try(val, "acmDriverRemove");
		}

		/// <summary>
		/// Show Format Choose Dialog
		/// </summary>
		/// <param name="ownerWindowHandle">Owner window handle, can be null</param>
		/// <param name="windowTitle">Window title</param>
		/// <param name="enumFlags">Enumeration flags. None to get everything</param>
		/// <param name="enumFormat">Enumeration format. Only needed with certain enumeration flags</param>
		/// <param name="selectedFormat">The selected format</param>
		/// <param name="selectedFormatDescription">Textual description of the selected format</param>
		/// <param name="selectedFormatTagDescription">Textual description of the selected format tag</param>
		/// <returns>True if a format was selected</returns>
		public static bool ShowFormatChooseDialog(IntPtr ownerWindowHandle, string windowTitle, AcmFormatEnumFlags enumFlags, WaveFormat enumFormat, out WaveFormat selectedFormat, out string selectedFormatDescription, out string selectedFormatTagDescription)
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Invalid comparison between Unknown and I4
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Invalid comparison between Unknown and I4
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			AcmFormatChoose formatChoose = default;
			formatChoose.structureSize = Marshal.SizeOf(formatChoose);
			formatChoose.styleFlags = AcmFormatChooseStyleFlags.None;
			formatChoose.ownerWindowHandle = ownerWindowHandle;
			int num = 200;
			formatChoose.selectedWaveFormatPointer = Marshal.AllocHGlobal(num);
			formatChoose.selectedWaveFormatByteSize = num;
			formatChoose.title = windowTitle;
			formatChoose.name = null;
			formatChoose.formatEnumFlags = enumFlags;
			formatChoose.waveFormatEnumPointer = IntPtr.Zero;
			if (enumFormat != null)
			{
				IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf<WaveFormat>(enumFormat));
				Marshal.StructureToPtr<WaveFormat>(enumFormat, intPtr, fDeleteOld: false);
				formatChoose.waveFormatEnumPointer = intPtr;
			}
			formatChoose.instanceHandle = IntPtr.Zero;
			formatChoose.templateName = null;
			MmResult val = AcmInterop.acmFormatChoose(ref formatChoose);
			selectedFormat = null;
			selectedFormatDescription = null;
			selectedFormatTagDescription = null;
			if ((int)val == 0)
			{
				selectedFormat = WaveFormat.MarshalFromPtr(formatChoose.selectedWaveFormatPointer);
				selectedFormatDescription = formatChoose.formatDescription;
				selectedFormatTagDescription = formatChoose.formatTagDescription;
			}
			Marshal.FreeHGlobal(formatChoose.waveFormatEnumPointer);
			Marshal.FreeHGlobal(formatChoose.selectedWaveFormatPointer);
			if ((int)val != 515 && (int)val != 0)
			{
				throw new MmException(val, "acmFormatChoose");
			}
			return (int)val == 0;
		}

		/// <summary>
		/// Finds a Driver by its short name
		/// </summary>
		/// <param name="shortName">Short Name</param>
		/// <returns>The driver, or null if not found</returns>
		public static AcmDriver FindByShortName(string shortName)
		{
			foreach (AcmDriver item in EnumerateAcmDrivers())
			{
				if (item.ShortName == shortName)
				{
					return item;
				}
			}
			return null;
		}

		/// <summary>
		/// Gets a list of the ACM Drivers installed
		/// </summary>
		public static IEnumerable<AcmDriver> EnumerateAcmDrivers()
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			drivers = new List<AcmDriver>();
			MmException.Try(AcmInterop.acmDriverEnum(DriverEnumCallback, IntPtr.Zero, (AcmDriverEnumFlags)0), "acmDriverEnum");
			return drivers;
		}

		/// <summary>
		/// The callback for acmDriverEnum
		/// </summary>
		private static bool DriverEnumCallback(IntPtr hAcmDriver, IntPtr dwInstance, AcmDriverDetailsSupportFlags flags)
		{
			drivers.Add(new AcmDriver(hAcmDriver));
			return true;
		}

		/// <summary>
		/// Creates a new ACM Driver object
		/// </summary>
		/// <param name="hAcmDriver">Driver handle</param>
		private AcmDriver(IntPtr hAcmDriver)
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			driverId = hAcmDriver;
			details = default;
			details.structureSize = Marshal.SizeOf(details);
			MmException.Try(AcmInterop.acmDriverDetails(hAcmDriver, ref details, 0), "acmDriverDetails");
		}

		/// <summary>
		/// ToString
		/// </summary>
		public override string ToString()
		{
			return LongName;
		}

		/// <summary>
		/// Gets all the supported formats for a given format tag
		/// </summary>
		/// <param name="formatTag">Format tag</param>
		/// <returns>Supported formats</returns>
		public IEnumerable<AcmFormat> GetFormats(AcmFormatTag formatTag)
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected I4, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			if (driverHandle == IntPtr.Zero)
			{
				throw new InvalidOperationException("Driver must be opened first");
			}
			tempFormatsList = new List<AcmFormat>();
			AcmFormatDetails formatDetails = default;
			formatDetails.structSize = Marshal.SizeOf(formatDetails);
			formatDetails.waveFormatByteSize = 1024;
			formatDetails.waveFormatPointer = Marshal.AllocHGlobal(formatDetails.waveFormatByteSize);
			formatDetails.formatTag = (int)formatTag.FormatTag;
			MmResult val = AcmInterop.acmFormatEnum(driverHandle, ref formatDetails, AcmFormatEnumCallback, IntPtr.Zero, AcmFormatEnumFlags.None);
			Marshal.FreeHGlobal(formatDetails.waveFormatPointer);
			MmException.Try(val, "acmFormatEnum");
			return tempFormatsList;
		}

		/// <summary>
		/// Opens this driver
		/// </summary>
		public void Open()
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (driverHandle == IntPtr.Zero)
			{
				MmException.Try(AcmInterop.acmDriverOpen(out driverHandle, DriverId, 0), "acmDriverOpen");
			}
		}

		/// <summary>
		/// Closes this driver
		/// </summary>
		public void Close()
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (driverHandle != IntPtr.Zero)
			{
				MmException.Try(AcmInterop.acmDriverClose(driverHandle, 0), "acmDriverClose");
				driverHandle = IntPtr.Zero;
			}
		}

		private bool AcmFormatTagEnumCallback(IntPtr hAcmDriverId, ref AcmFormatTagDetails formatTagDetails, IntPtr dwInstance, AcmDriverDetailsSupportFlags flags)
		{
			formatTags.Add(new AcmFormatTag(formatTagDetails));
			return true;
		}

		private bool AcmFormatEnumCallback(IntPtr hAcmDriverId, ref AcmFormatDetails formatDetails, IntPtr dwInstance, AcmDriverDetailsSupportFlags flags)
		{
			tempFormatsList.Add(new AcmFormat(formatDetails));
			return true;
		}

		/// <summary>
		/// Dispose
		/// </summary>
		public void Dispose()
		{
			if (driverHandle != IntPtr.Zero)
			{
				Close();
				GC.SuppressFinalize(this);
			}
		}
	}
	/// <summary>
	/// Flags for use with acmDriverAdd
	/// </summary>
	internal enum AcmDriverAddFlags
	{
		/// <summary>
		/// ACM_DRIVERADDF_LOCAL
		/// </summary>
		Local = 0,
		/// <summary>
		/// ACM_DRIVERADDF_GLOBAL
		/// </summary>
		Global = 8,
		/// <summary>
		/// ACM_DRIVERADDF_FUNCTION
		/// </summary>
		Function = 3,
		/// <summary>
		/// ACM_DRIVERADDF_NOTIFYHWND
		/// </summary>
		NotifyWindowHandle = 4
	}
	/// <summary>
	/// Interop structure for ACM driver details (ACMDRIVERDETAILS)
	/// http://msdn.microsoft.com/en-us/library/dd742889%28VS.85%29.aspx
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	internal struct AcmDriverDetails
	{
		/// <summary>
		/// DWORD cbStruct
		/// </summary>
		public int structureSize;

		/// <summary>
		/// FOURCC fccType
		/// </summary>
		public uint fccType;

		/// <summary>
		/// FOURCC fccComp
		/// </summary>
		public uint fccComp;

		/// <summary>
		/// WORD   wMid; 
		/// </summary>
		public ushort manufacturerId;

		/// <summary>
		/// WORD wPid
		/// </summary>
		public ushort productId;

		/// <summary>
		/// DWORD vdwACM
		/// </summary>
		public uint acmVersion;

		/// <summary>
		/// DWORD vdwDriver
		/// </summary>
		public uint driverVersion;

		/// <summary>
		/// DWORD  fdwSupport;
		/// </summary>
		public AcmDriverDetailsSupportFlags supportFlags;

		/// <summary>
		/// DWORD cFormatTags
		/// </summary>
		public int formatTagsCount;

		/// <summary>
		/// DWORD cFilterTags
		/// </summary>
		public int filterTagsCount;

		/// <summary>
		/// HICON hicon
		/// </summary>
		public IntPtr hicon;

		/// <summary>
		/// TCHAR  szShortName[ACMDRIVERDETAILS_SHORTNAME_CHARS]; 
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string shortName;

		/// <summary>
		/// TCHAR  szLongName[ACMDRIVERDETAILS_LONGNAME_CHARS];
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string longName;

		/// <summary>
		/// TCHAR  szCopyright[ACMDRIVERDETAILS_COPYRIGHT_CHARS]; 
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string copyright;

		/// <summary>
		/// TCHAR  szLicensing[ACMDRIVERDETAILS_LICENSING_CHARS]; 
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string licensing;

		/// <summary>
		/// TCHAR  szFeatures[ACMDRIVERDETAILS_FEATURES_CHARS];
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
		public string features;

		/// <summary>
		/// ACMDRIVERDETAILS_SHORTNAME_CHARS
		/// </summary>
		private const int ShortNameChars = 32;

		/// <summary>
		/// ACMDRIVERDETAILS_LONGNAME_CHARS
		/// </summary>
		private const int LongNameChars = 128;

		/// <summary>
		/// ACMDRIVERDETAILS_COPYRIGHT_CHARS
		/// </summary>
		private const int CopyrightChars = 80;

		/// <summary>
		/// ACMDRIVERDETAILS_LICENSING_CHARS 
		/// </summary>
		private const int LicensingChars = 128;

		/// <summary>
		/// ACMDRIVERDETAILS_FEATURES_CHARS
		/// </summary>
		private const int FeaturesChars = 512;
	}
	/// <summary>
	/// Flags indicating what support a particular ACM driver has
	/// </summary>
	[Flags]
	public enum AcmDriverDetailsSupportFlags
	{
		/// <summary>ACMDRIVERDETAILS_SUPPORTF_CODEC - Codec</summary>
		Codec = 1,
		/// <summary>ACMDRIVERDETAILS_SUPPORTF_CONVERTER - Converter</summary>
		Converter = 2,
		/// <summary>ACMDRIVERDETAILS_SUPPORTF_FILTER - Filter</summary>
		Filter = 4,
		/// <summary>ACMDRIVERDETAILS_SUPPORTF_HARDWARE - Hardware</summary>
		Hardware = 8,
		/// <summary>ACMDRIVERDETAILS_SUPPORTF_ASYNC - Async</summary>
		Async = 0x10,
		/// <summary>ACMDRIVERDETAILS_SUPPORTF_LOCAL - Local</summary>
		Local = 0x40000000,
		/// <summary>ACMDRIVERDETAILS_SUPPORTF_DISABLED - Disabled</summary>
		Disabled = int.MinValue
	}
	[Flags]
	internal enum AcmDriverEnumFlags
	{
		/// <summary>
		/// ACM_DRIVERENUMF_NOLOCAL, Only global drivers should be included in the enumeration
		/// </summary>
		NoLocal = 0x40000000,
		/// <summary>
		/// ACM_DRIVERENUMF_DISABLED, Disabled ACM drivers should be included in the enumeration
		/// </summary>
		Disabled = int.MinValue
	}
	/// <summary>
	/// ACM Format
	/// </summary>
	public class AcmFormat
	{
		private readonly AcmFormatDetails formatDetails;

		/// <summary>
		/// Format Index
		/// </summary>
		public int FormatIndex => formatDetails.formatIndex;

		/// <summary>
		/// Format Tag
		/// </summary>
		public WaveFormatEncoding FormatTag => (WaveFormatEncoding)(ushort)formatDetails.formatTag;

		/// <summary>
		/// Support Flags
		/// </summary>
		public AcmDriverDetailsSupportFlags SupportFlags => formatDetails.supportFlags;

		/// <summary>
		/// WaveFormat
		/// </summary>
		public WaveFormat WaveFormat { get; private set; }

		/// <summary>
		/// WaveFormat Size
		/// </summary>
		public int WaveFormatByteSize => formatDetails.waveFormatByteSize;

		/// <summary>
		/// Format Description
		/// </summary>
		public string FormatDescription => formatDetails.formatDescription;

		internal AcmFormat(AcmFormatDetails formatDetails)
		{
			this.formatDetails = formatDetails;
			WaveFormat = WaveFormat.MarshalFromPtr(formatDetails.waveFormatPointer);
		}
	}
	/// <summary>
	/// ACMFORMATCHOOSE
	/// http://msdn.microsoft.com/en-us/library/dd742911%28VS.85%29.aspx
	/// </summary>
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 4)]
	internal struct AcmFormatChoose
	{
		/// <summary>
		/// DWORD cbStruct; 
		/// </summary>
		public int structureSize;

		/// <summary>
		/// DWORD fdwStyle; 
		/// </summary>
		public AcmFormatChooseStyleFlags styleFlags;

		/// <summary>
		/// HWND hwndOwner; 
		/// </summary>
		public IntPtr ownerWindowHandle;

		/// <summary>
		/// LPWAVEFORMATEX pwfx; 
		/// </summary>
		public IntPtr selectedWaveFormatPointer;

		/// <summary>
		/// DWORD cbwfx; 
		/// </summary>
		public int selectedWaveFormatByteSize;

		/// <summary>
		/// LPCTSTR pszTitle; 
		/// </summary>
		[MarshalAs(UnmanagedType.LPTStr)]
		public string title;

		/// <summary>
		/// TCHAR szFormatTag[ACMFORMATTAGDETAILS_FORMATTAG_CHARS]; 
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 48)]
		public string formatTagDescription;

		/// <summary>
		/// TCHAR szFormat[ACMFORMATDETAILS_FORMAT_CHARS]; 
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string formatDescription;

		/// <summary>
		/// LPTSTR pszName; 
		/// n.b. can be written into
		/// </summary>
		[MarshalAs(UnmanagedType.LPTStr)]
		public string name;

		/// <summary>
		/// DWORD cchName
		/// Should be at least 128 unless name is zero
		/// </summary>
		public int nameByteSize;

		/// <summary>
		/// DWORD fdwEnum; 
		/// </summary>
		public AcmFormatEnumFlags formatEnumFlags;

		/// <summary>
		/// LPWAVEFORMATEX pwfxEnum; 
		/// </summary>
		public IntPtr waveFormatEnumPointer;

		/// <summary>
		/// HINSTANCE hInstance; 
		/// </summary>
		public IntPtr instanceHandle;

		/// <summary>
		/// LPCTSTR pszTemplateName; 
		/// </summary>
		[MarshalAs(UnmanagedType.LPTStr)]
		public string templateName;

		/// <summary>
		/// LPARAM lCustData; 
		/// </summary>
		public IntPtr customData;

		/// <summary>
		/// ACMFORMATCHOOSEHOOKPROC pfnHook; 
		/// </summary>
		public AcmInterop.AcmFormatChooseHookProc windowCallbackFunction;
	}
	[Flags]
	internal enum AcmFormatChooseStyleFlags
	{
		/// <summary>
		/// None
		/// </summary>
		None = 0,
		/// <summary>
		/// ACMFORMATCHOOSE_STYLEF_SHOWHELP
		/// </summary>
		ShowHelp = 4,
		/// <summary>
		/// ACMFORMATCHOOSE_STYLEF_ENABLEHOOK
		/// </summary>
		EnableHook = 8,
		/// <summary>
		/// ACMFORMATCHOOSE_STYLEF_ENABLETEMPLATE
		/// </summary>
		EnableTemplate = 0x10,
		/// <summary>
		/// ACMFORMATCHOOSE_STYLEF_ENABLETEMPLATEHANDLE
		/// </summary>
		EnableTemplateHandle = 0x20,
		/// <summary>
		/// ACMFORMATCHOOSE_STYLEF_INITTOWFXSTRUCT
		/// </summary>
		InitToWfxStruct = 0x40,
		/// <summary>
		/// ACMFORMATCHOOSE_STYLEF_CONTEXTHELP
		/// </summary>
		ContextHelp = 0x80
	}
	/// <summary>
	/// ACMFORMATDETAILS
	/// http://msdn.microsoft.com/en-us/library/dd742913%28VS.85%29.aspx
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	internal struct AcmFormatDetails
	{
		/// <summary>
		/// DWORD cbStruct; 
		/// </summary>
		public int structSize;

		/// <summary>
		/// DWORD dwFormatIndex; 
		/// </summary>
		public int formatIndex;

		/// <summary>
		/// DWORD dwFormatTag; 
		/// </summary>
		public int formatTag;

		/// <summary>
		/// DWORD fdwSupport; 
		/// </summary>
		public AcmDriverDetailsSupportFlags supportFlags;

		/// <summary>
		/// LPWAVEFORMATEX pwfx; 
		/// </summary>    
		public IntPtr waveFormatPointer;

		/// <summary>
		/// DWORD cbwfx; 
		/// </summary>
		public int waveFormatByteSize;

		/// <summary>
		/// TCHAR szFormat[ACMFORMATDETAILS_FORMAT_CHARS];
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string formatDescription;

		/// <summary>
		/// ACMFORMATDETAILS_FORMAT_CHARS
		/// </summary>
		public const int FormatDescriptionChars = 128;
	}
	/// <summary>
	/// Format Enumeration Flags
	/// </summary>
	[Flags]
	public enum AcmFormatEnumFlags
	{
		/// <summary>
		/// None
		/// </summary>
		None = 0,
		/// <summary>
		/// ACM_FORMATENUMF_CONVERT
		/// The WAVEFORMATEX structure pointed to by the pwfx member of the ACMFORMATDETAILS structure is valid. The enumerator will only enumerate destination formats that can be converted from the given pwfx format. 
		/// </summary>
		Convert = 0x100000,
		/// <summary>
		/// ACM_FORMATENUMF_HARDWARE
		/// The enumerator should only enumerate formats that are supported as native input or output formats on one or more of the installed waveform-audio devices. This flag provides a way for an application to choose only formats native to an installed waveform-audio device. This flag must be used with one or both of the ACM_FORMATENUMF_INPUT and ACM_FORMATENUMF_OUTPUT flags. Specifying both ACM_FORMATENUMF_INPUT and ACM_FORMATENUMF_OUTPUT will enumerate only formats that can be opened for input or output. This is true regardless of whether this flag is specified. 
		/// </summary>
		Hardware = 0x400000,
		/// <summary>
		/// ACM_FORMATENUMF_INPUT
		/// Enumerator should enumerate only formats that are supported for input (recording). 
		/// </summary>
		Input = 0x800000,
		/// <summary>
		/// ACM_FORMATENUMF_NCHANNELS 
		/// The nChannels member of the WAVEFORMATEX structure pointed to by the pwfx member of the ACMFORMATDETAILS structure is valid. The enumerator will enumerate only a format that conforms to this attribute. 
		/// </summary>
		Channels = 0x20000,
		/// <summary>
		/// ACM_FORMATENUMF_NSAMPLESPERSEC
		/// The nSamplesPerSec member of the WAVEFORMATEX structure pointed to by the pwfx member of the ACMFORMATDETAILS structure is valid. The enumerator will enumerate only a format that conforms to this attribute. 
		/// </summary>
		SamplesPerSecond = 0x40000,
		/// <summary>
		/// ACM_FORMATENUMF_OUTPUT 
		/// Enumerator should enumerate only formats that are supported for output (playback). 
		/// </summary>
		Output = 0x1000000,
		/// <summary>
		/// ACM_FORMATENUMF_SUGGEST
		/// The WAVEFORMATEX structure pointed to by the pwfx member of the ACMFORMATDETAILS structure is valid. The enumerator will enumerate all suggested destination formats for the given pwfx format. This mechanism can be used instead of the acmFormatSuggest function to allow an application to choose the best suggested format for conversion. The dwFormatIndex member will always be set to zero on return. 
		/// </summary>
		Suggest = 0x200000,
		/// <summary>
		/// ACM_FORMATENUMF_WBITSPERSAMPLE
		/// The wBitsPerSample member of the WAVEFORMATEX structure pointed to by the pwfx member of the ACMFORMATDETAILS structure is valid. The enumerator will enumerate only a format that conforms to this attribute. 
		/// </summary>
		BitsPerSample = 0x80000,
		/// <summary>
		/// ACM_FORMATENUMF_WFORMATTAG
		/// The wFormatTag member of the WAVEFORMATEX structure pointed to by the pwfx member of the ACMFORMATDETAILS structure is valid. The enumerator will enumerate only a format that conforms to this attribute. The dwFormatTag member of the ACMFORMATDETAILS structure must be equal to the wFormatTag member. 
		/// </summary>
		FormatTag = 0x10000
	}
	[Flags]
	internal enum AcmFormatSuggestFlags
	{
		/// <summary>
		/// ACM_FORMATSUGGESTF_WFORMATTAG
		/// </summary>
		FormatTag = 0x10000,
		/// <summary>
		/// ACM_FORMATSUGGESTF_NCHANNELS
		/// </summary>
		Channels = 0x20000,
		/// <summary>
		/// ACM_FORMATSUGGESTF_NSAMPLESPERSEC
		/// </summary>
		SamplesPerSecond = 0x40000,
		/// <summary>
		/// ACM_FORMATSUGGESTF_WBITSPERSAMPLE
		/// </summary>
		BitsPerSample = 0x80000,
		/// <summary>
		/// ACM_FORMATSUGGESTF_TYPEMASK
		/// </summary>
		TypeMask = 0xFF0000
	}
	/// <summary>
	/// ACM Format Tag
	/// </summary>
	public class AcmFormatTag
	{
		private AcmFormatTagDetails formatTagDetails;

		/// <summary>
		/// Format Tag Index
		/// </summary>
		public int FormatTagIndex => formatTagDetails.formatTagIndex;

		/// <summary>
		/// Format Tag
		/// </summary>
		public WaveFormatEncoding FormatTag => (WaveFormatEncoding)(ushort)formatTagDetails.formatTag;

		/// <summary>
		/// Format Size
		/// </summary>
		public int FormatSize => formatTagDetails.formatSize;

		/// <summary>
		/// Support Flags
		/// </summary>
		public AcmDriverDetailsSupportFlags SupportFlags => formatTagDetails.supportFlags;

		/// <summary>
		/// Standard Formats Count
		/// </summary>
		public int StandardFormatsCount => formatTagDetails.standardFormatsCount;

		/// <summary>
		/// Format Description
		/// </summary>
		public string FormatDescription => formatTagDetails.formatDescription;

		internal AcmFormatTag(AcmFormatTagDetails formatTagDetails)
		{
			this.formatTagDetails = formatTagDetails;
		}
	}
	internal struct AcmFormatTagDetails
	{
		/// <summary>
		/// DWORD cbStruct; 
		/// </summary>
		public int structureSize;

		/// <summary>
		/// DWORD dwFormatTagIndex; 
		/// </summary>
		public int formatTagIndex;

		/// <summary>
		/// DWORD dwFormatTag; 
		/// </summary>
		public int formatTag;

		/// <summary>
		/// DWORD cbFormatSize; 
		/// </summary>
		public int formatSize;

		/// <summary>
		/// DWORD fdwSupport;
		/// </summary>
		public AcmDriverDetailsSupportFlags supportFlags;

		/// <summary>
		/// DWORD cStandardFormats; 
		/// </summary>
		public int standardFormatsCount;

		/// <summary>
		/// TCHAR szFormatTag[ACMFORMATTAGDETAILS_FORMATTAG_CHARS]; 
		/// </summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 48)]
		public string formatDescription;

		/// <summary>
		/// ACMFORMATTAGDETAILS_FORMATTAG_CHARS
		/// </summary>
		public const int FormatTagDescriptionChars = 48;
	}
	/// <summary>
	/// Interop definitions for Windows ACM (Audio Compression Manager) API
	/// </summary>
	internal class AcmInterop
	{
		public delegate bool AcmDriverEnumCallback(IntPtr hAcmDriverId, IntPtr instance, AcmDriverDetailsSupportFlags flags);

		public delegate bool AcmFormatEnumCallback(IntPtr hAcmDriverId, ref AcmFormatDetails formatDetails, IntPtr dwInstance, AcmDriverDetailsSupportFlags flags);

		public delegate bool AcmFormatTagEnumCallback(IntPtr hAcmDriverId, ref AcmFormatTagDetails formatTagDetails, IntPtr dwInstance, AcmDriverDetailsSupportFlags flags);

		/// <summary>
		/// http://msdn.microsoft.com/en-us/library/dd742910%28VS.85%29.aspx
		/// UINT ACMFORMATCHOOSEHOOKPROC acmFormatChooseHookProc(
		///   HWND hwnd,     
		///   UINT uMsg,     
		///   WPARAM wParam, 
		///   LPARAM lParam  
		/// </summary>        
		public delegate bool AcmFormatChooseHookProc(IntPtr windowHandle, int message, IntPtr wParam, IntPtr lParam);

		[DllImport("msacm32.dll")]
		public static extern MmResult acmDriverAdd(out IntPtr driverHandle, IntPtr driverModule, IntPtr driverFunctionAddress, int priority, AcmDriverAddFlags flags);

		[DllImport("msacm32.dll")]
		public static extern MmResult acmDriverRemove(IntPtr driverHandle, int removeFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmDriverClose(IntPtr hAcmDriver, int closeFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmDriverEnum(AcmDriverEnumCallback fnCallback, IntPtr dwInstance, AcmDriverEnumFlags flags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmDriverDetails(IntPtr hAcmDriver, ref AcmDriverDetails driverDetails, int reserved);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmDriverOpen(out IntPtr pAcmDriver, IntPtr hAcmDriverId, int openFlags);

		[DllImport("Msacm32.dll", EntryPoint = "acmFormatChooseW")]
		public static extern MmResult acmFormatChoose(ref AcmFormatChoose formatChoose);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmFormatEnum(IntPtr hAcmDriver, ref AcmFormatDetails formatDetails, AcmFormatEnumCallback callback, IntPtr instance, AcmFormatEnumFlags flags);

		[DllImport("Msacm32.dll", EntryPoint = "acmFormatSuggest")]
		public static extern MmResult acmFormatSuggest2(IntPtr hAcmDriver, IntPtr sourceFormatPointer, IntPtr destFormatPointer, int sizeDestFormat, AcmFormatSuggestFlags suggestFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmFormatTagEnum(IntPtr hAcmDriver, ref AcmFormatTagDetails formatTagDetails, AcmFormatTagEnumCallback callback, IntPtr instance, int reserved);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmMetrics(IntPtr hAcmObject, AcmMetrics metric, out int output);

		/// <summary>
		/// A version with pointers for troubleshooting
		/// </summary>
		[DllImport("Msacm32.dll", EntryPoint = "acmStreamOpen")]
		public static extern MmResult acmStreamOpen2(out IntPtr hAcmStream, IntPtr hAcmDriver, IntPtr sourceFormatPointer, IntPtr destFormatPointer, [In] WaveFilter waveFilter, IntPtr callback, IntPtr instance, AcmStreamOpenFlags openFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmStreamClose(IntPtr hAcmStream, int closeFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmStreamConvert(IntPtr hAcmStream, [In][Out] AcmStreamHeaderStruct streamHeader, AcmStreamConvertFlags streamConvertFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmStreamPrepareHeader(IntPtr hAcmStream, [In][Out] AcmStreamHeaderStruct streamHeader, int prepareFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmStreamReset(IntPtr hAcmStream, int resetFlags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmStreamSize(IntPtr hAcmStream, int inputBufferSize, out int outputBufferSize, AcmStreamSizeFlags flags);

		[DllImport("Msacm32.dll")]
		public static extern MmResult acmStreamUnprepareHeader(IntPtr hAcmStream, [In][Out] AcmStreamHeaderStruct streamHeader, int flags);
	}
	/// <summary>
	/// AcmStream encapsulates an Audio Compression Manager Stream
	/// used to convert audio from one format to another
	/// </summary>
	public class AcmStream : IDisposable
	{
		private IntPtr streamHandle;

		private IntPtr driverHandle;

		private AcmStreamHeader streamHeader;

		private readonly WaveFormat sourceFormat;

		/// <summary>
		/// Returns the Source Buffer. Fill this with data prior to calling convert
		/// </summary>
		public byte[] SourceBuffer => streamHeader.SourceBuffer;

		/// <summary>
		/// Returns the Destination buffer. This will contain the converted data
		/// after a successful call to Convert
		/// </summary>
		public byte[] DestBuffer => streamHeader.DestBuffer;

		/// <summary>
		/// Creates a new ACM stream to convert one format to another. Note that
		/// not all conversions can be done in one step
		/// </summary>
		/// <param name="sourceFormat">The source audio format</param>
		/// <param name="destFormat">The destination audio format</param>
		public AcmStream(WaveFormat sourceFormat, WaveFormat destFormat)
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				streamHandle = IntPtr.Zero;
				this.sourceFormat = sourceFormat;
				int num = Math.Max(65536, sourceFormat.AverageBytesPerSecond);
				num -= num % sourceFormat.BlockAlign;
				IntPtr intPtr = WaveFormat.MarshalToPtr(sourceFormat);
				IntPtr intPtr2 = WaveFormat.MarshalToPtr(destFormat);
				try
				{
					MmException.Try(AcmInterop.acmStreamOpen2(out streamHandle, IntPtr.Zero, intPtr, intPtr2, null, IntPtr.Zero, IntPtr.Zero, AcmStreamOpenFlags.NonRealTime), "acmStreamOpen");
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
					Marshal.FreeHGlobal(intPtr2);
				}
				int destBufferLength = SourceToDest(num);
				streamHeader = new AcmStreamHeader(streamHandle, num, destBufferLength);
				driverHandle = IntPtr.Zero;
			}
			catch
			{
				Dispose();
				throw;
			}
		}

		/// <summary>
		/// Creates a new ACM stream to convert one format to another, using a 
		/// specified driver identifier and wave filter
		/// </summary>
		/// <param name="driverId">the driver identifier</param>
		/// <param name="sourceFormat">the source format</param>
		/// <param name="waveFilter">the wave filter</param>
		public AcmStream(IntPtr driverId, WaveFormat sourceFormat, WaveFilter waveFilter)
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = Math.Max(16384, sourceFormat.AverageBytesPerSecond);
			this.sourceFormat = sourceFormat;
			num -= num % sourceFormat.BlockAlign;
			MmException.Try(AcmInterop.acmDriverOpen(out driverHandle, driverId, 0), "acmDriverOpen");
			IntPtr intPtr = WaveFormat.MarshalToPtr(sourceFormat);
			try
			{
				MmException.Try(AcmInterop.acmStreamOpen2(out streamHandle, driverHandle, intPtr, intPtr, waveFilter, IntPtr.Zero, IntPtr.Zero, AcmStreamOpenFlags.NonRealTime), "acmStreamOpen");
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			streamHeader = new AcmStreamHeader(streamHandle, num, SourceToDest(num));
		}

		/// <summary>
		/// Returns the number of output bytes for a given number of input bytes
		/// </summary>
		/// <param name="source">Number of input bytes</param>
		/// <returns>Number of output bytes</returns>
		public int SourceToDest(int source)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (source == 0)
			{
				return 0;
			}
			MmException.Try(AcmInterop.acmStreamSize(streamHandle, source, out var outputBufferSize, AcmStreamSizeFlags.Source), "acmStreamSize");
			return outputBufferSize;
		}

		/// <summary>
		/// Returns the number of source bytes for a given number of destination bytes
		/// </summary>
		/// <param name="dest">Number of destination bytes</param>
		/// <returns>Number of source bytes</returns>
		public int DestToSource(int dest)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (dest == 0)
			{
				return 0;
			}
			MmException.Try(AcmInterop.acmStreamSize(streamHandle, dest, out var outputBufferSize, AcmStreamSizeFlags.Destination), "acmStreamSize");
			return outputBufferSize;
		}

		/// <summary>
		/// Suggests an appropriate PCM format that the compressed format can be converted
		/// to in one step
		/// </summary>
		/// <param name="compressedFormat">The compressed format</param>
		/// <returns>The PCM format</returns>
		public static WaveFormat SuggestPcmFormat(WaveFormat compressedFormat)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			WaveFormat val = new WaveFormat(compressedFormat.SampleRate, 16, compressedFormat.Channels);
			IntPtr intPtr = WaveFormat.MarshalToPtr(val);
			IntPtr intPtr2 = WaveFormat.MarshalToPtr(compressedFormat);
			try
			{
				MmResult val2 = AcmInterop.acmFormatSuggest2(IntPtr.Zero, intPtr2, intPtr, Marshal.SizeOf<WaveFormat>(val), AcmFormatSuggestFlags.FormatTag);
				val = WaveFormat.MarshalFromPtr(intPtr);
				MmException.Try(val2, "acmFormatSuggest");
				return val;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				Marshal.FreeHGlobal(intPtr2);
			}
		}

		/// <summary>
		/// Report that we have repositioned in the source stream
		/// </summary>
		public void Reposition()
		{
			streamHeader.Reposition();
		}

		/// <summary>
		/// Converts the contents of the SourceBuffer into the DestinationBuffer
		/// </summary>
		/// <param name="bytesToConvert">The number of bytes in the SourceBuffer
		/// that need to be converted</param>
		/// <param name="sourceBytesConverted">The number of source bytes actually converted</param>
		/// <returns>The number of converted bytes in the DestinationBuffer</returns>
		public int Convert(int bytesToConvert, out int sourceBytesConverted)
		{
			if (bytesToConvert % sourceFormat.BlockAlign != 0)
			{
				bytesToConvert -= bytesToConvert % sourceFormat.BlockAlign;
			}
			return streamHeader.Convert(bytesToConvert, out sourceBytesConverted);
		}

		/// <summary>
		/// Converts the contents of the SourceBuffer into the DestinationBuffer
		/// </summary>
		/// <param name="bytesToConvert">The number of bytes in the SourceBuffer
		/// that need to be converted</param>
		/// <returns>The number of converted bytes in the DestinationBuffer</returns>
		[Obsolete("Call the version returning sourceBytesConverted instead")]
		public int Convert(int bytesToConvert)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			int result = Convert(bytesToConvert, out var sourceBytesConverted);
			if (sourceBytesConverted != bytesToConvert)
			{
				throw new MmException((MmResult)8, "AcmStreamHeader.Convert didn't convert everything");
			}
			return result;
		}

		/// <summary>
		/// Frees resources associated with this ACM Stream
		/// </summary>
		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Frees resources associated with this ACM Stream
		/// </summary>
		protected virtual void Dispose(bool disposing)
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			if (disposing && streamHeader != null)
			{
				streamHeader.Dispose();
				streamHeader = null;
			}
			if (streamHandle != IntPtr.Zero)
			{
				MmResult val = AcmInterop.acmStreamClose(streamHandle, 0);
				streamHandle = IntPtr.Zero;
				if ((int)val != 0)
				{
					throw new MmException(val, "acmStreamClose");
				}
			}
			if (driverHandle != IntPtr.Zero)
			{
				AcmInterop.acmDriverClose(driverHandle, 0);
				driverHandle = IntPtr.Zero;
			}
		}

		/// <summary>
		/// Frees resources associated with this ACM Stream
		/// </summary>
		~AcmStream()
		{
			Dispose(disposing: false);
		}
	}
	internal class AcmStreamHeader : IDisposable
	{
		private AcmStreamHeaderStruct streamHeader;

		private GCHandle hSourceBuffer;

		private GCHandle hDestBuffer;

		private IntPtr streamHandle;

		private bool firstTime;

		private bool disposed;

		public byte[] SourceBuffer { get; private set; }

		public byte[] DestBuffer { get; private set; }

		public AcmStreamHeader(IntPtr streamHandle, int sourceBufferLength, int destBufferLength)
		{
			streamHeader = new AcmStreamHeaderStruct();
			SourceBuffer = new byte[sourceBufferLength];
			hSourceBuffer = GCHandle.Alloc(SourceBuffer, GCHandleType.Pinned);
			DestBuffer = new byte[destBufferLength];
			hDestBuffer = GCHandle.Alloc(DestBuffer, GCHandleType.Pinned);
			this.streamHandle = streamHandle;
			firstTime = true;
		}

		private void Prepare()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			streamHeader.cbStruct = Marshal.SizeOf(streamHeader);
			streamHeader.sourceBufferLength = SourceBuffer.Length;
			streamHeader.sourceBufferPointer = hSourceBuffer.AddrOfPinnedObject();
			streamHeader.destBufferLength = DestBuffer.Length;
			streamHeader.destBufferPointer = hDestBuffer.AddrOfPinnedObject();
			MmException.Try(AcmInterop.acmStreamPrepareHeader(streamHandle, streamHeader, 0), "acmStreamPrepareHeader");
		}

		private void Unprepare()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			streamHeader.sourceBufferLength = SourceBuffer.Length;
			streamHeader.sourceBufferPointer = hSourceBuffer.AddrOfPinnedObject();
			streamHeader.destBufferLength = DestBuffer.Length;
			streamHeader.destBufferPointer = hDestBuffer.AddrOfPinnedObject();
			MmResult val = AcmInterop.acmStreamUnprepareHeader(streamHandle, streamHeader, 0);
			if ((int)val != 0)
			{
				throw new MmException(val, "acmStreamUnprepareHeader");
			}
		}

		public void Reposition()
		{
			firstTime = true;
		}

		public int Convert(int bytesToConvert, out int sourceBytesConverted)
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			Prepare();
			try
			{
				streamHeader.sourceBufferLength = bytesToConvert;
				streamHeader.sourceBufferLengthUsed = bytesToConvert;
				AcmStreamConvertFlags streamConvertFlags = (firstTime ? (AcmStreamConvertFlags.BlockAlign | AcmStreamConvertFlags.Start) : AcmStreamConvertFlags.BlockAlign);
				MmException.Try(AcmInterop.acmStreamConvert(streamHandle, streamHeader, streamConvertFlags), "acmStreamConvert");
				firstTime = false;
				sourceBytesConverted = streamHeader.sourceBufferLengthUsed;
			}
			finally
			{
				Unprepare();
			}
			return streamHeader.destBufferLengthUsed;
		}

		public void Dispose()
		{
			GC.SuppressFinalize(this);
			Dispose(disposing: true);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposed)
			{
				SourceBuffer = null;
				DestBuffer = null;
				hSourceBuffer.Free();
				hDestBuffer.Free();
			}
			disposed = true;
		}

		~AcmStreamHeader()
		{
			Dispose(disposing: false);
		}
	}
	[Flags]
	internal enum AcmStreamHeaderStatusFlags
	{
		/// <summary>
		/// ACMSTREAMHEADER_STATUSF_DONE
		/// </summary>
		Done = 0x10000,
		/// <summary>
		/// ACMSTREAMHEADER_STATUSF_PREPARED
		/// </summary>
		Prepared = 0x20000,
		/// <summary>
		/// ACMSTREAMHEADER_STATUSF_INQUEUE
		/// </summary>
		InQueue = 0x100000
	}
	/// <summary>
	/// Interop structure for ACM stream headers.
	/// ACMSTREAMHEADER 
	/// http://msdn.microsoft.com/en-us/library/dd742926%28VS.85%29.aspx
	/// </summary>    
	[StructLayout(LayoutKind.Sequential, Size = 128)]
	internal class AcmStreamHeaderStruct
	{
		public int cbStruct;

		public AcmStreamHeaderStatusFlags fdwStatus;

		public IntPtr userData;

		public IntPtr sourceBufferPointer;

		public int sourceBufferLength;

		public int sourceBufferLengthUsed;

		public IntPtr sourceUserData;

		public IntPtr destBufferPointer;

		public int destBufferLength;

		public int destBufferLengthUsed;

		public IntPtr destUserData;
	}
	[Flags]
	internal enum AcmStreamOpenFlags
	{
		/// <summary>
		/// ACM_STREAMOPENF_QUERY, ACM will be queried to determine whether it supports the given conversion. A conversion stream will not be opened, and no handle will be returned in the phas parameter. 
		/// </summary>
		Query = 1,
		/// <summary>
		/// ACM_STREAMOPENF_ASYNC, Stream conversion should be performed asynchronously. If this flag is specified, the application can use a callback function to be notified when the conversion stream is opened and closed and after each buffer is converted. In addition to using a callback function, an application can examine the fdwStatus member of the ACMSTREAMHEADER structure for the ACMSTREAMHEADER_STATUSF_DONE flag. 
		/// </summary>
		Async = 2,
		/// <summary>
		/// ACM_STREAMOPENF_NONREALTIME, ACM will not consider time constraints when converting the data. By default, the driver will attempt to convert the data in real time. For some formats, specifying this flag might improve the audio quality or other characteristics.
		/// </summary>
		NonRealTime = 4,
		/// <summary>
		/// CALLBACK_TYPEMASK, callback type mask
		/// </summary>
		CallbackTypeMask = 0x70000,
		/// <summary>
		/// CALLBACK_NULL, no callback
		/// </summary>
		CallbackNull = 0,
		/// <summary>
		/// CALLBACK_WINDOW, dwCallback is a HWND
		/// </summary>
		CallbackWindow = 0x10000,
		/// <summary>
		/// CALLBACK_TASK, dwCallback is a HTASK
		/// </summary>
		CallbackTask = 0x20000,
		/// <summary>
		/// CALLBACK_FUNCTION, dwCallback is a FARPROC
		/// </summary>
		CallbackFunction = 0x30000,
		/// <summary>
		/// CALLBACK_THREAD, thread ID replaces 16 bit task
		/// </summary>
		CallbackThread = CallbackTask,
		/// <summary>
		/// CALLBACK_EVENT, dwCallback is an EVENT Handle
		/// </summary>
		CallbackEvent = 0x50000
	}
	internal enum AcmStreamSizeFlags
	{
		/// <summary>
		/// ACM_STREAMSIZEF_SOURCE
		/// </summary>
		Source,
		/// <summary>
		/// ACM_STREAMSIZEF_DESTINATION
		/// </summary>
		Destination
	}
	/// <summary>
	/// Summary description for WaveFilter.
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	public class WaveFilter
	{
		/// <summary>
		/// cbStruct
		/// </summary>
		public int StructureSize = Marshal.SizeOf(typeof(WaveFilter));

		/// <summary>
		/// dwFilterTag
		/// </summary>
		public int FilterTag;

		/// <summary>
		/// fdwFilter
		/// </summary>
		public int Filter;

		/// <summary>
		/// reserved
		/// </summary>
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
		public int[] Reserved;
	}
}
