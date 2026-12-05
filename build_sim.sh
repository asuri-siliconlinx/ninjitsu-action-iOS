#!/bin/bash
set -e
cd "$(dirname "$0")"
mkdir -p Logs
U=${UNITY:-/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity}
$U -batchmode -quit -projectPath . -buildTarget iOS -executeMethod NinjaBuilder.BuildIOSSimulator -logFile Logs/ios.log || { grep -E "error|Exception" Logs/ios.log | head; exit 1; }
grep NINJA Logs/ios.log
cd Builds/iOS-Sim
xcodebuild -project Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release -sdk iphonesimulator -destination 'generic/platform=iOS Simulator' -derivedDataPath ../dd CODE_SIGNING_ALLOWED=NO build > ../xcb.log 2>&1 || { grep " error:" ../xcb.log | head; exit 1; }
echo XCODE OK
