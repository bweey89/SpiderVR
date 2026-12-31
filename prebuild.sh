#!/usr/bin/env bash
set -euo pipefail

# Unity Build Automation Linux pre-build helper.
# Load RVM in this shell and select the Ruby version expected by the build image.
if [ -s "$HOME/.rvm/scripts/rvm" ]; then
  source "$HOME/.rvm/scripts/rvm"
else
  echo "RVM initialization script not found at $HOME/.rvm/scripts/rvm" >&2
  exit 1
fi

rvm use ruby-3.3.5

# Ensure the selected RVM gem and Ruby binaries are first in PATH for commands
# executed by this script.
export PATH="$HOME/.rvm/gems/ruby-3.3.5/bin:$HOME/.rvm/rubies/ruby-3.3.5/bin:$PATH"
echo "RVM Ruby selected: $(ruby --version)"
echo "PATH begins with: ${PATH%%:*}"
