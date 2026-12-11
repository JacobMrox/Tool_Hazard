using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using NAudio.Dmo;
using NAudio.Dsp;
using NAudio.FileFormats.Wav;
using NAudio.Utils;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

[module: UnverifiableCode]
namespace NAudio
{
	/// <summary>
	/// Manufacturer codes from mmreg.h
	/// </summary>
	public enum Manufacturers
	{
		/// <summary>Microsoft Corporation</summary>
		Microsoft = 1,
		/// <summary>Creative Labs, Inc</summary>
		Creative = 2,
		/// <summary>Media Vision, Inc.</summary>
		Mediavision = 3,
		/// <summary>Fujitsu Corp.</summary>
		Fujitsu = 4,
		/// <summary>Artisoft, Inc.</summary>
		Artisoft = 20,
		/// <summary>Turtle Beach, Inc.</summary>
		TurtleBeach = 21,
		/// <summary>IBM Corporation</summary>
		Ibm = 22,
		/// <summary>Vocaltec LTD.</summary>
		Vocaltec = 23,
		/// <summary>Roland</summary>
		Roland = 24,
		/// <summary>DSP Solutions, Inc.</summary>
		DspSolutions = 25,
		/// <summary>NEC</summary>
		Nec = 26,
		/// <summary>ATI</summary>
		Ati = 27,
		/// <summary>Wang Laboratories, Inc</summary>
		Wanglabs = 28,
		/// <summary>Tandy Corporation</summary>
		Tandy = 29,
		/// <summary>Voyetra</summary>
		Voyetra = 30,
		/// <summary>Antex Electronics Corporation</summary>
		Antex = 31,
		/// <summary>ICL Personal Systems</summary>
		IclPS = 32,
		/// <summary>Intel Corporation</summary>
		Intel = 33,
		/// <summary>Advanced Gravis</summary>
		Gravis = 34,
		/// <summary>Video Associates Labs, Inc.</summary>
		Val = 35,
		/// <summary>InterActive Inc</summary>
		Interactive = 36,
		/// <summary>Yamaha Corporation of America</summary>
		Yamaha = 37,
		/// <summary>Everex Systems, Inc</summary>
		Everex = 38,
		/// <summary>Echo Speech Corporation</summary>
		Echo = 39,
		/// <summary>Sierra Semiconductor Corp</summary>
		Sierra = 40,
		/// <summary>Computer Aided Technologies</summary>
		Cat = 41,
		/// <summary>APPS Software International</summary>
		Apps = 42,
		/// <summary>DSP Group, Inc</summary>
		DspGroup = 43,
		/// <summary>microEngineering Labs</summary>
		Melabs = 44,
		/// <summary>Computer Friends, Inc.</summary>
		ComputerFriends = 45,
		/// <summary>ESS Technology</summary>
		Ess = 46,
		/// <summary>Audio, Inc.</summary>
		Audiofile = 47,
		/// <summary>Motorola, Inc.</summary>
		Motorola = 48,
		/// <summary>Canopus, co., Ltd.</summary>
		Canopus = 49,
		/// <summary>Seiko Epson Corporation</summary>
		Epson = 50,
		/// <summary>Truevision</summary>
		Truevision = 51,
		/// <summary>Aztech Labs, Inc.</summary>
		Aztech = 52,
		/// <summary>Videologic</summary>
		Videologic = 53,
		/// <summary>SCALACS</summary>
		Scalacs = 54,
		/// <summary>Korg Inc.</summary>
		Korg = 55,
		/// <summary>Audio Processing Technology</summary>
		Apt = 56,
		/// <summary>Integrated Circuit Systems, Inc.</summary>
		Ics = 57,
		/// <summary>Iterated Systems, Inc.</summary>
		Iteratedsys = 58,
		/// <summary>Metheus</summary>
		Metheus = 59,
		/// <summary>Logitech, Inc.</summary>
		Logitech = 60,
		/// <summary>Winnov, Inc.</summary>
		Winnov = 61,
		/// <summary>NCR Corporation</summary>
		Ncr = 62,
		/// <summary>EXAN</summary>
		Exan = 63,
		/// <summary>AST Research Inc.</summary>
		Ast = 64,
		/// <summary>Willow Pond Corporation</summary>
		Willowpond = 65,
		/// <summary>Sonic Foundry</summary>
		Sonicfoundry = 66,
		/// <summary>Vitec Multimedia</summary>
		Vitec = 67,
		/// <summary>MOSCOM Corporation</summary>
		Moscom = 68,
		/// <summary>Silicon Soft, Inc.</summary>
		Siliconsoft = 69,
		/// <summary>Supermac</summary>
		Supermac = 73,
		/// <summary>Audio Processing Technology</summary>
		Audiopt = 74,
		/// <summary>Speech Compression</summary>
		Speechcomp = 76,
		/// <summary>Ahead, Inc.</summary>
		Ahead = 77,
		/// <summary>Dolby Laboratories</summary>
		Dolby = 78,
		/// <summary>OKI</summary>
		Oki = 79,
		/// <summary>AuraVision Corporation</summary>
		Auravision = 80,
		/// <summary>Ing C. Olivetti &amp; C., S.p.A.</summary>
		Olivetti = 81,
		/// <summary>I/O Magic Corporation</summary>
		Iomagic = 82,
		/// <summary>Matsushita Electric Industrial Co., LTD.</summary>
		Matsushita = 83,
		/// <summary>Control Resources Limited</summary>
		Controlres = 84,
		/// <summary>Xebec Multimedia Solutions Limited</summary>
		Xebec = 85,
		/// <summary>New Media Corporation</summary>
		Newmedia = 86,
		/// <summary>Natural MicroSystems</summary>
		Nms = 87,
		/// <summary>Lyrrus Inc.</summary>
		Lyrrus = 88,
		/// <summary>Compusic</summary>
		Compusic = 89,
		/// <summary>OPTi Computers Inc.</summary>
		Opti = 90,
		/// <summary>Adlib Accessories Inc.</summary>
		Adlacc = 91,
		/// <summary>Compaq Computer Corp.</summary>
		Compaq = 92,
		/// <summary>Dialogic Corporation</summary>
		Dialogic = 93,
		/// <summary>InSoft, Inc.</summary>
		Insoft = 94,
		/// <summary>M.P. Technologies, Inc.</summary>
		Mptus = 95,
		/// <summary>Weitek</summary>
		Weitek = 96,
		/// <summary>Lernout &amp; Hauspie</summary>
		LernoutAndHauspie = 97,
		/// <summary>Quanta Computer Inc.</summary>
		Qciar = 98,
		/// <summary>Apple Computer, Inc.</summary>
		Apple = 99,
		/// <summary>Digital Equipment Corporation</summary>
		Digital = 100,
		/// <summary>Mark of the Unicorn</summary>
		Motu = 101,
		/// <summary>Workbit Corporation</summary>
		Workbit = 102,
		/// <summary>Ositech Communications Inc.</summary>
		Ositech = 103,
		/// <summary>miro Computer Products AG</summary>
		Miro = 104,
		/// <summary>Cirrus Logic</summary>
		Cirruslogic = 105,
		/// <summary>ISOLUTION  B.V.</summary>
		Isolution = 106,
		/// <summary>Horizons Technology, Inc</summary>
		Horizons = 107,
		/// <summary>Computer Concepts Ltd</summary>
		Concepts = 108,
		/// <summary>Voice Technologies Group, Inc.</summary>
		Vtg = 109,
		/// <summary>Radius</summary>
		Radius = 110,
		/// <summary>Rockwell International</summary>
		Rockwell = 111,
		/// <summary>Co. XYZ for testing</summary>
		Xyz = 112,
		/// <summary>Opcode Systems</summary>
		Opcode = 113,
		/// <summary>Voxware Inc</summary>
		Voxware = 114,
		/// <summary>Northern Telecom Limited</summary>
		NorthernTelecom = 115,
		/// <summary>APICOM</summary>
		Apicom = 116,
		/// <summary>Grande Software</summary>
		Grande = 117,
		/// <summary>ADDX</summary>
		Addx = 118,
		/// <summary>Wildcat Canyon Software</summary>
		Wildcat = 119,
		/// <summary>Rhetorex Inc</summary>
		Rhetorex = 120,
		/// <summary>Brooktree Corporation</summary>
		Brooktree = 121,
		/// <summary>ENSONIQ Corporation</summary>
		Ensoniq = 125,
		/// <summary>FAST Multimedia AG</summary>
		Fast = 126,
		/// <summary>NVidia Corporation</summary>
		Nvidia = 127,
		/// <summary>OKSORI Co., Ltd.</summary>
		Oksori = 128,
		/// <summary>DiAcoustics, Inc.</summary>
		Diacoustics = 129,
		/// <summary>Gulbransen, Inc.</summary>
		Gulbransen = 130,
		/// <summary>Kay Elemetrics, Inc.</summary>
		KayElemetrics = 131,
		/// <summary>Crystal Semiconductor Corporation</summary>
		Crystal = 132,
		/// <summary>Splash Studios</summary>
		SplashStudios = 133,
		/// <summary>Quarterdeck Corporation</summary>
		Quarterdeck = 134,
		/// <summary>TDK Corporation</summary>
		Tdk = 135,
		/// <summary>Digital Audio Labs, Inc.</summary>
		DigitalAudioLabs = 136,
		/// <summary>Seer Systems, Inc.</summary>
		Seersys = 137,
		/// <summary>PictureTel Corporation</summary>
		Picturetel = 138,
		/// <summary>AT&amp;T Microelectronics</summary>
		AttMicroelectronics = 139,
		/// <summary>Osprey Technologies, Inc.</summary>
		Osprey = 140,
		/// <summary>Mediatrix Peripherals</summary>
		Mediatrix = 141,
		/// <summary>SounDesignS M.C.S. Ltd.</summary>
		Soundesigns = 142,
		/// <summary>A.L. Digital Ltd.</summary>
		Aldigital = 143,
		/// <summary>Spectrum Signal Processing, Inc.</summary>
		SpectrumSignalProcessing = 144,
		/// <summary>Electronic Courseware Systems, Inc.</summary>
		Ecs = 145,
		/// <summary>AMD</summary>
		Amd = 146,
		/// <summary>Core Dynamics</summary>
		Coredynamics = 147,
		/// <summary>CANAM Computers</summary>
		Canam = 148,
		/// <summary>Softsound, Ltd.</summary>
		Softsound = 149,
		/// <summary>Norris Communications, Inc.</summary>
		Norris = 150,
		/// <summary>Danka Data Devices</summary>
		Ddd = 151,
		/// <summary>EuPhonics</summary>
		Euphonics = 152,
		/// <summary>Precept Software, Inc.</summary>
		Precept = 153,
		/// <summary>Crystal Net Corporation</summary>
		CrystalNet = 154,
		/// <summary>Chromatic Research, Inc</summary>
		Chromatic = 155,
		/// <summary>Voice Information Systems, Inc</summary>
		Voiceinfo = 156,
		/// <summary>Vienna Systems</summary>
		Viennasys = 157,
		/// <summary>Connectix Corporation</summary>
		Connectix = 158,
		/// <summary>Gadget Labs LLC</summary>
		Gadgetlabs = 159,
		/// <summary>Frontier Design Group LLC</summary>
		Frontier = 160,
		/// <summary>Viona Development GmbH</summary>
		Viona = 161,
		/// <summary>Casio Computer Co., LTD</summary>
		Casio = 162,
		/// <summary>Diamond Multimedia</summary>
		Diamondmm = 163,
		/// <summary>S3</summary>
		S3 = 164,
		/// <summary>Fraunhofer</summary>
		FraunhoferIis = 172
	}
	/// <summary>
	/// Summary description for MmException.
	/// </summary>
	public class MmException : Exception
	{
		/// <summary>
		/// Returns the Windows API result
		/// </summary>
		public MmResult Result { get; }

		/// <summary>
		/// The function being called
		/// </summary>
		public string Function { get; }

		/// <summary>
		/// Creates a new MmException
		/// </summary>
		/// <param name="result">The result returned by the Windows API call</param>
		/// <param name="function">The name of the Windows API that failed</param>
		public MmException(MmResult result, string function)
			: base(ErrorMessage(result, function))
		{
			Result = result;
			Function = function;
		}

		private static string ErrorMessage(MmResult result, string function)
		{
			return $"{result} calling {function}";
		}

		/// <summary>
		/// Helper function to automatically raise an exception on failure
		/// </summary>
		/// <param name="result">The result of the API call</param>
		/// <param name="function">The API function name</param>
		public static void Try(MmResult result, string function)
		{
			if (result != MmResult.NoError)
			{
				throw new MmException(result, function);
			}
		}
	}
	/// <summary>
	/// Windows multimedia error codes from mmsystem.h.
	/// </summary>
	public enum MmResult
	{
		/// <summary>no error, MMSYSERR_NOERROR</summary>
		NoError = 0,
		/// <summary>unspecified error, MMSYSERR_ERROR</summary>
		UnspecifiedError = 1,
		/// <summary>device ID out of range, MMSYSERR_BADDEVICEID</summary>
		BadDeviceId = 2,
		/// <summary>driver failed enable, MMSYSERR_NOTENABLED</summary>
		NotEnabled = 3,
		/// <summary>device already allocated, MMSYSERR_ALLOCATED</summary>
		AlreadyAllocated = 4,
		/// <summary>device handle is invalid, MMSYSERR_INVALHANDLE</summary>
		InvalidHandle = 5,
		/// <summary>no device driver present, MMSYSERR_NODRIVER</summary>
		NoDriver = 6,
		/// <summary>memory allocation error, MMSYSERR_NOMEM</summary>
		MemoryAllocationError = 7,
		/// <summary>function isn't supported, MMSYSERR_NOTSUPPORTED</summary>
		NotSupported = 8,
		/// <summary>error value out of range, MMSYSERR_BADERRNUM</summary>
		BadErrorNumber = 9,
		/// <summary>invalid flag passed, MMSYSERR_INVALFLAG</summary>
		InvalidFlag = 10,
		/// <summary>invalid parameter passed, MMSYSERR_INVALPARAM</summary>
		InvalidParameter = 11,
		/// <summary>handle being used simultaneously on another thread (eg callback),MMSYSERR_HANDLEBUSY</summary>
		HandleBusy = 12,
		/// <summary>specified alias not found, MMSYSERR_INVALIDALIAS</summary>
		InvalidAlias = 13,
		/// <summary>bad registry database, MMSYSERR_BADDB</summary>
		BadRegistryDatabase = 14,
		/// <summary>registry key not found, MMSYSERR_KEYNOTFOUND</summary>
		RegistryKeyNotFound = 15,
		/// <summary>registry read error, MMSYSERR_READERROR</summary>
		RegistryReadError = 16,
		/// <summary>registry write error, MMSYSERR_WRITEERROR</summary>
		RegistryWriteError = 17,
		/// <summary>registry delete error, MMSYSERR_DELETEERROR</summary>
		RegistryDeleteError = 18,
		/// <summary>registry value not found, MMSYSERR_VALNOTFOUND</summary>
		RegistryValueNotFound = 19,
		/// <summary>driver does not call DriverCallback, MMSYSERR_NODRIVERCB</summary>
		NoDriverCallback = 20,
		/// <summary>more data to be returned, MMSYSERR_MOREDATA</summary>
		MoreData = 21,
		/// <summary>unsupported wave format, WAVERR_BADFORMAT</summary>
		WaveBadFormat = 32,
		/// <summary>still something playing, WAVERR_STILLPLAYING</summary>
		WaveStillPlaying = 33,
		/// <summary>header not prepared, WAVERR_UNPREPARED</summary>
		WaveHeaderUnprepared = 34,
		/// <summary>device is synchronous, WAVERR_SYNC</summary>
		WaveSync = 35,
		/// <summary>Conversion not possible (ACMERR_NOTPOSSIBLE)</summary>
		AcmNotPossible = 512,
		/// <summary>Busy (ACMERR_BUSY)</summary>
		AcmBusy = 513,
		/// <summary>Header Unprepared (ACMERR_UNPREPARED)</summary>
		AcmHeaderUnprepared = 514,
		/// <summary>Cancelled (ACMERR_CANCELED)</summary>
		AcmCancelled = 515,
		/// <summary>invalid line (MIXERR_INVALLINE)</summary>
		MixerInvalidLine = 1024,
		/// <summary>invalid control (MIXERR_INVALCONTROL)</summary>
		MixerInvalidControl = 1025,
		/// <summary>invalid value (MIXERR_INVALVALUE)</summary>
		MixerInvalidValue = 1026
	}
}
namespace NAudio.CoreAudioApi
{
	/// <summary>
	/// Represents state of a capture device
	/// </summary>
	public enum CaptureState
	{
		/// <summary>
		/// Not recording
		/// </summary>
		Stopped,
		/// <summary>
		/// Beginning to record
		/// </summary>
		Starting,
		/// <summary>
		/// Recording in progress
		/// </summary>
		Capturing,
		/// <summary>
		/// Requesting stop
		/// </summary>
		Stopping
	}
}
namespace NAudio.Dmo
{
	/// <summary>
	/// Audio Media Subtypes
	/// </summary>
	public class AudioMediaSubtypes
	{
		/// <summary>
		/// PCM
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_PCM = new Guid("00000001-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// PCM Audio obsolete
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_PCMAudioObsolete = new Guid("e436eb8a-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// MPEG1 Packet
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_MPEG1Packet = new Guid("e436eb80-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// MPEG1 Payload
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_MPEG1Payload = new Guid("e436eb81-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// MPEG2 Audio
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_MPEG2_AUDIO = new Guid("e06d802b-db46-11cf-b4d1-00805f6cbbea");

		/// <summary>
		/// DVD audio data
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_DVD_LPCM_AUDIO = new Guid("e06d8032-db46-11cf-b4d1-00805f6cbbea");

		/// <summary>
		/// DRM Audio
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_DRM_Audio = new Guid("00000009-0000-0010-8000-00aa00389b71");

		/// <summary>
		/// IEEE Float
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_IEEE_FLOAT = new Guid("00000003-0000-0010-8000-00aa00389b71");

		/// <summary>
		/// Dolby AC3
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_DOLBY_AC3 = new Guid("e06d802c-db46-11cf-b4d1-00805f6cbbea");

		/// <summary>
		/// Dolby AC3 SPDIF
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_DOLBY_AC3_SPDIF = new Guid("00000092-0000-0010-8000-00aa00389b71");

		/// <summary>
		/// RAW Sport
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RAW_SPORT = new Guid("00000240-0000-0010-8000-00aa00389b71");

		/// <summary>
		/// SPDIF TAG 241h
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_SPDIF_TAG_241h = new Guid("00000241-0000-0010-8000-00aa00389b71");

		/// <summary>
		/// I420
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_I420 = new Guid("30323449-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// IYUV
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_IYUV = new Guid("56555949-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// RGB1
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RGB1 = new Guid("e436eb78-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// RGB24
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RGB24 = new Guid("e436eb7d-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// RGB32
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RGB32 = new Guid("e436eb7e-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// RGB4
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RGB4 = new Guid("e436eb79-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// RGB555
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RGB555 = new Guid("e436eb7c-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// RGB565
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RGB565 = new Guid("e436eb7b-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// RGB8
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_RGB8 = new Guid("e436eb7a-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// UYVY
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_UYVY = new Guid("59565955-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// Video Image
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_VIDEOIMAGE = new Guid("1d4a45f2-e5f6-4b44-8388-f0ae5c0e0c37");

		/// <summary>
		/// YUY2
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_YUY2 = new Guid("32595559-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// YV12
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_YV12 = new Guid("31313259-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// YVU9
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_YVU9 = new Guid("39555659-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// YVYU
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_YVYU = new Guid("55595659-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// MPEG2 Video
		/// </summary>
		public static readonly Guid WMFORMAT_MPEG2Video = new Guid("e06d80e3-db46-11cf-b4d1-00805f6cbbea");

		/// <summary>
		/// SCcript
		/// </summary>
		public static readonly Guid WMFORMAT_Script = new Guid("5C8510F2-DEBE-4ca7-BBA5-F07A104F8DFF");

		/// <summary>
		/// Video Info
		/// </summary>
		public static readonly Guid WMFORMAT_VideoInfo = new Guid("05589f80-c356-11ce-bf01-00aa0055595a");

		/// <summary>
		/// WAVEFORMATEX
		/// </summary>
		public static readonly Guid WMFORMAT_WaveFormatEx = new Guid("05589f81-c356-11ce-bf01-00aa0055595a");

		/// <summary>
		/// Webstream
		/// </summary>
		public static readonly Guid WMFORMAT_WebStream = new Guid("da1e6b13-8359-4050-b398-388e965bf00c");

		/// <summary>
		/// ACELP net
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_ACELPnet = new Guid("00000130-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// Base
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_Base = new Guid("00000000-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// DRM
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_DRM = new Guid("00000009-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// MP3
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_MP3 = new Guid("00000055-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// MP43
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_MP43 = new Guid("3334504D-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// MP4S
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_MP4S = new Guid("5334504D-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// M4S2
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_M4S2 = new Guid("3253344D-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// P422
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_P422 = new Guid("32323450-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// MPEG2 Video
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_MPEG2_VIDEO = new Guid("e06d8026-db46-11cf-b4d1-00805f6cbbea");

		/// <summary>
		/// MSS1
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_MSS1 = new Guid("3153534D-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// MSS2
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_MSS2 = new Guid("3253534D-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// PCM
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_PCM = new Guid("00000001-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WebStream
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WebStream = new Guid("776257d4-c627-41cb-8f81-7ac7ff1c40cc");

		/// <summary>
		/// WM Audio Lossless
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMAudio_Lossless = new Guid("00000163-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WM Audio V2
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMAudioV2 = new Guid("00000161-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WM Audio V7
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMAudioV7 = new Guid("00000161-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WM Audio V8
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMAudioV8 = new Guid("00000161-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WM Audio V9
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMAudioV9 = new Guid("00000162-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WMSP1
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMSP1 = new Guid("0000000A-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WMV1
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMV1 = new Guid("31564D57-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WMV2
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMV2 = new Guid("32564D57-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WMV3
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMV3 = new Guid("33564D57-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WMVA
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMVA = new Guid("41564D57-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WMVP
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WMVP = new Guid("50564D57-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// WMVP2
		/// </summary>
		public static readonly Guid WMMEDIASUBTYPE_WVP2 = new Guid("32505657-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// Audio
		/// </summary>
		public static readonly Guid WMMEDIATYPE_Audio = new Guid("73647561-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// File Transfer
		/// </summary>
		public static readonly Guid WMMEDIATYPE_FileTransfer = new Guid("D9E47579-930E-4427-ADFC-AD80F290E470");

		/// <summary>
		/// Image
		/// </summary>
		public static readonly Guid WMMEDIATYPE_Image = new Guid("34A50FD8-8AA5-4386-81FE-A0EFE0488E31");

		/// <summary>
		/// Script
		/// </summary>
		public static readonly Guid WMMEDIATYPE_Script = new Guid("73636d64-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// Text
		/// </summary>
		public static readonly Guid WMMEDIATYPE_Text = new Guid("9BBA1EA7-5AB2-4829-BA57-0940209BCF3E");

		/// <summary>
		/// Video
		/// </summary>
		public static readonly Guid WMMEDIATYPE_Video = new Guid("73646976-0000-0010-8000-00AA00389B71");

		/// <summary>
		/// Two strings
		/// </summary>
		public static readonly Guid WMSCRIPTTYPE_TwoStrings = new Guid("82f38a70-c29f-11d1-97ad-00a0c95ea850");

		/// <summary>
		/// Wave
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_WAVE = new Guid("e436eb8b-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// AU
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_AU = new Guid("e436eb8c-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// AIFF
		/// </summary>
		public static readonly Guid MEDIASUBTYPE_AIFF = new Guid("e436eb8d-524f-11ce-9f53-0020af0ba770");

		/// <summary>
		/// Audio Subtypes
		/// </summary>
		public static readonly Guid[] AudioSubTypes = new Guid[13]
		{
			MEDIASUBTYPE_PCM, MEDIASUBTYPE_PCMAudioObsolete, MEDIASUBTYPE_MPEG1Packet, MEDIASUBTYPE_MPEG1Payload, MEDIASUBTYPE_MPEG2_AUDIO, MEDIASUBTYPE_DVD_LPCM_AUDIO, MEDIASUBTYPE_DRM_Audio, MEDIASUBTYPE_IEEE_FLOAT, MEDIASUBTYPE_DOLBY_AC3, MEDIASUBTYPE_DOLBY_AC3_SPDIF,
			MEDIASUBTYPE_RAW_SPORT, MEDIASUBTYPE_SPDIF_TAG_241h, WMMEDIASUBTYPE_MP3
		};

		/// <summary>
		/// Audio subtype names
		/// </summary>
		public static readonly string[] AudioSubTypeNames = new string[13]
		{
			"PCM", "PCM Obsolete", "MPEG1Packet", "MPEG1Payload", "MPEG2_AUDIO", "DVD_LPCM_AUDIO", "DRM_Audio", "IEEE_FLOAT", "DOLBY_AC3", "DOLBY_AC3_SPDIF",
			"RAW_SPORT", "SPDIF_TAG_241h", "MP3"
		};

		/// <summary>
		/// Get Audio Subtype Name
		/// </summary>
		public static string GetAudioSubtypeName(Guid subType)
		{
			for (int i = 0; i < AudioSubTypes.Length; i++)
			{
				if (subType == AudioSubTypes[i])
				{
					return AudioSubTypeNames[i];
				}
			}
			return subType.ToString();
		}
	}
}
namespace NAudio.Utils
{
	/// <summary>
	/// Helper methods for working with audio buffers
	/// </summary>
	public static class BufferHelpers
	{
		/// <summary>
		/// Ensures the buffer is big enough
		/// </summary>
		/// <param name="buffer"></param>
		/// <param name="bytesRequired"></param>
		/// <returns></returns>
		public static byte[] Ensure(byte[] buffer, int bytesRequired)
		{
			if (buffer == null || buffer.Length < bytesRequired)
			{
				buffer = new byte[bytesRequired];
			}
			return buffer;
		}

		/// <summary>
		/// Ensures the buffer is big enough
		/// </summary>
		/// <param name="buffer"></param>
		/// <param name="samplesRequired"></param>
		/// <returns></returns>
		public static float[] Ensure(float[] buffer, int samplesRequired)
		{
			if (buffer == null || buffer.Length < samplesRequired)
			{
				buffer = new float[samplesRequired];
			}
			return buffer;
		}
	}
	/// <summary>
	/// these will become extension methods once we move to .NET 3.5
	/// </summary>
	public static class ByteArrayExtensions
	{
		/// <summary>
		/// Checks if the buffer passed in is entirely full of nulls
		/// </summary>
		public static bool IsEntirelyNull(byte[] buffer)
		{
			for (int i = 0; i < buffer.Length; i++)
			{
				if (buffer[i] != 0)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Converts to a string containing the buffer described in hex
		/// </summary>
		public static string DescribeAsHex(byte[] buffer, string separator, int bytesPerLine)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (byte b in buffer)
			{
				stringBuilder.AppendFormat("{0:X2}{1}", b, separator);
				if (++num % bytesPerLine == 0)
				{
					stringBuilder.Append("\r\n");
				}
			}
			stringBuilder.Append("\r\n");
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Decodes the buffer using the specified encoding, stopping at the first null
		/// </summary>
		public static string DecodeAsString(byte[] buffer, int offset, int length, Encoding encoding)
		{
			for (int i = 0; i < length; i++)
			{
				if (buffer[offset + i] == 0)
				{
					length = i;
				}
			}
			return encoding.GetString(buffer, offset, length);
		}

		/// <summary>
		/// Concatenates the given arrays into a single array.
		/// </summary>
		/// <param name="byteArrays">The arrays to concatenate</param>
		/// <returns>The concatenated resulting array.</returns>
		public static byte[] Concat(params byte[][] byteArrays)
		{
			int num = 0;
			byte[][] array = byteArrays;
			foreach (byte[] array2 in array)
			{
				num += array2.Length;
			}
			if (num <= 0)
			{
				return new byte[0];
			}
			byte[] array3 = new byte[num];
			int num2 = 0;
			array = byteArrays;
			foreach (byte[] array4 in array)
			{
				Array.Copy(array4, 0, array3, num2, array4.Length);
				num2 += array4.Length;
			}
			return array3;
		}
	}
	/// <summary>
	/// An encoding for use with file types that have one byte per character
	/// </summary>
	public class ByteEncoding : Encoding
	{
		/// <summary>
		/// The one and only instance of this class
		/// </summary>
		public static readonly ByteEncoding Instance = new ByteEncoding();

		private ByteEncoding()
		{
		}

		/// <summary>
		/// <see cref="M:System.Text.Encoding.GetByteCount(System.Char[],System.Int32,System.Int32)" />
		/// </summary>
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return count;
		}

		/// <summary>
		/// <see cref="M:System.Text.Encoding.GetBytes(System.Char[],System.Int32,System.Int32,System.Byte[],System.Int32)" />
		/// </summary>
		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			for (int i = 0; i < charCount; i++)
			{
				bytes[byteIndex + i] = (byte)chars[charIndex + i];
			}
			return charCount;
		}

		/// <summary>
		/// <see cref="M:System.Text.Encoding.GetCharCount(System.Byte[],System.Int32,System.Int32)" />
		/// </summary>
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			for (int i = 0; i < count; i++)
			{
				if (bytes[index + i] == 0)
				{
					return i;
				}
			}
			return count;
		}

		/// <summary>
		/// <see cref="M:System.Text.Encoding.GetChars(System.Byte[],System.Int32,System.Int32,System.Char[],System.Int32)" />
		/// </summary>
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			for (int i = 0; i < byteCount; i++)
			{
				byte b = bytes[byteIndex + i];
				if (b == 0)
				{
					return i;
				}
				chars[charIndex + i] = (char)b;
			}
			return byteCount;
		}

		/// <summary>
		/// <see cref="M:System.Text.Encoding.GetMaxCharCount(System.Int32)" />
		/// </summary>
		public override int GetMaxCharCount(int byteCount)
		{
			return byteCount;
		}

		/// <summary>
		/// <see cref="M:System.Text.Encoding.GetMaxByteCount(System.Int32)" />
		/// </summary>
		public override int GetMaxByteCount(int charCount)
		{
			return charCount;
		}
	}
	/// <summary>
	/// Chunk Identifier helpers
	/// </summary>
	public class ChunkIdentifier
	{
		/// <summary>
		/// Chunk identifier to Int32 (replaces mmioStringToFOURCC)
		/// </summary>
		/// <param name="s">four character chunk identifier</param>
		/// <returns>Chunk identifier as int 32</returns>
		public static int ChunkIdentifierToInt32(string s)
		{
			if (s.Length != 4)
			{
				throw new ArgumentException("Must be a four character string");
			}
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			if (bytes.Length != 4)
			{
				throw new ArgumentException("Must encode to exactly four bytes");
			}
			return BitConverter.ToInt32(bytes, 0);
		}
	}
	/// <summary>
	/// A very basic circular buffer implementation
	/// </summary>
	public class CircularBuffer
	{
		private readonly byte[] buffer;

		private readonly object lockObject;

		private int writePosition;

		private int readPosition;

		private int byteCount;

		/// <summary>
		/// Maximum length of this circular buffer
		/// </summary>
		public int MaxLength => buffer.Length;

		/// <summary>
		/// Number of bytes currently stored in the circular buffer
		/// </summary>
		public int Count
		{
			get
			{
				lock (lockObject)
				{
					return byteCount;
				}
			}
		}

		/// <summary>
		/// Create a new circular buffer
		/// </summary>
		/// <param name="size">Max buffer size in bytes</param>
		public CircularBuffer(int size)
		{
			buffer = new byte[size];
			lockObject = new object();
		}

		/// <summary>
		/// Write data to the buffer
		/// </summary>
		/// <param name="data">Data to write</param>
		/// <param name="offset">Offset into data</param>
		/// <param name="count">Number of bytes to write</param>
		/// <returns>number of bytes written</returns>
		public int Write(byte[] data, int offset, int count)
		{
			lock (lockObject)
			{
				int num = 0;
				if (count > buffer.Length - byteCount)
				{
					count = buffer.Length - byteCount;
				}
				int num2 = Math.Min(buffer.Length - writePosition, count);
				Array.Copy(data, offset, buffer, writePosition, num2);
				writePosition += num2;
				writePosition %= buffer.Length;
				num += num2;
				if (num < count)
				{
					Array.Copy(data, offset + num, buffer, writePosition, count - num);
					writePosition += count - num;
					num = count;
				}
				byteCount += num;
				return num;
			}
		}

		/// <summary>
		/// Read from the buffer
		/// </summary>
		/// <param name="data">Buffer to read into</param>
		/// <param name="offset">Offset into read buffer</param>
		/// <param name="count">Bytes to read</param>
		/// <returns>Number of bytes actually read</returns>
		public int Read(byte[] data, int offset, int count)
		{
			lock (lockObject)
			{
				if (count > byteCount)
				{
					count = byteCount;
				}
				int num = 0;
				int num2 = Math.Min(buffer.Length - readPosition, count);
				Array.Copy(buffer, readPosition, data, offset, num2);
				num += num2;
				readPosition += num2;
				readPosition %= buffer.Length;
				if (num < count)
				{
					Array.Copy(buffer, readPosition, data, offset + num, count - num);
					readPosition += count - num;
					num = count;
				}
				byteCount -= num;
				return num;
			}
		}

		/// <summary>
		/// Resets the buffer
		/// </summary>
		public void Reset()
		{
			lock (lockObject)
			{
				ResetInner();
			}
		}

		private void ResetInner()
		{
			byteCount = 0;
			readPosition = 0;
			writePosition = 0;
		}

		/// <summary>
		/// Advances the buffer, discarding bytes
		/// </summary>
		/// <param name="count">Bytes to advance</param>
		public void Advance(int count)
		{
			lock (lockObject)
			{
				if (count >= byteCount)
				{
					ResetInner();
					return;
				}
				byteCount -= count;
				readPosition += count;
				readPosition %= MaxLength;
			}
		}
	}
	/// <summary>
	/// A util class for conversions
	/// </summary>
	public class Decibels
	{
		private const double LOG_2_DB = 8.685889638065037;

		private const double DB_2_LOG = 0.11512925464970228;

		/// <summary>
		/// linear to dB conversion
		/// </summary>
		/// <param name="lin">linear value</param>
		/// <returns>decibel value</returns>
		public static double LinearToDecibels(double lin)
		{
			return Math.Log(lin) * 8.685889638065037;
		}

		/// <summary>
		/// dB to linear conversion
		/// </summary>
		/// <param name="dB">decibel value</param>
		/// <returns>linear value</returns>
		public static double DecibelsToLinear(double dB)
		{
			return Math.Exp(dB * 0.11512925464970228);
		}
	}
	/// <summary>
	/// Allows us to add descriptions to interop members
	/// </summary>
	[AttributeUsage(AttributeTargets.Field)]
	public class FieldDescriptionAttribute : Attribute
	{
		/// <summary>
		/// The description
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Field description
		/// </summary>
		public FieldDescriptionAttribute(string description)
		{
			Description = description;
		}

		/// <summary>
		/// String representation
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return Description;
		}
	}
	/// <summary>
	/// Helper to get descriptions
	/// </summary>
	public static class FieldDescriptionHelper
	{
		/// <summary>
		/// Describes the Guid  by looking for a FieldDescription attribute on the specified class
		/// </summary>
		public static string Describe(Type t, Guid guid)
		{
			FieldInfo[] fields = t.GetFields(BindingFlags.Static | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsPublic || !fieldInfo.IsStatic || !(fieldInfo.FieldType == typeof(Guid)) || !((Guid)fieldInfo.GetValue(null) == guid))
				{
					continue;
				}
				object[] customAttributes = fieldInfo.GetCustomAttributes(inherit: false);
				for (int j = 0; j < customAttributes.Length; j++)
				{
					if (customAttributes[j] is FieldDescriptionAttribute fieldDescriptionAttribute)
					{
						return fieldDescriptionAttribute.Description;
					}
				}
				return fieldInfo.Name;
			}
			return guid.ToString();
		}
	}
	/// <summary>
	/// HResult
	/// </summary>
	public static class HResult
	{
		/// <summary>
		/// S_OK
		/// </summary>
		public const int S_OK = 0;

		/// <summary>
		/// S_FALSE
		/// </summary>
		public const int S_FALSE = 1;

		/// <summary>
		/// E_INVALIDARG (from winerror.h)
		/// </summary>
		public const int E_INVALIDARG = -2147483645;

		private const int FACILITY_AAF = 18;

		private const int FACILITY_ACS = 20;

		private const int FACILITY_BACKGROUNDCOPY = 32;

		private const int FACILITY_CERT = 11;

		private const int FACILITY_COMPLUS = 17;

		private const int FACILITY_CONFIGURATION = 33;

		private const int FACILITY_CONTROL = 10;

		private const int FACILITY_DISPATCH = 2;

		private const int FACILITY_DPLAY = 21;

		private const int FACILITY_HTTP = 25;

		private const int FACILITY_INTERNET = 12;

		private const int FACILITY_ITF = 4;

		private const int FACILITY_MEDIASERVER = 13;

		private const int FACILITY_MSMQ = 14;

		private const int FACILITY_NULL = 0;

		private const int FACILITY_RPC = 1;

		private const int FACILITY_SCARD = 16;

		private const int FACILITY_SECURITY = 9;

		private const int FACILITY_SETUPAPI = 15;

		private const int FACILITY_SSPI = 9;

		private const int FACILITY_STORAGE = 3;

		private const int FACILITY_SXS = 23;

		private const int FACILITY_UMI = 22;

		private const int FACILITY_URT = 19;

		private const int FACILITY_WIN32 = 7;

		private const int FACILITY_WINDOWS = 8;

		private const int FACILITY_WINDOWS_CE = 24;

		/// <summary>
		/// MAKE_HRESULT macro
		/// </summary>
		public static int MAKE_HRESULT(int sev, int fac, int code)
		{
			return (sev << 31) | (fac << 16) | code;
		}

		/// <summary>
		/// Helper to deal with the fact that in Win Store apps,
		/// the HResult property name has changed
		/// </summary>
		/// <param name="exception">COM Exception</param>
		/// <returns>The HResult</returns>
		public static int GetHResult(this COMException exception)
		{
			return exception.ErrorCode;
		}
	}
	/// <summary>
	/// Methods for converting between IEEE 80-bit extended double precision
	/// and standard C# double precision.
	/// </summary>
	public static class IEEE
	{
		private static double UnsignedToFloat(ulong u)
		{
			return (double)(long)(u - int.MaxValue - 1) + 2147483648.0;
		}

		private static double ldexp(double x, int exp)
		{
			return x * Math.Pow(2.0, exp);
		}

		private static double frexp(double x, out int exp)
		{
			exp = (int)Math.Floor(Math.Log(x) / Math.Log(2.0)) + 1;
			return 1.0 - (Math.Pow(2.0, exp) - x) / Math.Pow(2.0, exp);
		}

		private static ulong FloatToUnsigned(double f)
		{
			return (ulong)((long)(f - 2147483648.0) + int.MaxValue + 1);
		}

		/// <summary>
		/// Converts a C# double precision number to an 80-bit
		/// IEEE extended double precision number (occupying 10 bytes).
		/// </summary>
		/// <param name="num">The double precision number to convert to IEEE extended.</param>
		/// <returns>An array of 10 bytes containing the IEEE extended number.</returns>
		public static byte[] ConvertToIeeeExtended(double num)
		{
			int num2;
			if (num < 0.0)
			{
				num2 = 32768;
				num *= -1.0;
			}
			else
			{
				num2 = 0;
			}
			ulong num4;
			ulong num5;
			int num3;
			if (num == 0.0)
			{
				num3 = 0;
				num4 = 0uL;
				num5 = 0uL;
			}
			else
			{
				double num6 = frexp(num, out num3);
				if (num3 > 16384 || !(num6 < 1.0))
				{
					num3 = num2 | 0x7FFF;
					num4 = 0uL;
					num5 = 0uL;
				}
				else
				{
					num3 += 16382;
					if (num3 < 0)
					{
						num6 = ldexp(num6, num3);
						num3 = 0;
					}
					num3 |= num2;
					num6 = ldexp(num6, 32);
					double num7 = Math.Floor(num6);
					num4 = FloatToUnsigned(num7);
					num6 = ldexp(num6 - num7, 32);
					num7 = Math.Floor(num6);
					num5 = FloatToUnsigned(num7);
				}
			}
			return new byte[10]
			{
				(byte)(num3 >> 8),
				(byte)num3,
				(byte)(num4 >> 24),
				(byte)(num4 >> 16),
				(byte)(num4 >> 8),
				(byte)num4,
				(byte)(num5 >> 24),
				(byte)(num5 >> 16),
				(byte)(num5 >> 8),
				(byte)num5
			};
		}

		/// <summary>
		/// Converts an IEEE 80-bit extended precision number to a
		/// C# double precision number.
		/// </summary>
		/// <param name="bytes">The 80-bit IEEE extended number (as an array of 10 bytes).</param>
		/// <returns>A C# double precision number that is a close representation of the IEEE extended number.</returns>
		public static double ConvertFromIeeeExtended(byte[] bytes)
		{
			if (bytes.Length != 10)
			{
				throw new Exception("Incorrect length for IEEE extended.");
			}
			int num = ((bytes[0] & 0x7F) << 8) | bytes[1];
			uint num2 = (uint)((bytes[2] << 24) | (bytes[3] << 16) | (bytes[4] << 8) | bytes[5]);
			uint num3 = (uint)((bytes[6] << 24) | (bytes[7] << 16) | (bytes[8] << 8) | bytes[9]);
			double num4;
			if (num == 0 && num2 == 0 && num3 == 0)
			{
				num4 = 0.0;
			}
			else if (num == 32767)
			{
				num4 = double.NaN;
			}
			else
			{
				num -= 16383;
				num4 = ldexp(UnsignedToFloat(num2), num -= 31);
				num4 += ldexp(UnsignedToFloat(num3), num -= 32);
			}
			if ((bytes[0] & 0x80) == 128)
			{
				return 0.0 - num4;
			}
			return num4;
		}
	}
	/// <summary>
	/// Pass-through stream that ignores Dispose
	/// Useful for dealing with MemoryStreams that you want to re-use
	/// </summary>
	public class IgnoreDisposeStream : Stream
	{
		/// <summary>
		/// The source stream all other methods fall through to
		/// </summary>
		public Stream SourceStream { get; private set; }

		/// <summary>
		/// If true the Dispose will be ignored, if false, will pass through to the SourceStream
		/// Set to true by default
		/// </summary>
		public bool IgnoreDispose { get; set; }

		/// <summary>
		/// Can Read
		/// </summary>
		public override bool CanRead => SourceStream.CanRead;

		/// <summary>
		/// Can Seek
		/// </summary>
		public override bool CanSeek => SourceStream.CanSeek;

		/// <summary>
		/// Can write to the underlying stream
		/// </summary>
		public override bool CanWrite => SourceStream.CanWrite;

		/// <summary>
		/// Gets the length of the underlying stream
		/// </summary>
		public override long Length => SourceStream.Length;

		/// <summary>
		/// Gets or sets the position of the underlying stream
		/// </summary>
		public override long Position
		{
			get
			{
				return SourceStream.Position;
			}
			set
			{
				SourceStream.Position = value;
			}
		}

		/// <summary>
		/// Creates a new IgnoreDisposeStream
		/// </summary>
		/// <param name="sourceStream">The source stream</param>
		public IgnoreDisposeStream(Stream sourceStream)
		{
			SourceStream = sourceStream;
			IgnoreDispose = true;
		}

		/// <summary>
		/// Flushes the underlying stream
		/// </summary>
		public override void Flush()
		{
			SourceStream.Flush();
		}

		/// <summary>
		/// Reads from the underlying stream
		/// </summary>
		public override int Read(byte[] buffer, int offset, int count)
		{
			return SourceStream.Read(buffer, offset, count);
		}

		/// <summary>
		/// Seeks on the underlying stream
		/// </summary>
		public override long Seek(long offset, SeekOrigin origin)
		{
			return SourceStream.Seek(offset, origin);
		}

		/// <summary>
		/// Sets the length of the underlying stream
		/// </summary>
		public override void SetLength(long value)
		{
			SourceStream.SetLength(value);
		}

		/// <summary>
		/// Writes to the underlying stream
		/// </summary>
		public override void Write(byte[] buffer, int offset, int count)
		{
			SourceStream.Write(buffer, offset, count);
		}

		/// <summary>
		/// Dispose - by default (IgnoreDispose = true) will do nothing,
		/// leaving the underlying stream undisposed
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (!IgnoreDispose)
			{
				SourceStream.Dispose();
				SourceStream = null;
			}
		}
	}
	/// <summary>
	/// General purpose native methods for internal NAudio use
	/// </summary>
	public static class NativeMethods
	{
		/// <summary>
		/// Loads a DLL
		/// </summary>
		[DllImport("kernel32.dll")]
		public static extern IntPtr LoadLibrary(string dllToLoad);

		/// <summary>
		/// Get procedure address
		/// </summary>
		[DllImport("kernel32.dll")]
		public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

		/// <summary>
		/// Free a library
		/// </summary>
		[DllImport("kernel32.dll")]
		public static extern bool FreeLibrary(IntPtr hModule);
	}
	/// <summary>
	/// WavePosition extension methods
	/// </summary>
	public static class WavePositionExtensions
	{
		/// <summary>
		/// Get Position as timespan
		/// </summary>
		public static TimeSpan GetPositionTimeSpan(this IWavePosition @this)
		{
			return TimeSpan.FromMilliseconds((double)(@this.GetPosition() / (@this.OutputWaveFormat.Channels * @this.OutputWaveFormat.BitsPerSample / 8)) * 1000.0 / (double)@this.OutputWaveFormat.SampleRate);
		}
	}
}
namespace NAudio.FileFormats.Wav
{
	public class WaveFileChunkReader
	{
		private WaveFormat waveFormat;

		private long dataChunkPosition;

		private long dataChunkLength;

		private List<RiffChunk> riffChunks;

		private readonly bool strictMode;

		private bool isRf64;

		private readonly bool storeAllChunks;

		private long riffSize;

		/// <summary>
		/// WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Data Chunk Position
		/// </summary>
		public long DataChunkPosition => dataChunkPosition;

		/// <summary>
		/// Data Chunk Length
		/// </summary>
		public long DataChunkLength => dataChunkLength;

		/// <summary>
		/// Riff Chunks
		/// </summary>
		public List<RiffChunk> RiffChunks => riffChunks;

		public WaveFileChunkReader()
		{
			storeAllChunks = true;
			strictMode = false;
		}

		public void ReadWaveHeader(Stream stream)
		{
			dataChunkPosition = -1L;
			waveFormat = null;
			riffChunks = new List<RiffChunk>();
			dataChunkLength = 0L;
			BinaryReader binaryReader = new BinaryReader(stream);
			ReadRiffHeader(binaryReader);
			riffSize = binaryReader.ReadUInt32();
			if (binaryReader.ReadInt32() != ChunkIdentifier.ChunkIdentifierToInt32("WAVE"))
			{
				throw new FormatException("Not a WAVE file - no WAVE header");
			}
			if (isRf64)
			{
				ReadDs64Chunk(binaryReader);
			}
			int num = ChunkIdentifier.ChunkIdentifierToInt32("data");
			int num2 = ChunkIdentifier.ChunkIdentifierToInt32("fmt ");
			long num3 = Math.Min(riffSize + 8, stream.Length);
			while (stream.Position <= num3 - 8)
			{
				int num4 = binaryReader.ReadInt32();
				uint num5 = binaryReader.ReadUInt32();
				if (num4 == num)
				{
					dataChunkPosition = stream.Position;
					if (!isRf64)
					{
						dataChunkLength = num5;
					}
					stream.Position += num5;
				}
				else if (num4 == num2)
				{
					if (num5 > int.MaxValue)
					{
						throw new InvalidDataException($"Format chunk length must be between 0 and {int.MaxValue}.");
					}
					waveFormat = WaveFormat.FromFormatChunk(binaryReader, (int)num5);
				}
				else
				{
					if (num5 > stream.Length - stream.Position)
					{
						if (!strictMode)
						{
						}
						break;
					}
					if (storeAllChunks)
					{
						if (num5 > int.MaxValue)
						{
							throw new InvalidDataException($"RiffChunk chunk length must be between 0 and {int.MaxValue}.");
						}
						riffChunks.Add(GetRiffChunk(stream, num4, (int)num5));
					}
					stream.Position += num5;
				}
				if (num5 % 2 != 0 && binaryReader.PeekChar() == 0)
				{
					stream.Position++;
				}
			}
			if (waveFormat == null)
			{
				throw new FormatException("Invalid WAV file - No fmt chunk found");
			}
			if (dataChunkPosition == -1)
			{
				throw new FormatException("Invalid WAV file - No data chunk found");
			}
		}

		/// <summary>
		/// http://tech.ebu.ch/docs/tech/tech3306-2009.pdf
		/// </summary>
		private void ReadDs64Chunk(BinaryReader reader)
		{
			int num = ChunkIdentifier.ChunkIdentifierToInt32("ds64");
			if (reader.ReadInt32() != num)
			{
				throw new FormatException("Invalid RF64 WAV file - No ds64 chunk found");
			}
			int num2 = reader.ReadInt32();
			riffSize = reader.ReadInt64();
			dataChunkLength = reader.ReadInt64();
			reader.ReadInt64();
			reader.ReadBytes(num2 - 24);
		}

		private static RiffChunk GetRiffChunk(Stream stream, int chunkIdentifier, int chunkLength)
		{
			return new RiffChunk(chunkIdentifier, chunkLength, stream.Position);
		}

		private void ReadRiffHeader(BinaryReader br)
		{
			int num = br.ReadInt32();
			if (num == ChunkIdentifier.ChunkIdentifierToInt32("RF64"))
			{
				isRf64 = true;
			}
			else if (num != ChunkIdentifier.ChunkIdentifierToInt32("RIFF"))
			{
				throw new FormatException("Not a WAVE file - no RIFF header");
			}
		}
	}
}
namespace NAudio.SoundFont
{
	/// <summary>
	/// Soundfont generator
	/// </summary>
	public class Generator
	{
		/// <summary>
		/// Gets the generator type
		/// </summary>
		public GeneratorEnum GeneratorType { get; set; }

		/// <summary>
		/// Generator amount as an unsigned short
		/// </summary>
		public ushort UInt16Amount { get; set; }

		/// <summary>
		/// Generator amount as a signed short
		/// </summary>
		public short Int16Amount
		{
			get
			{
				return (short)UInt16Amount;
			}
			set
			{
				UInt16Amount = (ushort)value;
			}
		}

		/// <summary>
		/// Low byte amount
		/// </summary>
		public byte LowByteAmount
		{
			get
			{
				return (byte)(UInt16Amount & 0xFF);
			}
			set
			{
				UInt16Amount &= 65280;
				UInt16Amount += value;
			}
		}

		/// <summary>
		/// High byte amount
		/// </summary>
		public byte HighByteAmount
		{
			get
			{
				return (byte)((UInt16Amount & 0xFF00) >> 8);
			}
			set
			{
				UInt16Amount &= 255;
				UInt16Amount += (ushort)(value << 8);
			}
		}

		/// <summary>
		/// Instrument
		/// </summary>
		public Instrument Instrument { get; set; }

		/// <summary>
		/// Sample Header
		/// </summary>
		public SampleHeader SampleHeader { get; set; }

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			if (GeneratorType == GeneratorEnum.Instrument)
			{
				return "Generator Instrument " + Instrument.Name;
			}
			if (GeneratorType == GeneratorEnum.SampleID)
			{
				return $"Generator SampleID {SampleHeader}";
			}
			return $"Generator {GeneratorType} {UInt16Amount}";
		}
	}
	internal class GeneratorBuilder : StructureBuilder<Generator>
	{
		public override int Length => 4;

		public Generator[] Generators => data.ToArray();

		public override Generator Read(BinaryReader br)
		{
			Generator generator = new Generator();
			generator.GeneratorType = (GeneratorEnum)br.ReadUInt16();
			generator.UInt16Amount = br.ReadUInt16();
			data.Add(generator);
			return generator;
		}

		public override void Write(BinaryWriter bw, Generator o)
		{
		}

		public void Load(Instrument[] instruments)
		{
			Generator[] generators = Generators;
			foreach (Generator generator in generators)
			{
				if (generator.GeneratorType == GeneratorEnum.Instrument)
				{
					generator.Instrument = instruments[generator.UInt16Amount];
				}
			}
		}

		public void Load(SampleHeader[] sampleHeaders)
		{
			Generator[] generators = Generators;
			foreach (Generator generator in generators)
			{
				if (generator.GeneratorType == GeneratorEnum.SampleID)
				{
					generator.SampleHeader = sampleHeaders[generator.UInt16Amount];
				}
			}
		}
	}
	/// <summary>
	/// Generator types
	/// </summary>
	public enum GeneratorEnum
	{
		/// <summary>Start address offset</summary>
		StartAddressOffset,
		/// <summary>End address offset</summary>
		EndAddressOffset,
		/// <summary>Start loop address offset</summary>
		StartLoopAddressOffset,
		/// <summary>End loop address offset</summary>
		EndLoopAddressOffset,
		/// <summary>Start address coarse offset</summary>
		StartAddressCoarseOffset,
		/// <summary>Modulation LFO to pitch</summary>
		ModulationLFOToPitch,
		/// <summary>Vibrato LFO to pitch</summary>
		VibratoLFOToPitch,
		/// <summary>Modulation envelope to pitch</summary>
		ModulationEnvelopeToPitch,
		/// <summary>Initial filter cutoff frequency</summary>
		InitialFilterCutoffFrequency,
		/// <summary>Initial filter Q</summary>
		InitialFilterQ,
		/// <summary>Modulation LFO to filter Cutoff frequency</summary>
		ModulationLFOToFilterCutoffFrequency,
		/// <summary>Modulation envelope to filter cutoff frequency</summary>
		ModulationEnvelopeToFilterCutoffFrequency,
		/// <summary>End address coarse offset</summary>
		EndAddressCoarseOffset,
		/// <summary>Modulation LFO to volume</summary>
		ModulationLFOToVolume,
		/// <summary>Unused</summary>
		Unused1,
		/// <summary>Chorus effects send</summary>
		ChorusEffectsSend,
		/// <summary>Reverb effects send</summary>
		ReverbEffectsSend,
		/// <summary>Pan</summary>
		Pan,
		/// <summary>Unused</summary>
		Unused2,
		/// <summary>Unused</summary>
		Unused3,
		/// <summary>Unused</summary>
		Unused4,
		/// <summary>Delay modulation LFO</summary>
		DelayModulationLFO,
		/// <summary>Frequency modulation LFO</summary>
		FrequencyModulationLFO,
		/// <summary>Delay vibrato LFO</summary>
		DelayVibratoLFO,
		/// <summary>Frequency vibrato LFO</summary>
		FrequencyVibratoLFO,
		/// <summary>Delay modulation envelope</summary>
		DelayModulationEnvelope,
		/// <summary>Attack modulation envelope</summary>
		AttackModulationEnvelope,
		/// <summary>Hold modulation envelope</summary>
		HoldModulationEnvelope,
		/// <summary>Decay modulation envelope</summary>
		DecayModulationEnvelope,
		/// <summary>Sustain modulation envelop</summary>
		SustainModulationEnvelope,
		/// <summary>Release modulation envelope</summary>
		ReleaseModulationEnvelope,
		/// <summary>Key number to modulation envelope hold</summary>
		KeyNumberToModulationEnvelopeHold,
		/// <summary>Key number to modulation envelope decay</summary>
		KeyNumberToModulationEnvelopeDecay,
		/// <summary>Delay volume envelope</summary>
		DelayVolumeEnvelope,
		/// <summary>Attack volume envelope</summary>
		AttackVolumeEnvelope,
		/// <summary>Hold volume envelope</summary>
		HoldVolumeEnvelope,
		/// <summary>Decay volume envelope</summary>
		DecayVolumeEnvelope,
		/// <summary>Sustain volume envelope</summary>
		SustainVolumeEnvelope,
		/// <summary>Release volume envelope</summary>
		ReleaseVolumeEnvelope,
		/// <summary>Key number to volume envelope hold</summary>
		KeyNumberToVolumeEnvelopeHold,
		/// <summary>Key number to volume envelope decay</summary>
		KeyNumberToVolumeEnvelopeDecay,
		/// <summary>Instrument</summary>
		Instrument,
		/// <summary>Reserved</summary>
		Reserved1,
		/// <summary>Key range</summary>
		KeyRange,
		/// <summary>Velocity range</summary>
		VelocityRange,
		/// <summary>Start loop address coarse offset</summary>
		StartLoopAddressCoarseOffset,
		/// <summary>Key number</summary>
		KeyNumber,
		/// <summary>Velocity</summary>
		Velocity,
		/// <summary>Initial attenuation</summary>
		InitialAttenuation,
		/// <summary>Reserved</summary>
		Reserved2,
		/// <summary>End loop address coarse offset</summary>
		EndLoopAddressCoarseOffset,
		/// <summary>Coarse tune</summary>
		CoarseTune,
		/// <summary>Fine tune</summary>
		FineTune,
		/// <summary>Sample ID</summary>
		SampleID,
		/// <summary>Sample modes</summary>
		SampleModes,
		/// <summary>Reserved</summary>
		Reserved3,
		/// <summary>Scale tuning</summary>
		ScaleTuning,
		/// <summary>Exclusive class</summary>
		ExclusiveClass,
		/// <summary>Overriding root key</summary>
		OverridingRootKey,
		/// <summary>Unused</summary>
		Unused5,
		/// <summary>Unused</summary>
		UnusedEnd
	}
	/// <summary>
	/// A soundfont info chunk
	/// </summary>
	public class InfoChunk
	{
		/// <summary>
		/// SoundFont Version
		/// </summary>
		public SFVersion SoundFontVersion { get; }

		/// <summary>
		/// WaveTable sound engine
		/// </summary>
		public string WaveTableSoundEngine { get; set; }

		/// <summary>
		/// Bank name
		/// </summary>
		public string BankName { get; set; }

		/// <summary>
		/// Data ROM
		/// </summary>
		public string DataROM { get; set; }

		/// <summary>
		/// Creation Date
		/// </summary>
		public string CreationDate { get; set; }

		/// <summary>
		/// Author
		/// </summary>
		public string Author { get; set; }

		/// <summary>
		/// Target Product
		/// </summary>
		public string TargetProduct { get; set; }

		/// <summary>
		/// Copyright
		/// </summary>
		public string Copyright { get; set; }

		/// <summary>
		/// Comments
		/// </summary>
		public string Comments { get; set; }

		/// <summary>
		/// Tools
		/// </summary>
		public string Tools { get; set; }

		/// <summary>
		/// ROM Version
		/// </summary>
		public SFVersion ROMVersion { get; set; }

		internal InfoChunk(RiffChunk chunk)
		{
			bool flag = false;
			bool flag2 = false;
			if (chunk.ReadChunkID() != "INFO")
			{
				throw new InvalidDataException("Not an INFO chunk");
			}
			RiffChunk nextSubChunk;
			while ((nextSubChunk = chunk.GetNextSubChunk()) != null)
			{
				switch (nextSubChunk.ChunkID)
				{
				case "ifil":
					flag = true;
					SoundFontVersion = nextSubChunk.GetDataAsStructure(new SFVersionBuilder());
					break;
				case "isng":
					WaveTableSoundEngine = nextSubChunk.GetDataAsString();
					break;
				case "INAM":
					flag2 = true;
					BankName = nextSubChunk.GetDataAsString();
					break;
				case "irom":
					DataROM = nextSubChunk.GetDataAsString();
					break;
				case "iver":
					ROMVersion = nextSubChunk.GetDataAsStructure(new SFVersionBuilder());
					break;
				case "ICRD":
					CreationDate = nextSubChunk.GetDataAsString();
					break;
				case "IENG":
					Author = nextSubChunk.GetDataAsString();
					break;
				case "IPRD":
					TargetProduct = nextSubChunk.GetDataAsString();
					break;
				case "ICOP":
					Copyright = nextSubChunk.GetDataAsString();
					break;
				case "ICMT":
					Comments = nextSubChunk.GetDataAsString();
					break;
				case "ISFT":
					Tools = nextSubChunk.GetDataAsString();
					break;
				default:
					throw new InvalidDataException("Unknown chunk type " + nextSubChunk.ChunkID);
				}
			}
			if (!flag)
			{
				throw new InvalidDataException("Missing SoundFont version information");
			}
			if (!flag2)
			{
				throw new InvalidDataException("Missing SoundFont name information");
			}
		}

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			return string.Format("Bank Name: {0}\r\nAuthor: {1}\r\nCopyright: {2}\r\nCreation Date: {3}\r\nTools: {4}\r\nComments: {5}\r\nSound Engine: {6}\r\nSoundFont Version: {7}\r\nTarget Product: {8}\r\nData ROM: {9}\r\nROM Version: {10}", BankName, Author, Copyright, CreationDate, Tools, "TODO-fix comments", WaveTableSoundEngine, SoundFontVersion, TargetProduct, DataROM, ROMVersion);
		}
	}
	/// <summary>
	/// SoundFont instrument
	/// </summary>
	public class Instrument
	{
		internal ushort startInstrumentZoneIndex;

		internal ushort endInstrumentZoneIndex;

		/// <summary>
		/// instrument name
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// Zones
		/// </summary>
		public Zone[] Zones { get; set; }

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			return Name;
		}
	}
	/// <summary>
	/// Instrument Builder
	/// </summary>
	internal class InstrumentBuilder : StructureBuilder<Instrument>
	{
		private Instrument lastInstrument;

		public override int Length => 22;

		public Instrument[] Instruments => data.ToArray();

		public override Instrument Read(BinaryReader br)
		{
			Instrument instrument = new Instrument();
			string text = Encoding.UTF8.GetString(br.ReadBytes(20), 0, 20);
			if (text.IndexOf('\0') >= 0)
			{
				text = text.Substring(0, text.IndexOf('\0'));
			}
			instrument.Name = text;
			instrument.startInstrumentZoneIndex = br.ReadUInt16();
			if (lastInstrument != null)
			{
				lastInstrument.endInstrumentZoneIndex = (ushort)(instrument.startInstrumentZoneIndex - 1);
			}
			data.Add(instrument);
			lastInstrument = instrument;
			return instrument;
		}

		public override void Write(BinaryWriter bw, Instrument instrument)
		{
		}

		public void LoadZones(Zone[] zones)
		{
			for (int i = 0; i < data.Count - 1; i++)
			{
				Instrument instrument = data[i];
				instrument.Zones = new Zone[instrument.endInstrumentZoneIndex - instrument.startInstrumentZoneIndex + 1];
				Array.Copy(zones, instrument.startInstrumentZoneIndex, instrument.Zones, 0, instrument.Zones.Length);
			}
			data.RemoveAt(data.Count - 1);
		}
	}
	/// <summary>
	/// Transform Types
	/// </summary>
	public enum TransformEnum
	{
		/// <summary>
		/// Linear
		/// </summary>
		Linear
	}
	/// <summary>
	/// Modulator
	/// </summary>
	public class Modulator
	{
		/// <summary>
		/// Source Modulation data type
		/// </summary>
		public ModulatorType SourceModulationData { get; set; }

		/// <summary>
		/// Destination generator type
		/// </summary>
		public GeneratorEnum DestinationGenerator { get; set; }

		/// <summary>
		/// Amount
		/// </summary>
		public short Amount { get; set; }

		/// <summary>
		/// Source Modulation Amount Type
		/// </summary>
		public ModulatorType SourceModulationAmount { get; set; }

		/// <summary>
		/// Source Transform Type
		/// </summary>
		public TransformEnum SourceTransform { get; set; }

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			return $"Modulator {SourceModulationData} {DestinationGenerator} {Amount} {SourceModulationAmount} {SourceTransform}";
		}
	}
	internal class ModulatorBuilder : StructureBuilder<Modulator>
	{
		public override int Length => 10;

		public Modulator[] Modulators => data.ToArray();

		public override Modulator Read(BinaryReader br)
		{
			Modulator modulator = new Modulator();
			modulator.SourceModulationData = new ModulatorType(br.ReadUInt16());
			modulator.DestinationGenerator = (GeneratorEnum)br.ReadUInt16();
			modulator.Amount = br.ReadInt16();
			modulator.SourceModulationAmount = new ModulatorType(br.ReadUInt16());
			modulator.SourceTransform = (TransformEnum)br.ReadUInt16();
			data.Add(modulator);
			return modulator;
		}

		public override void Write(BinaryWriter bw, Modulator o)
		{
		}
	}
	/// <summary>
	/// Controller Sources
	/// </summary>
	public enum ControllerSourceEnum
	{
		/// <summary>
		/// No Controller
		/// </summary>
		NoController = 0,
		/// <summary>
		/// Note On Velocity
		/// </summary>
		NoteOnVelocity = 2,
		/// <summary>
		/// Note On Key Number
		/// </summary>
		NoteOnKeyNumber = 3,
		/// <summary>
		/// Poly Pressure
		/// </summary>
		PolyPressure = 10,
		/// <summary>
		/// Channel Pressure
		/// </summary>
		ChannelPressure = 13,
		/// <summary>
		/// Pitch Wheel
		/// </summary>
		PitchWheel = 14,
		/// <summary>
		/// Pitch Wheel Sensitivity
		/// </summary>
		PitchWheelSensitivity = 16
	}
	/// <summary>
	/// Source Types
	/// </summary>
	public enum SourceTypeEnum
	{
		/// <summary>
		/// Linear
		/// </summary>
		Linear,
		/// <summary>
		/// Concave
		/// </summary>
		Concave,
		/// <summary>
		/// Convex
		/// </summary>
		Convex,
		/// <summary>
		/// Switch
		/// </summary>
		Switch
	}
	/// <summary>
	/// Modulator Type
	/// </summary>
	public class ModulatorType
	{
		private bool polarity;

		private bool direction;

		private bool midiContinuousController;

		private ControllerSourceEnum controllerSource;

		private SourceTypeEnum sourceType;

		private ushort midiContinuousControllerNumber;

		internal ModulatorType(ushort raw)
		{
			polarity = (raw & 0x200) == 512;
			direction = (raw & 0x100) == 256;
			midiContinuousController = (raw & 0x80) == 128;
			sourceType = (SourceTypeEnum)((raw & 0xFC00) >> 10);
			controllerSource = (ControllerSourceEnum)(raw & 0x7F);
			midiContinuousControllerNumber = (ushort)(raw & 0x7F);
		}

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			if (midiContinuousController)
			{
				return $"{sourceType} CC{midiContinuousControllerNumber}";
			}
			return $"{sourceType} {controllerSource}";
		}
	}
	/// <summary>
	/// A SoundFont Preset
	/// </summary>
	public class Preset
	{
		internal ushort startPresetZoneIndex;

		internal ushort endPresetZoneIndex;

		internal uint library;

		internal uint genre;

		internal uint morphology;

		/// <summary>
		/// Preset name
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// Patch Number
		/// </summary>
		public ushort PatchNumber { get; set; }

		/// <summary>
		/// Bank number
		/// 0 - 127, GM percussion bank is 128
		/// </summary>
		public ushort Bank { get; set; }

		/// <summary>
		/// Zones
		/// </summary>
		public Zone[] Zones { get; set; }

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			return $"{Bank}-{PatchNumber} {Name}";
		}
	}
	internal class PresetBuilder : StructureBuilder<Preset>
	{
		private Preset lastPreset;

		public override int Length => 38;

		public Preset[] Presets => data.ToArray();

		public override Preset Read(BinaryReader br)
		{
			Preset preset = new Preset();
			string text = Encoding.UTF8.GetString(br.ReadBytes(20), 0, 20);
			if (text.IndexOf('\0') >= 0)
			{
				text = text.Substring(0, text.IndexOf('\0'));
			}
			preset.Name = text;
			preset.PatchNumber = br.ReadUInt16();
			preset.Bank = br.ReadUInt16();
			preset.startPresetZoneIndex = br.ReadUInt16();
			preset.library = br.ReadUInt32();
			preset.genre = br.ReadUInt32();
			preset.morphology = br.ReadUInt32();
			if (lastPreset != null)
			{
				lastPreset.endPresetZoneIndex = (ushort)(preset.startPresetZoneIndex - 1);
			}
			data.Add(preset);
			lastPreset = preset;
			return preset;
		}

		public override void Write(BinaryWriter bw, Preset preset)
		{
		}

		public void LoadZones(Zone[] presetZones)
		{
			for (int i = 0; i < data.Count - 1; i++)
			{
				Preset preset = data[i];
				preset.Zones = new Zone[preset.endPresetZoneIndex - preset.startPresetZoneIndex + 1];
				Array.Copy(presetZones, preset.startPresetZoneIndex, preset.Zones, 0, preset.Zones.Length);
			}
			data.RemoveAt(data.Count - 1);
		}
	}
	/// <summary>
	/// Class to read the SoundFont file presets chunk
	/// </summary>
	public class PresetsChunk
	{
		private PresetBuilder presetHeaders = new PresetBuilder();

		private ZoneBuilder presetZones = new ZoneBuilder();

		private ModulatorBuilder presetZoneModulators = new ModulatorBuilder();

		private GeneratorBuilder presetZoneGenerators = new GeneratorBuilder();

		private InstrumentBuilder instruments = new InstrumentBuilder();

		private ZoneBuilder instrumentZones = new ZoneBuilder();

		private ModulatorBuilder instrumentZoneModulators = new ModulatorBuilder();

		private GeneratorBuilder instrumentZoneGenerators = new GeneratorBuilder();

		private SampleHeaderBuilder sampleHeaders = new SampleHeaderBuilder();

		/// <summary>
		/// The Presets contained in this chunk
		/// </summary>
		public Preset[] Presets => presetHeaders.Presets;

		/// <summary>
		/// The instruments contained in this chunk
		/// </summary>
		public Instrument[] Instruments => instruments.Instruments;

		/// <summary>
		/// The sample headers contained in this chunk
		/// </summary>
		public SampleHeader[] SampleHeaders => sampleHeaders.SampleHeaders;

		internal PresetsChunk(RiffChunk chunk)
		{
			string text = chunk.ReadChunkID();
			if (text != "pdta")
			{
				throw new InvalidDataException($"Not a presets data chunk ({text})");
			}
			RiffChunk nextSubChunk;
			while ((nextSubChunk = chunk.GetNextSubChunk()) != null)
			{
				switch (nextSubChunk.ChunkID)
				{
				case "phdr":
				case "PHDR":
					nextSubChunk.GetDataAsStructureArray(presetHeaders);
					break;
				case "pbag":
				case "PBAG":
					nextSubChunk.GetDataAsStructureArray(presetZones);
					break;
				case "pmod":
				case "PMOD":
					nextSubChunk.GetDataAsStructureArray(presetZoneModulators);
					break;
				case "pgen":
				case "PGEN":
					nextSubChunk.GetDataAsStructureArray(presetZoneGenerators);
					break;
				case "inst":
				case "INST":
					nextSubChunk.GetDataAsStructureArray(instruments);
					break;
				case "ibag":
				case "IBAG":
					nextSubChunk.GetDataAsStructureArray(instrumentZones);
					break;
				case "imod":
				case "IMOD":
					nextSubChunk.GetDataAsStructureArray(instrumentZoneModulators);
					break;
				case "igen":
				case "IGEN":
					nextSubChunk.GetDataAsStructureArray(instrumentZoneGenerators);
					break;
				case "shdr":
				case "SHDR":
					nextSubChunk.GetDataAsStructureArray(sampleHeaders);
					break;
				default:
					throw new InvalidDataException($"Unknown chunk type {nextSubChunk.ChunkID}");
				}
			}
			instrumentZoneGenerators.Load(sampleHeaders.SampleHeaders);
			instrumentZones.Load(instrumentZoneModulators.Modulators, instrumentZoneGenerators.Generators);
			instruments.LoadZones(instrumentZones.Zones);
			presetZoneGenerators.Load(instruments.Instruments);
			presetZones.Load(presetZoneModulators.Modulators, presetZoneGenerators.Generators);
			presetHeaders.LoadZones(presetZones.Zones);
			sampleHeaders.RemoveEOS();
		}

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Preset Headers:\r\n");
			Preset[] presets = presetHeaders.Presets;
			foreach (Preset arg in presets)
			{
				stringBuilder.AppendFormat("{0}\r\n", arg);
			}
			stringBuilder.Append("Instruments:\r\n");
			Instrument[] array = instruments.Instruments;
			foreach (Instrument arg2 in array)
			{
				stringBuilder.AppendFormat("{0}\r\n", arg2);
			}
			return stringBuilder.ToString();
		}
	}
	internal class RiffChunk
	{
		private string chunkID;

		private BinaryReader riffFile;

		public string ChunkID
		{
			get
			{
				return chunkID;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ChunkID may not be null");
				}
				if (value.Length != 4)
				{
					throw new ArgumentException("ChunkID must be four characters");
				}
				chunkID = value;
			}
		}

		public uint ChunkSize { get; private set; }

		public long DataOffset { get; private set; }

		public static RiffChunk GetTopLevelChunk(BinaryReader file)
		{
			RiffChunk riffChunk = new RiffChunk(file);
			riffChunk.ReadChunk();
			return riffChunk;
		}

		private RiffChunk(BinaryReader file)
		{
			riffFile = file;
			chunkID = "????";
			ChunkSize = 0u;
			DataOffset = 0L;
		}

		/// <summary>
		/// just reads a chunk ID at the current position
		/// </summary>
		/// <returns>chunk ID</returns>
		public string ReadChunkID()
		{
			byte[] array = riffFile.ReadBytes(4);
			if (array.Length != 4)
			{
				throw new InvalidDataException("Couldn't read Chunk ID");
			}
			return ByteEncoding.Instance.GetString(array, 0, array.Length);
		}

		/// <summary>
		/// reads a chunk at the current position
		/// </summary>
		private void ReadChunk()
		{
			chunkID = ReadChunkID();
			ChunkSize = riffFile.ReadUInt32();
			DataOffset = riffFile.BaseStream.Position;
		}

		/// <summary>
		/// creates a new riffchunk from current position checking that we're not
		/// at the end of this chunk first
		/// </summary>
		/// <returns>the new chunk</returns>
		public RiffChunk GetNextSubChunk()
		{
			if (riffFile.BaseStream.Position + 8 < DataOffset + ChunkSize)
			{
				RiffChunk riffChunk = new RiffChunk(riffFile);
				riffChunk.ReadChunk();
				return riffChunk;
			}
			return null;
		}

		public byte[] GetData()
		{
			riffFile.BaseStream.Position = DataOffset;
			byte[] array = riffFile.ReadBytes((int)ChunkSize);
			if (array.Length != ChunkSize)
			{
				throw new InvalidDataException($"Couldn't read chunk's data Chunk: {this}, read {array.Length} bytes");
			}
			return array;
		}

		/// <summary>
		/// useful for chunks that just contain a string
		/// </summary>
		/// <returns>chunk as string</returns>
		public string GetDataAsString()
		{
			byte[] data = GetData();
			if (data == null)
			{
				return null;
			}
			return ByteEncoding.Instance.GetString(data, 0, data.Length);
		}

		public T GetDataAsStructure<T>(StructureBuilder<T> s)
		{
			riffFile.BaseStream.Position = DataOffset;
			if (s.Length != ChunkSize)
			{
				throw new InvalidDataException($"Chunk size is: {ChunkSize} so can't read structure of: {s.Length}");
			}
			return s.Read(riffFile);
		}

		public T[] GetDataAsStructureArray<T>(StructureBuilder<T> s)
		{
			riffFile.BaseStream.Position = DataOffset;
			if (ChunkSize % s.Length != 0L)
			{
				throw new InvalidDataException($"Chunk size is: {ChunkSize} not a multiple of structure size: {s.Length}");
			}
			int num = (int)(ChunkSize / s.Length);
			T[] array = new T[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = s.Read(riffFile);
			}
			return array;
		}

		public override string ToString()
		{
			return $"RiffChunk ID: {ChunkID} Size: {ChunkSize} Data Offset: {DataOffset}";
		}
	}
	internal class SampleDataChunk
	{
		public byte[] SampleData { get; private set; }

		public SampleDataChunk(RiffChunk chunk)
		{
			string text = chunk.ReadChunkID();
			if (text != "sdta")
			{
				throw new InvalidDataException("Not a sample data chunk (" + text + ")");
			}
			SampleData = chunk.GetData();
		}
	}
	/// <summary>
	/// A SoundFont Sample Header
	/// </summary>
	public class SampleHeader
	{
		/// <summary>
		/// The sample name
		/// </summary>
		public string SampleName;

		/// <summary>
		/// Start offset
		/// </summary>
		public uint Start;

		/// <summary>
		/// End offset
		/// </summary>
		public uint End;

		/// <summary>
		/// Start loop point
		/// </summary>
		public uint StartLoop;

		/// <summary>
		/// End loop point
		/// </summary>
		public uint EndLoop;

		/// <summary>
		/// Sample Rate
		/// </summary>
		public uint SampleRate;

		/// <summary>
		/// Original pitch
		/// </summary>
		public byte OriginalPitch;

		/// <summary>
		/// Pitch correction
		/// </summary>
		public sbyte PitchCorrection;

		/// <summary>
		/// Sample Link
		/// </summary>
		public ushort SampleLink;

		/// <summary>
		/// SoundFont Sample Link Type
		/// </summary>
		public SFSampleLink SFSampleLink;

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			return SampleName;
		}
	}
	internal class SampleHeaderBuilder : StructureBuilder<SampleHeader>
	{
		public override int Length => 46;

		public SampleHeader[] SampleHeaders => data.ToArray();

		public override SampleHeader Read(BinaryReader br)
		{
			SampleHeader sampleHeader = new SampleHeader();
			byte[] array = br.ReadBytes(20);
			sampleHeader.SampleName = ByteEncoding.Instance.GetString(array, 0, array.Length);
			sampleHeader.Start = br.ReadUInt32();
			sampleHeader.End = br.ReadUInt32();
			sampleHeader.StartLoop = br.ReadUInt32();
			sampleHeader.EndLoop = br.ReadUInt32();
			sampleHeader.SampleRate = br.ReadUInt32();
			sampleHeader.OriginalPitch = br.ReadByte();
			sampleHeader.PitchCorrection = br.ReadSByte();
			sampleHeader.SampleLink = br.ReadUInt16();
			sampleHeader.SFSampleLink = (SFSampleLink)br.ReadUInt16();
			data.Add(sampleHeader);
			return sampleHeader;
		}

		public override void Write(BinaryWriter bw, SampleHeader sampleHeader)
		{
		}

		internal void RemoveEOS()
		{
			data.RemoveAt(data.Count - 1);
		}
	}
	/// <summary>
	/// SoundFont sample modes
	/// </summary>
	public enum SampleMode
	{
		/// <summary>
		/// No loop
		/// </summary>
		NoLoop,
		/// <summary>
		/// Loop Continuously
		/// </summary>
		LoopContinuously,
		/// <summary>
		/// Reserved no loop
		/// </summary>
		ReservedNoLoop,
		/// <summary>
		/// Loop and continue
		/// </summary>
		LoopAndContinue
	}
	/// <summary>
	/// Sample Link Type
	/// </summary>
	public enum SFSampleLink : ushort
	{
		/// <summary>
		/// Mono Sample
		/// </summary>
		MonoSample = 1,
		/// <summary>
		/// Right Sample
		/// </summary>
		RightSample = 2,
		/// <summary>
		/// Left Sample
		/// </summary>
		LeftSample = 4,
		/// <summary>
		/// Linked Sample
		/// </summary>
		LinkedSample = 8,
		/// <summary>
		/// ROM Mono Sample
		/// </summary>
		RomMonoSample = 32769,
		/// <summary>
		/// ROM Right Sample
		/// </summary>
		RomRightSample = 32770,
		/// <summary>
		/// ROM Left Sample
		/// </summary>
		RomLeftSample = 32772,
		/// <summary>
		/// ROM Linked Sample
		/// </summary>
		RomLinkedSample = 32776
	}
	/// <summary>
	/// SoundFont Version Structure
	/// </summary>
	public class SFVersion
	{
		/// <summary>
		/// Major Version
		/// </summary>
		public short Major { get; set; }

		/// <summary>
		/// Minor Version
		/// </summary>
		public short Minor { get; set; }
	}
	/// <summary>
	/// Builds a SoundFont version
	/// </summary>
	internal class SFVersionBuilder : StructureBuilder<SFVersion>
	{
		/// <summary>
		/// Gets the length of this structure
		/// </summary>
		public override int Length => 4;

		/// <summary>
		/// Reads a SoundFont Version structure
		/// </summary>
		public override SFVersion Read(BinaryReader br)
		{
			SFVersion sFVersion = new SFVersion();
			sFVersion.Major = br.ReadInt16();
			sFVersion.Minor = br.ReadInt16();
			data.Add(sFVersion);
			return sFVersion;
		}

		/// <summary>
		/// Writes a SoundFont Version structure
		/// </summary>
		public override void Write(BinaryWriter bw, SFVersion v)
		{
			bw.Write(v.Major);
			bw.Write(v.Minor);
		}
	}
	/// <summary>
	/// Represents a SoundFont
	/// </summary>
	public class SoundFont
	{
		private InfoChunk info;

		private PresetsChunk presetsChunk;

		private SampleDataChunk sampleData;

		/// <summary>
		/// The File Info Chunk
		/// </summary>
		public InfoChunk FileInfo => info;

		/// <summary>
		/// The Presets
		/// </summary>
		public Preset[] Presets => presetsChunk.Presets;

		/// <summary>
		/// The Instruments
		/// </summary>
		public Instrument[] Instruments => presetsChunk.Instruments;

		/// <summary>
		/// The Sample Headers
		/// </summary>
		public SampleHeader[] SampleHeaders => presetsChunk.SampleHeaders;

		/// <summary>
		/// The Sample Data
		/// </summary>
		public byte[] SampleData => sampleData.SampleData;

		/// <summary>
		/// Loads a SoundFont from a file
		/// </summary>
		/// <param name="fileName">Filename of the SoundFont</param>
		public SoundFont(string fileName)
			: this(new FileStream(fileName, FileMode.Open, FileAccess.Read))
		{
		}

		/// <summary>
		/// Loads a SoundFont from a stream
		/// </summary>
		/// <param name="sfFile">stream</param>
		public SoundFont(Stream sfFile)
		{
			using (sfFile)
			{
				RiffChunk topLevelChunk = RiffChunk.GetTopLevelChunk(new BinaryReader(sfFile));
				if (topLevelChunk.ChunkID == "RIFF")
				{
					string text = topLevelChunk.ReadChunkID();
					if (text != "sfbk")
					{
						throw new InvalidDataException($"Not a SoundFont ({text})");
					}
					RiffChunk nextSubChunk = topLevelChunk.GetNextSubChunk();
					if (nextSubChunk.ChunkID == "LIST")
					{
						info = new InfoChunk(nextSubChunk);
						RiffChunk nextSubChunk2 = topLevelChunk.GetNextSubChunk();
						sampleData = new SampleDataChunk(nextSubChunk2);
						nextSubChunk2 = topLevelChunk.GetNextSubChunk();
						presetsChunk = new PresetsChunk(nextSubChunk2);
						return;
					}
					throw new InvalidDataException($"Not info list found ({nextSubChunk.ChunkID})");
				}
				throw new InvalidDataException("Not a RIFF file");
			}
		}

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			return $"Info Chunk:\r\n{info}\r\nPresets Chunk:\r\n{presetsChunk}";
		}
	}
	/// <summary>
	/// base class for structures that can read themselves
	/// </summary>
	internal abstract class StructureBuilder<T>
	{
		protected List<T> data;

		public abstract int Length { get; }

		public T[] Data => data.ToArray();

		public StructureBuilder()
		{
			Reset();
		}

		public abstract T Read(BinaryReader br);

		public abstract void Write(BinaryWriter bw, T o);

		public void Reset()
		{
			data = new List<T>();
		}
	}
	/// <summary>
	/// A SoundFont zone
	/// </summary>
	public class Zone
	{
		internal ushort generatorIndex;

		internal ushort modulatorIndex;

		internal ushort generatorCount;

		internal ushort modulatorCount;

		/// <summary>
		/// Modulators for this Zone
		/// </summary>
		public Modulator[] Modulators { get; set; }

		/// <summary>
		/// Generators for this Zone
		/// </summary>
		public Generator[] Generators { get; set; }

		/// <summary>
		/// <see cref="M:System.Object.ToString" />
		/// </summary>
		public override string ToString()
		{
			return $"Zone {generatorCount} Gens:{generatorIndex} {modulatorCount} Mods:{modulatorIndex}";
		}
	}
	internal class ZoneBuilder : StructureBuilder<Zone>
	{
		private Zone lastZone;

		public Zone[] Zones => data.ToArray();

		public override int Length => 4;

		public override Zone Read(BinaryReader br)
		{
			Zone zone = new Zone();
			zone.generatorIndex = br.ReadUInt16();
			zone.modulatorIndex = br.ReadUInt16();
			if (lastZone != null)
			{
				lastZone.generatorCount = (ushort)(zone.generatorIndex - lastZone.generatorIndex);
				lastZone.modulatorCount = (ushort)(zone.modulatorIndex - lastZone.modulatorIndex);
			}
			data.Add(zone);
			lastZone = zone;
			return zone;
		}

		public override void Write(BinaryWriter bw, Zone zone)
		{
		}

		public void Load(Modulator[] modulators, Generator[] generators)
		{
			for (int i = 0; i < data.Count - 1; i++)
			{
				Zone zone = data[i];
				zone.Generators = new Generator[zone.generatorCount];
				Array.Copy(generators, zone.generatorIndex, zone.Generators, 0, zone.generatorCount);
				zone.Modulators = new Modulator[zone.modulatorCount];
				Array.Copy(modulators, zone.modulatorIndex, zone.Modulators, 0, zone.modulatorCount);
			}
			data.RemoveAt(data.Count - 1);
		}
	}
}
namespace NAudio.Wave
{
	/// <summary>
	/// Channel Mode
	/// </summary>
	public enum ChannelMode
	{
		/// <summary>
		/// Stereo
		/// </summary>
		Stereo,
		/// <summary>
		/// Joint Stereo
		/// </summary>
		JointStereo,
		/// <summary>
		/// Dual Channel
		/// </summary>
		DualChannel,
		/// <summary>
		/// Mono
		/// </summary>
		Mono
	}
	/// <summary>
	/// An ID3v2 Tag
	/// </summary>
	public class Id3v2Tag
	{
		private long tagStartPosition;

		private long tagEndPosition;

		private byte[] rawData;

		/// <summary>
		/// Raw data from this tag
		/// </summary>
		public byte[] RawData => rawData;

		/// <summary>
		/// Reads an ID3v2 tag from a stream
		/// </summary>
		public static Id3v2Tag ReadTag(Stream input)
		{
			try
			{
				return new Id3v2Tag(input);
			}
			catch (FormatException)
			{
				return null;
			}
		}

		/// <summary>
		/// Creates a new ID3v2 tag from a collection of key-value pairs.
		/// </summary>
		/// <param name="tags">A collection of key-value pairs containing the tags to include in the ID3v2 tag.</param>
		/// <returns>A new ID3v2 tag</returns>
		public static Id3v2Tag Create(IEnumerable<KeyValuePair<string, string>> tags)
		{
			return ReadTag(CreateId3v2TagStream(tags));
		}

		/// <summary>
		/// Convert the frame size to a byte array.
		/// </summary>
		/// <param name="n">The frame body size.</param>
		/// <returns></returns>
		private static byte[] FrameSizeToBytes(int n)
		{
			byte[] bytes = BitConverter.GetBytes(n);
			Array.Reverse((Array)bytes);
			return bytes;
		}

		/// <summary>
		/// Creates an ID3v2 frame for the given key-value pair.
		/// </summary>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <returns></returns>
		private static byte[] CreateId3v2Frame(string key, string value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			if (key.Length != 4)
			{
				throw new ArgumentOutOfRangeException("key", "key " + key + " must be 4 characters long");
			}
			byte[] array = new byte[2] { 255, 254 };
			byte[] array2 = new byte[3];
			byte[] array3 = new byte[2];
			byte[] array4 = ((!(key == "COMM")) ? ByteArrayExtensions.Concat(new byte[1] { 1 }, array, Encoding.Unicode.GetBytes(value)) : ByteArrayExtensions.Concat(new byte[1] { 1 }, array2, array3, array, Encoding.Unicode.GetBytes(value)));
			return ByteArrayExtensions.Concat(Encoding.UTF8.GetBytes(key), FrameSizeToBytes(array4.Length), new byte[2], array4);
		}

		/// <summary>
		/// Gets the Id3v2 Header size. The size is encoded so that only 7 bits per byte are actually used.
		/// </summary>
		/// <param name="size"></param>
		/// <returns></returns>
		private static byte[] GetId3TagHeaderSize(int size)
		{
			byte[] array = new byte[4];
			for (int num = array.Length - 1; num >= 0; num--)
			{
				array[num] = (byte)(size % 128);
				size /= 128;
			}
			return array;
		}

		/// <summary>
		/// Creates the Id3v2 tag header and returns is as a byte array.
		/// </summary>
		/// <param name="frames">The Id3v2 frames that will be included in the file. This is used to calculate the ID3v2 tag size.</param>
		/// <returns></returns>
		private static byte[] CreateId3v2TagHeader(IEnumerable<byte[]> frames)
		{
			int num = 0;
			foreach (byte[] frame in frames)
			{
				num += frame.Length;
			}
			return ByteArrayExtensions.Concat(Encoding.UTF8.GetBytes("ID3"), new byte[2] { 3, 0 }, new byte[1], GetId3TagHeaderSize(num));
		}

		/// <summary>
		/// Creates the Id3v2 tag for the given key-value pairs and returns it in the a stream.
		/// </summary>
		/// <param name="tags"></param>
		/// <returns></returns>
		private static Stream CreateId3v2TagStream(IEnumerable<KeyValuePair<string, string>> tags)
		{
			List<byte[]> list = new List<byte[]>();
			foreach (KeyValuePair<string, string> tag in tags)
			{
				list.Add(CreateId3v2Frame(tag.Key, tag.Value));
			}
			byte[] array = CreateId3v2TagHeader(list);
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(array, 0, array.Length);
			foreach (byte[] item in list)
			{
				memoryStream.Write(item, 0, item.Length);
			}
			memoryStream.Position = 0L;
			return memoryStream;
		}

		private Id3v2Tag(Stream input)
		{
			tagStartPosition = input.Position;
			BinaryReader binaryReader = new BinaryReader(input);
			byte[] array = binaryReader.ReadBytes(10);
			if (array.Length >= 3 && array[0] == 73 && array[1] == 68 && array[2] == 51)
			{
				if ((array[5] & 0x40) == 64)
				{
					byte[] array2 = binaryReader.ReadBytes(4);
					_ = array2[0] * 2097152 + array2[1] * 16384 + array2[2] * 128;
					_ = array2[3];
				}
				int num = array[6] * 2097152;
				num += array[7] * 16384;
				num += array[8] * 128;
				num += array[9];
				binaryReader.ReadBytes(num);
				if ((array[5] & 0x10) == 16)
				{
					binaryReader.ReadBytes(10);
				}
				tagEndPosition = input.Position;
				input.Position = tagStartPosition;
				rawData = binaryReader.ReadBytes((int)(tagEndPosition - tagStartPosition));
				return;
			}
			input.Position = tagStartPosition;
			throw new FormatException("Not an ID3v2 tag");
		}
	}
	/// <summary>
	/// Interface for MP3 frame by frame decoder
	/// </summary>
	public interface IMp3FrameDecompressor : IDisposable
	{
		/// <summary>
		/// PCM format that we are converting into
		/// </summary>
		WaveFormat OutputFormat { get; }

		/// <summary>
		/// Decompress a single MP3 frame
		/// </summary>
		/// <param name="frame">Frame to decompress</param>
		/// <param name="dest">Output buffer</param>
		/// <param name="destOffset">Offset within output buffer</param>
		/// <returns>Bytes written to output buffer</returns>
		int DecompressFrame(Mp3Frame frame, byte[] dest, int destOffset);

		/// <summary>
		/// Tell the decoder that we have repositioned
		/// </summary>
		void Reset();
	}
	/// <summary>
	/// Represents an MP3 Frame
	/// </summary>
	public class Mp3Frame
	{
		private static readonly int[,,] bitRates = new int[2, 3, 15]
		{
			{
				{
					0, 32, 64, 96, 128, 160, 192, 224, 256, 288,
					320, 352, 384, 416, 448
				},
				{
					0, 32, 48, 56, 64, 80, 96, 112, 128, 160,
					192, 224, 256, 320, 384
				},
				{
					0, 32, 40, 48, 56, 64, 80, 96, 112, 128,
					160, 192, 224, 256, 320
				}
			},
			{
				{
					0, 32, 48, 56, 64, 80, 96, 112, 128, 144,
					160, 176, 192, 224, 256
				},
				{
					0, 8, 16, 24, 32, 40, 48, 56, 64, 80,
					96, 112, 128, 144, 160
				},
				{
					0, 8, 16, 24, 32, 40, 48, 56, 64, 80,
					96, 112, 128, 144, 160
				}
			}
		};

		private static readonly int[,] samplesPerFrame = new int[2, 3]
		{
			{ 384, 1152, 1152 },
			{ 384, 1152, 576 }
		};

		private static readonly int[] sampleRatesVersion1 = new int[3] { 44100, 48000, 32000 };

		private static readonly int[] sampleRatesVersion2 = new int[3] { 22050, 24000, 16000 };

		private static readonly int[] sampleRatesVersion25 = new int[3] { 11025, 12000, 8000 };

		private const int MaxFrameLength = 16384;

		/// <summary>
		/// Sample rate of this frame
		/// </summary>
		public int SampleRate { get; private set; }

		/// <summary>
		/// Frame length in bytes
		/// </summary>
		public int FrameLength { get; private set; }

		/// <summary>
		/// Bit Rate
		/// </summary>
		public int BitRate { get; private set; }

		/// <summary>
		/// Raw frame data (includes header bytes)
		/// </summary>
		public byte[] RawData { get; private set; }

		/// <summary>
		/// MPEG Version
		/// </summary>
		public MpegVersion MpegVersion { get; private set; }

		/// <summary>
		/// MPEG Layer
		/// </summary>
		public MpegLayer MpegLayer { get; private set; }

		/// <summary>
		/// Channel Mode
		/// </summary>
		public ChannelMode ChannelMode { get; private set; }

		/// <summary>
		/// The number of samples in this frame
		/// </summary>
		public int SampleCount { get; private set; }

		/// <summary>
		/// The channel extension bits
		/// </summary>
		public int ChannelExtension { get; private set; }

		/// <summary>
		/// The bitrate index (directly from the header)
		/// </summary>
		public int BitRateIndex { get; private set; }

		/// <summary>
		/// Whether the Copyright bit is set
		/// </summary>
		public bool Copyright { get; private set; }

		/// <summary>
		/// Whether a CRC is present
		/// </summary>
		public bool CrcPresent { get; private set; }

		/// <summary>
		/// Not part of the MP3 frame itself - indicates where in the stream we found this header
		/// </summary>
		public long FileOffset { get; private set; }

		/// <summary>
		/// Reads an MP3 frame from a stream
		/// </summary>
		/// <param name="input">input stream</param>
		/// <returns>A valid MP3 frame, or null if none found</returns>
		public static Mp3Frame LoadFromStream(Stream input)
		{
			return LoadFromStream(input, readData: true);
		}

		/// <summary>Reads an MP3Frame from a stream</summary>
		/// <remarks>http://mpgedit.org/mpgedit/mpeg_format/mpeghdr.htm has some good info
		/// also see http://www.codeproject.com/KB/audio-video/mpegaudioinfo.aspx
		/// </remarks>
		/// <returns>A valid MP3 frame, or null if none found</returns>
		public static Mp3Frame LoadFromStream(Stream input, bool readData)
		{
			Mp3Frame mp3Frame = new Mp3Frame();
			mp3Frame.FileOffset = input.Position;
			byte[] array = new byte[4];
			if (input.Read(array, 0, array.Length) < array.Length)
			{
				return null;
			}
			while (!IsValidHeader(array, mp3Frame))
			{
				array[0] = array[1];
				array[1] = array[2];
				array[2] = array[3];
				if (input.Read(array, 3, 1) < 1)
				{
					return null;
				}
				mp3Frame.FileOffset++;
			}
			int num = mp3Frame.FrameLength - 4;
			if (readData)
			{
				mp3Frame.RawData = new byte[mp3Frame.FrameLength];
				Array.Copy(array, mp3Frame.RawData, 4);
				if (input.Read(mp3Frame.RawData, 4, num) < num)
				{
					throw new EndOfStreamException("Unexpected end of stream before frame complete");
				}
			}
			else
			{
				input.Position += num;
			}
			return mp3Frame;
		}

		/// <summary>
		/// Constructs an MP3 frame
		/// </summary>
		private Mp3Frame()
		{
		}

		/// <summary>
		/// checks if the four bytes represent a valid header,
		/// if they are, will parse the values into Mp3Frame
		/// </summary>
		private static bool IsValidHeader(byte[] headerBytes, Mp3Frame frame)
		{
			if (headerBytes[0] == byte.MaxValue && (headerBytes[1] & 0xE0) == 224)
			{
				frame.MpegVersion = (MpegVersion)((headerBytes[1] & 0x18) >> 3);
				if (frame.MpegVersion == MpegVersion.Reserved)
				{
					return false;
				}
				frame.MpegLayer = (MpegLayer)((headerBytes[1] & 6) >> 1);
				if (frame.MpegLayer == MpegLayer.Reserved)
				{
					return false;
				}
				int num = ((frame.MpegLayer != MpegLayer.Layer1) ? ((frame.MpegLayer == MpegLayer.Layer2) ? 1 : 2) : 0);
				frame.CrcPresent = (headerBytes[1] & 1) == 0;
				frame.BitRateIndex = (headerBytes[2] & 0xF0) >> 4;
				if (frame.BitRateIndex == 15)
				{
					return false;
				}
				int num2 = ((frame.MpegVersion != MpegVersion.Version1) ? 1 : 0);
				frame.BitRate = bitRates[num2, num, frame.BitRateIndex] * 1000;
				if (frame.BitRate == 0)
				{
					return false;
				}
				int num3 = (headerBytes[2] & 0xC) >> 2;
				if (num3 == 3)
				{
					return false;
				}
				if (frame.MpegVersion == MpegVersion.Version1)
				{
					frame.SampleRate = sampleRatesVersion1[num3];
				}
				else if (frame.MpegVersion == MpegVersion.Version2)
				{
					frame.SampleRate = sampleRatesVersion2[num3];
				}
				else
				{
					frame.SampleRate = sampleRatesVersion25[num3];
				}
				bool flag = (headerBytes[2] & 2) == 2;
				_ = headerBytes[2];
				frame.ChannelMode = (ChannelMode)((headerBytes[3] & 0xC0) >> 6);
				frame.ChannelExtension = (headerBytes[3] & 0x30) >> 4;
				if (frame.ChannelExtension != 0 && frame.ChannelMode != ChannelMode.JointStereo)
				{
					return false;
				}
				frame.Copyright = (headerBytes[3] & 8) == 8;
				_ = headerBytes[3];
				_ = headerBytes[3];
				int num4 = (flag ? 1 : 0);
				frame.SampleCount = samplesPerFrame[num2, num];
				int num5 = frame.SampleCount / 8;
				if (frame.MpegLayer == MpegLayer.Layer1)
				{
					frame.FrameLength = (num5 * frame.BitRate / frame.SampleRate + num4) * 4;
				}
				else
				{
					frame.FrameLength = num5 * frame.BitRate / frame.SampleRate + num4;
				}
				if (frame.FrameLength > 16384)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}
	/// <summary>
	/// MPEG Layer flags
	/// </summary>
	public enum MpegLayer
	{
		/// <summary>
		/// Reserved
		/// </summary>
		Reserved,
		/// <summary>
		/// Layer 3
		/// </summary>
		Layer3,
		/// <summary>
		/// Layer 2
		/// </summary>
		Layer2,
		/// <summary>
		/// Layer 1
		/// </summary>
		Layer1
	}
	/// <summary>
	/// MPEG Version Flags
	/// </summary>
	public enum MpegVersion
	{
		/// <summary>
		/// Version 2.5
		/// </summary>
		Version25,
		/// <summary>
		/// Reserved
		/// </summary>
		Reserved,
		/// <summary>
		/// Version 2
		/// </summary>
		Version2,
		/// <summary>
		/// Version 1
		/// </summary>
		Version1
	}
	/// <summary>
	/// Represents a Xing VBR header
	/// </summary>
	public class XingHeader
	{
		[Flags]
		private enum XingHeaderOptions
		{
			Frames = 1,
			Bytes = 2,
			Toc = 4,
			VbrScale = 8
		}

		private static int[] sr_table = new int[4] { 44100, 48000, 32000, 99999 };

		private int vbrScale = -1;

		private int startOffset;

		private int endOffset;

		private int tocOffset = -1;

		private int framesOffset = -1;

		private int bytesOffset = -1;

		private Mp3Frame frame;

		/// <summary>
		/// Number of frames
		/// </summary>
		public int Frames
		{
			get
			{
				if (framesOffset == -1)
				{
					return -1;
				}
				return ReadBigEndian(frame.RawData, framesOffset);
			}
			set
			{
				if (framesOffset == -1)
				{
					throw new InvalidOperationException("Frames flag is not set");
				}
				WriteBigEndian(frame.RawData, framesOffset, value);
			}
		}

		/// <summary>
		/// Number of bytes
		/// </summary>
		public int Bytes
		{
			get
			{
				if (bytesOffset == -1)
				{
					return -1;
				}
				return ReadBigEndian(frame.RawData, bytesOffset);
			}
			set
			{
				if (framesOffset == -1)
				{
					throw new InvalidOperationException("Bytes flag is not set");
				}
				WriteBigEndian(frame.RawData, bytesOffset, value);
			}
		}

		/// <summary>
		/// VBR Scale property
		/// </summary>
		public int VbrScale => vbrScale;

		/// <summary>
		/// The MP3 frame
		/// </summary>
		public Mp3Frame Mp3Frame => frame;

		private static int ReadBigEndian(byte[] buffer, int offset)
		{
			return (((((buffer[offset] << 8) | buffer[offset + 1]) << 8) | buffer[offset + 2]) << 8) | buffer[offset + 3];
		}

		private void WriteBigEndian(byte[] buffer, int offset, int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			for (int i = 0; i < 4; i++)
			{
				buffer[offset + 3 - i] = bytes[i];
			}
		}

		/// <summary>
		/// Load Xing Header
		/// </summary>
		/// <param name="frame">Frame</param>
		/// <returns>Xing Header</returns>
		public static XingHeader LoadXingHeader(Mp3Frame frame)
		{
			XingHeader xingHeader = new XingHeader();
			xingHeader.frame = frame;
			int num = 0;
			if (frame.MpegVersion == MpegVersion.Version1)
			{
				num = ((frame.ChannelMode == ChannelMode.Mono) ? 21 : 36);
			}
			else
			{
				if (frame.MpegVersion != MpegVersion.Version2)
				{
					return null;
				}
				num = ((frame.ChannelMode == ChannelMode.Mono) ? 13 : 21);
			}
			if (frame.RawData[num] == 88 && frame.RawData[num + 1] == 105 && frame.RawData[num + 2] == 110 && frame.RawData[num + 3] == 103)
			{
				xingHeader.startOffset = num;
				num += 4;
			}
			else
			{
				if (frame.RawData[num] != 73 || frame.RawData[num + 1] != 110 || frame.RawData[num + 2] != 102 || frame.RawData[num + 3] != 111)
				{
					return null;
				}
				xingHeader.startOffset = num;
				num += 4;
			}
			int num2 = ReadBigEndian(frame.RawData, num);
			num += 4;
			if ((num2 & 1) != 0)
			{
				xingHeader.framesOffset = num;
				num += 4;
			}
			if ((num2 & 2) != 0)
			{
				xingHeader.bytesOffset = num;
				num += 4;
			}
			if ((num2 & 4) != 0)
			{
				xingHeader.tocOffset = num;
				num += 100;
			}
			if ((num2 & 8) != 0)
			{
				xingHeader.vbrScale = ReadBigEndian(frame.RawData, num);
				num += 4;
			}
			xingHeader.endOffset = num;
			return xingHeader;
		}

		/// <summary>
		/// Sees if a frame contains a Xing header
		/// </summary>
		private XingHeader()
		{
		}
	}
	/// <summary>
	/// Useful extension methods to make switching between WaveAndSampleProvider easier
	/// </summary>
	public static class WaveExtensionMethods
	{
		/// <summary>
		/// Converts a WaveProvider into a SampleProvider (only works for PCM)
		/// </summary>
		/// <param name="waveProvider">WaveProvider to convert</param>
		/// <returns></returns>
		public static ISampleProvider ToSampleProvider(this IWaveProvider waveProvider)
		{
			return SampleProviderConverters.ConvertWaveProviderIntoSampleProvider(waveProvider);
		}

		/// <summary>
		/// Allows sending a SampleProvider directly to an IWavePlayer without needing to convert
		/// back to an IWaveProvider
		/// </summary>
		/// <param name="wavePlayer">The WavePlayer</param>
		/// <param name="sampleProvider"></param>
		/// <param name="convertTo16Bit"></param>
		public static void Init(this IWavePlayer wavePlayer, ISampleProvider sampleProvider, bool convertTo16Bit = false)
		{
			IWaveProvider waveProvider2;
			if (!convertTo16Bit)
			{
				IWaveProvider waveProvider = new SampleToWaveProvider(sampleProvider);
				waveProvider2 = waveProvider;
			}
			else
			{
				IWaveProvider waveProvider = new SampleToWaveProvider16(sampleProvider);
				waveProvider2 = waveProvider;
			}
			IWaveProvider waveProvider3 = waveProvider2;
			wavePlayer.Init(waveProvider3);
		}

		/// <summary>
		/// Turns WaveFormatExtensible into a standard waveformat if possible
		/// </summary>
		/// <param name="waveFormat">Input wave format</param>
		/// <returns>A standard PCM or IEEE waveformat, or the original waveformat</returns>
		public static WaveFormat AsStandardWaveFormat(this WaveFormat waveFormat)
		{
			if (!(waveFormat is WaveFormatExtensible waveFormatExtensible))
			{
				return waveFormat;
			}
			return waveFormatExtensible.ToStandardWaveFormat();
		}

		/// <summary>
		/// Converts a ISampleProvider to a IWaveProvider but still 32 bit float
		/// </summary>
		/// <param name="sampleProvider">SampleProvider to convert</param>
		/// <returns>An IWaveProvider</returns>
		public static IWaveProvider ToWaveProvider(this ISampleProvider sampleProvider)
		{
			return new SampleToWaveProvider(sampleProvider);
		}

		/// <summary>
		/// Converts a ISampleProvider to a IWaveProvider but and convert to 16 bit
		/// </summary>
		/// <param name="sampleProvider">SampleProvider to convert</param>
		/// <returns>A 16 bit IWaveProvider</returns>
		public static IWaveProvider ToWaveProvider16(this ISampleProvider sampleProvider)
		{
			return new SampleToWaveProvider16(sampleProvider);
		}

		/// <summary>
		/// Concatenates one Sample Provider on the end of another
		/// </summary>
		/// <param name="sampleProvider">The sample provider to play first</param>
		/// <param name="next">The sample provider to play next</param>
		/// <returns>A single sampleprovider to play one after the other</returns>
		public static ISampleProvider FollowedBy(this ISampleProvider sampleProvider, ISampleProvider next)
		{
			return new ConcatenatingSampleProvider(new ISampleProvider[2] { sampleProvider, next });
		}

		/// <summary>
		/// Concatenates one Sample Provider on the end of another with silence inserted
		/// </summary>
		/// <param name="sampleProvider">The sample provider to play first</param>
		/// <param name="silenceDuration">Silence duration to insert between the two</param>
		/// <param name="next">The sample provider to play next</param>
		/// <returns>A single sample provider</returns>
		public static ISampleProvider FollowedBy(this ISampleProvider sampleProvider, TimeSpan silenceDuration, ISampleProvider next)
		{
			OffsetSampleProvider offsetSampleProvider = new OffsetSampleProvider(sampleProvider)
			{
				LeadOut = silenceDuration
			};
			return new ConcatenatingSampleProvider(new ISampleProvider[2] { offsetSampleProvider, next });
		}

		/// <summary>
		/// Skips over a specified amount of time (by consuming source stream)
		/// </summary>
		/// <param name="sampleProvider">Source sample provider</param>
		/// <param name="skipDuration">Duration to skip over</param>
		/// <returns>A sample provider that skips over the specified amount of time</returns>
		public static ISampleProvider Skip(this ISampleProvider sampleProvider, TimeSpan skipDuration)
		{
			return new OffsetSampleProvider(sampleProvider)
			{
				SkipOver = skipDuration
			};
		}

		/// <summary>
		/// Takes a specified amount of time from the source stream
		/// </summary>
		/// <param name="sampleProvider">Source sample provider</param>
		/// <param name="takeDuration">Duration to take</param>
		/// <returns>A sample provider that reads up to the specified amount of time</returns>
		public static ISampleProvider Take(this ISampleProvider sampleProvider, TimeSpan takeDuration)
		{
			return new OffsetSampleProvider(sampleProvider)
			{
				Take = takeDuration
			};
		}

		/// <summary>
		/// Converts a Stereo Sample Provider to mono, allowing mixing of channel volume
		/// </summary>
		/// <param name="sourceProvider">Stereo Source Provider</param>
		/// <param name="leftVol">Amount of left channel to mix in (0 = mute, 1 = full, 0.5 for mixing half from each channel)</param>
		/// <param name="rightVol">Amount of right channel to mix in (0 = mute, 1 = full, 0.5 for mixing half from each channel)</param>
		/// <returns>A mono SampleProvider</returns>
		public static ISampleProvider ToMono(this ISampleProvider sourceProvider, float leftVol = 0.5f, float rightVol = 0.5f)
		{
			if (sourceProvider.WaveFormat.Channels == 1)
			{
				return sourceProvider;
			}
			return new StereoToMonoSampleProvider(sourceProvider)
			{
				LeftVolume = leftVol,
				RightVolume = rightVol
			};
		}

		/// <summary>
		/// Converts a Mono ISampleProvider to stereo
		/// </summary>
		/// <param name="sourceProvider">Mono Source Provider</param>
		/// <param name="leftVol">Amount to mix to left channel (1.0 is full volume)</param>
		/// <param name="rightVol">Amount to mix to right channel (1.0 is full volume)</param>
		/// <returns></returns>
		public static ISampleProvider ToStereo(this ISampleProvider sourceProvider, float leftVol = 1f, float rightVol = 1f)
		{
			if (sourceProvider.WaveFormat.Channels == 2)
			{
				return sourceProvider;
			}
			return new MonoToStereoSampleProvider(sourceProvider)
			{
				LeftVolume = leftVol,
				RightVolume = rightVol
			};
		}
	}
	/// <summary>
	/// Microsoft ADPCM
	/// See http://icculus.org/SDL_sound/downloads/external_documentation/wavecomp.htm
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class AdpcmWaveFormat : WaveFormat
	{
		private short samplesPerBlock;

		private short numCoeff;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 14)]
		private short[] coefficients;

		/// <summary>
		/// Samples per block
		/// </summary>
		public int SamplesPerBlock => samplesPerBlock;

		/// <summary>
		/// Number of coefficients
		/// </summary>
		public int NumCoefficients => numCoeff;

		/// <summary>
		/// Coefficients
		/// </summary>
		public short[] Coefficients => coefficients;

		/// <summary>
		/// Empty constructor needed for marshalling from a pointer
		/// </summary>
		private AdpcmWaveFormat()
			: this(8000, 1)
		{
		}

		/// <summary>
		/// Microsoft ADPCM  
		/// </summary>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="channels">Channels</param>
		public AdpcmWaveFormat(int sampleRate, int channels)
			: base(sampleRate, 0, channels)
		{
			waveFormatTag = WaveFormatEncoding.Adpcm;
			extraSize = 32;
			switch (base.sampleRate)
			{
			case 8000:
			case 11025:
				blockAlign = 256;
				break;
			case 22050:
				blockAlign = 512;
				break;
			default:
				blockAlign = 1024;
				break;
			}
			bitsPerSample = 4;
			samplesPerBlock = (short)((blockAlign - 7 * channels) * 8 / (bitsPerSample * channels) + 2);
			averageBytesPerSecond = SampleRate * blockAlign / samplesPerBlock;
			numCoeff = 7;
			coefficients = new short[14]
			{
				256, 0, 512, -256, 0, 0, 192, 64, 240, 0,
				460, -208, 392, -232
			};
		}

		/// <summary>
		/// Serializes this wave format
		/// </summary>
		/// <param name="writer">Binary writer</param>
		public override void Serialize(BinaryWriter writer)
		{
			base.Serialize(writer);
			writer.Write(samplesPerBlock);
			writer.Write(numCoeff);
			short[] array = coefficients;
			foreach (short value in array)
			{
				writer.Write(value);
			}
		}

		/// <summary>
		/// String Description of this WaveFormat
		/// </summary>
		public override string ToString()
		{
			return $"Microsoft ADPCM {SampleRate} Hz {channels} channels {bitsPerSample} bits per sample {samplesPerBlock} samples per block";
		}
	}
	/// <summary>
	/// GSM 610
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class Gsm610WaveFormat : WaveFormat
	{
		private readonly short samplesPerBlock;

		/// <summary>
		/// Samples per block
		/// </summary>
		public short SamplesPerBlock => samplesPerBlock;

		/// <summary>
		/// Creates a GSM 610 WaveFormat
		/// For now hardcoded to 13kbps
		/// </summary>
		public Gsm610WaveFormat()
		{
			waveFormatTag = WaveFormatEncoding.Gsm610;
			channels = 1;
			averageBytesPerSecond = 1625;
			bitsPerSample = 0;
			blockAlign = 65;
			sampleRate = 8000;
			extraSize = 2;
			samplesPerBlock = 320;
		}

		/// <summary>
		/// Writes this structure to a BinaryWriter
		/// </summary>
		public override void Serialize(BinaryWriter writer)
		{
			base.Serialize(writer);
			writer.Write(samplesPerBlock);
		}
	}
	/// <summary>
	/// IMA/DVI ADPCM Wave Format
	/// Work in progress
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class ImaAdpcmWaveFormat : WaveFormat
	{
		private short samplesPerBlock;

		/// <summary>
		/// parameterless constructor for Marshalling
		/// </summary>
		private ImaAdpcmWaveFormat()
		{
		}

		/// <summary>
		/// Creates a new IMA / DVI ADPCM Wave Format
		/// </summary>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="channels">Number of channels</param>
		/// <param name="bitsPerSample">Bits Per Sample</param>
		public ImaAdpcmWaveFormat(int sampleRate, int channels, int bitsPerSample)
		{
			waveFormatTag = WaveFormatEncoding.DviAdpcm;
			base.sampleRate = sampleRate;
			base.channels = (short)channels;
			base.bitsPerSample = (short)bitsPerSample;
			extraSize = 2;
			blockAlign = 0;
			averageBytesPerSecond = 0;
			samplesPerBlock = 0;
		}
	}
	/// <summary>
	/// MP3 WaveFormat, MPEGLAYER3WAVEFORMAT from mmreg.h
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class Mp3WaveFormat : WaveFormat
	{
		/// <summary>
		/// Wave format ID (wID)
		/// </summary>
		public Mp3WaveFormatId id;

		/// <summary>
		/// Padding flags (fdwFlags)
		/// </summary>
		public Mp3WaveFormatFlags flags;

		/// <summary>
		/// Block Size (nBlockSize)
		/// </summary>
		public ushort blockSize;

		/// <summary>
		/// Frames per block (nFramesPerBlock)
		/// </summary>
		public ushort framesPerBlock;

		/// <summary>
		/// Codec Delay (nCodecDelay)
		/// </summary>
		public ushort codecDelay;

		private const short Mp3WaveFormatExtraBytes = 12;

		/// <summary>
		/// Creates a new MP3 WaveFormat
		/// </summary>
		public Mp3WaveFormat(int sampleRate, int channels, int blockSize, int bitRate)
		{
			waveFormatTag = WaveFormatEncoding.MpegLayer3;
			base.channels = (short)channels;
			averageBytesPerSecond = bitRate / 8;
			bitsPerSample = 0;
			blockAlign = 1;
			base.sampleRate = sampleRate;
			extraSize = 12;
			id = Mp3WaveFormatId.Mpeg;
			flags = Mp3WaveFormatFlags.PaddingIso;
			this.blockSize = (ushort)blockSize;
			framesPerBlock = 1;
			codecDelay = 0;
		}
	}
	/// <summary>
	/// Wave Format Padding Flags
	/// </summary>
	[Flags]
	public enum Mp3WaveFormatFlags
	{
		/// <summary>
		/// MPEGLAYER3_FLAG_PADDING_ISO
		/// </summary>
		PaddingIso = 0,
		/// <summary>
		/// MPEGLAYER3_FLAG_PADDING_ON
		/// </summary>
		PaddingOn = 1,
		/// <summary>
		/// MPEGLAYER3_FLAG_PADDING_OFF
		/// </summary>
		PaddingOff = 2
	}
	/// <summary>
	/// Wave Format ID
	/// </summary>
	public enum Mp3WaveFormatId : ushort
	{
		/// <summary>MPEGLAYER3_ID_UNKNOWN</summary>
		Unknown,
		/// <summary>MPEGLAYER3_ID_MPEG</summary>
		Mpeg,
		/// <summary>MPEGLAYER3_ID_CONSTANTFRAMESIZE</summary>
		ConstantFrameSize
	}
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	internal class OggWaveFormat : WaveFormat
	{
		public uint dwVorbisACMVersion;

		public uint dwLibVorbisVersion;
	}
	/// <summary>
	/// DSP Group TrueSpeech
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class TrueSpeechWaveFormat : WaveFormat
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		private short[] unknown;

		/// <summary>
		/// DSP Group TrueSpeech WaveFormat
		/// </summary>
		public TrueSpeechWaveFormat()
		{
			waveFormatTag = WaveFormatEncoding.DspGroupTrueSpeech;
			channels = 1;
			averageBytesPerSecond = 1067;
			bitsPerSample = 1;
			blockAlign = 32;
			sampleRate = 8000;
			extraSize = 32;
			unknown = new short[16];
			unknown[0] = 1;
			unknown[1] = 240;
		}

		/// <summary>
		/// Writes this structure to a BinaryWriter
		/// </summary>
		public override void Serialize(BinaryWriter writer)
		{
			base.Serialize(writer);
			short[] array = unknown;
			foreach (short value in array)
			{
				writer.Write(value);
			}
		}
	}
	/// <summary>
	/// Represents a Wave file format
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class WaveFormat
	{
		/// <summary>format type</summary>
		protected WaveFormatEncoding waveFormatTag;

		/// <summary>number of channels</summary>
		protected short channels;

		/// <summary>sample rate</summary>
		protected int sampleRate;

		/// <summary>for buffer estimation</summary>
		protected int averageBytesPerSecond;

		/// <summary>block size of data</summary>
		protected short blockAlign;

		/// <summary>number of bits per sample of mono data</summary>
		protected short bitsPerSample;

		/// <summary>number of following bytes</summary>
		protected short extraSize;

		/// <summary>
		/// Returns the encoding type used
		/// </summary>
		public WaveFormatEncoding Encoding => waveFormatTag;

		/// <summary>
		/// Returns the number of channels (1=mono,2=stereo etc)
		/// </summary>
		public int Channels => channels;

		/// <summary>
		/// Returns the sample rate (samples per second)
		/// </summary>
		public int SampleRate => sampleRate;

		/// <summary>
		/// Returns the average number of bytes used per second
		/// </summary>
		public int AverageBytesPerSecond => averageBytesPerSecond;

		/// <summary>
		/// Returns the block alignment
		/// </summary>
		public virtual int BlockAlign => blockAlign;

		/// <summary>
		/// Returns the number of bits per sample (usually 16 or 32, sometimes 24 or 8)
		/// Can be 0 for some codecs
		/// </summary>
		public int BitsPerSample => bitsPerSample;

		/// <summary>
		/// Returns the number of extra bytes used by this waveformat. Often 0,
		/// except for compressed formats which store extra data after the WAVEFORMATEX header
		/// </summary>
		public int ExtraSize => extraSize;

		/// <summary>
		/// Creates a new PCM 44.1Khz stereo 16 bit format
		/// </summary>
		public WaveFormat()
			: this(44100, 16, 2)
		{
		}

		/// <summary>
		/// Creates a new 16 bit wave format with the specified sample
		/// rate and channel count
		/// </summary>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="channels">Number of channels</param>
		public WaveFormat(int sampleRate, int channels)
			: this(sampleRate, 16, channels)
		{
		}

		/// <summary>
		/// Gets the size of a wave buffer equivalent to the latency in milliseconds.
		/// </summary>
		/// <param name="milliseconds">The milliseconds.</param>
		/// <returns></returns>
		public int ConvertLatencyToByteSize(int milliseconds)
		{
			int num = (int)((double)AverageBytesPerSecond / 1000.0 * (double)milliseconds);
			if (num % BlockAlign != 0)
			{
				num = num + BlockAlign - num % BlockAlign;
			}
			return num;
		}

		/// <summary>
		/// Creates a WaveFormat with custom members
		/// </summary>
		/// <param name="tag">The encoding</param>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="channels">Number of channels</param>
		/// <param name="averageBytesPerSecond">Average Bytes Per Second</param>
		/// <param name="blockAlign">Block Align</param>
		/// <param name="bitsPerSample">Bits Per Sample</param>
		/// <returns></returns>
		public static WaveFormat CreateCustomFormat(WaveFormatEncoding tag, int sampleRate, int channels, int averageBytesPerSecond, int blockAlign, int bitsPerSample)
		{
			return new WaveFormat
			{
				waveFormatTag = tag,
				channels = (short)channels,
				sampleRate = sampleRate,
				averageBytesPerSecond = averageBytesPerSecond,
				blockAlign = (short)blockAlign,
				bitsPerSample = (short)bitsPerSample,
				extraSize = 0
			};
		}

		/// <summary>
		/// Creates an A-law wave format
		/// </summary>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="channels">Number of Channels</param>
		/// <returns>Wave Format</returns>
		public static WaveFormat CreateALawFormat(int sampleRate, int channels)
		{
			return CreateCustomFormat(WaveFormatEncoding.ALaw, sampleRate, channels, sampleRate * channels, channels, 8);
		}

		/// <summary>
		/// Creates a Mu-law wave format
		/// </summary>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="channels">Number of Channels</param>
		/// <returns>Wave Format</returns>
		public static WaveFormat CreateMuLawFormat(int sampleRate, int channels)
		{
			return CreateCustomFormat(WaveFormatEncoding.MuLaw, sampleRate, channels, sampleRate * channels, channels, 8);
		}

		/// <summary>
		/// Creates a new PCM format with the specified sample rate, bit depth and channels
		/// </summary>
		public WaveFormat(int rate, int bits, int channels)
		{
			if (channels < 1)
			{
				throw new ArgumentOutOfRangeException("channels", "Channels must be 1 or greater");
			}
			waveFormatTag = WaveFormatEncoding.Pcm;
			this.channels = (short)channels;
			sampleRate = rate;
			bitsPerSample = (short)bits;
			extraSize = 0;
			blockAlign = (short)(channels * (bits / 8));
			averageBytesPerSecond = sampleRate * blockAlign;
		}

		/// <summary>
		/// Creates a new 32 bit IEEE floating point wave format
		/// </summary>
		/// <param name="sampleRate">sample rate</param>
		/// <param name="channels">number of channels</param>
		public static WaveFormat CreateIeeeFloatWaveFormat(int sampleRate, int channels)
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.waveFormatTag = WaveFormatEncoding.IeeeFloat;
			waveFormat.channels = (short)channels;
			waveFormat.bitsPerSample = 32;
			waveFormat.sampleRate = sampleRate;
			waveFormat.blockAlign = (short)(4 * channels);
			waveFormat.averageBytesPerSecond = sampleRate * waveFormat.blockAlign;
			waveFormat.extraSize = 0;
			return waveFormat;
		}

		/// <summary>
		/// Helper function to retrieve a WaveFormat structure from a pointer
		/// </summary>
		/// <param name="pointer">WaveFormat structure</param>
		/// <returns></returns>
		public static WaveFormat MarshalFromPtr(IntPtr pointer)
		{
			WaveFormat waveFormat = Marshal.PtrToStructure<WaveFormat>(pointer);
			switch (waveFormat.Encoding)
			{
			case WaveFormatEncoding.Pcm:
				waveFormat.extraSize = 0;
				break;
			case WaveFormatEncoding.Extensible:
				waveFormat = Marshal.PtrToStructure<WaveFormatExtensible>(pointer);
				break;
			case WaveFormatEncoding.Adpcm:
				waveFormat = Marshal.PtrToStructure<AdpcmWaveFormat>(pointer);
				break;
			case WaveFormatEncoding.Gsm610:
				waveFormat = Marshal.PtrToStructure<Gsm610WaveFormat>(pointer);
				break;
			default:
				if (waveFormat.ExtraSize > 0)
				{
					waveFormat = Marshal.PtrToStructure<WaveFormatExtraData>(pointer);
				}
				break;
			}
			return waveFormat;
		}

		/// <summary>
		/// Helper function to marshal WaveFormat to an IntPtr
		/// </summary>
		/// <param name="format">WaveFormat</param>
		/// <returns>IntPtr to WaveFormat structure (needs to be freed by callee)</returns>
		public static IntPtr MarshalToPtr(WaveFormat format)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(format));
			Marshal.StructureToPtr(format, intPtr, fDeleteOld: false);
			return intPtr;
		}

		/// <summary>
		/// Reads in a WaveFormat (with extra data) from a fmt chunk (chunk identifier and
		/// length should already have been read)
		/// </summary>
		/// <param name="br">Binary reader</param>
		/// <param name="formatChunkLength">Format chunk length</param>
		/// <returns>A WaveFormatExtraData</returns>
		public static WaveFormat FromFormatChunk(BinaryReader br, int formatChunkLength)
		{
			WaveFormatExtraData waveFormatExtraData = new WaveFormatExtraData();
			waveFormatExtraData.ReadWaveFormat(br, formatChunkLength);
			waveFormatExtraData.ReadExtraData(br);
			return waveFormatExtraData;
		}

		private void ReadWaveFormat(BinaryReader br, int formatChunkLength)
		{
			if (formatChunkLength < 16)
			{
				throw new InvalidDataException("Invalid WaveFormat Structure");
			}
			waveFormatTag = (WaveFormatEncoding)br.ReadUInt16();
			channels = br.ReadInt16();
			sampleRate = br.ReadInt32();
			averageBytesPerSecond = br.ReadInt32();
			blockAlign = br.ReadInt16();
			bitsPerSample = br.ReadInt16();
			if (formatChunkLength > 16)
			{
				extraSize = br.ReadInt16();
				if (extraSize != formatChunkLength - 18)
				{
					extraSize = (short)(formatChunkLength - 18);
				}
			}
		}

		/// <summary>
		/// Reads a new WaveFormat object from a stream
		/// </summary>
		/// <param name="br">A binary reader that wraps the stream</param>
		public WaveFormat(BinaryReader br)
		{
			int formatChunkLength = br.ReadInt32();
			ReadWaveFormat(br, formatChunkLength);
		}

		/// <summary>
		/// Reports this WaveFormat as a string
		/// </summary>
		/// <returns>String describing the wave format</returns>
		public override string ToString()
		{
			switch (waveFormatTag)
			{
			case WaveFormatEncoding.Pcm:
			case WaveFormatEncoding.Extensible:
				return $"{bitsPerSample} bit PCM: {sampleRate}Hz {channels} channels";
			case WaveFormatEncoding.IeeeFloat:
				return $"{bitsPerSample} bit IEEFloat: {sampleRate}Hz {channels} channels";
			default:
				return waveFormatTag.ToString();
			}
		}

		/// <summary>
		/// Compares with another WaveFormat object
		/// </summary>
		/// <param name="obj">Object to compare to</param>
		/// <returns>True if the objects are the same</returns>
		public override bool Equals(object obj)
		{
			if (obj is WaveFormat waveFormat)
			{
				if (waveFormatTag == waveFormat.waveFormatTag && channels == waveFormat.channels && sampleRate == waveFormat.sampleRate && averageBytesPerSecond == waveFormat.averageBytesPerSecond && blockAlign == waveFormat.blockAlign)
				{
					return bitsPerSample == waveFormat.bitsPerSample;
				}
				return false;
			}
			return false;
		}

		/// <summary>
		/// Provides a Hashcode for this WaveFormat
		/// </summary>
		/// <returns>A hashcode</returns>
		public override int GetHashCode()
		{
			return (int)((uint)waveFormatTag ^ (uint)channels ^ (uint)sampleRate ^ (uint)averageBytesPerSecond ^ (uint)blockAlign) ^ (int)bitsPerSample;
		}

		/// <summary>
		/// Writes this WaveFormat object to a stream
		/// </summary>
		/// <param name="writer">the output stream</param>
		public virtual void Serialize(BinaryWriter writer)
		{
			writer.Write(18 + extraSize);
			writer.Write((short)Encoding);
			writer.Write((short)Channels);
			writer.Write(SampleRate);
			writer.Write(AverageBytesPerSecond);
			writer.Write((short)BlockAlign);
			writer.Write((short)BitsPerSample);
			writer.Write(extraSize);
		}
	}
	/// <summary>
	/// Custom marshaller for WaveFormat structures
	/// </summary>
	public sealed class WaveFormatCustomMarshaler : ICustomMarshaler
	{
		private static WaveFormatCustomMarshaler marshaler;

		/// <summary>
		/// Gets the instance of this marshaller
		/// </summary>
		/// <param name="cookie"></param>
		/// <returns></returns>
		public static ICustomMarshaler GetInstance(string cookie)
		{
			if (marshaler == null)
			{
				marshaler = new WaveFormatCustomMarshaler();
			}
			return marshaler;
		}

		/// <summary>
		/// Clean up managed data
		/// </summary>
		public void CleanUpManagedData(object ManagedObj)
		{
		}

		/// <summary>
		/// Clean up native data
		/// </summary>
		/// <param name="pNativeData"></param>
		public void CleanUpNativeData(IntPtr pNativeData)
		{
			Marshal.FreeHGlobal(pNativeData);
		}

		/// <summary>
		/// Get native data size
		/// </summary>        
		public int GetNativeDataSize()
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Marshal managed to native
		/// </summary>
		public IntPtr MarshalManagedToNative(object ManagedObj)
		{
			return WaveFormat.MarshalToPtr((WaveFormat)ManagedObj);
		}

		/// <summary>
		/// Marshal Native to Managed
		/// </summary>
		public object MarshalNativeToManaged(IntPtr pNativeData)
		{
			return WaveFormat.MarshalFromPtr(pNativeData);
		}
	}
	/// <summary>
	/// Summary description for WaveFormatEncoding.
	/// </summary>
	public enum WaveFormatEncoding : ushort
	{
		/// <summary>WAVE_FORMAT_UNKNOWN,	Microsoft Corporation</summary>
		Unknown = 0,
		/// <summary>WAVE_FORMAT_PCM		Microsoft Corporation</summary>
		Pcm = 1,
		/// <summary>WAVE_FORMAT_ADPCM		Microsoft Corporation</summary>
		Adpcm = 2,
		/// <summary>WAVE_FORMAT_IEEE_FLOAT Microsoft Corporation</summary>
		IeeeFloat = 3,
		/// <summary>WAVE_FORMAT_VSELP		Compaq Computer Corp.</summary>
		Vselp = 4,
		/// <summary>WAVE_FORMAT_IBM_CVSD	IBM Corporation</summary>
		IbmCvsd = 5,
		/// <summary>WAVE_FORMAT_ALAW		Microsoft Corporation</summary>
		ALaw = 6,
		/// <summary>WAVE_FORMAT_MULAW		Microsoft Corporation</summary>
		MuLaw = 7,
		/// <summary>WAVE_FORMAT_DTS		Microsoft Corporation</summary>
		Dts = 8,
		/// <summary>WAVE_FORMAT_DRM		Microsoft Corporation</summary>
		Drm = 9,
		/// <summary>WAVE_FORMAT_WMAVOICE9 </summary>
		WmaVoice9 = 10,
		/// <summary>WAVE_FORMAT_OKI_ADPCM	OKI</summary>
		OkiAdpcm = 16,
		/// <summary>WAVE_FORMAT_DVI_ADPCM	Intel Corporation</summary>
		DviAdpcm = 17,
		/// <summary>WAVE_FORMAT_IMA_ADPCM  Intel Corporation</summary>
		ImaAdpcm = DviAdpcm,
		/// <summary>WAVE_FORMAT_MEDIASPACE_ADPCM Videologic</summary>
		MediaspaceAdpcm = 18,
		/// <summary>WAVE_FORMAT_SIERRA_ADPCM Sierra Semiconductor Corp </summary>
		SierraAdpcm = 19,
		/// <summary>WAVE_FORMAT_G723_ADPCM Antex Electronics Corporation </summary>
		G723Adpcm = 20,
		/// <summary>WAVE_FORMAT_DIGISTD DSP Solutions, Inc.</summary>
		DigiStd = 21,
		/// <summary>WAVE_FORMAT_DIGIFIX DSP Solutions, Inc.</summary>
		DigiFix = 22,
		/// <summary>WAVE_FORMAT_DIALOGIC_OKI_ADPCM Dialogic Corporation</summary>
		DialogicOkiAdpcm = 23,
		/// <summary>WAVE_FORMAT_MEDIAVISION_ADPCM Media Vision, Inc.</summary>
		MediaVisionAdpcm = 24,
		/// <summary>WAVE_FORMAT_CU_CODEC Hewlett-Packard Company </summary>
		CUCodec = 25,
		/// <summary>WAVE_FORMAT_YAMAHA_ADPCM Yamaha Corporation of America</summary>
		YamahaAdpcm = 32,
		/// <summary>WAVE_FORMAT_SONARC Speech Compression</summary>
		SonarC = 33,
		/// <summary>WAVE_FORMAT_DSPGROUP_TRUESPEECH DSP Group, Inc </summary>
		DspGroupTrueSpeech = 34,
		/// <summary>WAVE_FORMAT_ECHOSC1 Echo Speech Corporation</summary>
		EchoSpeechCorporation1 = 35,
		/// <summary>WAVE_FORMAT_AUDIOFILE_AF36, Virtual Music, Inc.</summary>
		AudioFileAf36 = 36,
		/// <summary>WAVE_FORMAT_APTX Audio Processing Technology</summary>
		Aptx = 37,
		/// <summary>WAVE_FORMAT_AUDIOFILE_AF10, Virtual Music, Inc.</summary>
		AudioFileAf10 = 38,
		/// <summary>WAVE_FORMAT_PROSODY_1612, Aculab plc</summary>
		Prosody1612 = 39,
		/// <summary>WAVE_FORMAT_LRC, Merging Technologies S.A. </summary>
		Lrc = 40,
		/// <summary>WAVE_FORMAT_DOLBY_AC2, Dolby Laboratories</summary>
		DolbyAc2 = 48,
		/// <summary>WAVE_FORMAT_GSM610, Microsoft Corporation</summary>
		Gsm610 = 49,
		/// <summary>WAVE_FORMAT_MSNAUDIO, Microsoft Corporation</summary>
		MsnAudio = 50,
		/// <summary>WAVE_FORMAT_ANTEX_ADPCME, Antex Electronics Corporation</summary>
		AntexAdpcme = 51,
		/// <summary>WAVE_FORMAT_CONTROL_RES_VQLPC, Control Resources Limited </summary>
		ControlResVqlpc = 52,
		/// <summary>WAVE_FORMAT_DIGIREAL, DSP Solutions, Inc. </summary>
		DigiReal = 53,
		/// <summary>WAVE_FORMAT_DIGIADPCM, DSP Solutions, Inc.</summary>
		DigiAdpcm = 54,
		/// <summary>WAVE_FORMAT_CONTROL_RES_CR10, Control Resources Limited</summary>
		ControlResCr10 = 55,
		/// <summary></summary>
		WAVE_FORMAT_NMS_VBXADPCM = 56,
		/// <summary></summary>
		WAVE_FORMAT_CS_IMAADPCM = 57,
		/// <summary></summary>
		WAVE_FORMAT_ECHOSC3 = 58,
		/// <summary></summary>
		WAVE_FORMAT_ROCKWELL_ADPCM = 59,
		/// <summary></summary>
		WAVE_FORMAT_ROCKWELL_DIGITALK = 60,
		/// <summary></summary>
		WAVE_FORMAT_XEBEC = 61,
		/// <summary></summary>
		WAVE_FORMAT_G721_ADPCM = 64,
		/// <summary></summary>
		WAVE_FORMAT_G728_CELP = 65,
		/// <summary></summary>
		WAVE_FORMAT_MSG723 = 66,
		/// <summary>WAVE_FORMAT_MPEG, Microsoft Corporation </summary>
		Mpeg = 80,
		/// <summary></summary>
		WAVE_FORMAT_RT24 = 82,
		/// <summary></summary>
		WAVE_FORMAT_PAC = 83,
		/// <summary>WAVE_FORMAT_MPEGLAYER3, ISO/MPEG Layer3 Format Tag </summary>
		MpegLayer3 = 85,
		/// <summary></summary>
		WAVE_FORMAT_LUCENT_G723 = 89,
		/// <summary></summary>
		WAVE_FORMAT_CIRRUS = 96,
		/// <summary></summary>
		WAVE_FORMAT_ESPCM = 97,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE = 98,
		/// <summary></summary>
		WAVE_FORMAT_CANOPUS_ATRAC = 99,
		/// <summary></summary>
		WAVE_FORMAT_G726_ADPCM = 100,
		/// <summary></summary>
		WAVE_FORMAT_G722_ADPCM = 101,
		/// <summary></summary>
		WAVE_FORMAT_DSAT_DISPLAY = 103,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_BYTE_ALIGNED = 105,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_AC8 = 112,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_AC10 = 113,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_AC16 = 114,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_AC20 = 115,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_RT24 = 116,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_RT29 = 117,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_RT29HW = 118,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_VR12 = 119,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_VR18 = 120,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_TQ40 = 121,
		/// <summary></summary>
		WAVE_FORMAT_SOFTSOUND = 128,
		/// <summary></summary>
		WAVE_FORMAT_VOXWARE_TQ60 = 129,
		/// <summary></summary>
		WAVE_FORMAT_MSRT24 = 130,
		/// <summary></summary>
		WAVE_FORMAT_G729A = 131,
		/// <summary></summary>
		WAVE_FORMAT_MVI_MVI2 = 132,
		/// <summary></summary>
		WAVE_FORMAT_DF_G726 = 133,
		/// <summary></summary>
		WAVE_FORMAT_DF_GSM610 = 134,
		/// <summary></summary>
		WAVE_FORMAT_ISIAUDIO = 136,
		/// <summary></summary>
		WAVE_FORMAT_ONLIVE = 137,
		/// <summary></summary>
		WAVE_FORMAT_SBC24 = 145,
		/// <summary></summary>
		WAVE_FORMAT_DOLBY_AC3_SPDIF = 146,
		/// <summary></summary>
		WAVE_FORMAT_MEDIASONIC_G723 = 147,
		/// <summary></summary>
		WAVE_FORMAT_PROSODY_8KBPS = 148,
		/// <summary></summary>
		WAVE_FORMAT_ZYXEL_ADPCM = 151,
		/// <summary></summary>
		WAVE_FORMAT_PHILIPS_LPCBB = 152,
		/// <summary></summary>
		WAVE_FORMAT_PACKED = 153,
		/// <summary></summary>
		WAVE_FORMAT_MALDEN_PHONYTALK = 160,
		/// <summary>WAVE_FORMAT_GSM</summary>
		Gsm = 161,
		/// <summary>WAVE_FORMAT_G729</summary>
		G729 = 162,
		/// <summary>WAVE_FORMAT_G723</summary>
		G723 = 163,
		/// <summary>WAVE_FORMAT_ACELP</summary>
		Acelp = 164,
		/// <summary>
		/// WAVE_FORMAT_RAW_AAC1
		/// </summary>
		RawAac = 255,
		/// <summary></summary>
		WAVE_FORMAT_RHETOREX_ADPCM = 256,
		/// <summary></summary>
		WAVE_FORMAT_IRAT = 257,
		/// <summary></summary>
		WAVE_FORMAT_VIVO_G723 = 273,
		/// <summary></summary>
		WAVE_FORMAT_VIVO_SIREN = 274,
		/// <summary></summary>
		WAVE_FORMAT_DIGITAL_G723 = 291,
		/// <summary></summary>
		WAVE_FORMAT_SANYO_LD_ADPCM = 293,
		/// <summary></summary>
		WAVE_FORMAT_SIPROLAB_ACEPLNET = 304,
		/// <summary></summary>
		WAVE_FORMAT_SIPROLAB_ACELP4800 = 305,
		/// <summary></summary>
		WAVE_FORMAT_SIPROLAB_ACELP8V3 = 306,
		/// <summary></summary>
		WAVE_FORMAT_SIPROLAB_G729 = 307,
		/// <summary></summary>
		WAVE_FORMAT_SIPROLAB_G729A = 308,
		/// <summary></summary>
		WAVE_FORMAT_SIPROLAB_KELVIN = 309,
		/// <summary></summary>
		WAVE_FORMAT_G726ADPCM = 320,
		/// <summary></summary>
		WAVE_FORMAT_QUALCOMM_PUREVOICE = 336,
		/// <summary></summary>
		WAVE_FORMAT_QUALCOMM_HALFRATE = 337,
		/// <summary></summary>
		WAVE_FORMAT_TUBGSM = 341,
		/// <summary></summary>
		WAVE_FORMAT_MSAUDIO1 = 352,
		/// <summary>
		/// Windows Media Audio, WAVE_FORMAT_WMAUDIO2, Microsoft Corporation
		/// </summary>
		WindowsMediaAudio = 353,
		/// <summary>
		/// Windows Media Audio Professional WAVE_FORMAT_WMAUDIO3, Microsoft Corporation
		/// </summary>
		WindowsMediaAudioProfessional = 354,
		/// <summary>
		/// Windows Media Audio Lossless, WAVE_FORMAT_WMAUDIO_LOSSLESS
		/// </summary>
		WindowsMediaAudioLosseless = 355,
		/// <summary>
		/// Windows Media Audio Professional over SPDIF WAVE_FORMAT_WMASPDIF (0x0164)
		/// </summary>
		WindowsMediaAudioSpdif = 356,
		/// <summary></summary>
		WAVE_FORMAT_UNISYS_NAP_ADPCM = 368,
		/// <summary></summary>
		WAVE_FORMAT_UNISYS_NAP_ULAW = 369,
		/// <summary></summary>
		WAVE_FORMAT_UNISYS_NAP_ALAW = 370,
		/// <summary></summary>
		WAVE_FORMAT_UNISYS_NAP_16K = 371,
		/// <summary></summary>
		WAVE_FORMAT_CREATIVE_ADPCM = 512,
		/// <summary></summary>
		WAVE_FORMAT_CREATIVE_FASTSPEECH8 = 514,
		/// <summary></summary>
		WAVE_FORMAT_CREATIVE_FASTSPEECH10 = 515,
		/// <summary></summary>
		WAVE_FORMAT_UHER_ADPCM = 528,
		/// <summary></summary>
		WAVE_FORMAT_QUARTERDECK = 544,
		/// <summary></summary>
		WAVE_FORMAT_ILINK_VC = 560,
		/// <summary></summary>
		WAVE_FORMAT_RAW_SPORT = 576,
		/// <summary></summary>
		WAVE_FORMAT_ESST_AC3 = 577,
		/// <summary></summary>
		WAVE_FORMAT_IPI_HSX = 592,
		/// <summary></summary>
		WAVE_FORMAT_IPI_RPELP = 593,
		/// <summary></summary>
		WAVE_FORMAT_CS2 = 608,
		/// <summary></summary>
		WAVE_FORMAT_SONY_SCX = 624,
		/// <summary></summary>
		WAVE_FORMAT_FM_TOWNS_SND = 768,
		/// <summary></summary>
		WAVE_FORMAT_BTV_DIGITAL = 1024,
		/// <summary></summary>
		WAVE_FORMAT_QDESIGN_MUSIC = 1104,
		/// <summary></summary>
		WAVE_FORMAT_VME_VMPCM = 1664,
		/// <summary></summary>
		WAVE_FORMAT_TPC = 1665,
		/// <summary></summary>
		WAVE_FORMAT_OLIGSM = 4096,
		/// <summary></summary>
		WAVE_FORMAT_OLIADPCM = 4097,
		/// <summary></summary>
		WAVE_FORMAT_OLICELP = 4098,
		/// <summary></summary>
		WAVE_FORMAT_OLISBC = 4099,
		/// <summary></summary>
		WAVE_FORMAT_OLIOPR = 4100,
		/// <summary></summary>
		WAVE_FORMAT_LH_CODEC = 4352,
		/// <summary></summary>
		WAVE_FORMAT_NORRIS = 5120,
		/// <summary></summary>
		WAVE_FORMAT_SOUNDSPACE_MUSICOMPRESS = 5376,
		/// <summary>
		/// Advanced Audio Coding (AAC) audio in Audio Data Transport Stream (ADTS) format.
		/// The format block is a WAVEFORMATEX structure with wFormatTag equal to WAVE_FORMAT_MPEG_ADTS_AAC.
		/// </summary>
		/// <remarks>
		/// The WAVEFORMATEX structure specifies the core AAC-LC sample rate and number of channels, 
		/// prior to applying spectral band replication (SBR) or parametric stereo (PS) tools, if present.
		/// No additional data is required after the WAVEFORMATEX structure.
		/// </remarks>
		/// <see>http://msdn.microsoft.com/en-us/library/dd317599%28VS.85%29.aspx</see>
		MPEG_ADTS_AAC = 5632,
		/// <summary></summary>
		/// <remarks>Source wmCodec.h</remarks>
		MPEG_RAW_AAC = 5633,
		/// <summary>
		/// MPEG-4 audio transport stream with a synchronization layer (LOAS) and a multiplex layer (LATM).
		/// The format block is a WAVEFORMATEX structure with wFormatTag equal to WAVE_FORMAT_MPEG_LOAS.
		/// </summary>
		/// <remarks>
		/// The WAVEFORMATEX structure specifies the core AAC-LC sample rate and number of channels, 
		/// prior to applying spectral SBR or PS tools, if present.
		/// No additional data is required after the WAVEFORMATEX structure.
		/// </remarks>
		/// <see>http://msdn.microsoft.com/en-us/library/dd317599%28VS.85%29.aspx</see>
		MPEG_LOAS = 5634,
		/// <summary>NOKIA_MPEG_ADTS_AAC</summary>
		/// <remarks>Source wmCodec.h</remarks>
		NOKIA_MPEG_ADTS_AAC = 5640,
		/// <summary>NOKIA_MPEG_RAW_AAC</summary>
		/// <remarks>Source wmCodec.h</remarks>
		NOKIA_MPEG_RAW_AAC = 5641,
		/// <summary>VODAFONE_MPEG_ADTS_AAC</summary>
		/// <remarks>Source wmCodec.h</remarks>
		VODAFONE_MPEG_ADTS_AAC = 5642,
		/// <summary>VODAFONE_MPEG_RAW_AAC</summary>
		/// <remarks>Source wmCodec.h</remarks>
		VODAFONE_MPEG_RAW_AAC = 5643,
		/// <summary>
		/// High-Efficiency Advanced Audio Coding (HE-AAC) stream.
		/// The format block is an HEAACWAVEFORMAT structure.
		/// </summary>
		/// <see>http://msdn.microsoft.com/en-us/library/dd317599%28VS.85%29.aspx</see>
		MPEG_HEAAC = 5648,
		/// <summary>WAVE_FORMAT_DVM</summary>
		WAVE_FORMAT_DVM = 8192,
		/// <summary>WAVE_FORMAT_VORBIS1 "Og" Original stream compatible</summary>
		Vorbis1 = 26447,
		/// <summary>WAVE_FORMAT_VORBIS2 "Pg" Have independent header</summary>
		Vorbis2 = 26448,
		/// <summary>WAVE_FORMAT_VORBIS3 "Qg" Have no codebook header</summary>
		Vorbis3 = 26449,
		/// <summary>WAVE_FORMAT_VORBIS1P "og" Original stream compatible</summary>
		Vorbis1P = 26479,
		/// <summary>WAVE_FORMAT_VORBIS2P "pg" Have independent headere</summary>
		Vorbis2P = 26480,
		/// <summary>WAVE_FORMAT_VORBIS3P "qg" Have no codebook header</summary>
		Vorbis3P = 26481,
		/// <summary>WAVE_FORMAT_EXTENSIBLE</summary>
		Extensible = 65534,
		/// <summary></summary>
		WAVE_FORMAT_DEVELOPMENT = ushort.MaxValue
	}
	/// <summary>
	/// WaveFormatExtensible
	/// http://www.microsoft.com/whdc/device/audio/multichaud.mspx
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class WaveFormatExtensible : WaveFormat
	{
		private short wValidBitsPerSample;

		private int dwChannelMask;

		private Guid subFormat;

		/// <summary>
		/// SubFormat (may be one of AudioMediaSubtypes)
		/// </summary>
		public Guid SubFormat => subFormat;

		/// <summary>
		/// Parameterless constructor for marshalling
		/// </summary>
		private WaveFormatExtensible()
		{
		}

		/// <summary>
		/// Creates a new WaveFormatExtensible for PCM or IEEE
		/// </summary>
		public WaveFormatExtensible(int rate, int bits, int channels)
			: base(rate, bits, channels)
		{
			waveFormatTag = WaveFormatEncoding.Extensible;
			extraSize = 22;
			wValidBitsPerSample = (short)bits;
			for (int i = 0; i < channels; i++)
			{
				dwChannelMask |= 1 << i;
			}
			if (bits == 32)
			{
				subFormat = AudioMediaSubtypes.MEDIASUBTYPE_IEEE_FLOAT;
			}
			else
			{
				subFormat = AudioMediaSubtypes.MEDIASUBTYPE_PCM;
			}
		}

		/// <summary>
		/// WaveFormatExtensible for PCM or floating point can be awkward to work with
		/// This creates a regular WaveFormat structure representing the same audio format
		/// Returns the WaveFormat unchanged for non PCM or IEEE float
		/// </summary>
		/// <returns></returns>
		public WaveFormat ToStandardWaveFormat()
		{
			if (subFormat == AudioMediaSubtypes.MEDIASUBTYPE_IEEE_FLOAT && bitsPerSample == 32)
			{
				return WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);
			}
			if (subFormat == AudioMediaSubtypes.MEDIASUBTYPE_PCM)
			{
				return new WaveFormat(sampleRate, bitsPerSample, channels);
			}
			return this;
		}

		/// <summary>
		/// Serialize
		/// </summary>
		/// <param name="writer"></param>
		public override void Serialize(BinaryWriter writer)
		{
			base.Serialize(writer);
			writer.Write(wValidBitsPerSample);
			writer.Write(dwChannelMask);
			byte[] array = subFormat.ToByteArray();
			writer.Write(array, 0, array.Length);
		}

		/// <summary>
		/// String representation
		/// </summary>
		public override string ToString()
		{
			return "WAVE_FORMAT_EXTENSIBLE " + AudioMediaSubtypes.GetAudioSubtypeName(subFormat) + " " + $"{SampleRate}Hz {Channels} channels {BitsPerSample} bit";
		}
	}
	/// <summary>
	/// This class used for marshalling from unmanaged code
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public class WaveFormatExtraData : WaveFormat
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
		private byte[] extraData = new byte[100];

		/// <summary>
		/// Allows the extra data to be read
		/// </summary>
		public byte[] ExtraData => extraData;

		/// <summary>
		/// parameterless constructor for marshalling
		/// </summary>
		internal WaveFormatExtraData()
		{
		}

		/// <summary>
		/// Reads this structure from a BinaryReader
		/// </summary>
		public WaveFormatExtraData(BinaryReader reader)
			: base(reader)
		{
			ReadExtraData(reader);
		}

		internal void ReadExtraData(BinaryReader reader)
		{
			if (extraSize > 0)
			{
				reader.Read(extraData, 0, extraSize);
			}
		}

		/// <summary>
		/// Writes this structure to a BinaryWriter
		/// </summary>
		public override void Serialize(BinaryWriter writer)
		{
			base.Serialize(writer);
			if (extraSize > 0)
			{
				writer.Write(extraData, 0, extraSize);
			}
		}
	}
	/// <summary>
	/// Generic interface for wave recording
	/// </summary>
	public interface IWaveIn : IDisposable
	{
		/// <summary>
		/// Recording WaveFormat
		/// </summary>
		WaveFormat WaveFormat { get; set; }

		/// <summary>
		/// Indicates recorded data is available 
		/// </summary>
		event EventHandler<WaveInEventArgs> DataAvailable;

		/// <summary>
		/// Indicates that all recorded data has now been received.
		/// </summary>
		event EventHandler<StoppedEventArgs> RecordingStopped;

		/// <summary>
		/// Start Recording
		/// </summary>
		void StartRecording();

		/// <summary>
		/// Stop Recording
		/// </summary>
		void StopRecording();
	}
	/// <summary>
	/// Event Args for WaveInStream event
	/// </summary>
	public class WaveInEventArgs : EventArgs
	{
		private byte[] buffer;

		private int bytes;

		/// <summary>
		/// Buffer containing recorded data. Note that it might not be completely
		/// full. <seealso cref="P:NAudio.Wave.WaveInEventArgs.BytesRecorded" />
		/// </summary>
		public byte[] Buffer => buffer;

		/// <summary>
		/// The number of recorded bytes in Buffer. <seealso cref="P:NAudio.Wave.WaveInEventArgs.Buffer" />
		/// </summary>
		public int BytesRecorded => bytes;

		/// <summary>
		/// Creates new WaveInEventArgs
		/// </summary>
		public WaveInEventArgs(byte[] buffer, int bytes)
		{
			this.buffer = buffer;
			this.bytes = bytes;
		}
	}
	/// <summary>
	/// This class writes audio data to a .aif file on disk
	/// </summary>
	public class AiffFileWriter : Stream
	{
		private Stream outStream;

		private BinaryWriter writer;

		private long dataSizePos;

		private long commSampleCountPos;

		private long dataChunkSize = 8L;

		private WaveFormat format;

		private string filename;

		private byte[] value24 = new byte[3];

		/// <summary>
		/// The aiff file name or null if not applicable
		/// </summary>
		public string Filename => filename;

		/// <summary>
		/// Number of bytes of audio in the data chunk
		/// </summary>
		public override long Length => dataChunkSize;

		/// <summary>
		/// WaveFormat of this aiff file
		/// </summary>
		public WaveFormat WaveFormat => format;

		/// <summary>
		/// Returns false: Cannot read from a AiffFileWriter
		/// </summary>
		public override bool CanRead => false;

		/// <summary>
		/// Returns true: Can write to a AiffFileWriter
		/// </summary>
		public override bool CanWrite => true;

		/// <summary>
		/// Returns false: Cannot seek within a AiffFileWriter
		/// </summary>
		public override bool CanSeek => false;

		/// <summary>
		/// Gets the Position in the AiffFile (i.e. number of bytes written so far)
		/// </summary>
		public override long Position
		{
			get
			{
				return dataChunkSize;
			}
			set
			{
				throw new InvalidOperationException("Repositioning an AiffFileWriter is not supported");
			}
		}

		/// <summary>
		/// Creates an Aiff file by reading all the data from a WaveProvider
		/// BEWARE: the WaveProvider MUST return 0 from its Read method when it is finished,
		/// or the Aiff File will grow indefinitely.
		/// </summary>
		/// <param name="filename">The filename to use</param>
		/// <param name="sourceProvider">The source WaveProvider</param>
		public static void CreateAiffFile(string filename, WaveStream sourceProvider)
		{
			using AiffFileWriter aiffFileWriter = new AiffFileWriter(filename, sourceProvider.WaveFormat);
			byte[] array = new byte[16384];
			while (sourceProvider.Position < sourceProvider.Length)
			{
				int count = Math.Min((int)(sourceProvider.Length - sourceProvider.Position), array.Length);
				int num = sourceProvider.Read(array, 0, count);
				if (num == 0)
				{
					break;
				}
				aiffFileWriter.Write(array, 0, num);
			}
		}

		/// <summary>
		/// AiffFileWriter that actually writes to a stream
		/// </summary>
		/// <param name="outStream">Stream to be written to</param>
		/// <param name="format">Wave format to use</param>
		public AiffFileWriter(Stream outStream, WaveFormat format)
		{
			this.outStream = outStream;
			this.format = format;
			writer = new BinaryWriter(outStream, Encoding.UTF8);
			writer.Write(Encoding.UTF8.GetBytes("FORM"));
			writer.Write(0);
			writer.Write(Encoding.UTF8.GetBytes("AIFF"));
			CreateCommChunk();
			WriteSsndChunkHeader();
		}

		/// <summary>
		/// Creates a new AiffFileWriter
		/// </summary>
		/// <param name="filename">The filename to write to</param>
		/// <param name="format">The Wave Format of the output data</param>
		public AiffFileWriter(string filename, WaveFormat format)
			: this(new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.Read), format)
		{
			this.filename = filename;
		}

		private void WriteSsndChunkHeader()
		{
			writer.Write(Encoding.UTF8.GetBytes("SSND"));
			dataSizePos = outStream.Position;
			writer.Write(0);
			writer.Write(0);
			writer.Write(SwapEndian(format.BlockAlign));
		}

		private byte[] SwapEndian(short n)
		{
			return new byte[2]
			{
				(byte)(n >> 8),
				(byte)(n & 0xFF)
			};
		}

		private byte[] SwapEndian(int n)
		{
			return new byte[4]
			{
				(byte)((n >> 24) & 0xFF),
				(byte)((n >> 16) & 0xFF),
				(byte)((n >> 8) & 0xFF),
				(byte)(n & 0xFF)
			};
		}

		private void CreateCommChunk()
		{
			writer.Write(Encoding.UTF8.GetBytes("COMM"));
			writer.Write(SwapEndian(18));
			writer.Write(SwapEndian((short)format.Channels));
			commSampleCountPos = outStream.Position;
			writer.Write(0);
			writer.Write(SwapEndian((short)format.BitsPerSample));
			writer.Write(IEEE.ConvertToIeeeExtended(format.SampleRate));
		}

		/// <summary>
		/// Read is not supported for a AiffFileWriter
		/// </summary>
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new InvalidOperationException("Cannot read from an AiffFileWriter");
		}

		/// <summary>
		/// Seek is not supported for a AiffFileWriter
		/// </summary>
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new InvalidOperationException("Cannot seek within an AiffFileWriter");
		}

		/// <summary>
		/// SetLength is not supported for AiffFileWriter
		/// </summary>
		/// <param name="value"></param>
		public override void SetLength(long value)
		{
			throw new InvalidOperationException("Cannot set length of an AiffFileWriter");
		}

		/// <summary>
		/// Appends bytes to the AiffFile (assumes they are already in the correct format)
		/// </summary>
		/// <param name="data">the buffer containing the wave data</param>
		/// <param name="offset">the offset from which to start writing</param>
		/// <param name="count">the number of bytes to write</param>
		public override void Write(byte[] data, int offset, int count)
		{
			byte[] array = new byte[data.Length];
			int num = format.BitsPerSample / 8;
			for (int i = 0; i < data.Length; i++)
			{
				int num2 = (int)Math.Floor((double)i / (double)num) * num + (num - i % num - 1);
				array[i] = data[num2];
			}
			outStream.Write(array, offset, count);
			dataChunkSize += count;
		}

		/// <summary>
		/// Writes a single sample to the Aiff file
		/// </summary>
		/// <param name="sample">the sample to write (assumed floating point with 1.0f as max value)</param>
		public void WriteSample(float sample)
		{
			if (WaveFormat.BitsPerSample == 16)
			{
				writer.Write(SwapEndian((short)(32767f * sample)));
				dataChunkSize += 2L;
			}
			else if (WaveFormat.BitsPerSample == 24)
			{
				byte[] bytes = BitConverter.GetBytes((int)(2.1474836E+09f * sample));
				value24[2] = bytes[1];
				value24[1] = bytes[2];
				value24[0] = bytes[3];
				writer.Write(value24);
				dataChunkSize += 3L;
			}
			else
			{
				if (WaveFormat.BitsPerSample != 32 || WaveFormat.Encoding != WaveFormatEncoding.Extensible)
				{
					throw new InvalidOperationException("Only 16, 24 or 32 bit PCM or IEEE float audio data supported");
				}
				writer.Write(SwapEndian(65535 * (int)sample));
				dataChunkSize += 4L;
			}
		}

		/// <summary>
		/// Writes 32 bit floating point samples to the Aiff file
		/// They will be converted to the appropriate bit depth depending on the WaveFormat of the AIF file
		/// </summary>
		/// <param name="samples">The buffer containing the floating point samples</param>
		/// <param name="offset">The offset from which to start writing</param>
		/// <param name="count">The number of floating point samples to write</param>
		public void WriteSamples(float[] samples, int offset, int count)
		{
			for (int i = 0; i < count; i++)
			{
				WriteSample(samples[offset + i]);
			}
		}

		/// <summary>
		/// Writes 16 bit samples to the Aiff file
		/// </summary>
		/// <param name="samples">The buffer containing the 16 bit samples</param>
		/// <param name="offset">The offset from which to start writing</param>
		/// <param name="count">The number of 16 bit samples to write</param>
		public void WriteSamples(short[] samples, int offset, int count)
		{
			if (WaveFormat.BitsPerSample == 16)
			{
				for (int i = 0; i < count; i++)
				{
					writer.Write(SwapEndian(samples[i + offset]));
				}
				dataChunkSize += count * 2;
			}
			else if (WaveFormat.BitsPerSample == 24)
			{
				for (int j = 0; j < count; j++)
				{
					byte[] bytes = BitConverter.GetBytes(65535 * samples[j + offset]);
					value24[2] = bytes[1];
					value24[1] = bytes[2];
					value24[0] = bytes[3];
					writer.Write(value24);
				}
				dataChunkSize += count * 3;
			}
			else
			{
				if (WaveFormat.BitsPerSample != 32 || WaveFormat.Encoding != WaveFormatEncoding.Extensible)
				{
					throw new InvalidOperationException("Only 16, 24 or 32 bit PCM audio data supported");
				}
				for (int k = 0; k < count; k++)
				{
					writer.Write(SwapEndian(65535 * samples[k + offset]));
				}
				dataChunkSize += count * 4;
			}
		}

		/// <summary>
		/// Ensures data is written to disk
		/// </summary>
		public override void Flush()
		{
			writer.Flush();
		}

		/// <summary>
		/// Actually performs the close,making sure the header contains the correct data
		/// </summary>
		/// <param name="disposing">True if called from <see>Dispose</see></param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && outStream != null)
			{
				try
				{
					UpdateHeader(writer);
				}
				finally
				{
					outStream.Dispose();
					outStream = null;
				}
			}
		}

		/// <summary>
		/// Updates the header with file size information
		/// </summary>
		protected virtual void UpdateHeader(BinaryWriter writer)
		{
			Flush();
			writer.Seek(4, SeekOrigin.Begin);
			writer.Write(SwapEndian((int)(outStream.Length - 8)));
			UpdateCommChunk(writer);
			UpdateSsndChunk(writer);
		}

		private void UpdateCommChunk(BinaryWriter writer)
		{
			writer.Seek((int)commSampleCountPos, SeekOrigin.Begin);
			writer.Write(SwapEndian((int)(dataChunkSize * 8 / format.BitsPerSample / format.Channels)));
		}

		private void UpdateSsndChunk(BinaryWriter writer)
		{
			writer.Seek((int)dataSizePos, SeekOrigin.Begin);
			writer.Write(SwapEndian((int)dataChunkSize));
		}

		/// <summary>
		/// Finaliser - should only be called if the user forgot to close this AiffFileWriter
		/// </summary>
		~AiffFileWriter()
		{
			Dispose(disposing: false);
		}
	}
	/// <summary>
	/// https://tech.ebu.ch/docs/tech/tech3285.pdf
	/// </summary>
	public class BextChunkInfo
	{
		/// <summary>
		/// Description (max 256 chars)
		/// </summary>
		public string Description { get; set; }

		/// <summary>
		/// Originator (max 32 chars)
		/// </summary>
		public string Originator { get; set; }

		/// <summary>
		/// Originator Reference (max 32 chars)
		/// </summary>
		public string OriginatorReference { get; set; }

		/// <summary>
		/// Originator Date Time
		/// </summary>
		public DateTime OriginationDateTime { get; set; }

		/// <summary>
		/// Origination Date as string
		/// </summary>
		public string OriginationDate => OriginationDateTime.ToString("yyyy-MM-dd");

		/// <summary>
		/// Origination as time
		/// </summary>
		public string OriginationTime => OriginationDateTime.ToString("HH:mm:ss");

		/// <summary>
		/// Time reference (first sample count since midnight)
		/// </summary>
		public long TimeReference { get; set; }

		/// <summary>
		/// version 2 has loudness stuff which we don't know so using version 1
		/// </summary>
		public ushort Version => 1;

		/// <summary>
		/// 64 bytes http://en.wikipedia.org/wiki/UMID
		/// </summary>
		public string UniqueMaterialIdentifier { get; set; }

		/// <summary>
		/// for version 2 = 180 bytes (10 before are loudness values), using version 1 = 190 bytes
		/// </summary>
		public byte[] Reserved { get; }

		/// <summary>
		/// Coding history arbitrary length string at end of structure
		/// http://www.ebu.ch/CMSimages/fr/tec_text_r98-1999_tcm7-4709.pdf
		/// A=PCM,F=48000,W=16,M=stereo,T=original,CR/LF
		/// </summary>
		public string CodingHistory { get; set; }

		/// <summary>
		/// Constructs a new BextChunkInfo
		/// </summary>
		public BextChunkInfo()
		{
			Reserved = new byte[190];
		}
	}
	/// <summary>
	/// Broadcast WAVE File Writer
	/// </summary>
	public class BwfWriter : IDisposable
	{
		private readonly WaveFormat format;

		private readonly BinaryWriter writer;

		private readonly long dataChunkSizePosition;

		private long dataLength;

		private bool isDisposed;

		/// <summary>
		/// Createa a new BwfWriter
		/// </summary>
		/// <param name="filename">Rarget filename</param>
		/// <param name="format">WaveFormat</param>
		/// <param name="bextChunkInfo">Chunk information</param>
		public BwfWriter(string filename, WaveFormat format, BextChunkInfo bextChunkInfo)
		{
			this.format = format;
			writer = new BinaryWriter(File.OpenWrite(filename));
			writer.Write(Encoding.UTF8.GetBytes("RIFF"));
			writer.Write(0);
			writer.Write(Encoding.UTF8.GetBytes("WAVE"));
			writer.Write(Encoding.UTF8.GetBytes("JUNK"));
			writer.Write(28);
			writer.Write(0L);
			writer.Write(0L);
			writer.Write(0L);
			writer.Write(0);
			writer.Write(Encoding.UTF8.GetBytes("bext"));
			byte[] bytes = Encoding.ASCII.GetBytes(bextChunkInfo.CodingHistory ?? "");
			int num = 602 + bytes.Length;
			if (num % 2 != 0)
			{
				num++;
			}
			writer.Write(num);
			_ = writer.BaseStream.Position;
			writer.Write(GetAsBytes(bextChunkInfo.Description, 256));
			writer.Write(GetAsBytes(bextChunkInfo.Originator, 32));
			writer.Write(GetAsBytes(bextChunkInfo.OriginatorReference, 32));
			writer.Write(GetAsBytes(bextChunkInfo.OriginationDate, 10));
			writer.Write(GetAsBytes(bextChunkInfo.OriginationTime, 8));
			writer.Write(bextChunkInfo.TimeReference);
			writer.Write(bextChunkInfo.Version);
			writer.Write(GetAsBytes(bextChunkInfo.UniqueMaterialIdentifier, 64));
			writer.Write(bextChunkInfo.Reserved);
			writer.Write(bytes);
			if (bytes.Length % 2 != 0)
			{
				writer.Write((byte)0);
			}
			writer.Write(Encoding.UTF8.GetBytes("fmt "));
			format.Serialize(writer);
			writer.Write(Encoding.UTF8.GetBytes("data"));
			dataChunkSizePosition = writer.BaseStream.Position;
			writer.Write(-1);
		}

		/// <summary>
		/// Write audio data to this BWF
		/// </summary>
		public void Write(byte[] buffer, int offset, int count)
		{
			if (isDisposed)
			{
				throw new ObjectDisposedException("This BWF Writer already disposed");
			}
			writer.Write(buffer, offset, count);
			dataLength += count;
		}

		/// <summary>
		/// Flush writer, and fix up header sizes
		/// </summary>
		public void Flush()
		{
			if (isDisposed)
			{
				throw new ObjectDisposedException("This BWF Writer already disposed");
			}
			writer.Flush();
			FixUpChunkSizes(restorePosition: true);
		}

		private void FixUpChunkSizes(bool restorePosition)
		{
			long position = writer.BaseStream.Position;
			bool flag = dataLength > int.MaxValue;
			long num = writer.BaseStream.Length - 8;
			if (flag)
			{
				int num2 = format.BitsPerSample / 8 * format.Channels;
				writer.BaseStream.Position = 0L;
				writer.Write(Encoding.UTF8.GetBytes("RF64"));
				writer.Write(-1);
				writer.BaseStream.Position += 4L;
				writer.Write(Encoding.UTF8.GetBytes("ds64"));
				writer.BaseStream.Position += 4L;
				writer.Write(num);
				writer.Write(dataLength);
				writer.Write(dataLength / num2);
			}
			else
			{
				writer.BaseStream.Position = 4L;
				writer.Write((uint)num);
				writer.BaseStream.Position = dataChunkSizePosition;
				writer.Write((uint)dataLength);
			}
			if (restorePosition)
			{
				writer.BaseStream.Position = position;
			}
		}

		/// <summary>
		/// Disposes this writer
		/// </summary>
		public void Dispose()
		{
			if (!isDisposed)
			{
				FixUpChunkSizes(restorePosition: false);
				writer.Dispose();
				isDisposed = true;
			}
		}

		private static byte[] GetAsBytes(string message, int byteSize)
		{
			byte[] array = new byte[byteSize];
			byte[] bytes = Encoding.ASCII.GetBytes(message ?? "");
			Array.Copy(bytes, array, Math.Min(bytes.Length, byteSize));
			return array;
		}
	}
	/// <summary>
	/// A wave file writer that adds cue support
	/// </summary>
	public class CueWaveFileWriter : WaveFileWriter
	{
		private CueList cues;

		/// <summary>
		/// Writes a wave file, including a cues chunk
		/// </summary>
		public CueWaveFileWriter(string fileName, WaveFormat waveFormat)
			: base(fileName, waveFormat)
		{
		}

		/// <summary>
		/// Adds a cue to the Wave file
		/// </summary>
		/// <param name="position">Sample position</param>
		/// <param name="label">Label text</param>
		public void AddCue(int position, string label)
		{
			if (cues == null)
			{
				cues = new CueList();
			}
			cues.Add(new Cue(position, label));
		}

		private void WriteCues(BinaryWriter w)
		{
			if (cues != null)
			{
				int count = cues.GetRiffChunks().Length;
				w.Seek(0, SeekOrigin.End);
				if (w.BaseStream.Length % 2 == 1)
				{
					w.Write((byte)0);
				}
				w.Write(cues.GetRiffChunks(), 0, count);
				w.Seek(4, SeekOrigin.Begin);
				w.Write((int)(w.BaseStream.Length - 8));
			}
		}

		/// <summary>
		/// Updates the header, and writes the cues out
		/// </summary>
		protected override void UpdateHeader(BinaryWriter writer)
		{
			base.UpdateHeader(writer);
			WriteCues(writer);
		}
	}
	/// <summary>
	/// NativeDirectSoundOut using DirectSound COM interop.
	/// Contact author: Alexandre Mutel - alexandre_mutel at yahoo.fr
	/// Modified by: Graham "Gee" Plumb
	/// </summary>
	public class DirectSoundOut : IWavePlayer, IDisposable
	{
		[StructLayout(LayoutKind.Sequential, Pack = 2)]
		internal class BufferDescription
		{
			public int dwSize;

			[MarshalAs(UnmanagedType.U4)]
			public DirectSoundBufferCaps dwFlags;

			public uint dwBufferBytes;

			public int dwReserved;

			public IntPtr lpwfxFormat;

			public Guid guidAlgo;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 2)]
		internal class BufferCaps
		{
			public int dwSize;

			public int dwFlags;

			public int dwBufferBytes;

			public int dwUnlockTransferRate;

			public int dwPlayCpuOverhead;
		}

		internal enum DirectSoundCooperativeLevel : uint
		{
			DSSCL_NORMAL = 1u,
			DSSCL_PRIORITY,
			DSSCL_EXCLUSIVE,
			DSSCL_WRITEPRIMARY
		}

		[Flags]
		internal enum DirectSoundPlayFlags : uint
		{
			DSBPLAY_LOOPING = 1u,
			DSBPLAY_LOCHARDWARE = 2u,
			DSBPLAY_LOCSOFTWARE = 4u,
			DSBPLAY_TERMINATEBY_TIME = 8u,
			DSBPLAY_TERMINATEBY_DISTANCE = 0x10u,
			DSBPLAY_TERMINATEBY_PRIORITY = 0x20u
		}

		internal enum DirectSoundBufferLockFlag : uint
		{
			None,
			FromWriteCursor,
			EntireBuffer
		}

		[Flags]
		internal enum DirectSoundBufferStatus : uint
		{
			DSBSTATUS_PLAYING = 1u,
			DSBSTATUS_BUFFERLOST = 2u,
			DSBSTATUS_LOOPING = 4u,
			DSBSTATUS_LOCHARDWARE = 8u,
			DSBSTATUS_LOCSOFTWARE = 0x10u,
			DSBSTATUS_TERMINATED = 0x20u
		}

		[Flags]
		internal enum DirectSoundBufferCaps : uint
		{
			DSBCAPS_PRIMARYBUFFER = 1u,
			DSBCAPS_STATIC = 2u,
			DSBCAPS_LOCHARDWARE = 4u,
			DSBCAPS_LOCSOFTWARE = 8u,
			DSBCAPS_CTRL3D = 0x10u,
			DSBCAPS_CTRLFREQUENCY = 0x20u,
			DSBCAPS_CTRLPAN = 0x40u,
			DSBCAPS_CTRLVOLUME = 0x80u,
			DSBCAPS_CTRLPOSITIONNOTIFY = 0x100u,
			DSBCAPS_CTRLFX = 0x200u,
			DSBCAPS_STICKYFOCUS = 0x4000u,
			DSBCAPS_GLOBALFOCUS = 0x8000u,
			DSBCAPS_GETCURRENTPOSITION2 = 0x10000u,
			DSBCAPS_MUTE3DATMAXDISTANCE = 0x20000u,
			DSBCAPS_LOCDEFER = 0x40000u
		}

		internal struct DirectSoundBufferPositionNotify
		{
			public uint dwOffset;

			public IntPtr hEventNotify;
		}

		/// <summary>
		/// IDirectSound interface
		/// </summary>
		[ComImport]
		[Guid("279AFA83-4981-11CE-A521-0020AF0BE560")]
		[SuppressUnmanagedCodeSecurity]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface IDirectSound
		{
			void CreateSoundBuffer([In] BufferDescription desc, [MarshalAs(UnmanagedType.Interface)] out object dsDSoundBuffer, IntPtr pUnkOuter);

			void GetCaps(IntPtr caps);

			void DuplicateSoundBuffer([In][MarshalAs(UnmanagedType.Interface)] IDirectSoundBuffer bufferOriginal, [In][MarshalAs(UnmanagedType.Interface)] IDirectSoundBuffer bufferDuplicate);

			void SetCooperativeLevel(IntPtr HWND, [In][MarshalAs(UnmanagedType.U4)] DirectSoundCooperativeLevel dwLevel);

			void Compact();

			void GetSpeakerConfig(IntPtr pdwSpeakerConfig);

			void SetSpeakerConfig(uint pdwSpeakerConfig);

			void Initialize([In][MarshalAs(UnmanagedType.LPStruct)] Guid guid);
		}

		/// <summary>
		/// IDirectSoundBuffer interface
		/// </summary>
		[ComImport]
		[Guid("279AFA85-4981-11CE-A521-0020AF0BE560")]
		[SuppressUnmanagedCodeSecurity]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface IDirectSoundBuffer
		{
			void GetCaps([MarshalAs(UnmanagedType.LPStruct)] BufferCaps pBufferCaps);

			void GetCurrentPosition(out uint currentPlayCursor, out uint currentWriteCursor);

			void GetFormat();

			[return: MarshalAs(UnmanagedType.I4)]
			int GetVolume();

			void GetPan(out uint pan);

			[return: MarshalAs(UnmanagedType.I4)]
			int GetFrequency();

			[return: MarshalAs(UnmanagedType.U4)]
			DirectSoundBufferStatus GetStatus();

			void Initialize([In][MarshalAs(UnmanagedType.Interface)] IDirectSound directSound, [In] BufferDescription desc);

			void Lock(int dwOffset, uint dwBytes, out IntPtr audioPtr1, out int audioBytes1, out IntPtr audioPtr2, out int audioBytes2, [MarshalAs(UnmanagedType.U4)] DirectSoundBufferLockFlag dwFlags);

			void Play(uint dwReserved1, uint dwPriority, [In][MarshalAs(UnmanagedType.U4)] DirectSoundPlayFlags dwFlags);

			void SetCurrentPosition(uint dwNewPosition);

			void SetFormat([In] WaveFormat pcfxFormat);

			void SetVolume(int volume);

			void SetPan(uint pan);

			void SetFrequency(uint frequency);

			void Stop();

			void Unlock(IntPtr pvAudioPtr1, int dwAudioBytes1, IntPtr pvAudioPtr2, int dwAudioBytes2);

			void Restore();
		}

		/// <summary>
		/// IDirectSoundNotify interface
		/// </summary>
		[ComImport]
		[Guid("b0210783-89cd-11d0-af08-00a0c925cd16")]
		[SuppressUnmanagedCodeSecurity]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface IDirectSoundNotify
		{
			void SetNotificationPositions(uint dwPositionNotifies, [In][MarshalAs(UnmanagedType.LPArray)] DirectSoundBufferPositionNotify[] pcPositionNotifies);
		}

		/// <summary>
		/// The DSEnumCallback function is an application-defined callback function that enumerates the DirectSound drivers. 
		/// The system calls this function in response to the application's call to the DirectSoundEnumerate or DirectSoundCaptureEnumerate function.
		/// </summary>
		/// <param name="lpGuid">Address of the GUID that identifies the device being enumerated, or NULL for the primary device. This value can be passed to the DirectSoundCreate8 or DirectSoundCaptureCreate8 function to create a device object for that driver. </param>
		/// <param name="lpcstrDescription">Address of a null-terminated string that provides a textual description of the DirectSound device. </param>
		/// <param name="lpcstrModule">Address of a null-terminated string that specifies the module name of the DirectSound driver corresponding to this device. </param>
		/// <param name="lpContext">Address of application-defined data. This is the pointer passed to DirectSoundEnumerate or DirectSoundCaptureEnumerate as the lpContext parameter. </param>
		/// <returns>Returns TRUE to continue enumerating drivers, or FALSE to stop.</returns>
		private delegate bool DSEnumCallback(IntPtr lpGuid, IntPtr lpcstrDescription, IntPtr lpcstrModule, IntPtr lpContext);

		private PlaybackState playbackState;

		private WaveFormat waveFormat;

		private int samplesTotalSize;

		private int samplesFrameSize;

		private int nextSamplesWriteIndex;

		private int desiredLatency;

		private Guid device;

		private byte[] samples;

		private IWaveProvider waveStream;

		private IDirectSound directSound;

		private IDirectSoundBuffer primarySoundBuffer;

		private IDirectSoundBuffer secondaryBuffer;

		private EventWaitHandle frameEventWaitHandle1;

		private EventWaitHandle frameEventWaitHandle2;

		private EventWaitHandle endEventWaitHandle;

		private Thread notifyThread;

		private SynchronizationContext syncContext;

		private long bytesPlayed;

		private object m_LockObject = new object();

		private static List<DirectSoundDeviceInfo> devices;

		/// <summary>
		/// DirectSound default playback device GUID 
		/// </summary>
		public static readonly Guid DSDEVID_DefaultPlayback = new Guid("DEF00000-9C6D-47ED-AAF1-4DDA8F2B5C03");

		/// <summary>
		/// DirectSound default capture device GUID
		/// </summary>
		public static readonly Guid DSDEVID_DefaultCapture = new Guid("DEF00001-9C6D-47ED-AAF1-4DDA8F2B5C03");

		/// <summary>
		/// DirectSound default device for voice playback
		/// </summary>
		public static readonly Guid DSDEVID_DefaultVoicePlayback = new Guid("DEF00002-9C6D-47ED-AAF1-4DDA8F2B5C03");

		/// <summary>
		/// DirectSound default device for voice capture
		/// </summary>
		public static readonly Guid DSDEVID_DefaultVoiceCapture = new Guid("DEF00003-9C6D-47ED-AAF1-4DDA8F2B5C03");

		/// <summary>
		/// Gets the DirectSound output devices in the system
		/// </summary>
		public static IEnumerable<DirectSoundDeviceInfo> Devices
		{
			get
			{
				devices = new List<DirectSoundDeviceInfo>();
				DirectSoundEnumerate(EnumCallback, IntPtr.Zero);
				return devices;
			}
		}

		/// <summary>
		/// Gets the current position from the wave output device.
		/// </summary>
		public TimeSpan PlaybackPosition => TimeSpan.FromMilliseconds((double)(GetPosition() / (waveFormat.Channels * waveFormat.BitsPerSample / 8)) * 1000.0 / (double)waveFormat.SampleRate);

		/// <summary>
		/// Current playback state
		/// </summary>
		/// <value></value>
		public PlaybackState PlaybackState => playbackState;

		/// <summary>
		/// The volume 1.0 is full scale
		/// </summary>
		/// <value></value>
		public float Volume
		{
			get
			{
				return 1f;
			}
			set
			{
				if (value != 1f)
				{
					throw new InvalidOperationException("Setting volume not supported on DirectSoundOut, adjust the volume on your WaveProvider instead");
				}
			}
		}

		/// <inheritdoc />
		public WaveFormat OutputWaveFormat => waveFormat;

		/// <summary>
		/// Playback Stopped
		/// </summary>
		public event EventHandler<StoppedEventArgs> PlaybackStopped;

		private static bool EnumCallback(IntPtr lpGuid, IntPtr lpcstrDescription, IntPtr lpcstrModule, IntPtr lpContext)
		{
			DirectSoundDeviceInfo directSoundDeviceInfo = new DirectSoundDeviceInfo();
			if (lpGuid == IntPtr.Zero)
			{
				directSoundDeviceInfo.Guid = Guid.Empty;
			}
			else
			{
				byte[] array = new byte[16];
				Marshal.Copy(lpGuid, array, 0, 16);
				directSoundDeviceInfo.Guid = new Guid(array);
			}
			directSoundDeviceInfo.Description = Marshal.PtrToStringAnsi(lpcstrDescription);
			directSoundDeviceInfo.ModuleName = Marshal.PtrToStringAnsi(lpcstrModule);
			devices.Add(directSoundDeviceInfo);
			return true;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NAudio.Wave.DirectSoundOut" /> class.
		/// </summary>
		public DirectSoundOut()
			: this(DSDEVID_DefaultPlayback)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NAudio.Wave.DirectSoundOut" /> class.
		/// </summary>
		public DirectSoundOut(Guid device)
			: this(device, 40)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NAudio.Wave.DirectSoundOut" /> class.
		/// </summary>
		public DirectSoundOut(int latency)
			: this(DSDEVID_DefaultPlayback, latency)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NAudio.Wave.DirectSoundOut" /> class.
		/// (40ms seems to work under Vista).
		/// </summary>
		/// <param name="latency">The latency.</param>
		/// <param name="device">Selected device</param>
		public DirectSoundOut(Guid device, int latency)
		{
			if (device == Guid.Empty)
			{
				device = DSDEVID_DefaultPlayback;
			}
			this.device = device;
			desiredLatency = latency;
			syncContext = SynchronizationContext.Current;
		}

		/// <summary>
		/// Releases unmanaged resources and performs other cleanup operations before the
		/// <see cref="T:NAudio.Wave.DirectSoundOut" /> is reclaimed by garbage collection.
		/// </summary>
		~DirectSoundOut()
		{
			Dispose();
		}

		/// <summary>
		/// Begin playback
		/// </summary>
		public void Play()
		{
			if (playbackState == PlaybackState.Stopped)
			{
				notifyThread = new Thread(PlaybackThreadFunc);
				notifyThread.Priority = ThreadPriority.Normal;
				notifyThread.IsBackground = true;
				notifyThread.Start();
			}
			lock (m_LockObject)
			{
				playbackState = PlaybackState.Playing;
			}
		}

		/// <summary>
		/// Stop playback
		/// </summary>
		public void Stop()
		{
			if (Monitor.TryEnter(m_LockObject, 50))
			{
				playbackState = PlaybackState.Stopped;
				Monitor.Exit(m_LockObject);
			}
			else if (notifyThread != null)
			{
				notifyThread.Abort();
				notifyThread = null;
			}
		}

		/// <summary>
		/// Pause Playback
		/// </summary>
		public void Pause()
		{
			lock (m_LockObject)
			{
				playbackState = PlaybackState.Paused;
			}
		}

		/// <summary>
		/// Gets the current position in bytes from the wave output device.
		/// (n.b. this is not the same thing as the position within your reader
		/// stream)
		/// </summary>
		/// <returns>Position in bytes</returns>
		public long GetPosition()
		{
			if (playbackState != PlaybackState.Stopped)
			{
				IDirectSoundBuffer directSoundBuffer = secondaryBuffer;
				if (directSoundBuffer != null)
				{
					directSoundBuffer.GetCurrentPosition(out var currentPlayCursor, out var _);
					return currentPlayCursor + bytesPlayed;
				}
			}
			return 0L;
		}

		/// <summary>
		/// Initialise playback
		/// </summary>
		/// <param name="waveProvider">The waveprovider to be played</param>
		public void Init(IWaveProvider waveProvider)
		{
			waveStream = waveProvider;
			waveFormat = waveProvider.WaveFormat;
		}

		private void InitializeDirectSound()
		{
			lock (m_LockObject)
			{
				DirectSoundCreate(ref device, out directSound, IntPtr.Zero);
				if (directSound != null)
				{
					directSound.SetCooperativeLevel(GetDesktopWindow(), DirectSoundCooperativeLevel.DSSCL_PRIORITY);
					BufferDescription bufferDescription = new BufferDescription();
					bufferDescription.dwSize = Marshal.SizeOf(bufferDescription);
					bufferDescription.dwBufferBytes = 0u;
					bufferDescription.dwFlags = DirectSoundBufferCaps.DSBCAPS_PRIMARYBUFFER;
					bufferDescription.dwReserved = 0;
					bufferDescription.lpwfxFormat = IntPtr.Zero;
					bufferDescription.guidAlgo = Guid.Empty;
					directSound.CreateSoundBuffer(bufferDescription, out var dsDSoundBuffer, IntPtr.Zero);
					primarySoundBuffer = (IDirectSoundBuffer)dsDSoundBuffer;
					primarySoundBuffer.Play(0u, 0u, DirectSoundPlayFlags.DSBPLAY_LOOPING);
					samplesFrameSize = MsToBytes(desiredLatency);
					BufferDescription bufferDescription2 = new BufferDescription();
					bufferDescription2.dwSize = Marshal.SizeOf(bufferDescription2);
					bufferDescription2.dwBufferBytes = (uint)(samplesFrameSize * 2);
					bufferDescription2.dwFlags = DirectSoundBufferCaps.DSBCAPS_CTRLVOLUME | DirectSoundBufferCaps.DSBCAPS_CTRLPOSITIONNOTIFY | DirectSoundBufferCaps.DSBCAPS_STICKYFOCUS | DirectSoundBufferCaps.DSBCAPS_GLOBALFOCUS | DirectSoundBufferCaps.DSBCAPS_GETCURRENTPOSITION2;
					bufferDescription2.dwReserved = 0;
					GCHandle gCHandle = GCHandle.Alloc(waveFormat, GCHandleType.Pinned);
					bufferDescription2.lpwfxFormat = gCHandle.AddrOfPinnedObject();
					bufferDescription2.guidAlgo = Guid.Empty;
					directSound.CreateSoundBuffer(bufferDescription2, out dsDSoundBuffer, IntPtr.Zero);
					secondaryBuffer = (IDirectSoundBuffer)dsDSoundBuffer;
					gCHandle.Free();
					BufferCaps bufferCaps = new BufferCaps();
					bufferCaps.dwSize = Marshal.SizeOf(bufferCaps);
					secondaryBuffer.GetCaps(bufferCaps);
					nextSamplesWriteIndex = 0;
					samplesTotalSize = bufferCaps.dwBufferBytes;
					samples = new byte[samplesTotalSize];
					IDirectSoundNotify directSoundNotify = (IDirectSoundNotify)dsDSoundBuffer;
					frameEventWaitHandle1 = new EventWaitHandle(initialState: false, EventResetMode.AutoReset);
					frameEventWaitHandle2 = new EventWaitHandle(initialState: false, EventResetMode.AutoReset);
					endEventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.AutoReset);
					DirectSoundBufferPositionNotify[] array = new DirectSoundBufferPositionNotify[3]
					{
						default,
						default,
						default
					};
					array[0].dwOffset = 0u;
					array[0].hEventNotify = frameEventWaitHandle1.SafeWaitHandle.DangerousGetHandle();
					array[1] = default;
					array[1].dwOffset = (uint)samplesFrameSize;
					array[1].hEventNotify = frameEventWaitHandle2.SafeWaitHandle.DangerousGetHandle();
					array[2] = default;
					array[2].dwOffset = uint.MaxValue;
					array[2].hEventNotify = endEventWaitHandle.SafeWaitHandle.DangerousGetHandle();
					directSoundNotify.SetNotificationPositions(3u, array);
				}
			}
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		public void Dispose()
		{
			Stop();
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Determines whether the SecondaryBuffer is lost.
		/// </summary>
		/// <returns>
		/// 	<c>true</c> if [is buffer lost]; otherwise, <c>false</c>.
		/// </returns>
		private bool IsBufferLost()
		{
			return (secondaryBuffer.GetStatus() & DirectSoundBufferStatus.DSBSTATUS_BUFFERLOST) != 0;
		}

		/// <summary>
		/// Convert ms to bytes size according to WaveFormat
		/// </summary>
		/// <param name="ms">The ms</param>
		/// <returns>number of byttes</returns>
		private int MsToBytes(int ms)
		{
			int num = ms * (waveFormat.AverageBytesPerSecond / 1000);
			return num - num % waveFormat.BlockAlign;
		}

		/// <summary>
		/// Processes the samples in a separate thread.
		/// </summary>
		private void PlaybackThreadFunc()
		{
			bool flag = false;
			bool flag2 = false;
			bytesPlayed = 0L;
			Exception ex = null;
			try
			{
				InitializeDirectSound();
				int num = 1;
				if (PlaybackState == PlaybackState.Stopped)
				{
					secondaryBuffer.SetCurrentPosition(0u);
					nextSamplesWriteIndex = 0;
					num = Feed(samplesTotalSize);
				}
				if (num <= 0)
				{
					return;
				}
				lock (m_LockObject)
				{
					playbackState = PlaybackState.Playing;
				}
				secondaryBuffer.Play(0u, 0u, DirectSoundPlayFlags.DSBPLAY_LOOPING);
				WaitHandle[] waitHandles = new WaitHandle[3] { frameEventWaitHandle1, frameEventWaitHandle2, endEventWaitHandle };
				bool flag3 = true;
				while ((PlaybackState != PlaybackState.Stopped) & flag3)
				{
					int num2 = WaitHandle.WaitAny(waitHandles, 3 * desiredLatency, exitContext: false);
					if (num2 != 258)
					{
						switch (num2)
						{
						case 2:
							StopPlayback();
							flag = true;
							flag3 = false;
							continue;
						case 0:
							if (flag2)
							{
								bytesPlayed += samplesFrameSize * 2;
							}
							break;
						default:
							flag2 = true;
							break;
						}
						num2 = ((num2 == 0) ? 1 : 0);
						nextSamplesWriteIndex = num2 * samplesFrameSize;
						if (Feed(samplesFrameSize) == 0)
						{
							StopPlayback();
							flag = true;
							flag3 = false;
						}
						continue;
					}
					StopPlayback();
					flag = true;
					flag3 = false;
					throw new Exception("DirectSound buffer timeout");
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				if (!flag)
				{
					try
					{
						StopPlayback();
					}
					catch (Exception ex3)
					{
						if (ex == null)
						{
							ex = ex3;
						}
					}
				}
				lock (m_LockObject)
				{
					playbackState = PlaybackState.Stopped;
				}
				bytesPlayed = 0L;
				RaisePlaybackStopped(ex);
			}
		}

		private void RaisePlaybackStopped(Exception e)
		{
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
				handler(this, new StoppedEventArgs(e));
			}, null);
		}

		/// <summary>
		/// Stop playback
		/// </summary>
		private void StopPlayback()
		{
			lock (m_LockObject)
			{
				if (secondaryBuffer != null)
				{
					CleanUpSecondaryBuffer();
					secondaryBuffer.Stop();
					Marshal.ReleaseComObject(secondaryBuffer);
					secondaryBuffer = null;
				}
				if (primarySoundBuffer != null)
				{
					primarySoundBuffer.Stop();
					Marshal.ReleaseComObject(primarySoundBuffer);
					primarySoundBuffer = null;
				}
				if (directSound != null)
				{
					Marshal.ReleaseComObject(directSound);
					directSound = null;
				}
			}
		}

		/// <summary>
		/// Clean up the SecondaryBuffer
		/// </summary>
		/// <remarks>
		/// <para>
		/// In DirectSound, when playback is started,
		/// the rest of the sound that was played last time is played back as noise.
		/// This happens even if the secondary buffer is completely silenced,
		/// so it seems that the buffer in the primary buffer or higher is not cleared.
		/// </para>
		/// <para>
		/// To solve this problem fill the secondary buffer with silence data when stop playback.
		/// </para>
		/// </remarks>
		private void CleanUpSecondaryBuffer()
		{
			if (secondaryBuffer == null)
			{
				return;
			}
			byte[] source = new byte[samplesTotalSize];
			secondaryBuffer.Lock(0, (uint)samplesTotalSize, out var audioPtr, out var audioBytes, out var audioPtr2, out var audioBytes2, DirectSoundBufferLockFlag.None);
			if (audioPtr != IntPtr.Zero)
			{
				Marshal.Copy(source, 0, audioPtr, audioBytes);
				if (audioPtr2 != IntPtr.Zero)
				{
					Marshal.Copy(source, 0, audioPtr, audioBytes);
				}
			}
			secondaryBuffer.Unlock(audioPtr, audioBytes, audioPtr2, audioBytes2);
		}

		/// <summary>
		/// Feeds the SecondaryBuffer with the WaveStream
		/// </summary>
		/// <param name="bytesToCopy">number of bytes to feed</param>
		private int Feed(int bytesToCopy)
		{
			int num = bytesToCopy;
			if (IsBufferLost())
			{
				secondaryBuffer.Restore();
			}
			if (playbackState == PlaybackState.Paused)
			{
				Array.Clear(samples, 0, samples.Length);
			}
			else
			{
				num = waveStream.Read(samples, 0, bytesToCopy);
				if (num == 0)
				{
					Array.Clear(samples, 0, samples.Length);
					return 0;
				}
			}
			secondaryBuffer.Lock(nextSamplesWriteIndex, (uint)num, out var audioPtr, out var audioBytes, out var audioPtr2, out var audioBytes2, DirectSoundBufferLockFlag.None);
			if (audioPtr != IntPtr.Zero)
			{
				Marshal.Copy(samples, 0, audioPtr, audioBytes);
				if (audioPtr2 != IntPtr.Zero)
				{
					Marshal.Copy(samples, 0, audioPtr, audioBytes);
				}
			}
			secondaryBuffer.Unlock(audioPtr, audioBytes, audioPtr2, audioBytes2);
			return num;
		}

		/// <summary>
		/// Instanciate DirectSound from the DLL
		/// </summary>
		/// <param name="GUID">The GUID.</param>
		/// <param name="directSound">The direct sound.</param>
		/// <param name="pUnkOuter">The p unk outer.</param>
		[DllImport("dsound.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		private static extern void DirectSoundCreate(ref Guid GUID, [MarshalAs(UnmanagedType.Interface)] out IDirectSound directSound, IntPtr pUnkOuter);

		/// <summary>
		/// The DirectSoundEnumerate function enumerates the DirectSound drivers installed in the system.
		/// </summary>
		/// <param name="lpDSEnumCallback">callback function</param>
		/// <param name="lpContext">User context</param>
		[DllImport("dsound.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, EntryPoint = "DirectSoundEnumerateA", ExactSpelling = true, SetLastError = true)]
		private static extern void DirectSoundEnumerate(DSEnumCallback lpDSEnumCallback, IntPtr lpContext);

		/// <summary>
		/// Gets the HANDLE of the desktop window.
		/// </summary>
		/// <returns>HANDLE of the Desktop window</returns>
		[DllImport("user32.dll")]
		private static extern IntPtr GetDesktopWindow();
	}
	/// <summary>
	/// Class for enumerating DirectSound devices
	/// </summary>
	public class DirectSoundDeviceInfo
	{
		/// <summary>
		/// The device identifier
		/// </summary>
		public Guid Guid { get; set; }

		/// <summary>
		/// Device description
		/// </summary>
		public string Description { get; set; }

		/// <summary>
		/// Device module name
		/// </summary>
		public string ModuleName { get; set; }
	}
	/// <summary>
	/// IWaveBuffer interface use to store wave datas. 
	/// Data can be manipulated with arrays (<see cref="P:NAudio.Wave.IWaveBuffer.ByteBuffer" />,<see cref="P:NAudio.Wave.IWaveBuffer.FloatBuffer" />,
	/// <see cref="P:NAudio.Wave.IWaveBuffer.ShortBuffer" />,<see cref="P:NAudio.Wave.IWaveBuffer.IntBuffer" /> ) that are pointing to the same memory buffer.
	/// This is a requirement for all subclasses.
	///
	/// Use the associated Count property based on the type of buffer to get the number of data in the 
	/// buffer.
	///
	/// <see cref="T:NAudio.Wave.WaveBuffer" /> for the standard implementation using C# unions.
	/// </summary>
	public interface IWaveBuffer
	{
		/// <summary>
		/// Gets the byte buffer.
		/// </summary>
		/// <value>The byte buffer.</value>
		byte[] ByteBuffer { get; }

		/// <summary>
		/// Gets the float buffer.
		/// </summary>
		/// <value>The float buffer.</value>
		float[] FloatBuffer { get; }

		/// <summary>
		/// Gets the short buffer.
		/// </summary>
		/// <value>The short buffer.</value>
		short[] ShortBuffer { get; }

		/// <summary>
		/// Gets the int buffer.
		/// </summary>
		/// <value>The int buffer.</value>
		int[] IntBuffer { get; }

		/// <summary>
		/// Gets the max size in bytes of the byte buffer..
		/// </summary>
		/// <value>Maximum number of bytes in the buffer.</value>
		int MaxSize { get; }

		/// <summary>
		/// Gets the byte buffer count.
		/// </summary>
		/// <value>The byte buffer count.</value>
		int ByteBufferCount { get; }

		/// <summary>
		/// Gets the float buffer count.
		/// </summary>
		/// <value>The float buffer count.</value>
		int FloatBufferCount { get; }

		/// <summary>
		/// Gets the short buffer count.
		/// </summary>
		/// <value>The short buffer count.</value>
		int ShortBufferCount { get; }

		/// <summary>
		/// Gets the int buffer count.
		/// </summary>
		/// <value>The int buffer count.</value>
		int IntBufferCount { get; }
	}
	/// <summary>
	/// Represents the interface to a device that can play a WaveFile
	/// </summary>
	public interface IWavePlayer : IDisposable
	{
		/// <summary>
		/// The volume 
		/// 1.0f is full scale
		/// Note that not all implementations necessarily support volume changes
		/// </summary>
		float Volume { get; set; }

		/// <summary>
		/// Current playback state
		/// </summary>
		PlaybackState PlaybackState { get; }

		/// <summary>
		/// The WaveFormat this device is using for playback
		/// </summary>
		WaveFormat OutputWaveFormat { get; }

		/// <summary>
		/// Indicates that playback has gone into a stopped state due to 
		/// reaching the end of the input stream or an error has been encountered during playback
		/// </summary>
		event EventHandler<StoppedEventArgs> PlaybackStopped;

		/// <summary>
		/// Begin playback
		/// </summary>
		void Play();

		/// <summary>
		/// Stop playback
		/// </summary>
		void Stop();

		/// <summary>
		/// Pause Playback
		/// </summary>
		void Pause();

		/// <summary>
		/// Initialise playback
		/// </summary>
		/// <param name="waveProvider">The waveprovider to be played</param>
		void Init(IWaveProvider waveProvider);
	}
	/// <summary>
	/// Interface for IWavePlayers that can report position
	/// </summary>
	public interface IWavePosition
	{
		/// <summary>
		/// Gets a <see cref="T:NAudio.Wave.WaveFormat" /> instance indicating the format the hardware is using.
		/// </summary>
		WaveFormat OutputWaveFormat { get; }

		/// <summary>
		/// Position (in terms of bytes played - does not necessarily translate directly to the position within the source audio file)
		/// </summary>
		/// <returns>Position in bytes</returns>
		long GetPosition();
	}
	/// <summary>
	/// Generic interface for all WaveProviders.
	/// </summary>
	public interface IWaveProvider
	{
		/// <summary>
		/// Gets the WaveFormat of this WaveProvider.
		/// </summary>
		/// <value>The wave format.</value>
		WaveFormat WaveFormat { get; }

		/// <summary>
		/// Fill the specified buffer with wave data.
		/// </summary>
		/// <param name="buffer">The buffer to fill of wave data.</param>
		/// <param name="offset">Offset into buffer</param>
		/// <param name="count">The number of bytes to read</param>
		/// <returns>the number of bytes written to the buffer.</returns>
		int Read(byte[] buffer, int offset, int count);
	}
	/// <summary>
	/// Like IWaveProvider, but makes it much simpler to put together a 32 bit floating
	/// point mixing engine
	/// </summary>
	public interface ISampleProvider
	{
		/// <summary>
		/// Gets the WaveFormat of this Sample Provider.
		/// </summary>
		/// <value>The wave format.</value>
		WaveFormat WaveFormat { get; }

		/// <summary>
		/// Fill the specified buffer with 32 bit floating point samples
		/// </summary>
		/// <param name="buffer">The buffer to fill with samples.</param>
		/// <param name="offset">Offset into buffer</param>
		/// <param name="count">The number of samples to read</param>
		/// <returns>the number of samples written to the buffer.</returns>
		int Read(float[] buffer, int offset, int count);
	}
	/// <summary>
	/// Playback State
	/// </summary>
	public enum PlaybackState
	{
		/// <summary>
		/// Stopped
		/// </summary>
		Stopped,
		/// <summary>
		/// Playing
		/// </summary>
		Playing,
		/// <summary>
		/// Paused
		/// </summary>
		Paused
	}
	/// <summary>
	/// Stopped Event Args
	/// </summary>
	public class StoppedEventArgs : EventArgs
	{
		private readonly Exception exception;

		/// <summary>
		/// An exception. Will be null if the playback or record operation stopped due to 
		/// the user requesting stop or reached the end of the input audio
		/// </summary>
		public Exception Exception => exception;

		/// <summary>
		/// Initializes a new instance of StoppedEventArgs
		/// </summary>
		/// <param name="exception">An exception to report (null if no exception)</param>
		public StoppedEventArgs(Exception exception = null)
		{
			this.exception = exception;
		}
	}
	/// <summary>
	/// WaveBuffer class use to store wave datas. Data can be manipulated with arrays
	/// (<see cref="P:NAudio.Wave.WaveBuffer.ByteBuffer" />,<see cref="P:NAudio.Wave.WaveBuffer.FloatBuffer" />,<see cref="P:NAudio.Wave.WaveBuffer.ShortBuffer" />,<see cref="P:NAudio.Wave.WaveBuffer.IntBuffer" /> ) that are pointing to the
	/// same memory buffer. Use the associated Count property based on the type of buffer to get the number of 
	/// data in the buffer.
	/// Implicit casting is now supported to float[], byte[], int[], short[].
	/// You must not use Length on returned arrays.
	///
	/// n.b. FieldOffset is 8 now to allow it to work natively on 64 bit
	/// </summary>
	[StructLayout(LayoutKind.Explicit, Pack = 2)]
	public class WaveBuffer : IWaveBuffer
	{
		/// <summary>
		/// Number of Bytes
		/// </summary>
		[FieldOffset(0)]
		public int numberOfBytes;

		[FieldOffset(8)]
		private byte[] byteBuffer;

		[FieldOffset(8)]
		private float[] floatBuffer;

		[FieldOffset(8)]
		private short[] shortBuffer;

		[FieldOffset(8)]
		private int[] intBuffer;

		/// <summary>
		/// Gets the byte buffer.
		/// </summary>
		/// <value>The byte buffer.</value>
		public byte[] ByteBuffer => byteBuffer;

		/// <summary>
		/// Gets the float buffer.
		/// </summary>
		/// <value>The float buffer.</value>
		public float[] FloatBuffer => floatBuffer;

		/// <summary>
		/// Gets the short buffer.
		/// </summary>
		/// <value>The short buffer.</value>
		public short[] ShortBuffer => shortBuffer;

		/// <summary>
		/// Gets the int buffer.
		/// </summary>
		/// <value>The int buffer.</value>
		public int[] IntBuffer => intBuffer;

		/// <summary>
		/// Gets the max size in bytes of the byte buffer..
		/// </summary>
		/// <value>Maximum number of bytes in the buffer.</value>
		public int MaxSize => byteBuffer.Length;

		/// <summary>
		/// Gets or sets the byte buffer count.
		/// </summary>
		/// <value>The byte buffer count.</value>
		public int ByteBufferCount
		{
			get
			{
				return numberOfBytes;
			}
			set
			{
				numberOfBytes = CheckValidityCount("ByteBufferCount", value, 1);
			}
		}

		/// <summary>
		/// Gets or sets the float buffer count.
		/// </summary>
		/// <value>The float buffer count.</value>
		public int FloatBufferCount
		{
			get
			{
				return numberOfBytes / 4;
			}
			set
			{
				numberOfBytes = CheckValidityCount("FloatBufferCount", value, 4);
			}
		}

		/// <summary>
		/// Gets or sets the short buffer count.
		/// </summary>
		/// <value>The short buffer count.</value>
		public int ShortBufferCount
		{
			get
			{
				return numberOfBytes / 2;
			}
			set
			{
				numberOfBytes = CheckValidityCount("ShortBufferCount", value, 2);
			}
		}

		/// <summary>
		/// Gets or sets the int buffer count.
		/// </summary>
		/// <value>The int buffer count.</value>
		public int IntBufferCount
		{
			get
			{
				return numberOfBytes / 4;
			}
			set
			{
				numberOfBytes = CheckValidityCount("IntBufferCount", value, 4);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NAudio.Wave.WaveBuffer" /> class.
		/// </summary>
		/// <param name="sizeToAllocateInBytes">The number of bytes. The size of the final buffer will be aligned on 4 Bytes (upper bound)</param>
		public WaveBuffer(int sizeToAllocateInBytes)
		{
			int num = sizeToAllocateInBytes % 4;
			sizeToAllocateInBytes = ((num == 0) ? sizeToAllocateInBytes : (sizeToAllocateInBytes + 4 - num));
			byteBuffer = new byte[sizeToAllocateInBytes];
			numberOfBytes = 0;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NAudio.Wave.WaveBuffer" /> class binded to a specific byte buffer.
		/// </summary>
		/// <param name="bufferToBoundTo">A byte buffer to bound the WaveBuffer to.</param>
		public WaveBuffer(byte[] bufferToBoundTo)
		{
			BindTo(bufferToBoundTo);
		}

		/// <summary>
		/// Binds this WaveBuffer instance to a specific byte buffer.
		/// </summary>
		/// <param name="bufferToBoundTo">A byte buffer to bound the WaveBuffer to.</param>
		public void BindTo(byte[] bufferToBoundTo)
		{
			byteBuffer = bufferToBoundTo;
			numberOfBytes = 0;
		}

		/// <summary>
		/// Performs an implicit conversion from <see cref="T:NAudio.Wave.WaveBuffer" /> to <see cref="T:System.Byte" />.
		/// </summary>
		/// <param name="waveBuffer">The wave buffer.</param>
		/// <returns>The result of the conversion.</returns>
		public static implicit operator byte[](WaveBuffer waveBuffer)
		{
			return waveBuffer.byteBuffer;
		}

		/// <summary>
		/// Performs an implicit conversion from <see cref="T:NAudio.Wave.WaveBuffer" /> to <see cref="T:System.Single" />.
		/// </summary>
		/// <param name="waveBuffer">The wave buffer.</param>
		/// <returns>The result of the conversion.</returns>
		public static implicit operator float[](WaveBuffer waveBuffer)
		{
			return waveBuffer.floatBuffer;
		}

		/// <summary>
		/// Performs an implicit conversion from <see cref="T:NAudio.Wave.WaveBuffer" /> to <see cref="T:System.Int32" />.
		/// </summary>
		/// <param name="waveBuffer">The wave buffer.</param>
		/// <returns>The result of the conversion.</returns>
		public static implicit operator int[](WaveBuffer waveBuffer)
		{
			return waveBuffer.intBuffer;
		}

		/// <summary>
		/// Performs an implicit conversion from <see cref="T:NAudio.Wave.WaveBuffer" /> to <see cref="T:System.Int16" />.
		/// </summary>
		/// <param name="waveBuffer">The wave buffer.</param>
		/// <returns>The result of the conversion.</returns>
		public static implicit operator short[](WaveBuffer waveBuffer)
		{
			return waveBuffer.shortBuffer;
		}

		/// <summary>
		/// Clears the associated buffer.
		/// </summary>
		public void Clear()
		{
			Array.Clear(byteBuffer, 0, byteBuffer.Length);
		}

		/// <summary>
		/// Copy this WaveBuffer to a destination buffer up to ByteBufferCount bytes.
		/// </summary>
		public void Copy(Array destinationArray)
		{
			Array.Copy(byteBuffer, destinationArray, numberOfBytes);
		}

		/// <summary>
		/// Checks the validity of the count parameters.
		/// </summary>
		/// <param name="argName">Name of the arg.</param>
		/// <param name="value">The value.</param>
		/// <param name="sizeOfValue">The size of value.</param>
		private int CheckValidityCount(string argName, int value, int sizeOfValue)
		{
			int num = value * sizeOfValue;
			if (num % 4 != 0)
			{
				throw new ArgumentOutOfRangeException(argName, $"{argName} cannot set a count ({num}) that is not 4 bytes aligned ");
			}
			if (value < 0 || value > byteBuffer.Length / sizeOfValue)
			{
				throw new ArgumentOutOfRangeException(argName, $"{argName} cannot set a count that exceed max count {byteBuffer.Length / sizeOfValue}");
			}
			return num;
		}
	}
	/// <summary>
	/// This class writes WAV data to a .wav file on disk
	/// </summary>
	public class WaveFileWriter : Stream
	{
		private Stream outStream;

		private readonly BinaryWriter writer;

		private long dataSizePos;

		private long factSampleCountPos;

		private long dataChunkSize;

		private readonly WaveFormat format;

		private readonly string filename;

		private readonly byte[] value24 = new byte[3];

		/// <summary>
		/// The wave file name or null if not applicable
		/// </summary>
		public string Filename => filename;

		/// <summary>
		/// Number of bytes of audio in the data chunk
		/// </summary>
		public override long Length => dataChunkSize;

		/// <summary>
		/// Total time (calculated from Length and average bytes per second)
		/// </summary>
		public TimeSpan TotalTime => TimeSpan.FromSeconds((double)Length / (double)WaveFormat.AverageBytesPerSecond);

		/// <summary>
		/// WaveFormat of this wave file
		/// </summary>
		public WaveFormat WaveFormat => format;

		/// <summary>
		/// Returns false: Cannot read from a WaveFileWriter
		/// </summary>
		public override bool CanRead => false;

		/// <summary>
		/// Returns true: Can write to a WaveFileWriter
		/// </summary>
		public override bool CanWrite => true;

		/// <summary>
		/// Returns false: Cannot seek within a WaveFileWriter
		/// </summary>
		public override bool CanSeek => false;

		/// <summary>
		/// Gets the Position in the WaveFile (i.e. number of bytes written so far)
		/// </summary>
		public override long Position
		{
			get
			{
				return dataChunkSize;
			}
			set
			{
				throw new InvalidOperationException("Repositioning a WaveFileWriter is not supported");
			}
		}

		/// <summary>
		/// Creates a 16 bit Wave File from an ISampleProvider
		/// BEWARE: the source provider must not return data indefinitely
		/// </summary>
		/// <param name="filename">The filename to write to</param>
		/// <param name="sourceProvider">The source sample provider</param>
		public static void CreateWaveFile16(string filename, ISampleProvider sourceProvider)
		{
			CreateWaveFile(filename, new SampleToWaveProvider16(sourceProvider));
		}

		/// <summary>
		/// Creates a Wave file by reading all the data from a WaveProvider
		/// BEWARE: the WaveProvider MUST return 0 from its Read method when it is finished,
		/// or the Wave File will grow indefinitely.
		/// </summary>
		/// <param name="filename">The filename to use</param>
		/// <param name="sourceProvider">The source WaveProvider</param>
		public static void CreateWaveFile(string filename, IWaveProvider sourceProvider)
		{
			using WaveFileWriter waveFileWriter = new WaveFileWriter(filename, sourceProvider.WaveFormat);
			byte[] array = new byte[sourceProvider.WaveFormat.AverageBytesPerSecond * 4];
			while (true)
			{
				int num = sourceProvider.Read(array, 0, array.Length);
				if (num == 0)
				{
					break;
				}
				waveFileWriter.Write(array, 0, num);
			}
		}

		/// <summary>
		/// Writes to a stream by reading all the data from a WaveProvider
		/// BEWARE: the WaveProvider MUST return 0 from its Read method when it is finished,
		/// or the Wave File will grow indefinitely.
		/// </summary>
		/// <param name="outStream">The stream the method will output to</param>
		/// <param name="sourceProvider">The source WaveProvider</param>
		public static void WriteWavFileToStream(Stream outStream, IWaveProvider sourceProvider)
		{
			using WaveFileWriter waveFileWriter = new WaveFileWriter(new IgnoreDisposeStream(outStream), sourceProvider.WaveFormat);
			byte[] array = new byte[sourceProvider.WaveFormat.AverageBytesPerSecond * 4];
			while (true)
			{
				int num = sourceProvider.Read(array, 0, array.Length);
				if (num == 0)
				{
					break;
				}
				waveFileWriter.Write(array, 0, num);
			}
			outStream.Flush();
		}

		/// <summary>
		/// WaveFileWriter that actually writes to a stream
		/// </summary>
		/// <param name="outStream">Stream to be written to</param>
		/// <param name="format">Wave format to use</param>
		public WaveFileWriter(Stream outStream, WaveFormat format)
		{
			this.outStream = outStream;
			this.format = format;
			writer = new BinaryWriter(outStream, Encoding.UTF8);
			writer.Write(Encoding.UTF8.GetBytes("RIFF"));
			writer.Write(0);
			writer.Write(Encoding.UTF8.GetBytes("WAVE"));
			writer.Write(Encoding.UTF8.GetBytes("fmt "));
			format.Serialize(writer);
			CreateFactChunk();
			WriteDataChunkHeader();
		}

		/// <summary>
		/// Creates a new WaveFileWriter
		/// </summary>
		/// <param name="filename">The filename to write to</param>
		/// <param name="format">The Wave Format of the output data</param>
		public WaveFileWriter(string filename, WaveFormat format)
			: this(new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.Read), format)
		{
			this.filename = filename;
		}

		private void WriteDataChunkHeader()
		{
			writer.Write(Encoding.UTF8.GetBytes("data"));
			dataSizePos = outStream.Position;
			writer.Write(0);
		}

		private void CreateFactChunk()
		{
			if (HasFactChunk())
			{
				writer.Write(Encoding.UTF8.GetBytes("fact"));
				writer.Write(4);
				factSampleCountPos = outStream.Position;
				writer.Write(0);
			}
		}

		private bool HasFactChunk()
		{
			if (format.Encoding != WaveFormatEncoding.Pcm)
			{
				return format.BitsPerSample != 0;
			}
			return false;
		}

		/// <summary>
		/// Read is not supported for a WaveFileWriter
		/// </summary>
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new InvalidOperationException("Cannot read from a WaveFileWriter");
		}

		/// <summary>
		/// Seek is not supported for a WaveFileWriter
		/// </summary>
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new InvalidOperationException("Cannot seek within a WaveFileWriter");
		}

		/// <summary>
		/// SetLength is not supported for WaveFileWriter
		/// </summary>
		/// <param name="value"></param>
		public override void SetLength(long value)
		{
			throw new InvalidOperationException("Cannot set length of a WaveFileWriter");
		}

		/// <summary>
		/// Appends bytes to the WaveFile (assumes they are already in the correct format)
		/// </summary>
		/// <param name="data">the buffer containing the wave data</param>
		/// <param name="offset">the offset from which to start writing</param>
		/// <param name="count">the number of bytes to write</param>
		[Obsolete("Use Write instead")]
		public void WriteData(byte[] data, int offset, int count)
		{
			Write(data, offset, count);
		}

		/// <summary>
		/// Appends bytes to the WaveFile (assumes they are already in the correct format)
		/// </summary>
		/// <param name="data">the buffer containing the wave data</param>
		/// <param name="offset">the offset from which to start writing</param>
		/// <param name="count">the number of bytes to write</param>
		public override void Write(byte[] data, int offset, int count)
		{
			if (outStream.Length + count > uint.MaxValue)
			{
				throw new ArgumentException("WAV file too large", "count");
			}
			outStream.Write(data, offset, count);
			dataChunkSize += count;
		}

		/// <summary>
		/// Writes a single sample to the Wave file
		/// </summary>
		/// <param name="sample">the sample to write (assumed floating point with 1.0f as max value)</param>
		public void WriteSample(float sample)
		{
			if (WaveFormat.BitsPerSample == 16)
			{
				writer.Write((short)(32767f * sample));
				dataChunkSize += 2L;
			}
			else if (WaveFormat.BitsPerSample == 24)
			{
				byte[] bytes = BitConverter.GetBytes((int)(2.1474836E+09f * sample));
				value24[0] = bytes[1];
				value24[1] = bytes[2];
				value24[2] = bytes[3];
				writer.Write(value24);
				dataChunkSize += 3L;
			}
			else if (WaveFormat.BitsPerSample == 32 && WaveFormat.Encoding == WaveFormatEncoding.Extensible)
			{
				writer.Write(65535 * (int)sample);
				dataChunkSize += 4L;
			}
			else
			{
				if (WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
				{
					throw new InvalidOperationException("Only 16, 24 or 32 bit PCM or IEEE float audio data supported");
				}
				writer.Write(sample);
				dataChunkSize += 4L;
			}
		}

		/// <summary>
		/// Writes 32 bit floating point samples to the Wave file
		/// They will be converted to the appropriate bit depth depending on the WaveFormat of the WAV file
		/// </summary>
		/// <param name="samples">The buffer containing the floating point samples</param>
		/// <param name="offset">The offset from which to start writing</param>
		/// <param name="count">The number of floating point samples to write</param>
		public void WriteSamples(float[] samples, int offset, int count)
		{
			for (int i = 0; i < count; i++)
			{
				WriteSample(samples[offset + i]);
			}
		}

		/// <summary>
		/// Writes 16 bit samples to the Wave file
		/// </summary>
		/// <param name="samples">The buffer containing the 16 bit samples</param>
		/// <param name="offset">The offset from which to start writing</param>
		/// <param name="count">The number of 16 bit samples to write</param>
		[Obsolete("Use WriteSamples instead")]
		public void WriteData(short[] samples, int offset, int count)
		{
			WriteSamples(samples, offset, count);
		}

		/// <summary>
		/// Writes 16 bit samples to the Wave file
		/// </summary>
		/// <param name="samples">The buffer containing the 16 bit samples</param>
		/// <param name="offset">The offset from which to start writing</param>
		/// <param name="count">The number of 16 bit samples to write</param>
		public void WriteSamples(short[] samples, int offset, int count)
		{
			if (WaveFormat.BitsPerSample == 16)
			{
				for (int i = 0; i < count; i++)
				{
					writer.Write(samples[i + offset]);
				}
				dataChunkSize += count * 2;
			}
			else if (WaveFormat.BitsPerSample == 24)
			{
				for (int j = 0; j < count; j++)
				{
					byte[] bytes = BitConverter.GetBytes(65535 * samples[j + offset]);
					value24[0] = bytes[1];
					value24[1] = bytes[2];
					value24[2] = bytes[3];
					writer.Write(value24);
				}
				dataChunkSize += count * 3;
			}
			else if (WaveFormat.BitsPerSample == 32 && WaveFormat.Encoding == WaveFormatEncoding.Extensible)
			{
				for (int k = 0; k < count; k++)
				{
					writer.Write(65535 * samples[k + offset]);
				}
				dataChunkSize += count * 4;
			}
			else
			{
				if (WaveFormat.BitsPerSample != 32 || WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
				{
					throw new InvalidOperationException("Only 16, 24 or 32 bit PCM or IEEE float audio data supported");
				}
				for (int l = 0; l < count; l++)
				{
					writer.Write((float)samples[l + offset] / 32768f);
				}
				dataChunkSize += count * 4;
			}
		}

		/// <summary>
		/// Ensures data is written to disk
		/// Also updates header, so that WAV file will be valid up to the point currently written
		/// </summary>
		public override void Flush()
		{
			long position = writer.BaseStream.Position;
			UpdateHeader(writer);
			writer.BaseStream.Position = position;
		}

		/// <summary>
		/// Actually performs the close,making sure the header contains the correct data
		/// </summary>
		/// <param name="disposing">True if called from <see>Dispose</see></param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && outStream != null)
			{
				try
				{
					UpdateHeader(writer);
				}
				finally
				{
					outStream.Dispose();
					outStream = null;
				}
			}
		}

		/// <summary>
		/// Updates the header with file size information
		/// </summary>
		protected virtual void UpdateHeader(BinaryWriter writer)
		{
			writer.Flush();
			UpdateRiffChunk(writer);
			UpdateFactChunk(writer);
			UpdateDataChunk(writer);
		}

		private void UpdateDataChunk(BinaryWriter writer)
		{
			writer.Seek((int)dataSizePos, SeekOrigin.Begin);
			writer.Write((uint)dataChunkSize);
		}

		private void UpdateRiffChunk(BinaryWriter writer)
		{
			writer.Seek(4, SeekOrigin.Begin);
			writer.Write((uint)(outStream.Length - 8));
		}

		private void UpdateFactChunk(BinaryWriter writer)
		{
			if (HasFactChunk())
			{
				int num = format.BitsPerSample * format.Channels;
				if (num != 0)
				{
					writer.Seek((int)factSampleCountPos, SeekOrigin.Begin);
					writer.Write((int)(dataChunkSize * 8 / num));
				}
			}
		}

		/// <summary>
		/// Finaliser - should only be called if the user forgot to close this WaveFileWriter
		/// </summary>
		~WaveFileWriter()
		{
			Dispose(disposing: false);
		}
	}
	/// <summary>
	/// Provides a buffered store of samples
	/// Read method will return queued samples or fill buffer with zeroes
	/// Now backed by a circular buffer
	/// </summary>
	public class BufferedWaveProvider : IWaveProvider
	{
		private CircularBuffer circularBuffer;

		private readonly WaveFormat waveFormat;

		/// <summary>
		/// If true, always read the amount of data requested, padding with zeroes if necessary
		/// By default is set to true
		/// </summary>
		public bool ReadFully { get; set; }

		/// <summary>
		/// Buffer length in bytes
		/// </summary>
		public int BufferLength { get; set; }

		/// <summary>
		/// Buffer duration
		/// </summary>
		public TimeSpan BufferDuration
		{
			get
			{
				return TimeSpan.FromSeconds((double)BufferLength / (double)WaveFormat.AverageBytesPerSecond);
			}
			set
			{
				BufferLength = (int)(value.TotalSeconds * (double)WaveFormat.AverageBytesPerSecond);
			}
		}

		/// <summary>
		/// If true, when the buffer is full, start throwing away data
		/// if false, AddSamples will throw an exception when buffer is full
		/// </summary>
		public bool DiscardOnBufferOverflow { get; set; }

		/// <summary>
		/// The number of buffered bytes
		/// </summary>
		public int BufferedBytes
		{
			get
			{
				if (circularBuffer != null)
				{
					return circularBuffer.Count;
				}
				return 0;
			}
		}

		/// <summary>
		/// Buffered Duration
		/// </summary>
		public TimeSpan BufferedDuration => TimeSpan.FromSeconds((double)BufferedBytes / (double)WaveFormat.AverageBytesPerSecond);

		/// <summary>
		/// Gets the WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Creates a new buffered WaveProvider
		/// </summary>
		/// <param name="waveFormat">WaveFormat</param>
		public BufferedWaveProvider(WaveFormat waveFormat)
		{
			this.waveFormat = waveFormat;
			BufferLength = waveFormat.AverageBytesPerSecond * 5;
			ReadFully = true;
		}

		/// <summary>
		/// Adds samples. Takes a copy of buffer, so that buffer can be reused if necessary
		/// </summary>
		public void AddSamples(byte[] buffer, int offset, int count)
		{
			if (circularBuffer == null)
			{
				circularBuffer = new CircularBuffer(BufferLength);
			}
			if (circularBuffer.Write(buffer, offset, count) < count && !DiscardOnBufferOverflow)
			{
				throw new InvalidOperationException("Buffer full");
			}
		}

		/// <summary>
		/// Reads from this WaveProvider
		/// Will always return count bytes, since we will zero-fill the buffer if not enough available
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			if (circularBuffer != null)
			{
				num = circularBuffer.Read(buffer, offset, count);
			}
			if (ReadFully && num < count)
			{
				Array.Clear(buffer, offset + num, count - num);
				num = count;
			}
			return num;
		}

		/// <summary>
		/// Discards all audio from the buffer
		/// </summary>
		public void ClearBuffer()
		{
			if (circularBuffer != null)
			{
				circularBuffer.Reset();
			}
		}
	}
	/// <summary>
	/// WaveProvider that can mix together multiple 32 bit floating point input provider
	/// All channels must have the same number of inputs and same sample rate
	/// n.b. Work in Progress - not tested yet
	/// </summary>
	public class MixingWaveProvider32 : IWaveProvider
	{
		private List<IWaveProvider> inputs;

		private WaveFormat waveFormat;

		private int bytesPerSample;

		/// <summary>
		/// The number of inputs to this mixer
		/// </summary>
		public int InputCount => inputs.Count;

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Creates a new MixingWaveProvider32
		/// </summary>
		public MixingWaveProvider32()
		{
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(44100, 2);
			bytesPerSample = 4;
			inputs = new List<IWaveProvider>();
		}

		/// <summary>
		/// Creates a new 32 bit MixingWaveProvider32
		/// </summary>
		/// <param name="inputs">inputs - must all have the same format.</param>
		/// <exception cref="T:System.ArgumentException">Thrown if the input streams are not 32 bit floating point,
		/// or if they have different formats to each other</exception>
		public MixingWaveProvider32(IEnumerable<IWaveProvider> inputs)
			: this()
		{
			foreach (IWaveProvider input in inputs)
			{
				AddInputStream(input);
			}
		}

		/// <summary>
		/// Add a new input to the mixer
		/// </summary>
		/// <param name="waveProvider">The wave input to add</param>
		public void AddInputStream(IWaveProvider waveProvider)
		{
			if (waveProvider.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Must be IEEE floating point", "waveProvider.WaveFormat");
			}
			if (waveProvider.WaveFormat.BitsPerSample != 32)
			{
				throw new ArgumentException("Only 32 bit audio currently supported", "waveProvider.WaveFormat");
			}
			if (inputs.Count == 0)
			{
				int sampleRate = waveProvider.WaveFormat.SampleRate;
				int channels = waveProvider.WaveFormat.Channels;
				waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);
			}
			else if (!waveProvider.WaveFormat.Equals(waveFormat))
			{
				throw new ArgumentException("All incoming channels must have the same format", "waveProvider.WaveFormat");
			}
			lock (inputs)
			{
				inputs.Add(waveProvider);
			}
		}

		/// <summary>
		/// Remove an input from the mixer
		/// </summary>
		/// <param name="waveProvider">waveProvider to remove</param>
		public void RemoveInputStream(IWaveProvider waveProvider)
		{
			lock (inputs)
			{
				inputs.Remove(waveProvider);
			}
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="buffer">buffer to read into</param>
		/// <param name="offset">offset into buffer</param>
		/// <param name="count">number of bytes required</param>
		/// <returns>Number of bytes read.</returns>
		/// <exception cref="T:System.ArgumentException">Thrown if an invalid number of bytes requested</exception>
		public int Read(byte[] buffer, int offset, int count)
		{
			if (count % bytesPerSample != 0)
			{
				throw new ArgumentException("Must read an whole number of samples", "count");
			}
			Array.Clear(buffer, offset, count);
			int num = 0;
			byte[] array = new byte[count];
			lock (inputs)
			{
				foreach (IWaveProvider input in inputs)
				{
					int num2 = input.Read(array, 0, count);
					num = Math.Max(num, num2);
					if (num2 > 0)
					{
						Sum32BitAudio(buffer, offset, array, num2);
					}
				}
				return num;
			}
		}

		/// <summary>
		/// Actually performs the mixing
		/// </summary>
		private unsafe static void Sum32BitAudio(byte[] destBuffer, int offset, byte[] sourceBuffer, int bytesRead)
		{
			fixed (byte* ptr = &destBuffer[offset])
			{
				fixed (byte* ptr2 = &sourceBuffer[0])
				{
					float* ptr3 = (float*)ptr;
					float* ptr4 = (float*)ptr2;
					int num = bytesRead / 4;
					for (int i = 0; i < num; i++)
					{
						ptr3[i] += ptr4[i];
					}
				}
			}
		}
	}
	/// <summary>
	/// Converts from mono to stereo, allowing freedom to route all, some, or none of the incoming signal to left or right channels
	/// </summary>
	public class MonoToStereoProvider16 : IWaveProvider
	{
		private readonly IWaveProvider sourceProvider;

		private byte[] sourceBuffer;

		/// <summary>
		/// 1.0 to copy the mono stream to the left channel without adjusting volume
		/// </summary>
		public float LeftVolume { get; set; }

		/// <summary>
		/// 1.0 to copy the mono stream to the right channel without adjusting volume
		/// </summary>
		public float RightVolume { get; set; }

		/// <summary>
		/// Output Wave Format
		/// </summary>
		public WaveFormat WaveFormat { get; }

		/// <summary>
		/// Creates a new stereo waveprovider based on a mono input
		/// </summary>
		/// <param name="sourceProvider">Mono 16 bit PCM input</param>
		public MonoToStereoProvider16(IWaveProvider sourceProvider)
		{
			if (sourceProvider.WaveFormat.Encoding != WaveFormatEncoding.Pcm)
			{
				throw new ArgumentException("Source must be PCM");
			}
			if (sourceProvider.WaveFormat.Channels != 1)
			{
				throw new ArgumentException("Source must be Mono");
			}
			if (sourceProvider.WaveFormat.BitsPerSample != 16)
			{
				throw new ArgumentException("Source must be 16 bit");
			}
			this.sourceProvider = sourceProvider;
			WaveFormat = new WaveFormat(sourceProvider.WaveFormat.SampleRate, 2);
			RightVolume = 1f;
			LeftVolume = 1f;
		}

		/// <summary>
		/// Reads bytes from this WaveProvider
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = count / 2;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			WaveBuffer waveBuffer = new WaveBuffer(sourceBuffer);
			WaveBuffer waveBuffer2 = new WaveBuffer(buffer);
			int num2 = sourceProvider.Read(sourceBuffer, 0, num) / 2;
			int num3 = offset / 2;
			for (int i = 0; i < num2; i++)
			{
				short num4 = waveBuffer.ShortBuffer[i];
				waveBuffer2.ShortBuffer[num3++] = (short)(LeftVolume * (float)num4);
				waveBuffer2.ShortBuffer[num3++] = (short)(RightVolume * (float)num4);
			}
			return num2 * 4;
		}
	}
	/// <summary>
	/// Allows any number of inputs to be patched to outputs
	/// Uses could include swapping left and right channels, turning mono into stereo,
	/// feeding different input sources to different soundcard outputs etc
	/// </summary>
	public class MultiplexingWaveProvider : IWaveProvider
	{
		private readonly IList<IWaveProvider> inputs;

		private readonly int outputChannelCount;

		private readonly int inputChannelCount;

		private readonly List<int> mappings;

		private readonly int bytesPerSample;

		/// <summary>
		/// persistent temporary buffer to prevent creating work for garbage collector
		/// </summary>
		private byte[] inputBuffer;

		/// <summary>
		/// The WaveFormat of this WaveProvider
		/// </summary>
		public WaveFormat WaveFormat { get; }

		/// <summary>
		/// The number of input channels. Note that this is not the same as the number of input wave providers. If you pass in
		/// one stereo and one mono input provider, the number of input channels is three.
		/// </summary>
		public int InputChannelCount => inputChannelCount;

		/// <summary>
		/// The number of output channels, as specified in the constructor.
		/// </summary>
		public int OutputChannelCount => outputChannelCount;

		/// <summary>
		/// Creates a multiplexing wave provider, allowing re-patching of input channels to different
		/// output channels. Number of outputs is equal to total number of channels in inputs
		/// </summary>
		/// <param name="inputs">Input wave providers. Must all be of the same format, but can have any number of channels</param>
		public MultiplexingWaveProvider(IEnumerable<IWaveProvider> inputs)
			: this(inputs, -1)
		{
		}

		/// <summary>
		/// Creates a multiplexing wave provider, allowing re-patching of input channels to different
		/// output channels
		/// </summary>
		/// <param name="inputs">Input wave providers. Must all be of the same format, but can have any number of channels</param>
		/// <param name="numberOfOutputChannels">Desired number of output channels. (-1 means use total number of input channels)</param>
		public MultiplexingWaveProvider(IEnumerable<IWaveProvider> inputs, int numberOfOutputChannels)
		{
			this.inputs = new List<IWaveProvider>(inputs);
			outputChannelCount = ((numberOfOutputChannels == -1) ? this.inputs.Sum((IWaveProvider i) => i.WaveFormat.Channels) : numberOfOutputChannels);
			if (this.inputs.Count == 0)
			{
				throw new ArgumentException("You must provide at least one input");
			}
			if (outputChannelCount < 1)
			{
				throw new ArgumentException("You must provide at least one output");
			}
			foreach (IWaveProvider input in this.inputs)
			{
				if (WaveFormat == null)
				{
					if (input.WaveFormat.Encoding == WaveFormatEncoding.Pcm)
					{
						WaveFormat = new WaveFormat(input.WaveFormat.SampleRate, input.WaveFormat.BitsPerSample, outputChannelCount);
					}
					else
					{
						if (input.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
						{
							throw new ArgumentException("Only PCM and 32 bit float are supported");
						}
						WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(input.WaveFormat.SampleRate, outputChannelCount);
					}
				}
				else
				{
					if (input.WaveFormat.BitsPerSample != WaveFormat.BitsPerSample)
					{
						throw new ArgumentException("All inputs must have the same bit depth");
					}
					if (input.WaveFormat.SampleRate != WaveFormat.SampleRate)
					{
						throw new ArgumentException("All inputs must have the same sample rate");
					}
				}
				inputChannelCount += input.WaveFormat.Channels;
			}
			bytesPerSample = WaveFormat.BitsPerSample / 8;
			mappings = new List<int>();
			for (int num = 0; num < outputChannelCount; num++)
			{
				mappings.Add(num % inputChannelCount);
			}
		}

		/// <summary>
		/// Reads data from this WaveProvider
		/// </summary>
		/// <param name="buffer">Buffer to be filled with sample data</param>
		/// <param name="offset">Offset to write to within buffer, usually 0</param>
		/// <param name="count">Number of bytes required</param>
		/// <returns>Number of bytes read</returns>
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = bytesPerSample * outputChannelCount;
			int num2 = count / num;
			int num3 = 0;
			int num4 = 0;
			foreach (IWaveProvider input in inputs)
			{
				int num5 = bytesPerSample * input.WaveFormat.Channels;
				int num6 = num2 * num5;
				inputBuffer = BufferHelpers.Ensure(inputBuffer, num6);
				int num7 = input.Read(inputBuffer, 0, num6);
				num4 = Math.Max(num4, num7 / num5);
				for (int i = 0; i < input.WaveFormat.Channels; i++)
				{
					int num8 = num3 + i;
					for (int j = 0; j < outputChannelCount; j++)
					{
						if (mappings[j] != num8)
						{
							continue;
						}
						int num9 = i * bytesPerSample;
						int num10 = offset + j * bytesPerSample;
						int k;
						for (k = 0; k < num2; k++)
						{
							if (num9 >= num7)
							{
								break;
							}
							Array.Copy(inputBuffer, num9, buffer, num10, bytesPerSample);
							num10 += num;
							num9 += num5;
						}
						for (; k < num2; k++)
						{
							Array.Clear(buffer, num10, bytesPerSample);
							num10 += num;
						}
					}
				}
				num3 += input.WaveFormat.Channels;
			}
			return num4 * num;
		}

		/// <summary>
		/// Connects a specified input channel to an output channel
		/// </summary>
		/// <param name="inputChannel">Input Channel index (zero based). Must be less than InputChannelCount</param>
		/// <param name="outputChannel">Output Channel index (zero based). Must be less than OutputChannelCount</param>
		public void ConnectInputToOutput(int inputChannel, int outputChannel)
		{
			if (inputChannel < 0 || inputChannel >= InputChannelCount)
			{
				throw new ArgumentException("Invalid input channel");
			}
			if (outputChannel < 0 || outputChannel >= OutputChannelCount)
			{
				throw new ArgumentException("Invalid output channel");
			}
			mappings[outputChannel] = inputChannel;
		}
	}
	/// <summary>
	/// Silence producing wave provider
	/// Useful for playing silence when doing a WASAPI Loopback Capture
	/// </summary>
	public class SilenceProvider : IWaveProvider
	{
		/// <summary>
		/// WaveFormat of this silence producing wave provider
		/// </summary>
		public WaveFormat WaveFormat { get; private set; }

		/// <summary>
		/// Creates a new silence producing wave provider
		/// </summary>
		/// <param name="wf">Desired WaveFormat (should be PCM / IEE float</param>
		public SilenceProvider(WaveFormat wf)
		{
			WaveFormat = wf;
		}

		/// <summary>
		/// Read silence from into the buffer
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			Array.Clear(buffer, offset, count);
			return count;
		}
	}
	/// <summary>
	/// Takes a stereo 16 bit input and turns it mono, allowing you to select left or right channel only or mix them together
	/// </summary>
	public class StereoToMonoProvider16 : IWaveProvider
	{
		private readonly IWaveProvider sourceProvider;

		private byte[] sourceBuffer;

		/// <summary>
		/// 1.0 to mix the mono source entirely to the left channel
		/// </summary>
		public float LeftVolume { get; set; }

		/// <summary>
		/// 1.0 to mix the mono source entirely to the right channel
		/// </summary>
		public float RightVolume { get; set; }

		/// <summary>
		/// Output Wave Format
		/// </summary>
		public WaveFormat WaveFormat { get; private set; }

		/// <summary>
		/// Creates a new mono waveprovider based on a stereo input
		/// </summary>
		/// <param name="sourceProvider">Stereo 16 bit PCM input</param>
		public StereoToMonoProvider16(IWaveProvider sourceProvider)
		{
			LeftVolume = 0.5f;
			RightVolume = 0.5f;
			if (sourceProvider.WaveFormat.Encoding != WaveFormatEncoding.Pcm)
			{
				throw new ArgumentException("Source must be PCM");
			}
			if (sourceProvider.WaveFormat.Channels != 2)
			{
				throw new ArgumentException("Source must be stereo");
			}
			if (sourceProvider.WaveFormat.BitsPerSample != 16)
			{
				throw new ArgumentException("Source must be 16 bit");
			}
			this.sourceProvider = sourceProvider;
			WaveFormat = new WaveFormat(sourceProvider.WaveFormat.SampleRate, 1);
		}

		/// <summary>
		/// Reads bytes from this WaveProvider
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = count * 2;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			WaveBuffer waveBuffer = new WaveBuffer(sourceBuffer);
			WaveBuffer waveBuffer2 = new WaveBuffer(buffer);
			int num2 = sourceProvider.Read(sourceBuffer, 0, num);
			int num3 = num2 / 2;
			int num4 = offset / 2;
			for (int i = 0; i < num3; i += 2)
			{
				short num5 = waveBuffer.ShortBuffer[i];
				short num6 = waveBuffer.ShortBuffer[i + 1];
				float num7 = (float)num5 * LeftVolume + (float)num6 * RightVolume;
				if (num7 > 32767f)
				{
					num7 = 32767f;
				}
				if (num7 < -32768f)
				{
					num7 = -32768f;
				}
				waveBuffer2.ShortBuffer[num4++] = (short)num7;
			}
			return num2 / 2;
		}
	}
	/// <summary>
	/// Helper class allowing us to modify the volume of a 16 bit stream without converting to IEEE float
	/// </summary>
	public class VolumeWaveProvider16 : IWaveProvider
	{
		private readonly IWaveProvider sourceProvider;

		private float volume;

		/// <summary>
		/// Gets or sets volume. 
		/// 1.0 is full scale, 0.0 is silence, anything over 1.0 will amplify but potentially clip
		/// </summary>
		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		/// <summary>
		/// WaveFormat of this WaveProvider
		/// </summary>
		public WaveFormat WaveFormat => sourceProvider.WaveFormat;

		/// <summary>
		/// Constructs a new VolumeWaveProvider16
		/// </summary>
		/// <param name="sourceProvider">Source provider, must be 16 bit PCM</param>
		public VolumeWaveProvider16(IWaveProvider sourceProvider)
		{
			Volume = 1f;
			this.sourceProvider = sourceProvider;
			if (sourceProvider.WaveFormat.Encoding != WaveFormatEncoding.Pcm)
			{
				throw new ArgumentException("Expecting PCM input");
			}
			if (sourceProvider.WaveFormat.BitsPerSample != 16)
			{
				throw new ArgumentException("Expecting 16 bit");
			}
		}

		/// <summary>
		/// Read bytes from this WaveProvider
		/// </summary>
		/// <param name="buffer">Buffer to read into</param>
		/// <param name="offset">Offset within buffer to read to</param>
		/// <param name="count">Bytes desired</param>
		/// <returns>Bytes read</returns>
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = sourceProvider.Read(buffer, offset, count);
			if (volume == 0f)
			{
				for (int i = 0; i < num; i++)
				{
					buffer[offset++] = 0;
				}
			}
			else if (volume != 1f)
			{
				for (int j = 0; j < num; j += 2)
				{
					short num2 = (short)((buffer[offset + 1] << 8) | buffer[offset]);
					float num3 = (float)num2 * volume;
					num2 = (short)num3;
					if (Volume > 1f)
					{
						if (num3 > 32767f)
						{
							num2 = short.MaxValue;
						}
						else if (num3 < -32768f)
						{
							num2 = short.MinValue;
						}
					}
					buffer[offset++] = (byte)(num2 & 0xFF);
					buffer[offset++] = (byte)(num2 >> 8);
				}
			}
			return num;
		}
	}
	/// <summary>
	/// Converts 16 bit PCM to IEEE float, optionally adjusting volume along the way
	/// </summary>
	public class Wave16ToFloatProvider : IWaveProvider
	{
		private IWaveProvider sourceProvider;

		private readonly WaveFormat waveFormat;

		private volatile float volume;

		private byte[] sourceBuffer;

		/// <summary>
		/// <see cref="P:NAudio.Wave.IWaveProvider.WaveFormat" />
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Volume of this channel. 1.0 = full scale
		/// </summary>
		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		/// <summary>
		/// Creates a new Wave16toFloatProvider
		/// </summary>
		/// <param name="sourceProvider">the source provider</param>
		public Wave16ToFloatProvider(IWaveProvider sourceProvider)
		{
			if (sourceProvider.WaveFormat.Encoding != WaveFormatEncoding.Pcm)
			{
				throw new ArgumentException("Only PCM supported");
			}
			if (sourceProvider.WaveFormat.BitsPerSample != 16)
			{
				throw new ArgumentException("Only 16 bit audio supported");
			}
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sourceProvider.WaveFormat.SampleRate, sourceProvider.WaveFormat.Channels);
			this.sourceProvider = sourceProvider;
			volume = 1f;
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="destBuffer">The destination buffer</param>
		/// <param name="offset">Offset into the destination buffer</param>
		/// <param name="numBytes">Number of bytes read</param>
		/// <returns>Number of bytes read.</returns>
		public int Read(byte[] destBuffer, int offset, int numBytes)
		{
			int num = numBytes / 2;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			int num2 = sourceProvider.Read(sourceBuffer, offset, num);
			WaveBuffer waveBuffer = new WaveBuffer(sourceBuffer);
			WaveBuffer waveBuffer2 = new WaveBuffer(destBuffer);
			int num3 = num2 / 2;
			int num4 = offset / 4;
			for (int i = 0; i < num3; i++)
			{
				waveBuffer2.FloatBuffer[num4++] = (float)waveBuffer.ShortBuffer[i] / 32768f * volume;
			}
			return num3 * 4;
		}
	}
	/// <summary>
	/// Converts IEEE float to 16 bit PCM, optionally clipping and adjusting volume along the way
	/// </summary>
	public class WaveFloatTo16Provider : IWaveProvider
	{
		private readonly IWaveProvider sourceProvider;

		private readonly WaveFormat waveFormat;

		private volatile float volume;

		private byte[] sourceBuffer;

		/// <summary>
		/// <see cref="P:NAudio.Wave.IWaveProvider.WaveFormat" />
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Volume of this channel. 1.0 = full scale
		/// </summary>
		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		/// <summary>
		/// Creates a new WaveFloatTo16Provider
		/// </summary>
		/// <param name="sourceProvider">the source provider</param>
		public WaveFloatTo16Provider(IWaveProvider sourceProvider)
		{
			if (sourceProvider.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Input wave provider must be IEEE float", "sourceProvider");
			}
			if (sourceProvider.WaveFormat.BitsPerSample != 32)
			{
				throw new ArgumentException("Input wave provider must be 32 bit", "sourceProvider");
			}
			waveFormat = new WaveFormat(sourceProvider.WaveFormat.SampleRate, 16, sourceProvider.WaveFormat.Channels);
			this.sourceProvider = sourceProvider;
			volume = 1f;
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="destBuffer">The destination buffer</param>
		/// <param name="offset">Offset into the destination buffer</param>
		/// <param name="numBytes">Number of bytes read</param>
		/// <returns>Number of bytes read.</returns>
		public int Read(byte[] destBuffer, int offset, int numBytes)
		{
			int num = numBytes * 2;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			int num2 = sourceProvider.Read(sourceBuffer, 0, num);
			WaveBuffer waveBuffer = new WaveBuffer(sourceBuffer);
			WaveBuffer waveBuffer2 = new WaveBuffer(destBuffer);
			int num3 = num2 / 4;
			int num4 = offset / 2;
			for (int i = 0; i < num3; i++)
			{
				float num5 = waveBuffer.FloatBuffer[i] * volume;
				if (num5 > 1f)
				{
					num5 = 1f;
				}
				if (num5 < -1f)
				{
					num5 = -1f;
				}
				waveBuffer2.ShortBuffer[num4++] = (short)(num5 * 32767f);
			}
			return num3 * 2;
		}
	}
	/// <summary>
	/// Buffered WaveProvider taking source data from WaveIn
	/// </summary>
	public class WaveInProvider : IWaveProvider
	{
		private readonly IWaveIn waveIn;

		private readonly BufferedWaveProvider bufferedWaveProvider;

		/// <summary>
		/// The WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => waveIn.WaveFormat;

		/// <summary>
		/// Creates a new WaveInProvider
		/// n.b. Should make sure the WaveFormat is set correctly on IWaveIn before calling
		/// </summary>
		/// <param name="waveIn">The source of wave data</param>
		public WaveInProvider(IWaveIn waveIn)
		{
			this.waveIn = waveIn;
			waveIn.DataAvailable += OnDataAvailable;
			bufferedWaveProvider = new BufferedWaveProvider(WaveFormat);
		}

		private void OnDataAvailable(object sender, WaveInEventArgs e)
		{
			bufferedWaveProvider.AddSamples(e.Buffer, 0, e.BytesRecorded);
		}

		/// <summary>
		/// Reads data from the WaveInProvider
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			return bufferedWaveProvider.Read(buffer, offset, count);
		}
	}
	/// <summary>
	/// Base class for creating a 16 bit wave provider
	/// </summary>
	public abstract class WaveProvider16 : IWaveProvider
	{
		private WaveFormat waveFormat;

		/// <summary>
		/// The Wave Format
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Initializes a new instance of the WaveProvider16 class 
		/// defaulting to 44.1kHz mono
		/// </summary>
		public WaveProvider16()
			: this(44100, 1)
		{
		}

		/// <summary>
		/// Initializes a new instance of the WaveProvider16 class with the specified
		/// sample rate and number of channels
		/// </summary>
		public WaveProvider16(int sampleRate, int channels)
		{
			SetWaveFormat(sampleRate, channels);
		}

		/// <summary>
		/// Allows you to specify the sample rate and channels for this WaveProvider
		/// (should be initialised before you pass it to a wave player)
		/// </summary>
		public void SetWaveFormat(int sampleRate, int channels)
		{
			waveFormat = new WaveFormat(sampleRate, 16, channels);
		}

		/// <summary>
		/// Implements the Read method of IWaveProvider by delegating to the abstract
		/// Read method taking a short array
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			WaveBuffer waveBuffer = new WaveBuffer(buffer);
			int sampleCount = count / 2;
			return Read(waveBuffer.ShortBuffer, offset / 2, sampleCount) * 2;
		}

		/// <summary>
		/// Method to override in derived classes
		/// Supply the requested number of samples into the buffer
		/// </summary>
		public abstract int Read(short[] buffer, int offset, int sampleCount);
	}
	/// <summary>
	/// Base class for creating a 32 bit floating point wave provider
	/// Can also be used as a base class for an ISampleProvider that can 
	/// be plugged straight into anything requiring an IWaveProvider
	/// </summary>
	public abstract class WaveProvider32 : IWaveProvider, ISampleProvider
	{
		private WaveFormat waveFormat;

		/// <summary>
		/// The Wave Format
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Initializes a new instance of the WaveProvider32 class 
		/// defaulting to 44.1kHz mono
		/// </summary>
		public WaveProvider32()
			: this(44100, 1)
		{
		}

		/// <summary>
		/// Initializes a new instance of the WaveProvider32 class with the specified
		/// sample rate and number of channels
		/// </summary>
		public WaveProvider32(int sampleRate, int channels)
		{
			SetWaveFormat(sampleRate, channels);
		}

		/// <summary>
		/// Allows you to specify the sample rate and channels for this WaveProvider
		/// (should be initialised before you pass it to a wave player)
		/// </summary>
		public void SetWaveFormat(int sampleRate, int channels)
		{
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);
		}

		/// <summary>
		/// Implements the Read method of IWaveProvider by delegating to the abstract
		/// Read method taking a float array
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			WaveBuffer waveBuffer = new WaveBuffer(buffer);
			int sampleCount = count / 4;
			return Read(waveBuffer.FloatBuffer, offset / 4, sampleCount) * 4;
		}

		/// <summary>
		/// Method to override in derived classes
		/// Supply the requested number of samples into the buffer
		/// </summary>
		public abstract int Read(float[] buffer, int offset, int sampleCount);
	}
	/// <summary>
	/// Utility class to intercept audio from an IWaveProvider and
	/// save it to disk
	/// </summary>
	public class WaveRecorder : IWaveProvider, IDisposable
	{
		private WaveFileWriter writer;

		private IWaveProvider source;

		/// <summary>
		/// The WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => source.WaveFormat;

		/// <summary>
		/// Constructs a new WaveRecorder
		/// </summary>
		/// <param name="destination">The location to write the WAV file to</param>
		/// <param name="source">The Source Wave Provider</param>
		public WaveRecorder(IWaveProvider source, string destination)
		{
			this.source = source;
			writer = new WaveFileWriter(destination, source.WaveFormat);
		}

		/// <summary>
		/// Read simply returns what the source returns, but writes to disk along the way
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = source.Read(buffer, offset, count);
			writer.Write(buffer, offset, num);
			return num;
		}

		/// <summary>
		/// Closes the WAV file
		/// </summary>
		public void Dispose()
		{
			if (writer != null)
			{
				writer.Dispose();
				writer = null;
			}
		}
	}
	/// <summary>A read-only stream of AIFF data based on an aiff file
	/// with an associated WaveFormat
	/// originally contributed to NAudio by Giawa
	/// </summary>
	public class AiffFileReader : WaveStream
	{
		/// <summary>
		/// AIFF Chunk
		/// </summary>
		public struct AiffChunk
		{
			/// <summary>
			/// Chunk Name
			/// </summary>
			public string ChunkName;

			/// <summary>
			/// Chunk Length
			/// </summary>
			public uint ChunkLength;

			/// <summary>
			/// Chunk start
			/// </summary>
			public uint ChunkStart;

			/// <summary>
			/// Creates a new AIFF Chunk
			/// </summary>
			public AiffChunk(uint start, string name, uint length)
			{
				ChunkStart = start;
				ChunkName = name;
				ChunkLength = length + ((length % 2 == 1) ? 1u : 0u);
			}
		}

		private readonly WaveFormat waveFormat;

		private readonly bool ownInput;

		private readonly long dataPosition;

		private readonly int dataChunkLength;

		private readonly List<AiffChunk> chunks = new List<AiffChunk>();

		private Stream waveStream;

		private readonly object lockObject = new object();

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override long Length => dataChunkLength;

		/// <summary>
		/// Number of Samples (if possible to calculate)
		/// </summary>
		public long SampleCount
		{
			get
			{
				if (waveFormat.Encoding == WaveFormatEncoding.Pcm || waveFormat.Encoding == WaveFormatEncoding.Extensible || waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
				{
					return dataChunkLength / BlockAlign;
				}
				throw new FormatException("Sample count is calculated only for the standard encodings");
			}
		}

		/// <summary>
		/// Position in the AIFF file
		/// <see cref="P:System.IO.Stream.Position" />
		/// </summary>
		public override long Position
		{
			get
			{
				return waveStream.Position - dataPosition;
			}
			set
			{
				lock (lockObject)
				{
					value = Math.Min(value, Length);
					value -= value % waveFormat.BlockAlign;
					waveStream.Position = value + dataPosition;
				}
			}
		}

		/// <summary>Supports opening a AIF file</summary>
		/// <remarks>The AIF is of similar nastiness to the WAV format.
		/// This supports basic reading of uncompressed PCM AIF files,
		/// with 8, 16, 24 and 32 bit PCM data.
		/// </remarks>
		public AiffFileReader(string aiffFile)
			: this(File.OpenRead(aiffFile))
		{
			ownInput = true;
		}

		/// <summary>
		/// Creates an Aiff File Reader based on an input stream
		/// </summary>
		/// <param name="inputStream">The input stream containing a AIF file including header</param>
		public AiffFileReader(Stream inputStream)
		{
			waveStream = inputStream;
			ReadAiffHeader(waveStream, out waveFormat, out dataPosition, out dataChunkLength, chunks);
			Position = 0L;
		}

		/// <summary>
		/// Ensures valid AIFF header and then finds data offset.
		/// </summary>
		/// <param name="stream">The stream, positioned at the start of audio data</param>
		/// <param name="format">The format found</param>
		/// <param name="dataChunkPosition">The position of the data chunk</param>
		/// <param name="dataChunkLength">The length of the data chunk</param>
		/// <param name="chunks">Additional chunks found</param>
		public static void ReadAiffHeader(Stream stream, out WaveFormat format, out long dataChunkPosition, out int dataChunkLength, List<AiffChunk> chunks)
		{
			dataChunkPosition = -1L;
			format = null;
			BinaryReader binaryReader = new BinaryReader(stream);
			if (ReadChunkName(binaryReader) != "FORM")
			{
				throw new FormatException("Not an AIFF file - no FORM header.");
			}
			ConvertInt(binaryReader.ReadBytes(4));
			string text = ReadChunkName(binaryReader);
			if (text != "AIFC" && text != "AIFF")
			{
				throw new FormatException("Not an AIFF file - no AIFF/AIFC header.");
			}
			dataChunkLength = 0;
			while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
			{
				AiffChunk item = ReadChunkHeader(binaryReader);
				if (item.ChunkName == "\0\0\0\0" || binaryReader.BaseStream.Position + item.ChunkLength > binaryReader.BaseStream.Length)
				{
					break;
				}
				if (item.ChunkName == "COMM")
				{
					short channels = ConvertShort(binaryReader.ReadBytes(2));
					ConvertInt(binaryReader.ReadBytes(4));
					short bits = ConvertShort(binaryReader.ReadBytes(2));
					double num = IEEE.ConvertFromIeeeExtended(binaryReader.ReadBytes(10));
					format = new WaveFormat((int)num, bits, channels);
					if (item.ChunkLength > 18 && text == "AIFC")
					{
						if (new string(binaryReader.ReadChars(4)).ToLower() != "none")
						{
							throw new FormatException("Compressed AIFC is not supported.");
						}
						binaryReader.ReadBytes((int)(item.ChunkLength - 22));
					}
					else
					{
						binaryReader.ReadBytes((int)(item.ChunkLength - 18));
					}
				}
				else if (item.ChunkName == "SSND")
				{
					uint num2 = ConvertInt(binaryReader.ReadBytes(4));
					ConvertInt(binaryReader.ReadBytes(4));
					dataChunkPosition = item.ChunkStart + 16 + num2;
					dataChunkLength = (int)(item.ChunkLength - 8);
					binaryReader.BaseStream.Position += item.ChunkLength - 8;
				}
				else
				{
					chunks?.Add(item);
					binaryReader.BaseStream.Position += item.ChunkLength;
				}
			}
			if (format == null)
			{
				throw new FormatException("Invalid AIFF file - No COMM chunk found.");
			}
			if (dataChunkPosition == -1)
			{
				throw new FormatException("Invalid AIFF file - No SSND chunk found.");
			}
		}

		/// <summary>
		/// Cleans up the resources associated with this AiffFileReader
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && waveStream != null)
			{
				if (ownInput)
				{
					waveStream.Dispose();
				}
				waveStream = null;
			}
			base.Dispose(disposing);
		}

		/// <summary>
		/// Reads bytes from the AIFF File
		/// <see cref="M:System.IO.Stream.Read(System.Byte[],System.Int32,System.Int32)" />
		/// </summary>
		public override int Read(byte[] array, int offset, int count)
		{
			if (count % waveFormat.BlockAlign != 0)
			{
				throw new ArgumentException($"Must read complete blocks: requested {count}, block align is {WaveFormat.BlockAlign}");
			}
			lock (lockObject)
			{
				if (Position + count > dataChunkLength)
				{
					count = dataChunkLength - (int)Position;
				}
				byte[] array2 = new byte[count];
				int num = waveStream.Read(array2, offset, count);
				int num2 = WaveFormat.BitsPerSample / 8;
				for (int i = 0; i < num; i += num2)
				{
					if (WaveFormat.BitsPerSample == 8)
					{
						array[i] = array2[i];
						continue;
					}
					if (WaveFormat.BitsPerSample == 16)
					{
						array[i] = array2[i + 1];
						array[i + 1] = array2[i];
						continue;
					}
					if (WaveFormat.BitsPerSample == 24)
					{
						array[i] = array2[i + 2];
						array[i + 1] = array2[i + 1];
						array[i + 2] = array2[i];
						continue;
					}
					if (WaveFormat.BitsPerSample == 32)
					{
						array[i] = array2[i + 3];
						array[i + 1] = array2[i + 2];
						array[i + 2] = array2[i + 1];
						array[i + 3] = array2[i];
						continue;
					}
					throw new FormatException("Unsupported PCM format.");
				}
				return num;
			}
		}

		private static uint ConvertInt(byte[] buffer)
		{
			if (buffer.Length != 4)
			{
				throw new Exception("Incorrect length for long.");
			}
			return (uint)((buffer[0] << 24) | (buffer[1] << 16) | (buffer[2] << 8) | buffer[3]);
		}

		private static short ConvertShort(byte[] buffer)
		{
			if (buffer.Length != 2)
			{
				throw new Exception("Incorrect length for int.");
			}
			return (short)((buffer[0] << 8) | buffer[1]);
		}

		private static AiffChunk ReadChunkHeader(BinaryReader br)
		{
			return new AiffChunk((uint)br.BaseStream.Position, ReadChunkName(br), ConvertInt(br.ReadBytes(4)));
		}

		private static string ReadChunkName(BinaryReader br)
		{
			return new string(br.ReadChars(4));
		}
	}
	/// <summary>
	/// Helper stream that lets us read from compressed audio files with large block alignment
	/// as though we could read any amount and reposition anywhere
	/// </summary>
	public class BlockAlignReductionStream : WaveStream
	{
		private WaveStream sourceStream;

		private long position;

		private readonly CircularBuffer circularBuffer;

		private long bufferStartPosition;

		private byte[] sourceBuffer;

		private readonly object lockObject = new object();

		/// <summary>
		/// Block alignment of this stream
		/// </summary>
		public override int BlockAlign => WaveFormat.BitsPerSample / 8 * WaveFormat.Channels;

		/// <summary>
		/// Wave Format
		/// </summary>
		public override WaveFormat WaveFormat => sourceStream.WaveFormat;

		/// <summary>
		/// Length of this Stream
		/// </summary>
		public override long Length => sourceStream.Length;

		/// <summary>
		/// Current position within stream
		/// </summary>
		public override long Position
		{
			get
			{
				return position;
			}
			set
			{
				lock (lockObject)
				{
					if (position != value)
					{
						if (position % BlockAlign != 0L)
						{
							throw new ArgumentException("Position must be block aligned");
						}
						long num = value - value % sourceStream.BlockAlign;
						if (sourceStream.Position != num)
						{
							sourceStream.Position = num;
							circularBuffer.Reset();
							bufferStartPosition = sourceStream.Position;
						}
						position = value;
					}
				}
			}
		}

		private long BufferEndPosition => bufferStartPosition + circularBuffer.Count;

		/// <summary>
		/// Creates a new BlockAlignReductionStream
		/// </summary>
		/// <param name="sourceStream">the input stream</param>
		public BlockAlignReductionStream(WaveStream sourceStream)
		{
			this.sourceStream = sourceStream;
			circularBuffer = new CircularBuffer(sourceStream.WaveFormat.AverageBytesPerSecond * 4);
		}

		private byte[] GetSourceBuffer(int size)
		{
			if (sourceBuffer == null || sourceBuffer.Length < size)
			{
				sourceBuffer = new byte[size * 2];
			}
			return sourceBuffer;
		}

		/// <summary>
		/// Disposes this WaveStream
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && sourceStream != null)
			{
				sourceStream.Dispose();
				sourceStream = null;
			}
			base.Dispose(disposing);
		}

		/// <summary>
		/// Reads data from this stream
		/// </summary>
		/// <param name="buffer"></param>
		/// <param name="offset"></param>
		/// <param name="count"></param>
		/// <returns></returns>
		public override int Read(byte[] buffer, int offset, int count)
		{
			lock (lockObject)
			{
				while (BufferEndPosition < position + count)
				{
					int num = count;
					if (num % sourceStream.BlockAlign != 0)
					{
						num = count + sourceStream.BlockAlign - count % sourceStream.BlockAlign;
					}
					int num2 = sourceStream.Read(GetSourceBuffer(num), 0, num);
					circularBuffer.Write(GetSourceBuffer(num), 0, num2);
					if (num2 == 0)
					{
						break;
					}
				}
				if (bufferStartPosition < position)
				{
					circularBuffer.Advance((int)(position - bufferStartPosition));
					bufferStartPosition = position;
				}
				int num3 = circularBuffer.Read(buffer, offset, count);
				position += num3;
				bufferStartPosition = position;
				return num3;
			}
		}
	}
	/// <summary>
	/// Holds information on a cue: a labeled position within a Wave file
	/// </summary>
	public class Cue
	{
		/// <summary>
		/// Cue position in samples
		/// </summary>
		public int Position { get; }

		/// <summary>
		/// Label of the cue
		/// </summary>
		public string Label { get; }

		/// <summary>
		/// Creates a Cue based on a sample position and label 
		/// </summary>
		/// <param name="position"></param>
		/// <param name="label"></param>
		public Cue(int position, string label)
		{
			Position = position;
			Label = label ?? string.Empty;
		}
	}
	/// <summary>
	/// Holds a list of cues
	/// </summary>
	/// <remarks>
	/// The specs for reading and writing cues from the cue and list RIFF chunks 
	/// are from http://www.sonicspot.com/guide/wavefiles.html and http://www.wotsit.org/
	/// ------------------------------
	/// The cues are stored like this:
	/// ------------------------------
	/// struct CuePoint
	/// {
	///  Int32 dwIdentifier;
	///  Int32 dwPosition;
	///  Int32 fccChunk;
	///  Int32 dwChunkStart;
	///  Int32 dwBlockStart;
	///  Int32 dwSampleOffset;
	/// } 
	///
	/// struct CueChunk
	/// {
	///  Int32 chunkID;
	///  Int32 chunkSize;
	///  Int32 dwCuePoints;
	///  CuePoint[] points;
	/// }
	/// ------------------------------
	/// Labels look like this:
	/// ------------------------------
	/// struct ListHeader 
	/// {
	///   Int32 listID;      /* 'list' */
	///   Int32 chunkSize;   /* includes the Type ID below */
	///   Int32 typeID;      /* 'adtl' */
	/// } 
	///
	/// struct LabelChunk 
	/// {
	///   Int32 chunkID;
	///   Int32 chunkSize;
	///   Int32 dwIdentifier;
	///   Char[] dwText;  /* Encoded with extended ASCII */
	/// } LabelChunk;
	/// </remarks>
	public class CueList
	{
		private readonly List<Cue> cues = new List<Cue>();

		/// <summary>
		/// Gets sample positions for the embedded cues
		/// </summary>
		/// <returns>Array containing the cue positions</returns>
		public int[] CuePositions
		{
			get
			{
				int[] array = new int[cues.Count];
				for (int i = 0; i < cues.Count; i++)
				{
					array[i] = cues[i].Position;
				}
				return array;
			}
		}

		/// <summary>
		/// Gets labels for the embedded cues
		/// </summary>
		/// <returns>Array containing the labels</returns>
		public string[] CueLabels
		{
			get
			{
				string[] array = new string[cues.Count];
				for (int i = 0; i < cues.Count; i++)
				{
					array[i] = cues[i].Label;
				}
				return array;
			}
		}

		/// <summary>
		/// Number of cues
		/// </summary>
		public int Count => cues.Count;

		/// <summary>
		/// Accesses the cue at the specified index
		/// </summary>
		/// <param name="index"></param>
		/// <returns></returns>
		public Cue this[int index] => cues[index];

		/// <summary>
		/// Creates an empty cue list
		/// </summary>
		public CueList()
		{
		}

		/// <summary>
		/// Adds an item to the list
		/// </summary>
		/// <param name="cue">Cue</param>
		public void Add(Cue cue)
		{
			cues.Add(cue);
		}

		/// <summary>
		/// Creates a cue list from the cue RIFF chunk and the list RIFF chunk
		/// </summary>
		/// <param name="cueChunkData">The data contained in the cue chunk</param>
		/// <param name="listChunkData">The data contained in the list chunk</param>
		internal CueList(byte[] cueChunkData, byte[] listChunkData)
		{
			int num = BitConverter.ToInt32(cueChunkData, 0);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int[] array = new int[num];
			int num2 = 0;
			int num3 = 4;
			while (cueChunkData.Length - num3 >= 24)
			{
				dictionary[BitConverter.ToInt32(cueChunkData, num3)] = num2;
				array[num2] = BitConverter.ToInt32(cueChunkData, num3 + 20);
				num3 += 24;
				num2++;
			}
			string[] array2 = new string[num];
			int num4 = 0;
			int num5 = ChunkIdentifier.ChunkIdentifierToInt32("labl");
			for (int i = 4; listChunkData.Length - i >= 16; i += num4 + num4 % 2 + 12)
			{
				if (BitConverter.ToInt32(listChunkData, i) == num5)
				{
					num4 = BitConverter.ToInt32(listChunkData, i + 4) - 4;
					int key = BitConverter.ToInt32(listChunkData, i + 8);
					num2 = dictionary[key];
					array2[num2] = Encoding.UTF8.GetString(listChunkData, i + 12, num4 - 1);
				}
			}
			for (int j = 0; j < num; j++)
			{
				cues.Add(new Cue(array[j], array2[j]));
			}
		}

		/// <summary>
		/// Gets the cues as the concatenated cue and list RIFF chunks.
		/// </summary>
		/// <returns>RIFF chunks containing the cue data</returns>
		internal byte[] GetRiffChunks()
		{
			if (Count == 0)
			{
				return null;
			}
			int num = 12 + 24 * Count;
			int num2 = 12;
			for (int i = 0; i < Count; i++)
			{
				int num3 = Encoding.UTF8.GetBytes(this[i].Label).Length + 1;
				num2 += num3 + num3 % 2 + 12;
			}
			byte[] array = new byte[num + num2];
			int value = ChunkIdentifier.ChunkIdentifierToInt32("cue ");
			int value2 = ChunkIdentifier.ChunkIdentifierToInt32("data");
			int value3 = ChunkIdentifier.ChunkIdentifierToInt32("LIST");
			int value4 = ChunkIdentifier.ChunkIdentifierToInt32("adtl");
			int value5 = ChunkIdentifier.ChunkIdentifierToInt32("labl");
			using MemoryStream output = new MemoryStream(array);
			using BinaryWriter binaryWriter = new BinaryWriter(output);
			binaryWriter.Write(value);
			binaryWriter.Write(num - 8);
			binaryWriter.Write(Count);
			for (int j = 0; j < Count; j++)
			{
				int position = this[j].Position;
				binaryWriter.Write(j);
				binaryWriter.Write(position);
				binaryWriter.Write(value2);
				binaryWriter.Seek(8, SeekOrigin.Current);
				binaryWriter.Write(position);
			}
			binaryWriter.Write(value3);
			binaryWriter.Write(num2 - 8);
			binaryWriter.Write(value4);
			for (int k = 0; k < Count; k++)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(this[k].Label);
				binaryWriter.Write(value5);
				binaryWriter.Write(bytes.Length + 1 + 4);
				binaryWriter.Write(k);
				binaryWriter.Write(bytes);
				if (bytes.Length % 2 == 0)
				{
					binaryWriter.Seek(2, SeekOrigin.Current);
				}
				else
				{
					binaryWriter.Seek(1, SeekOrigin.Current);
				}
			}
			return array;
		}

		/// <summary>
		/// Checks if the cue and list chunks exist and if so, creates a cue list
		/// </summary>
		internal static CueList FromChunks(WaveFileReader reader)
		{
			CueList result = null;
			byte[] array = null;
			byte[] array2 = null;
			foreach (RiffChunk extraChunk in reader.ExtraChunks)
			{
				if (extraChunk.IdentifierAsString.ToLower() == "cue ")
				{
					array = reader.GetChunkData(extraChunk);
				}
				else if (extraChunk.IdentifierAsString.ToLower() == "list")
				{
					array2 = reader.GetChunkData(extraChunk);
				}
			}
			if (array != null && array2 != null)
			{
				result = new CueList(array, array2);
			}
			return result;
		}
	}
	/// <summary>
	/// A wave file reader supporting cue reading
	/// </summary>
	public class CueWaveFileReader : WaveFileReader
	{
		private CueList cues;

		/// <summary>
		/// Cue List (can be null if cues not present)
		/// </summary>
		public CueList Cues
		{
			get
			{
				if (cues == null)
				{
					cues = CueList.FromChunks(this);
				}
				return cues;
			}
		}

		/// <summary>
		/// Loads a wavefile and supports reading cues
		/// </summary>
		/// <param name="fileName"></param>
		public CueWaveFileReader(string fileName)
			: base(fileName)
		{
		}

		/// <summary>
		/// Loads a wave from a stream and supports reading cues
		/// </summary>
		/// <param name="inputStream"></param>
		public CueWaveFileReader(Stream inputStream)
			: base(inputStream)
		{
		}
	}
	/// <summary>
	/// An interface for WaveStreams which can report notification of individual samples
	/// </summary>
	public interface ISampleNotifier
	{
		/// <summary>
		/// A sample has been detected
		/// </summary>
		event EventHandler<SampleEventArgs> Sample;
	}
	/// <summary>
	/// Sample event arguments
	/// </summary>
	public class SampleEventArgs : EventArgs
	{
		/// <summary>
		/// Left sample
		/// </summary>
		public float Left { get; set; }

		/// <summary>
		/// Right sample
		/// </summary>
		public float Right { get; set; }

		/// <summary>
		/// Constructor
		/// </summary>
		public SampleEventArgs(float left, float right)
		{
			Left = left;
			Right = right;
		}
	}
	internal class Mp3Index
	{
		public long FilePosition { get; set; }

		public long SamplePosition { get; set; }

		public int SampleCount { get; set; }

		public int ByteCount { get; set; }
	}
	/// <summary>
	/// Class for reading from MP3 files
	/// </summary>
	public class Mp3FileReaderBase : WaveStream
	{
		/// <summary>
		/// Function that can create an MP3 Frame decompressor
		/// </summary>
		/// <param name="mp3Format">A WaveFormat object describing the MP3 file format</param>
		/// <returns>An MP3 Frame decompressor</returns>
		public delegate IMp3FrameDecompressor FrameDecompressorBuilder(WaveFormat mp3Format);

		private readonly WaveFormat waveFormat;

		private Stream mp3Stream;

		private readonly long mp3DataLength;

		private readonly long dataStartPosition;

		private readonly XingHeader xingHeader;

		private readonly bool ownInputStream;

		private List<Mp3Index> tableOfContents;

		private int tocIndex;

		private long totalSamples;

		private readonly int bytesPerSample;

		private readonly int bytesPerDecodedFrame;

		private IMp3FrameDecompressor decompressor;

		private readonly byte[] decompressBuffer;

		private int decompressBufferOffset;

		private int decompressLeftovers;

		private bool repositionedFlag;

		private long position;

		private readonly object repositionLock = new object();

		/// <summary>
		/// The MP3 wave format (n.b. NOT the output format of this stream - see the WaveFormat property)
		/// </summary>
		public Mp3WaveFormat Mp3WaveFormat { get; private set; }

		/// <summary>
		/// ID3v2 tag if present
		/// </summary>
		public Id3v2Tag Id3v2Tag { get; }

		/// <summary>
		/// ID3v1 tag if present
		/// </summary>
		public byte[] Id3v1Tag { get; }

		/// <summary>
		/// This is the length in bytes of data available to be read out from the Read method
		/// (i.e. the decompressed MP3 length)
		/// n.b. this may return 0 for files whose length is unknown
		/// </summary>
		public override long Length => totalSamples * bytesPerSample;

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// <see cref="P:System.IO.Stream.Position" />
		/// </summary>
		public override long Position
		{
			get
			{
				return position;
			}
			set
			{
				lock (repositionLock)
				{
					value = Math.Max(Math.Min(value, Length), 0L);
					long num = value / bytesPerSample;
					Mp3Index mp3Index = null;
					for (int i = 0; i < tableOfContents.Count; i++)
					{
						if (tableOfContents[i].SamplePosition + tableOfContents[i].SampleCount > num)
						{
							mp3Index = tableOfContents[i];
							tocIndex = i;
							break;
						}
					}
					decompressBufferOffset = 0;
					decompressLeftovers = 0;
					repositionedFlag = true;
					if (mp3Index != null)
					{
						mp3Stream.Position = mp3Index.FilePosition;
						long num2 = num - mp3Index.SamplePosition;
						if (num2 > 0)
						{
							decompressBufferOffset = (int)num2 * bytesPerSample;
						}
					}
					else
					{
						mp3Stream.Position = mp3DataLength + dataStartPosition;
					}
					position = value;
				}
			}
		}

		/// <summary>
		/// Xing header if present
		/// </summary>
		public XingHeader XingHeader => xingHeader;

		/// <summary>Supports opening a MP3 file</summary>
		/// <param name="mp3FileName">MP3 File name</param>
		/// <param name="frameDecompressorBuilder">Factory method to build a frame decompressor</param>
		public Mp3FileReaderBase(string mp3FileName, FrameDecompressorBuilder frameDecompressorBuilder)
			: this(File.OpenRead(mp3FileName), frameDecompressorBuilder, ownInputStream: true)
		{
		}

		/// <summary>
		/// Opens MP3 from a stream rather than a file
		/// Will not dispose of this stream itself
		/// </summary>
		/// <param name="inputStream">The incoming stream containing MP3 data</param>
		/// <param name="frameDecompressorBuilder">Factory method to build a frame decompressor</param>
		public Mp3FileReaderBase(Stream inputStream, FrameDecompressorBuilder frameDecompressorBuilder)
			: this(inputStream, frameDecompressorBuilder, ownInputStream: false)
		{
		}

		protected Mp3FileReaderBase(Stream inputStream, FrameDecompressorBuilder frameDecompressorBuilder, bool ownInputStream)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			if (frameDecompressorBuilder == null)
			{
				throw new ArgumentNullException("frameDecompressorBuilder");
			}
			this.ownInputStream = ownInputStream;
			try
			{
				mp3Stream = inputStream;
				Id3v2Tag = Id3v2Tag.ReadTag(mp3Stream);
				dataStartPosition = mp3Stream.Position;
				Mp3Frame mp3Frame = Mp3Frame.LoadFromStream(mp3Stream);
				if (mp3Frame == null)
				{
					throw new InvalidDataException("Invalid MP3 file - no MP3 Frames Detected");
				}
				double num = mp3Frame.BitRate;
				xingHeader = XingHeader.LoadXingHeader(mp3Frame);
				if (xingHeader != null)
				{
					dataStartPosition = mp3Stream.Position;
				}
				Mp3Frame mp3Frame2 = Mp3Frame.LoadFromStream(mp3Stream);
				if (mp3Frame2 != null && (mp3Frame2.SampleRate != mp3Frame.SampleRate || mp3Frame2.ChannelMode != mp3Frame.ChannelMode))
				{
					dataStartPosition = mp3Frame2.FileOffset;
					mp3Frame = mp3Frame2;
				}
				mp3DataLength = mp3Stream.Length - dataStartPosition;
				mp3Stream.Position = mp3Stream.Length - 128;
				byte[] array = new byte[128];
				mp3Stream.Read(array, 0, 128);
				if (array[0] == 84 && array[1] == 65 && array[2] == 71)
				{
					Id3v1Tag = array;
					mp3DataLength -= 128L;
				}
				mp3Stream.Position = dataStartPosition;
				Mp3WaveFormat = new Mp3WaveFormat(mp3Frame.SampleRate, (mp3Frame.ChannelMode == ChannelMode.Mono) ? 1 : 2, mp3Frame.FrameLength, (int)num);
				CreateTableOfContents();
				tocIndex = 0;
				num = (double)mp3DataLength * 8.0 / TotalSeconds();
				mp3Stream.Position = dataStartPosition;
				Mp3WaveFormat = new Mp3WaveFormat(mp3Frame.SampleRate, (mp3Frame.ChannelMode == ChannelMode.Mono) ? 1 : 2, mp3Frame.FrameLength, (int)num);
				decompressor = frameDecompressorBuilder(Mp3WaveFormat);
				waveFormat = decompressor.OutputFormat;
				bytesPerSample = decompressor.OutputFormat.BitsPerSample / 8 * decompressor.OutputFormat.Channels;
				bytesPerDecodedFrame = 1152 * bytesPerSample;
				decompressBuffer = new byte[bytesPerDecodedFrame * 2];
			}
			catch (Exception)
			{
				if (ownInputStream)
				{
					inputStream.Dispose();
				}
				throw;
			}
		}

		private void CreateTableOfContents()
		{
			try
			{
				tableOfContents = new List<Mp3Index>((int)(mp3DataLength / 400));
				Mp3Frame mp3Frame;
				do
				{
					Mp3Index mp3Index = new Mp3Index();
					mp3Index.FilePosition = mp3Stream.Position;
					mp3Index.SamplePosition = totalSamples;
					mp3Frame = ReadNextFrame(readData: false);
					if (mp3Frame != null)
					{
						ValidateFrameFormat(mp3Frame);
						totalSamples += mp3Frame.SampleCount;
						mp3Index.SampleCount = mp3Frame.SampleCount;
						mp3Index.ByteCount = (int)(mp3Stream.Position - mp3Index.FilePosition);
						tableOfContents.Add(mp3Index);
					}
				}
				while (mp3Frame != null);
			}
			catch (EndOfStreamException)
			{
			}
		}

		private void ValidateFrameFormat(Mp3Frame frame)
		{
			if (frame.SampleRate != Mp3WaveFormat.SampleRate)
			{
				throw new InvalidOperationException($"Got a frame at sample rate {frame.SampleRate}, in an MP3 with sample rate {Mp3WaveFormat.SampleRate}. Mp3FileReader does not support sample rate changes.");
			}
			if (((frame.ChannelMode == ChannelMode.Mono) ? 1 : 2) != Mp3WaveFormat.Channels)
			{
				throw new InvalidOperationException($"Got a frame with channel mode {frame.ChannelMode}, in an MP3 with {Mp3WaveFormat.Channels} channels. Mp3FileReader does not support changes to channel count.");
			}
		}

		/// <summary>
		/// Gets the total length of this file in milliseconds.
		/// </summary>
		private double TotalSeconds()
		{
			return (double)totalSamples / (double)Mp3WaveFormat.SampleRate;
		}

		/// <summary>
		/// Reads the next mp3 frame
		/// </summary>
		/// <returns>Next mp3 frame, or null if EOF</returns>
		public Mp3Frame ReadNextFrame()
		{
			Mp3Frame mp3Frame = ReadNextFrame(readData: true);
			if (mp3Frame != null)
			{
				position += mp3Frame.SampleCount * bytesPerSample;
			}
			return mp3Frame;
		}

		/// <summary>
		/// Reads the next mp3 frame
		/// </summary>
		/// <returns>Next mp3 frame, or null if EOF</returns>
		private Mp3Frame ReadNextFrame(bool readData)
		{
			Mp3Frame mp3Frame = null;
			try
			{
				mp3Frame = Mp3Frame.LoadFromStream(mp3Stream, readData);
				if (mp3Frame != null)
				{
					tocIndex++;
				}
			}
			catch (EndOfStreamException)
			{
			}
			return mp3Frame;
		}

		/// <summary>
		/// Reads decompressed PCM data from our MP3 file.
		/// </summary>
		public override int Read(byte[] sampleBuffer, int offset, int numBytes)
		{
			int num = 0;
			lock (repositionLock)
			{
				if (decompressLeftovers != 0)
				{
					int num2 = Math.Min(decompressLeftovers, numBytes);
					Array.Copy(decompressBuffer, decompressBufferOffset, sampleBuffer, offset, num2);
					decompressLeftovers -= num2;
					if (decompressLeftovers == 0)
					{
						decompressBufferOffset = 0;
					}
					else
					{
						decompressBufferOffset += num2;
					}
					num += num2;
					offset += num2;
				}
				int num3 = tocIndex;
				if (repositionedFlag)
				{
					decompressor.Reset();
					tocIndex = Math.Max(0, tocIndex - 3);
					mp3Stream.Position = tableOfContents[tocIndex].FilePosition;
					repositionedFlag = false;
				}
				while (num < numBytes)
				{
					Mp3Frame mp3Frame = ReadNextFrame(readData: true);
					if (mp3Frame == null)
					{
						break;
					}
					int num4 = decompressor.DecompressFrame(mp3Frame, decompressBuffer, 0);
					if (tocIndex > num3 && num4 != 0)
					{
						if (tocIndex == num3 + 1 && num4 == bytesPerDecodedFrame * 2)
						{
							Array.Copy(decompressBuffer, bytesPerDecodedFrame, decompressBuffer, 0, bytesPerDecodedFrame);
							num4 = bytesPerDecodedFrame;
						}
						int num5 = Math.Min(num4 - decompressBufferOffset, numBytes - num);
						Array.Copy(decompressBuffer, decompressBufferOffset, sampleBuffer, offset, num5);
						if (num5 + decompressBufferOffset < num4)
						{
							decompressBufferOffset = num5 + decompressBufferOffset;
							decompressLeftovers = num4 - decompressBufferOffset;
						}
						else
						{
							decompressBufferOffset = 0;
							decompressLeftovers = 0;
						}
						offset += num5;
						num += num5;
					}
				}
			}
			position += num;
			return num;
		}

		/// <summary>
		/// Disposes this WaveStream
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (mp3Stream != null)
				{
					if (ownInputStream)
					{
						mp3Stream.Dispose();
					}
					mp3Stream = null;
				}
				if (decompressor != null)
				{
					decompressor.Dispose();
					decompressor = null;
				}
			}
			base.Dispose(disposing);
		}
	}
	/// <summary>
	/// WaveStream that simply passes on data from its source stream
	/// (e.g. a MemoryStream)
	/// </summary>
	public class RawSourceWaveStream : WaveStream
	{
		private readonly Stream sourceStream;

		private readonly WaveFormat waveFormat;

		/// <summary>
		/// The WaveFormat of this stream
		/// </summary>
		public override WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// The length in bytes of this stream (if supported)
		/// </summary>
		public override long Length => sourceStream.Length;

		/// <summary>
		/// The current position in this stream
		/// </summary>
		public override long Position
		{
			get
			{
				return sourceStream.Position;
			}
			set
			{
				sourceStream.Position = value - value % waveFormat.BlockAlign;
			}
		}

		/// <summary>
		/// Initialises a new instance of RawSourceWaveStream
		/// </summary>
		/// <param name="sourceStream">The source stream containing raw audio</param>
		/// <param name="waveFormat">The waveformat of the audio in the source stream</param>
		public RawSourceWaveStream(Stream sourceStream, WaveFormat waveFormat)
		{
			this.sourceStream = sourceStream;
			this.waveFormat = waveFormat;
		}

		/// <summary>
		/// Initialises a new instance of RawSourceWaveStream
		/// </summary>
		/// <param name="byteStream">The buffer containing raw audio</param>
		/// <param name="offset">Offset in the source buffer to read from</param>
		/// <param name="count">Number of bytes to read in the buffer</param>
		/// <param name="waveFormat">The waveformat of the audio in the source stream</param>
		public RawSourceWaveStream(byte[] byteStream, int offset, int count, WaveFormat waveFormat)
		{
			sourceStream = new MemoryStream(byteStream, offset, count);
			this.waveFormat = waveFormat;
		}

		/// <summary>
		/// Reads data from the stream
		/// </summary>
		public override int Read(byte[] buffer, int offset, int count)
		{
			try
			{
				return sourceStream.Read(buffer, offset, count);
			}
			catch (EndOfStreamException)
			{
				return 0;
			}
		}
	}
	/// <summary>
	/// Holds information about a RIFF file chunk
	/// </summary>
	public class RiffChunk
	{
		/// <summary>
		/// The chunk identifier
		/// </summary>
		public int Identifier { get; }

		/// <summary>
		/// The chunk identifier converted to a string
		/// </summary>
		public string IdentifierAsString => Encoding.UTF8.GetString(BitConverter.GetBytes(Identifier));

		/// <summary>
		/// The chunk length
		/// </summary>
		public int Length { get; private set; }

		/// <summary>
		/// The stream position this chunk is located at
		/// </summary>
		public long StreamPosition { get; private set; }

		/// <summary>
		/// Creates a RiffChunk object
		/// </summary>
		public RiffChunk(int identifier, int length, long streamPosition)
		{
			Identifier = identifier;
			Length = length;
			StreamPosition = streamPosition;
		}
	}
	/// <summary>
	/// A simple compressor
	/// </summary>
	public class SimpleCompressorEffect : ISampleProvider
	{
		private readonly ISampleProvider sourceStream;

		private readonly SimpleCompressor simpleCompressor;

		private readonly int channels;

		private readonly object lockObject = new object();

		/// <summary>
		/// Make-up Gain
		/// </summary>
		public double MakeUpGain
		{
			get
			{
				return simpleCompressor.MakeUpGain;
			}
			set
			{
				lock (lockObject)
				{
					simpleCompressor.MakeUpGain = value;
				}
			}
		}

		/// <summary>
		/// Threshold
		/// </summary>
		public double Threshold
		{
			get
			{
				return simpleCompressor.Threshold;
			}
			set
			{
				lock (lockObject)
				{
					simpleCompressor.Threshold = value;
				}
			}
		}

		/// <summary>
		/// Ratio
		/// </summary>
		public double Ratio
		{
			get
			{
				return simpleCompressor.Ratio;
			}
			set
			{
				lock (lockObject)
				{
					simpleCompressor.Ratio = value;
				}
			}
		}

		/// <summary>
		/// Attack time
		/// </summary>
		public double Attack
		{
			get
			{
				return simpleCompressor.Attack;
			}
			set
			{
				lock (lockObject)
				{
					simpleCompressor.Attack = value;
				}
			}
		}

		/// <summary>
		/// Release time
		/// </summary>
		public double Release
		{
			get
			{
				return simpleCompressor.Release;
			}
			set
			{
				lock (lockObject)
				{
					simpleCompressor.Release = value;
				}
			}
		}

		/// <summary>
		/// Turns gain on or off
		/// </summary>
		public bool Enabled { get; set; }

		/// <summary>
		/// Gets the WaveFormat of this stream
		/// </summary>
		public WaveFormat WaveFormat => sourceStream.WaveFormat;

		/// <summary>
		/// Create a new simple compressor stream
		/// </summary>
		/// <param name="sourceStream">Source stream</param>
		public SimpleCompressorEffect(ISampleProvider sourceStream)
		{
			this.sourceStream = sourceStream;
			channels = sourceStream.WaveFormat.Channels;
			simpleCompressor = new SimpleCompressor(5.0, 10.0, sourceStream.WaveFormat.SampleRate);
			simpleCompressor.Threshold = 16.0;
			simpleCompressor.Ratio = 6.0;
			simpleCompressor.MakeUpGain = 16.0;
		}

		/// <summary>
		/// Reads bytes from this stream
		/// </summary>
		/// <param name="array">Buffer to read into</param>
		/// <param name="offset">Offset in array to read into</param>
		/// <param name="count">Number of bytes to read</param>
		/// <returns>Number of bytes read</returns>
		public int Read(float[] array, int offset, int count)
		{
			lock (lockObject)
			{
				int num = sourceStream.Read(array, offset, count);
				if (Enabled)
				{
					for (int i = 0; i < num; i += channels)
					{
						double @in = array[offset + i];
						double in2 = ((channels == 1) ? 0f : array[offset + i + 1]);
						simpleCompressor.Process(ref @in, ref in2);
						array[offset + i] = (float)@in;
						if (channels > 1)
						{
							array[offset + i + 1] = (float)in2;
						}
					}
				}
				return num;
			}
		}
	}
	/// <summary>
	/// WaveStream that converts 32 bit audio back down to 16 bit, clipping if necessary
	/// </summary>
	public class Wave32To16Stream : WaveStream
	{
		private WaveStream sourceStream;

		private readonly WaveFormat waveFormat;

		private readonly long length;

		private long position;

		private bool clip;

		private float volume;

		private readonly object lockObject = new object();

		/// <summary>
		/// The <see cref="M:NAudio.Wave.Wave32To16Stream.Read(System.Byte[],System.Int32,System.Int32)" /> method reuses the same buffer to prevent
		/// unnecessary allocations.
		/// </summary>
		private byte[] sourceBuffer;

		/// <summary>
		/// Sets the volume for this stream. 1.0f is full scale
		/// </summary>
		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.BlockAlign" />
		/// </summary>
		public override int BlockAlign => sourceStream.BlockAlign / 2;

		/// <summary>
		/// Returns the stream length
		/// </summary>
		public override long Length => length;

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
				lock (lockObject)
				{
					value -= value % BlockAlign;
					sourceStream.Position = value * 2;
					position = value;
				}
			}
		}

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Clip indicator. Can be reset.
		/// </summary>
		public bool Clip
		{
			get
			{
				return clip;
			}
			set
			{
				clip = value;
			}
		}

		/// <summary>
		/// Creates a new Wave32To16Stream
		/// </summary>
		/// <param name="sourceStream">the source stream</param>
		public Wave32To16Stream(WaveStream sourceStream)
		{
			if (sourceStream.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Only 32 bit Floating point supported");
			}
			if (sourceStream.WaveFormat.BitsPerSample != 32)
			{
				throw new ArgumentException("Only 32 bit Floating point supported");
			}
			waveFormat = new WaveFormat(sourceStream.WaveFormat.SampleRate, 16, sourceStream.WaveFormat.Channels);
			volume = 1f;
			this.sourceStream = sourceStream;
			length = sourceStream.Length / 2;
			position = sourceStream.Position / 2;
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="destBuffer">Destination buffer</param>
		/// <param name="offset">Offset into destination buffer</param>
		/// <param name="numBytes"></param>
		/// <returns>Number of bytes read.</returns>
		public override int Read(byte[] destBuffer, int offset, int numBytes)
		{
			lock (lockObject)
			{
				int num = numBytes * 2;
				sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
				int num2 = sourceStream.Read(sourceBuffer, 0, num);
				Convert32To16(destBuffer, offset, sourceBuffer, num2);
				position += num2 / 2;
				return num2 / 2;
			}
		}

		/// <summary>
		/// Conversion to 16 bit and clipping
		/// </summary>
		private unsafe void Convert32To16(byte[] destBuffer, int offset, byte[] source, int bytesRead)
		{
			fixed (byte* ptr = &destBuffer[offset])
			{
				fixed (byte* ptr2 = &source[0])
				{
					short* ptr3 = (short*)ptr;
					float* ptr4 = (float*)ptr2;
					int num = bytesRead / 4;
					for (int i = 0; i < num; i++)
					{
						float num2 = ptr4[i] * volume;
						if (num2 > 1f)
						{
							ptr3[i] = short.MaxValue;
							clip = true;
						}
						else if (num2 < -1f)
						{
							ptr3[i] = short.MinValue;
							clip = true;
						}
						else
						{
							ptr3[i] = (short)(num2 * 32767f);
						}
					}
				}
			}
		}

		/// <summary>
		/// Disposes this WaveStream
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && sourceStream != null)
			{
				sourceStream.Dispose();
				sourceStream = null;
			}
			base.Dispose(disposing);
		}
	}
	/// <summary>
	/// Represents Channel for the WaveMixerStream
	/// 32 bit output and 16 bit input
	/// It's output is always stereo
	/// The input stream can be panned
	/// </summary>
	public class WaveChannel32 : WaveStream, ISampleNotifier
	{
		private WaveStream sourceStream;

		private readonly WaveFormat waveFormat;

		private readonly long length;

		private readonly int destBytesPerSample;

		private readonly int sourceBytesPerSample;

		private volatile float volume;

		private volatile float pan;

		private long position;

		private readonly ISampleChunkConverter sampleProvider;

		private readonly object lockObject = new object();

		private SampleEventArgs sampleEventArgs = new SampleEventArgs(0f, 0f);

		/// <summary>
		/// Gets the block alignment for this WaveStream
		/// </summary>
		public override int BlockAlign => (int)SourceToDest(sourceStream.BlockAlign);

		/// <summary>
		/// Returns the stream length
		/// </summary>
		public override long Length => length;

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
				lock (lockObject)
				{
					value -= value % BlockAlign;
					if (value < 0)
					{
						sourceStream.Position = 0L;
					}
					else
					{
						sourceStream.Position = DestToSource(value);
					}
					position = SourceToDest(sourceStream.Position);
				}
			}
		}

		/// <summary>
		/// If true, Read always returns the number of bytes requested
		/// </summary>
		public bool PadWithZeroes { get; set; }

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Volume of this channel. 1.0 = full scale
		/// </summary>
		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		/// <summary>
		/// Pan of this channel (from -1 to 1)
		/// </summary>
		public float Pan
		{
			get
			{
				return pan;
			}
			set
			{
				pan = value;
			}
		}

		/// <summary>
		/// Sample
		/// </summary>
		public event EventHandler<SampleEventArgs> Sample;

		/// <summary>
		/// Creates a new WaveChannel32
		/// </summary>
		/// <param name="sourceStream">the source stream</param>
		/// <param name="volume">stream volume (1 is 0dB)</param>
		/// <param name="pan">pan control (-1 to 1)</param>
		public WaveChannel32(WaveStream sourceStream, float volume, float pan)
		{
			PadWithZeroes = true;
			ISampleChunkConverter[] array = new ISampleChunkConverter[8]
			{
				new Mono8SampleChunkConverter(),
				new Stereo8SampleChunkConverter(),
				new Mono16SampleChunkConverter(),
				new Stereo16SampleChunkConverter(),
				new Mono24SampleChunkConverter(),
				new Stereo24SampleChunkConverter(),
				new MonoFloatSampleChunkConverter(),
				new StereoFloatSampleChunkConverter()
			};
			foreach (ISampleChunkConverter sampleChunkConverter in array)
			{
				if (sampleChunkConverter.Supports(sourceStream.WaveFormat))
				{
					sampleProvider = sampleChunkConverter;
					break;
				}
			}
			if (sampleProvider == null)
			{
				throw new ArgumentException("Unsupported sourceStream format");
			}
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sourceStream.WaveFormat.SampleRate, 2);
			destBytesPerSample = 8;
			this.sourceStream = sourceStream;
			this.volume = volume;
			this.pan = pan;
			sourceBytesPerSample = sourceStream.WaveFormat.Channels * sourceStream.WaveFormat.BitsPerSample / 8;
			length = SourceToDest(sourceStream.Length);
			position = 0L;
		}

		private long SourceToDest(long sourceBytes)
		{
			return sourceBytes / sourceBytesPerSample * destBytesPerSample;
		}

		private long DestToSource(long destBytes)
		{
			return destBytes / destBytesPerSample * sourceBytesPerSample;
		}

		/// <summary>
		/// Creates a WaveChannel32 with default settings
		/// </summary>
		/// <param name="sourceStream">The source stream</param>
		public WaveChannel32(WaveStream sourceStream)
			: this(sourceStream, 1f, 0f)
		{
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="destBuffer">The destination buffer</param>
		/// <param name="offset">Offset into the destination buffer</param>
		/// <param name="numBytes">Number of bytes read</param>
		/// <returns>Number of bytes read.</returns>
		public override int Read(byte[] destBuffer, int offset, int numBytes)
		{
			lock (lockObject)
			{
				int num = 0;
				WaveBuffer waveBuffer = new WaveBuffer(destBuffer);
				if (position < 0)
				{
					num = (int)Math.Min(numBytes, -position);
					for (int i = 0; i < num; i++)
					{
						destBuffer[i + offset] = 0;
					}
				}
				if (num < numBytes)
				{
					sampleProvider.LoadNextChunk(sourceStream, (numBytes - num) / 8);
					int num2 = offset / 4 + num / 4;
					float sampleLeft;
					float sampleRight;
					while (sampleProvider.GetNextSample(out sampleLeft, out sampleRight) && num < numBytes)
					{
						sampleLeft = ((pan <= 0f) ? sampleLeft : (sampleLeft * (1f - pan) / 2f));
						sampleRight = ((pan >= 0f) ? sampleRight : (sampleRight * (pan + 1f) / 2f));
						sampleLeft *= volume;
						sampleRight *= volume;
						waveBuffer.FloatBuffer[num2++] = sampleLeft;
						waveBuffer.FloatBuffer[num2++] = sampleRight;
						num += 8;
						if (Sample != null)
						{
							RaiseSample(sampleLeft, sampleRight);
						}
					}
				}
				if (PadWithZeroes && num < numBytes)
				{
					Array.Clear(destBuffer, offset + num, numBytes - num);
					num = numBytes;
				}
				position += num;
				return num;
			}
		}

		/// <summary>
		/// Determines whether this channel has any data to play
		/// to allow optimisation to not read, but bump position forward
		/// </summary>
		public override bool HasData(int count)
		{
			if (sourceStream.HasData(count))
			{
				if (position + count < 0)
				{
					return false;
				}
				if (position < length)
				{
					return volume != 0f;
				}
				return false;
			}
			return false;
		}

		/// <summary>
		/// Disposes this WaveStream
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && sourceStream != null)
			{
				sourceStream.Dispose();
				sourceStream = null;
			}
			base.Dispose(disposing);
		}

		/// <summary>
		/// Raise the sample event (no check for null because it has already been done)
		/// </summary>
		private void RaiseSample(float left, float right)
		{
			sampleEventArgs.Left = left;
			sampleEventArgs.Right = right;
			Sample(this, sampleEventArgs);
		}
	}
	/// <summary>This class supports the reading of WAV files,
	/// providing a repositionable WaveStream that returns the raw data
	/// contained in the WAV file
	/// </summary>
	public class WaveFileReader : WaveStream
	{
		private readonly WaveFormat waveFormat;

		private readonly bool ownInput;

		private readonly long dataPosition;

		private readonly long dataChunkLength;

		private readonly object lockObject = new object();

		private Stream waveStream;

		/// <summary>
		/// Gets a list of the additional chunks found in this file
		/// </summary>
		public List<RiffChunk> ExtraChunks { get; }

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// This is the length of audio data contained in this WAV file, in bytes
		/// (i.e. the byte length of the data chunk, not the length of the WAV file itself)
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override long Length => dataChunkLength;

		/// <summary>
		/// Number of Sample Frames  (if possible to calculate)
		/// This currently does not take into account number of channels
		/// Multiply number of channels if you want the total number of samples
		/// </summary>
		public long SampleCount
		{
			get
			{
				if (waveFormat.Encoding == WaveFormatEncoding.Pcm || waveFormat.Encoding == WaveFormatEncoding.Extensible || waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
				{
					return dataChunkLength / BlockAlign;
				}
				throw new InvalidOperationException("Sample count is calculated only for the standard encodings");
			}
		}

		/// <summary>
		/// Position in the WAV data chunk.
		/// <see cref="P:System.IO.Stream.Position" />
		/// </summary>
		public override long Position
		{
			get
			{
				return waveStream.Position - dataPosition;
			}
			set
			{
				lock (lockObject)
				{
					value = Math.Min(value, Length);
					value -= value % waveFormat.BlockAlign;
					waveStream.Position = value + dataPosition;
				}
			}
		}

		/// <summary>Supports opening a WAV file</summary>
		/// <remarks>The WAV file format is a real mess, but we will only
		/// support the basic WAV file format which actually covers the vast
		/// majority of WAV files out there. For more WAV file format information
		/// visit www.wotsit.org. If you have a WAV file that can't be read by
		/// this class, email it to the NAudio project and we will probably
		/// fix this reader to support it
		/// </remarks>
		public WaveFileReader(string waveFile)
			: this(File.OpenRead(waveFile), ownInput: true)
		{
		}

		/// <summary>
		/// Creates a Wave File Reader based on an input stream
		/// </summary>
		/// <param name="inputStream">The input stream containing a WAV file including header</param>
		public WaveFileReader(Stream inputStream)
			: this(inputStream, ownInput: false)
		{
		}

		private WaveFileReader(Stream inputStream, bool ownInput)
		{
			waveStream = inputStream;
			WaveFileChunkReader waveFileChunkReader = new WaveFileChunkReader();
			try
			{
				waveFileChunkReader.ReadWaveHeader(inputStream);
				waveFormat = waveFileChunkReader.WaveFormat;
				dataPosition = waveFileChunkReader.DataChunkPosition;
				dataChunkLength = waveFileChunkReader.DataChunkLength;
				ExtraChunks = waveFileChunkReader.RiffChunks;
			}
			catch
			{
				if (ownInput)
				{
					inputStream.Dispose();
				}
				throw;
			}
			Position = 0L;
			this.ownInput = ownInput;
		}

		/// <summary>
		/// Gets the data for the specified chunk
		/// </summary>
		public byte[] GetChunkData(RiffChunk chunk)
		{
			long position = waveStream.Position;
			waveStream.Position = chunk.StreamPosition;
			byte[] array = new byte[chunk.Length];
			waveStream.Read(array, 0, array.Length);
			waveStream.Position = position;
			return array;
		}

		/// <summary>
		/// Cleans up the resources associated with this WaveFileReader
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && waveStream != null)
			{
				if (ownInput)
				{
					waveStream.Dispose();
				}
				waveStream = null;
			}
			base.Dispose(disposing);
		}

		/// <summary>
		/// Reads bytes from the Wave File
		/// <see cref="M:System.IO.Stream.Read(System.Byte[],System.Int32,System.Int32)" />
		/// </summary>
		public override int Read(byte[] array, int offset, int count)
		{
			if (count % waveFormat.BlockAlign != 0)
			{
				throw new ArgumentException($"Must read complete blocks: requested {count}, block align is {WaveFormat.BlockAlign}");
			}
			lock (lockObject)
			{
				if (Position + count > dataChunkLength)
				{
					count = (int)(dataChunkLength - Position);
				}
				return waveStream.Read(array, offset, count);
			}
		}

		/// <summary>
		/// Attempts to read the next sample or group of samples as floating point normalised into the range -1.0f to 1.0f
		/// </summary>
		/// <returns>An array of samples, 1 for mono, 2 for stereo etc. Null indicates end of file reached
		/// </returns>
		public float[] ReadNextSampleFrame()
		{
			WaveFormatEncoding encoding = waveFormat.Encoding;
			if (encoding != WaveFormatEncoding.Pcm && encoding != WaveFormatEncoding.IeeeFloat && encoding != WaveFormatEncoding.Extensible)
			{
				throw new InvalidOperationException("Only 16, 24 or 32 bit PCM or IEEE float audio data supported");
			}
			float[] array = new float[waveFormat.Channels];
			int num = waveFormat.Channels * (waveFormat.BitsPerSample / 8);
			byte[] array2 = new byte[num];
			int num2 = Read(array2, 0, num);
			if (num2 == 0)
			{
				return null;
			}
			if (num2 < num)
			{
				throw new InvalidDataException("Unexpected end of file");
			}
			int num3 = 0;
			for (int i = 0; i < waveFormat.Channels; i++)
			{
				if (waveFormat.BitsPerSample == 16)
				{
					array[i] = (float)BitConverter.ToInt16(array2, num3) / 32768f;
					num3 += 2;
					continue;
				}
				if (waveFormat.BitsPerSample == 24)
				{
					array[i] = (float)(((sbyte)array2[num3 + 2] << 16) | (array2[num3 + 1] << 8) | array2[num3]) / 8388608f;
					num3 += 3;
					continue;
				}
				if (waveFormat.BitsPerSample == 32 && waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
				{
					array[i] = BitConverter.ToSingle(array2, num3);
					num3 += 4;
					continue;
				}
				if (waveFormat.BitsPerSample == 32)
				{
					array[i] = (float)BitConverter.ToInt32(array2, num3) / 2.1474836E+09f;
					num3 += 4;
					continue;
				}
				throw new InvalidOperationException("Unsupported bit depth");
			}
			return array;
		}

		/// <summary>
		/// Attempts to read a sample into a float. n.b. only applicable for uncompressed formats
		/// Will normalise the value read into the range -1.0f to 1.0f if it comes from a PCM encoding
		/// </summary>
		/// <returns>False if the end of the WAV data chunk was reached</returns>
		[Obsolete("Use ReadNextSampleFrame instead (this version does not support stereo properly)")]
		public bool TryReadFloat(out float sampleValue)
		{
			float[] array = ReadNextSampleFrame();
			sampleValue = ((array != null) ? array[0] : 0f);
			return array != null;
		}
	}
	/// <summary>
	/// WaveStream that can mix together multiple 32 bit input streams
	/// (Normally used with stereo input channels)
	/// All channels must have the same number of inputs
	/// </summary>
	public class WaveMixerStream32 : WaveStream
	{
		private readonly List<WaveStream> inputStreams;

		private readonly object inputsLock;

		private WaveFormat waveFormat;

		private long length;

		private long position;

		private readonly int bytesPerSample;

		/// <summary>
		/// The number of inputs to this mixer
		/// </summary>
		public int InputCount => inputStreams.Count;

		/// <summary>
		/// Automatically stop when all inputs have been read
		/// </summary>
		public bool AutoStop { get; set; }

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.BlockAlign" />
		/// </summary>
		public override int BlockAlign => waveFormat.BlockAlign;

		/// <summary>
		/// Length of this Wave Stream (in bytes)
		/// <see cref="P:System.IO.Stream.Length" />
		/// </summary>
		public override long Length => length;

		/// <summary>
		/// Position within this Wave Stream (in bytes)
		/// <see cref="P:System.IO.Stream.Position" />
		/// </summary>
		public override long Position
		{
			get
			{
				return position;
			}
			set
			{
				lock (inputsLock)
				{
					value = Math.Min(value, Length);
					foreach (WaveStream inputStream in inputStreams)
					{
						inputStream.Position = Math.Min(value, inputStream.Length);
					}
					position = value;
				}
			}
		}

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Creates a new 32 bit WaveMixerStream
		/// </summary>
		public WaveMixerStream32()
		{
			AutoStop = true;
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(44100, 2);
			bytesPerSample = 4;
			inputStreams = new List<WaveStream>();
			inputsLock = new object();
		}

		/// <summary>
		/// Creates a new 32 bit WaveMixerStream
		/// </summary>
		/// <param name="inputStreams">An Array of WaveStreams - must all have the same format.
		/// Use WaveChannel is designed for this purpose.</param>
		/// <param name="autoStop">Automatically stop when all inputs have been read</param>
		/// <exception cref="T:System.ArgumentException">Thrown if the input streams are not 32 bit floating point,
		/// or if they have different formats to each other</exception>
		public WaveMixerStream32(IEnumerable<WaveStream> inputStreams, bool autoStop)
			: this()
		{
			AutoStop = autoStop;
			foreach (WaveStream inputStream in inputStreams)
			{
				AddInputStream(inputStream);
			}
		}

		/// <summary>
		/// Add a new input to the mixer
		/// </summary>
		/// <param name="waveStream">The wave input to add</param>
		public void AddInputStream(WaveStream waveStream)
		{
			if (waveStream.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Must be IEEE floating point", "waveStream");
			}
			if (waveStream.WaveFormat.BitsPerSample != 32)
			{
				throw new ArgumentException("Only 32 bit audio currently supported", "waveStream");
			}
			if (inputStreams.Count == 0)
			{
				int sampleRate = waveStream.WaveFormat.SampleRate;
				int channels = waveStream.WaveFormat.Channels;
				waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);
			}
			else if (!waveStream.WaveFormat.Equals(waveFormat))
			{
				throw new ArgumentException("All incoming channels must have the same format", "waveStream");
			}
			lock (inputsLock)
			{
				inputStreams.Add(waveStream);
				length = Math.Max(length, waveStream.Length);
				waveStream.Position = Position;
			}
		}

		/// <summary>
		/// Remove a WaveStream from the mixer
		/// </summary>
		/// <param name="waveStream">waveStream to remove</param>
		public void RemoveInputStream(WaveStream waveStream)
		{
			lock (inputsLock)
			{
				if (!inputStreams.Remove(waveStream))
				{
					return;
				}
				long val = 0L;
				foreach (WaveStream inputStream in inputStreams)
				{
					val = Math.Max(val, inputStream.Length);
				}
				length = val;
			}
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="buffer">buffer to read into</param>
		/// <param name="offset">offset into buffer</param>
		/// <param name="count">number of bytes required</param>
		/// <returns>Number of bytes read.</returns>
		/// <exception cref="T:System.ArgumentException">Thrown if an invalid number of bytes requested</exception>
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (AutoStop && position + count > length)
			{
				count = (int)(length - position);
			}
			if (count % bytesPerSample != 0)
			{
				throw new ArgumentException("Must read an whole number of samples", "count");
			}
			Array.Clear(buffer, offset, count);
			int val = 0;
			byte[] array = new byte[count];
			lock (inputsLock)
			{
				foreach (WaveStream inputStream in inputStreams)
				{
					if (inputStream.HasData(count))
					{
						int num = inputStream.Read(array, 0, count);
						val = Math.Max(val, num);
						if (num > 0)
						{
							Sum32BitAudio(buffer, offset, array, num);
						}
					}
					else
					{
						val = Math.Max(val, count);
						inputStream.Position += count;
					}
				}
			}
			position += count;
			return count;
		}

		/// <summary>
		/// Actually performs the mixing
		/// </summary>
		private unsafe static void Sum32BitAudio(byte[] destBuffer, int offset, byte[] sourceBuffer, int bytesRead)
		{
			fixed (byte* ptr = &destBuffer[offset])
			{
				fixed (byte* ptr2 = &sourceBuffer[0])
				{
					float* ptr3 = (float*)ptr;
					float* ptr4 = (float*)ptr2;
					int num = bytesRead / 4;
					for (int i = 0; i < num; i++)
					{
						ptr3[i] += ptr4[i];
					}
				}
			}
		}

		/// <summary>
		/// Disposes this WaveStream
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				lock (inputsLock)
				{
					foreach (WaveStream inputStream in inputStreams)
					{
						inputStream.Dispose();
					}
				}
			}
			base.Dispose(disposing);
		}
	}
	/// <summary>
	/// Simply shifts the input stream in time, optionally
	/// clipping its start and end.
	/// (n.b. may include looping in the future)
	/// </summary>
	public class WaveOffsetStream : WaveStream
	{
		private WaveStream sourceStream;

		private long audioStartPosition;

		private long sourceOffsetBytes;

		private long sourceLengthBytes;

		private long length;

		private readonly int bytesPerSample;

		private long position;

		private TimeSpan startTime;

		private TimeSpan sourceOffset;

		private TimeSpan sourceLength;

		private readonly object lockObject = new object();

		/// <summary>
		/// The length of time before which no audio will be played
		/// </summary>
		public TimeSpan StartTime
		{
			get
			{
				return startTime;
			}
			set
			{
				lock (lockObject)
				{
					startTime = value;
					audioStartPosition = (long)(startTime.TotalSeconds * (double)sourceStream.WaveFormat.SampleRate) * bytesPerSample;
					length = audioStartPosition + sourceLengthBytes;
					Position = Position;
				}
			}
		}

		/// <summary>
		/// An offset into the source stream from which to start playing
		/// </summary>
		public TimeSpan SourceOffset
		{
			get
			{
				return sourceOffset;
			}
			set
			{
				lock (lockObject)
				{
					sourceOffset = value;
					sourceOffsetBytes = (long)(sourceOffset.TotalSeconds * (double)sourceStream.WaveFormat.SampleRate) * bytesPerSample;
					Position = Position;
				}
			}
		}

		/// <summary>
		/// Length of time to read from the source stream
		/// </summary>
		public TimeSpan SourceLength
		{
			get
			{
				return sourceLength;
			}
			set
			{
				lock (lockObject)
				{
					sourceLength = value;
					sourceLengthBytes = (long)(sourceLength.TotalSeconds * (double)sourceStream.WaveFormat.SampleRate) * bytesPerSample;
					length = audioStartPosition + sourceLengthBytes;
					Position = Position;
				}
			}
		}

		/// <summary>
		/// Gets the block alignment for this WaveStream
		/// </summary>
		public override int BlockAlign => sourceStream.BlockAlign;

		/// <summary>
		/// Returns the stream length
		/// </summary>
		public override long Length => length;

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
				lock (lockObject)
				{
					value -= value % BlockAlign;
					if (value < audioStartPosition)
					{
						sourceStream.Position = sourceOffsetBytes;
					}
					else
					{
						sourceStream.Position = sourceOffsetBytes + (value - audioStartPosition);
					}
					position = value;
				}
			}
		}

		/// <summary>
		/// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
		/// </summary>
		public override WaveFormat WaveFormat => sourceStream.WaveFormat;

		/// <summary>
		/// Creates a new WaveOffsetStream
		/// </summary>
		/// <param name="sourceStream">the source stream</param>
		/// <param name="startTime">the time at which we should start reading from the source stream</param>
		/// <param name="sourceOffset">amount to trim off the front of the source stream</param>
		/// <param name="sourceLength">length of time to play from source stream</param>
		public WaveOffsetStream(WaveStream sourceStream, TimeSpan startTime, TimeSpan sourceOffset, TimeSpan sourceLength)
		{
			if (sourceStream.WaveFormat.Encoding != WaveFormatEncoding.Pcm)
			{
				throw new ArgumentException("Only PCM supported");
			}
			this.sourceStream = sourceStream;
			position = 0L;
			bytesPerSample = sourceStream.WaveFormat.BitsPerSample / 8 * sourceStream.WaveFormat.Channels;
			StartTime = startTime;
			SourceOffset = sourceOffset;
			SourceLength = sourceLength;
		}

		/// <summary>
		/// Creates a WaveOffsetStream with default settings (no offset or pre-delay,
		/// and whole length of source stream)
		/// </summary>
		/// <param name="sourceStream">The source stream</param>
		public WaveOffsetStream(WaveStream sourceStream)
			: this(sourceStream, TimeSpan.Zero, TimeSpan.Zero, sourceStream.TotalTime)
		{
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="destBuffer">The destination buffer</param>
		/// <param name="offset">Offset into the destination buffer</param>
		/// <param name="numBytes">Number of bytes read</param>
		/// <returns>Number of bytes read.</returns>
		public override int Read(byte[] destBuffer, int offset, int numBytes)
		{
			lock (lockObject)
			{
				int num = 0;
				if (position < audioStartPosition)
				{
					num = (int)Math.Min(numBytes, audioStartPosition - position);
					for (int i = 0; i < num; i++)
					{
						destBuffer[i + offset] = 0;
					}
				}
				if (num < numBytes)
				{
					int count = (int)Math.Min(numBytes - num, sourceLengthBytes + sourceOffsetBytes - sourceStream.Position);
					int num2 = sourceStream.Read(destBuffer, num + offset, count);
					num += num2;
				}
				for (int j = num; j < numBytes; j++)
				{
					destBuffer[offset + j] = 0;
				}
				position += numBytes;
				return numBytes;
			}
		}

		/// <summary>
		/// Determines whether this channel has any data to play
		/// to allow optimisation to not read, but bump position forward
		/// </summary>
		public override bool HasData(int count)
		{
			if (position + count < audioStartPosition)
			{
				return false;
			}
			if (position >= length)
			{
				return false;
			}
			return sourceStream.HasData(count);
		}

		/// <summary>
		/// Disposes this WaveStream
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && sourceStream != null)
			{
				sourceStream.Dispose();
				sourceStream = null;
			}
			base.Dispose(disposing);
		}
	}
	/// <summary>
	/// Base class for all WaveStream classes. Derives from stream.
	/// </summary>
	public abstract class WaveStream : Stream, IWaveProvider
	{
		/// <summary>
		/// Retrieves the WaveFormat for this stream
		/// </summary>
		public abstract WaveFormat WaveFormat { get; }

		/// <summary>
		/// We can read from this stream
		/// </summary>
		public override bool CanRead => true;

		/// <summary>
		/// We can seek within this stream
		/// </summary>
		public override bool CanSeek => true;

		/// <summary>
		/// We can't write to this stream
		/// </summary>
		public override bool CanWrite => false;

		/// <summary>
		/// The block alignment for this wavestream. Do not modify the Position
		/// to anything that is not a whole multiple of this value
		/// </summary>
		public virtual int BlockAlign => WaveFormat.BlockAlign;

		/// <summary>
		/// The current position in the stream in Time format
		/// </summary>
		public virtual TimeSpan CurrentTime
		{
			get
			{
				return TimeSpan.FromSeconds((double)Position / (double)WaveFormat.AverageBytesPerSecond);
			}
			set
			{
				Position = (long)(value.TotalSeconds * (double)WaveFormat.AverageBytesPerSecond);
			}
		}

		/// <summary>
		/// Total length in real-time of the stream (may be an estimate for compressed files)
		/// </summary>
		public virtual TimeSpan TotalTime => TimeSpan.FromSeconds((double)Length / (double)WaveFormat.AverageBytesPerSecond);

		/// <summary>
		/// Flush does not need to do anything
		/// See <see cref="M:System.IO.Stream.Flush" />
		/// </summary>
		public override void Flush()
		{
		}

		/// <summary>
		/// An alternative way of repositioning.
		/// See <see cref="M:System.IO.Stream.Seek(System.Int64,System.IO.SeekOrigin)" />
		/// </summary>
		public override long Seek(long offset, SeekOrigin origin)
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				Position = offset;
				break;
			case SeekOrigin.Current:
				Position += offset;
				break;
			default:
				Position = Length + offset;
				break;
			}
			return Position;
		}

		/// <summary>
		/// Sets the length of the WaveStream. Not Supported.
		/// </summary>
		/// <param name="length"></param>
		public override void SetLength(long length)
		{
			throw new NotSupportedException("Can't set length of a WaveFormatString");
		}

		/// <summary>
		/// Writes to the WaveStream. Not Supported.
		/// </summary>
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("Can't write to a WaveFormatString");
		}

		/// <summary>
		/// Moves forward or backwards the specified number of seconds in the stream
		/// </summary>
		/// <param name="seconds">Number of seconds to move, can be negative</param>
		public void Skip(int seconds)
		{
			long num = Position + WaveFormat.AverageBytesPerSecond * seconds;
			if (num > Length)
			{
				Position = Length;
			}
			else if (num < 0)
			{
				Position = 0L;
			}
			else
			{
				Position = num;
			}
		}

		/// <summary>
		/// Whether the WaveStream has non-zero sample data at the current position for the 
		/// specified count
		/// </summary>
		/// <param name="count">Number of bytes to read</param>
		public virtual bool HasData(int count)
		{
			return Position < Length;
		}
	}
}
namespace NAudio.Wave.WaveFormats
{
	/// <summary>
	/// The WMA wave format. 
	/// May not be much use because WMA codec is a DirectShow DMO not an ACM
	/// </summary>
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	internal class WmaWaveFormat : WaveFormat
	{
		private short wValidBitsPerSample;

		private int dwChannelMask;

		private int dwReserved1;

		private int dwReserved2;

		private short wEncodeOptions;

		private short wReserved3;

		public WmaWaveFormat(int sampleRate, int bitsPerSample, int channels)
			: base(sampleRate, bitsPerSample, channels)
		{
			wValidBitsPerSample = (short)bitsPerSample;
			switch (channels)
			{
			case 1:
				dwChannelMask = 1;
				break;
			case 2:
				dwChannelMask = 3;
				break;
			}
			waveFormatTag = WaveFormatEncoding.WindowsMediaAudio;
		}
	}
}
namespace NAudio.Wave.SampleProviders
{
	/// <summary>
	/// Sample provider interface to make WaveChannel32 extensible
	/// Still a bit ugly, hence internal at the moment - and might even make these into
	/// bit depth converting WaveProviders
	/// </summary>
	internal interface ISampleChunkConverter
	{
		bool Supports(WaveFormat format);

		void LoadNextChunk(IWaveProvider sourceProvider, int samplePairsRequired);

		bool GetNextSample(out float sampleLeft, out float sampleRight);
	}
	internal class Mono16SampleChunkConverter : ISampleChunkConverter
	{
		private int sourceSample;

		private byte[] sourceBuffer;

		private WaveBuffer sourceWaveBuffer;

		private int sourceSamples;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.Pcm && waveFormat.BitsPerSample == 16)
			{
				return waveFormat.Channels == 1;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			int num = samplePairsRequired * 2;
			sourceSample = 0;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			sourceWaveBuffer = new WaveBuffer(sourceBuffer);
			sourceSamples = source.Read(sourceBuffer, 0, num) / 2;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (sourceSample < sourceSamples)
			{
				sampleLeft = (float)sourceWaveBuffer.ShortBuffer[sourceSample++] / 32768f;
				sampleRight = sampleLeft;
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	internal class Mono24SampleChunkConverter : ISampleChunkConverter
	{
		private int offset;

		private byte[] sourceBuffer;

		private int sourceBytes;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.Pcm && waveFormat.BitsPerSample == 24)
			{
				return waveFormat.Channels == 1;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			int num = samplePairsRequired * 3;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			sourceBytes = source.Read(sourceBuffer, 0, num);
			offset = 0;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (offset < sourceBytes)
			{
				sampleLeft = (float)(((sbyte)sourceBuffer[offset + 2] << 16) | (sourceBuffer[offset + 1] << 8) | sourceBuffer[offset]) / 8388608f;
				offset += 3;
				sampleRight = sampleLeft;
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	internal class Mono8SampleChunkConverter : ISampleChunkConverter
	{
		private int offset;

		private byte[] sourceBuffer;

		private int sourceBytes;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.Pcm && waveFormat.BitsPerSample == 8)
			{
				return waveFormat.Channels == 1;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, samplePairsRequired);
			sourceBytes = source.Read(sourceBuffer, 0, samplePairsRequired);
			offset = 0;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (offset < sourceBytes)
			{
				sampleLeft = (float)(int)sourceBuffer[offset] / 256f;
				offset++;
				sampleRight = sampleLeft;
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	internal class MonoFloatSampleChunkConverter : ISampleChunkConverter
	{
		private int sourceSample;

		private byte[] sourceBuffer;

		private WaveBuffer sourceWaveBuffer;

		private int sourceSamples;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
			{
				return waveFormat.Channels == 1;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			int num = samplePairsRequired * 4;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			sourceWaveBuffer = new WaveBuffer(sourceBuffer);
			sourceSamples = source.Read(sourceBuffer, 0, num) / 4;
			sourceSample = 0;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (sourceSample < sourceSamples)
			{
				sampleLeft = sourceWaveBuffer.FloatBuffer[sourceSample++];
				sampleRight = sampleLeft;
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	internal class Stereo16SampleChunkConverter : ISampleChunkConverter
	{
		private int sourceSample;

		private byte[] sourceBuffer;

		private WaveBuffer sourceWaveBuffer;

		private int sourceSamples;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.Pcm && waveFormat.BitsPerSample == 16)
			{
				return waveFormat.Channels == 2;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			int num = samplePairsRequired * 4;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			sourceWaveBuffer = new WaveBuffer(sourceBuffer);
			sourceSamples = source.Read(sourceBuffer, 0, num) / 2;
			sourceSample = 0;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (sourceSample < sourceSamples)
			{
				sampleLeft = (float)sourceWaveBuffer.ShortBuffer[sourceSample++] / 32768f;
				sampleRight = (float)sourceWaveBuffer.ShortBuffer[sourceSample++] / 32768f;
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	internal class Stereo24SampleChunkConverter : ISampleChunkConverter
	{
		private int offset;

		private byte[] sourceBuffer;

		private int sourceBytes;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.Pcm && waveFormat.BitsPerSample == 24)
			{
				return waveFormat.Channels == 2;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			int num = samplePairsRequired * 6;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			sourceBytes = source.Read(sourceBuffer, 0, num);
			offset = 0;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (offset < sourceBytes)
			{
				sampleLeft = (float)(((sbyte)sourceBuffer[offset + 2] << 16) | (sourceBuffer[offset + 1] << 8) | sourceBuffer[offset]) / 8388608f;
				offset += 3;
				sampleRight = (float)(((sbyte)sourceBuffer[offset + 2] << 16) | (sourceBuffer[offset + 1] << 8) | sourceBuffer[offset]) / 8388608f;
				offset += 3;
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	internal class Stereo8SampleChunkConverter : ISampleChunkConverter
	{
		private int offset;

		private byte[] sourceBuffer;

		private int sourceBytes;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.Pcm && waveFormat.BitsPerSample == 8)
			{
				return waveFormat.Channels == 2;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			int num = samplePairsRequired * 2;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			sourceBytes = source.Read(sourceBuffer, 0, num);
			offset = 0;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (offset < sourceBytes)
			{
				sampleLeft = (float)(int)sourceBuffer[offset++] / 256f;
				sampleRight = (float)(int)sourceBuffer[offset++] / 256f;
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	internal class StereoFloatSampleChunkConverter : ISampleChunkConverter
	{
		private int sourceSample;

		private byte[] sourceBuffer;

		private WaveBuffer sourceWaveBuffer;

		private int sourceSamples;

		public bool Supports(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
			{
				return waveFormat.Channels == 2;
			}
			return false;
		}

		public void LoadNextChunk(IWaveProvider source, int samplePairsRequired)
		{
			int num = samplePairsRequired * 8;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			sourceWaveBuffer = new WaveBuffer(sourceBuffer);
			sourceSamples = source.Read(sourceBuffer, 0, num) / 4;
			sourceSample = 0;
		}

		public bool GetNextSample(out float sampleLeft, out float sampleRight)
		{
			if (sourceSample < sourceSamples)
			{
				sampleLeft = sourceWaveBuffer.FloatBuffer[sourceSample++];
				sampleRight = sourceWaveBuffer.FloatBuffer[sourceSample++];
				return true;
			}
			sampleLeft = 0f;
			sampleRight = 0f;
			return false;
		}
	}
	/// <summary>
	/// ADSR sample provider allowing you to specify attack, decay, sustain and release values
	/// </summary>
	public class AdsrSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider source;

		private readonly EnvelopeGenerator adsr;

		private float attackSeconds;

		private float releaseSeconds;

		/// <summary>
		/// Attack time in seconds
		/// </summary>
		public float AttackSeconds
		{
			get
			{
				return attackSeconds;
			}
			set
			{
				attackSeconds = value;
				adsr.AttackRate = attackSeconds * (float)WaveFormat.SampleRate;
			}
		}

		/// <summary>
		/// Release time in seconds
		/// </summary>
		public float ReleaseSeconds
		{
			get
			{
				return releaseSeconds;
			}
			set
			{
				releaseSeconds = value;
				adsr.ReleaseRate = releaseSeconds * (float)WaveFormat.SampleRate;
			}
		}

		/// <summary>
		/// The output WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => source.WaveFormat;

		/// <summary>
		/// Creates a new AdsrSampleProvider with default values
		/// </summary>
		public AdsrSampleProvider(ISampleProvider source)
		{
			if (source.WaveFormat.Channels > 1)
			{
				throw new ArgumentException("Currently only supports mono inputs");
			}
			this.source = source;
			adsr = new EnvelopeGenerator();
			AttackSeconds = 0.01f;
			adsr.SustainLevel = 1f;
			adsr.DecayRate = 0f * (float)WaveFormat.SampleRate;
			ReleaseSeconds = 0.3f;
			adsr.Gate(gate: true);
		}

		/// <summary>
		/// Reads audio from this sample provider
		/// </summary>
		public int Read(float[] buffer, int offset, int count)
		{
			if (adsr.State == EnvelopeGenerator.EnvelopeState.Idle)
			{
				return 0;
			}
			int num = source.Read(buffer, offset, count);
			for (int i = 0; i < num; i++)
			{
				buffer[offset++] *= adsr.Process();
			}
			return num;
		}

		/// <summary>
		/// Enters the Release phase
		/// </summary>
		public void Stop()
		{
			adsr.Gate(gate: false);
		}
	}
	/// <summary>
	/// Sample Provider to concatenate multiple sample providers together
	/// </summary>
	public class ConcatenatingSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider[] providers;

		private int currentProviderIndex;

		/// <summary>
		/// The WaveFormat of this Sample Provider
		/// </summary>
		public WaveFormat WaveFormat => providers[0].WaveFormat;

		/// <summary>
		/// Creates a new ConcatenatingSampleProvider
		/// </summary>
		/// <param name="providers">The source providers to play one after the other. Must all share the same sample rate and channel count</param>
		public ConcatenatingSampleProvider(IEnumerable<ISampleProvider> providers)
		{
			if (providers == null)
			{
				throw new ArgumentNullException("providers");
			}
			this.providers = providers.ToArray();
			if (this.providers.Length == 0)
			{
				throw new ArgumentException("Must provide at least one input", "providers");
			}
			if (this.providers.Any((ISampleProvider p) => p.WaveFormat.Channels != WaveFormat.Channels))
			{
				throw new ArgumentException("All inputs must have the same channel count", "providers");
			}
			if (this.providers.Any((ISampleProvider p) => p.WaveFormat.SampleRate != WaveFormat.SampleRate))
			{
				throw new ArgumentException("All inputs must have the same sample rate", "providers");
			}
		}

		/// <summary>
		/// Read Samples from this sample provider
		/// </summary>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = 0;
			while (num < count && currentProviderIndex < providers.Length)
			{
				int count2 = count - num;
				int num2 = providers[currentProviderIndex].Read(buffer, offset + num, count2);
				num += num2;
				if (num2 == 0)
				{
					currentProviderIndex++;
				}
			}
			return num;
		}
	}
	/// <summary>
	/// Sample Provider to allow fading in and out
	/// </summary>
	public class FadeInOutSampleProvider : ISampleProvider
	{
		private enum FadeState
		{
			Silence,
			FadingIn,
			FullVolume,
			FadingOut
		}

		private readonly object lockObject = new object();

		private readonly ISampleProvider source;

		private int fadeSamplePosition;

		private int fadeSampleCount;

		private FadeState fadeState;

		/// <summary>
		/// WaveFormat of this SampleProvider
		/// </summary>
		public WaveFormat WaveFormat => source.WaveFormat;

		/// <summary>
		/// Creates a new FadeInOutSampleProvider
		/// </summary>
		/// <param name="source">The source stream with the audio to be faded in or out</param>
		/// <param name="initiallySilent">If true, we start faded out</param>
		public FadeInOutSampleProvider(ISampleProvider source, bool initiallySilent = false)
		{
			this.source = source;
			fadeState = ((!initiallySilent) ? FadeState.FullVolume : FadeState.Silence);
		}

		/// <summary>
		/// Requests that a fade-in begins (will start on the next call to Read)
		/// </summary>
		/// <param name="fadeDurationInMilliseconds">Duration of fade in milliseconds</param>
		public void BeginFadeIn(double fadeDurationInMilliseconds)
		{
			lock (lockObject)
			{
				fadeSamplePosition = 0;
				fadeSampleCount = (int)(fadeDurationInMilliseconds * (double)source.WaveFormat.SampleRate / 1000.0);
				fadeState = FadeState.FadingIn;
			}
		}

		/// <summary>
		/// Requests that a fade-out begins (will start on the next call to Read)
		/// </summary>
		/// <param name="fadeDurationInMilliseconds">Duration of fade in milliseconds</param>
		public void BeginFadeOut(double fadeDurationInMilliseconds)
		{
			lock (lockObject)
			{
				fadeSamplePosition = 0;
				fadeSampleCount = (int)(fadeDurationInMilliseconds * (double)source.WaveFormat.SampleRate / 1000.0);
				fadeState = FadeState.FadingOut;
			}
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Buffer to read into</param>
		/// <param name="offset">Offset within buffer to write to</param>
		/// <param name="count">Number of samples desired</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = source.Read(buffer, offset, count);
			lock (lockObject)
			{
				if (fadeState == FadeState.FadingIn)
				{
					FadeIn(buffer, offset, num);
				}
				else if (fadeState == FadeState.FadingOut)
				{
					FadeOut(buffer, offset, num);
				}
				else if (fadeState == FadeState.Silence)
				{
					ClearBuffer(buffer, offset, count);
				}
			}
			return num;
		}

		private static void ClearBuffer(float[] buffer, int offset, int count)
		{
			for (int i = 0; i < count; i++)
			{
				buffer[i + offset] = 0f;
			}
		}

		private void FadeOut(float[] buffer, int offset, int sourceSamplesRead)
		{
			int num = 0;
			while (num < sourceSamplesRead)
			{
				float num2 = 1f - (float)fadeSamplePosition / (float)fadeSampleCount;
				for (int i = 0; i < source.WaveFormat.Channels; i++)
				{
					buffer[offset + num++] *= num2;
				}
				fadeSamplePosition++;
				if (fadeSamplePosition > fadeSampleCount)
				{
					fadeState = FadeState.Silence;
					ClearBuffer(buffer, num + offset, sourceSamplesRead - num);
					break;
				}
			}
		}

		private void FadeIn(float[] buffer, int offset, int sourceSamplesRead)
		{
			int num = 0;
			while (num < sourceSamplesRead)
			{
				float num2 = (float)fadeSamplePosition / (float)fadeSampleCount;
				for (int i = 0; i < source.WaveFormat.Channels; i++)
				{
					buffer[offset + num++] *= num2;
				}
				fadeSamplePosition++;
				if (fadeSamplePosition > fadeSampleCount)
				{
					fadeState = FadeState.FullVolume;
					break;
				}
			}
		}
	}
	/// <summary>
	/// Simple SampleProvider that passes through audio unchanged and raises
	/// an event every n samples with the maximum sample value from the period
	/// for metering purposes
	/// </summary>
	public class MeteringSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider source;

		private readonly float[] maxSamples;

		private int sampleCount;

		private readonly int channels;

		private readonly StreamVolumeEventArgs args;

		/// <summary>
		/// Number of Samples per notification
		/// </summary>
		public int SamplesPerNotification { get; set; }

		/// <summary>
		/// The WaveFormat of this sample provider
		/// </summary>
		public WaveFormat WaveFormat => source.WaveFormat;

		/// <summary>
		/// Raised periodically to inform the user of the max volume
		/// </summary>
		public event EventHandler<StreamVolumeEventArgs> StreamVolume;

		/// <summary>
		/// Initialises a new instance of MeteringSampleProvider that raises 10 stream volume
		/// events per second
		/// </summary>
		/// <param name="source">Source sample provider</param>
		public MeteringSampleProvider(ISampleProvider source)
			: this(source, source.WaveFormat.SampleRate / 10)
		{
		}

		/// <summary>
		/// Initialises a new instance of MeteringSampleProvider 
		/// </summary>
		/// <param name="source">source sampler provider</param>
		/// <param name="samplesPerNotification">Number of samples between notifications</param>
		public MeteringSampleProvider(ISampleProvider source, int samplesPerNotification)
		{
			this.source = source;
			channels = source.WaveFormat.Channels;
			maxSamples = new float[channels];
			SamplesPerNotification = samplesPerNotification;
			args = new StreamVolumeEventArgs
			{
				MaxSampleValues = maxSamples
			};
		}

		/// <summary>
		/// Reads samples from this Sample Provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="count">Number of samples required</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = source.Read(buffer, offset, count);
			if (StreamVolume != null)
			{
				for (int i = 0; i < num; i += channels)
				{
					for (int j = 0; j < channels; j++)
					{
						float val = Math.Abs(buffer[offset + i + j]);
						maxSamples[j] = Math.Max(maxSamples[j], val);
					}
					sampleCount++;
					if (sampleCount >= SamplesPerNotification)
					{
						StreamVolume(this, args);
						sampleCount = 0;
						Array.Clear(maxSamples, 0, channels);
					}
				}
			}
			return num;
		}
	}
	/// <summary>
	/// Event args for aggregated stream volume
	/// </summary>
	public class StreamVolumeEventArgs : EventArgs
	{
		/// <summary>
		/// Max sample values array (one for each channel)
		/// </summary>
		public float[] MaxSampleValues { get; set; }
	}
	/// <summary>
	/// A sample provider mixer, allowing inputs to be added and removed
	/// </summary>
	public class MixingSampleProvider : ISampleProvider
	{
		private readonly List<ISampleProvider> sources;

		private float[] sourceBuffer;

		private const int MaxInputs = 1024;

		/// <summary>
		/// Returns the mixer inputs (read-only - use AddMixerInput to add an input
		/// </summary>
		public IEnumerable<ISampleProvider> MixerInputs => sources;

		/// <summary>
		/// When set to true, the Read method always returns the number
		/// of samples requested, even if there are no inputs, or if the
		/// current inputs reach their end. Setting this to true effectively
		/// makes this a never-ending sample provider, so take care if you plan
		/// to write it out to a file.
		/// </summary>
		public bool ReadFully { get; set; }

		/// <summary>
		/// The output WaveFormat of this sample provider
		/// </summary>
		public WaveFormat WaveFormat { get; private set; }

		/// <summary>
		/// Raised when a mixer input has been removed because it has ended
		/// </summary>
		public event EventHandler<SampleProviderEventArgs> MixerInputEnded;

		/// <summary>
		/// Creates a new MixingSampleProvider, with no inputs, but a specified WaveFormat
		/// </summary>
		/// <param name="waveFormat">The WaveFormat of this mixer. All inputs must be in this format</param>
		public MixingSampleProvider(WaveFormat waveFormat)
		{
			if (waveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Mixer wave format must be IEEE float");
			}
			sources = new List<ISampleProvider>();
			WaveFormat = waveFormat;
		}

		/// <summary>
		/// Creates a new MixingSampleProvider, based on the given inputs
		/// </summary>
		/// <param name="sources">Mixer inputs - must all have the same waveformat, and must
		/// all be of the same WaveFormat. There must be at least one input</param>
		public MixingSampleProvider(IEnumerable<ISampleProvider> sources)
		{
			this.sources = new List<ISampleProvider>();
			foreach (ISampleProvider source in sources)
			{
				AddMixerInput(source);
			}
			if (this.sources.Count == 0)
			{
				throw new ArgumentException("Must provide at least one input in this constructor");
			}
		}

		/// <summary>
		/// Adds a WaveProvider as a Mixer input.
		/// Must be PCM or IEEE float already
		/// </summary>
		/// <param name="mixerInput">IWaveProvider mixer input</param>
		public void AddMixerInput(IWaveProvider mixerInput)
		{
			AddMixerInput(SampleProviderConverters.ConvertWaveProviderIntoSampleProvider(mixerInput));
		}

		/// <summary>
		/// Adds a new mixer input
		/// </summary>
		/// <param name="mixerInput">Mixer input</param>
		public void AddMixerInput(ISampleProvider mixerInput)
		{
			lock (sources)
			{
				if (sources.Count >= 1024)
				{
					throw new InvalidOperationException("Too many mixer inputs");
				}
				sources.Add(mixerInput);
			}
			if (WaveFormat == null)
			{
				WaveFormat = mixerInput.WaveFormat;
			}
			else if (WaveFormat.SampleRate != mixerInput.WaveFormat.SampleRate || WaveFormat.Channels != mixerInput.WaveFormat.Channels)
			{
				throw new ArgumentException("All mixer inputs must have the same WaveFormat");
			}
		}

		/// <summary>
		/// Removes a mixer input
		/// </summary>
		/// <param name="mixerInput">Mixer input to remove</param>
		public void RemoveMixerInput(ISampleProvider mixerInput)
		{
			lock (sources)
			{
				sources.Remove(mixerInput);
			}
		}

		/// <summary>
		/// Removes all mixer inputs
		/// </summary>
		public void RemoveAllMixerInputs()
		{
			lock (sources)
			{
				sources.Clear();
			}
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="count">Number of samples required</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = 0;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, count);
			lock (sources)
			{
				for (int num2 = sources.Count - 1; num2 >= 0; num2--)
				{
					ISampleProvider sampleProvider = sources[num2];
					int num3 = sampleProvider.Read(sourceBuffer, 0, count);
					int num4 = offset;
					for (int i = 0; i < num3; i++)
					{
						if (i >= num)
						{
							buffer[num4++] = sourceBuffer[i];
						}
						else
						{
							buffer[num4++] += sourceBuffer[i];
						}
					}
					num = Math.Max(num3, num);
					if (num3 < count)
					{
						MixerInputEnded?.Invoke(this, new SampleProviderEventArgs(sampleProvider));
						sources.RemoveAt(num2);
					}
				}
			}
			if (ReadFully && num < count)
			{
				int num5 = offset + num;
				while (num5 < offset + count)
				{
					buffer[num5++] = 0f;
				}
				num = count;
			}
			return num;
		}
	}
	/// <summary>
	/// SampleProvider event args
	/// </summary>
	public class SampleProviderEventArgs : EventArgs
	{
		/// <summary>
		/// The Sample Provider
		/// </summary>
		public ISampleProvider SampleProvider { get; private set; }

		/// <summary>
		/// Constructs a new SampleProviderEventArgs
		/// </summary>
		public SampleProviderEventArgs(ISampleProvider sampleProvider)
		{
			SampleProvider = sampleProvider;
		}
	}
	/// <summary>
	/// No nonsense mono to stereo provider, no volume adjustment,
	/// just copies input to left and right. 
	/// </summary>
	public class MonoToStereoSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider source;

		private float[] sourceBuffer;

		/// <summary>
		/// WaveFormat of this provider
		/// </summary>
		public WaveFormat WaveFormat { get; }

		/// <summary>
		/// Multiplier for left channel (default is 1.0)
		/// </summary>
		public float LeftVolume { get; set; }

		/// <summary>
		/// Multiplier for right channel (default is 1.0)
		/// </summary>
		public float RightVolume { get; set; }

		/// <summary>
		/// Initializes a new instance of MonoToStereoSampleProvider
		/// </summary>
		/// <param name="source">Source sample provider</param>
		public MonoToStereoSampleProvider(ISampleProvider source)
		{
			LeftVolume = 1f;
			RightVolume = 1f;
			if (source.WaveFormat.Channels != 1)
			{
				throw new ArgumentException("Source must be mono");
			}
			this.source = source;
			WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(source.WaveFormat.SampleRate, 2);
		}

		/// <summary>
		/// Reads samples from this provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="count">Number of samples required</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int count)
		{
			int count2 = count / 2;
			int num = offset;
			EnsureSourceBuffer(count2);
			int num2 = source.Read(sourceBuffer, 0, count2);
			for (int i = 0; i < num2; i++)
			{
				buffer[num++] = sourceBuffer[i] * LeftVolume;
				buffer[num++] = sourceBuffer[i] * RightVolume;
			}
			return num2 * 2;
		}

		private void EnsureSourceBuffer(int count)
		{
			if (sourceBuffer == null || sourceBuffer.Length < count)
			{
				sourceBuffer = new float[count];
			}
		}
	}
	/// <summary>
	/// Allows any number of inputs to be patched to outputs
	/// Uses could include swapping left and right channels, turning mono into stereo,
	/// feeding different input sources to different soundcard outputs etc
	/// </summary>
	public class MultiplexingSampleProvider : ISampleProvider
	{
		private readonly IList<ISampleProvider> inputs;

		private readonly WaveFormat waveFormat;

		private readonly int outputChannelCount;

		private readonly int inputChannelCount;

		private readonly List<int> mappings;

		/// <summary>
		/// persistent temporary buffer to prevent creating work for garbage collector
		/// </summary>
		private float[] inputBuffer;

		/// <summary>
		/// The output WaveFormat for this SampleProvider
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// The number of input channels. Note that this is not the same as the number of input wave providers. If you pass in
		/// one stereo and one mono input provider, the number of input channels is three.
		/// </summary>
		public int InputChannelCount => inputChannelCount;

		/// <summary>
		/// The number of output channels, as specified in the constructor.
		/// </summary>
		public int OutputChannelCount => outputChannelCount;

		/// <summary>
		/// Creates a multiplexing sample provider, allowing re-patching of input channels to different
		/// output channels
		/// </summary>
		/// <param name="inputs">Input sample providers. Must all be of the same sample rate, but can have any number of channels</param>
		/// <param name="numberOfOutputChannels">Desired number of output channels.</param>
		public MultiplexingSampleProvider(IEnumerable<ISampleProvider> inputs, int numberOfOutputChannels)
		{
			this.inputs = new List<ISampleProvider>(inputs);
			outputChannelCount = numberOfOutputChannels;
			if (this.inputs.Count == 0)
			{
				throw new ArgumentException("You must provide at least one input");
			}
			if (numberOfOutputChannels < 1)
			{
				throw new ArgumentException("You must provide at least one output");
			}
			foreach (ISampleProvider input in this.inputs)
			{
				if (waveFormat == null)
				{
					if (input.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
					{
						throw new ArgumentException("Only 32 bit float is supported");
					}
					waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(input.WaveFormat.SampleRate, numberOfOutputChannels);
				}
				else
				{
					if (input.WaveFormat.BitsPerSample != waveFormat.BitsPerSample)
					{
						throw new ArgumentException("All inputs must have the same bit depth");
					}
					if (input.WaveFormat.SampleRate != waveFormat.SampleRate)
					{
						throw new ArgumentException("All inputs must have the same sample rate");
					}
				}
				inputChannelCount += input.WaveFormat.Channels;
			}
			mappings = new List<int>();
			for (int i = 0; i < outputChannelCount; i++)
			{
				mappings.Add(i % inputChannelCount);
			}
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Buffer to be filled with sample data</param>
		/// <param name="offset">Offset into buffer to start writing to, usually 0</param>
		/// <param name="count">Number of samples required</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = count / outputChannelCount;
			int num2 = 0;
			int num3 = 0;
			foreach (ISampleProvider input in inputs)
			{
				int num4 = num * input.WaveFormat.Channels;
				inputBuffer = BufferHelpers.Ensure(inputBuffer, num4);
				int num5 = input.Read(inputBuffer, 0, num4);
				num3 = Math.Max(num3, num5 / input.WaveFormat.Channels);
				for (int i = 0; i < input.WaveFormat.Channels; i++)
				{
					int num6 = num2 + i;
					for (int j = 0; j < outputChannelCount; j++)
					{
						if (mappings[j] != num6)
						{
							continue;
						}
						int num7 = i;
						int num8 = offset + j;
						int k;
						for (k = 0; k < num; k++)
						{
							if (num7 >= num5)
							{
								break;
							}
							buffer[num8] = inputBuffer[num7];
							num8 += outputChannelCount;
							num7 += input.WaveFormat.Channels;
						}
						for (; k < num; k++)
						{
							buffer[num8] = 0f;
							num8 += outputChannelCount;
						}
					}
				}
				num2 += input.WaveFormat.Channels;
			}
			return num3 * outputChannelCount;
		}

		/// <summary>
		/// Connects a specified input channel to an output channel
		/// </summary>
		/// <param name="inputChannel">Input Channel index (zero based). Must be less than InputChannelCount</param>
		/// <param name="outputChannel">Output Channel index (zero based). Must be less than OutputChannelCount</param>
		public void ConnectInputToOutput(int inputChannel, int outputChannel)
		{
			if (inputChannel < 0 || inputChannel >= InputChannelCount)
			{
				throw new ArgumentException("Invalid input channel");
			}
			if (outputChannel < 0 || outputChannel >= OutputChannelCount)
			{
				throw new ArgumentException("Invalid output channel");
			}
			mappings[outputChannel] = inputChannel;
		}
	}
	/// <summary>
	/// Simple class that raises an event on every sample
	/// </summary>
	public class NotifyingSampleProvider : ISampleProvider, ISampleNotifier
	{
		private readonly ISampleProvider source;

		private readonly SampleEventArgs sampleArgs = new SampleEventArgs(0f, 0f);

		private readonly int channels;

		/// <summary>
		/// WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => source.WaveFormat;

		/// <summary>
		/// Sample notifier
		/// </summary>
		public event EventHandler<SampleEventArgs> Sample;

		/// <summary>
		/// Initializes a new instance of NotifyingSampleProvider
		/// </summary>
		/// <param name="source">Source Sample Provider</param>
		public NotifyingSampleProvider(ISampleProvider source)
		{
			this.source = source;
			channels = WaveFormat.Channels;
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="sampleCount">Number of samples desired</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int sampleCount)
		{
			int num = source.Read(buffer, offset, sampleCount);
			if (Sample != null)
			{
				for (int i = 0; i < num; i += channels)
				{
					sampleArgs.Left = buffer[offset + i];
					sampleArgs.Right = ((channels > 1) ? buffer[offset + i + 1] : sampleArgs.Left);
					Sample(this, sampleArgs);
				}
			}
			return num;
		}
	}
	/// <summary>
	/// Allows you to:
	/// 1. insert a pre-delay of silence before the source begins
	/// 2. skip over a certain amount of the beginning of the source
	/// 3. only play a set amount from the source
	/// 4. insert silence at the end after the source is complete
	/// </summary>
	public class OffsetSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider sourceProvider;

		private int phase;

		private int phasePos;

		private int delayBySamples;

		private int skipOverSamples;

		private int takeSamples;

		private int leadOutSamples;

		/// <summary>
		/// Number of samples of silence to insert before playing source
		/// </summary>
		public int DelayBySamples
		{
			get
			{
				return delayBySamples;
			}
			set
			{
				if (phase != 0)
				{
					throw new InvalidOperationException("Can't set DelayBySamples after calling Read");
				}
				if (value % WaveFormat.Channels != 0)
				{
					throw new ArgumentException("DelayBySamples must be a multiple of WaveFormat.Channels");
				}
				delayBySamples = value;
			}
		}

		/// <summary>
		/// Amount of silence to insert before playing
		/// </summary>
		public TimeSpan DelayBy
		{
			get
			{
				return SamplesToTimeSpan(delayBySamples);
			}
			set
			{
				delayBySamples = TimeSpanToSamples(value);
			}
		}

		/// <summary>
		/// Number of samples in source to discard
		/// </summary>
		public int SkipOverSamples
		{
			get
			{
				return skipOverSamples;
			}
			set
			{
				if (phase != 0)
				{
					throw new InvalidOperationException("Can't set SkipOverSamples after calling Read");
				}
				if (value % WaveFormat.Channels != 0)
				{
					throw new ArgumentException("SkipOverSamples must be a multiple of WaveFormat.Channels");
				}
				skipOverSamples = value;
			}
		}

		/// <summary>
		/// Amount of audio to skip over from the source before beginning playback
		/// </summary>
		public TimeSpan SkipOver
		{
			get
			{
				return SamplesToTimeSpan(skipOverSamples);
			}
			set
			{
				skipOverSamples = TimeSpanToSamples(value);
			}
		}

		/// <summary>
		/// Number of samples to read from source (if 0, then read it all)
		/// </summary>
		public int TakeSamples
		{
			get
			{
				return takeSamples;
			}
			set
			{
				if (phase != 0)
				{
					throw new InvalidOperationException("Can't set TakeSamples after calling Read");
				}
				if (value % WaveFormat.Channels != 0)
				{
					throw new ArgumentException("TakeSamples must be a multiple of WaveFormat.Channels");
				}
				takeSamples = value;
			}
		}

		/// <summary>
		/// Amount of audio to take from the source (TimeSpan.Zero means play to end)
		/// </summary>
		public TimeSpan Take
		{
			get
			{
				return SamplesToTimeSpan(takeSamples);
			}
			set
			{
				takeSamples = TimeSpanToSamples(value);
			}
		}

		/// <summary>
		/// Number of samples of silence to insert after playing source
		/// </summary>
		public int LeadOutSamples
		{
			get
			{
				return leadOutSamples;
			}
			set
			{
				if (phase != 0)
				{
					throw new InvalidOperationException("Can't set LeadOutSamples after calling Read");
				}
				if (value % WaveFormat.Channels != 0)
				{
					throw new ArgumentException("LeadOutSamples must be a multiple of WaveFormat.Channels");
				}
				leadOutSamples = value;
			}
		}

		/// <summary>
		/// Amount of silence to insert after playing source
		/// </summary>
		public TimeSpan LeadOut
		{
			get
			{
				return SamplesToTimeSpan(leadOutSamples);
			}
			set
			{
				leadOutSamples = TimeSpanToSamples(value);
			}
		}

		/// <summary>
		/// The WaveFormat of this SampleProvider
		/// </summary>
		public WaveFormat WaveFormat => sourceProvider.WaveFormat;

		private int TimeSpanToSamples(TimeSpan time)
		{
			return (int)(time.TotalSeconds * (double)WaveFormat.SampleRate) * WaveFormat.Channels;
		}

		private TimeSpan SamplesToTimeSpan(int samples)
		{
			return TimeSpan.FromSeconds((double)(samples / WaveFormat.Channels) / (double)WaveFormat.SampleRate);
		}

		/// <summary>
		/// Creates a new instance of offsetSampleProvider
		/// </summary>
		/// <param name="sourceProvider">The Source Sample Provider to read from</param>
		public OffsetSampleProvider(ISampleProvider sourceProvider)
		{
			this.sourceProvider = sourceProvider;
		}

		/// <summary>
		/// Reads from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset within sample buffer to read to</param>
		/// <param name="count">Number of samples required</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = 0;
			if (phase == 0)
			{
				phase++;
			}
			if (phase == 1)
			{
				int num2 = Math.Min(count, DelayBySamples - phasePos);
				for (int i = 0; i < num2; i++)
				{
					buffer[offset + i] = 0f;
				}
				phasePos += num2;
				num += num2;
				if (phasePos >= DelayBySamples)
				{
					phase++;
					phasePos = 0;
				}
			}
			if (phase == 2)
			{
				if (SkipOverSamples > 0)
				{
					float[] array = new float[WaveFormat.SampleRate * WaveFormat.Channels];
					int num3;
					for (int j = 0; j < SkipOverSamples; j += num3)
					{
						int count2 = Math.Min(SkipOverSamples - j, array.Length);
						num3 = sourceProvider.Read(array, 0, count2);
						if (num3 == 0)
						{
							break;
						}
					}
				}
				phase++;
				phasePos = 0;
			}
			if (phase == 3)
			{
				int num4 = count - num;
				if (takeSamples != 0)
				{
					num4 = Math.Min(num4, takeSamples - phasePos);
				}
				int num5 = sourceProvider.Read(buffer, offset + num, num4);
				phasePos += num5;
				num += num5;
				if (num5 < num4 || (takeSamples > 0 && phasePos >= takeSamples))
				{
					phase++;
					phasePos = 0;
				}
			}
			if (phase == 4)
			{
				int num6 = Math.Min(count - num, LeadOutSamples - phasePos);
				for (int k = 0; k < num6; k++)
				{
					buffer[offset + num + k] = 0f;
				}
				phasePos += num6;
				num += num6;
				if (phasePos >= LeadOutSamples)
				{
					phase++;
					phasePos = 0;
				}
			}
			return num;
		}
	}
	/// <summary>
	/// Converts a mono sample provider to stereo, with a customisable pan strategy
	/// </summary>
	public class PanningSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider source;

		private float pan;

		private float leftMultiplier;

		private float rightMultiplier;

		private readonly WaveFormat waveFormat;

		private float[] sourceBuffer;

		private IPanStrategy panStrategy;

		/// <summary>
		/// Pan value, must be between -1 (left) and 1 (right)
		/// </summary>
		public float Pan
		{
			get
			{
				return pan;
			}
			set
			{
				if (value < -1f || value > 1f)
				{
					throw new ArgumentOutOfRangeException("value", "Pan must be in the range -1 to 1");
				}
				pan = value;
				UpdateMultipliers();
			}
		}

		/// <summary>
		/// The pan strategy currently in use
		/// </summary>
		public IPanStrategy PanStrategy
		{
			get
			{
				return panStrategy;
			}
			set
			{
				panStrategy = value;
				UpdateMultipliers();
			}
		}

		/// <summary>
		/// The WaveFormat of this sample provider
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Initialises a new instance of the PanningSampleProvider
		/// </summary>
		/// <param name="source">Source sample provider, must be mono</param>
		public PanningSampleProvider(ISampleProvider source)
		{
			if (source.WaveFormat.Channels != 1)
			{
				throw new ArgumentException("Source sample provider must be mono");
			}
			this.source = source;
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(source.WaveFormat.SampleRate, 2);
			panStrategy = new SinPanStrategy();
		}

		private void UpdateMultipliers()
		{
			StereoSamplePair multipliers = panStrategy.GetMultipliers(Pan);
			leftMultiplier = multipliers.Left;
			rightMultiplier = multipliers.Right;
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="count">Number of samples desired</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = count / 2;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			int num2 = source.Read(sourceBuffer, 0, num);
			int num3 = offset;
			for (int i = 0; i < num2; i++)
			{
				buffer[num3++] = leftMultiplier * sourceBuffer[i];
				buffer[num3++] = rightMultiplier * sourceBuffer[i];
			}
			return num2 * 2;
		}
	}
	/// <summary>
	/// Pair of floating point values, representing samples or multipliers
	/// </summary>
	public struct StereoSamplePair
	{
		/// <summary>
		/// Left value
		/// </summary>
		public float Left { get; set; }

		/// <summary>
		/// Right value
		/// </summary>
		public float Right { get; set; }
	}
	/// <summary>
	/// Required Interface for a Panning Strategy
	/// </summary>
	public interface IPanStrategy
	{
		/// <summary>
		/// Gets the left and right multipliers for a given pan value
		/// </summary>
		/// <param name="pan">Pan value from -1 to 1</param>
		/// <returns>Left and right multipliers in a stereo sample pair</returns>
		StereoSamplePair GetMultipliers(float pan);
	}
	/// <summary>
	/// Simplistic "balance" control - treating the mono input as if it was stereo
	/// In the centre, both channels full volume. Opposite channel decays linearly 
	/// as balance is turned to to one side
	/// </summary>
	public class StereoBalanceStrategy : IPanStrategy
	{
		/// <summary>
		/// Gets the left and right channel multipliers for this pan value
		/// </summary>
		/// <param name="pan">Pan value, between -1 and 1</param>
		/// <returns>Left and right multipliers</returns>
		public StereoSamplePair GetMultipliers(float pan)
		{
			float left = ((pan <= 0f) ? 1f : ((1f - pan) / 2f));
			float right = ((pan >= 0f) ? 1f : ((pan + 1f) / 2f));
			return new StereoSamplePair
			{
				Left = left,
				Right = right
			};
		}
	}
	/// <summary>
	/// Square Root Pan, thanks to Yuval Naveh
	/// </summary>
	public class SquareRootPanStrategy : IPanStrategy
	{
		/// <summary>
		/// Gets the left and right channel multipliers for this pan value
		/// </summary>
		/// <param name="pan">Pan value, between -1 and 1</param>
		/// <returns>Left and right multipliers</returns>
		public StereoSamplePair GetMultipliers(float pan)
		{
			float num = (0f - pan + 1f) / 2f;
			float left = (float)Math.Sqrt(num);
			float right = (float)Math.Sqrt(1f - num);
			return new StereoSamplePair
			{
				Left = left,
				Right = right
			};
		}
	}
	/// <summary>
	/// Sinus Pan, thanks to Yuval Naveh
	/// </summary>
	public class SinPanStrategy : IPanStrategy
	{
		private const float HalfPi = MathF.PI / 2f;

		/// <summary>
		/// Gets the left and right channel multipliers for this pan value
		/// </summary>
		/// <param name="pan">Pan value, between -1 and 1</param>
		/// <returns>Left and right multipliers</returns>
		public StereoSamplePair GetMultipliers(float pan)
		{
			float num = (0f - pan + 1f) / 2f;
			float left = (float)Math.Sin(num * (MathF.PI / 2f));
			float right = (float)Math.Cos(num * (MathF.PI / 2f));
			return new StereoSamplePair
			{
				Left = left,
				Right = right
			};
		}
	}
	/// <summary>
	/// Linear Pan
	/// </summary>
	public class LinearPanStrategy : IPanStrategy
	{
		/// <summary>
		/// Gets the left and right channel multipliers for this pan value
		/// </summary>
		/// <param name="pan">Pan value, between -1 and 1</param>
		/// <returns>Left and right multipliers</returns>
		public StereoSamplePair GetMultipliers(float pan)
		{
			float num = (0f - pan + 1f) / 2f;
			float left = num;
			float right = 1f - num;
			return new StereoSamplePair
			{
				Left = left,
				Right = right
			};
		}
	}
	/// <summary>
	/// Converts an IWaveProvider containing 16 bit PCM to an
	/// ISampleProvider
	/// </summary>
	public class Pcm16BitToSampleProvider : SampleProviderConverterBase
	{
		/// <summary>
		/// Initialises a new instance of Pcm16BitToSampleProvider
		/// </summary>
		/// <param name="source">Source wave provider</param>
		public Pcm16BitToSampleProvider(IWaveProvider source)
			: base(source)
		{
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="count">Samples required</param>
		/// <returns>Number of samples read</returns>
		public override int Read(float[] buffer, int offset, int count)
		{
			int num = count * 2;
			EnsureSourceBuffer(num);
			int num2 = source.Read(sourceBuffer, 0, num);
			int num3 = offset;
			for (int i = 0; i < num2; i += 2)
			{
				buffer[num3++] = (float)BitConverter.ToInt16(sourceBuffer, i) / 32768f;
			}
			return num2 / 2;
		}
	}
	/// <summary>
	/// Converts an IWaveProvider containing 24 bit PCM to an
	/// ISampleProvider
	/// </summary>
	public class Pcm24BitToSampleProvider : SampleProviderConverterBase
	{
		/// <summary>
		/// Initialises a new instance of Pcm24BitToSampleProvider
		/// </summary>
		/// <param name="source">Source Wave Provider</param>
		public Pcm24BitToSampleProvider(IWaveProvider source)
			: base(source)
		{
		}

		/// <summary>
		/// Reads floating point samples from this sample provider
		/// </summary>
		/// <param name="buffer">sample buffer</param>
		/// <param name="offset">offset within sample buffer to write to</param>
		/// <param name="count">number of samples required</param>
		/// <returns>number of samples provided</returns>
		public override int Read(float[] buffer, int offset, int count)
		{
			int num = count * 3;
			EnsureSourceBuffer(num);
			int num2 = source.Read(sourceBuffer, 0, num);
			int num3 = offset;
			for (int i = 0; i < num2; i += 3)
			{
				buffer[num3++] = (float)(((sbyte)sourceBuffer[i + 2] << 16) | (sourceBuffer[i + 1] << 8) | sourceBuffer[i]) / 8388608f;
			}
			return num2 / 3;
		}
	}
	/// <summary>
	/// Converts an IWaveProvider containing 32 bit PCM to an
	/// ISampleProvider
	/// </summary>
	public class Pcm32BitToSampleProvider : SampleProviderConverterBase
	{
		/// <summary>
		/// Initialises a new instance of Pcm32BitToSampleProvider
		/// </summary>
		/// <param name="source">Source Wave Provider</param>
		public Pcm32BitToSampleProvider(IWaveProvider source)
			: base(source)
		{
		}

		/// <summary>
		/// Reads floating point samples from this sample provider
		/// </summary>
		/// <param name="buffer">sample buffer</param>
		/// <param name="offset">offset within sample buffer to write to</param>
		/// <param name="count">number of samples required</param>
		/// <returns>number of samples provided</returns>
		public override int Read(float[] buffer, int offset, int count)
		{
			int num = count * 4;
			EnsureSourceBuffer(num);
			int num2 = source.Read(sourceBuffer, 0, num);
			int num3 = offset;
			for (int i = 0; i < num2; i += 4)
			{
				buffer[num3++] = (float)(((sbyte)sourceBuffer[i + 3] << 24) | (sourceBuffer[i + 2] << 16) | (sourceBuffer[i + 1] << 8) | sourceBuffer[i]) / 2.1474836E+09f;
			}
			return num2 / 4;
		}
	}
	/// <summary>
	/// Converts an IWaveProvider containing 8 bit PCM to an
	/// ISampleProvider
	/// </summary>
	public class Pcm8BitToSampleProvider : SampleProviderConverterBase
	{
		/// <summary>
		/// Initialises a new instance of Pcm8BitToSampleProvider
		/// </summary>
		/// <param name="source">Source wave provider</param>
		public Pcm8BitToSampleProvider(IWaveProvider source)
			: base(source)
		{
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="count">Number of samples to read</param>
		/// <returns>Number of samples read</returns>
		public override int Read(float[] buffer, int offset, int count)
		{
			EnsureSourceBuffer(count);
			int num = source.Read(sourceBuffer, 0, count);
			int num2 = offset;
			for (int i = 0; i < num; i++)
			{
				buffer[num2++] = (float)(int)sourceBuffer[i] / 128f - 1f;
			}
			return num;
		}
	}
	/// <summary>
	/// Utility class that takes an IWaveProvider input at any bit depth
	/// and exposes it as an ISampleProvider. Can turn mono inputs into stereo,
	/// and allows adjusting of volume
	/// (The eventual successor to WaveChannel32)
	/// This class also serves as an example of how you can link together several simple 
	/// Sample Providers to form a more useful class.
	/// </summary>
	public class SampleChannel : ISampleProvider
	{
		private readonly VolumeSampleProvider volumeProvider;

		private readonly MeteringSampleProvider preVolumeMeter;

		private readonly WaveFormat waveFormat;

		/// <summary>
		/// The WaveFormat of this Sample Provider
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Allows adjusting the volume, 1.0f = full volume
		/// </summary>
		public float Volume
		{
			get
			{
				return volumeProvider.Volume;
			}
			set
			{
				volumeProvider.Volume = value;
			}
		}

		/// <summary>
		/// Raised periodically to inform the user of the max volume
		/// (before the volume meter)
		/// </summary>
		public event EventHandler<StreamVolumeEventArgs> PreVolumeMeter
		{
			add
			{
				preVolumeMeter.StreamVolume += value;
			}
			remove
			{
				preVolumeMeter.StreamVolume -= value;
			}
		}

		/// <summary>
		/// Initialises a new instance of SampleChannel
		/// </summary>
		/// <param name="waveProvider">Source wave provider, must be PCM or IEEE</param>
		public SampleChannel(IWaveProvider waveProvider)
			: this(waveProvider, forceStereo: false)
		{
		}

		/// <summary>
		/// Initialises a new instance of SampleChannel
		/// </summary>
		/// <param name="waveProvider">Source wave provider, must be PCM or IEEE</param>
		/// <param name="forceStereo">force mono inputs to become stereo</param>
		public SampleChannel(IWaveProvider waveProvider, bool forceStereo)
		{
			ISampleProvider sampleProvider = SampleProviderConverters.ConvertWaveProviderIntoSampleProvider(waveProvider);
			if ((sampleProvider.WaveFormat.Channels == 1) & forceStereo)
			{
				sampleProvider = new MonoToStereoSampleProvider(sampleProvider);
			}
			waveFormat = sampleProvider.WaveFormat;
			preVolumeMeter = new MeteringSampleProvider(sampleProvider);
			volumeProvider = new VolumeSampleProvider(preVolumeMeter);
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="sampleCount">Number of samples desired</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int sampleCount)
		{
			return volumeProvider.Read(buffer, offset, sampleCount);
		}
	}
	/// <summary>
	/// Helper base class for classes converting to ISampleProvider
	/// </summary>
	public abstract class SampleProviderConverterBase : ISampleProvider
	{
		/// <summary>
		/// Source Wave Provider
		/// </summary>
		protected IWaveProvider source;

		private readonly WaveFormat waveFormat;

		/// <summary>
		/// Source buffer (to avoid constantly creating small buffers during playback)
		/// </summary>
		protected byte[] sourceBuffer;

		/// <summary>
		/// Wave format of this wave provider
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Initialises a new instance of SampleProviderConverterBase
		/// </summary>
		/// <param name="source">Source Wave provider</param>
		public SampleProviderConverterBase(IWaveProvider source)
		{
			this.source = source;
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(source.WaveFormat.SampleRate, source.WaveFormat.Channels);
		}

		/// <summary>
		/// Reads samples from the source wave provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="count">Number of samples required</param>
		/// <returns>Number of samples read</returns>
		public abstract int Read(float[] buffer, int offset, int count);

		/// <summary>
		/// Ensure the source buffer exists and is big enough
		/// </summary>
		/// <param name="sourceBytesRequired">Bytes required</param>
		protected void EnsureSourceBuffer(int sourceBytesRequired)
		{
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, sourceBytesRequired);
		}
	}
	/// <summary>
	/// Utility class for converting to SampleProvider
	/// </summary>
	internal static class SampleProviderConverters
	{
		/// <summary>
		/// Helper function to go from IWaveProvider to a SampleProvider
		/// Must already be PCM or IEEE float
		/// </summary>
		/// <param name="waveProvider">The WaveProvider to convert</param>
		/// <returns>A sample provider</returns>
		public static ISampleProvider ConvertWaveProviderIntoSampleProvider(IWaveProvider waveProvider)
		{
			if (waveProvider.WaveFormat.Encoding == WaveFormatEncoding.Pcm)
			{
				if (waveProvider.WaveFormat.BitsPerSample == 8)
				{
					return new Pcm8BitToSampleProvider(waveProvider);
				}
				if (waveProvider.WaveFormat.BitsPerSample == 16)
				{
					return new Pcm16BitToSampleProvider(waveProvider);
				}
				if (waveProvider.WaveFormat.BitsPerSample == 24)
				{
					return new Pcm24BitToSampleProvider(waveProvider);
				}
				if (waveProvider.WaveFormat.BitsPerSample == 32)
				{
					return new Pcm32BitToSampleProvider(waveProvider);
				}
				throw new InvalidOperationException("Unsupported bit depth");
			}
			if (waveProvider.WaveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
			{
				if (waveProvider.WaveFormat.BitsPerSample == 64)
				{
					return new WaveToSampleProvider64(waveProvider);
				}
				return new WaveToSampleProvider(waveProvider);
			}
			throw new ArgumentException("Unsupported source encoding");
		}
	}
	/// <summary>
	/// Helper class for when you need to convert back to an IWaveProvider from
	/// an ISampleProvider. Keeps it as IEEE float
	/// </summary>
	public class SampleToWaveProvider : IWaveProvider
	{
		private readonly ISampleProvider source;

		/// <summary>
		/// The waveformat of this WaveProvider (same as the source)
		/// </summary>
		public WaveFormat WaveFormat => source.WaveFormat;

		/// <summary>
		/// Initializes a new instance of the WaveProviderFloatToWaveProvider class
		/// </summary>
		/// <param name="source">Source wave provider</param>
		public SampleToWaveProvider(ISampleProvider source)
		{
			if (source.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Must be already floating point");
			}
			this.source = source;
		}

		/// <summary>
		/// Reads from this provider
		/// </summary>
		public int Read(byte[] buffer, int offset, int count)
		{
			int count2 = count / 4;
			WaveBuffer waveBuffer = new WaveBuffer(buffer);
			return source.Read(waveBuffer.FloatBuffer, offset / 4, count2) * 4;
		}
	}
	/// <summary>
	/// Converts a sample provider to 16 bit PCM, optionally clipping and adjusting volume along the way
	/// </summary>
	public class SampleToWaveProvider16 : IWaveProvider
	{
		private readonly ISampleProvider sourceProvider;

		private readonly WaveFormat waveFormat;

		private volatile float volume;

		private float[] sourceBuffer;

		/// <summary>
		/// <see cref="P:NAudio.Wave.IWaveProvider.WaveFormat" />
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Volume of this channel. 1.0 = full scale
		/// </summary>
		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		/// <summary>
		/// Converts from an ISampleProvider (IEEE float) to a 16 bit PCM IWaveProvider.
		/// Number of channels and sample rate remain unchanged.
		/// </summary>
		/// <param name="sourceProvider">The input source provider</param>
		public SampleToWaveProvider16(ISampleProvider sourceProvider)
		{
			if (sourceProvider.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Input source provider must be IEEE float", "sourceProvider");
			}
			if (sourceProvider.WaveFormat.BitsPerSample != 32)
			{
				throw new ArgumentException("Input source provider must be 32 bit", "sourceProvider");
			}
			waveFormat = new WaveFormat(sourceProvider.WaveFormat.SampleRate, 16, sourceProvider.WaveFormat.Channels);
			this.sourceProvider = sourceProvider;
			volume = 1f;
		}

		/// <summary>
		/// Reads bytes from this wave stream
		/// </summary>
		/// <param name="destBuffer">The destination buffer</param>
		/// <param name="offset">Offset into the destination buffer</param>
		/// <param name="numBytes">Number of bytes read</param>
		/// <returns>Number of bytes read.</returns>
		public int Read(byte[] destBuffer, int offset, int numBytes)
		{
			int num = numBytes / 2;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			int num2 = sourceProvider.Read(sourceBuffer, 0, num);
			WaveBuffer waveBuffer = new WaveBuffer(destBuffer);
			int num3 = offset / 2;
			for (int i = 0; i < num2; i++)
			{
				float num4 = sourceBuffer[i] * volume;
				if (num4 > 1f)
				{
					num4 = 1f;
				}
				if (num4 < -1f)
				{
					num4 = -1f;
				}
				waveBuffer.ShortBuffer[num3++] = (short)(num4 * 32767f);
			}
			return num2 * 2;
		}
	}
	/// <summary>
	/// Converts a sample provider to 24 bit PCM, optionally clipping and adjusting volume along the way
	/// </summary>
	public class SampleToWaveProvider24 : IWaveProvider
	{
		private readonly ISampleProvider sourceProvider;

		private readonly WaveFormat waveFormat;

		private volatile float volume;

		private float[] sourceBuffer;

		/// <summary>
		/// The Format of this IWaveProvider
		/// <see cref="P:NAudio.Wave.IWaveProvider.WaveFormat" />
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Volume of this channel. 1.0 = full scale, 0.0 to mute
		/// </summary>
		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		/// <summary>
		/// Converts from an ISampleProvider (IEEE float) to a 16 bit PCM IWaveProvider.
		/// Number of channels and sample rate remain unchanged.
		/// </summary>
		/// <param name="sourceProvider">The input source provider</param>
		public SampleToWaveProvider24(ISampleProvider sourceProvider)
		{
			if (sourceProvider.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Input source provider must be IEEE float", "sourceProvider");
			}
			if (sourceProvider.WaveFormat.BitsPerSample != 32)
			{
				throw new ArgumentException("Input source provider must be 32 bit", "sourceProvider");
			}
			waveFormat = new WaveFormat(sourceProvider.WaveFormat.SampleRate, 24, sourceProvider.WaveFormat.Channels);
			this.sourceProvider = sourceProvider;
			volume = 1f;
		}

		/// <summary>
		/// Reads bytes from this wave stream, clipping if necessary
		/// </summary>
		/// <param name="destBuffer">The destination buffer</param>
		/// <param name="offset">Offset into the destination buffer</param>
		/// <param name="numBytes">Number of bytes read</param>
		/// <returns>Number of bytes read.</returns>
		public int Read(byte[] destBuffer, int offset, int numBytes)
		{
			int num = numBytes / 3;
			sourceBuffer = BufferHelpers.Ensure(sourceBuffer, num);
			int num2 = sourceProvider.Read(sourceBuffer, 0, num);
			int num3 = offset;
			for (int i = 0; i < num2; i++)
			{
				float num4 = sourceBuffer[i] * volume;
				if (num4 > 1f)
				{
					num4 = 1f;
				}
				if (num4 < -1f)
				{
					num4 = -1f;
				}
				int num5 = (int)((double)num4 * 8388607.0);
				destBuffer[num3++] = (byte)num5;
				destBuffer[num3++] = (byte)(num5 >> 8);
				destBuffer[num3++] = (byte)(num5 >> 16);
			}
			return num2 * 3;
		}
	}
	/// <summary>
	/// Signal Generator
	/// Sin, Square, Triangle, SawTooth, White Noise, Pink Noise, Sweep.
	/// </summary>
	/// <remarks>
	/// Posibility to change ISampleProvider
	/// Example :
	/// ---------
	/// WaveOut _waveOutGene = new WaveOut();
	/// WaveGenerator wg = new SignalGenerator();
	/// wg.Type = ...
	/// wg.Frequency = ...
	/// wg ...
	/// _waveOutGene.Init(wg);
	/// _waveOutGene.Play();
	/// </remarks>
	public class SignalGenerator : ISampleProvider
	{
		private readonly WaveFormat waveFormat;

		private readonly Random random = new Random();

		private readonly double[] pinkNoiseBuffer = new double[7];

		private const double TwoPi = Math.PI * 2.0;

		private int nSample;

		private double phi;

		/// <summary>
		/// The waveformat of this WaveProvider (same as the source)
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Frequency for the Generator. (20.0 - 20000.0 Hz)
		/// Sin, Square, Triangle, SawTooth, Sweep (Start Frequency).
		/// </summary>
		public double Frequency { get; set; }

		/// <summary>
		/// Return Log of Frequency Start (Read only)
		/// </summary>
		public double FrequencyLog => Math.Log(Frequency);

		/// <summary>
		/// End Frequency for the Sweep Generator. (Start Frequency in Frequency)
		/// </summary>
		public double FrequencyEnd { get; set; }

		/// <summary>
		/// Return Log of Frequency End (Read only)
		/// </summary>
		public double FrequencyEndLog => Math.Log(FrequencyEnd);

		/// <summary>
		/// Gain for the Generator. (0.0 to 1.0)
		/// </summary>
		public double Gain { get; set; }

		/// <summary>
		/// Channel PhaseReverse
		/// </summary>
		public bool[] PhaseReverse { get; }

		/// <summary>
		/// Type of Generator.
		/// </summary>
		public SignalGeneratorType Type { get; set; }

		/// <summary>
		/// Length Seconds for the Sweep Generator.
		/// </summary>
		public double SweepLengthSecs { get; set; }

		/// <summary>
		/// Initializes a new instance for the Generator (Default :: 44.1Khz, 2 channels, Sinus, Frequency = 440, Gain = 1)
		/// </summary>
		public SignalGenerator()
			: this(44100, 2)
		{
		}

		/// <summary>
		/// Initializes a new instance for the Generator (UserDef SampleRate &amp; Channels)
		/// </summary>
		/// <param name="sampleRate">Desired sample rate</param>
		/// <param name="channel">Number of channels</param>
		public SignalGenerator(int sampleRate, int channel)
		{
			phi = 0.0;
			waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channel);
			Type = SignalGeneratorType.Sin;
			Frequency = 440.0;
			Gain = 1.0;
			PhaseReverse = new bool[channel];
			SweepLengthSecs = 2.0;
		}

		/// <summary>
		/// Reads from this provider.
		/// </summary>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = offset;
			for (int i = 0; i < count / waveFormat.Channels; i++)
			{
				double num2;
				switch (Type)
				{
				case SignalGeneratorType.Sin:
				{
					double num4 = Math.PI * 2.0 * Frequency / (double)waveFormat.SampleRate;
					num2 = Gain * Math.Sin((double)nSample * num4);
					nSample++;
					break;
				}
				case SignalGeneratorType.Square:
				{
					double num4 = 2.0 * Frequency / (double)waveFormat.SampleRate;
					double num7 = (double)nSample * num4 % 2.0 - 1.0;
					num2 = ((num7 >= 0.0) ? Gain : (0.0 - Gain));
					nSample++;
					break;
				}
				case SignalGeneratorType.Triangle:
				{
					double num4 = 2.0 * Frequency / (double)waveFormat.SampleRate;
					double num7 = (double)nSample * num4 % 2.0;
					num2 = 2.0 * num7;
					if (num2 > 1.0)
					{
						num2 = 2.0 - num2;
					}
					if (num2 < -1.0)
					{
						num2 = -2.0 - num2;
					}
					num2 *= Gain;
					nSample++;
					break;
				}
				case SignalGeneratorType.SawTooth:
				{
					double num4 = 2.0 * Frequency / (double)waveFormat.SampleRate;
					double num7 = (double)nSample * num4 % 2.0 - 1.0;
					num2 = Gain * num7;
					nSample++;
					break;
				}
				case SignalGeneratorType.White:
					num2 = Gain * NextRandomTwo();
					break;
				case SignalGeneratorType.Pink:
				{
					double num5 = NextRandomTwo();
					pinkNoiseBuffer[0] = 0.99886 * pinkNoiseBuffer[0] + num5 * 0.0555179;
					pinkNoiseBuffer[1] = 0.99332 * pinkNoiseBuffer[1] + num5 * 0.0750759;
					pinkNoiseBuffer[2] = 0.969 * pinkNoiseBuffer[2] + num5 * 0.153852;
					pinkNoiseBuffer[3] = 0.8665 * pinkNoiseBuffer[3] + num5 * 0.3104856;
					pinkNoiseBuffer[4] = 0.55 * pinkNoiseBuffer[4] + num5 * 0.5329522;
					pinkNoiseBuffer[5] = -0.7616 * pinkNoiseBuffer[5] - num5 * 0.016898;
					double num6 = pinkNoiseBuffer[0] + pinkNoiseBuffer[1] + pinkNoiseBuffer[2] + pinkNoiseBuffer[3] + pinkNoiseBuffer[4] + pinkNoiseBuffer[5] + pinkNoiseBuffer[6] + num5 * 0.5362;
					pinkNoiseBuffer[6] = num5 * 0.115926;
					num2 = Gain * (num6 / 5.0);
					break;
				}
				case SignalGeneratorType.Sweep:
				{
					double num3 = Math.Exp(FrequencyLog + (double)nSample * (FrequencyEndLog - FrequencyLog) / (SweepLengthSecs * (double)waveFormat.SampleRate));
					double num4 = Math.PI * 2.0 * num3 / (double)waveFormat.SampleRate;
					phi += num4;
					num2 = Gain * Math.Sin(phi);
					nSample++;
					if ((double)nSample > SweepLengthSecs * (double)waveFormat.SampleRate)
					{
						nSample = 0;
						phi = 0.0;
					}
					break;
				}
				default:
					num2 = 0.0;
					break;
				}
				for (int j = 0; j < waveFormat.Channels; j++)
				{
					if (PhaseReverse[j])
					{
						buffer[num++] = (float)(0.0 - num2);
					}
					else
					{
						buffer[num++] = (float)num2;
					}
				}
			}
			return count;
		}

		/// <summary>
		/// Private :: Random for WhiteNoise &amp; Pink Noise (Value form -1 to 1)
		/// </summary>
		/// <returns>Random value from -1 to +1</returns>
		private double NextRandomTwo()
		{
			return 2.0 * random.NextDouble() - 1.0;
		}
	}
	/// <summary>
	/// Signal Generator type
	/// </summary>
	public enum SignalGeneratorType
	{
		/// <summary>
		/// Pink noise
		/// </summary>
		Pink,
		/// <summary>
		/// White noise
		/// </summary>
		White,
		/// <summary>
		/// Sweep
		/// </summary>
		Sweep,
		/// <summary>
		/// Sine wave
		/// </summary>
		Sin,
		/// <summary>
		/// Square wave
		/// </summary>
		Square,
		/// <summary>
		/// Triangle Wave
		/// </summary>
		Triangle,
		/// <summary>
		/// Sawtooth wave
		/// </summary>
		SawTooth
	}
	/// <summary>
	/// Author: Freefall
	/// Date: 05.08.16
	/// Based on: the port of Stephan M. Bernsee´s pitch shifting class
	/// Port site: https://sites.google.com/site/mikescoderama/pitch-shifting
	/// Test application and github site: https://github.com/Freefall63/NAudio-Pitchshifter
	///
	/// NOTE: I strongly advice to add a Limiter for post-processing.
	/// For my needs the FastAttackCompressor1175 provides acceptable results:
	/// https://github.com/Jiyuu/SkypeFX/blob/master/JSNet/FastAttackCompressor1175.cs
	///
	/// UPDATE: Added a simple Limiter based on the pydirac implementation.
	/// https://github.com/echonest/remix/blob/master/external/pydirac225/source/Dirac_LE.cpp
	///
	///             </summary>
	public class SmbPitchShiftingSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider sourceStream;

		private readonly WaveFormat waveFormat;

		private float pitch = 1f;

		private readonly int fftSize;

		private readonly long osamp;

		private readonly SmbPitchShifter shifterLeft = new SmbPitchShifter();

		private readonly SmbPitchShifter shifterRight = new SmbPitchShifter();

		private const float LIM_THRESH = 0.95f;

		private const float LIM_RANGE = 0.050000012f;

		private const float M_PI_2 = MathF.PI / 2f;

		/// <summary>
		/// WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => waveFormat;

		/// <summary>
		/// Pitch Factor (0.5f = octave down, 1.0f = normal, 2.0f = octave up)
		/// </summary>
		public float PitchFactor
		{
			get
			{
				return pitch;
			}
			set
			{
				pitch = value;
			}
		}

		/// <summary>
		/// Creates a new SMB Pitch Shifting Sample Provider with default settings
		/// </summary>
		/// <param name="sourceProvider">Source provider</param>
		public SmbPitchShiftingSampleProvider(ISampleProvider sourceProvider)
			: this(sourceProvider, 4096, 4L, 1f)
		{
		}

		/// <summary>
		/// Creates a new SMB Pitch Shifting Sample Provider with custom settings
		/// </summary>
		/// <param name="sourceProvider">Source provider</param>
		/// <param name="fftSize">FFT Size (any power of two &lt;= 4096: 4096, 2048, 1024, 512, ...)</param>
		/// <param name="osamp">Oversampling (number of overlapping windows)</param>
		/// <param name="initialPitch">Initial pitch (0.5f = octave down, 1.0f = normal, 2.0f = octave up)</param>
		public SmbPitchShiftingSampleProvider(ISampleProvider sourceProvider, int fftSize, long osamp, float initialPitch)
		{
			sourceStream = sourceProvider;
			waveFormat = sourceProvider.WaveFormat;
			this.fftSize = fftSize;
			this.osamp = osamp;
			PitchFactor = initialPitch;
		}

		/// <summary>
		/// Read from this sample provider
		/// </summary>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = sourceStream.Read(buffer, offset, count);
			if (pitch == 1f)
			{
				return num;
			}
			if (waveFormat.Channels == 1)
			{
				float[] array = new float[num];
				int num2 = 0;
				for (int i = offset; i <= num + offset - 1; i++)
				{
					array[num2] = buffer[i];
					num2++;
				}
				shifterLeft.PitchShift(pitch, num, fftSize, osamp, waveFormat.SampleRate, array);
				num2 = 0;
				for (int j = offset; j <= num + offset - 1; j++)
				{
					buffer[j] = Limiter(array[num2]);
					num2++;
				}
				return num;
			}
			if (waveFormat.Channels == 2)
			{
				float[] array2 = new float[num >> 1];
				float[] array3 = new float[num >> 1];
				int num3 = 0;
				for (int k = offset; k <= num + offset - 1; k += 2)
				{
					array2[num3] = buffer[k];
					array3[num3] = buffer[k + 1];
					num3++;
				}
				shifterLeft.PitchShift(pitch, num >> 1, fftSize, osamp, waveFormat.SampleRate, array2);
				shifterRight.PitchShift(pitch, num >> 1, fftSize, osamp, waveFormat.SampleRate, array3);
				num3 = 0;
				for (int l = offset; l <= num + offset - 1; l += 2)
				{
					buffer[l] = Limiter(array2[num3]);
					buffer[l + 1] = Limiter(array3[num3]);
					num3++;
				}
				return num;
			}
			throw new Exception("Shifting of more than 2 channels is currently not supported.");
		}

		private float Limiter(float sample)
		{
			if (0.95f < sample)
			{
				float num = (sample - 0.95f) / 0.050000012f;
				return (float)(Math.Atan(num) / 1.5707963705062866 * 0.050000011920928955 + 0.949999988079071);
			}
			if (sample < -0.95f)
			{
				float num = (0f - (sample + 0.95f)) / 0.050000012f;
				return 0f - (float)(Math.Atan(num) / 1.5707963705062866 * 0.050000011920928955 + 0.949999988079071);
			}
			return sample;
		}
	}
	/// <summary>
	/// Takes a stereo input and turns it to mono
	/// </summary>
	public class StereoToMonoSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider sourceProvider;

		private float[] sourceBuffer;

		/// <summary>
		/// 1.0 to mix the mono source entirely to the left channel
		/// </summary>
		public float LeftVolume { get; set; }

		/// <summary>
		/// 1.0 to mix the mono source entirely to the right channel
		/// </summary>
		public float RightVolume { get; set; }

		/// <summary>
		/// Output Wave Format
		/// </summary>
		public WaveFormat WaveFormat { get; }

		/// <summary>
		/// Creates a new mono ISampleProvider based on a stereo input
		/// </summary>
		/// <param name="sourceProvider">Stereo 16 bit PCM input</param>
		public StereoToMonoSampleProvider(ISampleProvider sourceProvider)
		{
			LeftVolume = 0.5f;
			RightVolume = 0.5f;
			if (sourceProvider.WaveFormat.Channels != 2)
			{
				throw new ArgumentException("Source must be stereo");
			}
			this.sourceProvider = sourceProvider;
			WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sourceProvider.WaveFormat.SampleRate, 1);
		}

		/// <summary>
		/// Reads bytes from this SampleProvider
		/// </summary>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = count * 2;
			if (sourceBuffer == null || sourceBuffer.Length < num)
			{
				sourceBuffer = new float[num];
			}
			int num2 = sourceProvider.Read(sourceBuffer, 0, num);
			int num3 = offset;
			for (int i = 0; i < num2; i += 2)
			{
				float num4 = sourceBuffer[i];
				float num5 = sourceBuffer[i + 1];
				float num6 = num4 * LeftVolume + num5 * RightVolume;
				buffer[num3++] = num6;
			}
			return num2 / 2;
		}
	}
	/// <summary>
	/// Very simple sample provider supporting adjustable gain
	/// </summary>
	public class VolumeSampleProvider : ISampleProvider
	{
		private readonly ISampleProvider source;

		/// <summary>
		/// WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => source.WaveFormat;

		/// <summary>
		/// Allows adjusting the volume, 1.0f = full volume
		/// </summary>
		public float Volume { get; set; }

		/// <summary>
		/// Initializes a new instance of VolumeSampleProvider
		/// </summary>
		/// <param name="source">Source Sample Provider</param>
		public VolumeSampleProvider(ISampleProvider source)
		{
			this.source = source;
			Volume = 1f;
		}

		/// <summary>
		/// Reads samples from this sample provider
		/// </summary>
		/// <param name="buffer">Sample buffer</param>
		/// <param name="offset">Offset into sample buffer</param>
		/// <param name="sampleCount">Number of samples desired</param>
		/// <returns>Number of samples read</returns>
		public int Read(float[] buffer, int offset, int sampleCount)
		{
			int result = source.Read(buffer, offset, sampleCount);
			if (Volume != 1f)
			{
				for (int i = 0; i < sampleCount; i++)
				{
					buffer[offset + i] *= Volume;
				}
			}
			return result;
		}
	}
	/// <summary>
	/// Helper class turning an already 32 bit floating point IWaveProvider
	/// into an ISampleProvider - hopefully not needed for most applications
	/// </summary>
	public class WaveToSampleProvider : SampleProviderConverterBase
	{
		/// <summary>
		/// Initializes a new instance of the WaveToSampleProvider class
		/// </summary>
		/// <param name="source">Source wave provider, must be IEEE float</param>
		public WaveToSampleProvider(IWaveProvider source)
			: base(source)
		{
			if (source.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Must be already floating point");
			}
		}

		/// <summary>
		/// Reads from this provider
		/// </summary>
		public unsafe override int Read(float[] buffer, int offset, int count)
		{
			int num = count * 4;
			EnsureSourceBuffer(num);
			int num2 = source.Read(sourceBuffer, 0, num);
			int result = num2 / 4;
			int num3 = offset;
			fixed (byte* ptr = &sourceBuffer[0])
			{
				float* ptr2 = (float*)ptr;
				int num4 = 0;
				int num5 = 0;
				while (num4 < num2)
				{
					buffer[num3++] = ptr2[num5];
					num4 += 4;
					num5++;
				}
			}
			return result;
		}
	}
	/// <summary>
	/// Helper class turning an already 64 bit floating point IWaveProvider
	/// into an ISampleProvider - hopefully not needed for most applications
	/// </summary>
	public class WaveToSampleProvider64 : SampleProviderConverterBase
	{
		/// <summary>
		/// Initializes a new instance of the WaveToSampleProvider class
		/// </summary>
		/// <param name="source">Source wave provider, must be IEEE float</param>
		public WaveToSampleProvider64(IWaveProvider source)
			: base(source)
		{
			if (source.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
			{
				throw new ArgumentException("Must be already floating point");
			}
		}

		/// <summary>
		/// Reads from this provider
		/// </summary>
		public override int Read(float[] buffer, int offset, int count)
		{
			int num = count * 8;
			EnsureSourceBuffer(num);
			int num2 = source.Read(sourceBuffer, 0, num);
			int result = num2 / 8;
			int num3 = offset;
			for (int i = 0; i < num2; i += 8)
			{
				long value = BitConverter.ToInt64(sourceBuffer, i);
				buffer[num3++] = (float)BitConverter.Int64BitsToDouble(value);
			}
			return result;
		}
	}
	/// <summary>
	/// Fully managed resampling sample provider, based on the WDL Resampler
	/// </summary>
	public class WdlResamplingSampleProvider : ISampleProvider
	{
		private readonly WdlResampler resampler;

		private readonly WaveFormat outFormat;

		private readonly ISampleProvider source;

		private readonly int channels;

		/// <summary>
		/// Output WaveFormat
		/// </summary>
		public WaveFormat WaveFormat => outFormat;

		/// <summary>
		/// Constructs a new resampler
		/// </summary>
		/// <param name="source">Source to resample</param>
		/// <param name="newSampleRate">Desired output sample rate</param>
		public WdlResamplingSampleProvider(ISampleProvider source, int newSampleRate)
		{
			channels = source.WaveFormat.Channels;
			outFormat = WaveFormat.CreateIeeeFloatWaveFormat(newSampleRate, channels);
			this.source = source;
			resampler = new WdlResampler();
			resampler.SetMode(interp: true, 2, sinc: false);
			resampler.SetFilterParms();
			resampler.SetFeedMode(wantInputDriven: false);
			resampler.SetRates(source.WaveFormat.SampleRate, newSampleRate);
		}

		/// <summary>
		/// Reads from this sample provider
		/// </summary>
		public int Read(float[] buffer, int offset, int count)
		{
			int num = count / channels;
			int num2 = resampler.ResamplePrepare(num, outFormat.Channels, out var inbuffer, out var inbufferOffset);
			int nsamples_in = source.Read(inbuffer, inbufferOffset, num2 * channels) / channels;
			return resampler.ResampleOut(buffer, offset, nsamples_in, num, channels) * channels;
		}
	}
}
namespace NAudio.Dsp
{
	/// <summary>
	/// BiQuad filter
	/// </summary>
	public class BiQuadFilter
	{
		private double a0;

		private double a1;

		private double a2;

		private double a3;

		private double a4;

		private float x1;

		private float x2;

		private float y1;

		private float y2;

		/// <summary>
		/// Passes a single sample through the filter
		/// </summary>
		/// <param name="inSample">Input sample</param>
		/// <returns>Output sample</returns>
		public float Transform(float inSample)
		{
			double num = a0 * (double)inSample + a1 * (double)x1 + a2 * (double)x2 - a3 * (double)y1 - a4 * (double)y2;
			x2 = x1;
			x1 = inSample;
			y2 = y1;
			y1 = (float)num;
			return y1;
		}

		private void SetCoefficients(double aa0, double aa1, double aa2, double b0, double b1, double b2)
		{
			a0 = b0 / aa0;
			a1 = b1 / aa0;
			a2 = b2 / aa0;
			a3 = aa1 / aa0;
			a4 = aa2 / aa0;
		}

		/// <summary>
		/// Set this up as a low pass filter
		/// </summary>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="cutoffFrequency">Cut-off Frequency</param>
		/// <param name="q">Bandwidth</param>
		public void SetLowPassFilter(float sampleRate, float cutoffFrequency, float q)
		{
			double num = Math.PI * 2.0 * (double)cutoffFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num) / (double)(2f * q);
			double b = (1.0 - num2) / 2.0;
			double b2 = 1.0 - num2;
			double b3 = (1.0 - num2) / 2.0;
			double aa = 1.0 + num3;
			double aa2 = -2.0 * num2;
			double aa3 = 1.0 - num3;
			SetCoefficients(aa, aa2, aa3, b, b2, b3);
		}

		/// <summary>
		/// Set this up as a peaking EQ
		/// </summary>
		/// <param name="sampleRate">Sample Rate</param>
		/// <param name="centreFrequency">Centre Frequency</param>
		/// <param name="q">Bandwidth (Q)</param>
		/// <param name="dbGain">Gain in decibels</param>
		public void SetPeakingEq(float sampleRate, float centreFrequency, float q, float dbGain)
		{
			double num = Math.PI * 2.0 * (double)centreFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num) / (double)(2f * q);
			double num4 = Math.Pow(10.0, dbGain / 40f);
			double b = 1.0 + num3 * num4;
			double b2 = -2.0 * num2;
			double b3 = 1.0 - num3 * num4;
			double aa = 1.0 + num3 / num4;
			double aa2 = -2.0 * num2;
			double aa3 = 1.0 - num3 / num4;
			SetCoefficients(aa, aa2, aa3, b, b2, b3);
		}

		/// <summary>
		/// Set this as a high pass filter
		/// </summary>
		public void SetHighPassFilter(float sampleRate, float cutoffFrequency, float q)
		{
			double num = Math.PI * 2.0 * (double)cutoffFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num) / (double)(2f * q);
			double b = (1.0 + num2) / 2.0;
			double b2 = 0.0 - (1.0 + num2);
			double b3 = (1.0 + num2) / 2.0;
			double aa = 1.0 + num3;
			double aa2 = -2.0 * num2;
			double aa3 = 1.0 - num3;
			SetCoefficients(aa, aa2, aa3, b, b2, b3);
		}

		/// <summary>
		/// Create a low pass filter
		/// </summary>
		public static BiQuadFilter LowPassFilter(float sampleRate, float cutoffFrequency, float q)
		{
			BiQuadFilter biQuadFilter = new BiQuadFilter();
			biQuadFilter.SetLowPassFilter(sampleRate, cutoffFrequency, q);
			return biQuadFilter;
		}

		/// <summary>
		/// Create a High pass filter
		/// </summary>
		public static BiQuadFilter HighPassFilter(float sampleRate, float cutoffFrequency, float q)
		{
			BiQuadFilter biQuadFilter = new BiQuadFilter();
			biQuadFilter.SetHighPassFilter(sampleRate, cutoffFrequency, q);
			return biQuadFilter;
		}

		/// <summary>
		/// Create a bandpass filter with constant skirt gain
		/// </summary>
		public static BiQuadFilter BandPassFilterConstantSkirtGain(float sampleRate, float centreFrequency, float q)
		{
			double num = Math.PI * 2.0 * (double)centreFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			double num4 = num3 / (double)(2f * q);
			double b = num3 / 2.0;
			int num5 = 0;
			double b2 = (0.0 - num3) / 2.0;
			double num6 = 1.0 + num4;
			double num7 = -2.0 * num2;
			double num8 = 1.0 - num4;
			return new BiQuadFilter(num6, num7, num8, b, num5, b2);
		}

		/// <summary>
		/// Create a bandpass filter with constant peak gain
		/// </summary>
		public static BiQuadFilter BandPassFilterConstantPeakGain(float sampleRate, float centreFrequency, float q)
		{
			double num = Math.PI * 2.0 * (double)centreFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num) / (double)(2f * q);
			double b = num3;
			int num4 = 0;
			double b2 = 0.0 - num3;
			double num5 = 1.0 + num3;
			double num6 = -2.0 * num2;
			double num7 = 1.0 - num3;
			return new BiQuadFilter(num5, num6, num7, b, num4, b2);
		}

		/// <summary>
		/// Creates a notch filter
		/// </summary>
		public static BiQuadFilter NotchFilter(float sampleRate, float centreFrequency, float q)
		{
			double num = Math.PI * 2.0 * (double)centreFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num) / (double)(2f * q);
			int num4 = 1;
			double b = -2.0 * num2;
			int num5 = 1;
			double num6 = 1.0 + num3;
			double num7 = -2.0 * num2;
			double num8 = 1.0 - num3;
			return new BiQuadFilter(num6, num7, num8, num4, b, num5);
		}

		/// <summary>
		/// Creaes an all pass filter
		/// </summary>
		public static BiQuadFilter AllPassFilter(float sampleRate, float centreFrequency, float q)
		{
			double num = Math.PI * 2.0 * (double)centreFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num) / (double)(2f * q);
			double b = 1.0 - num3;
			double b2 = -2.0 * num2;
			double b3 = 1.0 + num3;
			double num4 = 1.0 + num3;
			double num5 = -2.0 * num2;
			double num6 = 1.0 - num3;
			return new BiQuadFilter(num4, num5, num6, b, b2, b3);
		}

		/// <summary>
		/// Create a Peaking EQ
		/// </summary>
		public static BiQuadFilter PeakingEQ(float sampleRate, float centreFrequency, float q, float dbGain)
		{
			BiQuadFilter biQuadFilter = new BiQuadFilter();
			biQuadFilter.SetPeakingEq(sampleRate, centreFrequency, q, dbGain);
			return biQuadFilter;
		}

		/// <summary>
		/// H(s) = A * (s^2 + (sqrt(A)/Q)*s + A)/(A*s^2 + (sqrt(A)/Q)*s + 1)
		/// </summary>
		/// <param name="sampleRate"></param>
		/// <param name="cutoffFrequency"></param>
		/// <param name="shelfSlope">a "shelf slope" parameter (for shelving EQ only).  
		/// When S = 1, the shelf slope is as steep as it can be and remain monotonically
		/// increasing or decreasing gain with frequency.  The shelf slope, in dB/octave, 
		/// remains proportional to S for all other values for a fixed f0/Fs and dBgain.</param>
		/// <param name="dbGain">Gain in decibels</param>
		public static BiQuadFilter LowShelf(float sampleRate, float cutoffFrequency, float shelfSlope, float dbGain)
		{
			double num = Math.PI * 2.0 * (double)cutoffFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			double num4 = Math.Pow(10.0, dbGain / 40f);
			double num5 = num3 / 2.0 * Math.Sqrt((num4 + 1.0 / num4) * (double)(1f / shelfSlope - 1f) + 2.0);
			double num6 = 2.0 * Math.Sqrt(num4) * num5;
			double b = num4 * (num4 + 1.0 - (num4 - 1.0) * num2 + num6);
			double b2 = 2.0 * num4 * (num4 - 1.0 - (num4 + 1.0) * num2);
			double b3 = num4 * (num4 + 1.0 - (num4 - 1.0) * num2 - num6);
			double num7 = num4 + 1.0 + (num4 - 1.0) * num2 + num6;
			double num8 = -2.0 * (num4 - 1.0 + (num4 + 1.0) * num2);
			double num9 = num4 + 1.0 + (num4 - 1.0) * num2 - num6;
			return new BiQuadFilter(num7, num8, num9, b, b2, b3);
		}

		/// <summary>
		/// H(s) = A * (A*s^2 + (sqrt(A)/Q)*s + 1)/(s^2 + (sqrt(A)/Q)*s + A)
		/// </summary>
		/// <param name="sampleRate"></param>
		/// <param name="cutoffFrequency"></param>
		/// <param name="shelfSlope"></param>
		/// <param name="dbGain"></param>
		/// <returns></returns>
		public static BiQuadFilter HighShelf(float sampleRate, float cutoffFrequency, float shelfSlope, float dbGain)
		{
			double num = Math.PI * 2.0 * (double)cutoffFrequency / (double)sampleRate;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			double num4 = Math.Pow(10.0, dbGain / 40f);
			double num5 = num3 / 2.0 * Math.Sqrt((num4 + 1.0 / num4) * (double)(1f / shelfSlope - 1f) + 2.0);
			double num6 = 2.0 * Math.Sqrt(num4) * num5;
			double b = num4 * (num4 + 1.0 + (num4 - 1.0) * num2 + num6);
			double b2 = -2.0 * num4 * (num4 - 1.0 + (num4 + 1.0) * num2);
			double b3 = num4 * (num4 + 1.0 + (num4 - 1.0) * num2 - num6);
			double num7 = num4 + 1.0 - (num4 - 1.0) * num2 + num6;
			double num8 = 2.0 * (num4 - 1.0 - (num4 + 1.0) * num2);
			double num9 = num4 + 1.0 - (num4 - 1.0) * num2 - num6;
			return new BiQuadFilter(num7, num8, num9, b, b2, b3);
		}

		private BiQuadFilter()
		{
			x1 = (x2 = 0f);
			y1 = (y2 = 0f);
		}

		private BiQuadFilter(double a0, double a1, double a2, double b0, double b1, double b2)
		{
			SetCoefficients(a0, a1, a2, b0, b1, b2);
			x1 = (x2 = 0f);
			y1 = (y2 = 0f);
		}
	}
	/// <summary>
	/// Type to represent complex number
	/// </summary>
	public struct Complex
	{
		/// <summary>
		/// Real Part
		/// </summary>
		public float X;

		/// <summary>
		/// Imaginary Part
		/// </summary>
		public float Y;
	}
	internal class EnvelopeDetector
	{
		private double sampleRate;

		private double ms;

		private double coeff;

		public double TimeConstant
		{
			get
			{
				return ms;
			}
			set
			{
				ms = value;
				SetCoef();
			}
		}

		public double SampleRate
		{
			get
			{
				return sampleRate;
			}
			set
			{
				sampleRate = value;
				SetCoef();
			}
		}

		public EnvelopeDetector()
			: this(1.0, 44100.0)
		{
		}

		public EnvelopeDetector(double ms, double sampleRate)
		{
			this.sampleRate = sampleRate;
			this.ms = ms;
			SetCoef();
		}

		public double Run(double inValue, double state)
		{
			return inValue + coeff * (state - inValue);
		}

		private void SetCoef()
		{
			coeff = Math.Exp(-1.0 / (0.001 * ms * sampleRate));
		}
	}
	internal class AttRelEnvelope
	{
		protected const double DC_OFFSET = 1E-25;

		private readonly EnvelopeDetector attack;

		private readonly EnvelopeDetector release;

		public double Attack
		{
			get
			{
				return attack.TimeConstant;
			}
			set
			{
				attack.TimeConstant = value;
			}
		}

		public double Release
		{
			get
			{
				return release.TimeConstant;
			}
			set
			{
				release.TimeConstant = value;
			}
		}

		public double SampleRate
		{
			get
			{
				return attack.SampleRate;
			}
			set
			{
				EnvelopeDetector envelopeDetector = attack;
				double sampleRate = (release.SampleRate = value);
				envelopeDetector.SampleRate = sampleRate;
			}
		}

		public AttRelEnvelope(double attackMilliseconds, double releaseMilliseconds, double sampleRate)
		{
			attack = new EnvelopeDetector(attackMilliseconds, sampleRate);
			release = new EnvelopeDetector(releaseMilliseconds, sampleRate);
		}

		public double Run(double inValue, double state)
		{
			if (!(inValue > state))
			{
				return release.Run(inValue, state);
			}
			return attack.Run(inValue, state);
		}
	}
	/// <summary>
	/// Envelope generator (ADSR)
	/// </summary>
	public class EnvelopeGenerator
	{
		/// <summary>
		/// Envelope State
		/// </summary>
		public enum EnvelopeState
		{
			/// <summary>
			/// Idle
			/// </summary>
			Idle,
			/// <summary>
			/// Attack
			/// </summary>
			Attack,
			/// <summary>
			/// Decay
			/// </summary>
			Decay,
			/// <summary>
			/// Sustain
			/// </summary>
			Sustain,
			/// <summary>
			/// Release
			/// </summary>
			Release
		}

		private EnvelopeState state;

		private float output;

		private float attackRate;

		private float decayRate;

		private float releaseRate;

		private float attackCoef;

		private float decayCoef;

		private float releaseCoef;

		private float sustainLevel;

		private float targetRatioAttack;

		private float targetRatioDecayRelease;

		private float attackBase;

		private float decayBase;

		private float releaseBase;

		/// <summary>
		/// Attack Rate (seconds * SamplesPerSecond)
		/// </summary>
		public float AttackRate
		{
			get
			{
				return attackRate;
			}
			set
			{
				attackRate = value;
				attackCoef = CalcCoef(value, targetRatioAttack);
				attackBase = (1f + targetRatioAttack) * (1f - attackCoef);
			}
		}

		/// <summary>
		/// Decay Rate (seconds * SamplesPerSecond)
		/// </summary>
		public float DecayRate
		{
			get
			{
				return decayRate;
			}
			set
			{
				decayRate = value;
				decayCoef = CalcCoef(value, targetRatioDecayRelease);
				decayBase = (sustainLevel - targetRatioDecayRelease) * (1f - decayCoef);
			}
		}

		/// <summary>
		/// Release Rate (seconds * SamplesPerSecond)
		/// </summary>
		public float ReleaseRate
		{
			get
			{
				return releaseRate;
			}
			set
			{
				releaseRate = value;
				releaseCoef = CalcCoef(value, targetRatioDecayRelease);
				releaseBase = (0f - targetRatioDecayRelease) * (1f - releaseCoef);
			}
		}

		/// <summary>
		/// Sustain Level (1 = 100%)
		/// </summary>
		public float SustainLevel
		{
			get
			{
				return sustainLevel;
			}
			set
			{
				sustainLevel = value;
				decayBase = (sustainLevel - targetRatioDecayRelease) * (1f - decayCoef);
			}
		}

		/// <summary>
		/// Current envelope state
		/// </summary>
		public EnvelopeState State => state;

		/// <summary>
		/// Creates and Initializes an Envelope Generator
		/// </summary>
		public EnvelopeGenerator()
		{
			Reset();
			AttackRate = 0f;
			DecayRate = 0f;
			ReleaseRate = 0f;
			SustainLevel = 1f;
			SetTargetRatioAttack(0.3f);
			SetTargetRatioDecayRelease(0.0001f);
		}

		private static float CalcCoef(float rate, float targetRatio)
		{
			return (float)Math.Exp((0.0 - Math.Log((1f + targetRatio) / targetRatio)) / (double)rate);
		}

		/// <summary>
		/// Sets the attack curve
		/// </summary>
		private void SetTargetRatioAttack(float targetRatio)
		{
			if (targetRatio < 1E-09f)
			{
				targetRatio = 1E-09f;
			}
			targetRatioAttack = targetRatio;
			attackBase = (1f + targetRatioAttack) * (1f - attackCoef);
		}

		/// <summary>
		/// Sets the decay release curve
		/// </summary>
		private void SetTargetRatioDecayRelease(float targetRatio)
		{
			if (targetRatio < 1E-09f)
			{
				targetRatio = 1E-09f;
			}
			targetRatioDecayRelease = targetRatio;
			decayBase = (sustainLevel - targetRatioDecayRelease) * (1f - decayCoef);
			releaseBase = (0f - targetRatioDecayRelease) * (1f - releaseCoef);
		}

		/// <summary>
		/// Read the next volume multiplier from the envelope generator
		/// </summary>
		/// <returns>A volume multiplier</returns>
		public float Process()
		{
			switch (state)
			{
			case EnvelopeState.Attack:
				output = attackBase + output * attackCoef;
				if (output >= 1f)
				{
					output = 1f;
					state = EnvelopeState.Decay;
				}
				break;
			case EnvelopeState.Decay:
				output = decayBase + output * decayCoef;
				if (output <= sustainLevel)
				{
					output = sustainLevel;
					state = EnvelopeState.Sustain;
				}
				break;
			case EnvelopeState.Release:
				output = releaseBase + output * releaseCoef;
				if ((double)output <= 0.0)
				{
					output = 0f;
					state = EnvelopeState.Idle;
				}
				break;
			}
			return output;
		}

		/// <summary>
		/// Trigger the gate
		/// </summary>
		/// <param name="gate">If true, enter attack phase, if false enter release phase (unless already idle)</param>
		public void Gate(bool gate)
		{
			if (gate)
			{
				state = EnvelopeState.Attack;
			}
			else if (state != EnvelopeState.Idle)
			{
				state = EnvelopeState.Release;
			}
		}

		/// <summary>
		/// Reset to idle state
		/// </summary>
		public void Reset()
		{
			state = EnvelopeState.Idle;
			output = 0f;
		}

		/// <summary>
		/// Get the current output level
		/// </summary>
		public float GetOutput()
		{
			return output;
		}
	}
	/// <summary>
	/// Summary description for FastFourierTransform.
	/// </summary>
	public static class FastFourierTransform
	{
		/// <summary>
		/// This computes an in-place complex-to-complex FFT 
		/// x and y are the real and imaginary arrays of 2^m points.
		/// </summary>
		public static void FFT(bool forward, int m, Complex[] data)
		{
			int num = 1;
			for (int i = 0; i < m; i++)
			{
				num *= 2;
			}
			int num2 = num >> 1;
			int num3 = 0;
			for (int i = 0; i < num - 1; i++)
			{
				if (i < num3)
				{
					float x = data[i].X;
					float y = data[i].Y;
					data[i].X = data[num3].X;
					data[i].Y = data[num3].Y;
					data[num3].X = x;
					data[num3].Y = y;
				}
				int num4;
				for (num4 = num2; num4 <= num3; num4 >>= 1)
				{
					num3 -= num4;
				}
				num3 += num4;
			}
			float num5 = -1f;
			float num6 = 0f;
			int num7 = 1;
			for (int j = 0; j < m; j++)
			{
				int num8 = num7;
				num7 <<= 1;
				float num9 = 1f;
				float num10 = 0f;
				for (num3 = 0; num3 < num8; num3++)
				{
					for (int i = num3; i < num; i += num7)
					{
						int num11 = i + num8;
						float num12 = num9 * data[num11].X - num10 * data[num11].Y;
						float num13 = num9 * data[num11].Y + num10 * data[num11].X;
						data[num11].X = data[i].X - num12;
						data[num11].Y = data[i].Y - num13;
						data[i].X += num12;
						data[i].Y += num13;
					}
					float num14 = num9 * num5 - num10 * num6;
					num10 = num9 * num6 + num10 * num5;
					num9 = num14;
				}
				num6 = (float)Math.Sqrt((1f - num5) / 2f);
				if (forward)
				{
					num6 = 0f - num6;
				}
				num5 = (float)Math.Sqrt((1f + num5) / 2f);
			}
			if (forward)
			{
				for (int i = 0; i < num; i++)
				{
					data[i].X /= num;
					data[i].Y /= num;
				}
			}
		}

		/// <summary>
		/// Applies a Hamming Window
		/// </summary>
		/// <param name="n">Index into frame</param>
		/// <param name="frameSize">Frame size (e.g. 1024)</param>
		/// <returns>Multiplier for Hamming window</returns>
		public static double HammingWindow(int n, int frameSize)
		{
			return 0.54 - 0.46 * Math.Cos(Math.PI * 2.0 * (double)n / (double)(frameSize - 1));
		}

		/// <summary>
		/// Applies a Hann Window
		/// </summary>
		/// <param name="n">Index into frame</param>
		/// <param name="frameSize">Frame size (e.g. 1024)</param>
		/// <returns>Multiplier for Hann window</returns>
		public static double HannWindow(int n, int frameSize)
		{
			return 0.5 * (1.0 - Math.Cos(Math.PI * 2.0 * (double)n / (double)(frameSize - 1)));
		}

		/// <summary>
		/// Applies a Blackman-Harris Window
		/// </summary>
		/// <param name="n">Index into frame</param>
		/// <param name="frameSize">Frame size (e.g. 1024)</param>
		/// <returns>Multiplier for Blackmann-Harris window</returns>
		public static double BlackmannHarrisWindow(int n, int frameSize)
		{
			return 287.0 / 800.0 - 0.48829 * Math.Cos(Math.PI * 2.0 * (double)n / (double)(frameSize - 1)) + 0.14128 * Math.Cos(Math.PI * 4.0 * (double)n / (double)(frameSize - 1)) - 0.01168 * Math.Cos(Math.PI * 6.0 * (double)n / (double)(frameSize - 1));
		}
	}
	/// <summary>
	/// Summary description for ImpulseResponseConvolution.
	/// </summary>
	public class ImpulseResponseConvolution
	{
		/// <summary>
		/// A very simple mono convolution algorithm
		/// </summary>
		/// <remarks>
		/// This will be very slow
		/// </remarks>
		public float[] Convolve(float[] input, float[] impulseResponse)
		{
			float[] array = new float[input.Length + impulseResponse.Length];
			for (int i = 0; i < array.Length; i++)
			{
				for (int j = 0; j < impulseResponse.Length; j++)
				{
					if (i >= j && i - j < input.Length)
					{
						array[i] += impulseResponse[j] * input[i - j];
					}
				}
			}
			Normalize(array);
			return array;
		}

		/// <summary>
		/// This is actually a downwards normalize for data that will clip
		/// </summary>
		public void Normalize(float[] data)
		{
			float num = 0f;
			for (int i = 0; i < data.Length; i++)
			{
				num = Math.Max(num, Math.Abs(data[i]));
			}
			if ((double)num > 1.0)
			{
				for (int j = 0; j < data.Length; j++)
				{
					data[j] /= num;
				}
			}
		}
	}
	internal class SimpleCompressor : AttRelEnvelope
	{
		private double envdB;

		public double MakeUpGain { get; set; }

		public double Threshold { get; set; }

		public double Ratio { get; set; }

		public SimpleCompressor(double attackTime, double releaseTime, double sampleRate)
			: base(attackTime, releaseTime, sampleRate)
		{
			Threshold = 0.0;
			Ratio = 1.0;
			MakeUpGain = 0.0;
			envdB = 1E-25;
		}

		public SimpleCompressor()
			: this(10.0, 10.0, 44100.0)
		{
		}

		public void InitRuntime()
		{
			envdB = 1E-25;
		}

		public void Process(ref double in1, ref double in2)
		{
			double val = Math.Abs(in1);
			double val2 = Math.Abs(in2);
			double num = Decibels.LinearToDecibels(Math.Max(val, val2) + 1E-25) - Threshold;
			if (num < 0.0)
			{
				num = 0.0;
			}
			num += 1E-25;
			envdB = Run(num, envdB);
			num = envdB - 1E-25;
			double dB = num * (Ratio - 1.0);
			dB = Decibels.DecibelsToLinear(dB) * Decibels.DecibelsToLinear(MakeUpGain);
			in1 *= dB;
			in2 *= dB;
		}
	}
	internal class SimpleGate : AttRelEnvelope
	{
		private double threshdB;

		private double thresh;

		private double env;

		public double Threshold
		{
			get
			{
				return threshdB;
			}
			set
			{
				threshdB = value;
				thresh = Decibels.DecibelsToLinear(value);
			}
		}

		public SimpleGate()
			: base(10.0, 10.0, 44100.0)
		{
			threshdB = 0.0;
			thresh = 1.0;
			env = 1E-25;
		}

		public void Process(ref double in1, ref double in2)
		{
			double val = Math.Abs(in1);
			double val2 = Math.Abs(in2);
			double num = ((Math.Max(val, val2) > thresh) ? 1.0 : 0.0);
			num += 1E-25;
			env = Run(num, env);
			num = env - 1E-25;
			in1 *= num;
			in2 *= num;
		}
	}
	/// <summary>
	/// SMB Pitch Shifter
	/// </summary>
	public class SmbPitchShifter
	{
		private static int MAX_FRAME_LENGTH = 16000;

		private float[] gInFIFO = new float[MAX_FRAME_LENGTH];

		private float[] gOutFIFO = new float[MAX_FRAME_LENGTH];

		private float[] gFFTworksp = new float[2 * MAX_FRAME_LENGTH];

		private float[] gLastPhase = new float[MAX_FRAME_LENGTH / 2 + 1];

		private float[] gSumPhase = new float[MAX_FRAME_LENGTH / 2 + 1];

		private float[] gOutputAccum = new float[2 * MAX_FRAME_LENGTH];

		private float[] gAnaFreq = new float[MAX_FRAME_LENGTH];

		private float[] gAnaMagn = new float[MAX_FRAME_LENGTH];

		private float[] gSynFreq = new float[MAX_FRAME_LENGTH];

		private float[] gSynMagn = new float[MAX_FRAME_LENGTH];

		private long gRover;

		/// <summary>
		/// Pitch Shift 
		/// </summary>
		public void PitchShift(float pitchShift, long numSampsToProcess, float sampleRate, float[] indata)
		{
			PitchShift(pitchShift, numSampsToProcess, 2048L, 10L, sampleRate, indata);
		}

		/// <summary>
		/// Pitch Shift 
		/// </summary>
		public void PitchShift(float pitchShift, long numSampsToProcess, long fftFrameSize, long osamp, float sampleRate, float[] indata)
		{
			long num = fftFrameSize / 2;
			long num2 = fftFrameSize / osamp;
			double num3 = (double)sampleRate / (double)fftFrameSize;
			double num4 = Math.PI * 2.0 * (double)num2 / (double)fftFrameSize;
			long num5 = fftFrameSize - num2;
			if (gRover == 0L)
			{
				gRover = num5;
			}
			for (long num6 = 0L; num6 < numSampsToProcess; num6++)
			{
				gInFIFO[gRover] = indata[num6];
				indata[num6] = gOutFIFO[gRover - num5];
				gRover++;
				if (gRover < fftFrameSize)
				{
					continue;
				}
				gRover = num5;
				for (long num7 = 0L; num7 < fftFrameSize; num7++)
				{
					double num8 = -0.5 * Math.Cos(Math.PI * 2.0 * (double)num7 / (double)fftFrameSize) + 0.5;
					gFFTworksp[2 * num7] = (float)((double)gInFIFO[num7] * num8);
					gFFTworksp[2 * num7 + 1] = 0f;
				}
				ShortTimeFourierTransform(gFFTworksp, fftFrameSize, -1L);
				for (long num7 = 0L; num7 <= num; num7++)
				{
					double num9 = gFFTworksp[2 * num7];
					double num10 = gFFTworksp[2 * num7 + 1];
					double num11 = 2.0 * Math.Sqrt(num9 * num9 + num10 * num10);
					double num12 = Math.Atan2(num10, num9);
					double num13 = num12 - (double)gLastPhase[num7];
					gLastPhase[num7] = (float)num12;
					num13 -= (double)num7 * num4;
					long num14 = (long)(num13 / Math.PI);
					num14 = ((num14 < 0) ? (num14 - (num14 & 1)) : (num14 + (num14 & 1)));
					num13 -= Math.PI * (double)num14;
					num13 = (double)osamp * num13 / (Math.PI * 2.0);
					num13 = (double)num7 * num3 + num13 * num3;
					gAnaMagn[num7] = (float)num11;
					gAnaFreq[num7] = (float)num13;
				}
				for (int i = 0; i < fftFrameSize; i++)
				{
					gSynMagn[i] = 0f;
					gSynFreq[i] = 0f;
				}
				for (long num7 = 0L; num7 <= num; num7++)
				{
					long num15 = (long)((float)num7 * pitchShift);
					if (num15 <= num)
					{
						gSynMagn[num15] += gAnaMagn[num7];
						gSynFreq[num15] = gAnaFreq[num7] * pitchShift;
					}
				}
				for (long num7 = 0L; num7 <= num; num7++)
				{
					double num11 = gSynMagn[num7];
					double num13 = gSynFreq[num7];
					num13 -= (double)num7 * num3;
					num13 /= num3;
					num13 = Math.PI * 2.0 * num13 / (double)osamp;
					num13 += (double)num7 * num4;
					gSumPhase[num7] += (float)num13;
					double num12 = gSumPhase[num7];
					gFFTworksp[2 * num7] = (float)(num11 * Math.Cos(num12));
					gFFTworksp[2 * num7 + 1] = (float)(num11 * Math.Sin(num12));
				}
				for (long num7 = fftFrameSize + 2; num7 < 2 * fftFrameSize; num7++)
				{
					gFFTworksp[num7] = 0f;
				}
				ShortTimeFourierTransform(gFFTworksp, fftFrameSize, 1L);
				for (long num7 = 0L; num7 < fftFrameSize; num7++)
				{
					double num8 = -0.5 * Math.Cos(Math.PI * 2.0 * (double)num7 / (double)fftFrameSize) + 0.5;
					gOutputAccum[num7] += (float)(2.0 * num8 * (double)gFFTworksp[2 * num7] / (double)(num * osamp));
				}
				for (long num7 = 0L; num7 < num2; num7++)
				{
					gOutFIFO[num7] = gOutputAccum[num7];
				}
				for (long num7 = 0L; num7 < fftFrameSize; num7++)
				{
					gOutputAccum[num7] = gOutputAccum[num7 + num2];
				}
				for (long num7 = 0L; num7 < num5; num7++)
				{
					gInFIFO[num7] = gInFIFO[num7 + num2];
				}
			}
		}

		/// <summary>
		/// Short Time Fourier Transform
		/// </summary>
		public void ShortTimeFourierTransform(float[] fftBuffer, long fftFrameSize, long sign)
		{
			for (long num = 2L; num < 2 * fftFrameSize - 2; num += 2)
			{
				long num2 = 2L;
				long num3 = 0L;
				while (num2 < 2 * fftFrameSize)
				{
					if ((num & num2) != 0L)
					{
						num3++;
					}
					num3 <<= 1;
					num2 <<= 1;
				}
				if (num < num3)
				{
					float num4 = fftBuffer[num];
					fftBuffer[num] = fftBuffer[num3];
					fftBuffer[num3] = num4;
					num4 = fftBuffer[num + 1];
					fftBuffer[num + 1] = fftBuffer[num3 + 1];
					fftBuffer[num3 + 1] = num4;
				}
			}
			long num5 = (long)(Math.Log(fftFrameSize) / Math.Log(2.0) + 0.5);
			long num6 = 0L;
			long num7 = 2L;
			for (; num6 < num5; num6++)
			{
				num7 <<= 1;
				long num8 = num7 >> 1;
				float num9 = 1f;
				float num10 = 0f;
				float num11 = MathF.PI / (float)(num8 >> 1);
				float num12 = (float)Math.Cos(num11);
				float num13 = (float)((double)sign * Math.Sin(num11));
				for (long num3 = 0L; num3 < num8; num3 += 2)
				{
					float num14;
					for (long num = num3; num < 2 * fftFrameSize; num += num7)
					{
						num14 = fftBuffer[num + num8] * num9 - fftBuffer[num + num8 + 1] * num10;
						float num15 = fftBuffer[num + num8] * num10 + fftBuffer[num + num8 + 1] * num9;
						fftBuffer[num + num8] = fftBuffer[num] - num14;
						fftBuffer[num + num8 + 1] = fftBuffer[num + 1] - num15;
						fftBuffer[num] += num14;
						fftBuffer[num + 1] += num15;
					}
					num14 = num9 * num12 - num10 * num13;
					num10 = num9 * num13 + num10 * num12;
					num9 = num14;
				}
			}
		}
	}
	/// <summary>
	/// Fully managed resampler, based on Cockos WDL Resampler
	/// </summary>
	public class WdlResampler
	{
		private class WDL_Resampler_IIRFilter
		{
			private double m_fpos;

			private double m_a1;

			private double m_a2;

			private double m_b0;

			private double m_b1;

			private double m_b2;

			private double[,] m_hist;

			public WDL_Resampler_IIRFilter()
			{
				m_fpos = -1.0;
				Reset();
			}

			public void Reset()
			{
				m_hist = new double[256, 4];
			}

			public void setParms(double fpos, double Q)
			{
				if (!(Math.Abs(fpos - m_fpos) < 1E-06))
				{
					m_fpos = fpos;
					double num = fpos * Math.PI;
					double num2 = Math.Cos(num);
					double num3 = Math.Sin(num) / (2.0 * Q);
					double num4 = 1.0 / (1.0 + num3);
					m_b1 = (1.0 - num2) * num4;
					m_b2 = (m_b0 = m_b1 * 0.5);
					m_a1 = -2.0 * num2 * num4;
					m_a2 = (1.0 - num3) * num4;
				}
			}

			public void Apply(float[] inBuffer, int inIndex, float[] outBuffer, int outIndex, int ns, int span, int w)
			{
				double b = m_b0;
				double b2 = m_b1;
				double b3 = m_b2;
				double a = m_a1;
				double a2 = m_a2;
				while (ns-- != 0)
				{
					double num = inBuffer[inIndex];
					inIndex += span;
					double x = num * b + m_hist[w, 0] * b2 + m_hist[w, 1] * b3 - m_hist[w, 2] * a - m_hist[w, 3] * a2;
					m_hist[w, 1] = m_hist[w, 0];
					m_hist[w, 0] = num;
					m_hist[w, 3] = m_hist[w, 2];
					m_hist[w, 2] = denormal_filter(x);
					outBuffer[outIndex] = (float)m_hist[w, 2];
					outIndex += span;
				}
			}

			private double denormal_filter(float x)
			{
				return x;
			}

			private double denormal_filter(double x)
			{
				return x;
			}
		}

		private const int WDL_RESAMPLE_MAX_FILTERS = 4;

		private const int WDL_RESAMPLE_MAX_NCH = 64;

		private const double PI = Math.PI;

		private double m_sratein;

		private double m_srateout;

		private double m_fracpos;

		private double m_ratio;

		private double m_filter_ratio;

		private float m_filterq;

		private float m_filterpos;

		private float[] m_rsinbuf;

		private float[] m_filter_coeffs;

		private WDL_Resampler_IIRFilter m_iirfilter;

		private int m_filter_coeffs_size;

		private int m_last_requested;

		private int m_filtlatency;

		private int m_samples_in_rsinbuf;

		private int m_lp_oversize;

		private int m_sincsize;

		private int m_filtercnt;

		private int m_sincoversize;

		private bool m_interp;

		private bool m_feedmode;

		/// <summary>
		/// Creates a new Resampler
		/// </summary>
		public WdlResampler()
		{
			m_filterq = 0.707f;
			m_filterpos = 0.693f;
			m_sincoversize = 0;
			m_lp_oversize = 1;
			m_sincsize = 0;
			m_filtercnt = 1;
			m_interp = true;
			m_feedmode = false;
			m_filter_coeffs_size = 0;
			m_sratein = 44100.0;
			m_srateout = 44100.0;
			m_ratio = 1.0;
			m_filter_ratio = -1.0;
			Reset();
		}

		/// <summary>
		/// sets the mode
		/// if sinc set, it overrides interp or filtercnt
		/// </summary>
		public void SetMode(bool interp, int filtercnt, bool sinc, int sinc_size = 64, int sinc_interpsize = 32)
		{
			m_sincsize = ((sinc && sinc_size >= 4) ? ((sinc_size > 8192) ? 8192 : sinc_size) : 0);
			m_sincoversize = ((m_sincsize == 0) ? 1 : ((sinc_interpsize <= 1) ? 1 : ((sinc_interpsize >= 4096) ? 4096 : sinc_interpsize)));
			m_filtercnt = ((m_sincsize == 0) ? ((filtercnt > 0) ? ((filtercnt >= 4) ? 4 : filtercnt) : 0) : 0);
			m_interp = interp && m_sincsize == 0;
			if (m_sincsize == 0)
			{
				m_filter_coeffs = new float[0];
				m_filter_coeffs_size = 0;
			}
			if (m_filtercnt == 0)
			{
				m_iirfilter = null;
			}
		}

		/// <summary>
		/// Sets the filter parameters
		/// used for filtercnt&gt;0 but not sinc
		/// </summary>
		public void SetFilterParms(float filterpos = 0.693f, float filterq = 0.707f)
		{
			m_filterpos = filterpos;
			m_filterq = filterq;
		}

		/// <summary>
		/// Set feed mode
		/// </summary>
		/// <param name="wantInputDriven">if true, that means the first parameter to ResamplePrepare will specify however much input you have, not how much you want</param>
		public void SetFeedMode(bool wantInputDriven)
		{
			m_feedmode = wantInputDriven;
		}

		/// <summary>
		/// Reset
		/// </summary>
		public void Reset(double fracpos = 0.0)
		{
			m_last_requested = 0;
			m_filtlatency = 0;
			m_fracpos = fracpos;
			m_samples_in_rsinbuf = 0;
			if (m_iirfilter != null)
			{
				m_iirfilter.Reset();
			}
		}

		/// <summary>
		/// Set input and output rates
		/// </summary>
		public void SetRates(double rate_in, double rate_out)
		{
			if (rate_in < 1.0)
			{
				rate_in = 1.0;
			}
			if (rate_out < 1.0)
			{
				rate_out = 1.0;
			}
			if (rate_in != m_sratein || rate_out != m_srateout)
			{
				m_sratein = rate_in;
				m_srateout = rate_out;
				m_ratio = m_sratein / m_srateout;
			}
		}

		/// <summary>
		/// amount of input that has been received but not yet converted to output, in seconds
		/// </summary>
		public double GetCurrentLatency()
		{
			double num = ((double)m_samples_in_rsinbuf - (double)m_filtlatency) / m_sratein;
			if (num < 0.0)
			{
				num = 0.0;
			}
			return num;
		}

		/// <summary>
		/// Prepare
		/// note that it is safe to call ResamplePrepare without calling ResampleOut (the next call of ResamplePrepare will function as normal)
		/// nb inbuffer was WDL_ResampleSample **, returning a place to put the in buffer, so we return a buffer and offset
		/// </summary>
		/// <param name="out_samples">req_samples is output samples desired if !wantInputDriven, or if wantInputDriven is input samples that we have</param>
		/// <param name="nch"></param>
		/// <param name="inbuffer"></param>
		/// <param name="inbufferOffset"></param>
		/// <returns>returns number of samples desired (put these into *inbuffer)</returns>
		public int ResamplePrepare(int out_samples, int nch, out float[] inbuffer, out int inbufferOffset)
		{
			if (nch > 64 || nch < 1)
			{
				inbuffer = null;
				inbufferOffset = 0;
				return 0;
			}
			int num = 0;
			if (m_sincsize > 1)
			{
				num = m_sincsize;
			}
			int num2 = num / 2;
			if (num2 > 1 && m_samples_in_rsinbuf < num2 - 1)
			{
				m_filtlatency += num2 - 1 - m_samples_in_rsinbuf;
				m_samples_in_rsinbuf = num2 - 1;
				if (m_samples_in_rsinbuf > 0)
				{
					m_rsinbuf = new float[m_samples_in_rsinbuf * nch];
				}
			}
			int num3 = 0;
			num3 = (m_feedmode ? out_samples : ((int)(m_ratio * (double)out_samples) + 4 + num - m_samples_in_rsinbuf));
			if (num3 < 0)
			{
				num3 = 0;
			}
			while (true)
			{
				Array.Resize(ref m_rsinbuf, (m_samples_in_rsinbuf + num3) * nch);
				int num4 = m_rsinbuf.Length / ((nch == 0) ? 1 : nch) - m_samples_in_rsinbuf;
				if (num4 == num3)
				{
					break;
				}
				if (num3 > 4 && num4 == 0)
				{
					num3 /= 2;
					continue;
				}
				num3 = num4;
				break;
			}
			inbuffer = m_rsinbuf;
			inbufferOffset = m_samples_in_rsinbuf * nch;
			m_last_requested = num3;
			return num3;
		}

		/// <summary>
		/// if numsamples_in &lt; the value return by ResamplePrepare(), then it will be flushed to produce all remaining valid samples
		/// do NOT call with nsamples_in greater than the value returned from resamplerprpare()! the extra samples will be ignored.
		/// returns number of samples successfully outputted to out
		/// </summary>
		public int ResampleOut(float[] outBuffer, int outBufferIndex, int nsamples_in, int nsamples_out, int nch)
		{
			if (nch > 64 || nch < 1)
			{
				return 0;
			}
			if (m_filtercnt > 0 && m_ratio > 1.0 && nsamples_in > 0)
			{
				if (m_iirfilter == null)
				{
					m_iirfilter = new WDL_Resampler_IIRFilter();
				}
				int filtercnt = m_filtercnt;
				m_iirfilter.setParms(1.0 / m_ratio * (double)m_filterpos, m_filterq);
				int num = m_samples_in_rsinbuf * nch;
				int num2 = 0;
				for (int i = 0; i < nch; i++)
				{
					for (int j = 0; j < filtercnt; j++)
					{
						m_iirfilter.Apply(m_rsinbuf, num + i, m_rsinbuf, num + i, nsamples_in, nch, num2++);
					}
				}
			}
			m_samples_in_rsinbuf += Math.Min(nsamples_in, m_last_requested);
			int num3 = m_samples_in_rsinbuf;
			if (nsamples_in < m_last_requested)
			{
				int num4 = (m_last_requested - nsamples_in) * 2 + m_sincsize * 2;
				int num5 = (m_samples_in_rsinbuf + num4) * nch;
				Array.Resize(ref m_rsinbuf, num5);
				if (m_rsinbuf.Length == num5)
				{
					Array.Clear(m_rsinbuf, m_samples_in_rsinbuf * nch, num4 * nch);
					num3 = m_samples_in_rsinbuf + num4;
				}
			}
			int num6 = 0;
			double num7 = m_fracpos;
			double ratio = m_ratio;
			int num8 = 0;
			int num9 = outBufferIndex;
			int num10 = nsamples_out;
			int num11 = 0;
			if (m_sincsize != 0)
			{
				if (m_ratio > 1.0)
				{
					BuildLowPass(1.0 / (m_ratio * 1.03));
				}
				else
				{
					BuildLowPass(1.0);
				}
				int filter_coeffs_size = m_filter_coeffs_size;
				int num12 = num3 - filter_coeffs_size;
				num11 = filter_coeffs_size / 2 - 1;
				int filterIndex = 0;
				if (nch == 1)
				{
					while (num10-- != 0)
					{
						int num13 = (int)num7;
						if (num13 >= num12 - 1)
						{
							break;
						}
						SincSample1(outBuffer, num9, m_rsinbuf, num8 + num13, num7 - (double)num13, m_filter_coeffs, filterIndex, filter_coeffs_size);
						num9++;
						num7 += ratio;
						num6++;
					}
				}
				else if (nch == 2)
				{
					while (num10-- != 0)
					{
						int num14 = (int)num7;
						if (num14 >= num12 - 1)
						{
							break;
						}
						SincSample2(outBuffer, num9, m_rsinbuf, num8 + num14 * 2, num7 - (double)num14, m_filter_coeffs, filterIndex, filter_coeffs_size);
						num9 += 2;
						num7 += ratio;
						num6++;
					}
				}
				else
				{
					while (num10-- != 0)
					{
						int num15 = (int)num7;
						if (num15 >= num12 - 1)
						{
							break;
						}
						SincSample(outBuffer, num9, m_rsinbuf, num8 + num15 * nch, num7 - (double)num15, nch, m_filter_coeffs, filterIndex, filter_coeffs_size);
						num9 += nch;
						num7 += ratio;
						num6++;
					}
				}
			}
			else if (!m_interp)
			{
				if (nch == 1)
				{
					while (num10-- != 0)
					{
						int num16 = (int)num7;
						if (num16 >= num3)
						{
							break;
						}
						outBuffer[num9++] = m_rsinbuf[num8 + num16];
						num7 += ratio;
						num6++;
					}
				}
				else if (nch == 2)
				{
					while (num10-- != 0)
					{
						int num17 = (int)num7;
						if (num17 >= num3)
						{
							break;
						}
						num17 += num17;
						outBuffer[num9] = m_rsinbuf[num8 + num17];
						outBuffer[num9 + 1] = m_rsinbuf[num8 + num17 + 1];
						num9 += 2;
						num7 += ratio;
						num6++;
					}
				}
				else
				{
					while (num10-- != 0)
					{
						int num18 = (int)num7;
						if (num18 >= num3)
						{
							break;
						}
						Array.Copy(m_rsinbuf, num8 + num18 * nch, outBuffer, num9, nch);
						num9 += nch;
						num7 += ratio;
						num6++;
					}
				}
			}
			else if (nch == 1)
			{
				while (num10-- != 0)
				{
					int num19 = (int)num7;
					double num20 = num7 - (double)num19;
					if (num19 >= num3 - 1)
					{
						break;
					}
					double num21 = 1.0 - num20;
					int num22 = num8 + num19;
					outBuffer[num9++] = (float)((double)m_rsinbuf[num22] * num21 + (double)m_rsinbuf[num22 + 1] * num20);
					num7 += ratio;
					num6++;
				}
			}
			else if (nch == 2)
			{
				while (num10-- != 0)
				{
					int num23 = (int)num7;
					double num24 = num7 - (double)num23;
					if (num23 >= num3 - 1)
					{
						break;
					}
					double num25 = 1.0 - num24;
					int num26 = num8 + num23 * 2;
					outBuffer[num9] = (float)((double)m_rsinbuf[num26] * num25 + (double)m_rsinbuf[num26 + 2] * num24);
					outBuffer[num9 + 1] = (float)((double)m_rsinbuf[num26 + 1] * num25 + (double)m_rsinbuf[num26 + 3] * num24);
					num9 += 2;
					num7 += ratio;
					num6++;
				}
			}
			else
			{
				while (num10-- != 0)
				{
					int num27 = (int)num7;
					double num28 = num7 - (double)num27;
					if (num27 >= num3 - 1)
					{
						break;
					}
					double num29 = 1.0 - num28;
					int num30 = nch;
					int num31 = num8 + num27 * nch;
					while (num30-- != 0)
					{
						outBuffer[num9++] = (float)((double)m_rsinbuf[num31] * num29 + (double)m_rsinbuf[num31 + nch] * num28);
						num31++;
					}
					num7 += ratio;
					num6++;
				}
			}
			if (m_filtercnt > 0 && m_ratio < 1.0 && num6 > 0)
			{
				if (m_iirfilter == null)
				{
					m_iirfilter = new WDL_Resampler_IIRFilter();
				}
				int filtercnt2 = m_filtercnt;
				m_iirfilter.setParms(m_ratio * (double)m_filterpos, m_filterq);
				int num32 = 0;
				for (int k = 0; k < nch; k++)
				{
					for (int l = 0; l < filtercnt2; l++)
					{
						m_iirfilter.Apply(outBuffer, k, outBuffer, k, num6, nch, num32++);
					}
				}
			}
			if (num6 > 0 && num3 > m_samples_in_rsinbuf)
			{
				double num33 = (num7 - (double)m_samples_in_rsinbuf + (double)num11) / ratio;
				if (num33 > 0.0)
				{
					num6 -= (int)(num33 + 0.5);
					if (num6 < 0)
					{
						num6 = 0;
					}
				}
			}
			int num34 = (int)num7;
			m_fracpos = num7 - (double)num34;
			m_samples_in_rsinbuf -= num34;
			if (m_samples_in_rsinbuf <= 0)
			{
				m_samples_in_rsinbuf = 0;
			}
			else
			{
				Array.Copy(m_rsinbuf, num8 + num34 * nch, m_rsinbuf, num8, m_samples_in_rsinbuf * nch);
			}
			return num6;
		}

		private void BuildLowPass(double filtpos)
		{
			int sincsize = m_sincsize;
			int sincoversize = m_sincoversize;
			if (m_filter_ratio == filtpos && m_filter_coeffs_size == sincsize && m_lp_oversize == sincoversize)
			{
				return;
			}
			m_lp_oversize = sincoversize;
			m_filter_ratio = filtpos;
			int num = (sincsize + 1) * m_lp_oversize;
			Array.Resize(ref m_filter_coeffs, num);
			if (m_filter_coeffs.Length == num)
			{
				m_filter_coeffs_size = sincsize;
				int num2 = sincsize * m_lp_oversize;
				int num3 = num2 / 2;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = Math.PI * 2.0 / (double)num2;
				double num7 = Math.PI / (double)m_lp_oversize * filtpos;
				double num8 = num7 * (double)(-num3);
				for (int i = -num3; i < num3 + m_lp_oversize; i++)
				{
					double num9 = 287.0 / 800.0 - 0.48829 * Math.Cos(num5) + 0.14128 * Math.Cos(2.0 * num5) - 0.01168 * Math.Cos(6.0 * num5);
					if (i != 0)
					{
						num9 *= Math.Sin(num8) / num8;
					}
					num5 += num6;
					num8 += num7;
					m_filter_coeffs[num3 + i] = (float)num9;
					if (i < num3)
					{
						num4 += num9;
					}
				}
				num4 = (double)m_lp_oversize / num4;
				for (int i = 0; i < num2 + m_lp_oversize; i++)
				{
					m_filter_coeffs[i] = (float)((double)m_filter_coeffs[i] * num4);
				}
			}
			else
			{
				m_filter_coeffs_size = 0;
			}
		}

		private void SincSample(float[] outBuffer, int outBufferIndex, float[] inBuffer, int inBufferIndex, double fracpos, int nch, float[] filter, int filterIndex, int filtsz)
		{
			int lp_oversize = m_lp_oversize;
			fracpos *= (double)lp_oversize;
			int num = (int)fracpos;
			filterIndex += lp_oversize - 1 - num;
			fracpos -= (double)num;
			for (int i = 0; i < nch; i++)
			{
				double num2 = 0.0;
				double num3 = 0.0;
				int num4 = filterIndex;
				int num5 = inBufferIndex + i;
				int num6 = filtsz;
				while (num6-- != 0)
				{
					num2 += (double)(filter[num4] * inBuffer[num5]);
					num3 += (double)(filter[num4 + 1] * inBuffer[num5]);
					num5 += nch;
					num4 += lp_oversize;
				}
				outBuffer[outBufferIndex + i] = (float)(num2 * fracpos + num3 * (1.0 - fracpos));
			}
		}

		private void SincSample1(float[] outBuffer, int outBufferIndex, float[] inBuffer, int inBufferIndex, double fracpos, float[] filter, int filterIndex, int filtsz)
		{
			int lp_oversize = m_lp_oversize;
			fracpos *= (double)lp_oversize;
			int num = (int)fracpos;
			filterIndex += lp_oversize - 1 - num;
			fracpos -= (double)num;
			double num2 = 0.0;
			double num3 = 0.0;
			int num4 = filterIndex;
			int num5 = inBufferIndex;
			int num6 = filtsz;
			while (num6-- != 0)
			{
				num2 += (double)(filter[num4] * inBuffer[num5]);
				num3 += (double)(filter[num4 + 1] * inBuffer[num5]);
				num5++;
				num4 += lp_oversize;
			}
			outBuffer[outBufferIndex] = (float)(num2 * fracpos + num3 * (1.0 - fracpos));
		}

		private void SincSample2(float[] outptr, int outBufferIndex, float[] inBuffer, int inBufferIndex, double fracpos, float[] filter, int filterIndex, int filtsz)
		{
			int lp_oversize = m_lp_oversize;
			fracpos *= (double)lp_oversize;
			int num = (int)fracpos;
			filterIndex += lp_oversize - 1 - num;
			fracpos -= (double)num;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			int num6 = filterIndex;
			int num7 = inBufferIndex;
			int num8 = filtsz / 2;
			while (num8-- != 0)
			{
				num2 += (double)(filter[num6] * inBuffer[num7]);
				num3 += (double)(filter[num6] * inBuffer[num7 + 1]);
				num4 += (double)(filter[num6 + 1] * inBuffer[num7]);
				num5 += (double)(filter[num6 + 1] * inBuffer[num7 + 1]);
				num2 += (double)(filter[num6 + lp_oversize] * inBuffer[num7 + 2]);
				num3 += (double)(filter[num6 + lp_oversize] * inBuffer[num7 + 3]);
				num4 += (double)(filter[num6 + lp_oversize + 1] * inBuffer[num7 + 2]);
				num5 += (double)(filter[num6 + lp_oversize + 1] * inBuffer[num7 + 3]);
				num7 += 4;
				num6 += lp_oversize * 2;
			}
			outptr[outBufferIndex] = (float)(num2 * fracpos + num4 * (1.0 - fracpos));
			outptr[outBufferIndex + 1] = (float)(num3 * fracpos + num5 * (1.0 - fracpos));
		}
	}
}
namespace NAudio.Codecs
{
	/// <summary>
	/// a-law decoder
	/// based on code from:
	/// http://hazelware.luggle.com/tutorials/mulawcompression.html
	/// </summary>
	public class ALawDecoder
	{
		/// <summary>
		/// only 512 bytes required, so just use a lookup
		/// </summary>
		private static readonly short[] ALawDecompressTable = new short[256]
		{
			-5504, -5248, -6016, -5760, -4480, -4224, -4992, -4736, -7552, -7296,
			-8064, -7808, -6528, -6272, -7040, -6784, -2752, -2624, -3008, -2880,
			-2240, -2112, -2496, -2368, -3776, -3648, -4032, -3904, -3264, -3136,
			-3520, -3392, -22016, -20992, -24064, -23040, -17920, -16896, -19968, -18944,
			-30208, -29184, -32256, -31232, -26112, -25088, -28160, -27136, -11008, -10496,
			-12032, -11520, -8960, -8448, -9984, -9472, -15104, -14592, -16128, -15616,
			-13056, -12544, -14080, -13568, -344, -328, -376, -360, -280, -264,
			-312, -296, -472, -456, -504, -488, -408, -392, -440, -424,
			-88, -72, -120, -104, -24, -8, -56, -40, -216, -200,
			-248, -232, -152, -136, -184, -168, -1376, -1312, -1504, -1440,
			-1120, -1056, -1248, -1184, -1888, -1824, -2016, -1952, -1632, -1568,
			-1760, -1696, -688, -656, -752, -720, -560, -528, -624, -592,
			-944, -912, -1008, -976, -816, -784, -880, -848, 5504, 5248,
			6016, 5760, 4480, 4224, 4992, 4736, 7552, 7296, 8064, 7808,
			6528, 6272, 7040, 6784, 2752, 2624, 3008, 2880, 2240, 2112,
			2496, 2368, 3776, 3648, 4032, 3904, 3264, 3136, 3520, 3392,
			22016, 20992, 24064, 23040, 17920, 16896, 19968, 18944, 30208, 29184,
			32256, 31232, 26112, 25088, 28160, 27136, 11008, 10496, 12032, 11520,
			8960, 8448, 9984, 9472, 15104, 14592, 16128, 15616, 13056, 12544,
			14080, 13568, 344, 328, 376, 360, 280, 264, 312, 296,
			472, 456, 504, 488, 408, 392, 440, 424, 88, 72,
			120, 104, 24, 8, 56, 40, 216, 200, 248, 232,
			152, 136, 184, 168, 1376, 1312, 1504, 1440, 1120, 1056,
			1248, 1184, 1888, 1824, 2016, 1952, 1632, 1568, 1760, 1696,
			688, 656, 752, 720, 560, 528, 624, 592, 944, 912,
			1008, 976, 816, 784, 880, 848
		};

		/// <summary>
		/// Converts an a-law encoded byte to a 16 bit linear sample
		/// </summary>
		/// <param name="aLaw">a-law encoded byte</param>
		/// <returns>Linear sample</returns>
		public static short ALawToLinearSample(byte aLaw)
		{
			return ALawDecompressTable[aLaw];
		}
	}
	/// <summary>
	/// A-law encoder
	/// </summary>
	public static class ALawEncoder
	{
		private const int cBias = 132;

		private const int cClip = 32635;

		private static readonly byte[] ALawCompressTable = new byte[128]
		{
			1, 1, 2, 2, 3, 3, 3, 3, 4, 4,
			4, 4, 4, 4, 4, 4, 5, 5, 5, 5,
			5, 5, 5, 5, 5, 5, 5, 5, 5, 5,
			5, 5, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7
		};

		/// <summary>
		/// Encodes a single 16 bit sample to a-law
		/// </summary>
		/// <param name="sample">16 bit PCM sample</param>
		/// <returns>a-law encoded byte</returns>
		public static byte LinearToALawSample(short sample)
		{
			int num = (~sample >> 8) & 0x80;
			if (num == 0)
			{
				sample = (short)(-sample);
			}
			if (sample > 32635)
			{
				sample = 32635;
			}
			byte b;
			if (sample >= 256)
			{
				int num2 = ALawCompressTable[(sample >> 8) & 0x7F];
				int num3 = (sample >> num2 + 3) & 0xF;
				b = (byte)((num2 << 4) | num3);
			}
			else
			{
				b = (byte)(sample >> 4);
			}
			return (byte)(b ^ (byte)(num ^ 0x55));
		}
	}
	/// <summary>
	/// SpanDSP - a series of DSP components for telephony
	///
	/// g722_decode.c - The ITU G.722 codec, decode part.
	///
	/// Written by Steve Underwood &lt;steveu@coppice.org&gt;
	///
	/// Copyright (C) 2005 Steve Underwood
	/// Ported to C#
	///
	/// Despite my general liking of the GPL, I place my own contributions 
	/// to this code in the public domain for the benefit of all mankind -
	/// even the slimy ones who might try to proprietize my work and use it
	/// to my detriment.
	///
	/// Based in part on a single channel G.722 codec which is:
	/// Copyright (c) CMU 1993
	/// Computer Science, Speech Group
	/// Chengxiang Lu and Alex Hauptmann
	/// </summary>
	public class G722Codec
	{
		private static readonly int[] wl = new int[8] { -60, -30, 58, 172, 334, 538, 1198, 3042 };

		private static readonly int[] rl42 = new int[16]
		{
			0, 7, 6, 5, 4, 3, 2, 1, 7, 6,
			5, 4, 3, 2, 1, 0
		};

		private static readonly int[] ilb = new int[32]
		{
			2048, 2093, 2139, 2186, 2233, 2282, 2332, 2383, 2435, 2489,
			2543, 2599, 2656, 2714, 2774, 2834, 2896, 2960, 3025, 3091,
			3158, 3228, 3298, 3371, 3444, 3520, 3597, 3676, 3756, 3838,
			3922, 4008
		};

		private static readonly int[] wh = new int[3] { 0, -214, 798 };

		private static readonly int[] rh2 = new int[4] { 2, 1, 2, 1 };

		private static readonly int[] qm2 = new int[4] { -7408, -1616, 7408, 1616 };

		private static readonly int[] qm4 = new int[16]
		{
			0, -20456, -12896, -8968, -6288, -4240, -2584, -1200, 20456, 12896,
			8968, 6288, 4240, 2584, 1200, 0
		};

		private static readonly int[] qm5 = new int[32]
		{
			-280, -280, -23352, -17560, -14120, -11664, -9752, -8184, -6864, -5712,
			-4696, -3784, -2960, -2208, -1520, -880, 23352, 17560, 14120, 11664,
			9752, 8184, 6864, 5712, 4696, 3784, 2960, 2208, 1520, 880,
			280, -280
		};

		private static readonly int[] qm6 = new int[64]
		{
			-136, -136, -136, -136, -24808, -21904, -19008, -16704, -14984, -13512,
			-12280, -11192, -10232, -9360, -8576, -7856, -7192, -6576, -6000, -5456,
			-4944, -4464, -4008, -3576, -3168, -2776, -2400, -2032, -1688, -1360,
			-1040, -728, 24808, 21904, 19008, 16704, 14984, 13512, 12280, 11192,
			10232, 9360, 8576, 7856, 7192, 6576, 6000, 5456, 4944, 4464,
			4008, 3576, 3168, 2776, 2400, 2032, 1688, 1360, 1040, 728,
			432, 136, -432, -136
		};

		private static readonly int[] qmf_coeffs = new int[12]
		{
			3, -11, 12, 32, -210, 951, 3876, -805, 362, -156,
			53, -11
		};

		private static readonly int[] q6 = new int[32]
		{
			0, 35, 72, 110, 150, 190, 233, 276, 323, 370,
			422, 473, 530, 587, 650, 714, 786, 858, 940, 1023,
			1121, 1219, 1339, 1458, 1612, 1765, 1980, 2195, 2557, 2919,
			0, 0
		};

		private static readonly int[] iln = new int[32]
		{
			0, 63, 62, 31, 30, 29, 28, 27, 26, 25,
			24, 23, 22, 21, 20, 19, 18, 17, 16, 15,
			14, 13, 12, 11, 10, 9, 8, 7, 6, 5,
			4, 0
		};

		private static readonly int[] ilp = new int[32]
		{
			0, 61, 60, 59, 58, 57, 56, 55, 54, 53,
			52, 51, 50, 49, 48, 47, 46, 45, 44, 43,
			42, 41, 40, 39, 38, 37, 36, 35, 34, 33,
			32, 0
		};

		private static readonly int[] ihn = new int[3] { 0, 1, 0 };

		private static readonly int[] ihp = new int[3] { 0, 3, 2 };

		/// <summary>
		/// hard limits to 16 bit samples
		/// </summary>
		private static short Saturate(int amp)
		{
			short num = (short)amp;
			if (amp == num)
			{
				return num;
			}
			if (amp > 32767)
			{
				return short.MaxValue;
			}
			return short.MinValue;
		}

		private static void Block4(G722CodecState s, int band, int d)
		{
			s.Band[band].d[0] = d;
			s.Band[band].r[0] = Saturate(s.Band[band].s + d);
			s.Band[band].p[0] = Saturate(s.Band[band].sz + d);
			for (int i = 0; i < 3; i++)
			{
				s.Band[band].sg[i] = s.Band[band].p[i] >> 15;
			}
			int num = Saturate(s.Band[band].a[1] << 2);
			int num2 = ((s.Band[band].sg[0] == s.Band[band].sg[1]) ? (-num) : num);
			if (num2 > 32767)
			{
				num2 = 32767;
			}
			int num3 = ((s.Band[band].sg[0] == s.Band[band].sg[2]) ? 128 : (-128));
			num3 += num2 >> 7;
			num3 += s.Band[band].a[2] * 32512 >> 15;
			if (num3 > 12288)
			{
				num3 = 12288;
			}
			else if (num3 < -12288)
			{
				num3 = -12288;
			}
			s.Band[band].ap[2] = num3;
			s.Band[band].sg[0] = s.Band[band].p[0] >> 15;
			s.Band[band].sg[1] = s.Band[band].p[1] >> 15;
			num = ((s.Band[band].sg[0] == s.Band[band].sg[1]) ? 192 : (-192));
			num2 = s.Band[band].a[1] * 32640 >> 15;
			s.Band[band].ap[1] = Saturate(num + num2);
			num3 = Saturate(15360 - s.Band[band].ap[2]);
			if (s.Band[band].ap[1] > num3)
			{
				s.Band[band].ap[1] = num3;
			}
			else if (s.Band[band].ap[1] < -num3)
			{
				s.Band[band].ap[1] = -num3;
			}
			num = ((d != 0) ? 128 : 0);
			s.Band[band].sg[0] = d >> 15;
			for (int i = 1; i < 7; i++)
			{
				s.Band[band].sg[i] = s.Band[band].d[i] >> 15;
				num2 = ((s.Band[band].sg[i] == s.Band[band].sg[0]) ? num : (-num));
				num3 = s.Band[band].b[i] * 32640 >> 15;
				s.Band[band].bp[i] = Saturate(num2 + num3);
			}
			for (int i = 6; i > 0; i--)
			{
				s.Band[band].d[i] = s.Band[band].d[i - 1];
				s.Band[band].b[i] = s.Band[band].bp[i];
			}
			for (int i = 2; i > 0; i--)
			{
				s.Band[band].r[i] = s.Band[band].r[i - 1];
				s.Band[band].p[i] = s.Band[band].p[i - 1];
				s.Band[band].a[i] = s.Band[band].ap[i];
			}
			num = Saturate(s.Band[band].r[1] + s.Band[band].r[1]);
			num = s.Band[band].a[1] * num >> 15;
			num2 = Saturate(s.Band[band].r[2] + s.Band[band].r[2]);
			num2 = s.Band[band].a[2] * num2 >> 15;
			s.Band[band].sp = Saturate(num + num2);
			s.Band[band].sz = 0;
			for (int i = 6; i > 0; i--)
			{
				num = Saturate(s.Band[band].d[i] + s.Band[band].d[i]);
				s.Band[band].sz += s.Band[band].b[i] * num >> 15;
			}
			s.Band[band].sz = Saturate(s.Band[band].sz);
			s.Band[band].s = Saturate(s.Band[band].sp + s.Band[band].sz);
		}

		/// <summary>
		/// Decodes a buffer of G722
		/// </summary>
		/// <param name="state">Codec state</param>
		/// <param name="outputBuffer">Output buffer (to contain decompressed PCM samples)</param>
		/// <param name="inputG722Data"></param>
		/// <param name="inputLength">Number of bytes in input G722 data to decode</param>
		/// <returns>Number of samples written into output buffer</returns>
		public int Decode(G722CodecState state, short[] outputBuffer, byte[] inputG722Data, int inputLength)
		{
			int result = 0;
			int num = 0;
			int num2 = 0;
			while (num2 < inputLength)
			{
				int num3;
				if (state.Packed)
				{
					if (state.InBits < state.BitsPerSample)
					{
						state.InBuffer |= (uint)(inputG722Data[num2++] << state.InBits);
						state.InBits += 8;
					}
					num3 = (int)state.InBuffer & ((1 << state.BitsPerSample) - 1);
					state.InBuffer >>= state.BitsPerSample;
					state.InBits -= state.BitsPerSample;
				}
				else
				{
					num3 = inputG722Data[num2++];
				}
				int num5;
				int num4;
				int num6;
				switch (state.BitsPerSample)
				{
				default:
					num4 = num3 & 0x3F;
					num5 = (num3 >> 6) & 3;
					num6 = qm6[num4];
					num4 >>= 2;
					break;
				case 7:
					num4 = num3 & 0x1F;
					num5 = (num3 >> 5) & 3;
					num6 = qm5[num4];
					num4 >>= 1;
					break;
				case 6:
					num4 = num3 & 0xF;
					num5 = (num3 >> 4) & 3;
					num6 = qm4[num4];
					break;
				}
				num6 = state.Band[0].det * num6 >> 15;
				int num7 = state.Band[0].s + num6;
				if (num7 > 16383)
				{
					num7 = 16383;
				}
				else if (num7 < -16384)
				{
					num7 = -16384;
				}
				num6 = qm4[num4];
				int d = state.Band[0].det * num6 >> 15;
				num6 = rl42[num4];
				num4 = state.Band[0].nb * 127 >> 7;
				num4 += wl[num6];
				if (num4 < 0)
				{
					num4 = 0;
				}
				else if (num4 > 18432)
				{
					num4 = 18432;
				}
				state.Band[0].nb = num4;
				num4 = (state.Band[0].nb >> 6) & 0x1F;
				num6 = 8 - (state.Band[0].nb >> 11);
				int num8 = ((num6 < 0) ? (ilb[num4] << -num6) : (ilb[num4] >> num6));
				state.Band[0].det = num8 << 2;
				Block4(state, 0, d);
				if (!state.EncodeFrom8000Hz)
				{
					num6 = qm2[num5];
					int num9 = state.Band[1].det * num6 >> 15;
					num = num9 + state.Band[1].s;
					if (num > 16383)
					{
						num = 16383;
					}
					else if (num < -16384)
					{
						num = -16384;
					}
					num6 = rh2[num5];
					num4 = state.Band[1].nb * 127 >> 7;
					num4 += wh[num6];
					if (num4 < 0)
					{
						num4 = 0;
					}
					else if (num4 > 22528)
					{
						num4 = 22528;
					}
					state.Band[1].nb = num4;
					num4 = (state.Band[1].nb >> 6) & 0x1F;
					num6 = 10 - (state.Band[1].nb >> 11);
					num8 = ((num6 < 0) ? (ilb[num4] << -num6) : (ilb[num4] >> num6));
					state.Band[1].det = num8 << 2;
					Block4(state, 1, num9);
				}
				if (state.ItuTestMode)
				{
					outputBuffer[result++] = (short)(num7 << 1);
					outputBuffer[result++] = (short)(num << 1);
					continue;
				}
				if (state.EncodeFrom8000Hz)
				{
					outputBuffer[result++] = (short)(num7 << 1);
					continue;
				}
				for (int i = 0; i < 22; i++)
				{
					state.QmfSignalHistory[i] = state.QmfSignalHistory[i + 2];
				}
				state.QmfSignalHistory[22] = num7 + num;
				state.QmfSignalHistory[23] = num7 - num;
				int num10 = 0;
				int num11 = 0;
				for (int i = 0; i < 12; i++)
				{
					num11 += state.QmfSignalHistory[2 * i] * qmf_coeffs[i];
					num10 += state.QmfSignalHistory[2 * i + 1] * qmf_coeffs[11 - i];
				}
				outputBuffer[result++] = (short)(num10 >> 11);
				outputBuffer[result++] = (short)(num11 >> 11);
			}
			return result;
		}

		/// <summary>
		/// Encodes a buffer of G722
		/// </summary>
		/// <param name="state">Codec state</param>
		/// <param name="outputBuffer">Output buffer (to contain encoded G722)</param>
		/// <param name="inputBuffer">PCM 16 bit samples to encode</param>
		/// <param name="inputBufferCount">Number of samples in the input buffer to encode</param>
		/// <returns>Number of encoded bytes written into output buffer</returns>
		public int Encode(G722CodecState state, byte[] outputBuffer, short[] inputBuffer, int inputBufferCount)
		{
			int result = 0;
			int num = 0;
			int num2 = 0;
			while (num2 < inputBufferCount)
			{
				int num3;
				int i;
				if (state.ItuTestMode)
				{
					num3 = (num = inputBuffer[num2++] >> 1);
				}
				else if (state.EncodeFrom8000Hz)
				{
					num3 = inputBuffer[num2++] >> 1;
				}
				else
				{
					for (i = 0; i < 22; i++)
					{
						state.QmfSignalHistory[i] = state.QmfSignalHistory[i + 2];
					}
					state.QmfSignalHistory[22] = inputBuffer[num2++];
					state.QmfSignalHistory[23] = inputBuffer[num2++];
					int num4 = 0;
					int num5 = 0;
					for (i = 0; i < 12; i++)
					{
						num5 += state.QmfSignalHistory[2 * i] * qmf_coeffs[i];
						num4 += state.QmfSignalHistory[2 * i + 1] * qmf_coeffs[11 - i];
					}
					num3 = num4 + num5 >> 14;
					num = num4 - num5 >> 14;
				}
				int num6 = Saturate(num3 - state.Band[0].s);
				int num7 = ((num6 >= 0) ? num6 : (-(num6 + 1)));
				int num8;
				for (i = 1; i < 30; i++)
				{
					num8 = q6[i] * state.Band[0].det >> 12;
					if (num7 < num8)
					{
						break;
					}
				}
				int num9 = ((num6 < 0) ? iln[i] : ilp[i]);
				int num10 = num9 >> 2;
				int num11 = qm4[num10];
				int d = state.Band[0].det * num11 >> 15;
				int num12 = rl42[num10];
				num7 = state.Band[0].nb * 127 >> 7;
				state.Band[0].nb = num7 + wl[num12];
				if (state.Band[0].nb < 0)
				{
					state.Band[0].nb = 0;
				}
				else if (state.Band[0].nb > 18432)
				{
					state.Band[0].nb = 18432;
				}
				num8 = (state.Band[0].nb >> 6) & 0x1F;
				num11 = 8 - (state.Band[0].nb >> 11);
				int num13 = ((num11 < 0) ? (ilb[num8] << -num11) : (ilb[num8] >> num11));
				state.Band[0].det = num13 << 2;
				Block4(state, 0, d);
				int num14;
				if (state.EncodeFrom8000Hz)
				{
					num14 = (0xC0 | num9) >> 8 - state.BitsPerSample;
				}
				else
				{
					int num15 = Saturate(num - state.Band[1].s);
					num7 = ((num15 >= 0) ? num15 : (-(num15 + 1)));
					num8 = 564 * state.Band[1].det >> 12;
					int num16 = ((num7 < num8) ? 1 : 2);
					int num17 = ((num15 < 0) ? ihn[num16] : ihp[num16]);
					num11 = qm2[num17];
					int d2 = state.Band[1].det * num11 >> 15;
					int num18 = rh2[num17];
					num7 = state.Band[1].nb * 127 >> 7;
					state.Band[1].nb = num7 + wh[num18];
					if (state.Band[1].nb < 0)
					{
						state.Band[1].nb = 0;
					}
					else if (state.Band[1].nb > 22528)
					{
						state.Band[1].nb = 22528;
					}
					num8 = (state.Band[1].nb >> 6) & 0x1F;
					num11 = 10 - (state.Band[1].nb >> 11);
					num13 = ((num11 < 0) ? (ilb[num8] << -num11) : (ilb[num8] >> num11));
					state.Band[1].det = num13 << 2;
					Block4(state, 1, d2);
					num14 = ((num17 << 6) | num9) >> 8 - state.BitsPerSample;
				}
				if (state.Packed)
				{
					state.OutBuffer |= (uint)(num14 << state.OutBits);
					state.OutBits += state.BitsPerSample;
					if (state.OutBits >= 8)
					{
						outputBuffer[result++] = (byte)(state.OutBuffer & 0xFF);
						state.OutBits -= 8;
						state.OutBuffer >>= 8;
					}
				}
				else
				{
					outputBuffer[result++] = (byte)num14;
				}
			}
			return result;
		}
	}
	/// <summary>
	/// Stores state to be used between calls to Encode or Decode
	/// </summary>
	public class G722CodecState
	{
		/// <summary>
		/// ITU Test Mode
		/// TRUE if the operating in the special ITU test mode, with the band split filters disabled.
		/// </summary>
		public bool ItuTestMode { get; set; }

		/// <summary>
		/// TRUE if the G.722 data is packed
		/// </summary>
		public bool Packed { get; private set; }

		/// <summary>
		/// 8kHz Sampling
		/// TRUE if encode from 8k samples/second
		/// </summary>
		public bool EncodeFrom8000Hz { get; private set; }

		/// <summary>
		/// Bits Per Sample
		/// 6 for 48000kbps, 7 for 56000kbps, or 8 for 64000kbps.
		/// </summary>
		public int BitsPerSample { get; private set; }

		/// <summary>
		/// Signal history for the QMF (x)
		/// </summary>
		public int[] QmfSignalHistory { get; private set; }

		/// <summary>
		/// Band
		/// </summary>
		public Band[] Band { get; private set; }

		/// <summary>
		/// In bit buffer
		/// </summary>
		public uint InBuffer { get; internal set; }

		/// <summary>
		/// Number of bits in InBuffer
		/// </summary>
		public int InBits { get; internal set; }

		/// <summary>
		/// Out bit buffer
		/// </summary>
		public uint OutBuffer { get; internal set; }

		/// <summary>
		/// Number of bits in OutBuffer
		/// </summary>
		public int OutBits { get; internal set; }

		/// <summary>
		/// Creates a new instance of G722 Codec State for a 
		/// new encode or decode session
		/// </summary>
		/// <param name="rate">Bitrate (typically 64000)</param>
		/// <param name="options">Special options</param>
		public G722CodecState(int rate, G722Flags options)
		{
			Band = new Band[2]
			{
				new Band(),
				new Band()
			};
			QmfSignalHistory = new int[24];
			ItuTestMode = false;
			switch (rate)
			{
			case 48000:
				BitsPerSample = 6;
				break;
			case 56000:
				BitsPerSample = 7;
				break;
			case 64000:
				BitsPerSample = 8;
				break;
			default:
				throw new ArgumentException("Invalid rate, should be 48000, 56000 or 64000");
			}
			if ((options & G722Flags.SampleRate8000) == G722Flags.SampleRate8000)
			{
				EncodeFrom8000Hz = true;
			}
			if ((options & G722Flags.Packed) == G722Flags.Packed && BitsPerSample != 8)
			{
				Packed = true;
			}
			else
			{
				Packed = false;
			}
			Band[0].det = 32;
			Band[1].det = 8;
		}
	}
	/// <summary>
	/// Band data for G722 Codec
	/// </summary>
	public class Band
	{
		/// <summary>s</summary>
		public int s;

		/// <summary>sp</summary>
		public int sp;

		/// <summary>sz</summary>
		public int sz;

		/// <summary>r</summary>
		public int[] r = new int[3];

		/// <summary>a</summary>
		public int[] a = new int[3];

		/// <summary>ap</summary>
		public int[] ap = new int[3];

		/// <summary>p</summary>
		public int[] p = new int[3];

		/// <summary>d</summary>
		public int[] d = new int[7];

		/// <summary>b</summary>
		public int[] b = new int[7];

		/// <summary>bp</summary>
		public int[] bp = new int[7];

		/// <summary>sg</summary>
		public int[] sg = new int[7];

		/// <summary>nb</summary>
		public int nb;

		/// <summary>det</summary>
		public int det;
	}
	/// <summary>
	/// G722 Flags
	/// </summary>
	[Flags]
	public enum G722Flags
	{
		/// <summary>
		/// None
		/// </summary>
		None = 0,
		/// <summary>
		/// Using a G722 sample rate of 8000
		/// </summary>
		SampleRate8000 = 1,
		/// <summary>
		/// Packed
		/// </summary>
		Packed = 2
	}
	/// <summary>
	/// mu-law decoder
	/// based on code from:
	/// http://hazelware.luggle.com/tutorials/mulawcompression.html
	/// </summary>
	public static class MuLawDecoder
	{
		/// <summary>
		/// only 512 bytes required, so just use a lookup
		/// </summary>
		private static readonly short[] MuLawDecompressTable = new short[256]
		{
			-32124, -31100, -30076, -29052, -28028, -27004, -25980, -24956, -23932, -22908,
			-21884, -20860, -19836, -18812, -17788, -16764, -15996, -15484, -14972, -14460,
			-13948, -13436, -12924, -12412, -11900, -11388, -10876, -10364, -9852, -9340,
			-8828, -8316, -7932, -7676, -7420, -7164, -6908, -6652, -6396, -6140,
			-5884, -5628, -5372, -5116, -4860, -4604, -4348, -4092, -3900, -3772,
			-3644, -3516, -3388, -3260, -3132, -3004, -2876, -2748, -2620, -2492,
			-2364, -2236, -2108, -1980, -1884, -1820, -1756, -1692, -1628, -1564,
			-1500, -1436, -1372, -1308, -1244, -1180, -1116, -1052, -988, -924,
			-876, -844, -812, -780, -748, -716, -684, -652, -620, -588,
			-556, -524, -492, -460, -428, -396, -372, -356, -340, -324,
			-308, -292, -276, -260, -244, -228, -212, -196, -180, -164,
			-148, -132, -120, -112, -104, -96, -88, -80, -72, -64,
			-56, -48, -40, -32, -24, -16, -8, -1, 32124, 31100,
			30076, 29052, 28028, 27004, 25980, 24956, 23932, 22908, 21884, 20860,
			19836, 18812, 17788, 16764, 15996, 15484, 14972, 14460, 13948, 13436,
			12924, 12412, 11900, 11388, 10876, 10364, 9852, 9340, 8828, 8316,
			7932, 7676, 7420, 7164, 6908, 6652, 6396, 6140, 5884, 5628,
			5372, 5116, 4860, 4604, 4348, 4092, 3900, 3772, 3644, 3516,
			3388, 3260, 3132, 3004, 2876, 2748, 2620, 2492, 2364, 2236,
			2108, 1980, 1884, 1820, 1756, 1692, 1628, 1564, 1500, 1436,
			1372, 1308, 1244, 1180, 1116, 1052, 988, 924, 876, 844,
			812, 780, 748, 716, 684, 652, 620, 588, 556, 524,
			492, 460, 428, 396, 372, 356, 340, 324, 308, 292,
			276, 260, 244, 228, 212, 196, 180, 164, 148, 132,
			120, 112, 104, 96, 88, 80, 72, 64, 56, 48,
			40, 32, 24, 16, 8, 0
		};

		/// <summary>
		/// Converts a mu-law encoded byte to a 16 bit linear sample
		/// </summary>
		/// <param name="muLaw">mu-law encoded byte</param>
		/// <returns>Linear sample</returns>
		public static short MuLawToLinearSample(byte muLaw)
		{
			return MuLawDecompressTable[muLaw];
		}
	}
	/// <summary>
	/// mu-law encoder
	/// based on code from:
	/// http://hazelware.luggle.com/tutorials/mulawcompression.html
	/// </summary>
	public static class MuLawEncoder
	{
		private const int cBias = 132;

		private const int cClip = 32635;

		private static readonly byte[] MuLawCompressTable = new byte[256]
		{
			0, 0, 1, 1, 2, 2, 2, 2, 3, 3,
			3, 3, 3, 3, 3, 3, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 5, 5, 5, 5, 5, 5, 5, 5,
			5, 5, 5, 5, 5, 5, 5, 5, 5, 5,
			5, 5, 5, 5, 5, 5, 5, 5, 5, 5,
			5, 5, 5, 5, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
			6, 6, 6, 6, 6, 6, 6, 6, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
			7, 7, 7, 7, 7, 7
		};

		/// <summary>
		/// Encodes a single 16 bit sample to mu-law
		/// </summary>
		/// <param name="sample">16 bit PCM sample</param>
		/// <returns>mu-law encoded byte</returns>
		public static byte LinearToMuLawSample(short sample)
		{
			int num = (sample >> 8) & 0x80;
			if (num != 0)
			{
				sample = (short)(-sample);
			}
			if (sample > 32635)
			{
				sample = 32635;
			}
			sample += 132;
			int num2 = MuLawCompressTable[(sample >> 7) & 0xFF];
			int num3 = (sample >> num2 + 3) & 0xF;
			return (byte)(~(num | (num2 << 4) | num3));
		}
	}
}
