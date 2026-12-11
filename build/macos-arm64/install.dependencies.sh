#!/bin/bash
set -e

export HOMEBREW_NO_AUTO_UPDATE=1

brew uninstall p7zip
brew install -q libomp sevenzip

fc-list
