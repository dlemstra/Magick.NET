#!/bin/sh
set -e

apk update -q

apk add -q bash 7zip curl ffmpeg fontconfig gdb git github-cli openmp > /dev/null

git clone -q https://github.com/ImageMagick/msttcorefonts msttcorefonts
cd msttcorefonts
. ./install.sh

fc-cache
