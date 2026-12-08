#!/bin/sh
# Build EarTrumpet (unpackaged exe) with VS 2022 MSBuild against .NET Framework 4.8.
# Usage: sh build.sh   -> output in Build/Release/EarTrumpet.exe
M="/c/Program Files/Microsoft Visual Studio/2022/Community/MSBuild/Current/Bin/MSBuild.exe"
cd "$(dirname "$0")"
"$M" EarTrumpet/EarTrumpet.csproj -t:restore -p:RestorePackagesConfig=true -p:SolutionDir="$(pwd -W)/" -v:q -nologo || exit 1
"$M" EarTrumpet/EarTrumpet.csproj -t:build -p:SolutionDir="$(pwd -W)/" -p:Configuration=Release -p:Platform=x86 -p:TargetFrameworkVersion=v4.8 -v:m -nologo -clp:ErrorsOnly
