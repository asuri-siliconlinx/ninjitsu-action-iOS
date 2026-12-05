#!/bin/bash
cd "$(dirname "$0")"
S=${SIM:-booted}
mkdir -p ~/shots
APP=$(ls -d Builds/dd/Build/Products/Release-iphonesimulator/*.app | head -1)
xcrun simctl install $S "$APP"
SIMCTL_CHILD_NINJA_DEMO=${DEMO:-1} xcrun simctl launch --console-pty --terminate-running-process $S com.numansuri.ninjaworld > ~/shots/run.log 2>&1 &
for i in $(seq 1 ${N:-8}); do sleep ${GAP:-10}; xcrun simctl io $S screenshot ~/shots/r$i.png >/dev/null 2>&1; done
grep -iE "exception" -A4 ~/shots/run.log | head -20
