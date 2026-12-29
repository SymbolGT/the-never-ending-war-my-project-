Unity APK analysis
==================

The normal resources/, sources/ and smali/ folders contain the Android wrapper.
This unity/ folder contains recoverable game assets and script metadata.
Nothing from the uploaded APK was executed.

Detected backend: IL2CPP
Architectures: arm64-v8a

Assets: exported by UnityPy; see assets/_report.json for versions and counts
Scripts: recovered IL2CPP declarations and addresses as dummy assemblies with Cpp2IL (metadata version 108; it writes no dump.cs); wrote browsable per-class C# files with ILSpy for Assembly-CSharp, Obfuz.Runtime, Oculus.Platform, com.Epic.OnlineServices, com.playeveryware.eos.core, com.playeveryware.eos.samples.appleauth, com.playeveryware.eos.samples, com.playeveryware.eos.samples.oculus, com.playeveryware.eos.samples.steam; approximate method bodies are in scripts/reconstructed-csharp

Limitations
-----------
IL2CPP converts C# to native machine code. Its original method bodies, comments,
local names and formatting cannot be restored exactly. dump.cs and DummyDll contain
recovered declarations and addresses, not the developer's original source project.
A reconstructed-csharp folder holds method bodies worked out from the machine code: approximate, with gaps.
Encrypted, custom-packed, remotely downloaded and runtime-generated assets are absent.
