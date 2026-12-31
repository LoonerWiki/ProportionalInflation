#!/bin/bash
set -eu
cd "$(dirname "$0")/../.."
tmp=$(mktemp -d "${TMPDIR:-/tmp/opencode}/proportional-inflation.XXXXXXXX")
trap 'rm -rf "$tmp"' EXIT
plugins="$tmp/BepInEx/plugins"
mkdir -p "$plugins" "$tmp/BepInEx/config"
cp -a --reflink=auto BalloonPumpSimulator.x86_64 UnityPlayer.so libdecor*.so* \
    BalloonPumpSimulator_Data libdoorstop.so "Play Modded.sh" "$tmp/"
cp -a BepInEx/core "$tmp/BepInEx/"
cp BepInEx/config/BepInEx.cfg "$tmp/BepInEx/config/"
if [[ ${1:-} == --installed ]]; then
    cp BepInEx/plugins/{CustomBalloons,NeckedHeart,ProportionalInflation}.dll "$plugins/"
    mkdir "$tmp/CustomCharacters"
    cp -a CustomCharacters/Pip "$tmp/CustomCharacters/"
else
    ProportionalInflation/build.sh "$plugins"
fi
refs=(-r:BepInEx/core/BepInEx.dll -r:BepInEx/core/0Harmony.dll)
for dll in mscorlib System System.Core netstandard Assembly-CSharp UnityEngine UnityEngine.CoreModule; do
    refs+=("-r:BalloonPumpSimulator_Data/Managed/$dll.dll")
done
mcs -noconfig -nostdlib -target:library "${refs[@]}" -out:"$plugins/CheckInflation.dll" \
    ProportionalInflation/tests/CheckInflation.cs
cd "$tmp"
export XAUTHORITY="${XAUTHORITY:-$HOME/.Xauthority}"
export HOME="$tmp" XDG_CONFIG_HOME="$tmp/config" PULSE_SERVER=localhost:1
if ! timeout 90 "./Play Modded.sh" -batchmode -noaudio -screen-fullscreen 0 \
    -screen-width 800 -screen-height 600 -logFile "$tmp/player.log" >console.log 2>&1 ||
    ! grep -q '^PASS' result.txt; then
    tail -n 30 console.log player.log BepInEx/LogOutput.log result.txt
    exit 1
fi
grep -E 'Proportional Inflation|Check Inflation' BepInEx/LogOutput.log
cat result.txt
