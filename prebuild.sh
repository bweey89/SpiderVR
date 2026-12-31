#!/usr/bin/env bash
set -euo pipefail

# Unity Build Automation Linux pre-build helper.
# The hosted image can start with an RVM PATH mismatch; silence that startup
# warning here, then explicitly select and verify the Ruby version we need.
export rvm_silence_path_mismatch_check_flag=1

if [ -s "$HOME/.rvm/scripts/rvm" ]; then
  source "$HOME/.rvm/scripts/rvm"
else
  echo "RVM initialization script not found at $HOME/.rvm/scripts/rvm" >&2
  exit 1
fi

rvm use ruby-3.3.5

# Put the selected RVM gem and Ruby binaries first for this script.
export PATH="$HOME/.rvm/gems/ruby-3.3.5/bin:$HOME/.rvm/rubies/ruby-3.3.5/bin:$PATH"
echo "RVM Ruby selected: $(ruby --version)"
echo "PATH begins with: ${PATH%%:*}"
