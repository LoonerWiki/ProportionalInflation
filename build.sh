#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
out=${1:-BepInEx/plugins}
managed=BalloonPumpSimulator_Data/Managed
refs=(-r:BepInEx/core/BepInEx.dll -r:BepInEx/core/0Harmony.dll)
for dll in mscorlib System System.Core netstandard Assembly-CSharp UnityEngine UnityEngine.CoreModule; do
    refs+=("-r:$managed/$dll.dll")
done
mkdir -p "$out"
mcs -noconfig -nostdlib -langversion:7.2 -target:library -optimize+ "${refs[@]}" \
    -out:"$out/ProportionalInflation.dll" ProportionalInflation/ProportionalInflation.cs
