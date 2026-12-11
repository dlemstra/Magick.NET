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

architecture=$1
quantum=$2

case "$quantum" in
    *-OpenMP)
        quantum=${quantum%-OpenMP}
        ;;
    *)
        ;;
esac

mkdir -p resources
downloadAsset "resources-$quantum-$architecture.zip" resources

folder=resources/Release$quantum/$architecture
mkdir -p $folder
mv resources/*.xml $folder
