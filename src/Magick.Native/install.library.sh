#!/bin/sh
set -e

version=`cat Magick.Native.version`

downloadAsset() {
    local pattern=$1
    local targetFolder=$2

    echo "Downloading $1 ($version)"
    gh release download "$version" --repo "dlemstra/Magick.Native" --pattern "$pattern" --dir "$targetFolder" --clobber

    local zipFile=$targetFolder/$1
    if [[ "$(uname -s)" =~ ^(CYGWIN|MINGW|MSYS) ]]; then
        7z x -y "$zipFile" -o $targetFolder
    else
        unzip -oq "$zipFile" -d $targetFolder
    fi
    rm -f "$zipFile"
}

copyLibrary() {
    local sourceFolder=$1
    local architecture=$2
    local quantum=$3
    local target_architecture=$4
    local test_project="$5.Tests"
    local tfm=$6

    local fileName=$sourceFolder/Magick.Native-$quantum-$architecture.dll*
    local folder=../../tests/$test_project/bin/Test$quantum/$target_architecture/$tfm

    mkdir -p $folder
    cp $fileName $folder
}

copyToTestProject() {
    local sourceFolder=$1
    local platform=$2
    local architecture=$3
    local quantum=$4
    local openmp=$5
    local target_architecture=${6:-$architecture}

    local quantum=$quantum$openmp

    copyLibrary $sourceFolder $architecture $quantum $target_architecture Magick.NET net10.0

    if [ "$platform" = "windows" ]; then
        copyLibrary $sourceFolder $architecture $quantum $target_architecture Magick.NET net472
        copyLibrary $sourceFolder $architecture $quantum $target_architecture Magick.NET.AvaloniaMediaImaging net10.0
        copyLibrary $sourceFolder $architecture $quantum $target_architecture Magick.NET.SystemDrawing net10.0
        copyLibrary $sourceFolder $architecture $quantum $target_architecture Magick.NET.SystemDrawing net472
        copyLibrary $sourceFolder $architecture $quantum $target_architecture Magick.NET.SystemWindowsMedia net10.0
        copyLibrary $sourceFolder $architecture $quantum $target_architecture Magick.NET.SystemWindowsMedia net472
    fi
}

platform=$1
architecture=$2
quantum=$3
target_architecture=${4:-}

case "$quantum" in
    *-OpenMP)
        quantum=${quantum%-OpenMP}
        openmp="-OpenMP"
        ;;
    *)
        openmp=""
        ;;
esac

case "$platform" in
    windows)
        folder=libraries/win
        ;;
    macos)
        folder=libraries/osx
        ;;
    *)
        folder=libraries/$platform
        ;;
esac

mkdir -p $folder
downloadAsset "$platform-$quantum-$architecture$openmp.zip" $folder
copyToTestProject $folder $platform $architecture $quantum "$openmp" $target_architecture
