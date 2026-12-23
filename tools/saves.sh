#!/bin/sh
# Keep the user's save apart from test games. The game must be closed.
#   saves.sh test   sets the user's files aside (library: user_live) and leaves the live folder empty for tests
#   saves.sh back   stores the test files under a dated name and puts the user's files back, then verifies them
LIVE="$(cygpath "$USERPROFILE")/AppData/LocalLow/Placeholder Gameworks/Death and Taxes/Saves"; LIB="$(cd "$(dirname "$0")/../.." && pwd)/deathandaccess-saves"; U="$LIB/user_live"
n=0; while tasklist //FI "IMAGENAME eq Death and Taxes.exe" | grep -qi "Death and Taxes.exe"; do n=$((n+1)); [ $n -gt 10 ] && { echo "close the game first"; exit 1; }; sleep 0.3; done
case "$1" in
test) [ -e "$U" ] && { echo "already in test mode ($U exists)"; exit 1; }
  mkdir -p "$U" && cp -p "$LIVE"/*.RIP "$U/" || exit 1
  for f in "$LIVE"/*.RIP; do cmp -s "$f" "$U/$(basename "$f")" || { echo "copy of $f differs, nothing removed"; exit 1; }; done
  rm "$LIVE"/*.RIP; echo "test mode: $(ls "$U" | wc -l) user files set aside" ;;
back) [ -e "$U" ] || { echo "not in test mode"; exit 1; }
  T="$LIB/test_$(date +%Y-%m-%d_%H%M%S)"; mkdir -p "$T"; mv "$LIVE"/*.RIP "$T/" 2>/dev/null
  cp -p "$U"/*.RIP "$LIVE/" || exit 1
  for f in "$U"/*.RIP; do cmp -s "$f" "$LIVE/$(basename "$f")" || { echo "$f not restored correctly; it is still in $U"; exit 1; }; done
  mv "$U" "$LIB/user_$(date +%Y-%m-%d_%H%M%S)"; echo "the user's files are back and verified; test files in $T" ;;
*) echo "usage: saves.sh test|back"; exit 1 ;;
esac
